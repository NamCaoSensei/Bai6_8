namespace BilliardsClub.DTO;

public class HoaDonDTO
{
    public int MaHD { get; set; }
    public int MaBan { get; set; }
    public string TenBan { get; set; } = string.Empty;
    public string LoaiBan { get; set; } = string.Empty;
    public decimal GiaTheoGio { get; set; }
    public DateTime GioBatDau { get; set; }
    public DateTime? GioKetThuc { get; set; }
    public decimal TienGioChoi { get; set; }
    public decimal TienDichVu { get; set; }
    public decimal GiamGia { get; set; }
    public bool TrangThai { get; set; } // false: Chưa thanh toán, true: Đã thanh toán

    public decimal TongThanhToan => Math.Max(0, TienGioChoi + TienDichVu - GiamGia);
}
