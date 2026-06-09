using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using ConfigEditor.Interop;
using ConfigEditor.Models;

namespace ConfigEditor.Services.Cameras
{
    /// <summary>
    /// MindVision implementation of <see cref="ICamera"/>. Wraps MVCAMSDK_X64.dll
    /// using the grabber + RGB-callback pattern from the Tracksure reference project:
    /// the SDK pushes processed frames into our callback (no polling Timer), and a
    /// horizontal CameraFlipFrameBuffer corrects the sensor-mounting mirror that
    /// the MindVision Viewer also applies.
    ///
    /// Multiple instances may be constructed if the host has multiple cameras --
    /// each one owns its own grabber, handle, and callback delegate.
    /// </summary>
    public class MindVisionCamera : ICamera
    {
        private const int  HardwareTriggerMode = 2;

        // Default folder where the MindVision Viewer writes parameter files using the
        // naming pattern "<SerialNumber>-Group<N>.config". CameraGrabber_Create does
        // NOT auto-load these (it uses BY_MODEL by default), so we always explicitly
        // call CameraReadParameterFromFile with a file from this folder -- either the
        // operator-picked path or the SN-matched file resolved automatically.
        private const string DefaultMindVisionConfigDir =
            @"C:\Program Files (x86)\MindVision\Camera\Configs";

        // Diagnostic log written next to the running .exe so we can verify whether the
        // ISP config file was located and accepted by the SDK on every startup.
        private static readonly string LogPath =
            System.IO.Path.Combine(AppContext.BaseDirectory, "mindvision.log");

        private static void Log(string message)
        {
            try
            {
                System.IO.File.AppendAllText(
                    LogPath,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}");
            }
            catch
            {
                // Logging must never crash the capture pipeline.
            }
        }

        private IntPtr _grabber      = IntPtr.Zero;
        private int    _cameraHandle;
        private CameraConfig _config = new CameraConfig();
        private bool   _isInitialized;

        // Keep a strong reference to the delegate so the GC does not collect it
        // while native code still holds a function pointer to it. Collecting the
        // delegate would crash the process on the next frame.
        private MindVisionSDK.pfnCameraGrabberFrameCallback _frameCallback;

        public string Name => string.IsNullOrEmpty(_config.CameraName) ? "MindVision" : _config.CameraName;
        public bool IsRunning { get; private set; }

        public event Action<Bitmap> FrameCaptured;
        public event Action<string> Error;

        public MindVisionCamera()
        {
            _frameCallback = OnFrame;
        }

        public void Configure(CameraConfig config)
        {
            _config = config ?? new CameraConfig();
            // Future: push Exposure / Gain / CameraIP into the SDK once the corresponding
            // P/Invoke functions are added to MindVisionSDK.cs.
        }

        public bool Start(out string message)
        {
            try
            {
                // 1. Enumerate connected cameras.
                int cameraCount = 8;
                var cameraList  = new MindVisionSDK.tSdkCameraDevInfo[cameraCount];
                MindVisionSDK.CameraSdkInit(1);
                MindVisionSDK.CameraEnumerateDevice(cameraList, ref cameraCount);

                if (cameraCount == 0)
                {
                    message = "Camera Not Found";
                    Log("No MindVision cameras enumerated.");
                    return false;
                }

                // 2. Match by Serial Number when provided -- otherwise fall back to the
                //    first enumerated device. This matches the Tracksure reference, which
                //    selects by SerialNumber from its acquisition config.
                int matchIdx = 0;
                string wanted = (_config.CameraSerial ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(wanted))
                {
                    int found = -1;
                    for (int i = 0; i < cameraCount; i++)
                    {
                        string sn = (cameraList[i].acSn ?? string.Empty).Trim();
                        if (string.Equals(sn, wanted, StringComparison.OrdinalIgnoreCase))
                        {
                            found = i;
                            break;
                        }
                    }
                    if (found < 0)
                    {
                        message = $"Camera with SN '{wanted}' not found among {cameraCount} device(s).";
                        Log(message + " Enumerated SNs: " +
                            string.Join(", ", Enumerable.Range(0, cameraCount).Select(i => cameraList[i].acSn?.Trim())));
                        return false;
                    }
                    matchIdx = found;
                    Log($"Matched camera by SN '{wanted}' at enumerated index {matchIdx}.");
                }
                else
                {
                    Log("CameraSerial blank in DB -- defaulting to first enumerated device.");
                }

                // 3. Create the grabber. CameraGrabber_Create internally calls CameraInit,
                //    so we don't need a separate CameraInit invocation.
                int status = MindVisionSDK.CameraGrabber_Create(out _grabber, ref cameraList[matchIdx]);
                if (status != 0 || _grabber == IntPtr.Zero)
                {
                    message = $"CameraGrabber_Create failed (status={status})";
                    Log(message);
                    return false;
                }

                // 4. Pull the underlying camera handle so we can issue per-handle SDK calls
                //    (parameter file, trigger mode, ISP format).
                if (MindVisionSDK.CameraGrabber_GetCameraHandle(_grabber, out _cameraHandle) != 0)
                {
                    message = "CameraGrabber_GetCameraHandle failed";
                    Log(message);
                    Cleanup();
                    return false;
                }
                Log($"Grabber created. SDK-reported SN: '{cameraList[matchIdx].acSn?.Trim()}', " +
                    $"Model: '{cameraList[matchIdx].acProductName?.Trim()}', handle={_cameraHandle}");

                // 5. Load the .config saved by the MindVision Viewer so the live feed inherits
                //    its ISP tuning (WB gains, gamma, saturation, contrast, mirror, etc.).
                //    Resolution order:
                //      a. Explicit MindVisionConfigPath from CameraConfig (Camera Settings UI).
                //      b. Otherwise, log the BY_SN-matched file in DefaultMindVisionConfigDir
                //         for verification but rely on the SDK's BY_SN auto-load that
                //         CameraGrabber_Create already performed.
                string configPath = ResolveMindVisionConfigPath();
                if (!string.IsNullOrWhiteSpace(configPath))
                {
                    Log($"Applying ISP params from: {configPath}");
                    int paramStatus = MindVisionSDK.CameraReadParameterFromFile(_cameraHandle, configPath);
                    Log($"CameraReadParameterFromFile returned status={paramStatus} (0 = success)");
                    if (paramStatus != 0)
                    {
                        Error?.Invoke($"MindVision: failed to load params from '{configPath}' " +
                                      $"(status={paramStatus}). Continuing with whatever the grabber loaded at init.");
                    }
                }

                // 6. Register the RGB callback. Once StartLive runs the SDK invokes our
                //    callback for every ISP-processed frame on its own grabber thread.
                if (MindVisionSDK.CameraGrabber_SetRGBCallback(_grabber, _frameCallback, IntPtr.Zero) != 0)
                {
                    message = "CameraGrabber_SetRGBCallback failed";
                    Log(message);
                    Cleanup();
                    return false;
                }

                // 7. Do NOT call CameraSetIspOutFormat for colour sensors. The MindVision
                //    SDK header has historically mislabelled CAMERA_MEDIA_TYPE_BGR8 as
                //    0x02180014, but that value actually corresponds to RGB8 byte order
                //    (R, G, B bytes per pixel). Pushing it here causes the SDK to emit
                //    R-G-R pixels, while GDI+'s Format24bppRgb interprets them as B-G-R
                //    -- the R and B channels swap, and yellow scenes render as cyan/blue.
                //    The Tracksure reference avoids this by leaving the ISP format at its
                //    default (which is true BGR for colour sensors), so we mirror that.

                // 8. Hardware trigger -- the SDK still uses the callback path; frames just
                //    arrive only when the external sensor fires.
                MindVisionSDK.CameraSetTriggerMode(_cameraHandle, HardwareTriggerMode);

                // 9. Kick off the grabber. From here the SDK pushes frames into OnFrame.
                if (MindVisionSDK.CameraGrabber_StartLive(_grabber) != 0)
                {
                    message = "CameraGrabber_StartLive failed";
                    Log(message);
                    Cleanup();
                    return false;
                }

                _isInitialized = true;
                IsRunning      = true;
                message        = "Live Camera Started";
                Log("Grabber started -- waiting for hardware-triggered frames.");
                return true;
            }
            catch (Exception ex)
            {
                message = ex.ToString();
                Log("Start threw: " + ex);
                Cleanup();
                return false;
            }
        }

        public void Stop()
        {
            if (!_isInitialized && _grabber == IntPtr.Zero) return;

            try
            {
                if (_grabber != IntPtr.Zero)
                {
                    MindVisionSDK.CameraGrabber_StopLive(_grabber);
                }
            }
            catch (Exception ex)
            {
                Log("CameraGrabber_StopLive threw: " + ex.Message);
            }

            Cleanup();
            IsRunning      = false;
            _isInitialized = false;
        }

        public void Dispose() => Stop();

        private void Cleanup()
        {
            try
            {
                if (_grabber != IntPtr.Zero)
                {
                    MindVisionSDK.CameraGrabber_Destroy(_grabber);
                    _grabber = IntPtr.Zero;
                }
                if (_cameraHandle != 0)
                {
                    MindVisionSDK.CameraUnInit(_cameraHandle);
                    _cameraHandle = 0;
                }
            }
            catch (Exception ex)
            {
                Log("Cleanup threw: " + ex.Message);
            }
        }

        /// <summary>
        /// Returns the .config file that should be fed into CameraReadParameterFromFile.
        /// Resolution order:
        ///   1. Explicit path on CameraConfig.MindVisionConfigPath (Camera Settings UI).
        ///   2. File in DefaultMindVisionConfigDir whose name starts with CameraSerial
        ///      (the MindVision Viewer's "&lt;SN&gt;-Group0.config" naming).
        ///   3. Newest *.config in DefaultMindVisionConfigDir (single-camera setups).
        /// Returns empty string if nothing usable is found -- the caller logs and
        /// continues with the SDK's BY_MODEL defaults.
        /// </summary>
        private string ResolveMindVisionConfigPath()
        {
            if (!string.IsNullOrWhiteSpace(_config.MindVisionConfigPath) &&
                System.IO.File.Exists(_config.MindVisionConfigPath))
            {
                Log($"Using explicit MindVisionConfigPath from CameraConfig: {_config.MindVisionConfigPath}");
                return _config.MindVisionConfigPath;
            }

            try
            {
                if (!System.IO.Directory.Exists(DefaultMindVisionConfigDir))
                {
                    Log($"Default config folder does NOT exist: {DefaultMindVisionConfigDir}");
                    return string.Empty;
                }

                var files = new System.IO.DirectoryInfo(DefaultMindVisionConfigDir)
                    .GetFiles("*.config", System.IO.SearchOption.TopDirectoryOnly);

                Log($"Scanned {DefaultMindVisionConfigDir} -- found {files.Length} *.config file(s)");
                if (files.Length == 0) return string.Empty;

                // Prefer a file whose name starts with the configured camera serial --
                // matches the Viewer's "<SN>-Group0.config" save pattern.
                string sn = (_config.CameraSerial ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(sn))
                {
                    foreach (var fi in files)
                    {
                        if (fi.Name.StartsWith(sn, StringComparison.OrdinalIgnoreCase))
                        {
                            Log($"SN-matched config selected: {fi.Name} (modified {fi.LastWriteTime})");
                            return fi.FullName;
                        }
                    }
                    Log($"No file starting with SN '{sn}' found in folder; falling back to newest.");
                }

                System.IO.FileInfo newest = files[0];
                for (int i = 1; i < files.Length; i++)
                    if (files[i].LastWriteTimeUtc > newest.LastWriteTimeUtc) newest = files[i];
                Log($"Newest config selected (no SN match): {newest.Name} (modified {newest.LastWriteTime})");
                return newest.FullName;
            }
            catch (Exception ex)
            {
                Log($"Config scan failed: {ex.Message}");
                return string.Empty;
            }
        }

        /// <summary>
        /// Grabber RGB callback. Runs on an SDK-owned thread. <paramref name="pFrameBuffer"/>
        /// is owned by the SDK and may be reused for the next frame, so we copy the pixels
        /// into a managed Bitmap before raising FrameCaptured.
        /// </summary>
        private void OnFrame(IntPtr grabber, IntPtr pFrameBuffer, ref MindVisionSDK.tSdkFrameHead pFrameHead, IntPtr context)
        {
            try
            {
                // Horizontal mirror correction. The sensor / lens mounting produces a
                // mirrored image; the MindVision Viewer applies the same flip internally.
                // Direction = 1 (FLIP_HORIZONTAL). This is the actual fix for the "lumA"
                // / "sttermilk" reversed-text issue we kept chasing with config files.
                MindVisionSDK.CameraFlipFrameBuffer(pFrameBuffer, ref pFrameHead, MindVisionSDK.FLIP_HORIZONTAL);

                int w = pFrameHead.iWidth;
                int h = pFrameHead.iHeight;

                // Build a Bitmap that aliases the SDK's buffer (zero copy), then deep-copy
                // into a managed Bitmap so the pixels survive past this callback. Format
                // is Format24bppRgb -- GDI+'s 24bpp "Rgb" stores B,G,R in memory, exactly
                // matching CAMERA_MEDIA_TYPE_BGR8.
                using (Bitmap shared = new Bitmap(
                    w, h, w * 3, PixelFormat.Format24bppRgb, pFrameBuffer))
                {
                    Bitmap owned = new Bitmap(shared);
                    FrameCaptured?.Invoke(owned);
                }
            }
            catch (Exception ex)
            {
                Error?.Invoke($"Frame callback error: {ex.Message}");
            }
        }
    }
}
