using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
namespace Snowhush;
public partial class MainWindow : Window
{
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
    const int GWL_EXSTYLE=-20, WS_EX_TRANSPARENT=0x20, WS_EX_TOOLWINDOW=0x80, WS_EX_LAYERED=0x80000;
    readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromMilliseconds(16)};
    readonly List<Flake> flakes=new();
    readonly Random random=new();
    DateTime last=DateTime.UtcNow;
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_,_) => { var h=new WindowInteropHelper(this).Handle; int ex=GetWindowLong(h,GWL_EXSTYLE); SetWindowLong(h,GWL_EXSTYLE,ex|WS_EX_TRANSPARENT|WS_EX_TOOLWINDOW|WS_EX_LAYERED); timer.Tick+=Tick; timer.Start(); };
        Closed += (_,_)=>timer.Stop();
    }
    void Tick(object? sender, EventArgs e)
    {
        double w=ActualWidth, h=ActualHeight; if(w<1||h<1)return;
        double dt=Math.Min(.05,(DateTime.UtcNow-last).TotalSeconds); last=DateTime.UtcNow;
        while(flakes.Count<180) flakes.Add(new Flake(random.NextDouble()*w,random.NextDouble()*h,1+random.NextDouble()*3,35+random.NextDouble()*75));
        SnowCanvas.Children.Clear();
        foreach(var f in flakes)
        {
            f.Y+=f.Speed*dt; f.X+=Math.Sin((f.Y+f.Phase)*.012)*18*dt;
            if(f.Y>h+8){f.Y=-8;f.X=random.NextDouble()*w;}
            var dot=new Ellipse{Width=f.Size,Height=f.Size,Fill=new SolidColorBrush(System.Windows.Media.Color.FromArgb((byte)random.Next(170,245),255,255,255))};
            Canvas.SetLeft(dot,f.X);Canvas.SetTop(dot,f.Y);SnowCanvas.Children.Add(dot);
        }
    }
    sealed class Flake(double x,double y,double size,double speed)
    { public double X=x,Y=y,Size=size,Speed=speed,Phase=Random.Shared.NextDouble()*1000; }
}