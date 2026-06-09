using System.Collections.Generic;

namespace ConfigEditor.Models
{
    /// <summary>
    /// Aggregate of everything that lives in Settings.xml.
    /// Group-by-group composition so adding a field is one property in the right child class.
    /// </summary>
    public class AppSettings
    {
        public CompanySettings     Company      { get; set; } = new CompanySettings();
        public CameraConfig        Camera       { get; set; } = new CameraConfig();
        public WeightReaderConfig  WeightReader { get; set; } = new WeightReaderConfig();
        public S3Settings          S3           { get; set; } = new S3Settings();
        public List<ShiftInfo>     Shifts       { get; set; } = new List<ShiftInfo>();
    }
}
