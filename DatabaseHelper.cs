using System.Data;
using System.Data.SqlClient;

public static class DatabaseHelper
{
    private static string connectionString = @"Server=WENXGJI1FX; Database=Библиотека; Trusted_Connection=True; TrustServerCertificate=True;";

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }

    public static DataTable ExecuteSelect(string query)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            var adapter = new SqlDataAdapter(query, conn);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    public static void ExecuteNonQuery(string query)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Для параметризованных запросов
    public static void ExecuteNonQuery(string query, SqlParameter[] parameters)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddRange(parameters);
                cmd.ExecuteNonQuery();
            }
        }
    }
}