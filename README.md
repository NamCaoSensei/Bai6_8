## 1,THÔNG TIN SINH VIÊN
- **Họ và tên:** Nguyễn Hải Nam
- **Mã số sinh viên:** 24810310617
- **Lớp:** D19CNPM3
- **Tên môn học:** Lập trình C# / Windows Forms (.NET 10)
- **Tên Bài** [BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)]

---

## 2. CẤU TRÚC THƯ MỤC & KIẾN TRÚC 3-TIER

```text
D19CNPM3_24810310617_NguyenHaiNam/
├── .gitignore                        # Loại bỏ bin/, obj/, .vs/, file tạm
├── README.md                         # Báo cáo tổng kết + Hướng dẫn chạy + 5 ảnh màn hình + Link video demo
├── Database/
│   └── ScriptDB.sql                  # Script tạo CSDL BilliardsDB, ràng buộc và dữ liệu mẫu
├── docs/                             # Thư mục lưu 5 ảnh chụp màn hình chức năng
│   ├── 01_so_do_ban.png              # Sơ đồ bàn trực quan (Trống / Đang chơi / Bảo trì / Đếm giờ)
│   ├── 02_goi_dich_vu.png            # Giao diện gọi đồ uống & DataGridView (Disconnected Model)
│   ├── 03_thanh_toan.png             # Xác nhận thanh toán & tính tiền tự động (SqlTransaction)
│   ├── 04_bao_cao_doanh_thu.png      # Báo cáo cơ cấu doanh thu & hiệu suất từng bàn
│   └── 05_canh_bao_ton_kho.png       # Top 5 dịch vụ bán chạy, khung giờ vàng & cảnh báo tồn kho
└── src/
    ├── BilliardsClub.sln             # Solution 3-Tier (.NET 10)
    ├── DTO/                          # BanBidaDTO, MenuDichVuDTO, HoaDonDTO, ChiTietHoaDonDTO, ThongKeDTO
    ├── DAL/                          # DBConnection, BanBidaDAL, MenuDichVuDAL, HoaDonDAL (SqlTransaction), ThongKeDAL
    ├── BUS/                          # BanBidaBUS, MenuDichVuBUS, HoaDonBUS, ThongKeBUS (Nghiệp vụ & Validate)
    └── GUI/                          # frmMain, frmThanhToan, frmStatistics, frmQuanLyMenu, Controls/TableCardControl
```

## 3. ẢNH CHỤP MÀN HÌNH CHỨC NĂNG

### 3.1. Sơ đồ bàn bida trực quan (Trống / Đang chơi / Bảo trì / Đếm giờ trực tiếp)
![Sơ đồ bàn trực quan](docs/01_so_do_ban.png)

### 3.2. Gọi đồ uống, đồ ăn & phụ kiện (Disconnected Model - `SqlDataAdapter` + `DataTable`)
![Giao diện gọi dịch vụ](docs/02_goi_dich_vu.png)

### 3.3. Xác nhận thanh toán, cấu hình tính giờ, khuyến mãi & `SqlTransaction`
![Giao diện thanh toán](docs/03_thanh_toan.png)

### 3.4. Báo cáo cơ cấu doanh thu (Tiền giờ vs. Dịch vụ) & hiệu suất khai thác từng bàn
![Báo cáo doanh thu và hiệu suất bàn](docs/04_bao_cao_doanh_thu.png)

### 3.5. Top 5 dịch vụ bán chạy, phân bổ khung giờ vàng & cảnh báo tồn kho (`TonKho <= 10`)
![Thống kê dịch vụ bán chạy và cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)

---

## 4. VIDEO CHẠY DEMO
> **Link video demo:** `[https://drive.google.com/file/d/1aEz3cHIwA7ETONatKiGpxM45GGizd_0f/view?usp=sharing]`