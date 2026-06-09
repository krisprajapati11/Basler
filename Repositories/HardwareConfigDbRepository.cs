using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

using ConfigEditor.Common;
using ConfigEditor.Models;
using ConfigEditor.Services;

namespace ConfigEditor.Repositories
{
    /// <summary>
    /// SQLite-backed repository for the Hardware Config tab. Persists the entire
    /// <see cref="AppSettings"/> object (Company, S3, WeightReader, Camera, Shifts)
    /// in two tables — a wide single-row "HardwareConfig" plus a multi-row "Shifts".
    ///
    /// Save semantics: INSERT OR REPLACE on Id=1 — i.e. UPSERT — so the very first
    /// save and every subsequent save share the same code path. Shifts are wiped
    /// and re-inserted on every save (they are a small grid edited as a whole).
    /// </summary>
    public class HardwareConfigDbRepository
    {
        private readonly DatabaseService _db;

        public HardwareConfigDbRepository(DatabaseService db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        /// <summary>True when HardwareConfig has at least one row.</summary>
        public bool HasData() => _db.TableHasRows("HardwareConfig");

        /// <summary>Load the hardware settings. Returns an empty <see cref="AppSettings"/> when the table is empty.</summary>
        public AppSettings Load()
        {
            var settings = new AppSettings();

            using SqliteConnection conn = _db.OpenConnection();
            using (SqliteCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM HardwareConfig WHERE Id = 1;";
                using SqliteDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    // Company
                    var c = settings.Company;
                    c.CompanyName      = r.GetStringSafe("CompanyName");
                    c.CompanyId        = r.GetStringSafe("CompanyId");
                    c.State            = r.GetStringSafe("State");
                    c.District         = r.GetStringSafe("District");
                    c.Address          = r.GetStringSafe("Address");
                    c.Lat              = r.GetStringSafe("Lat");
                    c.Lon              = r.GetStringSafe("Lon");
                    c.TcpIpAddress     = r.GetStringSafe("TcpIpAddress");
                    c.TcpIpPort        = r.GetStringSafe("TcpIpPort");
                    c.UseTcp           = r.GetBoolSafe("UseTcp");
                    c.IsResetNegated   = r.GetBoolSafe("IsResetNegated");
                    c.CrateResetHour   = r.GetStringSafe("CrateResetHour");
                    c.CrateResetMinute = r.GetStringSafe("CrateResetMinute");

                    // Camera (hardware)
                    var cam = settings.Camera;
                    cam.CameraName   = r.GetStringSafe("CameraName");
                    cam.CameraSerial = r.GetStringSafe("CameraSerial");
                    cam.CameraIP     = r.GetStringSafe("CameraIP");
                    cam.Exposure     = r.GetStringSafe("CameraExposure");
                    cam.Gain         = r.GetStringSafe("CameraGain");

                    // Weight reader
                    var w = settings.WeightReader;
                    w.ComPort           = r.GetStringSafe("ComPort");
                    w.BaudRate          = r.GetStringSafe("BaudRate");
                    w.Parity            = r.GetStringOrDefault("Parity", "Even");
                    w.DataBits          = r.GetStringSafe("DataBits");
                    w.StopBits          = r.GetStringOrDefault("StopBits", "One");
                    w.TriggerDelay      = r.GetStringSafe("TriggerDelay");
                    w.OnTime            = r.GetStringSafe("OnTime");
                    w.ProcessTimeBuffer = r.GetStringSafe("ProcessTimeBuffer");
                    w.PreWaitTime       = r.GetStringSafe("PreWaitTime");
                    w.PostWaitTime      = r.GetStringSafe("PostWaitTime");
                    w.IPAddress         = r.GetStringSafe("IPAddress");
                    w.Host              = r.GetStringSafe("Host");
                    w.Port              = r.GetStringSafe("Port");
                    w.UseSerialPort     = r.GetBoolSafe("UseSerialPort");
                    w.UseReject         = r.GetBoolSafe("UseReject");
                    w.UseModBus         = r.GetBoolSafe("UseModBus");
                    w.ModBusTCP         = r.GetBoolSafe("ModBusTCP");
                    w.ModBusRejection   = r.GetBoolSafe("ModBusRejection");
                    w.ModBusIP          = r.GetStringSafe("ModBusIP");
                    w.ModBusPort        = r.GetStringSafe("ModBusPort");
                    w.ModBusDeviceId    = r.GetStringSafe("ModBusDeviceId");
                    w.ModBusDelay       = r.GetStringSafe("ModBusDelay");
                    w.ModBusTimeout     = r.GetStringSafe("ModBusTimeout");

                    // S3
                    var s3 = settings.S3;
                    s3.UseS3        = r.GetBoolSafe("UseS3");
                    s3.BucketName   = r.GetStringSafe("BucketName");
                    s3.AWSRegion    = r.GetStringSafe("AWSRegion");
                    s3.AccessKey    = r.GetStringSafe("AccessKey");
                    s3.AccessSecret = r.GetStringSafe("AccessSecret");
                }
            }

            // Shifts — separate table
            using (SqliteCommand shiftCmd = conn.CreateCommand())
            {
                shiftCmd.CommandText = "SELECT ShiftName, Start, End FROM Shifts ORDER BY ShiftId;";
                using SqliteDataReader sr = shiftCmd.ExecuteReader();
                while (sr.Read())
                {
                    settings.Shifts.Add(new ShiftInfo
                    {
                        ShiftName = sr.GetStringSafe("ShiftName"),
                        Start     = sr.GetStringSafe("Start"),
                        End       = sr.GetStringSafe("End"),
                    });
                }
            }

            return settings;
        }

        /// <summary>
        /// Persist <paramref name="settings"/> using INSERT OR REPLACE on Id=1.
        /// Shifts are wiped and re-inserted as a single transactional unit.
        /// </summary>
        public void Save(AppSettings settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));

            using SqliteConnection conn = _db.OpenConnection();
            using SqliteTransaction tx = conn.BeginTransaction();

            using (SqliteCommand cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT OR REPLACE INTO HardwareConfig (
                        Id,
                        CompanyName, CompanyId, State, District, Address, Lat, Lon,
                        TcpIpAddress, TcpIpPort, UseTcp, IsResetNegated,
                        CrateResetHour, CrateResetMinute,
                        CameraName, CameraSerial, CameraIP, CameraExposure, CameraGain,
                        ComPort, BaudRate, Parity, DataBits, StopBits,
                        TriggerDelay, OnTime, ProcessTimeBuffer, PreWaitTime, PostWaitTime,
                        IPAddress, Host, Port,
                        UseSerialPort, UseReject, UseModBus, ModBusTCP, ModBusRejection,
                        ModBusIP, ModBusPort, ModBusDeviceId, ModBusDelay, ModBusTimeout,
                        UseS3, BucketName, AWSRegion, AccessKey, AccessSecret
                    ) VALUES (
                        1,
                        $CompanyName, $CompanyId, $State, $District, $Address, $Lat, $Lon,
                        $TcpIpAddress, $TcpIpPort, $UseTcp, $IsResetNegated,
                        $CrateResetHour, $CrateResetMinute,
                        $CameraName, $CameraSerial, $CameraIP, $CameraExposure, $CameraGain,
                        $ComPort, $BaudRate, $Parity, $DataBits, $StopBits,
                        $TriggerDelay, $OnTime, $ProcessTimeBuffer, $PreWaitTime, $PostWaitTime,
                        $IPAddress, $Host, $Port,
                        $UseSerialPort, $UseReject, $UseModBus, $ModBusTCP, $ModBusRejection,
                        $ModBusIP, $ModBusPort, $ModBusDeviceId, $ModBusDelay, $ModBusTimeout,
                        $UseS3, $BucketName, $AWSRegion, $AccessKey, $AccessSecret
                    );";

                var c = settings.Company;
                cmd.AddText("$CompanyName",      c.CompanyName);
                cmd.AddText("$CompanyId",        c.CompanyId);
                cmd.AddText("$State",            c.State);
                cmd.AddText("$District",         c.District);
                cmd.AddText("$Address",          c.Address);
                cmd.AddText("$Lat",              c.Lat);
                cmd.AddText("$Lon",              c.Lon);
                cmd.AddText("$TcpIpAddress",     c.TcpIpAddress);
                cmd.AddText("$TcpIpPort",        c.TcpIpPort);
                cmd.AddBool("$UseTcp",           c.UseTcp);
                cmd.AddBool("$IsResetNegated",   c.IsResetNegated);
                cmd.AddText("$CrateResetHour",   c.CrateResetHour);
                cmd.AddText("$CrateResetMinute", c.CrateResetMinute);

                var cam = settings.Camera;
                cmd.AddText("$CameraName",     cam.CameraName);
                cmd.AddText("$CameraSerial",   cam.CameraSerial);
                cmd.AddText("$CameraIP",       cam.CameraIP);
                cmd.AddText("$CameraExposure", cam.Exposure);
                cmd.AddText("$CameraGain",     cam.Gain);

                var w = settings.WeightReader;
                cmd.AddText("$ComPort",           w.ComPort);
                cmd.AddText("$BaudRate",          w.BaudRate);
                cmd.AddText("$Parity",            string.IsNullOrEmpty(w.Parity) ? "Even" : w.Parity);
                cmd.AddText("$DataBits",          w.DataBits);
                cmd.AddText("$StopBits",          string.IsNullOrEmpty(w.StopBits) ? "One" : w.StopBits);
                cmd.AddText("$TriggerDelay",      w.TriggerDelay);
                cmd.AddText("$OnTime",            w.OnTime);
                cmd.AddText("$ProcessTimeBuffer", w.ProcessTimeBuffer);
                cmd.AddText("$PreWaitTime",       w.PreWaitTime);
                cmd.AddText("$PostWaitTime",      w.PostWaitTime);
                cmd.AddText("$IPAddress",         w.IPAddress);
                cmd.AddText("$Host",              w.Host);
                cmd.AddText("$Port",              w.Port);
                cmd.AddBool("$UseSerialPort",     w.UseSerialPort);
                cmd.AddBool("$UseReject",         w.UseReject);
                cmd.AddBool("$UseModBus",         w.UseModBus);
                cmd.AddBool("$ModBusTCP",         w.ModBusTCP);
                cmd.AddBool("$ModBusRejection",   w.ModBusRejection);
                cmd.AddText("$ModBusIP",          w.ModBusIP);
                cmd.AddText("$ModBusPort",        w.ModBusPort);
                cmd.AddText("$ModBusDeviceId",    w.ModBusDeviceId);
                cmd.AddText("$ModBusDelay",       w.ModBusDelay);
                cmd.AddText("$ModBusTimeout",     w.ModBusTimeout);

                var s3 = settings.S3;
                cmd.AddBool("$UseS3",        s3.UseS3);
                cmd.AddText("$BucketName",   s3.BucketName);
                cmd.AddText("$AWSRegion",    s3.AWSRegion);
                cmd.AddText("$AccessKey",    s3.AccessKey);
                cmd.AddText("$AccessSecret", s3.AccessSecret);

                cmd.ExecuteNonQuery();
            }

            // Shifts: replace-all. Small table edited as a whole on the UI, so simplest is delete+insert.
            using (SqliteCommand del = conn.CreateCommand())
            {
                del.Transaction = tx;
                del.CommandText = "DELETE FROM Shifts;";
                del.ExecuteNonQuery();
            }

            foreach (ShiftInfo si in settings.Shifts ?? new List<ShiftInfo>())
            {
                using SqliteCommand ins = conn.CreateCommand();
                ins.Transaction = tx;
                ins.CommandText = "INSERT INTO Shifts (ShiftName, Start, End) VALUES ($n, $s, $e);";
                ins.AddText("$n", si.ShiftName);
                ins.AddText("$s", si.Start);
                ins.AddText("$e", si.End);
                ins.ExecuteNonQuery();
            }

            tx.Commit();
        }
    }
}
