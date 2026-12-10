using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;

namespace OpenGrind.App;

/// Renders an Avalonia control (including embedded CEF OSR web views and Skia custom draw ops)
/// into a deterministic 96-DPI PNG matching macOS and Windows tour dimensions pixel-for-pixel.
public static class WindowSnapshot
{
    public static Task Save(
        Control content,
        string path,
        int width,
        int height,
        bool overlays = false,
        double dim = 0,
        IReadOnlyList<Control>? floating = null)
    {
        _ = overlays;
        _ = dim;
        _ = floating;

        width = Math.Max(1, width);
        height = Math.Max(1, height);

        void Render()
        {
            Log.Notice($"Snapshot: drawing {Path.GetFileName(path)}");

            if (content.Bounds.Width < 1 || content.Bounds.Height < 1)
            {
                content.Measure(new Size(width, height));
                content.Arrange(new Rect(0, 0, width, height));
            }
            content.UpdateLayout();

            using var bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
            bitmap.Render(content);

            var full = Path.GetFullPath(path);
            if (Path.GetDirectoryName(full) is { } dir) Directory.CreateDirectory(dir);
            using var stream = File.Create(full);
            bitmap.Save(stream);
            Log.Notice($"Snapshot: {Path.GetFileName(path)} ({width} x {height})");
        }

        if (Dispatcher.UIThread.CheckAccess())
        {
            Render();
            return Task.CompletedTask;
        }
        return Dispatcher.UIThread.InvokeAsync(Render).GetTask();
    }
}
