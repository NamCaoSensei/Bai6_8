using BilliardsClub.BUS;

namespace BilliardsClub.GUI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        if (!BanBidaBUS.KiemTraKetNoiCSDL(out string errorMessage))
        {
            MessageBox.Show(
                $"Không thể kết nối đến Cơ sở dữ liệu BilliardsDB!\n\n" +
                $"Chi tiết lỗi: {errorMessage}\n\n" +
                $"Vui lòng đảm bảo SQL Server (mặc định .\\SQLEXPRESS) đang chạy và đã thực thi file Database\\ScriptDB.sql.",
                "Lỗi Kết Nối Cơ Sở Dữ Liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new frmMain());
    }
}
