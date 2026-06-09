namespace ConfigEditor.Models
{
    /// <summary>
    /// Per-camera configuration. Maps to ApplicationConfig/CameraConfig in Settings.xml.
    /// Designed as a value object so AppSettings can hold a single one today and a
    /// List&lt;CameraConfig&gt; tomorrow without rewriting consumers.
    /// </summary>
    public class CameraConfig
    {
        public string CameraName   { get; set; } = "";
        public string CameraSerial { get; set; } = "";
        public string CameraIP     { get; set; } = "";
        public string Exposure     { get; set; } = "";
        public string Gain         { get; set; } = "";

        /// <summary>
        /// Absolute path to the .config file saved by the MindVision Demo/Viewer app
        /// (e.g. C:\Users\Public\Documents\MindVision\Config\&lt;SerialNumber&gt;.config).
        /// When set, MindVisionCamera will call CameraReadParameterFromFile right after
        /// CameraInit so the C# capture uses the SAME ISP tuning (WB gains, gamma,
        /// saturation, mirror, color matrix, LUT) that the MindVision app uses.
        /// Leave blank to fall back to SDK factory defaults.
        /// </summary>
        public string MindVisionConfigPath { get; set; } = "";
    }
}
