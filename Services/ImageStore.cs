using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace ConfigEditor.Services
{
    /// <summary>
    /// Persists captured frames to disk under a date-partitioned folder
    /// (e.g. D:\ConfigEditor\CapturedImages\2026-05-20\Trigger_171356_536.jpg).
    /// Keeping this isolated means storage rules (rotation, alternative roots, S3 mirroring)
    /// can change without touching the camera or API code.
    /// </summary>
    public class ImageStore
    {
        public string Root { get; set; }

        public ImageStore(string root) { Root = root; }

        /// <summary>Saves <paramref name="bmp"/> as a JPEG and returns the full path it was written to.</summary>
        public string SaveTriggeredFrame(Bitmap bmp)
        {
            string dateFolder = DateTime.Now.ToString("yyyy-MM-dd");
            string folder     = Path.Combine(Root, dateFolder);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName = Path.Combine(folder, "Trigger_" + DateTime.Now.ToString("HHmmss_fff") + ".jpg");
            bmp.Save(fileName, ImageFormat.Jpeg);
            return fileName;
        }
    }
}
