# 🎱 BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)

## THÔNG TIN SINH VIÊN
- **Họ và tên:** Nguyễn Hải Nam
- **Mã số sinh viên:** 24810310617
- **Lớp:** D19CNPM3
- **Tên môn học:** Lập trình C# / Windows Forms (.NET 10)
- **Tên Repository đề xuất:** `D19CNPM3_24810310617_NguyenHaiNam_BilliardsClub`

---

## 1. TỔNG QUAN DỰ ÁN & CÔNG NGHỆ SỬ DỤNG
Hệ thống **Billiards Club Management System** được xây dựng theo kiến trúc phân tầng **3-Tier (`DTO – DAL – BUS – GUI`)** trên nền tảng **.NET 10 Windows Forms** và **SQL Server (`BilliardsDB`)**, đáp ứng đầy đủ nghiệp vụ vận hành câu lạc bộ Bida thực tế:

- **Ngôn ngữ & Framework:** C# / Windows Forms (.NET 10.0-windows)
- **Cơ sở dữ liệu:** Microsoft SQL Server (`BilliardsDB` gồm 4 bảng: `BanBida`, `MenuDichVu`, `HoaDon`, `ChiTietHoaDon`)
- **Truy cập dữ liệu:** `Microsoft.Data.SqlClient` (kết hợp **Disconnected Model** `SqlDataAdapter + DataTable` và **ACID Transaction** `SqlTransaction`)
- **Biểu đồ thống kê:** `WinForms.DataVisualization` (`System.Windows.Forms.DataVisualization.Charting.Chart`)

---

## 2. CẤU TRÚC THƯ MỤC & KIẾN TRÚC 3-TIER

```text
D19CNPM3_24810310617_NguyenHaiNam_BilliardsClub/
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

### Nguyên tắc tách tầng (3-Tier Strict Separation)
- **`GUI`** chỉ tham chiếu tới **`BUS`** và **`DTO`** (không gọi trực tiếp `DAL` hay SQL).
- **`BUS`** xử lý nghiệp vụ, kiểm tra tồn kho, tính tiền giờ chơi (block 15 phút / từng phút), validate dữ liệu và xuất CSV (UTF-8 BOM).
- **`DAL`** quản lý kết nối SQL Server, thực thi truy vấn tham số hóa (`SqlParameter`), quản lý `SqlDataAdapter + DataTable` cho `ChiTietHoaDon` và `SqlTransaction` cho các thao tác nguyên tử (`MoBan`, `ChuyenBan`, `ThanhToanHoaDon`).

---

## 3. CÁC CHỨC NĂNG ĐÃ HOÀN THIỆN

### 3.1. Sơ đồ Bàn Bida Trực Quan & Mở / Chuyển Bàn (`frmMain`)
- Sinh động 12 thẻ bàn tùy biến (`TableCardControl`) vào `FlowLayoutPanel` từ bảng `BanBida`.
- Màu sắc trực quan đúng đặc tả:
  - **Trống:** Xanh lá (`#28A745`).
  - **Đang chơi:** Cam đỏ (`#DC3545`), hiển thị đồng hồ đếm thời gian chơi theo thời gian thực (`HH:mm:ss`) cập nhật mỗi giây qua `System.Windows.Forms.Timer`.
  - **Bảo trì:** Xám (`#6C757D`), tự động vô hiệu hóa nút `[Mở bàn]`.
- Hỗ trợ lọc theo **Loại bàn** (`Pool (Lỗ)`, `Carom (Phăng)`, `Snooker`) và **Trạng thái**, mở bàn mới, chuyển trạng thái bảo trì và **Chuyển bàn nâng cao** (chuyển hóa đơn đang mở sang bàn trống khác và đảo trạng thái 2 bàn trong `SqlTransaction`).

### 3.2. Gọi Đồ Uống / Đồ Ăn / Thuê Phụ Kiện — Disconnected Model (`SqlDataAdapter` + `DataTable`)
- Khi chọn bàn đang chơi, hệ thống nạp chi tiết hóa đơn vào `DataTable` qua `SqlDataAdapter` và gắn lên `DataGridView` (`AutoGenerateColumns = false`).
- Hỗ trợ lọc menu theo nhóm (`Đồ uống`, `Đồ ăn`, `Phụ kiện`), thêm món (tự động cộng dồn `SoLuong` nếu món đã có trong hóa đơn), giảm số lượng (`- Giảm SL`) hoặc xóa món (`✕ Xóa món`) khi khách hủy gọi, đồng bộ về SQL Server bằng `SqlDataAdapter.Update(DataTable)`.
- Kiểm tra tồn kho khả dụng (có tính đến các hóa đơn chưa thanh toán khác) đối với nhóm **Đồ ăn** và **Đồ uống** trước khi cho phép gọi; cảnh báo rõ ràng nếu vượt quá `TonKho`.

### 3.3. Tính Tiền & Thanh Toán Toàn Vẹn bằng `SqlTransaction` (`frmThanhToan`)
- Hỗ trợ cấu hình linh hoạt **2 quy tắc tính giờ**:
  1. **Làm tròn theo block 15 phút** (chơi dưới 15 phút tính tối thiểu 15 phút = `0.25 giờ`).
  2. **Tính chính xác theo từng phút**.
- Hỗ trợ khuyến mãi giờ vàng / khách VIP (`0%`, `5%`, `10% Giờ vàng`, `15% VIP` hoặc nhập trực tiếp số tiền giảm).
- Thực thi giao dịch **`SqlTransaction`** trong `HoaDonDAL.ThanhToanHoaDon`:
  1. Cập nhật `GioKetThuc`, `TienGioChoi`, `TienDichVu`, `GiamGia`, `TrangThai = 1` cho `HoaDon`.
  2. Duyệt `ChiTietHoaDon` để trừ `TonKho` trong `MenuDichVu` — **bỏ qua trừ kho đối với nhóm `Phụ kiện`** (thuê gậy, phấn bida...).
  3. Cập nhật trạng thái bàn về `Trống`.
  4. `Commit()` khi toàn bộ thành công; tự động `Rollback()` và thông báo an toàn nếu phát sinh bất kỳ lỗi nào (ví dụ không đủ tồn kho).

### 3.4. Quản Lý Menu, Kho Hàng & Bàn Bida (`frmQuanLyMenu`)
- Thêm / Sửa / Xóa dịch vụ, tìm kiếm theo tên/nhóm, nhập thêm hàng vào kho nhanh và quản lý danh sách bàn bida.

### 3.5. Phân Hệ Báo Cáo & Thống Kê Kinh Doanh (`frmStatistics`)
- Lọc theo khoảng thời gian (`Từ ngày – Đến ngày`) và `Loại bàn`:
  - **Cơ cấu doanh thu:** 4 thẻ KPI tổng quan (*Tổng doanh thu, Tiền giờ chơi, Tiền dịch vụ, Số lượt khách*), Biểu đồ cột chồng doanh thu theo ngày (*Tiền giờ vs. Dịch vụ*), Biểu đồ tròn tỷ trọng doanh thu theo loại bàn, Bảng chi tiết doanh thu theo ngày.
  - **Hiệu suất khai thác bàn & Khung giờ vàng:** Bảng thống kê số lượt mở, tổng giờ chơi, doanh thu theo từng bàn; Biểu đồ cột phân bổ lượt khách theo khung giờ (`Sáng 08h–12h`, `Chiều 12h–18h`, `Tối 18h–24h`).
  - **Top 5 dịch vụ bán chạy & Cảnh báo tồn kho:** Biểu đồ thanh ngang Top 5 dịch vụ bán chạy nhất (kèm bảng số lượng & doanh thu); Danh sách mặt hàng `Đồ ăn`, `Đồ uống` có `TonKho <= 10` tô màu đỏ nổi bật bằng sự kiện **`CellFormatting`**; Xuất báo cáo doanh thu và phiếu nhập hàng sang **CSV (UTF-8 BOM)** mở chuẩn tiếng Việt trên Excel.

---

## 4. HƯỚNG DẪN CÀI ĐẶT & CHẠY CHƯƠNG TRÌNH

### Yêu cầu môi trường
- Windows 10 / 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (hoặc Visual Studio 2022/2026 hỗ trợ .NET 10)
- SQL Server (mặc định `.\SQLEXPRESS`, có thể tùy chỉnh chuỗi kết nối)

### Các bước chạy ứng dụng
1. **Khởi tạo Cơ sở dữ liệu `BilliardsDB`:**
   - Mở SQL Server Management Studio (SSMS) và chạy toàn bộ file [`Database/ScriptDB.sql`](Database/ScriptDB.sql), **hoặc** chạy bằng dòng lệnh PowerShell:
     ```powershell
     sqlcmd -S ".\SQLEXPRESS" -E -f 65001 -i "Database\ScriptDB.sql"
     ```
2. **Cấu hình chuỗi kết nối (nếu không dùng `.\SQLEXPRESS`):**
   - Chỉnh sửa chuỗi kết nối trong `src/DAL/DBConnection.cs` hoặc đặt file `dbconfig.json` cạnh file thực thi `BilliardsClub.GUI.exe`:
     ```json
     {
       "ConnectionString": "Server=TEN_SERVER_CUA_BAN;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;"
     }
     ```
3. **Biên dịch và chạy chương trình:**
   - **Cách 1 (Visual Studio):** Mở `src/BilliardsClub.sln` → đặt `GUI` làm Startup Project → nhấn **F5**.
   - **Cách 2 (CLI):**
     ```powershell
     dotnet build src/BilliardsClub.sln
     dotnet run --project src/GUI/GUI.csproj
     ```

---

## 5. ẢNH CHỤP MÀN HÌNH CHỨC NĂNG

### 5.1. Sơ đồ bàn bida trực quan (Trống / Đang chơi / Bảo trì / Đếm giờ trực tiếp)
![Sơ đồ bàn trực quan](docs/01_so_do_ban.png)

### 5.2. Gọi đồ uống, đồ ăn & phụ kiện (Disconnected Model - `SqlDataAdapter` + `DataTable`)
![Giao diện gọi dịch vụ](docs/02_goi_dich_vu.png)

### 5.3. Xác nhận thanh toán, cấu hình tính giờ, khuyến mãi & `SqlTransaction`
![Giao diện thanh toán](docs/03_thanh_toan.png)

### 5.4. Báo cáo cơ cấu doanh thu (Tiền giờ vs. Dịch vụ) & hiệu suất khai thác từng bàn
![Báo cáo doanh thu và hiệu suất bàn](docs/04_bao_cao_doanh_thu.png)

### 5.5. Top 5 dịch vụ bán chạy, phân bổ khung giờ vàng & cảnh báo tồn kho (`TonKho <= 10`)
![Thống kê dịch vụ bán chạy và cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)

---

## 6. VIDEO CHẠY DEMO
> **Link video demo (Google Drive / YouTube):** `[Dán link video sau khi tải file demo_billiards_club.mp4 lên Google Drive hoặc YouTube vào đây]`
>
> *(File video demo đã được quay sẵn tại `demo_billiards_club.mp4` ở thư mục máy local, bao gồm đầy đủ 8 bước vận hành thực tế: Sơ đồ bàn & Timer, Mở bàn, Gọi món Disconnected Model & Cảnh báo kho, Chuyển bàn, Thanh toán `SqlTransaction`, Quản lý Menu/Bàn, và Báo cáo Thống kê biểu đồ.)*
