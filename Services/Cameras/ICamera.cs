using System;
using System.Drawing;
using ConfigEditor.Models;

namespace ConfigEditor.Services.Cameras
{
    /// <summary>
    /// Brand-neutral camera abstraction. Any future hardware (Hikvision, Basler, IP camera, etc.)
    /// just needs its own implementation -- ConfigEditorForm / orchestration code stays unchanged.
    /// </summary>
    public interface ICamera : IDisposable
    {
        /// <summary>Human-readable identifier, used in logs and UI.</summary>
        string Name { get; }

        /// <summary>True once Start() has succeeded and frames may arrive.</summary>
        bool IsRunning { get; }

                          

        /// <summary>
        /// Raised on the timer/poll thread when a hardware-triggered frame is captured.
        /// The Bitmap is owned by the subscriber after this call -- they must Dispose it.
        /// </summary>
        event Action<Bitmap> FrameCaptured;

        /// <summary>Raised when a non-fatal error occurs during polling.</summary>
        event Action<string> Error;

        /// <summary>Apply the persisted config to this camera (exposure, gain, IP, etc.). Optional for SDKs that ignore software config.</summary>
        void Configure(CameraConfig config);

        /// <summary>Initialize the device and begin emitting <see cref="FrameCaptured"/>. Returns false if the camera could not be opened.</summary>
        bool Start(out string message);

        /// <summary>Stop polling and release the device.</summary>
        void Stop();
    }
}
