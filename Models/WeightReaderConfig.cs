namespace ConfigEditor.Models
{
    /// <summary>Serial / TCP / Modbus settings for the weight reader hardware. Maps to ApplicationConfig/Machines/MachineConfig/WeightReaderConfig.</summary>
    public class WeightReaderConfig
    {
        public string ComPort           { get; set; } = "";
        public string BaudRate          { get; set; } = "";
        public string Parity            { get; set; } = "Even";
        public string DataBits          { get; set; } = "";
        public string StopBits          { get; set; } = "One";
        public string TriggerDelay      { get; set; } = "";
        public string OnTime            { get; set; } = "";
        public string ProcessTimeBuffer { get; set; } = "";
        public string PreWaitTime       { get; set; } = "";
        public string PostWaitTime      { get; set; } = "";
        public string IPAddress         { get; set; } = "";
        public string Host              { get; set; } = "";
        public string Port              { get; set; } = "";
        public bool   UseSerialPort     { get; set; }
        public bool   UseReject         { get; set; }
        public bool   UseModBus         { get; set; }
        public bool   ModBusTCP         { get; set; }
        public bool   ModBusRejection   { get; set; }
        public string ModBusIP          { get; set; } = "";
        public string ModBusPort        { get; set; } = "";
        public string ModBusDeviceId    { get; set; } = "";
        public string ModBusDelay       { get; set; } = "";
        // XML element is "ModBusTimeOut" (capital O) -- property name uses common casing.
        public string ModBusTimeout     { get; set; } = "";
    }
}
