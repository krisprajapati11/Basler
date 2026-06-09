using System;
using System.IO;
using System.Xml;
using ConfigEditor.Common;
using ConfigEditor.Models;

namespace ConfigEditor.Repositories
{
    /// <summary>
    /// Loads and saves <see cref="AppSettings"/> against Settings.xml.
    /// The XPath strings used here MUST stay identical to the legacy ones --
    /// changing them would orphan existing customer settings files.
    /// </summary>
    public class SettingsRepository
    {
        public string Path { get; set; }

        public SettingsRepository(string path) { Path = path; }

        /// <summary>Loads settings from <see cref="Path"/>. If the file is missing, returns an empty <see cref="AppSettings"/>.</summary>
        public AppSettings Load()
        {
            var settings = new AppSettings();
            if (!File.Exists(Path)) return settings;

            var doc = new XmlDocument();
            doc.Load(Path);

            // Company
            var c = settings.Company;
            c.CompanyName      = doc.GetNode("CompanyName");
            c.CompanyId        = doc.GetNode("CompanyId");
            c.State            = doc.GetNode("State");
            c.District         = doc.GetNode("District");
            c.Address          = doc.GetNode("Address");
            c.Lat              = doc.GetNode("Lat");
            c.Lon              = doc.GetNode("Lon");
            c.TcpIpAddress     = doc.GetNode("TcpIpAddress");
            c.TcpIpPort        = doc.GetNode("TcpIpPort");
            c.UseTcp           = XmlExtensions.IsTrue(doc.GetNode("UseTcp"));
            c.IsResetNegated   = XmlExtensions.IsTrue(doc.GetNode("IsResetNegated"));
            c.CrateResetHour   = doc.GetNode("CrateResetHour");
            c.CrateResetMinute = doc.GetNode("CrateResetMinute");

            // Camera
            var cam = settings.Camera;
            cam.CameraName   = doc.GetNode("CameraName");
            cam.CameraSerial = doc.GetNode("CameraSerial");
            cam.CameraIP     = doc.GetNode("CameraIP");
            cam.Exposure     = doc.GetNode("Exposure");
            cam.Gain         = doc.GetNode("Gain");

            // WeightReaderConfig
            XmlNode wrcNode = doc.SelectSingleNode("//WeightReaderConfig");
            if (wrcNode != null)
            {
                var w = settings.WeightReader;
                w.ComPort           = wrcNode.ChildText("ComPort");
                w.BaudRate          = wrcNode.ChildText("BaudRate");
                w.Parity            = string.IsNullOrEmpty(wrcNode.ChildText("Parity"))   ? "Even" : wrcNode.ChildText("Parity");
                w.DataBits          = wrcNode.ChildText("DataBits");
                w.StopBits          = string.IsNullOrEmpty(wrcNode.ChildText("StopBits")) ? "One"  : wrcNode.ChildText("StopBits");
                w.TriggerDelay      = wrcNode.ChildText("TriggerDelay");
                w.OnTime            = wrcNode.ChildText("OnTime");
                w.ProcessTimeBuffer = wrcNode.ChildText("ProcessTimeBuffer");
                w.PreWaitTime       = wrcNode.ChildText("PreWaitTime");
                w.PostWaitTime      = wrcNode.ChildText("PostWaitTime");
                w.IPAddress         = wrcNode.ChildText("IPAddress");
                w.Host              = wrcNode.ChildText("Host");
                w.Port              = wrcNode.ChildText("Port");
                w.UseSerialPort     = XmlExtensions.IsTrue(wrcNode.ChildText("UseSerialPort"));
                w.UseReject         = XmlExtensions.IsTrue(wrcNode.ChildText("UseReject"));
                w.UseModBus         = XmlExtensions.IsTrue(wrcNode.ChildText("UseModBus"));
                w.ModBusTCP         = XmlExtensions.IsTrue(wrcNode.ChildText("ModBusTCP"));
                w.ModBusRejection   = XmlExtensions.IsTrue(wrcNode.ChildText("ModBusRejection"));
                w.ModBusIP          = wrcNode.ChildText("ModBusIP");
                w.ModBusPort        = wrcNode.ChildText("ModBusPort");
                w.ModBusDeviceId    = wrcNode.ChildText("ModBusDeviceId");
                w.ModBusDelay       = wrcNode.ChildText("ModBusDelay");
                w.ModBusTimeout     = wrcNode.ChildText("ModBusTimeOut");
            }

            // Shifts
            XmlNodeList shifts = doc.SelectNodes("//ShiftInfo");
            if (shifts != null)
            {
                foreach (XmlNode s in shifts)
                {
                    settings.Shifts.Add(new ShiftInfo
                    {
                        ShiftName = s.ChildText("ShiftName"),
                        Start     = s.ChildText("Start"),
                        End       = s.ChildText("End")
                    });
                }
            }

            // S3
            var s3 = settings.S3;
            s3.BucketName   = doc.GetNode("BucketName");
            s3.AWSRegion    = doc.GetNode("AWSRegion");
            s3.AccessKey    = doc.GetNode("AccessKey");
            s3.AccessSecret = doc.GetNode("AccessSecret");
            s3.UseS3        = XmlExtensions.IsTrue(doc.GetNode("UseS3"));

            return settings;
        }

        /// <summary>Saves <paramref name="settings"/> to <see cref="Path"/>, preserving the existing element shape.</summary>
        public void Save(AppSettings settings)
        {
            XmlDocument doc;
            if (File.Exists(Path))
            {
                doc = new XmlDocument();
                doc.Load(Path);
            }
            else
            {
                doc = new XmlDocument();
            }

            if (doc.DocumentElement == null)
            {
                doc.AppendChild(doc.CreateXmlDeclaration("1.0", null, null));
                doc.AppendChild(doc.CreateElement("ApplicationConfig"));
            }

            var c = settings.Company;
            doc.SetNode("ApplicationConfig/CompanySettings/CompanyName",      c.CompanyName);
            doc.SetNode("ApplicationConfig/CompanySettings/CompanyId",        c.CompanyId);
            doc.SetNode("ApplicationConfig/CompanySettings/State",            c.State);
            doc.SetNode("ApplicationConfig/CompanySettings/District",         c.District);
            doc.SetNode("ApplicationConfig/CompanySettings/Address",          c.Address);
            doc.SetNode("ApplicationConfig/CompanySettings/Lat",              c.Lat);
            doc.SetNode("ApplicationConfig/CompanySettings/Lon",              c.Lon);
            doc.SetNode("ApplicationConfig/CompanySettings/TcpIpAddress",     c.TcpIpAddress);
            doc.SetNode("ApplicationConfig/CompanySettings/TcpIpPort",        c.TcpIpPort);
            doc.SetNode("ApplicationConfig/CompanySettings/UseTcp",           XmlExtensions.BoolText(c.UseTcp));
            doc.SetNode("ApplicationConfig/CompanySettings/IsResetNegated",   XmlExtensions.BoolText(c.IsResetNegated));
            doc.SetNode("ApplicationConfig/CompanySettings/CrateResetHour",   c.CrateResetHour);
            doc.SetNode("ApplicationConfig/CompanySettings/CrateResetMinute", c.CrateResetMinute);

            var s3 = settings.S3;
            doc.SetNode("ApplicationConfig/S3Settings/UseS3",        XmlExtensions.BoolText(s3.UseS3));
            doc.SetNode("ApplicationConfig/S3Settings/BucketName",   s3.BucketName);
            doc.SetNode("ApplicationConfig/S3Settings/AWSRegion",    s3.AWSRegion);
            doc.SetNode("ApplicationConfig/S3Settings/AccessKey",    s3.AccessKey);
            doc.SetNode("ApplicationConfig/S3Settings/AccessSecret", s3.AccessSecret);

            var cam = settings.Camera;
            doc.SetNode("ApplicationConfig/CameraConfig/CameraName",   cam.CameraName);
            doc.SetNode("ApplicationConfig/CameraConfig/CameraSerial", cam.CameraSerial);
            doc.SetNode("ApplicationConfig/CameraConfig/CameraIP",     cam.CameraIP);
            doc.SetNode("ApplicationConfig/CameraConfig/Exposure",     cam.Exposure);
            doc.SetNode("ApplicationConfig/CameraConfig/Gain",         cam.Gain);

            var w = settings.WeightReader;
            const string wrcPath = "ApplicationConfig/Machines/MachineConfig/WeightReaderConfig";
            doc.SetNode(wrcPath + "/ComPort",           w.ComPort);
            doc.SetNode(wrcPath + "/BaudRate",          w.BaudRate);
            doc.SetNode(wrcPath + "/Parity",            w.Parity);
            doc.SetNode(wrcPath + "/DataBits",          w.DataBits);
            doc.SetNode(wrcPath + "/StopBits",          w.StopBits);
            doc.SetNode(wrcPath + "/TriggerDelay",      w.TriggerDelay);
            doc.SetNode(wrcPath + "/OnTime",            w.OnTime);
            doc.SetNode(wrcPath + "/ProcessTimeBuffer", w.ProcessTimeBuffer);
            doc.SetNode(wrcPath + "/PreWaitTime",       w.PreWaitTime);
            doc.SetNode(wrcPath + "/PostWaitTime",      w.PostWaitTime);
            doc.SetNode(wrcPath + "/IPAddress",         w.IPAddress);
            doc.SetNode(wrcPath + "/Host",              w.Host);
            doc.SetNode(wrcPath + "/Port",              w.Port);
            doc.SetNode(wrcPath + "/UseSerialPort",     XmlExtensions.BoolText(w.UseSerialPort));
            doc.SetNode(wrcPath + "/UseReject",         XmlExtensions.BoolText(w.UseReject));
            doc.SetNode(wrcPath + "/ModBusTCP",         XmlExtensions.BoolText(w.ModBusTCP));
            doc.SetNode(wrcPath + "/ModBusRejection",   XmlExtensions.BoolText(w.ModBusRejection));
            doc.SetNode(wrcPath + "/ModBusIP",          w.ModBusIP);
            doc.SetNode(wrcPath + "/ModBusPort",        w.ModBusPort);
            doc.SetNode(wrcPath + "/ModBusDeviceId",    w.ModBusDeviceId);
            doc.SetNode(wrcPath + "/ModBusDelay",       w.ModBusDelay);
            doc.SetNode(wrcPath + "/ModBusTimeOut",     w.ModBusTimeout);

            doc.Save(Path);
        }
    }
}
