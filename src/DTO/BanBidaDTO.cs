namespace BilliardsClub.DTO;

public class BanBidaDTO
{
    public int MaBan { get; set; }
    public string TenBan { get; set; } = string.Empty;
    public string LoaiBan { get; set; } = string.Empty;
    public decimal GiaTheoGio { get; set; }
    public string TrangThai { get; set; } = "Trống";

    // Thông tin bổ sung khi bàn đang chơi (JOIN từ HoaDon đang mở)
    public int? MaHDHienTai { get; set; }
    public DateTime? GioBatDauHienTai { get; set; }

    public string DisplayInfo => $"{TenBan} ({LoaiBan} - {GiaTheoGio:N0} đ/h)";
}
