namespace Kursach;

using Kursach.Services;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        AppSettings settings = AppSettings.Load();
        Application.Run(new MainForm(settings));
    }
}
