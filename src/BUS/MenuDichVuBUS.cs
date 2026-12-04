using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS;

public class MenuDichVuBUS
{
    private readonly MenuDichVuDAL _menuDAL = new();

    public List<MenuDichVuDTO> LayDanhSachMenu(string? loaiDV = null, string? tuKhoa = null)
    {
        string? filterLoai = string.IsNullOrWhiteSpace(loaiDV) || loaiDV == "Tất cả" ? null : loaiDV;
        return _menuDAL.GetAll(filterLoai, tuKhoa);
    }

    public MenuDichVuDTO? LayDichVuTheoMa(int maDV)
    {
        return _menuDAL.GetById(maDV);
    }

    public int ThemDichVu(MenuDichVuDTO item)
    {
        ValidateDichVu(item);
        return _menuDAL.Insert(item);
    }

    public bool CapNhatDichVu(MenuDichVuDTO item)
    {
        if (item.MaDV <= 0)
            throw new ArgumentException("Mã dịch vụ không hợp lệ.");

        ValidateDichVu(item);
        return _menuDAL.Update(item);
    }

    public bool NhapThemKho(int maDV, int soLuongNhap)
    {
        if (maDV <= 0)
            throw new ArgumentException("Vui lòng chọn mặt hàng cần nhập kho.");

        if (soLuongNhap <= 0)
            throw new ArgumentException("Số lượng nhập kho phải lớn hơn 0.");

        return _menuDAL.NhapThemKho(maDV, soLuongNhap);
    }

    public bool XoaDichVu(int maDV)
    {
        if (maDV <= 0)
            throw new ArgumentException("Mã dịch vụ không hợp lệ.");

        if (_menuDAL.IsReferencedInInvoices(maDV))
            throw new InvalidOperationException("Dịch vụ đã phát sinh trong hóa đơn nên không thể xóa để đảm bảo toàn vẹn lịch sử doanh thu.");

        return _menuDAL.Delete(maDV);
    }

    private static void ValidateDichVu(MenuDichVuDTO item)
    {
        if (string.IsNullOrWhiteSpace(item.TenDV))
            throw new ArgumentException("Tên dịch vụ không được để trống.");

        if (item.LoaiDV is not ("Đồ uống" or "Đồ ăn" or "Phụ kiện"))
            throw new ArgumentException("Loại dịch vụ phải thuộc một trong 3 nhóm: Đồ uống, Đồ ăn, Phụ kiện.");

        if (item.DonGia < 0)
            throw new ArgumentException("Đơn giá không được âm.");

        if (item.TonKho < 0)
            throw new ArgumentException("Số lượng tồn kho không được âm.");
    }
}
