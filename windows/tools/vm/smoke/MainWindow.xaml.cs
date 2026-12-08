using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace Smoke;

public sealed partial class MainWindow : Window
{
    private readonly string? _shot;
    private readonly int _hold;

    public MainWindow(string? shot, int hold, int width, int height)
    {
        _shot = shot;
        _hold = hold;
        InitializeComponent();
        Title = "OpenGrind smoke";
        AppWindow.ResizeClient(new Windows.Graphics.SizeInt32(width, height));
        AppWindow.Move(new Windows.Graphics.PointInt32(40, 40));
        if (_shot != null) Root.Loaded += async (_, _) => await ShootAndExit();
    }

    private async Task ShootAndExit()
    {
        try
        {
            await Task.Delay(1000); // let the first frame settle
            var rtb = new RenderTargetBitmap();
            await rtb.RenderAsync(Root);
            byte[] pixels = (await rtb.GetPixelsAsync()).ToArray();

            using var stream = new InMemoryRandomAccessStream();
            var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream);
            encoder.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied,
                (uint)rtb.PixelWidth, (uint)rtb.PixelHeight, 96, 96, pixels);
            await encoder.FlushAsync();

            var bytes = new byte[stream.Size];
            using (var reader = new DataReader(stream.GetInputStreamAt(0)))
            {
                await reader.LoadAsync((uint)stream.Size);
                reader.ReadBytes(bytes);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_shot!))!);
            await File.WriteAllBytesAsync(_shot!, bytes);

            if (_hold > 0) await Task.Delay(_hold * 1000);
            Application.Current.Exit();
        }
        catch (Exception e)
        {
            Fail(e);
        }
    }

    // Write the error next to the app and exit non-zero, so run-ui reports it.
    public static void Fail(Exception e)
    {
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "smoke-error.txt"), e.ToString());
        Environment.Exit(2);
    }
}
