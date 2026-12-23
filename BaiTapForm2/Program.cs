namespace BaiTapForm2;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Chạy Form 1: Giải phương trình bậc 1 trước
        Application.Run(new FrmPhuongTrinhBac1());
    }
}
