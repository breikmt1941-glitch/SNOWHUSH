using System.Windows;
using System.Windows.Controls;

namespace Snowhush;

public sealed class SettingsWindow : Window
{
    private readonly SnowSettings _settings;
    private readonly Action<SnowSettings> _onChanged;

    public SettingsWindow(SnowSettings current, Action<SnowSettings> onChanged)
    {
        _settings = new SnowSettings
        {
            Density = current.Density,
            Speed = current.Speed,
            Opacity = current.Opacity,
            Size = current.Size,
            CursorInteraction = current.CursorInteraction
        };
        _onChanged = onChanged;

        Title = "SNOWHUSH — Настройки";
        Width = 390;
        Height = 440;
        MinHeight = 440;
        MaxHeight = 440;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        ResizeMode = ResizeMode.NoResize;
        Background = System.Windows.Media.Brushes.WhiteSmoke;

        var panel = new StackPanel { Margin = new Thickness(22) };
        panel.Children.Add(new TextBlock
        {
            Text = "Управление снегопадом",
            FontSize = 21,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 18)
        });

        AddSlider(panel, "Количество снежинок", 40, 650, _settings.Density,
            value => _settings.Density = (int)value, "0");
        AddSlider(panel, "Скорость падения", 0.2, 3.0, _settings.Speed,
            value => _settings.Speed = value, "0.0×");
        AddSlider(panel, "Прозрачность", 0.1, 1.0, _settings.Opacity,
            value => _settings.Opacity = value, "P0");
        AddSlider(panel, "Размер снежинок", 0.5, 2.5, _settings.Size,
            value => _settings.Size = value, "0.0×");

        var interaction = new System.Windows.Controls.CheckBox
        {
            Content = "Снег реагирует на движение курсора",
            IsChecked = _settings.CursorInteraction,
            Margin = new Thickness(0, 18, 0, 14),
            FontSize = 13
        };
        interaction.Checked += (_, _) => { _settings.CursorInteraction = true; Apply(); };
        interaction.Unchecked += (_, _) => { _settings.CursorInteraction = false; Apply(); };
        panel.Children.Add(interaction);

        panel.Children.Add(new TextBlock
        {
            Text = "Настройки сохраняются автоматически. Чтобы открыть это окно снова, нажми значок SNOWHUSH возле часов и выбери «Настройки».",
            TextWrapping = TextWrapping.Wrap,
            Foreground = System.Windows.Media.Brushes.DimGray,
            FontSize = 12,
            Margin = new Thickness(0, 8, 0, 0)
        });

        Content = panel;
    }

    private void AddSlider(StackPanel panel, string title, double min, double max,
        double initial, Action<double> update, string format)
    {
        var heading = new DockPanel { Margin = new Thickness(0, 7, 0, 3) };
        heading.Children.Add(new TextBlock { Text = title, FontSize = 13 });
        var valueText = new TextBlock
        {
            Text = initial.ToString(format == "P0" ? "P0" : format == "0" ? "0" : "0.0"),
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            HorizontalAlignment = System.Windows.HorizontalAlignment.Right
        };
        DockPanel.SetDock(valueText, Dock.Right);
        heading.Children.Add(valueText);
        panel.Children.Add(heading);

        var slider = new Slider
        {
            Minimum = min,
            Maximum = max,
            Value = initial,
            TickFrequency = (max - min) / 20,
            IsSnapToTickEnabled = false,
            Margin = new Thickness(0, 0, 0, 3)
        };
        slider.ValueChanged += (_, _) =>
        {
            update(slider.Value);
            valueText.Text = format == "P0"
                ? slider.Value.ToString("P0")
                : format == "0" ? slider.Value.ToString("0") : slider.Value.ToString("0.0") + "×";
            Apply();
        };
        panel.Children.Add(slider);
    }

    private void Apply() => _onChanged(_settings);
}