using System.Data;
using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL;

public class ThongKeDAL
{
    /// <summary>
    /// Thẻ KPI tổng quan: Tổng doanh thu, Tổng tiền giờ chơi, Tổng tiền dịch vụ, Số lượt khách.
    /// </summary>
    public KpiThongKeDTO GetKpiTongQuan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        const string sql = @"
            SELECT
                ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongDoanhThu,
                ISNULL(SUM(hd.TienGioChoi), 0) AS TongTienGioChoi,
                ISNULL(SUM(hd.TienDichVu), 0) AS TongTienDichVu,
                ISNULL(SUM(hd.GiamGia), 0) AS TongGiamGia,
                COUNT(hd.MaHD) AS SoLuotKhach
            FROM HoaDon hd
            INNER JOIN BanBida b ON hd.MaBan = b.MaBan
            WHERE hd.TrangThai = 1
              AND hd.GioKetThuc >= @TuNgay
              AND hd.GioKetThuc < @DenNgayExclusive
              AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan);";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        cmd.Parameters.AddWithValue("@DenNgayExclusive", denNgay.Date.AddDays(1));
        cmd.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        if (!reader.Read())
            return new KpiThongKeDTO();

        return new KpiThongKeDTO
        {
            TongDoanhThu = reader.GetDecimal(0),
            TongTienGioChoi = reader.GetDecimal(1),
            TongTienDichVu = reader.GetDecimal(2),
            TongGiamGia = reader.GetDecimal(3),
            SoLuotKhach = reader.GetInt32(4)
        };
    }

    /// <summary>
    /// Bảng thống kê doanh thu chi tiết theo từng ngày (Tiền giờ vs. Dịch vụ).
    /// </summary>
    public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        const string sql = @"
            SELECT
                CAST(hd.GioKetThuc AS DATE) AS Ngay,
                COUNT(hd.MaHD) AS SoHoaDon,
                ISNULL(SUM(hd.TienGioChoi), 0) AS TienGioChoi,
                ISNULL(SUM(hd.TienDichVu), 0) AS TienDichVu,
                ISNULL(SUM(hd.GiamGia), 0) AS GiamGia,
                ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongDoanhThu
            FROM HoaDon hd
            INNER JOIN BanBida b ON hd.MaBan = b.MaBan
            WHERE hd.TrangThai = 1
              AND hd.GioKetThuc >= @TuNgay
              AND hd.GioKetThuc < @DenNgayExclusive
              AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
            GROUP BY CAST(hd.GioKetThuc AS DATE)
            ORDER BY Ngay ASC;";

        var dt = new DataTable("DoanhThuTheoNgay");
        using SqlConnection conn = DBConnection.GetConnection();
        using var adapter = new SqlDataAdapter(sql, conn);
        adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        adapter.SelectCommand.Parameters.AddWithValue("@DenNgayExclusive", denNgay.Date.AddDays(1));
        adapter.SelectCommand.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        adapter.Fill(dt);
        return dt;
    }

    /// <summary>
    /// Tỷ trọng doanh thu theo loại bàn (Pool, Carom, Snooker) cho biểu đồ tròn.
    /// </summary>
    public DataTable GetTyTrongTheoLoaiBan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        const string sql = @"
            SELECT
                b.LoaiBan,
                COUNT(DISTINCT b.MaBan) AS SoBan,
                COUNT(hd.MaHD) AS SoLuotMo,
                ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongDoanhThu
            FROM HoaDon hd
            INNER JOIN BanBida b ON hd.MaBan = b.MaBan
            WHERE hd.TrangThai = 1
              AND hd.GioKetThuc >= @TuNgay
              AND hd.GioKetThuc < @DenNgayExclusive
              AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
            GROUP BY b.LoaiBan
            ORDER BY TongDoanhThu DESC;";

        var dt = new DataTable("TyTrongLoaiBan");
        using SqlConnection conn = DBConnection.GetConnection();
        using var adapter = new SqlDataAdapter(sql, conn);
        adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        adapter.SelectCommand.Parameters.AddWithValue("@DenNgayExclusive", denNgay.Date.AddDays(1));
        adapter.SelectCommand.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        adapter.Fill(dt);
        return dt;
    }

    /// <summary>
    /// Hiệu suất khai thác từng bàn Bida (MaBan, TenBan, LoaiBan, SoLuotMo, TongGioChoi, DoanhThu).
    /// </summary>
    public DataTable GetHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        const string sql = @"
            SELECT
                b.MaBan,
                b.TenBan,
                b.LoaiBan,
                COUNT(hd.MaHD) AS SoLuotMo,
                CAST(ROUND(ISNULL(SUM(DATEDIFF(MINUTE, hd.GioBatDau, hd.GioKetThuc)) / 60.0, 0), 2) AS DECIMAL(10,2)) AS TongGioChoi,
                ISNULL(SUM(hd.TienGioChoi), 0) AS DoanhThuGio,
                ISNULL(SUM(hd.TienDichVu), 0) AS DoanhThuDichVu,
                ISNULL(SUM(hd.GiamGia), 0) AS GiamGia,
                ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongCong
            FROM BanBida b
            LEFT JOIN HoaDon hd
                ON b.MaBan = hd.MaBan
               AND hd.TrangThai = 1
               AND hd.GioKetThuc >= @TuNgay
               AND hd.GioKetThuc < @DenNgayExclusive
            WHERE (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
            GROUP BY b.MaBan, b.TenBan, b.LoaiBan
            ORDER BY TongCong DESC, b.MaBan ASC;";

        var dt = new DataTable("HieuSuatTungBan");
        using SqlConnection conn = DBConnection.GetConnection();
        using var adapter = new SqlDataAdapter(sql, conn);
        adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        adapter.SelectCommand.Parameters.AddWithValue("@DenNgayExclusive", denNgay.Date.AddDays(1));
        adapter.SelectCommand.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        adapter.Fill(dt);
        return dt;
    }

    /// <summary>
    /// Phân bổ số lượng hóa đơn mở theo khung giờ vàng:
    /// Sáng (08h-12h), Chiều (12h-18h), Tối (18h-24h), Đêm (00h-08h nếu có).
    /// </summary>
    public DataTable GetLuotKhachTheoKhungGio(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        const string sql = @"
            WITH KhungGioChuan AS (
                SELECT 1 AS ThuTu, N'Sáng (08h-12h)' AS KhungGio
                UNION ALL SELECT 2, N'Chiều (12h-18h)'
                UNION ALL SELECT 3, N'Tối (18h-24h)'
                UNION ALL SELECT 4, N'Đêm (00h-08h)'
            ),
            DuLieu AS (
                SELECT
                    CASE
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 8  AND DATEPART(HOUR, hd.GioBatDau) < 12 THEN 1
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 12 AND DATEPART(HOUR, hd.GioBatDau) < 18 THEN 2
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 18 AND DATEPART(HOUR, hd.GioBatDau) <= 23 THEN 3
                        ELSE 4
                    END AS ThuTu,
                    COUNT(hd.MaHD) AS SoLuotMo,
                    ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS DoanhThu
                FROM HoaDon hd
                INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                WHERE hd.TrangThai = 1
                  AND hd.GioKetThuc >= @TuNgay
                  AND hd.GioKetThuc < @DenNgayExclusive
                  AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
                GROUP BY
                    CASE
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 8  AND DATEPART(HOUR, hd.GioBatDau) < 12 THEN 1
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 12 AND DATEPART(HOUR, hd.GioBatDau) < 18 THEN 2
                        WHEN DATEPART(HOUR, hd.GioBatDau) >= 18 AND DATEPART(HOUR, hd.GioBatDau) <= 23 THEN 3
                        ELSE 4
                    END
            )
            SELECT
                k.ThuTu,
                k.KhungGio,
                ISNULL(d.SoLuotMo, 0) AS SoLuotMo,
                ISNULL(d.DoanhThu, 0) AS DoanhThu
            FROM KhungGioChuan k
            LEFT JOIN DuLieu d ON k.ThuTu = d.ThuTu
            WHERE k.ThuTu <= 3 OR ISNULL(d.SoLuotMo, 0) > 0
            ORDER BY k.ThuTu ASC;";

        var dt = new DataTable("LuotKhachKhungGio");
        using SqlConnection conn = DBConnection.GetConnection();
        using var adapter = new SqlDataAdapter(sql, conn);
        adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        adapter.SelectCommand.Parameters.AddWithValue("@DenNgayExclusive", denNgay.Date.AddDays(1));
        adapter.SelectCommand.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        adapter.Fill(dt);
        return dt;
    }

    /// <summary>
    /// Top 5 dịch vụ bán chạy nhất (xếp theo tổng số lượng bán và tổng doanh thu mang lại).
    /// </summary>
    public DataTable GetTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        const string sql = @"
            SELECT TOP 5
                dv.MaDV,
                dv.TenDV,
                dv.LoaiDV,
                SUM(ct.SoLuong) AS TongSoLuong,
                SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
            FROM ChiTietHoaDon ct
            INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
            INNER JOIN BanBida b ON hd.MaBan = b.MaBan
            INNER JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV
            WHERE hd.TrangThai = 1
              AND hd.GioKetThuc >= @TuNgay
              AND hd.GioKetThuc < @DenNgayExclusive
              AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
            GROUP BY dv.MaDV, dv.TenDV, dv.LoaiDV
            ORDER BY TongSoLuong DESC, TongDoanhThu DESC;";

        var dt = new DataTable("Top5DichVu");
        using SqlConnection conn = DBConnection.GetConnection();
        using var adapter = new SqlDataAdapter(sql, conn);
        adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        adapter.SelectCommand.Parameters.AddWithValue("@DenNgayExclusive", denNgay.Date.AddDays(1));
        adapter.SelectCommand.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        adapter.Fill(dt);
        return dt;
    }

    /// <summary>
    /// Danh sách cảnh báo sắp hết hàng:
    /// Lọc các mặt hàng thuộc nhóm 'Đồ ăn', 'Đồ uống' có TonKho <= 10.
    /// </summary>
    public DataTable GetCanhBaoTonKho(int nguongToiThieu = 10)
    {
        const string sql = @"
            SELECT
                MaDV,
                TenDV,
                LoaiDV,
                DonGia,
                TonKho,
                @Nguong AS DinhMucToiThieu,
                CASE
                    WHEN TonKho <= 5 THEN N'NGUY HIỂM - CẦN NHẬP GẤP'
                    ELSE N'SẮP HẾT HÀNG'
                END AS TrangThaiCanhBao
            FROM MenuDichVu
            WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống')
              AND TonKho <= @Nguong
            ORDER BY TonKho ASC, TenDV ASC;";

        var dt = new DataTable("CanhBaoTonKho");
        using SqlConnection conn = DBConnection.GetConnection();
        using var adapter = new SqlDataAdapter(sql, conn);
        adapter.SelectCommand.Parameters.AddWithValue("@Nguong", nguongToiThieu);
        adapter.Fill(dt);
        return dt;
    }
}
