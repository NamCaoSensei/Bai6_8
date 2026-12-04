namespace BilliardsClub.DTO;

public class MenuDichVuDTO
{
    public int MaDV { get; set; }
    public string TenDV { get; set; } = string.Empty;
    public string LoaiDV { get; set; } = "Đồ uống";
    public decimal DonGia { get; set; }
    public int TonKho { get; set; }

    public bool CanTruTonKho => !string.Equals(LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase);

    public string DisplayMenu => CanTruTonKho
        ? $"{TenDV} — {DonGia:N0} đ (Kho: {TonKho})"
        : $"{TenDV} — {DonGia:N0} đ (Phụ kiện)";
}
