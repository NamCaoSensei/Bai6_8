namespace BilliardsClub.DTO;

public class KpiThongKeDTO
{
    public decimal TongDoanhThu { get; set; }
    public decimal TongTienGioChoi { get; set; }
    public decimal TongTienDichVu { get; set; }
    public decimal TongGiamGia { get; set; }
    public int SoLuotKhach { get; set; }

    public decimal DoanhThuTrungBinh => SoLuotKhach > 0 ? TongDoanhThu / SoLuotKhach : 0;

    public double TyTrongTienGio
    {
        get
        {
            decimal tongTruocGiam = TongTienGioChoi + TongTienDichVu;
            return tongTruocGiam > 0 ? (double)(TongTienGioChoi / tongTruocGiam) * 100.0 : 0;
        }
    }

    public double TyTrongDichVu
    {
        get
        {
            decimal tongTruocGiam = TongTienGioChoi + TongTienDichVu;
            return tongTruocGiam > 0 ? (double)(TongTienDichVu / tongTruocGiam) * 100.0 : 0;
        }
    }
}

public class TinhTienGioResultDTO
{
    public double TongPhutThucTe { get; set; }
    public double SoGioTinhTien { get; set; }
    public decimal TienGioChoi { get; set; }
    public bool LamTronBlock15Phut { get; set; }
}
