using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MyGPcTimerControl;

namespace MYG.Screenshots;

/// <summary>
/// MyG PC Timer Control ekran görüntüleri. Kullanım: MyG.PcTimerControl.Screenshots.exe &lt;çıktı klasörü&gt;
/// Ana pencere (tepsi ikonu, ağ, güncelleme) ve gerçek OverlayWindow ekranda gösterilmez;
/// pencere içerikleri ekran dışı bir pencereye taşınıp uydurma verilerle çizilir.
/// </summary>
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var outDir = Path.GetFullPath(args.Length > 0 ? args[0] : Path.Combine("docs", "screenshots"));
        try
        {
            Shot.Watchdog(90);
            Shot.UseResourcesOf(typeof(App).Assembly);
            var app = new App();
            app.InitializeComponent();
            Shot.SkipAppStartup();

            // 1) Geri sayım penceresi (masaüstü arka planı üzerinde, sol üst köşe)
            var countdown = new CountdownWindow();
            countdown.UpdateCountdown(24);
            var host1 = Shot.Adopt(countdown, 300, 100);
            Compose(host1, 800, 450, new Thickness(10, 10, 0, 0), HorizontalAlignment.Left, VerticalAlignment.Top, 300, 100);
            Console.WriteLine("adım: görüntü alınıyor");
            Shot.Save(host1, Path.Combine(outDir, "01-geri-sayim.png"));
            host1.Close();

            // 2) Süre doldu ekranı (tam ekran kaplama görünümü, ekran dışı pencerede)
            var overlay = new OverlayWindow();
            overlay.SetWorkingHours(
            [
                new TimeRange { basla = "09:00", bitir = "12:30" },
                new TimeRange { basla = "14:00", bitir = "21:00" },
            ]);
            var host2 = Shot.Adopt(overlay, 1440, 900);
            Compose(host2, 1440, 900, new Thickness(0), HorizontalAlignment.Stretch, VerticalAlignment.Stretch, double.NaN, double.NaN);
            Console.WriteLine("adım: görüntü alınıyor");
            Shot.Save(host2, Path.Combine(outDir, "02-sure-doldu.png"));
            host2.Close();

            Environment.Exit(0);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
            return 1;
        }
    }

    /// <summary>Yarı saydam pencere içeriğini koyu mavi bir masaüstü arka planı üzerine yerleştirir.</summary>
    private static void Compose(Window host, double width, double height, Thickness margin,
        HorizontalAlignment h, VerticalAlignment v, double w, double ht)
    {
        var frame = (Border)host.Content;
        host.Content = null;
        frame.Margin = margin;
        frame.HorizontalAlignment = h;
        frame.VerticalAlignment = v;
        frame.Width = w;
        frame.Height = ht;

        var backdrop = new Border
        {
            Background =new LinearGradientBrush(Color.FromRgb(0x1F, 0x4E, 0x8C), Color.FromRgb(0x0B, 0x1B, 0x33), 45),
        };
        var demoText = new TextBlock
        {
            Text = "Demo masaüstü — Hat 2 Pano İzleme",
            Foreground = new SolidColorBrush(Color.FromArgb(0x99, 255, 255, 255)),
            FontSize = 22,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 120),
        };
        var grid = new Grid();
        grid.Children.Add(backdrop);
        grid.Children.Add(demoText);
        grid.Children.Add(frame);
        host.Width = width;
        host.Height = height;
        host.Content = grid;
        Shot.Pump(300);
    }
}
