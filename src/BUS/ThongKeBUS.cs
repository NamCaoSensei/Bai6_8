using System.Data;
using System.Text;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS;

public class ThongKeBUS
{
    private readonly ThongKeDAL _thongKeDAL = new();

    private static void ValidateDateRange(DateTime tuNgay, DateTime denNgay)
    {
        if (tuNgay.Date > denNgay.Date)
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
    }

    private static string? NormalizeLoaiBan(string? loaiBan)
    {
        if (string.IsNullOrWhiteSpace(loaiBan) || loaiBan.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase))
            return null;
        return loaiBan;
    }

    public KpiThongKeDTO LayKpiTongQuan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        ValidateDateRange(tuNgay, denNgay);
        return _thongKeDAL.GetKpiTongQuan(tuNgay, denNgay, NormalizeLoaiBan(loaiBan));
    }

    public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        ValidateDateRange(tuNgay, denNgay);
        return _thongKeDAL.GetDoanhThuTheoNgay(tuNgay, denNgay, NormalizeLoaiBan(loaiBan));
    }

    public DataTable LayTyTrongTheoLoaiBan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        ValidateDateRange(tuNgay, denNgay);
        return _thongKeDAL.GetTyTrongTheoLoaiBan(tuNgay, denNgay, NormalizeLoaiBan(loaiBan));
    }

    public DataTable LayHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        ValidateDateRange(tuNgay, denNgay);
        return _thongKeDAL.GetHieuSuatTungBan(tuNgay, denNgay, NormalizeLoaiBan(loaiBan));
    }

    public DataTable LayLuotKhachTheoKhungGio(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        ValidateDateRange(tuNgay, denNgay);
        return _thongKeDAL.GetLuotKhachTheoKhungGio(tuNgay, denNgay, NormalizeLoaiBan(loaiBan));
    }

    public DataTable LayTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay, string? loaiBan = null)
    {
        ValidateDateRange(tuNgay, denNgay);
        return _thongKeDAL.GetTop5DichVuBanChay(tuNgay, denNgay, NormalizeLoaiBan(loaiBan));
    }

    public DataTable LayCanhBaoTonKho(int nguongToiThieu = 10)
    {
        return _thongKeDAL.GetCanhBaoTonKho(nguongToiThieu);
    }

    /// <summary>
    /// Xuất DataTable sang file CSV (UTF-8 BOM để mở tiếng Việt chuẩn trên Microsoft Excel).
    /// </summary>
    public static void XuatCsv(DataTable dt, string filePath, Dictionary<string, string>? headerMap = null)
    {
        if (dt == null)
            throw new ArgumentNullException(nameof(dt));

        var sb = new StringBuilder();

        // Dòng tiêu đề
        var headers = new List<string>();
        foreach (DataColumn col in dt.Columns)
        {
            string title = headerMap != null && headerMap.TryGetValue(col.ColumnName, out string? mapped)
                ? mapped
                : col.ColumnName;
            headers.Add(EscapeCsv(title));
        }
        sb.AppendLine(string.Join(",", headers));

        // Các dòng dữ liệu
        foreach (DataRow row in dt.Rows)
        {
            var cells = new List<string>();
            foreach (DataColumn col in dt.Columns)
            {
                object val = row[col];
                string text = val switch
                {
                    DBNull or null => string.Empty,
                    DateTime d => d.ToString("dd/MM/yyyy"),
                    decimal m => m.ToString("0.##"),
                    _ => val.ToString() ?? string.Empty
                };
                cells.Add(EscapeCsv(text));
            }
            sb.AppendLine(string.Join(",", cells));
        }

        // UTF-8 with BOM để Excel hiển thị tiếng Việt có dấu chính xác
        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
