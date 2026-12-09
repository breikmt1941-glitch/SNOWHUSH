using System.Windows;
using System.Windows.Controls;
namespace Snowhush;
public sealed class SettingsWindow : Window
{
    public SettingsWindow()
    {
        Title="SNOWHUSH — Настройки"; Width=340; Height=190; WindowStartupLocation=WindowStartupLocation.CenterScreen; ResizeMode=ResizeMode.NoResize;
        var panel=new StackPanel{Margin=new Thickness(18)};
        panel.Children.Add(new TextBlock{Text="Интенсивность снегопада",Margin=new Thickness(0,0,0,8)});
        var slider=new Slider{Minimum=40,Maximum=500,Value=180}; panel.Children.Add(slider);
        panel.Children.Add(new TextBlock{Text="Настройки интенсивности будут расширены в следующих версиях.",TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,12,0,0)});
        Content=panel;
    }
}