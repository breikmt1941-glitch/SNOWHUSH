using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace Snowhush;

public sealed class SnowSettings
{
    public int Density { get; set; } = 180;
    public double Speed { get; set; } = 1.0;
    public double Opacity { get; set; } = 0.82;
    public double Size { get; set; } = 1.0;
    public bool CursorInteraction { get; set; } = true;
}

public partial class MainWindow : Window
{
    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint { public int X; public int Y; }

    [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
    [DllImport("user32.dll")] private static extern bool GetCursorPos(out NativePoint point);

    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TRANSPARENT = 0x20;
    private const int WS_EX_TOOLWINDOW = 0x80;
    private const int WS_EX_LAYERED = 0x80000;

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(33) };
    private readonly Random _random = new();
    private readonly List<Flake> _flakes = new();
    private readonly Forms.NotifyIcon _trayIcon;
    private readonly Polygon _snowDrift = new()
    {
        Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(95, 245, 250, 255)),
        StrokeThickness = 0,
        IsHitTestVisible = false
    };
    private SnowSettings _settings = LoadSettings();
    private DateTime _lastTick = DateTime.UtcNow;
    private double _screenWidth;
    private double _screenHeight;

    public MainWindow()
    {
        InitializeComponent();
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = System.Windows.Media.Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        ResizeMode = ResizeMode.NoResize;

        Left = SystemParameters.VirtualScreenLeft;
        Top = SystemParameters.VirtualScreenTop;
        _screenWidth = Math.Max(1, SystemParameters.VirtualScreenWidth);
        _screenHeight = Math.Max(1, SystemParameters.VirtualScreenHeight);
        Width = _screenWidth;
        Height = _screenHeight;

        SnowCanvas.Children.Add(_snowDrift);
        _trayIcon = CreateTrayIcon();

        SourceInitialized += (_, _) =>
        {
            try
            {
                var handle = new WindowInteropHelper(this).Handle;
                var style = GetWindowLong(handle, GWL_EXSTYLE);
                SetWindowLong(handle, GWL_EXSTYLE,
                    style | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_LAYERED);
            }
            catch (Exception ex) { App.WriteLog(ex); }
        };

        Loaded += (_, _) =>
        {
            try
            {
                RebuildFlakes();
                _lastTick = DateTime.UtcNow;
                _timer.Tick += Tick;
                _timer.Start();
            }
            catch (Exception ex) { App.WriteLog(ex); throw; }
        };

        Closed += (_, _) =>
        {
            _timer.Stop();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            SaveSettings();
        };
    }

    private Forms.NotifyIcon CreateTrayIcon()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Настройки", null, (_, _) => Dispatcher.Invoke(OpenSettings));
        menu.Items.Add("Очистить снег", null, (_, _) => Dispatcher.Invoke(ClearSnow));
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Выход", null, (_, _) => Dispatcher.Invoke(() => System.Windows.Application.Current.Shutdown()));

        var icon = new Forms.NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Application,
            Text = "SNOWHUSH — снег на рабочем столе",
            ContextMenuStrip = menu,
            Visible = true
        };
        icon.DoubleClick += (_, _) => Dispatcher.Invoke(OpenSettings);
        return icon;
    }

    private void OpenSettings()
    {
        var settings = new SettingsWindow(_settings, updated =>
        {
            _settings = updated;
            SaveSettings();
            RebuildFlakes();
        }) { Owner = this };
        settings.Show();
        settings.Activate();
    }

    private void RebuildFlakes()
    {
        while (_flakes.Count > _settings.Density)
        {
            SnowCanvas.Children.Remove(_flakes[^1].Visual);
            _flakes.RemoveAt(_flakes.Count - 1);
        }

        while (_flakes.Count < _settings.Density)
        {
            var size = (1.2 + _random.NextDouble() * 2.8) * _settings.Size;
            var visual = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = System.Windows.Media.Brushes.White,
                Opacity = _settings.Opacity,
                IsHitTestVisible = false
            };
            var flake = new Flake
            {
                X = _random.NextDouble() * _screenWidth,
                Y = _random.NextDouble() * _screenHeight,
                Speed = 28 + _random.NextDouble() * 65,
                Phase = _random.NextDouble() * 1000,
                Size = size,
                Visual = visual
            };
            _flakes.Add(flake);
            SnowCanvas.Children.Add(visual);
        }

        foreach (var flake in _flakes)
        {
            flake.Visual.Opacity = _settings.Opacity;
            flake.Visual.Width = flake.Size;
            flake.Visual.Height = flake.Size;
        }
    }

    private void Tick(object? sender, EventArgs e)
    {
        var dt = Math.Clamp((DateTime.UtcNow - _lastTick).TotalSeconds, 0, 0.06);
        _lastTick = DateTime.UtcNow;

        NativePoint cursor = default;
        var hasCursor = _settings.CursorInteraction && GetCursorPos(out cursor);
        var cursorX = cursor.X - Left;
        var cursorY = cursor.Y - Top;

        foreach (var flake in _flakes)
        {
            flake.Y += flake.Speed * _settings.Speed * dt;
            flake.X += Math.Sin((flake.Y + flake.Phase) * 0.012) * 17 * dt;

            if (hasCursor)
            {
                var dx = flake.X - cursorX;
                var dy = flake.Y - cursorY;
                var distanceSquared = dx * dx + dy * dy;
                if (distanceSquared < 85 * 85 && distanceSquared > 1)
                {
                    var distance = Math.Sqrt(distanceSquared);
                    var force = (85 - distance) / 85 * 95 * dt;
                    flake.X += dx / distance * force;
                    flake.Y += dy / distance * force;
                }
            }

            if (flake.Y > _screenHeight + 10)
            {
                flake.Y = -10;
                flake.X = _random.NextDouble() * _screenWidth;
            }
            if (flake.X < -10) flake.X = _screenWidth + 10;
            if (flake.X > _screenWidth + 10) flake.X = -10;

            Canvas.SetLeft(flake.Visual, flake.X);
            Canvas.SetTop(flake.Visual, flake.Y);
        }
    }

    private void ClearSnow()
    {
        foreach (var flake in _flakes)
        {
            flake.Y = -_random.NextDouble() * _screenHeight;
            flake.X = _random.NextDouble() * _screenWidth;
        }
    }

    private static string SettingsPath => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SNOWHUSH", "settings.json");

    private static SnowSettings LoadSettings()
    {
        try
        {
            if (File.Exists(SettingsPath))
                return JsonSerializer.Deserialize<SnowSettings>(File.ReadAllText(SettingsPath)) ?? new SnowSettings();
        }
        catch (Exception ex) { App.WriteLog(ex); }
        return new SnowSettings();
    }

    private void SaveSettings()
    {
        try
        {
            var directory = System.IO.Path.GetDirectoryName(SettingsPath)!;
            Directory.CreateDirectory(directory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex) { App.WriteLog(ex); }
    }

    private sealed class Flake
    {
        public double X;
        public double Y;
        public double Speed;
        public double Phase;
        public double Size;
        public required Ellipse Visual;
    }
}