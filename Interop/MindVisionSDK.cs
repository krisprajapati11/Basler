using System;
using System.Runtime.InteropServices;

namespace ConfigEditor.Interop
{
    /// <summary>
    /// Raw P/Invoke bindings for the MindVision MVCAMSDK_X64 camera driver.
    /// Signatures and field layouts must match the vendor headers exactly --
    /// do not change order, types, or marshaling without consulting the SDK docs.
    /// This is a thin layer; higher-level camera lifecycle lives in
    /// <c>Services/Cameras/MindVisionCamera.cs</c>.
    /// </summary>
    internal static class MindVisionSDK
    {
        // WARNING: despite the historical name in this codebase, 0x02180014 corresponds
        // to RGB8 byte order in the MindVision SDK headers (R, G, B bytes per pixel),
        // NOT BGR8. Passing it to CameraSetIspOutFormat makes the SDK emit RGB-ordered
        // pixels which GDI+'s Format24bppRgb (BGR-ordered in memory) then renders with
        // R and B channels swapped -- yellow scenes appear cyan/blue.
        //
        // For colour sensors, prefer to leave the ISP format at the SDK default (which
        // is true BGR) and NOT call CameraSetIspOutFormat at all. The Tracksure
        // reference does exactly this. We keep the constant only so existing call
        // sites referencing the name still compile -- do not introduce new uses.
        public const uint CAMERA_MEDIA_TYPE_BGR8  = 0x02180014;
        public const uint CAMERA_MEDIA_TYPE_MONO8 = 0x01080001;

        // CameraFlipFrameBuffer direction flags (bitmask). Mirrors the behaviour of
        // the MindVision Viewer's "Mirror" buttons on the toolbar.
        public const int FLIP_HORIZONTAL = 1;
        public const int FLIP_VERTICAL   = 2;

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraSetIspOutFormat(int hCamera, uint MediaType);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraImageProcess(int hCamera, IntPtr pbyIn, IntPtr pbyOut, ref tSdkFrameHead pFrameHead);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraUnInit(int hCamera);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraSdkInit(int iLanguageSel);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraEnumerateDevice([Out] tSdkCameraDevInfo[] pCameraList, ref int piNums);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraInit(ref tSdkCameraDevInfo pCameraInfo, int emParamLoadMode, int emTeam, ref int pCameraHandle);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraPlay(int hCamera);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraGetIOState(int hCamera, int iInputIOIndex, ref uint puState);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraSetTriggerMode(int hCamera, int iModeSel);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraGetImageBuffer(int hCamera, out tSdkFrameHead pFrameHead, out IntPtr pbyBuffer, uint wTimes);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraReleaseImageBuffer(int hCamera, IntPtr pbyBuffer);

        /// <summary>
        /// Loads ISP parameters (WB gains, gamma, saturation, contrast, mirror, color matrix,
        /// LUT, etc.) from a .config file previously written by the MindVision Demo/Viewer app.
        /// Returns 0 on success. Must be called after CameraInit and before CameraPlay.
        /// </summary>
        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int CameraReadParameterFromFile(int hCamera, string pFilePath);

        // ----------------------------------------------------------------------------
        // Grabber API: a higher-level wrapper around CameraInit + CameraGetImageBuffer
        // that delivers frames via a callback instead of forcing the host to poll.
        // Mirrors the pattern used in TrackSure.Acquisition.MindVision.CameraManager
        // (Tracksure project) -- lower CPU, lower latency, no Timer needed, and works
        // cleanly with hardware-trigger mode.
        // ----------------------------------------------------------------------------

        /// <summary>
        /// Callback signature for CameraGrabber_SetRGBCallback. The SDK invokes this
        /// for every ISP-processed frame. <c>pFrameBuffer</c> points into an internal
        /// SDK buffer that may be reused on the next call -- copy the bytes before
        /// returning if they need to outlive the callback.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void pfnCameraGrabberFrameCallback(
            IntPtr grabber, IntPtr pFrameBuffer, ref tSdkFrameHead pFrameHead, IntPtr context);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraGrabber_Create(out IntPtr Grabber, ref tSdkCameraDevInfo pCameraInfo);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraGrabber_Destroy(IntPtr Grabber);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraGrabber_GetCameraHandle(IntPtr Grabber, out int hCamera);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraGrabber_SetRGBCallback(
            IntPtr Grabber, pfnCameraGrabberFrameCallback pCallback, IntPtr Context);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraGrabber_StartLive(IntPtr Grabber);

        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraGrabber_StopLive(IntPtr Grabber);

        /// <summary>
        /// In-place flip of an ISP-processed frame. Direction is a bitmask:
        /// 1 = horizontal mirror, 2 = vertical flip, 3 = both. The SDK rewrites
        /// the buffer's pixel layout in-place and leaves the header untouched.
        /// </summary>
        [DllImport("MVCAMSDK_X64.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CameraFlipFrameBuffer(IntPtr pFrameBuffer, ref tSdkFrameHead pFrameHead, int iDir);

        // NOTE: CameraGetCapability is intentionally NOT bound here. tSdkCameraCapbility
        // has a deeply nested layout (resolution ranges, ISP capacity, pointer arrays)
        // that drifts between SDK revisions. The Tracksure reference uses it only to
        // pick MONO8 vs BGR8 -- since this deployment is always a colour sensor, we
        // hardcode BGR8 in MindVisionCamera and skip the probe.

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct tSdkCameraDevInfo
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string acProductSeries;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string acProductName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string acFriendlyName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string acLinkName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string acDriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string acSensorType;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string acPortType;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string acSn;
            public uint uInstance;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct tSdkFrameHead
        {
            public uint  uiMediaType;
            public uint  uBytes;
            public int   iWidth;
            public int   iHeight;
            public int   iWidthZoomSw;
            public int   iHeightZoomSw;
            public bool  bIsTrigger;
            public uint  uiTimeStamp;
            public uint  uiExpTime;
            public float fAnalogGain;
            public int   iGamma;
            public int   iContrast;
            public int   iSaturation;
            public float fRgain;
            public float fGgain;
            public float fBgain;
        }
    }
}
