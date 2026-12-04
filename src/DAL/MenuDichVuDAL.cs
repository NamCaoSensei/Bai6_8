using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL;

public class MenuDichVuDAL
{
    public List<MenuDichVuDTO> GetAll(string? loaiDV = null, string? tuKhoa = null)
    {
        var list = new List<MenuDichVuDTO>();

        const string sql = @"
            SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
            FROM MenuDichVu
            WHERE (@LoaiDV IS NULL OR LoaiDV = @LoaiDV)
              AND (@TuKhoa IS NULL OR TenDV LIKE N'%' + @TuKhoa + N'%')
            ORDER BY
                CASE LoaiDV
                    WHEN N'Đồ uống' THEN 1
                    WHEN N'Đồ ăn' THEN 2
                    ELSE 3
                END,
                TenDV ASC;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@LoaiDV", string.IsNullOrWhiteSpace(loaiDV) ? DBNull.Value : loaiDV);
        cmd.Parameters.AddWithValue("@TuKhoa", string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim());
        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new MenuDichVuDTO
            {
                MaDV = reader.GetInt32(0),
                TenDV = reader.GetString(1),
                LoaiDV = reader.GetString(2),
                DonGia = reader.GetDecimal(3),
                TonKho = reader.GetInt32(4)
            });
        }

        return list;
    }

    public MenuDichVuDTO? GetById(int maDV)
    {
        const string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu WHERE MaDV = @MaDV;";
        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new MenuDichVuDTO
        {
            MaDV = reader.GetInt32(0),
            TenDV = reader.GetString(1),
            LoaiDV = reader.GetString(2),
            DonGia = reader.GetDecimal(3),
            TonKho = reader.GetInt32(4)
        };
    }

    public int Insert(MenuDichVuDTO item)
    {
        const string sql = @"
            INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho)
            OUTPUT INSERTED.MaDV
            VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho);";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TenDV", item.TenDV);
        cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV);
        cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
        cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
        conn.Open();

        return (int)cmd.ExecuteScalar()!;
    }

    public bool Update(MenuDichVuDTO item)
    {
        const string sql = @"
            UPDATE MenuDichVu
            SET TenDV = @TenDV,
                LoaiDV = @LoaiDV,
                DonGia = @DonGia,
                TonKho = @TonKho
            WHERE MaDV = @MaDV;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TenDV", item.TenDV);
        cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV);
        cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
        cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
        cmd.Parameters.AddWithValue("@MaDV", item.MaDV);
        conn.Open();

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool NhapThemKho(int maDV, int soLuongNhap)
    {
        const string sql = @"
            UPDATE MenuDichVu
            SET TonKho = TonKho + @SoLuongNhap
            WHERE MaDV = @MaDV;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@SoLuongNhap", soLuongNhap);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        conn.Open();

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool IsReferencedInInvoices(int maDV)
    {
        const string sql = "SELECT COUNT(1) FROM ChiTietHoaDon WHERE MaDV = @MaDV;";
        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        conn.Open();

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public bool Delete(int maDV)
    {
        const string sql = "DELETE FROM MenuDichVu WHERE MaDV = @MaDV;";
        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        conn.Open();

        return cmd.ExecuteNonQuery() > 0;
    }
}
