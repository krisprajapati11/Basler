using System;
using System.Configuration;

namespace ConfigEditor.Services
{
    /// <summary>
    /// Reads and writes user-configurable camera-pipeline settings via the
    /// application's <c>appSettings</c> section (App.config at design time,
    /// ConfigEditor.exe.config at runtime).
    ///
    /// Keys handled:
    ///   * <c>RawImagePath</c> -- root folder where the camera dumps triggered frames.
    ///   * <c>ScanApiUrl</c>   -- endpoint POSTed to with each captured frame.
    ///
    /// If a key is missing the corresponding <c>Default*</c> constant is returned
    /// so the app boots cleanly on first run.
    /// </summary>
    public class AppConfigService
    {
        // Key names -- kept here so any drift between App.config and code is centralised.
        private const string KeyRawImagePath  = "RawImagePath";
        private const string KeyScanApiUrl    = "ScanApiUrl";
        private const string KeyAdminUsername = "AdminUsername";
        private const string KeyAdminPassword = "AdminPassword";
        private const string KeyDatabasePath  = "DatabasePath";

        // Safe defaults. Used when the key is absent from App.config.
        public const string DefaultRawImagePath  = @"D:\ConfigEditor\CapturedImages";
        public const string DefaultScanApiUrl    = "http://localhost:5000/api/scan";
        public const string DefaultAdminUsername = "Tracksure Admin";
        public const string DefaultAdminPassword = "Admin@123";

        public string RawImagePath
        {
            get => GetOrDefault(KeyRawImagePath, DefaultRawImagePath);
            set => Set(KeyRawImagePath, value);
        }

        public string ScanApiUrl
        {
            get => GetOrDefault(KeyScanApiUrl, DefaultScanApiUrl);
            set => Set(KeyScanApiUrl, value);
        }

        /// <summary>Admin username read from App.config (key <c>AdminUsername</c>). Falls back to the default constant.</summary>
        public string AdminUsername => GetOrDefault(KeyAdminUsername, DefaultAdminUsername);

        /// <summary>
        /// Admin password read from App.config (key <c>AdminPassword</c>). Falls back to the default constant.
        /// Stored as plain text by design — see App.config comment for the rationale and rotation procedure.
        /// </summary>
        public string AdminPassword => GetOrDefault(KeyAdminPassword, DefaultAdminPassword);

        /// <summary>
        /// Optional override path for the SQLite database file. Returns null
        /// or empty when the user wants to use the default location managed
        /// by <c>DatabaseService</c> (%LocalAppData%\TracksureAdmin\ConfigEditor.db).
        /// </summary>
        public string DatabasePathOverride
            => ConfigurationManager.AppSettings[KeyDatabasePath] ?? string.Empty;

        private static string GetOrDefault(string key, string fallback)
        {
            string value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        /// <summary>
        /// Persist <paramref name="value"/> for <paramref name="key"/> into the
        /// exe.config and refresh the in-memory appSettings section so subsequent
        /// reads see the new value within the same process lifetime.
        /// </summary>
        private static void Set(string key, string value)
        {
            Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            if (cfg.AppSettings.Settings[key] == null)
                cfg.AppSettings.Settings.Add(key, value ?? string.Empty);
            else
                cfg.AppSettings.Settings[key].Value = value ?? string.Empty;

            cfg.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
    }
}
