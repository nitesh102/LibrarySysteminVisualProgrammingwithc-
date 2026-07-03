using Microsoft.Data.SqlClient;

namespace Libary_Managemenrt_system
{
    public static class DatabaseHelper
    {
        public static string ConnectionString { get; } =
            "Data Source=LAPTOP-LORB2OCR\\SQLEXPRESS;Initial Catalog=LibaryDB;Integrated Security=True;Encrypt=False";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static object NullIfEmpty(string? s)
        {
            return string.IsNullOrWhiteSpace(s) ? DBNull.Value : s.Trim();
        }

        public static object ParseIntOrNull(string? s)
        {
            return int.TryParse(s, out var n) ? n : DBNull.Value;
        }

        public static object ParseDecimalOrNull(string? s)
        {
            return decimal.TryParse(s, out var n) ? n : DBNull.Value;
        }
    }
}
