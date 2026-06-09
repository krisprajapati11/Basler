using System;
using Microsoft.Data.Sqlite;

namespace ConfigEditor.Common
{
    /// <summary>
    /// Tiny helpers used by every DB repository so the call sites stay readable.
    ///
    /// * <see cref="GetStringSafe"/> never returns null and tolerates DBNull.
    /// * <see cref="GetBoolSafe"/> reads SQLite INTEGER 0/1 as bool.
    /// * <see cref="AddText"/> and <see cref="AddBool"/> add typed parameters without
    ///   forcing callers to spell out the parameter type each time.
    /// </summary>
    internal static class SqliteExtensions
    {
        public static string GetStringSafe(this SqliteDataReader r, string column)
        {
            int idx = r.GetOrdinal(column);
            if (r.IsDBNull(idx)) return string.Empty;
            return r.GetString(idx) ?? string.Empty;
        }

        public static string GetStringOrDefault(this SqliteDataReader r, string column, string fallback)
        {
            string value = r.GetStringSafe(column);
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        public static bool GetBoolSafe(this SqliteDataReader r, string column)
        {
            int idx = r.GetOrdinal(column);
            if (r.IsDBNull(idx)) return false;

            // SQLite stores BOOL as INTEGER; some tooling may also write the literal text.
            object value = r.GetValue(idx);
            return value switch
            {
                long l   => l != 0,
                int i    => i != 0,
                bool b   => b,
                string s => string.Equals(s, "true", StringComparison.OrdinalIgnoreCase) || s == "1",
                _        => Convert.ToInt64(value) != 0,
            };
        }

        public static void AddText(this SqliteCommand cmd, string name, string value)
        {
            cmd.Parameters.AddWithValue(name, value ?? string.Empty);
        }

        public static void AddBool(this SqliteCommand cmd, string name, bool value)
        {
            cmd.Parameters.AddWithValue(name, value ? 1 : 0);
        }
    }
}
