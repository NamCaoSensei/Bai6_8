using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS;

public class BanBidaBUS
{
    private readonly BanBidaDAL _banBidaDAL = new();

    public static bool KiemTraKetNoiCSDL(out string errorMessage)
    {
        return DBConnection.TestConnection(out errorMessage);
    }

    public List<BanBidaDTO> LayDanhSachBan()
    {
        return _banBidaDAL.GetAllTables();
    }

    public BanBidaDTO? LayBanTheoMa(int maBan)
    {
        return _banBidaDAL.GetById(maBan);
    }

    public List<BanBidaDTO> LayDanhSachBanTrong()
    {
        return _banBidaDAL.GetEmptyTables();
    }

    public int ThemBan(BanBidaDTO ban)
    {
        ValidateBan(ban);
        return _banBidaDAL.Insert(ban);
    }

    public bool CapNhatBan(BanBidaDTO ban)
    {
        if (ban.MaBan <= 0)
            throw new ArgumentException("Mã bàn không hợp lệ.");

        ValidateBan(ban);

        BanBidaDTO? hienTai = _banBidaDAL.GetById(ban.MaBan);
        if (hienTai == null)
            throw new InvalidOperationException("Không tìm thấy bàn cần cập nhật.");

        if (hienTai.TrangThai == "Đang chơi" && ban.TrangThai != "Đang chơi")
            throw new InvalidOperationException("Bàn đang có khách chơi, không thể đổi trạng thái trực tiếp. Vui lòng thanh toán hoặc chuyển bàn trước.");

        if (hienTai.TrangThai != "Đang chơi" && ban.TrangThai == "Đang chơi")
            throw new InvalidOperationException("Vui lòng sử dụng chức năng [Mở bàn] để chuyển bàn sang trạng thái 'Đang chơi'.");

        return _banBidaDAL.Update(ban);
    }

    public bool ChuyenTrangThaiBaoTri(int maBan)
    {
        BanBidaDTO? ban = _banBidaDAL.GetById(maBan)
            ?? throw new InvalidOperationException("Không tìm thấy bàn bida.");

        if (ban.TrangThai == "Đang chơi")
            throw new InvalidOperationException("Không thể đưa bàn đang có khách chơi vào trạng thái bảo trì.");

        string trangThaiMoi = ban.TrangThai == "Bảo trì" ? "Trống" : "Bảo trì";
        return _banBidaDAL.UpdateStatus(maBan, trangThaiMoi);
    }

    public bool XoaBan(int maBan)
    {
        BanBidaDTO? ban = _banBidaDAL.GetById(maBan)
            ?? throw new InvalidOperationException("Không tìm thấy bàn bida.");

        if (ban.TrangThai == "Đang chơi")
            throw new InvalidOperationException("Không thể xóa bàn đang có khách chơi.");

        if (_banBidaDAL.HasAnyInvoice(maBan))
            throw new InvalidOperationException("Bàn đã có lịch sử hóa đơn nên không thể xóa. Bạn có thể chuyển bàn sang trạng thái 'Bảo trì'.");

        return _banBidaDAL.Delete(maBan);
    }

    private static void ValidateBan(BanBidaDTO ban)
    {
        if (string.IsNullOrWhiteSpace(ban.TenBan))
            throw new ArgumentException("Tên bàn không được để trống.");

        if (string.IsNullOrWhiteSpace(ban.LoaiBan))
            throw new ArgumentException("Loại bàn không được để trống.");

        if (ban.GiaTheoGio <= 0)
            throw new ArgumentException("Giá theo giờ phải lớn hơn 0.");

        if (ban.TrangThai is not ("Trống" or "Đang chơi" or "Bảo trì"))
            throw new ArgumentException("Trạng thái bàn không hợp lệ.");
    }
}
