using System.IO;
using System.Windows;

namespace Snowhush;

public partial class App : System.Windows.Application
{
    public static string LogPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SNOWHUSH", "startup.log");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (_, args) =>
        {
            WriteLog(args.Exception);
            System.Windows.MessageBox.Show(
                $"SNOWHUSH столкнулся с ошибкой. Диагностика сохранена здесь:\n{LogPath}\n\n{args.Exception.Message}",
                "SNOWHUSH — ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
            Shutdown(1);
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex) WriteLog(ex);
        };

        try
        {
            var window = new MainWindow();
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
            WriteLog(ex);
            System.Windows.MessageBox.Show(
                $"Не удалось запустить SNOWHUSH. Отчёт сохранён здесь:\n{LogPath}\n\n{ex}",
                "SNOWHUSH — запуск не удался", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    public static void WriteLog(Exception exception)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
            File.AppendAllText(LogPath,
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {exception}\n\n");
        }
        catch { }
    }
}