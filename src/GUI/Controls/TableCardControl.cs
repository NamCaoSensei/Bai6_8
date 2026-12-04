using System.ComponentModel;
using System.Drawing.Drawing2D;
using BilliardsClub.DTO;
using BilliardsClub.GUI.Helpers;

namespace BilliardsClub.GUI.Controls;

/// <summary>
/// Control thẻ bàn Bida tùy biến hiển thị trong FlowLayoutPanel:
/// - Màu xanh lá (#28A745): Trống
/// - Màu cam đỏ (#DC3545): Đang chơi + thời gian đã chơi cập nhật theo thời gian thực
/// - Màu xám (#6C757D): Bảo trì
/// </summary>
public class TableCardControl : UserControl
{
    private static readonly Font TimerFont = new("Consolas", 10.5f, FontStyle.Bold);
    private static readonly Font StatusFont = new("Segoe UI", 9f, FontStyle.Bold);

    private readonly Label _lblTenBan;
    private readonly Label _lblLoaiBan;
    private readonly Label _lblGiaGio;
    private readonly Label _lblTrangThaiTimer;
    private readonly Panel _pnlBadge;

    private bool _isSelected;
    private bool _isHovered;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public BanBidaDTO TableData { get; private set; }

    public event EventHandler<BanBidaDTO>? TableClicked;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                Invalidate();
            }
        }
    }

    public TableCardControl(BanBidaDTO table)
    {
        TableData = table;

        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

        Size = new Size(168, 134);
        Margin = new Padding(5);
        Cursor = Cursors.Hand;
        BackColor = UiTheme.GetTableStatusColor(table.TrangThai);

        _lblTenBan = new Label
        {
            Location = new Point(7, 10),
            Size = new Size(154, 24),
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            UseMnemonic = false
        };

        _lblLoaiBan = new Label
        {
            Location = new Point(7, 35),
            Size = new Size(154, 20),
            Font = new Font("Segoe UI", 8.2f, FontStyle.Regular),
            ForeColor = Color.FromArgb(238, 246, 255),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            UseMnemonic = false
        };

        _lblGiaGio = new Label
        {
            Location = new Point(7, 56),
            Size = new Size(154, 20),
            Font = new Font("Segoe UI", 8.3f, FontStyle.Bold),
            ForeColor = Color.FromArgb(255, 252, 230),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };

        _pnlBadge = new Panel
        {
            Location = new Point(7, 86),
            Size = new Size(154, 34),
            BackColor = Color.FromArgb(50, 0, 0, 0)
        };

        _lblTrangThaiTimer = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter
        };

        _pnlBadge.Controls.Add(_lblTrangThaiTimer);
        Controls.Add(_lblTenBan);
        Controls.Add(_lblLoaiBan);
        Controls.Add(_lblGiaGio);
        Controls.Add(_pnlBadge);

        WireEvents(this);
        foreach (Control c in Controls)
        {
            WireEvents(c);
            foreach (Control child in c.Controls)
                WireEvents(child);
        }

        BindData(table);
    }

    private void WireEvents(Control ctrl)
    {
        ctrl.Click += (_, _) => TableClicked?.Invoke(this, TableData);
        ctrl.MouseEnter += (_, _) =>
        {
            if (!_isHovered)
            {
                _isHovered = true;
                Invalidate();
            }
        };
        ctrl.MouseLeave += (_, _) =>
        {
            if (!ClientRectangle.Contains(PointToClient(Cursor.Position)))
            {
                _isHovered = false;
                Invalidate();
            }
        };
    }

    public void BindData(BanBidaDTO table)
    {
        TableData = table;
        BackColor = UiTheme.GetTableStatusColor(table.TrangThai);

        _lblTenBan.Text = table.TenBan;
        _lblLoaiBan.Text = table.LoaiBan;
        _lblGiaGio.Text = $"{table.GiaTheoGio:N0} đ/giờ";

        UpdateElapsedTime(DateTime.Now);
        Invalidate();
    }

    public void UpdateElapsedTime(DateTime now)
    {
        if (TableData.TrangThai == "Đang chơi" && TableData.GioBatDauHienTai.HasValue)
        {
            TimeSpan elapsed = now - TableData.GioBatDauHienTai.Value;
            if (elapsed < TimeSpan.Zero)
                elapsed = TimeSpan.Zero;

            int totalHours = (int)elapsed.TotalHours;
            _lblTrangThaiTimer.Text = $"⏱ {totalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
            if (_lblTrangThaiTimer.Font != TimerFont)
                _lblTrangThaiTimer.Font = TimerFont;
        }
        else if (TableData.TrangThai == "Trống")
        {
            _lblTrangThaiTimer.Text = "● TRỐNG";
            if (_lblTrangThaiTimer.Font != StatusFont)
                _lblTrangThaiTimer.Font = StatusFont;
        }
        else
        {
            _lblTrangThaiTimer.Text = "⚠ BẢO TRÌ";
            if (_lblTrangThaiTimer.Font != StatusFont)
                _lblTrangThaiTimer.Font = StatusFont;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // Vẽ viền nổi bật khi được chọn hoặc di chuột qua
        if (_isSelected)
        {
            using var penOuter = new Pen(ColorTranslator.FromHtml("#FACC15"), 4f);
            e.Graphics.DrawRectangle(penOuter, 2, 2, Width - 5, Height - 5);
        }
        else if (_isHovered)
        {
            using var penHover = new Pen(Color.FromArgb(200, 255, 255, 255), 2f);
            e.Graphics.DrawRectangle(penHover, 1, 1, Width - 3, Height - 3);
        }
        else
        {
            using var penBorder = new Pen(Color.FromArgb(40, 0, 0, 0), 1f);
            e.Graphics.DrawRectangle(penBorder, 0, 0, Width - 1, Height - 1);
        }
    }
}
