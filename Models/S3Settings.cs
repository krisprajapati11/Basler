namespace ConfigEditor.Models
{
    /// <summary>AWS S3 upload settings. Maps to ApplicationConfig/S3Settings.</summary>
    public class S3Settings
    {
        public bool   UseS3        { get; set; }
        public string BucketName   { get; set; } = "";
        public string AWSRegion    { get; set; } = "";
        public string AccessKey    { get; set; } = "";
        public string AccessSecret { get; set; } = "";
    }
}
