using System.Reflection;

namespace BilliardsClub.GUI.Helpers;

public static class UiTheme
{
    // Bảng màu giao diện hiện đại (đồng bộ với yêu cầu và mẫu báo cáo)
    public static readonly Color NavyHeader = ColorTranslator.FromHtml("#1B4F72");
    public static readonly Color NavyDark = ColorTranslator.FromHtml("#154360");
    public static readonly Color SurfaceBg = ColorTranslator.FromHtml("#F1F5F9");
    public static readonly Color CardBg = Color.White;
    public static readonly Color BorderColor = ColorTranslator.FromHtml("#CBD5E1");
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#475569");
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#64748B");

    // Màu trạng thái bàn bắt buộc theo đặc tả Bài 6.8
    public static readonly Color StatusEmpty = ColorTranslator.FromHtml("#28A745");       // Trống: xanh lá
    public static readonly Color StatusPlaying = ColorTranslator.FromHtml("#DC3545");     // Đang chơi: cam đỏ
    public static readonly Color StatusMaintenance = ColorTranslator.FromHtml("#6C757D"); // Bảo trì: xám

    // Màu chức năng
    public static readonly Color PrimaryBlue = ColorTranslator.FromHtml("#2563EB");
    public static readonly Color TealAction = ColorTranslator.FromHtml("#0284C7");
    public static readonly Color SuccessGreen = ColorTranslator.FromHtml("#16A34A");
    public static readonly Color WarningAmber = ColorTranslator.FromHtml("#D97706");
    public static readonly Color DangerRed = ColorTranslator.FromHtml("#DC2626");
    public static readonly Color PurpleAccent = ColorTranslator.FromHtml("#7C3AED");

    public static Color GetTableStatusColor(string trangThai) => trangThai switch
    {
        "Trống" => StatusEmpty,
        "Đang chơi" => StatusPlaying,
        "Bảo trì" => StatusMaintenance,
        _ => StatusMaintenance
    };

    public static void StyleButton(Button btn, Color backColor, Color? foreColor = null, float fontSize = 9.5f, bool bold = true)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = backColor;
        btn.ForeColor = foreColor ?? Color.White;
        btn.Font = new Font("Segoe UI", fontSize, bold ? FontStyle.Bold : FontStyle.Regular);
        btn.Cursor = Cursors.Hand;
        btn.UseVisualStyleBackColor = false;
    }

    public static void StyleSecondaryButton(Button btn, float fontSize = 9.5f)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = BorderColor;
        btn.BackColor = Color.White;
        btn.ForeColor = TextPrimary;
        btn.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        btn.UseVisualStyleBackColor = false;
    }

    public static void StyleDataGridView(DataGridView dgv, bool allowUserSelection = true)
    {
        dgv.AutoGenerateColumns = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = ColorTranslator.FromHtml("#E2E8F0");
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersHeight = 36;
        dgv.RowTemplate.Height = 32;

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = NavyHeader,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 0, 6, 0),
            SelectionBackColor = NavyHeader,
            SelectionForeColor = Color.White
        };

        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = TextPrimary,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
            Padding = new Padding(6, 0, 6, 0),
            SelectionBackColor = allowUserSelection ? ColorTranslator.FromHtml("#DBEAFE") : Color.White,
            SelectionForeColor = TextPrimary
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorTranslator.FromHtml("#F8FAFC"),
            ForeColor = TextPrimary,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
            Padding = new Padding(6, 0, 6, 0),
            SelectionBackColor = allowUserSelection ? ColorTranslator.FromHtml("#DBEAFE") : ColorTranslator.FromHtml("#F8FAFC"),
            SelectionForeColor = TextPrimary
        };

        EnableDoubleBuffering(dgv);
    }

    public static void EnableDoubleBuffering(Control control)
    {
        typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(control, true, null);
    }

    public static DataGridViewTextBoxColumn CreateColumn(
        string name,
        string headerText,
        string dataPropertyName,
        int width = 100,
        DataGridViewAutoSizeColumnMode autoSizeMode = DataGridViewAutoSizeColumnMode.None,
        DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft,
        string? format = null)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = headerText,
            DataPropertyName = dataPropertyName,
            Width = width,
            AutoSizeMode = autoSizeMode,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        col.DefaultCellStyle.Alignment = alignment;
        col.HeaderCell.Style.Alignment = alignment;
        if (!string.IsNullOrEmpty(format))
        {
            col.DefaultCellStyle.Format = format;
        }
        return col;
    }
}
