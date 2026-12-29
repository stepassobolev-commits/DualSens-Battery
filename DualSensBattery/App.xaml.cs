using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace DualSensBattery;

public partial class App : System.Windows.Application
{
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DualSens Battery", "startup.log");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            WriteLog("Fatal error", args.ExceptionObject?.ToString() ?? "Unknown error");

        try
        {
            var window = new MainWindow();
            MainWindow = window;
            window.Show();
            window.Activate();
        }
        catch (Exception ex)
        {
            WriteLog("Startup failed", ex.ToString());
            System.Windows.MessageBox.Show(
                "DualSens Battery не удалось запустить. Подробности сохранены в журнале:\n" + LogPath,
                "DualSens Battery — ошибка запуска",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        WriteLog("UI error", e.Exception.ToString());
        System.Windows.MessageBox.Show(
            "В приложении произошла ошибка. Подробности сохранены в журнале:\n" + LogPath,
            "DualSens Battery — ошибка запуска",
            System.Windows.MessageBoxButton.OK,
            System.Windows.MessageBoxImage.Error);
        e.Handled = true;
    }

    private static void WriteLog(string title, string details)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
            File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {title}{Environment.NewLine}{details}{Environment.NewLine}{Environment.NewLine}");
        }
        catch { }
    }
}