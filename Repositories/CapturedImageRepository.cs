using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

using ConfigEditor.Common;
using ConfigEditor.Models;
using ConfigEditor.Services;

namespace ConfigEditor.Repositories
{
    /// <summary>
    /// SQLite-backed repository for the CapturedImages table. Every time the
    /// camera pipeline successfully writes a raw + cropped frame pair, a row
    /// is inserted here so the operator gets a permanent history of captures
    /// keyed by product class.
    /// </summary>
    public class CapturedImageRepository
    {
        private readonly DatabaseService _db;

        public CapturedImageRepository(DatabaseService db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        /// <summary>Insert a new capture row. Returns the new ImageId.</summary>
        public long Insert(CapturedImage img)
        {
            if (img == null) throw new ArgumentNullException(nameof(img));

            using SqliteConnection conn = _db.OpenConnection();
            using SqliteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO CapturedImages
                    (ProductClass, ImageName, RawImagePath, CroppedImagePath, CapturedDate, CapturedTime)
                VALUES
                    ($pc, $name, $raw, $crop, $date, $time);
                SELECT last_insert_rowid();";
            cmd.AddText("$pc",   img.ProductClass);
            cmd.AddText("$name", img.ImageName);
            cmd.AddText("$raw",  img.RawImagePath);
            cmd.AddText("$crop", img.CroppedImagePath);
            cmd.AddText("$date", img.CapturedDate);
            cmd.AddText("$time", img.CapturedTime);

            object? raw = cmd.ExecuteScalar();
            long id = raw is null ? 0L : Convert.ToInt64(raw);
            img.Id = id;
            return id;
        }

        /// <summary>
        /// Return every capture for <paramref name="productClass"/>, newest first.
        /// Newest-first is what the operator usually wants — the most recent shot
        /// is the one they need to verify.
        /// </summary>
        public List<CapturedImage> ListByProductClass(string productClass)
        {
            var rows = new List<CapturedImage>();
            if (string.IsNullOrEmpty(productClass)) return rows;

            using SqliteConnection conn = _db.OpenConnection();
            using SqliteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT ImageId, ProductClass, ImageName, RawImagePath, CroppedImagePath, CapturedDate, CapturedTime
                FROM   CapturedImages
                WHERE  ProductClass = $pc
                ORDER BY ImageId DESC;";
            cmd.AddText("$pc", productClass);

            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                rows.Add(new CapturedImage
                {
                    Id               = r.GetInt64(0),
                    ProductClass     = r.GetStringSafe("ProductClass"),
                    ImageName        = r.GetStringSafe("ImageName"),
                    RawImagePath     = r.GetStringSafe("RawImagePath"),
                    CroppedImagePath = r.GetStringSafe("CroppedImagePath"),
                    CapturedDate     = r.GetStringSafe("CapturedDate"),
                    CapturedTime     = r.GetStringSafe("CapturedTime"),
                });
            }
            return rows;
        }

        /// <summary>
        /// Delete every capture row whose ImageId is in <paramref name="ids"/>.
        /// Returns the number of rows actually removed. Callers are expected to
        /// delete the corresponding raw / cropped image files on disk separately
        /// -- this method only owns the DB row.
        ///
        /// Implementation: builds an IN-clause with parameterised values, all
        /// inside a single transaction so a partial failure doesn't leave the
        /// table half-deleted.
        /// </summary>
        public int DeleteByIds(System.Collections.Generic.IEnumerable<long> ids)
        {
            if (ids == null) return 0;
            var idList = new List<long>();
            foreach (long id in ids) if (id > 0) idList.Add(id);
            if (idList.Count == 0) return 0;

            using SqliteConnection conn = _db.OpenConnection();
            using SqliteTransaction tx  = conn.BeginTransaction();
            using SqliteCommand cmd     = conn.CreateCommand();
            cmd.Transaction = tx;

            // Parameter names $id0, $id1, ... built dynamically; values bind via
            // AddText below. This is safe because the names are constants from
            // our own code -- no user input ever flows into the SQL string.
            var names = new List<string>(idList.Count);
            for (int i = 0; i < idList.Count; i++)
            {
                string p = $"$id{i}";
                names.Add(p);
                cmd.Parameters.AddWithValue(p, idList[i]);
            }
            cmd.CommandText = "DELETE FROM CapturedImages WHERE ImageId IN (" +
                              string.Join(",", names) + ");";

            int affected = cmd.ExecuteNonQuery();
            tx.Commit();
            return affected;
        }

        /// <summary>Return every capture across all products, newest first.</summary>
        public List<CapturedImage> ListAll()
        {
            var rows = new List<CapturedImage>();
            using SqliteConnection conn = _db.OpenConnection();
            using SqliteCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT ImageId, ProductClass, ImageName, RawImagePath, CroppedImagePath, CapturedDate, CapturedTime
                FROM   CapturedImages
                ORDER BY ImageId DESC;";
            using SqliteDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                rows.Add(new CapturedImage
                {
                    Id               = r.GetInt64(0),
                    ProductClass     = r.GetStringSafe("ProductClass"),
                    ImageName        = r.GetStringSafe("ImageName"),
                    RawImagePath     = r.GetStringSafe("RawImagePath"),
                    CroppedImagePath = r.GetStringSafe("CroppedImagePath"),
                    CapturedDate     = r.GetStringSafe("CapturedDate"),
                    CapturedTime     = r.GetStringSafe("CapturedTime"),
                });
            }
            return rows;
        }
    }
}
