using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL;

public class BanBidaDAL
{
    /// <summary>
    /// Lấy danh sách tất cả bàn bida kèm thông tin hóa đơn đang mở (nếu bàn đang chơi)
    /// để hiển thị sơ đồ bàn trực quan và đồng hồ đếm giờ thời gian thực.
    /// </summary>
    public List<BanBidaDTO> GetAllTables()
    {
        var list = new List<BanBidaDTO>();

        const string sql = @"
            SELECT
                b.MaBan,
                b.TenBan,
                b.LoaiBan,
                b.GiaTheoGio,
                b.TrangThai,
                hd.MaHD AS MaHDHienTai,
                hd.GioBatDau AS GioBatDauHienTai
            FROM BanBida b
            OUTER APPLY (
                SELECT TOP 1 h.MaHD, h.GioBatDau
                FROM HoaDon h
                WHERE h.MaBan = b.MaBan AND h.TrangThai = 0
                ORDER BY h.GioBatDau DESC
            ) hd
            ORDER BY b.MaBan ASC;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new BanBidaDTO
            {
                MaBan = reader.GetInt32(0),
                TenBan = reader.GetString(1),
                LoaiBan = reader.GetString(2),
                GiaTheoGio = reader.GetDecimal(3),
                TrangThai = reader.GetString(4),
                MaHDHienTai = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                GioBatDauHienTai = reader.IsDBNull(6) ? null : reader.GetDateTime(6)
            });
        }

        return list;
    }

    public BanBidaDTO? GetById(int maBan)
    {
        const string sql = @"
            SELECT
                b.MaBan,
                b.TenBan,
                b.LoaiBan,
                b.GiaTheoGio,
                b.TrangThai,
                hd.MaHD AS MaHDHienTai,
                hd.GioBatDau AS GioBatDauHienTai
            FROM BanBida b
            OUTER APPLY (
                SELECT TOP 1 h.MaHD, h.GioBatDau
                FROM HoaDon h
                WHERE h.MaBan = b.MaBan AND h.TrangThai = 0
                ORDER BY h.GioBatDau DESC
            ) hd
            WHERE b.MaBan = @MaBan;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaBan", maBan);
        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new BanBidaDTO
        {
            MaBan = reader.GetInt32(0),
            TenBan = reader.GetString(1),
            LoaiBan = reader.GetString(2),
            GiaTheoGio = reader.GetDecimal(3),
            TrangThai = reader.GetString(4),
            MaHDHienTai = reader.IsDBNull(5) ? null : reader.GetInt32(5),
            GioBatDauHienTai = reader.IsDBNull(6) ? null : reader.GetDateTime(6)
        };
    }

    public List<BanBidaDTO> GetEmptyTables()
    {
        var list = new List<BanBidaDTO>();

        const string sql = @"
            SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai
            FROM BanBida
            WHERE TrangThai = N'Trống'
            ORDER BY MaBan ASC;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new BanBidaDTO
            {
                MaBan = reader.GetInt32(0),
                TenBan = reader.GetString(1),
                LoaiBan = reader.GetString(2),
                GiaTheoGio = reader.GetDecimal(3),
                TrangThai = reader.GetString(4)
            });
        }

        return list;
    }

    public int Insert(BanBidaDTO ban)
    {
        const string sql = @"
            INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai)
            OUTPUT INSERTED.MaBan
            VALUES (@TenBan, @LoaiBan, @GiaTheoGio, @TrangThai);";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TenBan", ban.TenBan);
        cmd.Parameters.AddWithValue("@LoaiBan", ban.LoaiBan);
        cmd.Parameters.AddWithValue("@GiaTheoGio", ban.GiaTheoGio);
        cmd.Parameters.AddWithValue("@TrangThai", ban.TrangThai);
        conn.Open();

        return (int)cmd.ExecuteScalar()!;
    }

    public bool Update(BanBidaDTO ban)
    {
        const string sql = @"
            UPDATE BanBida
            SET TenBan = @TenBan,
                LoaiBan = @LoaiBan,
                GiaTheoGio = @GiaTheoGio,
                TrangThai = @TrangThai
            WHERE MaBan = @MaBan;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TenBan", ban.TenBan);
        cmd.Parameters.AddWithValue("@LoaiBan", ban.LoaiBan);
        cmd.Parameters.AddWithValue("@GiaTheoGio", ban.GiaTheoGio);
        cmd.Parameters.AddWithValue("@TrangThai", ban.TrangThai);
        cmd.Parameters.AddWithValue("@MaBan", ban.MaBan);
        conn.Open();

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool UpdateStatus(int maBan, string trangThai)
    {
        const string sql = @"
            UPDATE BanBida
            SET TrangThai = @TrangThai
            WHERE MaBan = @MaBan;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TrangThai", trangThai);
        cmd.Parameters.AddWithValue("@MaBan", maBan);
        conn.Open();

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool HasAnyInvoice(int maBan)
    {
        const string sql = "SELECT COUNT(1) FROM HoaDon WHERE MaBan = @MaBan;";
        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaBan", maBan);
        conn.Open();

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public bool Delete(int maBan)
    {
        const string sql = "DELETE FROM BanBida WHERE MaBan = @MaBan;";
        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaBan", maBan);
        conn.Open();

        return cmd.ExecuteNonQuery() > 0;
    }
}
