using System.Drawing;
using System.Threading.Tasks;

namespace ConfigEditor.Services.ImageProcessing
{
    /// <summary>
    /// Brand-neutral image processor. Pass a captured frame and a class label,
    /// receive back a processed image (cropped/annotated/whatever the backend does)
    /// or null if the backend produced no output.
    ///
    /// Drop-in replaceable: future implementations can hit a different REST API,
    /// a local web-port API, a TCP socket, gRPC, or an on-device model -- the rest
    /// of the app talks to this interface only.
    /// </summary>
    public interface IImageProcessor
    {
        /// <summary>Process <paramref name="image"/>. The caller owns <paramref name="image"/>; this method must NOT dispose it.</summary>
        Task<Bitmap> ProcessAsync(Bitmap image, string className);
    }
}
