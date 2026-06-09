namespace ConfigEditor.Models
{
    /// <summary>Plant / company identity and TCP reset behavior. Maps to ApplicationConfig/CompanySettings in Settings.xml.</summary>
    public class CompanySettings
    {
        public string CompanyName       { get; set; } = "";
        public string CompanyId         { get; set; } = "";
        public string State             { get; set; } = "";
        public string District          { get; set; } = "";
        public string Address           { get; set; } = "";
        public string Lat               { get; set; } = "";
        public string Lon               { get; set; } = "";
        public string TcpIpAddress      { get; set; } = "";
        public string TcpIpPort         { get; set; } = "";
        public bool   UseTcp            { get; set; }
        public bool   IsResetNegated    { get; set; }
        public string CrateResetHour    { get; set; } = "";
        public string CrateResetMinute  { get; set; } = "";
    }
}
