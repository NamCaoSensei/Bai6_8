using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL;

public static class DBConnection
{
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_connectionString))
                return _connectionString;

            _connectionString = LoadConnectionString();
            return _connectionString;
        }
        set => _connectionString = value;
    }

    private static string LoadConnectionString()
    {
        // Cho phép cấu hình linh hoạt qua file dbconfig.json đặt cạnh file .exe nếu cần
        try
        {
            string configPath = Path.Combine(AppContext.BaseDirectory, "dbconfig.json");
            if (File.Exists(configPath))
            {
                using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(configPath));
                if (doc.RootElement.TryGetProperty("ConnectionString", out JsonElement csEl))
                {
                    string? cs = csEl.GetString();
                    if (!string.IsNullOrWhiteSpace(cs))
                        return cs;
                }
            }
        }
        catch
        {
            // Bỏ qua nếu file cấu hình không hợp lệ, dùng chuỗi kết nối mặc định
        }

        // Chuỗi kết nối mặc định tới SQL Server Express trên máy local
        return @"Server=.\SQLEXPRESS;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;";
    }

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    public static bool TestConnection(out string errorMessage)
    {
        try
        {
            using SqlConnection conn = GetConnection();
            conn.Open();
            errorMessage = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }
}
