using BilliardsClub.BUS;
using BilliardsClub.DTO;
using BilliardsClub.GUI.Helpers;

namespace BilliardsClub.GUI;

public class frmQuanLyMenu : Form
{
    private readonly MenuDichVuBUS _menuBUS = new();
    private readonly BanBidaBUS _banBUS = new();

    // Tab 1: Menu & Kho
    private TextBox _txtSearchMenu = null!;
    private ComboBox _cboFilterLoaiDV = null!;
    private DataGridView _dgvMenu = null!;
    private TextBox _txtTenDV = null!;
    private ComboBox _cboLoaiDV = null!;
    private NumericUpDown _nudDonGia = null!;
    private NumericUpDown _nudTonKho = null!;
    private NumericUpDown _nudSoLuongNhap = null!;
    private int _selectedMaDV;

    // Tab 2: Danh sách Bàn Bida
    private DataGridView _dgvBan = null!;
    private TextBox _txtTenBan = null!;
    private ComboBox _cboLoaiBan = null!;
    private NumericUpDown _nudGiaGio = null!;
    private ComboBox _cboTrangThaiBan = null!;
    private int _selectedMaBan;

    public frmQuanLyMenu()
    {
        AutoScaleMode = AutoScaleMode.None;
        Text = "Quản Lý Menu Dịch Vụ, Kho Hàng & Bàn Bida (frmQuanLyMenu)";
        Size = new Size(1120, 690);
        MinimumSize = new Size(980, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UiTheme.SurfaceBg;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout();

        Load += (_, _) =>
        {
            LoadMenuGrid();
            LoadBanGrid();
        };
    }

    private void InitializeLayout()
    {
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = UiTheme.NavyHeader
        };

        var lblHeader = new Label
        {
            Text = "📋 QUẢN LÝ MENU DỊCH VỤ, KHO HÀNG & DANH SÁCH BÀN BIDA",
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0),
            UseMnemonic = false
        };
        pnlHeader.Controls.Add(lblHeader);

        var pnlBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Padding = new Point(16, 6)
        };

        var tpMenu = new TabPage("🍹 Quản lý Menu & Tồn Kho") { BackColor = UiTheme.SurfaceBg, Padding = new Padding(8) };
        BuildMenuTab(tpMenu);

        var tpBan = new TabPage("🎱 Quản lý Bàn Bida") { BackColor = UiTheme.SurfaceBg, Padding = new Padding(8) };
        BuildBanTab(tpBan);

        tabs.TabPages.Add(tpMenu);
        tabs.TabPages.Add(tpBan);

        pnlBody.Controls.Add(tabs);
        Controls.Add(pnlBody);
        Controls.Add(pnlHeader);
    }

    // =========================================================================
    // TAB 1: MENU DỊCH VỤ & NHẬP KHO
    // =========================================================================

    private void BuildMenuTab(TabPage tab)
    {
        // Right form card
        var pnlForm = new Panel
        {
            Dock = DockStyle.Right,
            Width = 345,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(14)
        };

        var lblFormTitle = new Label
        {
            Text = "THÔNG TIN DỊCH VỤ",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Location = new Point(14, 14),
            AutoSize = true
        };

        var lblTen = new Label { Text = "Tên dịch vụ / món:", Location = new Point(14, 48), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _txtTenDV = new TextBox { Location = new Point(14, 70), Width = 312 };

        var lblLoai = new Label { Text = "Nhóm dịch vụ:", Location = new Point(14, 108), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _cboLoaiDV = new ComboBox
        {
            Location = new Point(14, 130),
            Width = 312,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboLoaiDV.Items.AddRange(["Đồ uống", "Đồ ăn", "Phụ kiện"]);
        _cboLoaiDV.SelectedIndex = 0;

        var lblGia = new Label { Text = "Đơn giá bán (VNĐ):", Location = new Point(14, 168), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _nudDonGia = new NumericUpDown
        {
            Location = new Point(14, 190),
            Width = 312,
            Maximum = 50000000,
            Increment = 5000,
            ThousandsSeparator = true,
            Value = 20000
        };

        var lblKho = new Label { Text = "Số lượng tồn kho:", Location = new Point(14, 228), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _nudTonKho = new NumericUpDown
        {
            Location = new Point(14, 250),
            Width = 312,
            Maximum = 100000,
            Value = 20
        };

        var btnThem = new Button { Text = "+ Thêm mới", Location = new Point(14, 294), Size = new Size(150, 36) };
        UiTheme.StyleButton(btnThem, UiTheme.StatusEmpty);
        btnThem.Click += (_, _) => HandleThemDichVu();

        var btnCapNhat = new Button { Text = "💾 Cập nhật", Location = new Point(176, 294), Size = new Size(150, 36) };
        UiTheme.StyleButton(btnCapNhat, UiTheme.PrimaryBlue);
        btnCapNhat.Click += (_, _) => HandleCapNhatDichVu();

        var btnXoa = new Button { Text = "✕ Xóa món", Location = new Point(14, 340), Size = new Size(150, 36) };
        UiTheme.StyleButton(btnXoa, UiTheme.DangerRed);
        btnXoa.Click += (_, _) => HandleXoaDichVu();

        var btnClear = new Button { Text = "↺ Làm trống", Location = new Point(176, 340), Size = new Size(150, 36) };
        UiTheme.StyleSecondaryButton(btnClear);
        btnClear.Click += (_, _) => ClearMenuInputs();

        // Quick stock import box
        var grpNhapKho = new GroupBox
        {
            Text = "Nhập thêm hàng vào kho nhanh",
            Location = new Point(14, 396),
            Size = new Size(312, 108),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader
        };

        var lblSLNhap = new Label { Text = "Số lượng nhập thêm:", Location = new Point(12, 30), AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = UiTheme.TextSecondary };
        _nudSoLuongNhap = new NumericUpDown { Location = new Point(176, 26), Width = 120, Minimum = 1, Maximum = 10000, Value = 20 };

        var btnNhapKho = new Button { Text = "📦 Xác nhận Nhập Kho", Location = new Point(12, 62), Size = new Size(284, 34) };
        UiTheme.StyleButton(btnNhapKho, UiTheme.TealAction);
        btnNhapKho.Click += (_, _) => HandleNhapKho();

        grpNhapKho.Controls.AddRange([lblSLNhap, _nudSoLuongNhap, btnNhapKho]);

        pnlForm.Controls.AddRange([
            lblFormTitle, lblTen, _txtTenDV, lblLoai, _cboLoaiDV, lblGia, _nudDonGia,
            lblKho, _nudTonKho, btnThem, btnCapNhat, btnXoa, btnClear, grpNhapKho
        ]);

        // Left Grid container
        var pnlLeft = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var pnlSearchBar = new Panel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10) };
        var lblTim = new Label { Text = "Tìm kiếm:", Location = new Point(12, 16), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _txtSearchMenu = new TextBox { Location = new Point(98, 13), Width = 220, PlaceholderText = "Nhập tên dịch vụ..." };
        _txtSearchMenu.TextChanged += (_, _) => LoadMenuGrid();

        var lblLoc = new Label { Text = "Nhóm:", Location = new Point(332, 16), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _cboFilterLoaiDV = new ComboBox { Location = new Point(392, 13), Width = 148, DropDownStyle = ComboBoxStyle.DropDownList };
        _cboFilterLoaiDV.Items.AddRange(["Tất cả", "Đồ uống", "Đồ ăn", "Phụ kiện"]);
        _cboFilterLoaiDV.SelectedIndex = 0;
        _cboFilterLoaiDV.SelectedIndexChanged += (_, _) => LoadMenuGrid();

        pnlSearchBar.Controls.AddRange([lblTim, _txtSearchMenu, lblLoc, _cboFilterLoaiDV]);

        _dgvMenu = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleDataGridView(_dgvMenu);
        _dgvMenu.AutoGenerateColumns = false;
        _dgvMenu.Columns.AddRange([
            UiTheme.CreateColumn("colMaDV", "Mã", "MaDV", 56, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTenDV", "Tên Dịch Vụ", "TenDV", 200, DataGridViewAutoSizeColumnMode.Fill),
            UiTheme.CreateColumn("colLoaiDV", "Nhóm", "LoaiDV", 96, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colDonGia", "Đơn Giá (đ)", "DonGia", 126, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colTonKho", "Tồn Kho", "TonKho", 96, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter)
        ]);
        _dgvMenu.SelectionChanged += (_, _) => PopulateMenuFromSelection();
        _dgvMenu.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            if (_dgvMenu.Rows[e.RowIndex].DataBoundItem is MenuDichVuDTO item && item.CanTruTonKho && item.TonKho <= 10)
            {
                e.CellStyle!.BackColor = ColorTranslator.FromHtml("#FEF2F2");
                e.CellStyle.ForeColor = ColorTranslator.FromHtml("#B91C1C");
            }
        };

        pnlLeft.Controls.Add(_dgvMenu);
        pnlLeft.Controls.Add(pnlSearchBar);

        var spacer = new Panel { Dock = DockStyle.Right, Width = 10, BackColor = UiTheme.SurfaceBg };
        tab.Controls.Add(pnlLeft);
        tab.Controls.Add(spacer);
        tab.Controls.Add(pnlForm);
    }

    // =========================================================================
    // TAB 2: QUẢN LÝ DANH SÁCH BÀN BIDA
    // =========================================================================

    private void BuildBanTab(TabPage tab)
    {
        var pnlForm = new Panel
        {
            Dock = DockStyle.Right,
            Width = 345,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(14)
        };

        var lblTitle = new Label
        {
            Text = "THÔNG TIN BÀN BIDA",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = UiTheme.NavyHeader,
            Location = new Point(14, 14),
            AutoSize = true
        };

        var lblTen = new Label { Text = "Tên bàn:", Location = new Point(14, 52), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _txtTenBan = new TextBox { Location = new Point(14, 74), Width = 312 };

        var lblLoai = new Label { Text = "Loại bàn:", Location = new Point(14, 114), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _cboLoaiBan = new ComboBox { Location = new Point(14, 136), Width = 312, DropDownStyle = ComboBoxStyle.DropDownList };
        _cboLoaiBan.Items.AddRange(["Pool (Lỗ)", "Carom (Phăng)", "Snooker"]);
        _cboLoaiBan.SelectedIndex = 0;

        var lblGia = new Label { Text = "Giá theo giờ (VNĐ):", Location = new Point(14, 176), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _nudGiaGio = new NumericUpDown
        {
            Location = new Point(14, 198),
            Width = 312,
            Minimum = 10000,
            Maximum = 10000000,
            Increment = 10000,
            ThousandsSeparator = true,
            Value = 60000
        };

        var lblTT = new Label { Text = "Trạng thái:", Location = new Point(14, 238), AutoSize = true, ForeColor = UiTheme.TextSecondary };
        _cboTrangThaiBan = new ComboBox { Location = new Point(14, 260), Width = 312, DropDownStyle = ComboBoxStyle.DropDownList };
        _cboTrangThaiBan.Items.AddRange(["Trống", "Bảo trì", "Đang chơi"]);
        _cboTrangThaiBan.SelectedIndex = 0;

        var btnThem = new Button { Text = "+ Thêm bàn", Location = new Point(14, 308), Size = new Size(150, 36) };
        UiTheme.StyleButton(btnThem, UiTheme.StatusEmpty);
        btnThem.Click += (_, _) => HandleThemBan();

        var btnSua = new Button { Text = "💾 Cập nhật", Location = new Point(176, 308), Size = new Size(150, 36) };
        UiTheme.StyleButton(btnSua, UiTheme.PrimaryBlue);
        btnSua.Click += (_, _) => HandleCapNhatBan();

        var btnXoa = new Button { Text = "✕ Xóa bàn", Location = new Point(14, 354), Size = new Size(150, 36) };
        UiTheme.StyleButton(btnXoa, UiTheme.DangerRed);
        btnXoa.Click += (_, _) => HandleXoaBan();

        var btnClear = new Button { Text = "↺ Làm trống", Location = new Point(176, 354), Size = new Size(150, 36) };
        UiTheme.StyleSecondaryButton(btnClear);
        btnClear.Click += (_, _) => ClearBanInputs();

        pnlForm.Controls.AddRange([
            lblTitle, lblTen, _txtTenBan, lblLoai, _cboLoaiBan, lblGia, _nudGiaGio,
            lblTT, _cboTrangThaiBan, btnThem, btnSua, btnXoa, btnClear
        ]);

        var pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        _dgvBan = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleDataGridView(_dgvBan);
        _dgvBan.AutoGenerateColumns = false;
        _dgvBan.Columns.AddRange([
            UiTheme.CreateColumn("colMaBan", "Mã", "MaBan", 60, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter),
            UiTheme.CreateColumn("colTenBan", "Tên Bàn", "TenBan", 180, DataGridViewAutoSizeColumnMode.Fill),
            UiTheme.CreateColumn("colLoaiBan", "Loại Bàn", "LoaiBan", 136),
            UiTheme.CreateColumn("colGiaGio", "Giá Theo Giờ (đ)", "GiaTheoGio", 156, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleRight, "N0"),
            UiTheme.CreateColumn("colTrangThai", "Trạng Thái", "TrangThai", 118, DataGridViewAutoSizeColumnMode.None, DataGridViewContentAlignment.MiddleCenter)
        ]);
        _dgvBan.SelectionChanged += (_, _) => PopulateBanFromSelection();
        pnlLeft.Controls.Add(_dgvBan);

        var spacer = new Panel { Dock = DockStyle.Right, Width = 10, BackColor = UiTheme.SurfaceBg };
        tab.Controls.Add(pnlLeft);
        tab.Controls.Add(spacer);
        tab.Controls.Add(pnlForm);
    }

    // =========================================================================
    // MENU CRUD HANDLERS
    // =========================================================================

    private void LoadMenuGrid()
    {
        try
        {
            string? loai = _cboFilterLoaiDV.SelectedItem?.ToString();
            string? keyword = _txtSearchMenu.Text;
            _dgvMenu.DataSource = _menuBUS.LayDanhSachMenu(loai, keyword);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh sách menu:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PopulateMenuFromSelection()
    {
        if (_dgvMenu.CurrentRow?.DataBoundItem is not MenuDichVuDTO item)
            return;

        _selectedMaDV = item.MaDV;
        _txtTenDV.Text = item.TenDV;
        _cboLoaiDV.SelectedItem = item.LoaiDV;
        _nudDonGia.Value = Math.Min(_nudDonGia.Maximum, Math.Max(_nudDonGia.Minimum, item.DonGia));
        _nudTonKho.Value = Math.Min(_nudTonKho.Maximum, Math.Max(_nudTonKho.Minimum, item.TonKho));
    }

    private void ClearMenuInputs()
    {
        _selectedMaDV = 0;
        _txtTenDV.Clear();
        _cboLoaiDV.SelectedIndex = 0;
        _nudDonGia.Value = 20000;
        _nudTonKho.Value = 20;
        _txtTenDV.Focus();
    }

    private void HandleThemDichVu()
    {
        try
        {
            var dto = new MenuDichVuDTO
            {
                TenDV = _txtTenDV.Text.Trim(),
                LoaiDV = _cboLoaiDV.SelectedItem?.ToString() ?? "Đồ uống",
                DonGia = _nudDonGia.Value,
                TonKho = (int)_nudTonKho.Value
            };
            _menuBUS.ThemDichVu(dto);
            LoadMenuGrid();
            ClearMenuInputs();
            MessageBox.Show("Thêm dịch vụ mới thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi Thêm Dịch Vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HandleCapNhatDichVu()
    {
        if (_selectedMaDV <= 0)
        {
            MessageBox.Show("Vui lòng chọn một dịch vụ trên bảng để cập nhật.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var dto = new MenuDichVuDTO
            {
                MaDV = _selectedMaDV,
                TenDV = _txtTenDV.Text.Trim(),
                LoaiDV = _cboLoaiDV.SelectedItem?.ToString() ?? "Đồ uống",
                DonGia = _nudDonGia.Value,
                TonKho = (int)_nudTonKho.Value
            };
            _menuBUS.CapNhatDichVu(dto);
            LoadMenuGrid();
            MessageBox.Show("Cập nhật dịch vụ thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi Cập Nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HandleXoaDichVu()
    {
        if (_selectedMaDV <= 0)
        {
            MessageBox.Show("Vui lòng chọn dịch vụ cần xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Xác nhận xóa dịch vụ '{_txtTenDV.Text}'?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _menuBUS.XoaDichVu(_selectedMaDV);
            LoadMenuGrid();
            ClearMenuInputs();
            MessageBox.Show("Xóa dịch vụ thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không Thể Xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HandleNhapKho()
    {
        if (_selectedMaDV <= 0)
        {
            MessageBox.Show("Vui lòng chọn mặt hàng trên bảng trước khi nhập kho.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            int sl = (int)_nudSoLuongNhap.Value;
            _menuBUS.NhapThemKho(_selectedMaDV, sl);
            LoadMenuGrid();
            MessageBox.Show($"Đã nhập thêm {sl} sản phẩm cho '{_txtTenDV.Text}'!", "Nhập Kho Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi Nhập Kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // =========================================================================
    // TABLE CRUD HANDLERS
    // =========================================================================

    private void LoadBanGrid()
    {
        try
        {
            _dgvBan.DataSource = _banBUS.LayDanhSachBan();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải danh sách bàn:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PopulateBanFromSelection()
    {
        if (_dgvBan.CurrentRow?.DataBoundItem is not BanBidaDTO ban)
            return;

        _selectedMaBan = ban.MaBan;
        _txtTenBan.Text = ban.TenBan;
        _cboLoaiBan.SelectedItem = ban.LoaiBan;
        _nudGiaGio.Value = Math.Min(_nudGiaGio.Maximum, Math.Max(_nudGiaGio.Minimum, ban.GiaTheoGio));
        _cboTrangThaiBan.SelectedItem = ban.TrangThai;
    }

    private void ClearBanInputs()
    {
        _selectedMaBan = 0;
        _txtTenBan.Clear();
        _cboLoaiBan.SelectedIndex = 0;
        _nudGiaGio.Value = 60000;
        _cboTrangThaiBan.SelectedIndex = 0;
        _txtTenBan.Focus();
    }

    private void HandleThemBan()
    {
        try
        {
            string tt = _cboTrangThaiBan.SelectedItem?.ToString() ?? "Trống";
            if (tt == "Đang chơi")
            {
                MessageBox.Show("Bàn mới thêm chỉ có thể ở trạng thái 'Trống' hoặc 'Bảo trì'.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ban = new BanBidaDTO
            {
                TenBan = _txtTenBan.Text.Trim(),
                LoaiBan = _cboLoaiBan.SelectedItem?.ToString() ?? "Pool (Lỗ)",
                GiaTheoGio = _nudGiaGio.Value,
                TrangThai = tt
            };
            _banBUS.ThemBan(ban);
            LoadBanGrid();
            ClearBanInputs();
            MessageBox.Show("Thêm bàn mới thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi Thêm Bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HandleCapNhatBan()
    {
        if (_selectedMaBan <= 0)
        {
            MessageBox.Show("Vui lòng chọn một bàn để cập nhật.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var ban = new BanBidaDTO
            {
                MaBan = _selectedMaBan,
                TenBan = _txtTenBan.Text.Trim(),
                LoaiBan = _cboLoaiBan.SelectedItem?.ToString() ?? "Pool (Lỗ)",
                GiaTheoGio = _nudGiaGio.Value,
                TrangThai = _cboTrangThaiBan.SelectedItem?.ToString() ?? "Trống"
            };
            _banBUS.CapNhatBan(ban);
            LoadBanGrid();
            MessageBox.Show("Cập nhật thông tin bàn thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi Cập Nhật Bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HandleXoaBan()
    {
        if (_selectedMaBan <= 0)
        {
            MessageBox.Show("Vui lòng chọn bàn cần xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Xác nhận xóa '{_txtTenBan.Text}'?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _banBUS.XoaBan(_selectedMaBan);
            LoadBanGrid();
            ClearBanInputs();
            MessageBox.Show("Xóa bàn thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không Thể Xóa Bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
