using System;
using Microsoft.Data.Sqlite;

using ConfigEditor.Common;
using ConfigEditor.Services;

namespace ConfigEditor.Repositories
{
    /// <summary>
    /// SQLite-backed repository for the Camera Config tab's pipeline settings —
    /// raw + cropped image folders, the scan API URL, and the three batch-file
    /// paths that drive the embedding workflow (Docker capture, embedding
    /// generation, and the run script).
    ///
    /// Save semantics: INSERT OR REPLACE on Id=1 (UPSERT) — single row always.
    /// </summary>
    public class CameraConfigDbRepository
    {
        // ---- Default values used when no DB row exists yet ----
        public const string DefaultRawImagePath            = @"D:\ConfigEditor\CapturedImages";
        public const string DefaultCroppedImagePath        = @"D:\ConfigEditor\CroppedImages";
        public const string DefaultScanApiUrl              = "http://localhost:5000/api/scan";
        public const string DefaultDockerCapturingPath     = @"D:\Project\Capture_data_Embedding_main\Capture_data_Embedding\capture.bat";
        public const string DefaultGenerateEmbeddingPath   = @"D:\Project\Prod_Ensemble ONNX Models - Satya\Ensemble ONNX Models - Satya\make_embedding.bat";
        public const string DefaultRunPath                 = @"D:\Project\run.bat";
        public const string DefaultEmbeddingStatusFilePath = @"D:\Project\Prod_Ensemble ONNX Models - Satya\Ensemble ONNX Models - Satya\embeddings and meta_data\embedding_status.txt";
        // Empty by default -- when blank, MindVisionCamera relies on the SDK's BY_SN
        // auto-load. Set this in Camera Settings to point at a specific .config file.
        public const string DefaultMindVisionConfigPath    = "";
        // Empty by default -- when blank, the embedding pipeline skips the
        // post-build run.bat deployment copy. Set this in Camera Settings.
        public const string DefaultTracksureRunBatPath     = "";

        private readonly DatabaseService _db;

        public CameraConfigDbRepository(DatabaseService db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        /// <summary>True when the CameraPipeline row exists.</summary>
        public bool HasData() => _db.TableHasRows("CameraPipeline");

        // ---- Per-field accessors (fall back to defaults when missing/empty) ----

        public string GetRawImagePath()
            => Coalesce(LoadAll().RawImagePath, DefaultRawImagePath);

        public string GetCroppedImagePath()
            => Coalesce(LoadAll().CroppedImagePath, DefaultCroppedImagePath);

        public string GetScanApiUrl()
            => Coalesce(LoadAll().ScanApiUrl, DefaultScanApiUrl);

        public string GetDockerCapturingPath()
            => Coalesce(LoadAll().DockerCapturingPath, DefaultDockerCapturingPath);

        public string GetGenerateEmbeddingPath()
            => Coalesce(LoadAll().GenerateEmbeddingPath, DefaultGenerateEmbeddingPath);

        public string GetRunPath()
            => Coalesce(LoadAll().RunPath, DefaultRunPath);

        public string GetEmbeddingStatusFilePath()
            => Coalesce(LoadAll().EmbeddingStatusFilePath, DefaultEmbeddingStatusFilePath);

        public string GetMindVisionConfigPath()
            => Coalesce(LoadAll().MindVisionConfigPath, DefaultMindVisionConfigPath);

        public string GetTracksureRunBatPath()
            => Coalesce(LoadAll().TracksureRunBatPath, DefaultTracksureRunBatPath);

        /// <summary>Snapshot of the entire row — useful when the caller needs more than one field.</summary>
        public CameraPipelineRow LoadAll()
        {
            using SqliteConnection conn = _db.OpenConnection();
            using SqliteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT RawImagePath, CroppedImagePath, ScanApiUrl,
                       DockerCapturingPath, GenerateEmbeddingPath, RunPath,
                       EmbeddingStatusFilePath, MindVisionConfigPath,
                       TracksureRunBatPath
                FROM   CameraPipeline
                WHERE  Id = 1;";
            using SqliteDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                return new CameraPipelineRow
                {
                    RawImagePath            = r.GetStringSafe("RawImagePath"),
                    CroppedImagePath        = r.GetStringSafe("CroppedImagePath"),
                    ScanApiUrl              = r.GetStringSafe("ScanApiUrl"),
                    DockerCapturingPath     = r.GetStringSafe("DockerCapturingPath"),
                    GenerateEmbeddingPath   = r.GetStringSafe("GenerateEmbeddingPath"),
                    RunPath                 = r.GetStringSafe("RunPath"),
                    EmbeddingStatusFilePath = r.GetStringSafe("EmbeddingStatusFilePath"),
                    MindVisionConfigPath    = r.GetStringSafe("MindVisionConfigPath"),
                    TracksureRunBatPath     = r.GetStringSafe("TracksureRunBatPath"),
                };
            }
            return new CameraPipelineRow();
        }

        /// <summary>UPSERT all nine values into the single CameraPipeline row.</summary>
        public void Save(
            string rawImagePath,
            string croppedImagePath,
            string scanApiUrl,
            string dockerCapturingPath,
            string generateEmbeddingPath,
            string runPath,
            string embeddingStatusFilePath,
            string mindVisionConfigPath,
            string tracksureRunBatPath)
        {
            using SqliteConnection conn = _db.OpenConnection();
            using SqliteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT OR REPLACE INTO CameraPipeline
                    (Id, RawImagePath, CroppedImagePath, ScanApiUrl,
                     DockerCapturingPath, GenerateEmbeddingPath, RunPath,
                     EmbeddingStatusFilePath, MindVisionConfigPath,
                     TracksureRunBatPath)
                VALUES
                    (1, $raw, $crop, $url, $docker, $embed, $run, $status, $mvcfg, $tsrun);";
            cmd.AddText("$raw",    rawImagePath            ?? string.Empty);
            cmd.AddText("$crop",   croppedImagePath        ?? string.Empty);
            cmd.AddText("$url",    scanApiUrl              ?? string.Empty);
            cmd.AddText("$docker", dockerCapturingPath     ?? string.Empty);
            cmd.AddText("$embed",  generateEmbeddingPath   ?? string.Empty);
            cmd.AddText("$run",    runPath                 ?? string.Empty);
            cmd.AddText("$status", embeddingStatusFilePath ?? string.Empty);
            cmd.AddText("$mvcfg",  mindVisionConfigPath    ?? string.Empty);
            cmd.AddText("$tsrun",  tracksureRunBatPath     ?? string.Empty);
            cmd.ExecuteNonQuery();
        }

        private static string Coalesce(string value, string fallback)
            => string.IsNullOrEmpty(value) ? fallback : value;

        /// <summary>Plain DTO for the CameraPipeline row — keeps the API surface tidy.</summary>
        public class CameraPipelineRow
        {
            public string RawImagePath            { get; set; } = "";
            public string CroppedImagePath        { get; set; } = "";
            public string ScanApiUrl              { get; set; } = "";
            public string DockerCapturingPath     { get; set; } = "";
            public string GenerateEmbeddingPath   { get; set; } = "";
            public string RunPath                 { get; set; } = "";
            public string EmbeddingStatusFilePath { get; set; } = "";
            public string MindVisionConfigPath    { get; set; } = "";
            public string TracksureRunBatPath     { get; set; } = "";
        }
    }
}
