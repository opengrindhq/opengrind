// Ported in part: one picture of the window's content as a PNG, with the orbs drawn in from the shader's own picture. Missing: the numbered
// pictures of the other tours, child windows and the view tree beside each picture.
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace OpenGrind.App;

public static class WindowSnapshot
{
    /// The window's content drawn by XAML (`RenderTargetBitmap`), at `width` × `height` pixels: the tour's size in points, whatever the
    /// display's scaling, so each picture lies beside its Mac twin pixel for pixel. The caption buttons are Windows' own and not in it: the tour lays a stand-in over the window (`CaptionArea.StandIn`).
    /// `dim` is the black laid over the web views' places (the window under a sheet): the veil over the XAML around them is `RootView.Dim`.
    /// `floating` names XAML laid over a web view whose colour may be the page's own (Go to file's light card over the editor), which `overlays`
    /// can't tell from the page's place: each is drawn on its own and laid over the picture where it sits.
    public static async Task Save(UIElement content, string path, int width, int height, bool overlays = false, double dim = 0,
        IReadOnlyList<FrameworkElement>? floating = null)
    {
        var bitmap = new RenderTargetBitmap();
        Log.Notice($"Snapshot: drawing {System.IO.Path.GetFileName(path)}");
        await bitmap.RenderAsync(content, width, height);
        Log.Notice("Snapshot: rendered");
        var pixels = (await bitmap.GetPixelsAsync()).ToArray();
        // XAML's picture leaves the web views out: each is drawn in where it sits.
        Log.Notice("Snapshot: pixels read");
        // What floats over a web view (the interview's reply dock) is XAML on top of the page; the page's picture is laid over the XAML one, so
        // that is drawn again from a picture made with the web views out of the way.
        byte[]? above = null;
        if (overlays)
        {
            var views = WebPage.Views(content).Where(v => v.Visibility == Visibility.Visible).ToList();
            foreach (var view in views) view.Visibility = Visibility.Collapsed;
            if (content is FrameworkElement frame) frame.UpdateLayout();
            var plain = new RenderTargetBitmap();
            await plain.RenderAsync(content, width, height);
            above = (await plain.GetPixelsAsync()).ToArray();
            foreach (var view in views) view.Visibility = Visibility.Visible;
            if (content is FrameworkElement back) back.UpdateLayout();
            // A page just shown again paints its first frame a moment later: a picture taken at once is blank.
            if (views.Count > 0) await Task.Delay(400);
        }
        await WebPage.DrawWebViews(content, pixels, bitmap.PixelWidth, bitmap.PixelHeight, above, dim);
        foreach (var each in floating ?? []) await DrawFloating(content, each, pixels, bitmap.PixelWidth, bitmap.PixelHeight);
        // Orbs: the shader's settled look for the orb's state (the Mac's window isn't drawing when it takes its pictures, so its are settled too),
        // rendered offscreen at the view's size: a composition visual isn't in XAML's picture.
        DrawOrbs(content, pixels, bitmap.PixelWidth, bitmap.PixelHeight);
        using var stream = new InMemoryRandomAccessStream();
        var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream);
        encoder.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied, (uint)bitmap.PixelWidth, (uint)bitmap.PixelHeight, 96, 96, pixels);
        await encoder.FlushAsync();
        var bytes = new byte[stream.Size];
        using (var reader = new DataReader(stream.GetInputStreamAt(0)))
        {
            await reader.LoadAsync((uint)stream.Size);
            reader.ReadBytes(bytes);
        }
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path))!);
        await File.WriteAllBytesAsync(path, bytes);
        Log.Notice($"Snapshot: {System.IO.Path.GetFileName(path)} ({bitmap.PixelWidth} x {bitmap.PixelHeight})");
    }

    /// `element` drawn alone by XAML and laid over `pixels` (BGRA, premultiplied, `width` wide) where it sits. A user control is drawn through its
    /// content: XAML's picture of the control itself comes back empty.
    private static async Task DrawFloating(UIElement content, FrameworkElement element, byte[] pixels, int width, int height)
    {
        if (element is UserControl { Content: FrameworkElement inner }) element = inner;
        if (element.ActualWidth < 1 || element.ActualHeight < 1 || !IsShown(element)) return;
        var scale = element.XamlRoot?.RasterizationScale ?? 1;
        var at = element.TransformToVisual(content).TransformPoint(new Windows.Foundation.Point(0, 0));
        var alone = new RenderTargetBitmap();
        await alone.RenderAsync(element, (int)Math.Round(element.ActualWidth * scale), (int)Math.Round(element.ActualHeight * scale));
        var picture = (await alone.GetPixelsAsync()).ToArray();
        var (left, top, w) = ((int)Math.Round(at.X * scale), (int)Math.Round(at.Y * scale), alone.PixelWidth);
        for (var y = 0; y < alone.PixelHeight; y++)
        {
            var ty = top + y;
            if (ty < 0 || ty >= height) continue;
            for (var x = 0; x < w; x++)
            {
                var tx = left + x;
                if (tx < 0 || tx >= width) continue;
                var s = (y * w + x) * 4;
                var d = (ty * width + tx) * 4;
                var alpha = picture[s + 3];
                if (alpha == 0) continue;
                for (var c = 0; c < 4; c++) pixels[d + c] = (byte)Math.Min(255, picture[s + c] + pixels[d + c] * (255 - alpha) / 255);
            }
        }
    }

    /// Each orb, from the shader, over `pixels` (BGRA, premultiplied, `width` wide) where it sits.
    private static void DrawOrbs(UIElement content, byte[] pixels, int width, int height)
    {
        foreach (var orb in Orbs(content))
        {
            if (orb.ActualWidth < 1 || orb.ActualHeight < 1 || !IsShown(orb)) continue;
            var scale = orb.XamlRoot?.RasterizationScale ?? 1;
            var at = orb.TransformToVisual(content).TransformPoint(new Windows.Foundation.Point(0, 0));
            Log.Notice($"Snapshot: an orb {orb.ActualWidth:0} x {orb.ActualHeight:0}");
            if (orb.SnapshotImage(settled: true) is not { } picture) continue;
            var (left, top) = ((int)Math.Round(at.X * scale), (int)Math.Round(at.Y * scale));
            for (var y = 0; y < picture.Height; y++)
            {
                var ty = top + y;
                if (ty < 0 || ty >= height) continue;
                for (var x = 0; x < picture.Width; x++)
                {
                    var tx = left + x;
                    if (tx < 0 || tx >= width) continue;
                    var s = (y * picture.Width + x) * 4;
                    var d = (ty * width + tx) * 4;
                    var alpha = picture.Bgra[s + 3];
                    if (alpha == 0) continue;
                    // Premultiplied "over": the orb's colour plus what was there, less the orb's own cover.
                    for (var c = 0; c < 4; c++) pixels[d + c] = (byte)Math.Min(255, picture.Bgra[s + c] + pixels[d + c] * (255 - alpha) / 255);
                }
            }
        }
    }

    private static bool IsShown(FrameworkElement element)
    {
        for (DependencyObject? at = element; at is not null; at = VisualTreeHelper.GetParent(at))
        {
            if (at is UIElement { Visibility: not Visibility.Visible }) return false;
        }
        return true;
    }

    private static IEnumerable<SamOrbLayerView> Orbs(DependencyObject root)
    {
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is SamOrbLayerView orb) yield return orb;
            foreach (var inner in Orbs(child)) yield return inner;
        }
    }
}
