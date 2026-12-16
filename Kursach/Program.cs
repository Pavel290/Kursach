namespace Kursach;

using Kursach.Services;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetDefaultFont(new Font("Segoe UI", 9F));

        AppSettings settings = AppSettings.Load();
        Application.Run(new MainForm(settings));
    }
}