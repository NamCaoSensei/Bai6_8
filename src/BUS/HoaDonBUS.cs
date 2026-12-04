using System.Data;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS;

public class HoaDonBUS
{
    private readonly HoaDonDAL _hoaDonDAL = new();
    private readonly BanBidaDAL _banBidaDAL = new();
    private readonly MenuDichVuDAL _menuDAL = new();

    public HoaDonDTO? LayHoaDonDangMo(int maBan)
    {
        return _hoaDonDAL.GetUnpaidInvoiceByTable(maBan);
    }

    public int MoBan(int maBan)
    {
        BanBidaDTO? ban = _banBidaDAL.GetById(maBan)
            ?? throw new InvalidOperationException("Không tìm thấy bàn bida.");

        if (ban.TrangThai == "Bảo trì")
            throw new InvalidOperationException($"Bàn '{ban.TenBan}' đang ở trạng thái Bảo trì, không thể mở bàn.");

        if (ban.TrangThai != "Trống")
            throw new InvalidOperationException($"Bàn '{ban.TenBan}' hiện không trống.");

        return _hoaDonDAL.MoBan(maBan);
    }

    public void ChuyenBan(int maBanCu, int maBanMoi)
    {
        if (maBanCu == maBanMoi)
            throw new ArgumentException("Bàn đích phải khác bàn hiện tại.");

        BanBidaDTO? banCu = _banBidaDAL.GetById(maBanCu)
            ?? throw new InvalidOperationException("Không tìm thấy bàn hiện tại.");
        BanBidaDTO? banMoi = _banBidaDAL.GetById(maBanMoi)
            ?? throw new InvalidOperationException("Không tìm thấy bàn cần chuyển tới.");

        if (banCu.TrangThai != "Đang chơi")
            throw new InvalidOperationException("Chỉ có thể chuyển từ bàn đang ở trạng thái 'Đang chơi'.");

        if (banMoi.TrangThai != "Trống")
            throw new InvalidOperationException($"Bàn đích '{banMoi.TenBan}' không ở trạng thái 'Trống'.");

        _hoaDonDAL.ChuyenBan(maBanCu, maBanMoi);
    }

    /// <summary>
    /// Nạp chi tiết hóa đơn theo mô hình ngắt kết nối (SqlDataAdapter + DataTable).
    /// </summary>
    public DataTable LayChiTietHoaDon(int maHD)
    {
        return _hoaDonDAL.GetChiTietHoaDonDataTable(maHD);
    }

    /// <summary>
    /// Thêm món hoặc cộng dồn số lượng vào DataTable ngắt kết nối,
    /// kiểm tra tồn kho với nhóm Đồ ăn / Đồ uống, rồi đồng bộ qua SqlDataAdapter.Update.
    /// </summary>
    public void ThemMonVaoHoaDon(int maHD, DataTable dtChiTiet, int maDV, int soLuongThem)
    {
        if (maHD <= 0)
            throw new ArgumentException("Hóa đơn không hợp lệ.");

        if (soLuongThem <= 0)
            throw new ArgumentException("Số lượng gọi thêm phải lớn hơn 0.");

        MenuDichVuDTO dichVu = _menuDAL.GetById(maDV)
            ?? throw new InvalidOperationException("Không tìm thấy dịch vụ trong thực đơn.");

        // Tìm dòng hiện có trên DataTable ngắt kết nối (bỏ qua dòng đã bị đánh dấu Deleted)
        DataRow? existingRow = dtChiTiet.Rows
            .Cast<DataRow>()
            .FirstOrDefault(r => r.RowState != DataRowState.Deleted && Convert.ToInt32(r["MaDV"]) == maDV);

        int soLuongHienTai = existingRow != null ? Convert.ToInt32(existingRow["SoLuong"]) : 0;
        int tongSoLuongMoi = soLuongHienTai + soLuongThem;

        // Kiểm tra tồn kho đối với nhóm "Đồ ăn" và "Đồ uống"
        if (dichVu.CanTruTonKho)
        {
            int dangGiuOBanKhac = _hoaDonDAL.GetSoLuongDangGiuOHoaDonKhac(maDV, maHD);
            int tonKhaDung = Math.Max(0, dichVu.TonKho - dangGiuOBanKhac);

            if (tongSoLuongMoi > tonKhaDung)
            {
                string thongTinGiu = dangGiuOBanKhac > 0
                    ? $" (tồn kho: {dichVu.TonKho}, các bàn khác đang gọi: {dangGiuOBanKhac}, khả dụng: {tonKhaDung})"
                    : $" (tồn kho hiện tại: {dichVu.TonKho})";

                throw new InvalidOperationException(
                    $"Số lượng gọi món '{dichVu.TenDV}' ({tongSoLuongMoi}) vượt quá tồn kho khả dụng{thongTinGiu}!");
            }
        }

        if (existingRow != null)
        {
            existingRow["SoLuong"] = tongSoLuongMoi;
        }
        else
        {
            DataRow newRow = dtChiTiet.NewRow();
            newRow["MaHD"] = maHD;
            newRow["MaDV"] = dichVu.MaDV;
            newRow["TenDV"] = dichVu.TenDV;
            newRow["LoaiDV"] = dichVu.LoaiDV;
            newRow["SoLuong"] = soLuongThem;
            newRow["DonGia"] = dichVu.DonGia;
            dtChiTiet.Rows.Add(newRow);
        }

        _hoaDonDAL.LuuChiTietHoaDonDisconnected(dtChiTiet);
    }

    /// <summary>
    /// Giảm số lượng một món trong hóa đơn chưa thanh toán; nếu về 0 thì xóa dòng khỏi hóa đơn.
    /// </summary>
    public void GiamSoLuongMon(DataTable dtChiTiet, int maDV, int soLuongGiam = 1)
    {
        if (soLuongGiam <= 0)
            throw new ArgumentException("Số lượng giảm phải lớn hơn 0.");

        DataRow? row = dtChiTiet.Rows
            .Cast<DataRow>()
            .FirstOrDefault(r => r.RowState != DataRowState.Deleted && Convert.ToInt32(r["MaDV"]) == maDV);

        if (row == null)
            throw new InvalidOperationException("Không tìm thấy món cần giảm số lượng trong hóa đơn.");

        int soLuongMoi = Convert.ToInt32(row["SoLuong"]) - soLuongGiam;
        if (soLuongMoi <= 0)
        {
            row.Delete();
        }
        else
        {
            row["SoLuong"] = soLuongMoi;
        }

        _hoaDonDAL.LuuChiTietHoaDonDisconnected(dtChiTiet);
    }

    /// <summary>
    /// Xóa hoàn toàn một món khỏi hóa đơn chưa thanh toán.
    /// </summary>
    public void XoaMonKhoiHoaDon(DataTable dtChiTiet, int maDV)
    {
        DataRow? row = dtChiTiet.Rows
            .Cast<DataRow>()
            .FirstOrDefault(r => r.RowState != DataRowState.Deleted && Convert.ToInt32(r["MaDV"]) == maDV);

        if (row == null)
            throw new InvalidOperationException("Không tìm thấy món cần xóa trong hóa đơn.");

        row.Delete();
        _hoaDonDAL.LuuChiTietHoaDonDisconnected(dtChiTiet);
    }

    /// <summary>
    /// Tính tổng tiền dịch vụ từ DataTable chi tiết hóa đơn.
    /// </summary>
    public static decimal TinhTongTienDichVu(DataTable? dtChiTiet)
    {
        if (dtChiTiet == null || dtChiTiet.Rows.Count == 0)
            return 0m;

        decimal total = 0m;
        foreach (DataRow row in dtChiTiet.Rows)
        {
            if (row.RowState == DataRowState.Deleted)
                continue;

            int sl = Convert.ToInt32(row["SoLuong"]);
            decimal dg = Convert.ToDecimal(row["DonGia"]);
            total += sl * dg;
        }
        return total;
    }

    /// <summary>
    /// Quy tắc tính tiền giờ:
    /// - Làm tròn theo block 15 phút (tối thiểu 15 phút = 0.25 giờ)
    /// - Hoặc tính chính xác theo từng phút tùy cấu hình.
    /// </summary>
    public static TinhTienGioResultDTO TinhTienGio(
        DateTime gioBatDau,
        DateTime gioKetThuc,
        decimal giaTheoGio,
        bool lamTronBlock15Phut = true)
    {
        double tongPhut = Math.Max(0, (gioKetThuc - gioBatDau).TotalMinutes);
        double soGio;
        decimal tienGio;

        if (lamTronBlock15Phut)
        {
            int soBlock = Math.Max(1, (int)Math.Ceiling(tongPhut / 15.0));
            soGio = soBlock * 0.25;
            tienGio = Math.Round((decimal)soGio * giaTheoGio, 0, MidpointRounding.AwayFromZero);
        }
        else
        {
            double phutTinh = Math.Max(1.0, Math.Ceiling(tongPhut));
            soGio = Math.Round(phutTinh / 60.0, 2);
            tienGio = Math.Round((decimal)(phutTinh / 60.0) * giaTheoGio, 0, MidpointRounding.AwayFromZero);
        }

        return new TinhTienGioResultDTO
        {
            TongPhutThucTe = tongPhut,
            SoGioTinhTien = soGio,
            TienGioChoi = tienGio,
            LamTronBlock15Phut = lamTronBlock15Phut
        };
    }

    /// <summary>
    /// Xác thực dữ liệu và thực thi giao dịch thanh toán (SqlTransaction ở tầng DAL).
    /// </summary>
    public void ThanhToan(
        int maHD,
        int maBan,
        DateTime gioKetThuc,
        decimal tienGioChoi,
        decimal tienDichVu,
        decimal giamGia)
    {
        if (maHD <= 0 || maBan <= 0)
            throw new ArgumentException("Thông tin hóa đơn hoặc bàn không hợp lệ.");

        if (tienGioChoi < 0 || tienDichVu < 0)
            throw new ArgumentException("Tiền giờ chơi và tiền dịch vụ không được âm.");

        if (giamGia < 0)
            throw new ArgumentException("Số tiền giảm giá không được âm.");

        decimal tongTruocGiam = tienGioChoi + tienDichVu;
        if (giamGia > tongTruocGiam)
            throw new ArgumentException("Giảm giá không được vượt quá tổng tiền hóa đơn.");

        _hoaDonDAL.ThanhToanHoaDon(maHD, maBan, gioKetThuc, tienGioChoi, tienDichVu, giamGia);
    }
}
