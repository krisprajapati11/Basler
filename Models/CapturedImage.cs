namespace ConfigEditor.Models
{
    /// <summary>
    /// A single capture event — one row in the SQLite CapturedImages table.
    /// Bound to the grid on the Camera Config tab so the operator can see
    /// what has been captured for the currently selected product.
    ///
    /// <see cref="CapturedDate"/> and <see cref="CapturedTime"/> are stored
    /// as separate text fields (yyyy-MM-dd / HH:mm:ss) so they're easy to
    /// display in the grid and filter by in raw SQL.
    /// </summary>
    public class CapturedImage
    {
        public long   Id               { get; set; }
        public string ProductClass     { get; set; } = "";
        public string ImageName        { get; set; } = "";
        public string RawImagePath     { get; set; } = "";
        public string CroppedImagePath { get; set; } = "";
        public string CapturedDate     { get; set; } = "";
        public string CapturedTime     { get; set; } = "";
    }
}
