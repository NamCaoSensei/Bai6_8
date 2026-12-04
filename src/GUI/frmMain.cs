using System.Data;
using BilliardsClub.BUS;
using BilliardsClub.DTO;
using BilliardsClub.GUI.Controls;
using BilliardsClub.GUI.Helpers;

namespace BilliardsClub.GUI;

public class frmMain : Form
{
    private readonly BanBidaBUS _banBidaBUS = new();
    private readonly MenuDichVuBUS _menuBUS = new();
    private readonly HoaDonBUS _hoaDonBUS = new();

    private readonly System.Windows.Forms.Timer _timerLive = new();

    private List<BanBidaDTO> _allTables = [];
    private List<MenuDichVuDTO> _allMenuItems = [];
    private readonly List<TableCardControl> _tableCards = [];

    private BanBidaDTO? _selectedTable;
    private HoaDonDTO? _currentHoaDon;
    private DataTable? _dtChiTietHoaDon;

    // Header & Filter controls
    private ComboBox _cboFilterLoaiBan = null!;
    private ComboBox _cboFilterTrangThai = null!;
    private Label _lblCountTrong = null!;
    private Label _lblCountDangChoi = null!;
    private Label _lblCountBaoTri = null!;
    private Label _lblClock = null!;
    private FlowLayoutPanel _flpBanBida = null!;

    // Right panel: Table detail & actions
    private Label _lblTenBanChon = null!;
    private Label _lblBadgeTrangThai = null!;
    private Label _lblChiTietBan = null!;
    private Label _lblThongTinGio = null!;
    private Button _btnMoBan = null!;
    private Button _btnBaoTri = null!;
    private ComboBox _cboBanChuyen = null!;
    private Button _btnChuyenBan = null!;

    // Right panel: Order controls (Disconnected Model)
    private ComboBox _cboLoaiDichVu = null!;
    private ComboBox _cboDichVu = null!;
    private NumericUpDown _nudSoLuong = null!;
    private Button _btnThemMon = null!;
    private Button _btnGiamSL = null!;
    private Button _btnXoaMon = null!;
    private DataGridView _dgvChiTietHoaDon = null!;

    // Right panel: Live billing summary
    private Label _lblTamTinhGio = null!;
    private Label _lblTongTienDichVu = null!;
    private Label _lblTongTamTinh = null!;
    private Button _btnThanhToan = null!;

    public frmMain()
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = "Billiards Club Management System - Quản lý Bàn Bida & Dịch vụ Giải trí";
        Size = new Size(1340, 810);
        MinimumSize = new Size(1180, 720);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UiTheme.SurfaceBg;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout();
        ConfigureTimer();

        Load += (_, _) =>
        {
            LoadMenuData();
            LoadTablesData(selectFirstPlaying: true);
        };
    }

    private void InitializeLayout()
    {
        // =====================================================================
        // 1. TOP HEADER BAR
        // =====================================================================
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = UiTheme.NavyHeader,
            Padding = new Padding(18, 0, 18, 0)
        };

        var lblBrand = new Label
        {
            Text = "🎱 BILLIARDS CLUB MANAGEMENT SYSTEM",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(18, 8)
        };

        var lblSubBrand = new Label
        {
            Text = "Hệ thống Quản lý Sơ đồ Bàn Bida Trực quan & Dịch vụ Thời gian thực",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            ForeColor = ColorTranslator.FromHtml("#BFDBFE"),
            AutoSize = true,
            Location = new Point(22, 34),
            UseMnemonic = false
        };

        var pnlNavButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 610,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 12, 0, 0),
            BackColor = Color.Transparent
        };

        var btnLamMoi = new Button { Text = "↻ Làm mới", Size = new Size(118, 36), Margin = new Padding(8, 0, 0, 0) };
        UiTheme.StyleButton(btnLamMoi, ColorTranslator.FromHtml("#334155"), fontSize: 9f);
        btnLamMoi.Click += (_, _) =>
        {
            LoadMenuData();
            LoadTablesData(_selectedTable?.MaBan);
        };

        var btnThongKe = new Button { Text = "📊 Báo cáo && Thống kê", Size = new Size(216, 36), Margin = new Padding(8, 0, 0, 0) };
        UiTheme.StyleButton(btnThongKe, UiTheme.PrimaryBlue, fontSize: 9f);
        btnThongKe.Click += (_, _) => OpenStatisticsForm();

        var btnQuanLyMenu = new Button { Text = "📋 Quản lý Menu && Bàn", Size = new Size(218, 36), Margin = new Padding(8, 0, 0, 0) };
        UiTheme.StyleButton(btnQuanLyMenu, UiTheme.TealAction, fontSize: 9f);
        btnQuanLyMenu.Click += (_, _) => OpenMenuManagerForm();

        pnlNavButtons.Controls.Add(btnLamMoi);
        pnlNavButtons.Controls.Add(btnThongKe);
        pnlNavButtons.Controls.Add(btnQuanLyMenu);

        pnlHeader.Controls.Add(lblBrand);
        pnlHeader.Controls.Add(lblSubBrand);
        pnlHeader.Controls.Add(pnlNavButtons);

        // =====================================================================
        // 2. MAIN SPLIT BODY (LEFT: Sơ đồ bàn | RIGHT: Gọi món & Thanh toán)
        // =====================================================================
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12)
        };

        var pnlLeft = BuildLeftTableMapPanel();
        var pnlRight = BuildRightControlPanel();

        // Dock order: Right first (fixed width), Left Fill
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Width = 540;
        pnlRight.Margin = new Padding(12, 0, 0, 0);

        var pnlSpacer = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = UiTheme.SurfaceBg };

        pnlLeft.Dock = DockStyle.Fill;

        pnlBody.Controls.Add(pnlLeft);
        pnlBody.Controls.Add(pnlSpacer);
        pnlBody.Controls.Add(pnlRight);

        Controls.Add(pnlBody);
        Controls.Add(pnlHeader);
    }

    private Panel BuildLeftTableMapPanel()
    {
        var container = new Panel
        {
            BackColor = UiTheme.CardBg,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Top filter + summary strip (2 clean non-overlapping rows)
        var pnlTopFilter = new Panel
        {
            Dock = DockStyle.Top,
            Height = 86,
            BackColor = Color.White
        };

        var pnlTitleRow = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40,
            BackColor = Color.White,
            Padding = new Padding(14, 8, 12, 4)
        };

        var lblSectionTitle = new Label
        {
            Text = "SƠ ĐỒ BÀN BIDA TRỰC QUAN",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Dock = DockStyle.Left,
            Width = 310,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };

        var pnlPills = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 345,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 1, 0, 0),
            BackColor = Color.Transparent
        };
        _lblCountTrong = CreateCounterPill("Trống: 0", UiTheme.StatusEmpty, 92);
        _lblCountDangChoi = CreateCounterPill("Đang chơi: 0", UiTheme.StatusPlaying, 122);
        _lblCountBaoTri = CreateCounterPill("Bảo trì: 0", UiTheme.StatusMaintenance, 96);
        pnlPills.Controls.Add(_lblCountBaoTri);
        pnlPills.Controls.Add(_lblCountDangChoi);
        pnlPills.Controls.Add(_lblCountTrong);

        pnlTitleRow.Controls.Add(lblSectionTitle);
        pnlTitleRow.Controls.Add(pnlPills);

        var pnlFilterRow = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        var lblFilterLoai = new Label { Text = "Loại bàn:", Location = new Point(14, 11), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _cboFilterLoaiBan = new ComboBox
        {
            Location = new Point(92, 7),
            Width = 175,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboFilterLoaiBan.Items.AddRange(["Tất cả loại bàn", "Pool (Lỗ)", "Carom (Phăng)", "Snooker"]);
        _cboFilterLoaiBan.SelectedIndex = 0;
        _cboFilterLoaiBan.SelectedIndexChanged += (_, _) => RenderTableCards();

        var lblFilterTT = new Label { Text = "Trạng thái:", Location = new Point(284, 11), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _cboFilterTrangThai = new ComboBox
        {
            Location = new Point(374, 7),
            Width = 158,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboFilterTrangThai.Items.AddRange(["Tất cả", "Trống", "Đang chơi", "Bảo trì"]);
        _cboFilterTrangThai.SelectedIndex = 0;
        _cboFilterTrangThai.SelectedIndexChanged += (_, _) => RenderTableCards();

        pnlFilterRow.Controls.AddRange([lblFilterLoai, _cboFilterLoaiBan, lblFilterTT, _cboFilterTrangThai]);

        var pnlDivider = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = UiTheme.BorderColor
        };

        pnlTopFilter.Controls.Add(pnlFilterRow);
        pnlTopFilter.Controls.Add(pnlTitleRow);
        pnlTopFilter.Controls.Add(pnlDivider);

        // FlowLayoutPanel for dynamic table cards
        _flpBanBida = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = ColorTranslator.FromHtml("#F8FAFC"),
            Padding = new Padding(8, 10, 4, 8)
        };
        UiTheme.EnableDoubleBuffering(_flpBanBida);

        // Bottom legend + live clock bar
        var pnlLegend = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 38,
            BackColor = Color.White,
            Padding = new Padding(12, 0, 12, 0)
        };
        var pnlLegendBorder = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UiTheme.BorderColor };

        var lblLegend = new Label
        {
            Text = "Chú thích:  ■ Trống (Xanh lá)   ■ Đang chơi (Cam đỏ - Đếm giờ)   ■ Bảo trì (Xám)",
            Font = new Font("Segoe UI", 8.2f, FontStyle.Regular),
            ForeColor = UiTheme.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };

        _lblClock = new Label
        {
            Text = DateTime.Now.ToString("HH:mm:ss  |  dd/MM/yyyy"),
            Font = new Font("Consolas", 8.8f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Dock = DockStyle.Right,
            Width = 205,
            TextAlign = ContentAlignment.MiddleRight
        };

        pnlLegend.Controls.Add(lblLegend);
        pnlLegend.Controls.Add(_lblClock);
        pnlLegend.Controls.Add(pnlLegendBorder);

        container.Controls.Add(_flpBanBida);
        container.Controls.Add(pnlTopFilter);
        container.Controls.Add(pnlLegend);

        return container;
    }

    private static Label CreateCounterPill(string text, Color backColor, int width)
    {
        return new Label
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
            Margin = new Padding(6, 0, 0, 0),
            AutoSize = false,
            Size = new Size(width, 24),
            TextAlign = ContentAlignment.MiddleCenter,
            UseMnemonic = false
        };
    }

    private Panel BuildRightControlPanel()
    {
        var rightRoot = new Panel { BackColor = UiTheme.SurfaceBg };

        // =====================================================================
        // CARD 1: THÔNG TIN BÀN ĐANG CHỌN & THAO TÁC MỞ / CHUYỂN BÀN
        // =====================================================================
        var pnlTableInfo = new Panel
        {
            Dock = DockStyle.Top,
            Height = 166,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12)
        };

        _lblTenBanChon = new Label
        {
            Text = "Chưa chọn bàn",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Location = new Point(12, 10),
            Size = new Size(340, 28)
        };

        _lblBadgeTrangThai = new Label
        {
            Text = "—",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = UiTheme.StatusMaintenance,
            Location = new Point(416, 12),
            Size = new Size(108, 26),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _lblChiTietBan = new Label
        {
            Text = "Hãy nhấp vào một bàn trên sơ đồ để thao tác.",
            Font = new Font("Segoe UI", 9f),
            ForeColor = UiTheme.TextSecondary,
            Location = new Point(12, 42),
            Size = new Size(512, 20)
        };

        _lblThongTinGio = new Label
        {
            Text = "Hóa đơn: —   |   Giờ vào: —   |   Đã chơi: —",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            Location = new Point(12, 65),
            Size = new Size(512, 22)
        };

        // Row actions: Mở bàn + Bảo trì
        _btnMoBan = new Button
        {
            Text = "▶ Mở bàn",
            Location = new Point(12, 92),
            Size = new Size(128, 32)
        };
        UiTheme.StyleButton(_btnMoBan, UiTheme.StatusEmpty);
        _btnMoBan.Click += (_, _) => HandleMoBan();

        _btnBaoTri = new Button
        {
            Text = "🔧 Bảo trì",
            Location = new Point(148, 92),
            Size = new Size(116, 32)
        };
        UiTheme.StyleButton(_btnBaoTri, UiTheme.StatusMaintenance);
        _btnBaoTri.Click += (_, _) => HandleToggleBaoTri();

        // Transfer table inline row
        var lblChuyen = new Label
        {
            Text = "Chuyển tới:",
            Location = new Point(12, 134),
            AutoSize = true,
            ForeColor = UiTheme.TextSecondary
        };

        _cboBanChuyen = new ComboBox
        {
            Location = new Point(106, 130),
            Width = 266,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        _btnChuyenBan = new Button
        {
            Text = "⇄ Chuyển bàn",
            Location = new Point(380, 128),
            Size = new Size(144, 30)
        };
        UiTheme.StyleButton(_btnChuyenBan, UiTheme.TealAction);
        _btnChuyenBan.Click += (_, _) => HandleChuyenBan();

        pnlTableInfo.Controls.AddRange([
            _lblTenBanChon, _lblBadgeTrangThai, _lblChiTietBan, _lblThongTinGio,
            _btnMoBan, _btnBaoTri, lblChuyen, _cboBanChuyen, _btnChuyenBan
        ]);

        // =====================================================================
        // CARD 2: GỌI ĐỒ UỐNG / ĐỒ ĂN / PHỤ KIỆN (DISCONNECTED MODEL)
        // =====================================================================
        var pnlOrderBox = new Panel
        {
            Dock = DockStyle.Top,
            Height = 122,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblOrderHeader = new Label
        {
            Text = "GỌI ĐỒ UỐNG / ĐỒ ĂN / THUÊ PHỤ KIỆN",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Location = new Point(12, 10),
            AutoSize = true
        };

        _cboLoaiDichVu = new ComboBox
        {
            Location = new Point(12, 36),
            Width = 118,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboLoaiDichVu.Items.AddRange(["Tất cả", "Đồ uống", "Đồ ăn", "Phụ kiện"]);
        _cboLoaiDichVu.SelectedIndex = 0;
        _cboLoaiDichVu.SelectedIndexChanged += (_, _) => PopulateMenuComboBox();

        _cboDichVu = new ComboBox
        {
            Location = new Point(136, 36),
            Width = 388,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        var lblSL = new Label
        {
            Text = "Số lượng:",
            Location = new Point(12, 79),
            AutoSize = true,
            ForeColor = UiTheme.TextSecondary
        };

        _nudSoLuong = new NumericUpDown
        {
            Location = new Point(94, 75),
            Width = 54,
            Minimum = 1,
            Maximum = 99,
            Value = 1,
            TextAlign = HorizontalAlignment.Center
        };

        _btnThemMon = new Button
        {
            Text = "+ Thêm món",
            Location = new Point(156, 73),
            Size = new Size(122, 32)
        };
        UiTheme.StyleButton(_btnThemMon, UiTheme.PrimaryBlue, fontSize: 9f);
        _btnThemMon.Click += (_, _) => HandleThemMon();

        _btnGiamSL = new Button
        {
            Text = "- Giảm SL",
            Location = new Point(286, 73),
            Size = new Size(112, 32)
        };
        UiTheme.StyleButton(_btnGiamSL, UiTheme.WarningAmber, fontSize: 9f);
        _btnGiamSL.Click += (_, _) => HandleGiamSoLuong();

        _btnXoaMon = new Button
        {
            Text = "✕ Xóa món",
            Location = new Point(406, 73),
            Size = new Size(118, 32)
        };
        UiTheme.StyleButton(_btnXoaMon, UiTheme.DangerRed, fontSize: 9f);
        _btnXoaMon.Click += (_, _) => HandleXoaMon();

        pnlOrderBox.Controls.AddRange([
            lblOrderHeader, _cboLoaiDichVu, _cboDichVu,
            lblSL, _nudSoLuong, _btnThemMon, _btnGiamSL, _btnXoaMon
        ]);

        // =====================================================================
        // CARD 3: DATAGRIDVIEW CHI TIẾT HÓA ĐƠN (AutoGenerateColumns = false)
        // =====================================================================
        var pnlGridContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblGridTitle = new Label
        {
            Text = "CHI TIẾT DỊCH VỤ ĐÃ GỌI (SqlDataAdapter + DataTable)",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = UiTheme.TextSecondary,
            Dock = DockStyle.Top,
            Height = 28,
            Padding = new Padding(10, 6, 0, 0),
            BackColor = ColorTranslator.FromHtml("#F8FAFC")
        };

        _dgvChiTietHoaDon = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleDataGridView(_dgvChiTietHoaDon);
        _dgvChiTietHoaDon.AutoGenerateColumns = false;
        _dgvChiTietHoaDon.Columns.AddRange([
            UiTheme.CreateColumn("colTenDV", "Tên dịch vụ", "TenDV", 150, DataGridViewAutoSizeColumnMode.Fill),
            UiTheme.CreateColumn("colLoaiDV", "Nhóm", "LoaiDV", 90),
            UiTheme.CreateColumn("colSoLuong", "SL", "SoLuong", 46, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colDonGia", "Đơn giá", "DonGia", 92, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colThanhTien", "Thành tiền", "ThanhTien", 112, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0")
        ]);

        pnlGridContainer.Controls.Add(_dgvChiTietHoaDon);
        pnlGridContainer.Controls.Add(lblGridTitle);

        // =====================================================================
        // CARD 4: TẠM TÍNH & NÚT THANH TOÁN
        // =====================================================================
        var pnlSummary = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 132,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12, 8, 12, 10)
        };

        _lblTamTinhGio = new Label
        {
            Text = "Tạm tính tiền giờ (block 15p): 0 đ",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = UiTheme.TextSecondary,
            Location = new Point(12, 8),
            Size = new Size(512, 22),
            UseMnemonic = false
        };

        _lblTongTienDichVu = new Label
        {
            Text = "Tiền dịch vụ & đồ uống: 0 đ",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = UiTheme.TextSecondary,
            Location = new Point(12, 31),
            Size = new Size(512, 22),
            UseMnemonic = false
        };

        _lblTongTamTinh = new Label
        {
            Text = "TỔNG TẠM TÍNH: 0 đ",
            Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
            ForeColor = UiTheme.StatusPlaying,
            Location = new Point(12, 54),
            Size = new Size(512, 26),
            UseMnemonic = false
        };

        _btnThanhToan = new Button
        {
            Text = "💳 THANH TOÁN && IN HÓA ĐƠN",
            Location = new Point(12, 84),
            Size = new Size(512, 38)
        };
        UiTheme.StyleButton(_btnThanhToan, UiTheme.SuccessGreen, fontSize: 10.5f);
        _btnThanhToan.Click += (_, _) => HandleThanhToan();

        pnlSummary.Controls.AddRange([_lblTamTinhGio, _lblTongTienDichVu, _lblTongTamTinh, _btnThanhToan]);

        // Add to rightRoot in proper docking order
        var sp1 = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = UiTheme.SurfaceBg };
        var sp2 = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = UiTheme.SurfaceBg };
        var sp3 = new Panel { Dock = DockStyle.Bottom, Height = 8, BackColor = UiTheme.SurfaceBg };

        rightRoot.Controls.Add(pnlGridContainer);
        rightRoot.Controls.Add(sp2);
        rightRoot.Controls.Add(pnlOrderBox);
        rightRoot.Controls.Add(sp1);
        rightRoot.Controls.Add(pnlTableInfo);
        rightRoot.Controls.Add(sp3);
        rightRoot.Controls.Add(pnlSummary);

        return rightRoot;
    }

    private void ConfigureTimer()
    {
        _timerLive.Interval = 1000;
        _timerLive.Tick += (_, _) =>
        {
            DateTime now = DateTime.Now;
            _lblClock.Text = now.ToString("HH:mm:ss  |  dd/MM/yyyy");

            foreach (TableCardControl card in _tableCards)
            {
                if (card.TableData.TrangThai == "Đang chơi")
                {
                    card.UpdateElapsedTime(now);
                }
            }

            UpdateSelectedTableLiveBilling(now);
        };
        _timerLive.Start();
    }

    // =========================================================================
    // DATA LOADING & RENDERING
    // =========================================================================

    private void LoadMenuData()
    {
        try
        {
            _allMenuItems = _menuBUS.LayDanhSachMenu();
            PopulateMenuComboBox();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh sách menu dịch vụ:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PopulateMenuComboBox()
    {
        string loai = _cboLoaiDichVu.SelectedItem?.ToString() ?? "Tất cả";
        int? selectedMaDV = (_cboDichVu.SelectedItem as MenuDichVuDTO)?.MaDV;

        List<MenuDichVuDTO> filtered = loai == "Tất cả"
            ? _allMenuItems
            : _allMenuItems.Where(x => x.LoaiDV == loai).ToList();

        _cboDichVu.DataSource = null;
        _cboDichVu.DisplayMember = nameof(MenuDichVuDTO.DisplayMenu);
        _cboDichVu.ValueMember = nameof(MenuDichVuDTO.MaDV);
        _cboDichVu.DataSource = filtered;

        if (selectedMaDV.HasValue)
        {
            int idx = filtered.FindIndex(x => x.MaDV == selectedMaDV.Value);
            if (idx >= 0) _cboDichVu.SelectedIndex = idx;
        }
    }

    private void LoadTablesData(int? preserveMaBan = null, bool selectFirstPlaying = false)
    {
        try
        {
            _allTables = _banBidaBUS.LayDanhSachBan();
            UpdateStatusCounters();
            RenderTableCards();

            BanBidaDTO? toSelect = null;
            if (preserveMaBan.HasValue)
            {
                toSelect = _allTables.FirstOrDefault(t => t.MaBan == preserveMaBan.Value);
            }
            if (toSelect == null && selectFirstPlaying)
            {
                toSelect = _allTables.FirstOrDefault(t => t.TrangThai == "Đang chơi") ?? _allTables.FirstOrDefault();
            }
            if (toSelect == null && _selectedTable != null)
            {
                toSelect = _allTables.FirstOrDefault(t => t.MaBan == _selectedTable.MaBan);
            }

            if (toSelect != null)
            {
                SelectTable(toSelect);
            }
            else
            {
                ClearSelectedTableUI();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải sơ đồ bàn bida:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateStatusCounters()
    {
        int trong = _allTables.Count(t => t.TrangThai == "Trống");
        int dangChoi = _allTables.Count(t => t.TrangThai == "Đang chơi");
        int baoTri = _allTables.Count(t => t.TrangThai == "Bảo trì");

        _lblCountTrong.Text = $"Trống: {trong}";
        _lblCountDangChoi.Text = $"Đang chơi: {dangChoi}";
        _lblCountBaoTri.Text = $"Bảo trì: {baoTri}";
    }

    private void RenderTableCards()
    {
        string loaiFilter = _cboFilterLoaiBan.SelectedItem?.ToString() ?? "Tất cả loại bàn";
        string ttFilter = _cboFilterTrangThai.SelectedItem?.ToString() ?? "Tất cả";

        IEnumerable<BanBidaDTO> query = _allTables;
        if (!loaiFilter.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase))
            query = query.Where(t => t.LoaiBan == loaiFilter);
        if (!ttFilter.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase))
            query = query.Where(t => t.TrangThai == ttFilter);

        _flpBanBida.SuspendLayout();
        foreach (TableCardControl oldCard in _tableCards)
        {
            oldCard.Dispose();
        }
        _tableCards.Clear();
        _flpBanBida.Controls.Clear();

        foreach (BanBidaDTO ban in query)
        {
            var card = new TableCardControl(ban)
            {
                IsSelected = _selectedTable != null && _selectedTable.MaBan == ban.MaBan
            };
            card.TableClicked += (_, clickedTable) => SelectTable(clickedTable);
            _tableCards.Add(card);
            _flpBanBida.Controls.Add(card);
        }

        _flpBanBida.ResumeLayout();
    }

    public void SelectTableById(int maBan)
    {
        BanBidaDTO? table = _allTables.FirstOrDefault(t => t.MaBan == maBan);
        if (table != null)
            SelectTable(table);
    }

    private void SelectTable(BanBidaDTO table)
    {
        _selectedTable = table;

        foreach (TableCardControl card in _tableCards)
        {
            card.IsSelected = card.TableData.MaBan == table.MaBan;
        }

        _lblTenBanChon.Text = table.TenBan;
        _lblBadgeTrangThai.Text = table.TrangThai.ToUpperInvariant();
        _lblBadgeTrangThai.BackColor = UiTheme.GetTableStatusColor(table.TrangThai);
        _lblChiTietBan.Text = $"Loại bàn: {table.LoaiBan}   •   Đơn giá: {table.GiaTheoGio:N0} đ/giờ";

        bool isTrong = table.TrangThai == "Trống";
        bool isDangChoi = table.TrangThai == "Đang chơi";
        bool isBaoTri = table.TrangThai == "Bảo trì";

        // Trạng thái các nút thao tác theo đúng nghiệp vụ
        _btnMoBan.Enabled = isTrong;
        _btnMoBan.BackColor = isTrong ? UiTheme.StatusEmpty : ColorTranslator.FromHtml("#94A3B8");

        _btnBaoTri.Enabled = !isDangChoi;
        _btnBaoTri.Text = isBaoTri ? "✔ Mở lại bàn" : "🔧 Bảo trì";
        _btnBaoTri.BackColor = !isDangChoi ? UiTheme.StatusMaintenance : ColorTranslator.FromHtml("#CBD5E1");

        SetOrderControlsEnabled(isDangChoi);

        // Nạp danh sách bàn trống cho chức năng Chuyển bàn
        List<BanBidaDTO> banTrongList = _allTables
            .Where(t => t.TrangThai == "Trống" && t.MaBan != table.MaBan)
            .ToList();

        _cboBanChuyen.DataSource = null;
        _cboBanChuyen.DisplayMember = nameof(BanBidaDTO.DisplayInfo);
        _cboBanChuyen.ValueMember = nameof(BanBidaDTO.MaBan);
        _cboBanChuyen.DataSource = banTrongList;
        _cboBanChuyen.Enabled = isDangChoi && banTrongList.Count > 0;
        _btnChuyenBan.Enabled = isDangChoi && banTrongList.Count > 0;
        _btnChuyenBan.BackColor = _btnChuyenBan.Enabled ? UiTheme.TealAction : ColorTranslator.FromHtml("#94A3B8");

        if (isDangChoi)
        {
            LoadActiveInvoiceForTable(table.MaBan);
        }
        else
        {
            _currentHoaDon = null;
            _dtChiTietHoaDon = null;
            _dgvChiTietHoaDon.DataSource = null;

            _lblThongTinGio.Text = isBaoTri
                ? "⚠ Bàn đang bảo trì — đã vô hiệu hóa thao tác mở bàn."
                : "Bàn đang trống — bấm [▶ Mở bàn] để bắt đầu tính giờ chơi.";

            _lblTamTinhGio.Text = "Tạm tính tiền giờ (block 15p): 0 đ";
            _lblTongTienDichVu.Text = "Tiền dịch vụ & đồ uống: 0 đ";
            _lblTongTamTinh.Text = "TỔNG TẠM TÍNH: 0 đ";
        }
    }

    private void SetOrderControlsEnabled(bool enabled)
    {
        _cboLoaiDichVu.Enabled = enabled;
        _cboDichVu.Enabled = enabled;
        _nudSoLuong.Enabled = enabled;
        _btnThemMon.Enabled = enabled;
        _btnGiamSL.Enabled = enabled;
        _btnXoaMon.Enabled = enabled;
        _btnThanhToan.Enabled = enabled;

        _btnThemMon.BackColor = enabled ? UiTheme.PrimaryBlue : ColorTranslator.FromHtml("#94A3B8");
        _btnGiamSL.BackColor = enabled ? UiTheme.WarningAmber : ColorTranslator.FromHtml("#94A3B8");
        _btnXoaMon.BackColor = enabled ? UiTheme.DangerRed : ColorTranslator.FromHtml("#94A3B8");
        _btnThanhToan.BackColor = enabled ? UiTheme.SuccessGreen : ColorTranslator.FromHtml("#94A3B8");
    }

    private void LoadActiveInvoiceForTable(int maBan)
    {
        try
        {
            _currentHoaDon = _hoaDonBUS.LayHoaDonDangMo(maBan);
            if (_currentHoaDon == null)
            {
                _dtChiTietHoaDon = null;
                _dgvChiTietHoaDon.DataSource = null;
                _lblThongTinGio.Text = "Không tìm thấy hóa đơn đang mở cho bàn này.";
                return;
            }

            // Nạp chi tiết hóa đơn bằng Disconnected Model (SqlDataAdapter + DataTable)
            _dtChiTietHoaDon = _hoaDonBUS.LayChiTietHoaDon(_currentHoaDon.MaHD);
            _dgvChiTietHoaDon.DataSource = _dtChiTietHoaDon;

            UpdateSelectedTableLiveBilling(DateTime.Now);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải chi tiết hóa đơn:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateSelectedTableLiveBilling(DateTime now)
    {
        if (_selectedTable == null || _selectedTable.TrangThai != "Đang chơi" || _currentHoaDon == null)
            return;

        TimeSpan elapsed = now - _currentHoaDon.GioBatDau;
        if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;

        int totalHours = (int)elapsed.TotalHours;
        _lblThongTinGio.Text =
            $"Hóa đơn: #{_currentHoaDon.MaHD}   |   Bắt đầu: {_currentHoaDon.GioBatDau:HH:mm:ss}   |   Đã chơi: {totalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";

        TinhTienGioResultDTO gioResult = HoaDonBUS.TinhTienGio(
            _currentHoaDon.GioBatDau,
            now,
            _currentHoaDon.GiaTheoGio,
            lamTronBlock15Phut: true);

        decimal tienDichVu = HoaDonBUS.TinhTongTienDichVu(_dtChiTietHoaDon);
        decimal tongTamTinh = gioResult.TienGioChoi + tienDichVu;

        _lblTamTinhGio.Text =
            $"Tạm tính tiền giờ ({gioResult.SoGioTinhTien:0.##} giờ - block 15p): {gioResult.TienGioChoi:N0} đ";
        _lblTongTienDichVu.Text = $"Tiền dịch vụ & đồ uống: {tienDichVu:N0} đ";
        _lblTongTamTinh.Text = $"TỔNG TẠM TÍNH: {tongTamTinh:N0} đ";
    }

    private void ClearSelectedTableUI()
    {
        _selectedTable = null;
        _currentHoaDon = null;
        _dtChiTietHoaDon = null;
        _dgvChiTietHoaDon.DataSource = null;
        _lblTenBanChon.Text = "Chưa chọn bàn";
        _lblBadgeTrangThai.Text = "—";
        _lblBadgeTrangThai.BackColor = UiTheme.StatusMaintenance;
        _btnMoBan.Enabled = false;
        _btnBaoTri.Enabled = false;
        _btnChuyenBan.Enabled = false;
        SetOrderControlsEnabled(false);
    }

    // =========================================================================
    // BUSINESS ACTIONS
    // =========================================================================

    private void HandleMoBan()
    {
        if (_selectedTable == null) return;

        try
        {
            int maHD = _hoaDonBUS.MoBan(_selectedTable.MaBan);
            int maBan = _selectedTable.MaBan;
            LoadTablesData(maBan);
            MessageBox.Show(
                $"Đã mở {_selectedTable?.TenBan} thành công! (Mã hóa đơn #{maHD})",
                "Mở Bàn Thành Công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không Thể Mở Bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HandleToggleBaoTri()
    {
        if (_selectedTable == null) return;

        try
        {
            string action = _selectedTable.TrangThai == "Bảo trì" ? "mở lại trạng thái Trống cho" : "chuyển sang trạng thái Bảo trì cho";
            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn {action} '{_selectedTable.TenBan}'?",
                "Xác Nhận Trạng Thái Bàn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            int maBan = _selectedTable.MaBan;
            _banBidaBUS.ChuyenTrangThaiBaoTri(maBan);
            LoadTablesData(maBan);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HandleChuyenBan()
    {
        if (_selectedTable == null || _cboBanChuyen.SelectedItem is not BanBidaDTO banMoi)
            return;

        DialogResult confirm = MessageBox.Show(
            $"Xác nhận chuyển hóa đơn #{_currentHoaDon?.MaHD} từ '{_selectedTable.TenBan}' sang '{banMoi.TenBan}'?",
            "Xác Nhận Chuyển Bàn",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            string tenBanCu = _selectedTable.TenBan;
            _hoaDonBUS.ChuyenBan(_selectedTable.MaBan, banMoi.MaBan);
            LoadTablesData(banMoi.MaBan);
            MessageBox.Show(
                $"Đã chuyển hóa đơn từ {tenBanCu} sang {banMoi.TenBan} thành công!",
                "Chuyển Bàn Thành Công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi Chuyển Bàn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HandleThemMon()
    {
        if (_currentHoaDon == null || _dtChiTietHoaDon == null)
            return;

        if (_cboDichVu.SelectedItem is not MenuDichVuDTO selectedDV)
        {
            MessageBox.Show("Vui lòng chọn dịch vụ cần thêm.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int soLuong = (int)_nudSoLuong.Value;

        try
        {
            _hoaDonBUS.ThemMonVaoHoaDon(_currentHoaDon.MaHD, _dtChiTietHoaDon, selectedDV.MaDV, soLuong);
            _nudSoLuong.Value = 1;
            UpdateSelectedTableLiveBilling(DateTime.Now);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Cảnh Báo Tồn Kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi thêm dịch vụ:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HandleGiamSoLuong()
    {
        if (_dtChiTietHoaDon == null || _dgvChiTietHoaDon.CurrentRow?.DataBoundItem is not DataRowView drv)
        {
            MessageBox.Show("Vui lòng chọn một món trên bảng chi tiết hóa đơn để giảm số lượng.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            int maDV = Convert.ToInt32(drv["MaDV"]);
            _hoaDonBUS.GiamSoLuongMon(_dtChiTietHoaDon, maDV, 1);
            UpdateSelectedTableLiveBilling(DateTime.Now);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi cập nhật số lượng:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HandleXoaMon()
    {
        if (_dtChiTietHoaDon == null || _dgvChiTietHoaDon.CurrentRow?.DataBoundItem is not DataRowView drv)
        {
            MessageBox.Show("Vui lòng chọn một món trên bảng chi tiết hóa đơn để xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string tenDV = drv["TenDV"]?.ToString() ?? "món đã chọn";
        DialogResult confirm = MessageBox.Show(
            $"Xác nhận hủy/xóa '{tenDV}' khỏi hóa đơn hiện tại?",
            "Xác Nhận Xóa Món",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            int maDV = Convert.ToInt32(drv["MaDV"]);
            _hoaDonBUS.XoaMonKhoiHoaDon(_dtChiTietHoaDon, maDV);
            UpdateSelectedTableLiveBilling(DateTime.Now);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi xóa món:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HandleThanhToan()
    {
        if (_selectedTable == null || _currentHoaDon == null || _dtChiTietHoaDon == null)
            return;

        using var frmTT = new frmThanhToan(_selectedTable, _currentHoaDon, _dtChiTietHoaDon);
        if (frmTT.ShowDialog(this) == DialogResult.OK)
        {
            int maBan = _selectedTable.MaBan;
            LoadMenuData(); // Cập nhật lại tồn kho mới sau khi SqlTransaction trừ kho
            LoadTablesData(maBan);
        }
    }

    private void OpenStatisticsForm()
    {
        using var frm = new frmStatistics();
        frm.ShowDialog(this);
    }

    private void OpenMenuManagerForm()
    {
        using var frm = new frmQuanLyMenu();
        frm.ShowDialog(this);
        LoadMenuData();
        LoadTablesData(_selectedTable?.MaBan);
    }
}
