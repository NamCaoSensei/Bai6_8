using System.Data;
using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL;

public class HoaDonDAL
{
    /// <summary>
    /// Lấy hóa đơn chưa thanh toán (TrangThai = 0) của một bàn đang chơi.
    /// </summary>
    public HoaDonDTO? GetUnpaidInvoiceByTable(int maBan)
    {
        const string sql = @"
            SELECT TOP 1
                hd.MaHD,
                hd.MaBan,
                b.TenBan,
                b.LoaiBan,
                b.GiaTheoGio,
                hd.GioBatDau,
                hd.GioKetThuc,
                hd.TienGioChoi,
                hd.TienDichVu,
                hd.GiamGia,
                hd.TrangThai
            FROM HoaDon hd
            INNER JOIN BanBida b ON hd.MaBan = b.MaBan
            WHERE hd.MaBan = @MaBan AND hd.TrangThai = 0
            ORDER BY hd.GioBatDau DESC;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaBan", maBan);
        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new HoaDonDTO
        {
            MaHD = reader.GetInt32(0),
            MaBan = reader.GetInt32(1),
            TenBan = reader.GetString(2),
            LoaiBan = reader.GetString(3),
            GiaTheoGio = reader.GetDecimal(4),
            GioBatDau = reader.GetDateTime(5),
            GioKetThuc = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
            TienGioChoi = reader.GetDecimal(7),
            TienDichVu = reader.GetDecimal(8),
            GiamGia = reader.GetDecimal(9),
            TrangThai = reader.GetBoolean(10)
        };
    }

    /// <summary>
    /// Mở bàn mới bằng SqlTransaction:
    /// 1. Kiểm tra và cập nhật BanBida.TrangThai = N'Đang chơi' (chỉ khi đang 'Trống').
    /// 2. Tạo bản ghi HoaDon mới với GioBatDau = GETDATE(), TrangThai = 0.
    /// </summary>
    public int MoBan(int maBan)
    {
        using SqlConnection conn = DBConnection.GetConnection();
        conn.Open();
        using SqlTransaction tran = conn.BeginTransaction();

        try
        {
            const string sqlUpdateBan = @"
                UPDATE BanBida
                SET TrangThai = N'Đang chơi'
                WHERE MaBan = @MaBan AND TrangThai = N'Trống';";

            using (var cmdBan = new SqlCommand(sqlUpdateBan, conn, tran))
            {
                cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                int affected = cmdBan.ExecuteNonQuery();
                if (affected == 0)
                    throw new InvalidOperationException("Bàn không ở trạng thái 'Trống', không thể mở bàn.");
            }

            const string sqlInsertHD = @"
                INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai)
                OUTPUT INSERTED.MaHD
                VALUES (@MaBan, GETDATE(), NULL, 0, 0, 0, 0);";

            int maHD;
            using (var cmdHD = new SqlCommand(sqlInsertHD, conn, tran))
            {
                cmdHD.Parameters.AddWithValue("@MaBan", maBan);
                maHD = (int)cmdHD.ExecuteScalar()!;
            }

            tran.Commit();
            return maHD;
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Chuyển bàn (Nâng cao) bằng SqlTransaction:
    /// Cập nhật MaBan trong hóa đơn đang mở và đảo trạng thái 2 bàn.
    /// </summary>
    public void ChuyenBan(int maBanCu, int maBanMoi)
    {
        using SqlConnection conn = DBConnection.GetConnection();
        conn.Open();
        using SqlTransaction tran = conn.BeginTransaction();

        try
        {
            // Kiểm tra bàn mới phải đang Trống
            const string sqlLockNew = @"
                UPDATE BanBida
                SET TrangThai = N'Đang chơi'
                WHERE MaBan = @MaBanMoi AND TrangThai = N'Trống';";

            using (var cmdNew = new SqlCommand(sqlLockNew, conn, tran))
            {
                cmdNew.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                if (cmdNew.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Bàn đích không còn ở trạng thái 'Trống'.");
            }

            // Chuyển hóa đơn đang mở sang bàn mới
            const string sqlMoveHD = @"
                UPDATE HoaDon
                SET MaBan = @MaBanMoi
                WHERE MaBan = @MaBanCu AND TrangThai = 0;";

            using (var cmdMove = new SqlCommand(sqlMoveHD, conn, tran))
            {
                cmdMove.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                cmdMove.Parameters.AddWithValue("@MaBanCu", maBanCu);
                if (cmdMove.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Không tìm thấy hóa đơn đang mở của bàn cũ.");
            }

            // Đưa bàn cũ về trạng thái Trống
            const string sqlFreeOld = @"
                UPDATE BanBida
                SET TrangThai = N'Trống'
                WHERE MaBan = @MaBanCu;";

            using (var cmdOld = new SqlCommand(sqlFreeOld, conn, tran))
            {
                cmdOld.Parameters.AddWithValue("@MaBanCu", maBanCu);
                cmdOld.ExecuteNonQuery();
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Mô hình ngắt kết nối (Disconnected Model - SqlDataAdapter + DataTable):
    /// Nạp chi tiết dịch vụ gọi thêm của hóa đơn vào DataTable để gắn lên DataGridView.
    /// </summary>
    public DataTable GetChiTietHoaDonDataTable(int maHD)
    {
        const string sql = @"
            SELECT
                ct.MaHD,
                ct.MaDV,
                dv.TenDV,
                dv.LoaiDV,
                ct.SoLuong,
                ct.DonGia,
                CAST(ct.SoLuong * ct.DonGia AS DECIMAL(18,2)) AS ThanhTien
            FROM ChiTietHoaDon ct
            INNER JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV
            WHERE ct.MaHD = @MaHD
            ORDER BY dv.TenDV ASC;";

        var dt = new DataTable("ChiTietHoaDon");
        using SqlConnection conn = DBConnection.GetConnection();
        using var adapter = new SqlDataAdapter(sql, conn);
        adapter.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);

        adapter.Fill(dt);

        // Thiết lập cột ThanhTien tự động tính khi chỉnh sửa DataTable ngắt kết nối
        if (dt.Columns.Contains("ThanhTien"))
        {
            dt.Columns["ThanhTien"]!.ReadOnly = false;
            dt.Columns["ThanhTien"]!.Expression = "SoLuong * DonGia";
        }

        // Đặt khóa chính tổ hợp trên DataTable để hỗ trợ tìm kiếm & cập nhật
        if (dt.Columns.Contains("MaHD") && dt.Columns.Contains("MaDV"))
        {
            dt.PrimaryKey = [dt.Columns["MaHD"]!, dt.Columns["MaDV"]!];
        }

        return dt;
    }

    /// <summary>
    /// Đồng bộ thay đổi (Added / Modified / Deleted) của DataTable chi tiết hóa đơn xuống SQL Server
    /// thông qua SqlDataAdapter.Update(DataTable) theo đúng mô hình ngắt kết nối.
    /// </summary>
    public void LuuChiTietHoaDonDisconnected(DataTable dtChiTiet)
    {
        using SqlConnection conn = DBConnection.GetConnection();
        conn.Open();
        using SqlTransaction tran = conn.BeginTransaction();

        try
        {
            using var adapter = new SqlDataAdapter();

            // INSERT command cho các dòng mới thêm
            adapter.InsertCommand = new SqlCommand(@"
                INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
                VALUES (@MaHD, @MaDV, @SoLuong, @DonGia);", conn, tran);
            adapter.InsertCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD");
            adapter.InsertCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV");
            adapter.InsertCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
            adapter.InsertCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");

            // UPDATE command cho các dòng thay đổi số lượng
            adapter.UpdateCommand = new SqlCommand(@"
                UPDATE ChiTietHoaDon
                SET SoLuong = @SoLuong,
                    DonGia = @DonGia
                WHERE MaHD = @MaHD AND MaDV = @MaDV;", conn, tran);
            adapter.UpdateCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
            adapter.UpdateCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");
            adapter.UpdateCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
            adapter.UpdateCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;

            // DELETE command cho các dòng khách hủy gọi món
            adapter.DeleteCommand = new SqlCommand(@"
                DELETE FROM ChiTietHoaDon
                WHERE MaHD = @MaHD AND MaDV = @MaDV;", conn, tran);
            adapter.DeleteCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
            adapter.DeleteCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;

            adapter.Update(dtChiTiet);
            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            dtChiTiet.RejectChanges();
            throw;
        }
    }

    /// <summary>
    /// Lấy tổng số lượng một mặt hàng đang được giữ trong CÁC hóa đơn chưa thanh toán khác
    /// (để kiểm tra tồn kho an toàn khi nhiều bàn cùng gọi một món).
    /// </summary>
    public int GetSoLuongDangGiuOHoaDonKhac(int maDV, int maHDHienTai)
    {
        const string sql = @"
            SELECT ISNULL(SUM(ct.SoLuong), 0)
            FROM ChiTietHoaDon ct
            INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
            WHERE hd.TrangThai = 0 AND ct.MaDV = @MaDV AND ct.MaHD <> @MaHD;";

        using SqlConnection conn = DBConnection.GetConnection();
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        cmd.Parameters.AddWithValue("@MaHD", maHDHienTai);
        conn.Open();

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>
    /// Thanh toán hóa đơn đảm bảo toàn vẹn dữ liệu bằng SqlTransaction:
    /// Bước 1: Cập nhật GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai = 1 cho HoaDon.
    /// Bước 2: Duyệt ChiTietHoaDon và trừ TonKho trong MenuDichVu (BỎ QUA nếu LoaiDV = N'Phụ kiện').
    /// Bước 3: Cập nhật trạng thái bàn trong BanBida về N'Trống'.
    /// Bước 4: Commit nếu tất cả thành công; Rollback nếu có bất kỳ lỗi nào.
    /// </summary>
    public void ThanhToanHoaDon(
        int maHD,
        int maBan,
        DateTime gioKetThuc,
        decimal tienGioChoi,
        decimal tienDichVu,
        decimal giamGia)
    {
        using SqlConnection conn = DBConnection.GetConnection();
        conn.Open();
        using SqlTransaction transaction = conn.BeginTransaction();

        try
        {
            // Bước 1: Cập nhật thông tin thanh toán bảng HoaDon
            const string sqlUpdateHD = @"
                UPDATE HoaDon
                SET GioKetThuc  = @GioKetThuc,
                    TienGioChoi = @TienGioChoi,
                    TienDichVu  = @TienDichVu,
                    GiamGia     = @GiamGia,
                    TrangThai   = 1
                WHERE MaHD = @MaHD AND TrangThai = 0;";

            using (var cmdHD = new SqlCommand(sqlUpdateHD, conn, transaction))
            {
                cmdHD.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                cmdHD.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                cmdHD.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                cmdHD.Parameters.AddWithValue("@GiamGia", giamGia);
                cmdHD.Parameters.AddWithValue("@MaHD", maHD);

                int rowsHD = cmdHD.ExecuteNonQuery();
                if (rowsHD == 0)
                    throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã được thanh toán trước đó.");
            }

            // Bước 2: Duyệt danh sách ChiTietHoaDon của hóa đơn để trừ tồn kho
            var items = new List<(int MaDV, string TenDV, string LoaiDV, int SoLuong)>();
            const string sqlSelectCT = @"
                SELECT ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong
                FROM ChiTietHoaDon ct
                INNER JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV
                WHERE ct.MaHD = @MaHD;";

            using (var cmdSelect = new SqlCommand(sqlSelectCT, conn, transaction))
            {
                cmdSelect.Parameters.AddWithValue("@MaHD", maHD);
                using SqlDataReader reader = cmdSelect.ExecuteReader();
                while (reader.Read())
                {
                    items.Add((
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetInt32(3)
                    ));
                }
            }

            const string sqlTruKho = @"
                UPDATE MenuDichVu
                SET TonKho = TonKho - @SoLuong
                WHERE MaDV = @MaDV AND TonKho >= @SoLuong;";

            foreach (var item in items)
            {
                // Lưu ý bắt buộc: Bỏ qua bước trừ kho nếu LoaiDV = N'Phụ kiện'
                if (string.Equals(item.LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase))
                    continue;

                using var cmdTruKho = new SqlCommand(sqlTruKho, conn, transaction);
                cmdTruKho.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                cmdTruKho.Parameters.AddWithValue("@MaDV", item.MaDV);

                int updatedStock = cmdTruKho.ExecuteNonQuery();
                if (updatedStock == 0)
                {
                    throw new InvalidOperationException(
                        $"Không đủ tồn kho cho mặt hàng '{item.TenDV}' (cần trừ {item.SoLuong}). Giao dịch đã được hoàn tác (Rollback).");
                }
            }

            // Bước 3: Cập nhật trạng thái bàn về 'Trống'
            const string sqlUpdateBan = @"
                UPDATE BanBida
                SET TrangThai = N'Trống'
                WHERE MaBan = @MaBan;";

            using (var cmdBan = new SqlCommand(sqlUpdateBan, conn, transaction))
            {
                cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                cmdBan.ExecuteNonQuery();
            }

            // Bước 4: Xác nhận giao dịch (Commit)
            transaction.Commit();
        }
        catch
        {
            // Có bất kỳ lỗi nào -> Rollback toàn bộ giao dịch để bảo toàn dữ liệu
            transaction.Rollback();
            throw;
        }
    }
}
