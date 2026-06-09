using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace ConfigEditor.Services
{
    /// <summary>
    /// Owns the SQLite database file used to persist Hardware / Product / Camera
    /// configuration. Creates the schema lazily so the application boots cleanly
    /// on first run (when the DB file does not yet exist).
    ///
    /// Schema (single-row tables use a fixed primary key of 1 so an UPSERT is
    /// easy to express with INSERT OR REPLACE):
    ///   * HardwareConfig    — Company / S3 / WeightReader / Camera fields (id=1)
    ///   * Shifts            — multi-row child of HardwareConfig
    ///   * ProductDefault    — single-row default WeightConfig (id=1)
    ///   * ProductWeights    — multi-row list of WeightConfig
    ///   * CameraPipeline    — RawImagePath / ScanApiUrl pair (id=1)
    /// </summary>
    public class DatabaseService
    {
        /// <summary>Default database file name.</summary>
        public const string DefaultDbFileName = "ConfigEditor.db";

        /// <summary>Subfolder used inside LocalApplicationData for the default DB location.</summary>
        public const string DefaultFolderName = "TracksureAdmin";

        /// <summary>Absolute path of the SQLite file backing the application.</summary>
        public string DatabasePath { get; }

        /// <summary>ADO.NET-style connection string. Public so repositories can open connections without sharing state.</summary>
        public string ConnectionString { get; }

        /// <summary>
        /// Default ctor — resolves the DB path with the following precedence:
        ///   1. App.config "DatabasePath" key (when non-empty).
        ///   2. <c>%LocalAppData%\TracksureAdmin\ConfigEditor.db</c>.
        /// The old behaviour (bin\Debug\...) is no longer used because that
        /// folder is per-build and gets wiped on Clean / rebuild.
        /// </summary>
        public DatabaseService() : this(ResolveDefaultPath()) { }

        public DatabaseService(string path)
        {
            // Relative paths are resolved against the user's LocalAppData
            // TracksureAdmin folder — never against bin\Debug.
            DatabasePath = System.IO.Path.IsPathRooted(path)
                ? path
                : System.IO.Path.Combine(GetDefaultFolder(), path);

            // Ensure the containing folder exists so SQLite can create the file.
            string? dir = System.IO.Path.GetDirectoryName(DatabasePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            ConnectionString = $"Data Source={DatabasePath}";

            EnsureSchema();
        }

        /// <summary>
        /// Resolve the database path used by the default ctor.
        /// Honour the App.config override first; otherwise fall back to
        /// <c>%LocalAppData%\TracksureAdmin\ConfigEditor.db</c>.
        /// </summary>
        private static string ResolveDefaultPath()
        {
            string? configured = System.Configuration.ConfigurationManager.AppSettings["DatabasePath"];
            if (!string.IsNullOrWhiteSpace(configured))
                return configured.Trim();

            return System.IO.Path.Combine(GetDefaultFolder(), DefaultDbFileName);
        }

        /// <summary>Folder under LocalApplicationData where the DB and any future per-user state live.</summary>
        public static string GetDefaultFolder()
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return System.IO.Path.Combine(root, DefaultFolderName);
        }

        /// <summary>Open and return a ready-to-use connection. Caller must dispose.</summary>
        public SqliteConnection OpenConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Create the tables if they don't exist yet. Safe to call on every startup —
        /// "IF NOT EXISTS" is idempotent.
        /// </summary>
        private void EnsureSchema()
        {
            using SqliteConnection conn = OpenConnection();
            using SqliteCommand cmd = conn.CreateCommand();

            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS HardwareConfig (
                    Id                  INTEGER PRIMARY KEY CHECK (Id = 1),
                    CompanyName         TEXT NOT NULL DEFAULT '',
                    CompanyId           TEXT NOT NULL DEFAULT '',
                    State               TEXT NOT NULL DEFAULT '',
                    District            TEXT NOT NULL DEFAULT '',
                    Address             TEXT NOT NULL DEFAULT '',
                    Lat                 TEXT NOT NULL DEFAULT '',
                    Lon                 TEXT NOT NULL DEFAULT '',
                    TcpIpAddress        TEXT NOT NULL DEFAULT '',
                    TcpIpPort           TEXT NOT NULL DEFAULT '',
                    UseTcp              INTEGER NOT NULL DEFAULT 0,
                    IsResetNegated      INTEGER NOT NULL DEFAULT 0,
                    CrateResetHour      TEXT NOT NULL DEFAULT '',
                    CrateResetMinute    TEXT NOT NULL DEFAULT '',
                    CameraName          TEXT NOT NULL DEFAULT '',
                    CameraSerial        TEXT NOT NULL DEFAULT '',
                    CameraIP            TEXT NOT NULL DEFAULT '',
                    CameraExposure      TEXT NOT NULL DEFAULT '',
                    CameraGain          TEXT NOT NULL DEFAULT '',
                    ComPort             TEXT NOT NULL DEFAULT '',
                    BaudRate            TEXT NOT NULL DEFAULT '',
                    Parity              TEXT NOT NULL DEFAULT 'Even',
                    DataBits            TEXT NOT NULL DEFAULT '',
                    StopBits            TEXT NOT NULL DEFAULT 'One',
                    TriggerDelay        TEXT NOT NULL DEFAULT '',
                    OnTime              TEXT NOT NULL DEFAULT '',
                    ProcessTimeBuffer   TEXT NOT NULL DEFAULT '',
                    PreWaitTime         TEXT NOT NULL DEFAULT '',
                    PostWaitTime        TEXT NOT NULL DEFAULT '',
                    IPAddress           TEXT NOT NULL DEFAULT '',
                    Host                TEXT NOT NULL DEFAULT '',
                    Port                TEXT NOT NULL DEFAULT '',
                    UseSerialPort       INTEGER NOT NULL DEFAULT 0,
                    UseReject           INTEGER NOT NULL DEFAULT 0,
                    UseModBus           INTEGER NOT NULL DEFAULT 0,
                    ModBusTCP           INTEGER NOT NULL DEFAULT 0,
                    ModBusRejection     INTEGER NOT NULL DEFAULT 0,
                    ModBusIP            TEXT NOT NULL DEFAULT '',
                    ModBusPort          TEXT NOT NULL DEFAULT '',
                    ModBusDeviceId      TEXT NOT NULL DEFAULT '',
                    ModBusDelay         TEXT NOT NULL DEFAULT '',
                    ModBusTimeout       TEXT NOT NULL DEFAULT '',
                    UseS3               INTEGER NOT NULL DEFAULT 0,
                    BucketName          TEXT NOT NULL DEFAULT '',
                    AWSRegion           TEXT NOT NULL DEFAULT '',
                    AccessKey           TEXT NOT NULL DEFAULT '',
                    AccessSecret        TEXT NOT NULL DEFAULT ''
                );

                CREATE TABLE IF NOT EXISTS Shifts (
                    ShiftId   INTEGER PRIMARY KEY AUTOINCREMENT,
                    ShiftName TEXT NOT NULL DEFAULT '',
                    Start     TEXT NOT NULL DEFAULT '',
                    End       TEXT NOT NULL DEFAULT ''
                );

                CREATE TABLE IF NOT EXISTS ProductDefault (
                    Id           INTEGER PRIMARY KEY CHECK (Id = 1),
                    Product      TEXT NOT NULL DEFAULT '',
                    ProductClass TEXT NOT NULL DEFAULT '',
                    MinWeight    TEXT NOT NULL DEFAULT '',
                    MaxWeight    TEXT NOT NULL DEFAULT ''
                );

                CREATE TABLE IF NOT EXISTS ProductWeights (
                    WeightId     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Product      TEXT NOT NULL DEFAULT '',
                    ProductClass TEXT NOT NULL DEFAULT '',
                    MinWeight    TEXT NOT NULL DEFAULT '',
                    MaxWeight    TEXT NOT NULL DEFAULT ''
                );

                CREATE TABLE IF NOT EXISTS CameraPipeline (
                    Id                      INTEGER PRIMARY KEY CHECK (Id = 1),
                    RawImagePath            TEXT NOT NULL DEFAULT '',
                    CroppedImagePath        TEXT NOT NULL DEFAULT '',
                    ScanApiUrl              TEXT NOT NULL DEFAULT '',
                    DockerCapturingPath     TEXT NOT NULL DEFAULT '',
                    GenerateEmbeddingPath   TEXT NOT NULL DEFAULT '',
                    RunPath                 TEXT NOT NULL DEFAULT '',
                    EmbeddingStatusFilePath TEXT NOT NULL DEFAULT ''
                );

                CREATE TABLE IF NOT EXISTS CapturedImages (
                    ImageId          INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductClass     TEXT NOT NULL DEFAULT '',
                    ImageName        TEXT NOT NULL DEFAULT '',
                    RawImagePath     TEXT NOT NULL DEFAULT '',
                    CroppedImagePath TEXT NOT NULL DEFAULT '',
                    CapturedDate     TEXT NOT NULL DEFAULT '',
                    CapturedTime     TEXT NOT NULL DEFAULT ''
                );

                CREATE INDEX IF NOT EXISTS idx_CapturedImages_ProductClass
                    ON CapturedImages (ProductClass);
            ";
            cmd.ExecuteNonQuery();

            // ---- Lightweight migrations ----
            // For users who already created a DB with the older schema, we add
            // any columns that didn't exist back then. Each helper is a no-op
            // when the column is already present.
            EnsureColumn(conn, "ProductDefault", "ProductClass",         "TEXT NOT NULL DEFAULT ''");
            EnsureColumn(conn, "ProductWeights", "ProductClass",         "TEXT NOT NULL DEFAULT ''");
            EnsureColumn(conn, "CameraPipeline", "CroppedImagePath",       "TEXT NOT NULL DEFAULT ''");
            EnsureColumn(conn, "CameraPipeline", "DockerCapturingPath",    "TEXT NOT NULL DEFAULT ''");
            EnsureColumn(conn, "CameraPipeline", "GenerateEmbeddingPath",  "TEXT NOT NULL DEFAULT ''");
            EnsureColumn(conn, "CameraPipeline", "RunPath",                "TEXT NOT NULL DEFAULT ''");
            EnsureColumn(conn, "CameraPipeline", "EmbeddingStatusFilePath","TEXT NOT NULL DEFAULT ''");
            // Operator-editable path to the MindVision Viewer's saved <SN>-Group0.config
            // file. When set, MindVisionCamera passes it to CameraReadParameterFromFile
            // so the live capture inherits the colour tone / mirror flag from the Viewer.
            EnsureColumn(conn, "CameraPipeline", "MindVisionConfigPath",   "TEXT NOT NULL DEFAULT ''");
            // Destination path where the embedding pipeline copies the latest
            // run.bat after a successful Generate Embedding -- typically points
            // at the production Tracksure deployment folder so the next launch
            // of the production app picks up the refreshed run script.
            EnsureColumn(conn, "CameraPipeline", "TracksureRunBatPath",    "TEXT NOT NULL DEFAULT ''");

            // ---- Canonical product seeding ----
            // Insert the shipped product list into ProductWeights. The seeder
            // is additive and idempotent: each row is only inserted if its
            // ProductClass isn't already present, so user-added rows are kept
            // intact and re-launching the app never duplicates entries.
            SeedDefaultProducts(conn);
        }

        /// <summary>
        /// SQLite's ALTER TABLE has no IF NOT EXISTS for columns. We probe with
        /// <c>PRAGMA table_info</c> and only issue the ALTER when the column is
        /// genuinely missing — safe to call on every startup.
        /// </summary>
        private static void EnsureColumn(SqliteConnection conn, string table, string column, string typeAndConstraints)
        {
            using SqliteCommand probe = conn.CreateCommand();
            probe.CommandText = $"PRAGMA table_info({table});";
            using SqliteDataReader r = probe.ExecuteReader();
            while (r.Read())
            {
                // table_info columns: cid, name, type, notnull, dflt_value, pk
                string name = r.GetString(1);
                if (string.Equals(name, column, StringComparison.OrdinalIgnoreCase))
                    return; // already present
            }
            r.Close();

            using SqliteCommand alter = conn.CreateCommand();
            alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {typeAndConstraints};";
            alter.ExecuteNonQuery();
        }

        /// <summary>
        /// Canonical product list shipped with the app. Used to populate the
        /// ProductWeights table on a fresh install so the user isn't faced with
        /// an empty grid. The Product Name is derived from the Product Class by
        /// replacing underscores with spaces; weight ranges were pre-generated
        /// with a 100–300 g spread per product (min ∈ [13700, 14000],
        /// max ∈ [14000, 14250]) and frozen as constants so every install gets
        /// the same starting numbers.
        /// </summary>
        private static readonly (string Product, string ProductClass, int Min, int Max)[] DefaultProducts =
        {
            ("FULL CREAM MILK 130ml",    "FULL_CREAM_MILK_130ml",    13890, 14000),
            ("FULL CREAM MILK 200ml",    "FULL_CREAM_MILK_200ml",    13958, 14191),
            ("FULL CREAM MILK 250ml",    "FULL_CREAM_MILK_250ml",    13773, 14000),
            ("FULL CREAM MILK 500ml",    "FULL_CREAM_MILK_500ml",    13936, 14037),
            ("FULL CREAM MILK 1000ml",   "FULL_CREAM_MILK_1000ml",   13707, 14000),
            ("FULL CREAM MILK 2000ml",   "FULL_CREAM_MILK_2000ml",   13783, 14019),
            ("FULL CREAM MILK 5500ml",   "FULL_CREAM_MILK_5500ml",   13864, 14006),
            ("STANDARDISED MILK 140ml",  "STANDARDISED_MILK_140ml",  13916, 14142),
            ("STANDARDISED MILK 230ml",  "STANDARDISED_MILK_230ml",  13938, 14153),
            ("STANDARDISED MILK 475ml",  "STANDARDISED_MILK_475ml",  13913, 14039),
            ("STANDARDISED MILK 500ml",  "STANDARDISED_MILK_500ml",  13940, 14140),
            ("STANDARDISED MILK 950ml",  "STANDARDISED_MILK_950ml",  13784, 14000),
            ("STANDARDISED MILK 1000ml", "STANDARDISED_MILK_1000ml", 13908, 14174),
            ("STANDARDISED MILK 5000ml", "STANDARDISED_MILK_5000ml", 13876, 14000),
            ("COW MILK 180ml",           "COW_MILK_180ml",           13929, 14083),
            ("COW MILK 425ml",           "COW_MILK_425ml",           13840, 14000),
            ("COW MILK 500ml",           "COW_MILK_500ml",           13934, 14050),
            ("COW MILK 1000ml",          "COW_MILK_1000ml",          13914, 14086),
            ("COW MILK 5500ml",          "COW_MILK_5500ml",          13997, 14120),
            ("TONED MILK 160ml",         "TONED_MILK_160ml",         13725, 14000),
            ("TONED MILK 450ml",         "TONED_MILK_450ml",         13765, 14000),
            ("TONED MILK 500ml",         "TONED_MILK_500ml",         13702, 14000),
            ("TONED MILK 1000ml",        "TONED_MILK_1000ml",        13833, 14024),
            ("CURD 180ml",               "CURD_180ml",               13736, 14000),
            ("CURD 500ml",               "CURD_500ml",               13907, 14134),
            ("CURD 1000ml",              "CURD_1000ml",              13982, 14100),
            ("CURD 5500ml",              "CURD_5500ml",              13963, 14139),
            ("Other",                    "Other",                    13720, 14000),
        };

        /// <summary>
        /// Seed the ProductWeights table with the canonical product list.
        /// Idempotent: each canonical row is inserted only when no row with
        /// the same <c>ProductClass</c> already exists, so user-added rows
        /// are preserved across launches and we never produce duplicates.
        ///
        /// Side effect: if the user deletes one of the canonical rows it
        /// will reappear on the next launch. That's a deliberate trade-off
        /// for now — keeps the seeder simple and matches the "abhi data
        /// insert krdo" intent of the original request. If unwanted later,
        /// gate this behind a one-row marker in an AppMeta table.
        /// </summary>
        private static void SeedDefaultProducts(SqliteConnection conn)
        {
            // Pull the set of classes already present so we can skip them
            // without round-tripping a SELECT per product.
            var present = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (SqliteCommand probe = conn.CreateCommand())
            {
                probe.CommandText = "SELECT ProductClass FROM ProductWeights;";
                using SqliteDataReader r = probe.ExecuteReader();
                while (r.Read())
                {
                    if (!r.IsDBNull(0))
                        present.Add(r.GetString(0));
                }
            }

            using SqliteTransaction tx = conn.BeginTransaction();
            foreach ((string product, string productClass, int min, int max) in DefaultProducts)
            {
                if (present.Contains(productClass)) continue;

                using SqliteCommand ins = conn.CreateCommand();
                ins.Transaction = tx;
                ins.CommandText = @"
                    INSERT INTO ProductWeights (Product, ProductClass, MinWeight, MaxWeight)
                    VALUES ($p, $c, $mn, $mx);";
                ins.Parameters.AddWithValue("$p",  product);
                ins.Parameters.AddWithValue("$c",  productClass);
                ins.Parameters.AddWithValue("$mn", min.ToString());
                ins.Parameters.AddWithValue("$mx", max.ToString());
                ins.ExecuteNonQuery();
            }
            tx.Commit();
        }

        /// <summary>Convenience helper — true if there is at least one row in <paramref name="table"/>.</summary>
        public bool TableHasRows(string table)
        {
            using SqliteConnection conn = OpenConnection();
            using SqliteCommand cmd = conn.CreateCommand();
            // Identifier comes from a constant set of trusted strings used by repositories — not user input.
            cmd.CommandText = $"SELECT COUNT(1) FROM {table};";
            object? raw = cmd.ExecuteScalar();
            long count = raw is null ? 0L : Convert.ToInt64(raw);
            return count > 0;
        }
    }
}
