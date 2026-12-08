using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace OpenGrind.App;

/// The window's icon in the colour theme's colours (where the Mac's Dock plug-in does the same): a rounded square in the theme's accent gradient
/// holding the brand mark, drawn here by the pixel so no image file per theme has to be kept and a theme added to `themes.json` gets its icon. It is made as a PNG in
/// an `.ico`, which the window takes for its taskbar button and title bar. The installed app's own icon (the shortcut, the Start menu) is the original.
public static class AppIcon
{
    private const int Size = 256;

    /// The icon's pixels, BGRA, straight alpha: the theme's accent running into its partner across a rounded square, the brackets and the orb in white.
    public static byte[] Pixels(ColorTheme theme)
    {
        var from = theme.Light.Accent.Color;
        var to = theme.Light.Accent2.Color;
        var pixels = new byte[Size * Size * 4];
        // The mark's 24-unit box, laid in the middle of the square.
        const double unit = 6, origin = 56;
        (double X1, double Y1, double X2, double Y2)[] strokes =
        [
            (8, 6, 3, 12), (3, 12, 8, 18), (16, 6, 21, 12), (21, 12, 16, 18),
        ];
        for (var y = 0; y < Size; y++)
        {
            for (var x = 0; x < Size; x++)
            {
                double px = x + 0.5, py = y + 0.5;
                // The square: inset 12, corners 54.
                double qx = Math.Abs(px - Size / 2.0) - (Size / 2.0 - 12 - 54), qy = Math.Abs(py - Size / 2.0) - (Size / 2.0 - 12 - 54);
                var distance = Math.Sqrt(Math.Max(qx, 0) * Math.Max(qx, 0) + Math.Max(qy, 0) * Math.Max(qy, 0)) + Math.Min(Math.Max(qx, qy), 0) - 54;
                var cover = Math.Clamp(0.5 - distance, 0, 1);
                var index = (y * Size + x) * 4;
                if (cover <= 0) continue;
                var t = (px + py) / (2.0 * Size);
                double r = from.R + (to.R - from.R) * t, g = from.G + (to.G - from.G) * t, b = from.B + (to.B - from.B) * t;
                // The mark: the strokes' distance, the orb's.
                var ink = 0.0;
                foreach (var (x1, y1, x2, y2) in strokes)
                {
                    ink = Math.Max(ink, Math.Clamp(0.5 - (Segment(px, py, origin + x1 * unit, origin + y1 * unit, origin + x2 * unit, origin + y2 * unit) - 1.3 * unit), 0, 1));
                }
                ink = Math.Max(ink, Math.Clamp(0.5 - (Math.Sqrt((px - 128) * (px - 128) + (py - 128) * (py - 128)) - 3 * unit), 0, 1));
                r += (255 - r) * ink;
                g += (255 - g) * ink;
                b += (255 - b) * ink;
                pixels[index] = (byte)Math.Round(b);
                pixels[index + 1] = (byte)Math.Round(g);
                pixels[index + 2] = (byte)Math.Round(r);
                pixels[index + 3] = (byte)Math.Round(cover * 255);
            }
        }
        return pixels;
    }

    /// How far (px, py) is from the segment.
    private static double Segment(double px, double py, double x1, double y1, double x2, double y2)
    {
        double dx = x2 - x1, dy = y2 - y1;
        var t = Math.Clamp(((px - x1) * dx + (py - y1) * dy) / (dx * dx + dy * dy), 0, 1);
        double cx = x1 + t * dx - px, cy = y1 + t * dy - py;
        return Math.Sqrt(cx * cx + cy * cy);
    }

    /// An `.ico` holding one PNG, which is how Windows takes a 256-pixel icon.
    public static async Task<byte[]> Ico(ColorTheme theme)
    {
        using var stream = new InMemoryRandomAccessStream();
        var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream);
        encoder.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Straight, Size, Size, 96, 96, Pixels(theme));
        await encoder.FlushAsync();
        var png = new byte[stream.Size];
        using (var reader = new DataReader(stream.GetInputStreamAt(0)))
        {
            await reader.LoadAsync((uint)stream.Size);
            reader.ReadBytes(png);
        }
        using var file = new MemoryStream();
        using var writer = new BinaryWriter(file);
        writer.Write((ushort)0);
        writer.Write((ushort)1);
        writer.Write((ushort)1);
        // One entry: 256 × 256 is written as 0, 32 bits, the PNG's length, and where it starts.
        writer.Write((byte)0);
        writer.Write((byte)0);
        writer.Write((byte)0);
        writer.Write((byte)0);
        writer.Write((ushort)1);
        writer.Write((ushort)32);
        writer.Write((uint)png.Length);
        writer.Write((uint)22);
        writer.Write(png);
        writer.Flush();
        return file.ToArray();
    }

    /// The icon file for `theme`, made once and kept beside the settings.
    public static async Task<string?> File(ColorTheme theme, string folder)
    {
        try
        {
            var path = System.IO.Path.Combine(folder, $"icon-{theme.Id}.ico");
            if (!System.IO.File.Exists(path))
            {
                Directory.CreateDirectory(folder);
                await System.IO.File.WriteAllBytesAsync(path, await Ico(theme));
            }
            return path;
        }
        catch (Exception e)
        {
            Log.Error($"App icon: {e.Message}");
            return null;
        }
    }
}
