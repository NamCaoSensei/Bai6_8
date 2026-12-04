using System.Data;
using BilliardsClub.BUS;
using BilliardsClub.DTO;
using BilliardsClub.GUI.Helpers;

namespace BilliardsClub.GUI;

public class frmThanhToan : Form
{
    private readonly HoaDonBUS _hoaDonBUS = new();
    private readonly BanBidaDTO _ban;
    private readonly HoaDonDTO _hoaDon;
    private readonly DataTable _dtChiTiet;
    private readonly DateTime _gioKetThuc;

    private RadioButton _rbBlock15 = null!;
    private RadioButton _rbExactMin = null!;
    private NumericUpDown _nudGiamGia = null!;

    private Label _lblThoiGianTinh = null!;
    private Label _lblTienGio = null!;
    private Label _lblTienDichVu = null!;
    private Label _lblGiamGiaHienThi = null!;
    private Label _lblTongThanhToan = null!;

    private decimal _tienGioChoi;
    private decimal _tienDichVu;

    public frmThanhToan(BanBidaDTO ban, HoaDonDTO hoaDon, DataTable dtChiTiet)
    {
        _ban = ban;
        _hoaDon = hoaDon;
        _dtChiTiet = dtChiTiet;
        _gioKetThuc = DateTime.Now;

        AutoScaleMode = AutoScaleMode.None;
        Text = $"Thanh Toán Hóa Đơn #{hoaDon.MaHD} - {ban.TenBan}";
        Size = new Size(740, 665);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UiTheme.SurfaceBg;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout();
        RecalculateTotals();
    }

    private void InitializeLayout()
    {
        // Header
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = UiTheme.NavyHeader
        };

        var lblHeader = new Label
        {
            Text = $"💳 XÁC NHẬN THANH TOÁN HÓA ĐƠN #{_hoaDon.MaHD} — {_ban.TenBan.ToUpperInvariant()}",
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(18, 0, 0, 0)
        };
        pnlHeader.Controls.Add(lblHeader);

        // Info & Billing Rule Card
        var pnlInfo = new Panel
        {
            Location = new Point(16, 68),
            Size = new Size(692, 134),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblBan = new Label
        {
            Text = $"Bàn chơi: {_ban.TenBan} ({_ban.LoaiBan})",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Location = new Point(14, 10),
            Size = new Size(340, 24)
        };

        var lblGiaGio = new Label
        {
            Text = $"Đơn giá giờ: {_hoaDon.GiaTheoGio:N0} đ/giờ",
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = UiTheme.PrimaryBlue,
            Location = new Point(370, 10),
            Size = new Size(305, 24),
            TextAlign = ContentAlignment.MiddleRight
        };

        var lblGioVao = new Label
        {
            Text = $"Giờ bắt đầu: {_hoaDon.GioBatDau:dd/MM/yyyy HH:mm:ss}",
            Location = new Point(14, 38),
            Size = new Size(330, 22),
            ForeColor = UiTheme.TextSecondary
        };

        var lblGioRa = new Label
        {
            Text = $"Giờ kết thúc: {_gioKetThuc:dd/MM/yyyy HH:mm:ss}",
            Location = new Point(370, 38),
            Size = new Size(305, 22),
            ForeColor = UiTheme.TextSecondary,
            TextAlign = ContentAlignment.MiddleRight
        };

        var pnlSep = new Panel { Location = new Point(14, 68), Size = new Size(662, 1), BackColor = UiTheme.BorderColor };

        var lblRuleTitle = new Label
        {
            Text = "Quy tắc tính giờ chơi:",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            Location = new Point(14, 76),
            AutoSize = true
        };

        _rbBlock15 = new RadioButton
        {
            Text = "Làm tròn block 15 phút (tối thiểu 15p = 0.25 giờ)",
            Location = new Point(206, 75),
            AutoSize = true,
            Checked = true
        };
        _rbBlock15.CheckedChanged += (_, _) => RecalculateTotals();

        _rbExactMin = new RadioButton
        {
            Text = "Tính chính xác theo từng phút",
            Location = new Point(206, 102),
            AutoSize = true
        };
        _rbExactMin.CheckedChanged += (_, _) => RecalculateTotals();

        pnlInfo.Controls.AddRange([lblBan, lblGiaGio, lblGioVao, lblGioRa, pnlSep, lblRuleTitle, _rbBlock15, _rbExactMin]);

        // Itemized Service Grid
        var pnlItems = new Panel
        {
            Location = new Point(16, 212),
            Size = new Size(692, 182),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblItemsTitle = new Label
        {
            Text = "CHI TIẾT DỊCH VỤ & ĐỒ UỐNG ĐÃ GỌI",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = UiTheme.TextSecondary,
            Dock = DockStyle.Top,
            Height = 28,
            Padding = new Padding(10, 6, 0, 0),
            BackColor = ColorTranslator.FromHtml("#F8FAFC"),
            UseMnemonic = false
        };

        var dgvItems = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleDataGridView(dgvItems, allowUserSelection: false);
        dgvItems.AutoGenerateColumns = false;
        dgvItems.Columns.AddRange([
            UiTheme.CreateColumn("colTenDV", "Tên dịch vụ", "TenDV", 200, DataGridViewAutoSizeColumnMode.Fill),
            UiTheme.CreateColumn("colLoaiDV", "Nhóm hàng", "LoaiDV", 118),
            UiTheme.CreateColumn("colSoLuong", "SL", "SoLuong", 55, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colDonGia", "Đơn giá", "DonGia", 105, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colThanhTien", "Thành tiền", "ThanhTien", 118, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0")
        ]);
        dgvItems.DataSource = _dtChiTiet;

        var lblStockNote = new Label
        {
            Text = "* SqlTransaction: Tự động trừ TonKho đối với Đồ ăn & Đồ uống; bỏ qua trừ kho đối với nhóm Phụ kiện.",
            Font = new Font("Segoe UI", 8.2f, FontStyle.Italic),
            ForeColor = UiTheme.TextMuted,
            Dock = DockStyle.Bottom,
            Height = 24,
            Padding = new Padding(10, 4, 0, 0),
            BackColor = ColorTranslator.FromHtml("#FFFBEB"),
            UseMnemonic = false
        };

        pnlItems.Controls.Add(dgvItems);
        pnlItems.Controls.Add(lblItemsTitle);
        pnlItems.Controls.Add(lblStockNote);

        // Summary & Discount Card
        var pnlBill = new Panel
        {
            Location = new Point(16, 404),
            Size = new Size(692, 152),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Left: Discount controls
        var lblGiamTitle = new Label
        {
            Text = "KHUYẾN MÃI / GIẢM GIÁ (Giờ vàng / VIP):",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Location = new Point(14, 12),
            AutoSize = true
        };

        var btn0 = CreatePresetDiscountBtn("0%", 0, new Point(14, 42), 52);
        var btn5 = CreatePresetDiscountBtn("5%", 5, new Point(72, 42), 52);
        var btn10 = CreatePresetDiscountBtn("10% Giờ vàng", 10, new Point(130, 42), 118);
        var btn15 = CreatePresetDiscountBtn("15% VIP", 15, new Point(254, 42), 82);

        var lblNhapGiam = new Label
        {
            Text = "Hoặc nhập số tiền giảm (VNĐ):",
            Location = new Point(14, 86),
            AutoSize = true,
            ForeColor = UiTheme.TextSecondary
        };

        _nudGiamGia = new NumericUpDown
        {
            Location = new Point(14, 110),
            Width = 220,
            Maximum = 100000000,
            Increment = 5000,
            ThousandsSeparator = true,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right
        };
        _nudGiamGia.ValueChanged += (_, _) => UpdateFinalAmountLabels();

        // Vertical divider
        var pnlVDiv = new Panel { Location = new Point(348, 12), Size = new Size(1, 128), BackColor = UiTheme.BorderColor };

        // Right: Receipt numbers
        _lblThoiGianTinh = new Label
        {
            Location = new Point(362, 12),
            Size = new Size(316, 22),
            Font = new Font("Segoe UI", 9f),
            ForeColor = UiTheme.TextSecondary,
            TextAlign = ContentAlignment.MiddleRight
        };

        _lblTienGio = new Label
        {
            Location = new Point(362, 36),
            Size = new Size(316, 22),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            TextAlign = ContentAlignment.MiddleRight
        };

        _lblTienDichVu = new Label
        {
            Location = new Point(362, 60),
            Size = new Size(316, 22),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            TextAlign = ContentAlignment.MiddleRight
        };

        _lblGiamGiaHienThi = new Label
        {
            Location = new Point(362, 84),
            Size = new Size(316, 22),
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = UiTheme.SuccessGreen,
            TextAlign = ContentAlignment.MiddleRight
        };

        var pnlTotalDiv = new Panel { Location = new Point(362, 108), Size = new Size(316, 1), BackColor = UiTheme.BorderColor };

        _lblTongThanhToan = new Label
        {
            Location = new Point(362, 114),
            Size = new Size(316, 30),
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = UiTheme.StatusPlaying,
            TextAlign = ContentAlignment.MiddleRight
        };

        pnlBill.Controls.AddRange([
            lblGiamTitle, btn0, btn5, btn10, btn15, lblNhapGiam, _nudGiamGia, pnlVDiv,
            _lblThoiGianTinh, _lblTienGio, _lblTienDichVu, _lblGiamGiaHienThi, pnlTotalDiv, _lblTongThanhToan
        ]);

        // Footer action buttons
        var btnHuy = new Button
        {
            Text = "Hủy bỏ",
            Location = new Point(374, 570),
            Size = new Size(110, 40)
        };
        UiTheme.StyleSecondaryButton(btnHuy);
        btnHuy.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        var btnXacNhan = new Button
        {
            Text = "✔ Xác Nhận Thanh Toán",
            Location = new Point(494, 570),
            Size = new Size(214, 40)
        };
        UiTheme.StyleButton(btnXacNhan, UiTheme.StatusEmpty, fontSize: 9.5f);
        btnXacNhan.Click += (_, _) => HandleConfirmCheckout();

        Controls.AddRange([pnlHeader, pnlInfo, pnlItems, pnlBill, btnHuy, btnXacNhan]);
    }

    private Button CreatePresetDiscountBtn(string label, int percent, Point location, int width = 58)
    {
        var btn = new Button
        {
            Text = label,
            Location = location,
            Size = new Size(width, 30)
        };
        UiTheme.StyleSecondaryButton(btn, 8.5f);
        btn.Click += (_, _) =>
        {
            decimal tongTruocGiam = _tienGioChoi + _tienDichVu;
            decimal giam = Math.Round(tongTruocGiam * percent / 100m / 1000m, 0) * 1000m;
            if (giam > tongTruocGiam) giam = tongTruocGiam;
            _nudGiamGia.Value = Math.Min(_nudGiamGia.Maximum, Math.Max(0, giam));
        };
        return btn;
    }

    private void RecalculateTotals()
    {
        TinhTienGioResultDTO result = HoaDonBUS.TinhTienGio(
            _hoaDon.GioBatDau,
            _gioKetThuc,
            _hoaDon.GiaTheoGio,
            lamTronBlock15Phut: _rbBlock15.Checked);

        _tienGioChoi = result.TienGioChoi;
        _tienDichVu = HoaDonBUS.TinhTongTienDichVu(_dtChiTiet);

        decimal tongTruocGiam = _tienGioChoi + _tienDichVu;
        if (_nudGiamGia.Value > tongTruocGiam)
            _nudGiamGia.Value = tongTruocGiam;

        _lblThoiGianTinh.Text = $"Thực tế: {result.TongPhutThucTe:0.#} phút  →  Tính tiền: {result.SoGioTinhTien:0.##} giờ";
        _lblTienGio.Text = $"Tiền giờ chơi: {_tienGioChoi:N0} đ";
        _lblTienDichVu.Text = $"Tiền dịch vụ: {_tienDichVu:N0} đ";

        UpdateFinalAmountLabels();
    }

    private void UpdateFinalAmountLabels()
    {
        decimal giamGia = _nudGiamGia.Value;
        decimal tongTruocGiam = _tienGioChoi + _tienDichVu;
        if (giamGia > tongTruocGiam)
        {
            giamGia = tongTruocGiam;
            _nudGiamGia.Value = giamGia;
        }

        decimal tongTra = Math.Max(0, tongTruocGiam - giamGia);
        _lblGiamGiaHienThi.Text = $"Giảm giá: - {giamGia:N0} đ";
        _lblTongThanhToan.Text = $"TỔNG TRẢ: {tongTra:N0} đ";
    }

    private void HandleConfirmCheckout()
    {
        try
        {
            decimal giamGia = _nudGiamGia.Value;
            decimal tongTra = Math.Max(0, _tienGioChoi + _tienDichVu - giamGia);

            _hoaDonBUS.ThanhToan(
                _hoaDon.MaHD,
                _ban.MaBan,
                _gioKetThuc,
                _tienGioChoi,
                _tienDichVu,
                giamGia);

            MessageBox.Show(
                $"Thanh toán thành công Hóa đơn #{_hoaDon.MaHD} ({_ban.TenBan})!\n\n" +
                $"• Tiền giờ chơi: {_tienGioChoi:N0} đ\n" +
                $"• Tiền dịch vụ: {_tienDichVu:N0} đ\n" +
                $"• Giảm giá: {giamGia:N0} đ\n" +
                $"• TỔNG KHÁCH TRẢ: {tongTra:N0} đ\n\n" +
                $"Tồn kho Đồ ăn / Đồ uống đã được trừ an toàn bằng SqlTransaction và bàn đã chuyển về trạng thái 'Trống'.",
                "Thanh Toán Thành Công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Giao dịch thanh toán thất bại và đã được hoàn tác (Rollback) an toàn!\n\nChi tiết: {ex.Message}",
                "Lỗi Giao Dịch Thanh Toán",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
