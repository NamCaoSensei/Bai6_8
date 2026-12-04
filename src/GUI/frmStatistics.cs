using System.Data;
using System.Windows.Forms.DataVisualization.Charting;
using BilliardsClub.BUS;
using BilliardsClub.DTO;
using BilliardsClub.GUI.Helpers;

namespace BilliardsClub.GUI;

public class frmStatistics : Form
{
    private readonly ThongKeBUS _thongKeBUS = new();

    // Filter controls
    private DateTimePicker _dtpTuNgay = null!;
    private DateTimePicker _dtpDenNgay = null!;
    private ComboBox _cboLoaiBan = null!;
    private TabControl _tabMain = null!;

    // Tab 1: KPI Cards
    private Label _lblKpiTongDoanhThu = null!;
    private Label _lblKpiTongDoanhThuSub = null!;
    private Label _lblKpiTienGio = null!;
    private Label _lblKpiTienGioSub = null!;
    private Label _lblKpiDichVu = null!;
    private Label _lblKpiDichVuSub = null!;
    private Label _lblKpiLuotKhach = null!;
    private Label _lblKpiLuotKhachSub = null!;

    // Tab 1: Charts & Grids
    private Chart _chartDoanhThuNgay = null!;
    private Chart _chartTyTrongLoaiBan = null!;
    private DataGridView _dgvHieuSuatBan = null!;
    private DataGridView _dgvDoanhThuNgay = null!;

    // Tab 2: Charts & Grids
    private Chart _chartTop5DichVu = null!;
    private Chart _chartKhungGio = null!;
    private DataGridView _dgvCanhBaoTonKho = null!;
    private DataGridView _dgvTop5DichVu = null!;
    private Label _lblCanhBaoHeader = null!;

    // Cached DataTables for CSV Export
    private DataTable? _dtHieuSuatBan;
    private DataTable? _dtDoanhThuNgay;
    private DataTable? _dtCanhBaoTonKho;

    public frmStatistics()
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = "Billiards Club Management System - Báo Cáo & Thống Kê Kinh Doanh (frmStatistics)";
        Size = new Size(1320, 825);
        MinimumSize = new Size(1180, 730);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UiTheme.SurfaceBg;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout();

        Load += (_, _) => LoadAllStatistics();
    }

    public void SelectReportTab(int tabIndex)
    {
        if (tabIndex >= 0 && tabIndex < _tabMain.TabPages.Count)
            _tabMain.SelectedIndex = tabIndex;
    }

    private void InitializeLayout()
    {
        // =====================================================================
        // 1. TOP HEADER BAR
        // =====================================================================
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = UiTheme.NavyHeader
        };

        var lblHeader = new Label
        {
            Text = "📊 BILLIARDS CLUB MANAGEMENT SYSTEM — BÁO CÁO & THỐNG KÊ VẬN HÀNH KINH DOANH",
            Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(18, 0, 0, 0),
            UseMnemonic = false
        };
        pnlHeader.Controls.Add(lblHeader);

        // =====================================================================
        // 2. FILTER BAR (Từ ngày - Đến ngày - Loại bàn - Thống kê - Xuất CSV)
        // =====================================================================
        var pnlFilter = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.White,
            Padding = new Padding(16, 10, 16, 10)
        };
        var pnlFilterBorder = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = UiTheme.BorderColor };

        var lblTu = new Label { Text = "Từ ngày:", Location = new Point(16, 17), AutoSize = true, ForeColor = UiTheme.TextSecondary, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
        _dtpTuNgay = new DateTimePicker
        {
            Location = new Point(98, 13),
            Width = 142,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today.AddDays(-6)
        };

        var lblDen = new Label { Text = "Đến ngày:", Location = new Point(256, 17), AutoSize = true, ForeColor = UiTheme.TextSecondary, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
        _dtpDenNgay = new DateTimePicker
        {
            Location = new Point(346, 13),
            Width = 142,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today
        };

        var lblLoai = new Label { Text = "Loại bàn:", Location = new Point(504, 17), AutoSize = true, ForeColor = UiTheme.TextSecondary, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
        _cboLoaiBan = new ComboBox
        {
            Location = new Point(590, 13),
            Width = 175,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboLoaiBan.Items.AddRange(["Tất cả bàn", "Pool (Lỗ)", "Carom (Phăng)", "Snooker"]);
        _cboLoaiBan.SelectedIndex = 0;

        var btnThongKe = new Button
        {
            Text = "🔍 Thống Kê",
            Location = new Point(780, 10),
            Size = new Size(138, 34)
        };
        UiTheme.StyleButton(btnThongKe, UiTheme.PrimaryBlue, fontSize: 9.2f);
        btnThongKe.Click += (_, _) => LoadAllStatistics();

        var btnXuatDoanhThu = new Button
        {
            Text = "📥 Xuất Doanh Thu (CSV)",
            Location = new Point(928, 10),
            Size = new Size(216, 34)
        };
        UiTheme.StyleButton(btnXuatDoanhThu, UiTheme.SuccessGreen, fontSize: 9.2f);
        btnXuatDoanhThu.Click += (_, _) => HandleExportRevenueCsv();

        var btnDong = new Button
        {
            Text = "Đóng",
            Location = new Point(1196, 10),
            Size = new Size(92, 34)
        };
        UiTheme.StyleSecondaryButton(btnDong, fontSize: 9.2f);
        btnDong.Click += (_, _) => Close();

        pnlFilter.Controls.AddRange([
            lblTu, _dtpTuNgay, lblDen, _dtpDenNgay, lblLoai, _cboLoaiBan,
            btnThongKe, btnXuatDoanhThu, btnDong, pnlFilterBorder
        ]);

        // =====================================================================
        // 3. TAB CONTROL (2 phân hệ chính bám sát 2 mẫu báo cáo Đề 6.8)
        // =====================================================================
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 10, 12, 12)
        };

        _tabMain = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Padding = new Point(18, 6)
        };

        var tabDoanhThu = new TabPage("📈 Cơ Cấu Doanh Thu & Hiệu Suất Bàn")
        {
            BackColor = UiTheme.SurfaceBg,
            Padding = new Padding(8)
        };
        BuildRevenueTab(tabDoanhThu);

        var tabDichVuKho = new TabPage("🔥 Top Dịch Vụ & Cảnh Báo Tồn Kho")
        {
            BackColor = UiTheme.SurfaceBg,
            Padding = new Padding(8)
        };
        BuildServicesAndStockTab(tabDichVuKho);

        _tabMain.TabPages.Add(tabDoanhThu);
        _tabMain.TabPages.Add(tabDichVuKho);

        pnlBody.Controls.Add(_tabMain);

        Controls.Add(pnlBody);
        Controls.Add(pnlFilter);
        Controls.Add(pnlHeader);
    }

    // =========================================================================
    // TAB 1: CƠ CẤU DOANH THU (TIỀN GIỜ VS DỊCH VỤ) & HIỆU SUẤT BÀN
    // =========================================================================

    private void BuildRevenueTab(TabPage tab)
    {
        // Row 1: 4 KPI Cards
        var tlpKpi = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 96,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 8)
        };
        for (int i = 0; i < 4; i++)
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

        tlpKpi.Controls.Add(CreateKpiCard("TỔNG DOANH THU", UiTheme.PrimaryBlue, ColorTranslator.FromHtml("#EFF6FF"), out _lblKpiTongDoanhThu, out _lblKpiTongDoanhThuSub), 0, 0);
        tlpKpi.Controls.Add(CreateKpiCard("DOANH THU TIỀN GIỜ", UiTheme.SuccessGreen, ColorTranslator.FromHtml("#F0FDF4"), out _lblKpiTienGio, out _lblKpiTienGioSub), 1, 0);
        tlpKpi.Controls.Add(CreateKpiCard("DOANH THU DỊCH VỤ", UiTheme.WarningAmber, ColorTranslator.FromHtml("#FFF7ED"), out _lblKpiDichVu, out _lblKpiDichVuSub), 2, 0);
        tlpKpi.Controls.Add(CreateKpiCard("TỔNG LƯỢT KHÁCH", UiTheme.PurpleAccent, ColorTranslator.FromHtml("#F5F3FF"), out _lblKpiLuotKhach, out _lblKpiLuotKhachSub), 3, 0);

        // Row 2: 2 Charts side-by-side (Daily Stacked Column + Table Type Doughnut)
        var tlpCharts = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 278,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 8)
        };
        tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
        tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));

        _chartDoanhThuNgay = CreateStyledChart("BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ VS. DỊCH VỤ)");
        _chartTyTrongLoaiBan = CreateStyledChart("TỶ TRỌNG DOANH THU THEO LOẠI BÀN");

        tlpCharts.Controls.Add(WrapInCard(_chartDoanhThuNgay, new Padding(0, 0, 8, 0)), 0, 0);
        tlpCharts.Controls.Add(WrapInCard(_chartTyTrongLoaiBan, new Padding(0)), 1, 0);

        // Row 3: Bottom Sub-TabControl with Table Performance & Daily Revenue Details
        var tabBottomGrids = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };

        var tpHieuSuat = new TabPage("📋 Chi tiết Hiệu suất Khai thác từng Bàn Bida (dgvHieuSuatBan)") { BackColor = Color.White, Padding = new Padding(4) };
        _dgvHieuSuatBan = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleDataGridView(_dgvHieuSuatBan);
        _dgvHieuSuatBan.AutoGenerateColumns = false;
        _dgvHieuSuatBan.Columns.AddRange([
            UiTheme.CreateColumn("colMaBan", "Mã Bàn", "MaBan", 84, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTenBan", "Tên Bàn", "TenBan", 180, DataGridViewAutoSizeColumnMode.Fill),
            UiTheme.CreateColumn("colLoaiBan", "Loại Bàn", "LoaiBan", 136),
            UiTheme.CreateColumn("colSoLuot", "Số Lượt Mở", "SoLuotMo", 118, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTongGio", "Tổng Giờ Chơi", "TongGioChoi", 140, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "0.00' giờ'"),
            UiTheme.CreateColumn("colDTGio", "Doanh Thu Giờ", "DoanhThuGio", 150, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colDTDV", "Doanh Thu Dịch Vụ", "DoanhThuDichVu", 174, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colTongCong", "Tổng Cộng (đ)", "TongCong", 154, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0")
        ]);
        tpHieuSuat.Controls.Add(_dgvHieuSuatBan);

        var tpTheoNgay = new TabPage("📅 Bảng Thống kê Doanh thu chi tiết theo từng Ngày") { BackColor = Color.White, Padding = new Padding(4) };
        _dgvDoanhThuNgay = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleDataGridView(_dgvDoanhThuNgay);
        _dgvDoanhThuNgay.AutoGenerateColumns = false;
        _dgvDoanhThuNgay.Columns.AddRange([
            UiTheme.CreateColumn("colNgay", "Ngày", "Ngay", 130, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy"),
            UiTheme.CreateColumn("colSoHD", "Số Hóa Đơn", "SoHoaDon", 115, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTienGio", "Tiền Giờ Chơi (đ)", "TienGioChoi", 170, DataGridViewAutoSizeColumnMode.Fill, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colTienDV", "Tiền Dịch Vụ (đ)", "TienDichVu", 170, DataGridViewAutoSizeColumnMode.Fill, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colGiamGia", "Giảm Giá (đ)", "GiamGia", 140, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colTongNgay", "Tổng Doanh Thu (đ)", "TongDoanhThu", 185, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0")
        ]);
        tpTheoNgay.Controls.Add(_dgvDoanhThuNgay);

        tabBottomGrids.TabPages.Add(tpHieuSuat);
        tabBottomGrids.TabPages.Add(tpTheoNgay);

        tab.Controls.Add(tabBottomGrids);
        tab.Controls.Add(tlpCharts);
        tab.Controls.Add(tlpKpi);
    }

    // =========================================================================
    // TAB 2: TOP 5 DỊCH VỤ BÁN CHẠY, KHUNG GIỜ VÀNG & CẢNH BÁO TỒN KHO
    // =========================================================================

    private void BuildServicesAndStockTab(TabPage tab)
    {
        // Row 1: 2 Charts side-by-side (Top 5 Services Horizontal Bar + Time-Slot Column)
        var tlpCharts = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 310,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 10)
        };
        tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
        tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));

        _chartTop5DichVu = CreateStyledChart("TOP 5 DỊCH VỤ & ĐỒ UỐNG BÁN CHẠY NHẤT");
        _chartKhungGio = CreateStyledChart("PHÂN BỔ LƯỢT KHÁCH THEO KHUNG GIỜ TRONG NGÀY");

        tlpCharts.Controls.Add(WrapInCard(_chartTop5DichVu, new Padding(0, 0, 8, 0)), 0, 0);
        tlpCharts.Controls.Add(WrapInCard(_chartKhungGio, new Padding(0)), 1, 0);

        // Row 2: Bottom area with Low-Stock Warning Grid + Top 5 Detail Table
        var pnlBottomCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Top alert header bar with Export CSV button
        var pnlAlertBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = ColorTranslator.FromHtml("#FEF2F2"),
            Padding = new Padding(12, 6, 12, 6)
        };
        var pnlAlertBorder = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = ColorTranslator.FromHtml("#FECACA") };

        _lblCanhBaoHeader = new Label
        {
            Text = "⚠ DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (Đồ ăn & Đồ uống có TonKho <= 10)",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = ColorTranslator.FromHtml("#B91C1C"),
            Location = new Point(12, 12),
            AutoSize = true,
            UseMnemonic = false
        };

        var btnXuatNhapHang = new Button
        {
            Text = "📥 Xuất Báo Cáo Nhập Hàng (CSV)",
            Dock = DockStyle.Right,
            Width = 285
        };
        UiTheme.StyleButton(btnXuatNhapHang, UiTheme.DangerRed, fontSize: 9f);
        btnXuatNhapHang.Click += (_, _) => HandleExportLowStockCsv();

        pnlAlertBar.Controls.Add(_lblCanhBaoHeader);
        pnlAlertBar.Controls.Add(btnXuatNhapHang);
        pnlAlertBar.Controls.Add(pnlAlertBorder);

        var tabSubStock = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };

        var tpTonKho = new TabPage("⚠ Cảnh báo Sắp hết hàng (TonKho <= 10)") { BackColor = Color.White, Padding = new Padding(4) };
        _dgvCanhBaoTonKho = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleDataGridView(_dgvCanhBaoTonKho);
        _dgvCanhBaoTonKho.AutoGenerateColumns = false;
        _dgvCanhBaoTonKho.Columns.AddRange([
            UiTheme.CreateColumn("colMaDV", "Mã DV", "MaDV", 82, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTenDV", "Tên Dịch Vụ / Mặt Hàng", "TenDV", 230, DataGridViewAutoSizeColumnMode.Fill),
            UiTheme.CreateColumn("colLoaiDV", "Nhóm Hàng", "LoaiDV", 122, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colDonGia", "Đơn Giá (đ)", "DonGia", 125, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colTonKho", "Tồn Kho", "TonKho", 108, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colDinhMuc", "Định Mức", "DinhMucToiThieu", 112, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTrangThai", "Trạng Thái Cảnh Báo", "TrangThaiCanhBao", 275, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter)
        ]);
        // Bắt buộc theo yêu cầu 3.3: Tô màu đỏ nổi bật dòng cảnh báo bằng sự kiện CellFormatting
        _dgvCanhBaoTonKho.CellFormatting += DgvCanhBaoTonKho_CellFormatting;
        tpTonKho.Controls.Add(_dgvCanhBaoTonKho);

        var tpTop5 = new TabPage("🏆 Bảng Chi tiết Top 5 Dịch vụ Bán chạy (Số lượng & Doanh thu)") { BackColor = Color.White, Padding = new Padding(4) };
        _dgvTop5DichVu = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleDataGridView(_dgvTop5DichVu);
        _dgvTop5DichVu.AutoGenerateColumns = false;
        _dgvTop5DichVu.Columns.AddRange([
            UiTheme.CreateColumn("colTopMaDV", "Mã DV", "MaDV", 80, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTopTenDV", "Tên Dịch Vụ", "TenDV", 280, DataGridViewAutoSizeColumnMode.Fill),
            UiTheme.CreateColumn("colTopLoaiDV", "Nhóm Hàng", "LoaiDV", 140, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTopSL", "Tổng Số Lượng Bán", "TongSoLuong", 170, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter, "N0"),
            UiTheme.CreateColumn("colTopDT", "Tổng Doanh Thu Mang Lại (đ)", "TongDoanhThu", 220, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0")
        ]);
        tpTop5.Controls.Add(_dgvTop5DichVu);

        tabSubStock.TabPages.Add(tpTonKho);
        tabSubStock.TabPages.Add(tpTop5);

        pnlBottomCard.Controls.Add(tabSubStock);
        pnlBottomCard.Controls.Add(pnlAlertBar);

        tab.Controls.Add(pnlBottomCard);
        tab.Controls.Add(tlpCharts);
    }

    private static Panel CreateKpiCard(string title, Color accentColor, Color tintBg, out Label lblValue, out Label lblSub)
    {
        var outer = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 0, 4, 0),
            BackColor = tintBg,
            BorderStyle = BorderStyle.FixedSingle
        };

        var pnlAccent = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accentColor
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = UiTheme.TextSecondary,
            Location = new Point(16, 10),
            AutoSize = true
        };

        lblValue = new Label
        {
            Text = "0 đ",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = accentColor,
            Location = new Point(14, 30),
            Size = new Size(270, 32)
        };

        lblSub = new Label
        {
            Text = "—",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = UiTheme.TextMuted,
            Location = new Point(16, 66),
            Size = new Size(270, 20)
        };

        outer.Controls.AddRange([lblTitle, lblValue, lblSub, pnlAccent]);
        return outer;
    }

    private static Panel WrapInCard(Control child, Padding margin)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = margin,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(6)
        };
        child.Dock = DockStyle.Fill;
        card.Controls.Add(child);
        return card;
    }

    private static Chart CreateStyledChart(string titleText)
    {
        var chart = new Chart
        {
            BackColor = Color.White,
            AntiAliasing = AntiAliasingStyles.All,
            TextAntiAliasingQuality = TextAntiAliasingQuality.High
        };

        var area = new ChartArea("MainArea")
        {
            BackColor = Color.White
        };
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisX.LineColor = ColorTranslator.FromHtml("#CBD5E1");
        area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5f);
        area.AxisX.LabelStyle.ForeColor = UiTheme.TextSecondary;

        area.AxisY.MajorGrid.LineColor = ColorTranslator.FromHtml("#E2E8F0");
        area.AxisY.LineColor = ColorTranslator.FromHtml("#CBD5E1");
        area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5f);
        area.AxisY.LabelStyle.ForeColor = UiTheme.TextSecondary;

        chart.ChartAreas.Add(area);

        var title = new Title(titleText)
        {
            Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Docking = Docking.Top,
            Alignment = ContentAlignment.MiddleCenter
        };
        chart.Titles.Add(title);

        var legend = new Legend("MainLegend")
        {
            Docking = Docking.Bottom,
            Alignment = StringAlignment.Center,
            Font = new Font("Segoe UI", 8.5f),
            BackColor = Color.Transparent
        };
        chart.Legends.Add(legend);

        return chart;
    }

    // =========================================================================
    // DATA LOADING & CHART RENDERING
    // =========================================================================

    private void LoadAllStatistics()
    {
        DateTime tuNgay = _dtpTuNgay.Value.Date;
        DateTime denNgay = _dtpDenNgay.Value.Date;
        string? loaiBan = _cboLoaiBan.SelectedItem?.ToString();

        if (tuNgay > denNgay)
        {
            MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Lỗi Khoảng Thời Gian", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            // 1. KPI Tổng quan
            KpiThongKeDTO kpi = _thongKeBUS.LayKpiTongQuan(tuNgay, denNgay, loaiBan);
            _lblKpiTongDoanhThu.Text = $"{kpi.TongDoanhThu:N0} đ";
            _lblKpiTongDoanhThuSub.Text = $"Đã trừ giảm giá: {kpi.TongGiamGia:N0} đ";

            _lblKpiTienGio.Text = $"{kpi.TongTienGioChoi:N0} đ";
            _lblKpiTienGioSub.Text = $"Chiếm {kpi.TyTrongTienGio:0.0}% cơ cấu doanh thu";

            _lblKpiDichVu.Text = $"{kpi.TongTienDichVu:N0} đ";
            _lblKpiDichVuSub.Text = $"Chiếm {kpi.TyTrongDichVu:0.0}% cơ cấu doanh thu";

            _lblKpiLuotKhach.Text = $"{kpi.SoLuotKhach:N0} Hóa đơn";
            _lblKpiLuotKhachSub.Text = $"Trung bình {kpi.DoanhThuTrungBinh:N0} đ / hóa đơn";

            // 2. Doanh thu theo ngày (Chart + Grid)
            _dtDoanhThuNgay = _thongKeBUS.LayDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
            _dgvDoanhThuNgay.DataSource = _dtDoanhThuNgay;
            BindDailyRevenueChart(_dtDoanhThuNgay);

            // 3. Tỷ trọng theo loại bàn (Doughnut Chart)
            DataTable dtLoaiBan = _thongKeBUS.LayTyTrongTheoLoaiBan(tuNgay, denNgay, loaiBan);
            BindTableTypePieChart(dtLoaiBan);

            // 4. Hiệu suất khai thác từng bàn (Grid)
            _dtHieuSuatBan = _thongKeBUS.LayHieuSuatTungBan(tuNgay, denNgay, loaiBan);
            _dgvHieuSuatBan.DataSource = _dtHieuSuatBan;

            // 5. Top 5 Dịch vụ bán chạy nhất (Horizontal Bar Chart + Grid)
            DataTable dtTop5 = _thongKeBUS.LayTop5DichVuBanChay(tuNgay, denNgay, loaiBan);
            _dgvTop5DichVu.DataSource = dtTop5;
            BindTop5ServicesChart(dtTop5);

            // 6. Phân bổ lượt khách theo khung giờ (Column Chart)
            DataTable dtKhungGio = _thongKeBUS.LayLuotKhachTheoKhungGio(tuNgay, denNgay, loaiBan);
            BindTimeSlotChart(dtKhungGio);

            // 7. Danh sách cảnh báo tồn kho (TonKho <= 10)
            _dtCanhBaoTonKho = _thongKeBUS.LayCanhBaoTonKho(10);
            _dgvCanhBaoTonKho.DataSource = _dtCanhBaoTonKho;
            _lblCanhBaoHeader.Text =
                $"⚠ DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (TonKho <= 10) — Hiện có {_dtCanhBaoTonKho.Rows.Count} mặt hàng cần chú ý";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải dữ liệu thống kê:\n{ex.Message}", "Lỗi Thống Kê", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BindDailyRevenueChart(DataTable dt)
    {
        _chartDoanhThuNgay.Series.Clear();
        ChartArea area = _chartDoanhThuNgay.ChartAreas["MainArea"];
        area.AxisX.Interval = 1;
        area.AxisY.Title = "VNĐ";
        area.AxisY.TitleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        area.AxisY.LabelStyle.Format = "#,##0";

        var sGio = new Series("Tiền giờ chơi")
        {
            ChartType = SeriesChartType.StackedColumn,
            Color = ColorTranslator.FromHtml("#3B82F6"),
            IsValueShownAsLabel = false,
            IsXValueIndexed = true
        };
        sGio["PointWidth"] = "0.55";

        var sDV = new Series("Tiền dịch vụ & đồ uống")
        {
            ChartType = SeriesChartType.StackedColumn,
            Color = ColorTranslator.FromHtml("#F97316"),
            IsValueShownAsLabel = true,
            IsXValueIndexed = true,
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            LabelForeColor = UiTheme.TextPrimary
        };
        sDV["PointWidth"] = "0.55";

        decimal maxTotal = 0;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            DataRow row = dt.Rows[i];
            DateTime ngay = Convert.ToDateTime(row["Ngay"]);
            decimal tienGio = Convert.ToDecimal(row["TienGioChoi"]);
            decimal tienDV = Convert.ToDecimal(row["TienDichVu"]);
            decimal tong = tienGio + tienDV;
            if (tong > maxTotal) maxTotal = tong;

            string labelNgay = ngay.ToString("dd/MM");

            int idx1 = sGio.Points.AddXY(i + 1, (double)tienGio);
            sGio.Points[idx1].AxisLabel = labelNgay;

            int idx2 = sDV.Points.AddXY(i + 1, (double)tienDV);
            sDV.Points[idx2].AxisLabel = labelNgay;
            sDV.Points[idx2].Label = tong >= 1_000_000m
                ? $"{tong / 1_000_000m:0.00}tr"
                : $"{tong / 1_000m:0}k";
            sDV.Points[idx2].ToolTip = $"Ngày {ngay:dd/MM/yyyy}\nTiền giờ: {tienGio:N0} đ\nDịch vụ: {tienDV:N0} đ\nTổng: {tong:N0} đ";
        }

        area.AxisY.Maximum = maxTotal > 0 ? Math.Ceiling((double)maxTotal * 1.22 / 100000.0) * 100000.0 : 1000000;
        _chartDoanhThuNgay.Series.Add(sGio);
        _chartDoanhThuNgay.Series.Add(sDV);
    }

    private void BindTableTypePieChart(DataTable dt)
    {
        _chartTyTrongLoaiBan.Series.Clear();
        _chartTyTrongLoaiBan.Legends["MainLegend"].Docking = Docking.Bottom;

        var series = new Series("LoaiBan")
        {
            ChartType = SeriesChartType.Doughnut,
            IsValueShownAsLabel = true,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            LabelForeColor = Color.White
        };
        series["DoughnutRadius"] = "54";
        series["PieLabelStyle"] = "Inside";
        series["PieStartAngle"] = "270";

        Color[] palette =
        [
            ColorTranslator.FromHtml("#3B82F6"),
            ColorTranslator.FromHtml("#22C55E"),
            ColorTranslator.FromHtml("#F59E0B"),
            ColorTranslator.FromHtml("#8B5CF6")
        ];

        decimal grandTotal = 0;
        foreach (DataRow row in dt.Rows)
            grandTotal += Convert.ToDecimal(row["TongDoanhThu"]);

        int colorIdx = 0;
        foreach (DataRow row in dt.Rows)
        {
            string loai = row["LoaiBan"].ToString() ?? "";
            int soBan = Convert.ToInt32(row["SoBan"]);
            decimal dtLoai = Convert.ToDecimal(row["TongDoanhThu"]);
            double pct = grandTotal > 0 ? (double)(dtLoai / grandTotal) * 100.0 : 0;

            int ptIdx = series.Points.AddXY(loai, (double)dtLoai);
            DataPoint pt = series.Points[ptIdx];
            pt.Color = palette[colorIdx % palette.Length];
            pt.Label = $"{pct:0.0}%";
            pt.LegendText = $"{loai} ({soBan} bàn)";
            pt.ToolTip = $"{loai}: {dtLoai:N0} đ ({pct:0.1}%)";
            colorIdx++;
        }

        _chartTyTrongLoaiBan.Series.Add(series);
    }

    private void BindTop5ServicesChart(DataTable dt)
    {
        _chartTop5DichVu.Series.Clear();
        _chartTop5DichVu.Legends["MainLegend"].Enabled = false;

        ChartArea area = _chartTop5DichVu.ChartAreas["MainArea"];
        area.AxisX.Interval = 1;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisY.MajorGrid.LineColor = ColorTranslator.FromHtml("#E2E8F0");
        area.AxisY.Title = "Số lượng bán ra (Đơn vị)";
        area.AxisY.TitleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

        var series = new Series("Top5")
        {
            ChartType = SeriesChartType.Bar,
            IsValueShownAsLabel = true,
            IsXValueIndexed = true,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            LabelForeColor = UiTheme.TextPrimary
        };
        series["PointWidth"] = "0.62";

        Color[] rankColors =
        [
            ColorTranslator.FromHtml("#E11D48"), // #1
            ColorTranslator.FromHtml("#EA580C"), // #2
            ColorTranslator.FromHtml("#2563EB"), // #3
            ColorTranslator.FromHtml("#0D9488"), // #4
            ColorTranslator.FromHtml("#64748B")  // #5
        ];

        // Đảo ngược thứ tự khi thêm vào biểu đồ Bar ngang để Top 1 nằm trên cùng
        int maxVal = 0;
        int xPos = 1;
        for (int i = dt.Rows.Count - 1; i >= 0; i--)
        {
            DataRow row = dt.Rows[i];
            string tenDV = row["TenDV"].ToString() ?? "";
            int soLuong = Convert.ToInt32(row["TongSoLuong"]);
            decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
            if (soLuong > maxVal) maxVal = soLuong;

            int idx = series.Points.AddXY(xPos++, soLuong);
            DataPoint pt = series.Points[idx];
            pt.AxisLabel = tenDV;
            pt.Color = rankColors[i % rankColors.Length];
            pt.Label = $" {soLuong} ({doanhThu / 1000m:N0}k)";
            pt.ToolTip = $"{tenDV}\nSố lượng bán: {soLuong}\nDoanh thu: {doanhThu:N0} đ";
        }

        area.AxisY.Maximum = maxVal > 0 ? Math.Ceiling(maxVal * 1.38) : 10;
        _chartTop5DichVu.Series.Add(series);
    }

    private void BindTimeSlotChart(DataTable dt)
    {
        _chartKhungGio.Series.Clear();
        _chartKhungGio.Legends["MainLegend"].Enabled = false;

        ChartArea area = _chartKhungGio.ChartAreas["MainArea"];
        area.AxisX.Interval = 1;
        area.AxisY.Title = "Số lượt mở bàn (Hóa đơn)";
        area.AxisY.TitleFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        area.AxisY.LabelStyle.Format = "0";

        var series = new Series("KhungGio")
        {
            ChartType = SeriesChartType.Column,
            IsValueShownAsLabel = true,
            IsXValueIndexed = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            LabelForeColor = UiTheme.TextPrimary
        };
        series["PointWidth"] = "0.50";

        int maxVal = 0;
        int xPos = 1;
        foreach (DataRow row in dt.Rows)
        {
            int thuTu = Convert.ToInt32(row["ThuTu"]);
            string khungGio = row["KhungGio"].ToString() ?? "";
            int soLuot = Convert.ToInt32(row["SoLuotMo"]);
            decimal doanhThu = Convert.ToDecimal(row["DoanhThu"]);
            if (soLuot > maxVal) maxVal = soLuot;

            int idx = series.Points.AddXY(xPos++, soLuot);
            DataPoint pt = series.Points[idx];
            pt.AxisLabel = khungGio;
            pt.Color = thuTu switch
            {
                1 => ColorTranslator.FromHtml("#3B82F6"), // Sáng
                2 => ColorTranslator.FromHtml("#F59E0B"), // Chiều
                3 => ColorTranslator.FromHtml("#E11D48"), // Tối (Giờ vàng)
                _ => ColorTranslator.FromHtml("#7C3AED")  // Đêm
            };
            pt.Label = $"{soLuot} lượt";
            pt.ToolTip = $"{khungGio}\nSố hóa đơn: {soLuot}\nDoanh thu: {doanhThu:N0} đ";
        }

        area.AxisY.Maximum = maxVal > 0 ? Math.Ceiling(maxVal * 1.25) : 5;
        _chartKhungGio.Series.Add(series);
    }

    // =========================================================================
    // CELLFORMATTING: TÔ MÀU ĐỎ NỔI BẬT DÒNG CẢNH BÁO TỒN KHO (<= 10)
    // =========================================================================

    private void DgvCanhBaoTonKho_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _dgvCanhBaoTonKho.Rows.Count)
            return;

        DataGridViewRow row = _dgvCanhBaoTonKho.Rows[e.RowIndex];
        object? stockObj = row.Cells["colTonKho"].Value;
        if (stockObj == null || stockObj == DBNull.Value)
            return;

        int tonKho = Convert.ToInt32(stockObj);
        if (tonKho <= 5)
        {
            e.CellStyle!.BackColor = ColorTranslator.FromHtml("#FEE2E2");
            e.CellStyle.ForeColor = ColorTranslator.FromHtml("#B91C1C");
            e.CellStyle.SelectionBackColor = ColorTranslator.FromHtml("#FECACA");
            e.CellStyle.SelectionForeColor = ColorTranslator.FromHtml("#991B1B");
            e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }
        else if (tonKho <= 10)
        {
            e.CellStyle!.BackColor = ColorTranslator.FromHtml("#FFEDD5");
            e.CellStyle.ForeColor = ColorTranslator.FromHtml("#C2410C");
            e.CellStyle.SelectionBackColor = ColorTranslator.FromHtml("#FED7AA");
            e.CellStyle.SelectionForeColor = ColorTranslator.FromHtml("#9A3412");
            e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }
    }

    // =========================================================================
    // EXPORT CSV (Báo cáo doanh thu & Báo cáo nhập hàng tồn kho thấp)
    // =========================================================================

    private void HandleExportRevenueCsv()
    {
        if (_dtHieuSuatBan == null || _dtHieuSuatBan.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu doanh thu để xuất.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Title = "Xuất Báo Cáo Doanh Thu & Hiệu Suất Bàn (CSV)",
            Filter = "CSV File (*.csv)|*.csv",
            FileName = $"BaoCaoDoanhThu_{_dtpTuNgay.Value:yyyyMMdd}_{_dtpDenNgay.Value:yyyyMMdd}.csv"
        };

        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var headers = new Dictionary<string, string>
            {
                ["MaBan"] = "Mã Bàn",
                ["TenBan"] = "Tên Bàn",
                ["LoaiBan"] = "Loại Bàn",
                ["SoLuotMo"] = "Số Lượt Mở",
                ["TongGioChoi"] = "Tổng Giờ Chơi",
                ["DoanhThuGio"] = "Doanh Thu Giờ (VNĐ)",
                ["DoanhThuDichVu"] = "Doanh Thu Dịch Vụ (VNĐ)",
                ["GiamGia"] = "Giảm Giá (VNĐ)",
                ["TongCong"] = "Tổng Cộng (VNĐ)"
            };

            ThongKeBUS.XuatCsv(_dtHieuSuatBan, sfd.FileName, headers);
            MessageBox.Show($"Đã xuất báo cáo doanh thu thành công!\nĐường dẫn: {sfd.FileName}", "Xuất CSV Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi xuất file CSV:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HandleExportLowStockCsv()
    {
        if (_dtCanhBaoTonKho == null || _dtCanhBaoTonKho.Rows.Count == 0)
        {
            MessageBox.Show("Hiện không có mặt hàng nào dưới định mức tồn kho (<= 10) cần nhập.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Title = "Xuất Báo Cáo Nhập Hàng - Cảnh Báo Tồn Kho (CSV)",
            Filter = "CSV File (*.csv)|*.csv",
            FileName = $"BaoCaoNhapHang_TonKhoThap_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var headers = new Dictionary<string, string>
            {
                ["MaDV"] = "Mã Dịch Vụ",
                ["TenDV"] = "Tên Mặt Hàng",
                ["LoaiDV"] = "Nhóm Hàng",
                ["DonGia"] = "Đơn Giá Bán (VNĐ)",
                ["TonKho"] = "Tồn Kho Hiện Tại",
                ["DinhMucToiThieu"] = "Định Mức Tối Thiểu",
                ["TrangThaiCanhBao"] = "Trạng Thái Cảnh Báo"
            };

            ThongKeBUS.XuatCsv(_dtCanhBaoTonKho, sfd.FileName, headers);
            MessageBox.Show($"Đã xuất phiếu báo cáo nhập hàng thành công!\nĐường dẫn: {sfd.FileName}", "Xuất CSV Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi xuất báo cáo nhập hàng:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
