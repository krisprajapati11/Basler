using System;
using Microsoft.Data.Sqlite;

using ConfigEditor.Common;
using ConfigEditor.Models;
using ConfigEditor.Services;

namespace ConfigEditor.Repositories
{
    /// <summary>
    /// SQLite-backed repository for the Product Config tab. Persists the
    /// <see cref="WeightDataFile"/> object — a single Default row plus a
    /// list of per-product weight configs.
    ///
    /// Save semantics: INSERT OR REPLACE on Id=1 for Default (UPSERT). The
    /// Weights list is wiped and re-inserted as a transactional unit on every
    /// save so removed grid rows actually disappear.
    /// </summary>
    public class ProductConfigDbRepository
    {
        private readonly DatabaseService _db;

        public ProductConfigDbRepository(DatabaseService db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        /// <summary>True when the Default row exists or there is at least one Weights row.</summary>
        public bool HasData()
            => _db.TableHasRows("ProductDefault") || _db.TableHasRows("ProductWeights");

        public WeightDataFile Load()
        {
            var data = new WeightDataFile();

            using SqliteConnection conn = _db.OpenConnection();

            using (SqliteCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Product, ProductClass, MinWeight, MaxWeight FROM ProductDefault WHERE Id = 1;";
                using SqliteDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    data.Default.Product      = r.GetStringSafe("Product");
                    data.Default.ProductClass = r.GetStringSafe("ProductClass");
                    data.Default.MinWeight    = r.GetStringSafe("MinWeight");
                    data.Default.MaxWeight    = r.GetStringSafe("MaxWeight");
                }
            }

            using (SqliteCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Product, ProductClass, MinWeight, MaxWeight FROM ProductWeights ORDER BY WeightId;";
                using SqliteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    data.Weights.Add(new WeightConfig
                    {
                        Product      = r.GetStringSafe("Product"),
                        ProductClass = r.GetStringSafe("ProductClass"),
                        MinWeight    = r.GetStringSafe("MinWeight"),
                        MaxWeight    = r.GetStringSafe("MaxWeight"),
                    });
                }
            }

            return data;
        }

        public void Save(WeightDataFile data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            using SqliteConnection conn = _db.OpenConnection();
            using SqliteTransaction tx = conn.BeginTransaction();

            // Default row — UPSERT
            using (SqliteCommand cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT OR REPLACE INTO ProductDefault (Id, Product, ProductClass, MinWeight, MaxWeight)
                    VALUES (1, $product, $class, $min, $max);";
                cmd.AddText("$product", data.Default.Product);
                cmd.AddText("$class",   data.Default.ProductClass);
                cmd.AddText("$min",     data.Default.MinWeight);
                cmd.AddText("$max",     data.Default.MaxWeight);
                cmd.ExecuteNonQuery();
            }

            // Weights list — replace-all
            using (SqliteCommand del = conn.CreateCommand())
            {
                del.Transaction = tx;
                del.CommandText = "DELETE FROM ProductWeights;";
                del.ExecuteNonQuery();
            }

            foreach (WeightConfig w in data.Weights)
            {
                using SqliteCommand ins = conn.CreateCommand();
                ins.Transaction = tx;
                ins.CommandText = "INSERT INTO ProductWeights (Product, ProductClass, MinWeight, MaxWeight) VALUES ($p, $c, $mn, $mx);";
                ins.AddText("$p",  w.Product);
                ins.AddText("$c",  w.ProductClass);
                ins.AddText("$mn", w.MinWeight);
                ins.AddText("$mx", w.MaxWeight);
                ins.ExecuteNonQuery();
            }

            tx.Commit();
        }
    }
}
