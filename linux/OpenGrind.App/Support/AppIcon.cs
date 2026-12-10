using System.Runtime.InteropServices;
using Avalonia.Controls;
using SkiaSharp;

namespace OpenGrind.App;

/// Generates the OpenGrind window icon in the active `ColorTheme`'s accent gradient as a 256×256 PNG (or Avalonia `WindowIcon`)
/// using SkiaSharp, so every theme in `shared/look/themes.json` gets a matching taskbar/window icon automatically.
public static class AppIcon
{
    private const int Size = 256;

    /// BGRA straight-alpha 256×256 icon pixels matching Windows and macOS geometry.
    public static byte[] Pixels(ColorTheme theme)
    {
        var from = theme.Light.Accent.Color;
        var to = theme.Light.Accent2.Color;
        var pixels = new byte[Size * Size * 4];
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
                double qx = Math.Abs(px - Size / 2.0) - (Size / 2.0 - 12 - 54), qy = Math.Abs(py - Size / 2.0) - (Size / 2.0 - 12 - 54);
                var distance = Math.Sqrt(Math.Max(qx, 0) * Math.Max(qx, 0) + Math.Max(qy, 0) * Math.Max(qy, 0)) + Math.Min(Math.Max(qx, qy), 0) - 54;
                var cover = Math.Clamp(0.5 - distance, 0, 1);
                var index = (y * Size + x) * 4;
                if (cover <= 0) continue;
                var t = (px + py) / (2.0 * Size);
                double r = from.R + (to.R - from.R) * t, g = from.G + (to.G - from.G) * t, b = from.B + (to.B - from.B) * t;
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

    private static double Segment(double px, double py, double x1, double y1, double x2, double y2)
    {
        double dx = x2 - x1, dy = y2 - y1;
        var t = Math.Clamp(((px - x1) * dx + (py - y1) * dy) / (dx * dx + dy * dy), 0, 1);
        double cx = x1 + t * dx - px, cy = y1 + t * dy - py;
        return Math.Sqrt(cx * cx + cy * cy);
    }

    /// Encodes the theme-tinted 256×256 icon as PNG bytes using SkiaSharp.
    public static byte[] Png(ColorTheme theme)
    {
        var pixels = Pixels(theme);
        var info = new SKImageInfo(Size, Size, SKColorType.Bgra8888, SKAlphaType.Unpremul);
        using var bitmap = new SKBitmap(info);
        Marshal.Copy(pixels, 0, bitmap.GetPixels(), pixels.Length);
        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
        return encoded.ToArray();
    }

    /// Builds an Avalonia `WindowIcon` for `theme`.
    public static WindowIcon ForWindow(ColorTheme theme)
    {
        using var stream = new MemoryStream(Png(theme));
        return new WindowIcon(stream);
    }
}
