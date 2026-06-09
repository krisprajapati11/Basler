using System;
using System.Drawing;
using System.Drawing.Imaging;
using Basler.Pylon;
using ConfigEditor.Models;

namespace ConfigEditor.Services.Cameras
{
    public class BaslerCamera : ICamera
    {
        // ---- State ----
        private Camera _camera;
        private CameraConfig _config;
        private bool _isRunning;

        public bool IsRunning => _isRunning;
        public string Name => "Basler Camera";

        public event Action<Bitmap> FrameCaptured;
        public event Action<string> Error;

        // ---- Configure (called before Start) ----
        public void Configure(CameraConfig config)
        {
            _config = config;
        }

        // ---- Start ----
        public bool Start(out string message)
        {
            try
            {
                string? serial = _config?.CameraSerial?.Trim();
                if (!string.IsNullOrEmpty(serial))
                {
                    _camera = new Camera(serial);
                }
                else
                {
                    _camera = new Camera();
                }
                _camera.Open();

                // Apply Exposure & Gain from Hardware tab settings
                if (_config != null)
                {
                    if (double.TryParse(_config.Exposure, out double exp) && exp > 0)
                    {
                        _camera.Parameters[PLCamera.ExposureAuto].SetValue(
                            PLCamera.ExposureAuto.Off);
                        _camera.Parameters[PLCamera.ExposureTime].SetValue(exp);
                    }

                    if (double.TryParse(_config.Gain, out double gain) && gain >= 0)
                    {
                        _camera.Parameters[PLCamera.GainAuto].SetValue(
                            PLCamera.GainAuto.Off);
                        _camera.Parameters[PLCamera.Gain].SetValue(gain);
                    }
                }

                // Hardware Trigger
                _camera.Parameters[PLCamera.TriggerMode].SetValue(
                    PLCamera.TriggerMode.On);
                _camera.Parameters[PLCamera.TriggerSource].SetValue(
                    PLCamera.TriggerSource.Line1);
                _camera.Parameters[PLCamera.TriggerActivation].SetValue(
                    PLCamera.TriggerActivation.RisingEdge);

                // Start grabbing
                _camera.StreamGrabber.ImageGrabbed += OnImageGrabbed;
                _camera.StreamGrabber.Start(
                    GrabStrategy.OneByOne,
                    GrabLoop.ProvidedByStreamGrabber);

                _isRunning = true;
                message = "Basler Camera Started Successfully!";
                return true;
            }
            catch (Exception ex)
            {
                message = "Basler Camera Error: " + ex.Message;
                Error?.Invoke(message);
                return false;
            }
        }

        // ---- Frame handler ----
        private void OnImageGrabbed(object sender, ImageGrabbedEventArgs e)
        {
            try
            {
                IGrabResult grabResult = e.GrabResult;
                if (!grabResult.GrabSucceeded) return;

                PixelDataConverter converter = new PixelDataConverter();
                Bitmap bitmap = new Bitmap(
                    grabResult.Width,
                    grabResult.Height,
                    PixelFormat.Format32bppRgb);

                BitmapData bmpData = bitmap.LockBits(
                    new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                    ImageLockMode.ReadWrite,
                    bitmap.PixelFormat);

                converter.OutputPixelFormat = PixelType.BGRA8packed;
                converter.Convert(
                    bmpData.Scan0,
                    bmpData.Stride * bitmap.Height,
                    grabResult);

                bitmap.UnlockBits(bmpData);
                FrameCaptured?.Invoke(bitmap);
            }
            catch (Exception ex)
            {
                Error?.Invoke("Frame grab error: " + ex.Message);
            }
        }

        // ---- Stop ----
        public void Stop()
        {
            if (!_isRunning) return;
            try
            {
                if (_camera != null)
                {
                    _camera.StreamGrabber.ImageGrabbed -= OnImageGrabbed;
                    _camera.StreamGrabber.Stop();
                    _camera.Close();
                }
                _isRunning = false;
            }
            catch (Exception ex)
            {
                Error?.Invoke("Stop error: " + ex.Message);
            }
        }

        // ---- Dispose ----
        public void Dispose()
        {
            Stop();
            _camera?.Dispose();
        }
    }
}
