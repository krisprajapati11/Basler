namespace ConfigEditor.Models
{
    /// <summary>A single named shift window. Maps to //ShiftInfo in Settings.xml.</summary>
    public class ShiftInfo
    {
        public string ShiftName { get; set; } = "";
        public string Start     { get; set; } = "";
        public string End       { get; set; } = "";
    }
}
