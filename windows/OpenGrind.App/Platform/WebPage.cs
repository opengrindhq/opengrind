using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Text.Json;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace OpenGrind.App;

/// What WKWebView does for the Mac's pages, done for WebView2: one private profile for every page the app builds as text (nothing kept on
/// disk between launches), navigation held to the page's own load, links opened in the browser, `prefers-color-scheme` set from the
/// app's appearance, and the pages' messages to the app.
///
/// A page posts with `window.webkit.messageHandlers.<name>.postMessage(body)`, as on the Mac, so its script is the same text on both: the
/// shim below turns that into WebView2's `chrome.webview.postMessage({ name, body })`. The page's own content runs no script (its CSP
/// allows none); the app's scripts are run by the host, as the Mac runs them in its own content world.
public static class WebPage
{
    private static Task<CoreWebView2Environment>? environment;

    /// Where WebView2 keeps its browser process's files: the data root's `WebView2` folder. Set once at launch.
    public static string DataRoot { get; set; } = OpenGrind.Runner.DataHome.Root;

    /// Extra switches for the browser process, set at launch before the first page: a tour's own (`OPENGRIND_WEBVIEW_ARGS`), after the
    /// switches below.
    public static string BrowserArguments { get; set; } = "";

    /// The GPU's work done in the browser process. WebView2's separate GPU process crashed in a loop on real Windows machines and on the
    /// build VM (every half second, whatever the GPU switches, until the browser gave up and every page went blank); in the browser process
    /// it doesn't. Always on, ahead of `BrowserArguments`.
    public const string InProcessGpu = "--in-process-gpu";

    /// Greyscale text in every page of the app, as WKWebView draws it: Chromium's default on Windows is ClearType, which fringes light text
    /// on a dark page with colour. The switch belongs to this app's own browser environment (its own user data folder), so no other WebView2
    /// program is touched, and it is always on, ahead of `BrowserArguments`.
    public const string GreyscaleText = "--disable-lcd-text";

    /// A view's count of new browsers started after one ended: a browser that keeps ending is given up on, so a crash loop doesn't build views
    /// for ever. A view that has run for a minute since its last rebuild starts counting again.
    public sealed class Rebuilds
    {
        private const int Most = 3;
        private int count;
        private DateTimeOffset last = DateTimeOffset.MinValue;

        /// Whether another rebuild may start now; counts it if so.
        public bool Allowed()
        {
            var now = DateTimeOffset.Now;
            if (now - last > TimeSpan.FromMinutes(1)) count = 0;
            last = now;
            return ++count <= Most;
        }
    }

    /// What a page's view does when it leaves the tree: its web view is closed, as a room's editor and board are at TearDown. A web view left
    /// open keeps its browser's renderer for as long as the app runs, nothing frees it once the page is gone: a question page left about 27 MB
    /// behind, a room 65 MB. The close waits a moment, so a view that is moved from one parent to another, or a panel put back at once, keeps its page.
    public sealed class Leaving
    {
        private static readonly TimeSpan Grace = TimeSpan.FromSeconds(1);
        private DispatcherQueueTimer? timer;

        /// `element` has left the tree: `release` runs once it has stayed out for a moment and `busy` is false (a web view that is still starting isn't closed under its start).
        public void Begin(FrameworkElement element, Func<bool> busy, Action release)
        {
            if (timer is null)
            {
                var wait = element.DispatcherQueue.CreateTimer();
                wait.Interval = Grace;
                wait.IsRepeating = false;
                wait.Tick += (_, _) =>
                {
                    if (element.IsLoaded) return;
                    if (busy()) wait.Start(); else release();
                };
                timer = wait;
            }
            timer.Start();
        }

        /// `element` is back in the tree: its page stays.
        public void Cancel() => timer?.Stop();
    }

    /// Pages on screen that haven't drawn yet: the tour waits for none before a picture.
    public static int Loading { get; set; }

    /// `window.webkit.messageHandlers.<name>.postMessage(body)` on WebView2.
    public const string Shim = """
        (() => {
          if (window.webkit && window.webkit.messageHandlers) { return; }
          const post = (name) => ({ postMessage: (body) => window.chrome.webview.postMessage({ name: name, body: body }) });
          window.webkit = { messageHandlers: new Proxy({}, { get: (_, name) => post(String(name)) }) };
        })();
        """;

    /// Posted by the host's script once the page has put two frames on screen (`DrawnScript`): the view is shown from then on.
    private const string DrawnMessage = "opengrindPageDrawn";

    /// One of a question's page's keys, pressed in a page the app draws (`PageKeys`).
    public static Action<int>? PageKeyPressed { get; set; }

    /// One of the board's zoom keys, pressed in a page the app draws (`PageKeys.ZoomMessage`), with its virtual-key code.
    public static event Action<int>? PageZoomKeyPressed;

    /// Two animation frames after the page's load, so the first has reached the screen.
    private const string DrawnScript = """
        requestAnimationFrame(() => requestAnimationFrame(() => window.chrome.webview.postMessage({ name: 'opengrindPageDrawn' })));
        """;

    /// The longest a view stays hidden after its page's load, so a page that never says it drew is shown anyway.
    private static readonly TimeSpan DrawnAtMost = TimeSpan.FromSeconds(2);

    /// A page's right-click menu cut down (`WebMenu.Keep`): the browser's own items removed, or, for the editor, all but Cut, Copy, Paste and Select all.
    public static void TrimMenu(IList<CoreWebView2ContextMenuItem> items, bool editor)
    {
        var names = items.Select(item => item.Kind == CoreWebView2ContextMenuItemKind.Separator ? null : item.Name).ToList();
        var keep = WebMenu.Keep(names, editor);
        for (var i = items.Count - 1; i >= 0; i--)
        {
            if (!keep.Contains(i)) items.RemoveAt(i);
        }
    }

    /// The view's browser, made private and held to its own page. `received` gets each message the app's scripts post: its name and body.
    /// `origin` is a page of the app's own files served under a host of its own (the editor's `https://editor.opengrind.invalid/`): its loads
    /// are the page's own too. `drawn` runs each time the view is shown after a page's load (or once, when the view can't start), so a place
    /// can keep its loading state up until then. A view hidden again (`Opacity` 0) before another load is shown again once that page has drawn.
    public static async Task<CoreWebView2?> Prepare(WebView2 view, string accessibleName, Action<string, JsonElement>? received = null, string? origin = null, Action? drawn = null)
    {
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(view, accessibleName);
        view.DefaultBackgroundColor = Microsoft.UI.Colors.Transparent;
        // Until its page has drawn, a web view shows black on some machines (a clear background composed as opaque), as it starts its
        // browser and while the page loads: it stays out of sight, and the panel's own colour shows, until the page's first frames are up.
        view.Opacity = 0;
        try
        {
            var made = await (environment ??= CoreWebView2Environment.CreateWithOptionsAsync(
                null, System.IO.Path.Combine(DataRoot, "WebView2"), new CoreWebView2EnvironmentOptions { AdditionalBrowserArguments = $"{GreyscaleText} {InProcessGpu} {BrowserArguments}".Trim() }).AsTask());
            var options = made.CreateCoreWebView2ControllerOptions();
            options.IsInPrivateModeEnabled = true;
            await view.EnsureCoreWebView2Async(made, options);
        }
        catch (Exception e)
        {
            Log.Error($"A page's web view didn't start: {e.Message}");
            view.Opacity = 1;
            drawn?.Invoke();
            return null;
        }
        var core = view.CoreWebView2;
        DispatcherQueueTimer? latest = null;
        void Shown()
        {
            latest?.Stop();
            if (view.Opacity >= 1) return;
            view.Opacity = 1;
            drawn?.Invoke();
        }
        core.NavigationCompleted += async (_, _) =>
        {
            if (view.Opacity >= 1) return;
            if (latest is null)
            {
                latest = view.DispatcherQueue.CreateTimer();
                latest.Interval = DrawnAtMost;
                latest.IsRepeating = false;
                latest.Tick += (_, _) => Shown();
            }
            latest.Start();
            if (IsGone(core)) return;
            try { await core.ExecuteScriptAsync(DrawnScript); }
            catch (Exception) { Shown(); }
        };
        // The editor and the board, which have files of their own, are a room's: the keys there are the room's.
        if (origin is null)
        {
            core.NavigationCompleted += async (_, _) =>
            {
                if (IsGone(core)) return;
                try { await core.ExecuteScriptAsync(PageKeys.PageScript); }
                catch (Exception e) { Log.Error($"A page's keys weren't handed on: {e.Message}"); }
            };
        }
        var browser = environment;
        // Once the browser process has exited nothing made from it works again: the core is marked, and the next page starts a new browser.
        core.ProcessFailed += (_, e) =>
        {
            if (e.ProcessFailedKind != CoreWebView2ProcessFailedKind.BrowserProcessExited) return;
            gone.TryAdd(core, new object());
            if (ReferenceEquals(environment, browser)) environment = null;
        };
        var settings = core.Settings;
        settings.AreDevToolsEnabled = false;
        settings.AreDefaultContextMenusEnabled = true;
        // The default menu is the browser's: no Back, Reload, Save as, Print or Inspect (`WebMenu`). The editor trims it further.
        core.ContextMenuRequested += (_, e) => TrimMenu(e.MenuItems, editor: false);
        settings.IsStatusBarEnabled = false;
        settings.IsZoomControlEnabled = false;
        settings.AreBrowserAcceleratorKeysEnabled = false;
        settings.IsSwipeNavigationEnabled = false;
        settings.IsGeneralAutofillEnabled = false;
        settings.IsPasswordAutosaveEnabled = false;
        settings.IsBuiltInErrorPageEnabled = false;
        settings.AreHostObjectsAllowed = false;
        settings.IsWebMessageEnabled = true;
        // Only the page's own load is allowed. A link opens in the browser when it is a web or mail link and does nothing otherwise.
        core.NavigationStarting += (_, e) =>
        {
            var uri = e.Uri ?? "";
            // The app's own host is its own load, though WebView2 calls a load the app starts "user initiated".
            var own = (!e.IsUserInitiated && (uri.StartsWith("data:", StringComparison.Ordinal) || uri == "about:blank"))
                || (origin is not null && uri.StartsWith(origin, StringComparison.Ordinal));
            if (own) return;
            e.Cancel = true;
            OpenOutside(uri);
        };
        core.NewWindowRequested += (_, e) =>
        {
            e.Handled = true;
            OpenOutside(e.Uri ?? "");
        };
        core.WebMessageReceived += (_, e) =>
        {
            try
            {
                using var json = JsonDocument.Parse(e.WebMessageAsJson);
                var root = json.RootElement;
                if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("name", out var name)) return;
                if (name.GetString() == DrawnMessage)
                {
                    Shown();
                    return;
                }
                if (name.GetString() == PageKeys.Message)
                {
                    if (root.TryGetProperty("body", out var key) && key.ValueKind == JsonValueKind.Number && key.TryGetInt32(out var code)) PageKeyPressed?.Invoke(code);
                    return;
                }
                if (name.GetString() == PageKeys.ZoomMessage)
                {
                    if (root.TryGetProperty("body", out var key) && key.ValueKind == JsonValueKind.Number && key.TryGetInt32(out var code)) PageZoomKeyPressed?.Invoke(code);
                    return;
                }
                if (received is null) return;
                var body = root.TryGetProperty("body", out var b) ? b.Clone() : default;
                received(name.GetString() ?? "", body);
            }
            catch (JsonException) { }
        };
        return core;
    }

    private static async void OpenOutside(string uri)
    {
        if (!Uri.TryCreate(uri, UriKind.Absolute, out var url) || url.Scheme is not ("http" or "https" or "mailto")) return;
        try { await Windows.System.Launcher.LaunchUriAsync(url); } catch { }
    }

    /// The page follows `prefers-color-scheme`, which WebView2 takes from the profile: set from the app's appearance so it switches in the
    /// same frame as the panels around it, without reloading.
    public static void Appearance(CoreWebView2 core, bool dark)
    {
        if (IsGone(core)) return;
        var scheme = dark ? CoreWebView2PreferredColorScheme.Dark : CoreWebView2PreferredColorScheme.Light;
        try
        {
            if (core.Profile.PreferredColorScheme != scheme) core.Profile.PreferredColorScheme = scheme;
        }
        catch (COMException e)
        {
            // A browser that ended before the app was told: the page is gone, and its view's own recovery follows.
            Log.Error($"A page's appearance wasn't set: {e.Message}");
        }
    }

    private static readonly ConditionalWeakTable<CoreWebView2, object> gone = new();

    /// Whether the core can't be used any more: its browser process has exited. A page that got a new browser has a new core.
    public static bool IsGone([System.Diagnostics.CodeAnalysis.NotNullWhen(false)] CoreWebView2? core) => core is null || gone.TryGetValue(core, out _);

    /// A page's CSS with its appearance chosen in the text: the dark rules on or off. WebView2 doesn't take a profile's colour scheme
    /// reliably for a page loaded from a string, so the page carries it, and a change of appearance loads the page again.
    public static string ForScheme(string html, bool dark) => html
        .Replace("@media (prefers-color-scheme: dark)", dark ? "@media all" : "@media not all")
        .Replace("<meta name=\"color-scheme\" content=\"light dark\">", $"<meta name=\"color-scheme\" content=\"{(dark ? "dark" : "light")}\">")
        .Replace("font-src 'none'", MonoFace(dark).Length > 0 ? "font-src data:" : "font-src 'none'")
        // The panel behind, drawn by the page itself (WebView2 smooths text on a transparent page as if on black).
        .Replace("</head>", $"<style>{MonoFace(dark)}html {{ background: #{Palette.Panel.Color.R:X2}{Palette.Panel.Color.G:X2}{Palette.Panel.Color.B:X2}; }}</style></head>");

    /// Cascadia Mono for a page's mono text. Windows doesn't have it, and a page loaded from a string can't reach the app's copy, so the
    /// page carries it inline: a 30 KB cut of the app's font per weight (`Assets/Fonts/CascadiaMono-Page-*.woff2`,
    /// `windows/tools/fonts/page_mono.py`). Its superscript digits are the full digits made smaller: Cascadia's own are a third of a digit
    /// high, and a constraint's 10⁴ read as a dot at 11.5 px.
    /// Light text on a dark panel draws heavier than the Mac's, so a dark page takes cuts 60 lighter (340 and 540).
    private static readonly string lightFace = LoadMonoFace(400, 600), darkFace = LoadMonoFace(340, 540);
    private static string MonoFace(bool dark) => dark ? darkFace : lightFace;

    /// Waits, up to half a second, for the page's inline fonts: until then it draws in a fallback, and a page reported drawn (the tour's
    /// picture) would show it.
    public static async Task FontsReady(CoreWebView2 core)
    {
        for (var i = 0; i < 20; i++)
        {
            try { if (await core.ExecuteScriptAsync("document.fonts.status") != "\"loading\"") return; } catch { return; }
            await Task.Delay(25);
        }
    }

    private static string LoadMonoFace(int regular, int semibold)
    {
        try
        {
            var faces = new StringBuilder();
            foreach (var (weight, range) in new[] { (regular, "100 500"), (semibold, "550 900") })
            {
                var bytes = System.IO.File.ReadAllBytes(System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts", $"CascadiaMono-Page-{weight}.woff2"));
                faces.Append($"@font-face {{ font-family: \"Cascadia Mono\"; font-weight: {range}; font-style: normal; ")
                    .Append($"src: url(data:font/woff2;base64,{Convert.ToBase64String(bytes)}) format(\"woff2\"); }} ");
            }
            return faces.ToString();
        }
        catch (Exception e)
        {
            Log.Error($"The pages' mono font couldn't be read: {e.Message}");
            return "";
        }
    }

    /// Text as a JavaScript string literal.
    public static string JsString(string text)
    {
        var out_ = new StringBuilder(text.Length + 2).Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '"': out_.Append("\\\""); break;
                case '\\': out_.Append("\\\\"); break;
                case '\n': out_.Append("\\n"); break;
                case '\r': out_.Append("\\r"); break;
                case '\t': out_.Append("\\t"); break;
                case '<': out_.Append("\\u003C"); break;
                default:
                    if (c < ' ' || c == (char)0x2028 || c == (char)0x2029) out_.Append($"\\u{(int)c:X4}"); else out_.Append(c);
                    break;
            }
        }
        return out_.Append('"').ToString();
    }

    // Pictures

    /// Draws every web view under `content` into `pixels` (BGRA, premultiplied, `width` wide), where it sits: `RenderTargetBitmap` leaves
    /// a web view out, so the tour's pictures would show an empty panel where the statement is.
    /// The web views in `content`'s tree.
    public static IEnumerable<WebView2> Views(UIElement content) => Descendants(content).OfType<WebView2>();

    public static async Task DrawWebViews(UIElement content, byte[] pixels, int width, int height, byte[]? above = null, double dim = 0)
    {
        foreach (var view in Descendants(content).OfType<WebView2>())
        {
            var shown = IsShown(view, content);
            Log.Notice($"Snapshot: a web view {view.ActualWidth:0} x {view.ActualHeight:0}, shown {shown}, core {view.CoreWebView2 is not null}");
            if (view.CoreWebView2 is not { } core || view.ActualWidth < 1 || view.ActualHeight < 1 || !shown) continue;
            // The picture is in pixels and the layout in DIPs: at 125% a web view's place and size are 1.25 times what the layout says.
            var scale = view.XamlRoot?.RasterizationScale ?? 1;
            var at0 = view.TransformToVisual(content).TransformPoint(new Windows.Foundation.Point(0, 0));
            var origin = new Windows.Foundation.Point(at0.X * scale, at0.Y * scale);
            var (w, h) = ((int)Math.Round(view.ActualWidth * scale), (int)Math.Round(view.ActualHeight * scale));
            byte[] shot;
            try
            {
                using var stream = new InMemoryRandomAccessStream();
                // A web view that isn't being drawn (under a room that took the window) never answers: the picture goes without it.
                var capture = core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, stream).AsTask();
                if (await Task.WhenAny(capture, Task.Delay(TimeSpan.FromSeconds(4))) != capture)
                {
                    Log.Error("Snapshot: a web view didn't answer, so it is left out");
                    continue;
                }
                await capture;
                var decoder = await BitmapDecoder.CreateAsync(stream);
                var transform = new BitmapTransform { ScaledWidth = (uint)w, ScaledHeight = (uint)h, InterpolationMode = BitmapInterpolationMode.Fant };
                var data = await decoder.GetPixelDataAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied, transform,
                    ExifOrientationMode.IgnoreExifOrientation, ColorManagementMode.DoNotColorManage);
                shot = data.DetachPixelData();
            }
            catch (Exception e)
            {
                Log.Error($"Snapshot: a web view couldn't be drawn: {e.Message}");
                continue;
            }
            // The web view's own clip: what a scroll view around it hides stays hidden.
            var clip = Clip(view, content, scale);
            var back = Palette.Panel.Color;
            for (var y = 0; y < h; y++)
            {
                var ty = (int)Math.Round(origin.Y) + y;
                if (ty < 0 || ty >= height || ty < clip.Top || ty >= clip.Bottom) continue;
                for (var x = 0; x < w; x++)
                {
                    var tx = (int)Math.Round(origin.X) + x;
                    if (tx < 0 || tx >= width || tx < clip.Left || tx >= clip.Right) continue;
                    var s = (y * w + x) * 4;
                    var d = (ty * width + tx) * 4;
                    // XAML draws a web view's place as a flat grey: the panel's colour goes under the page instead, as on screen.
                    var alpha = shot[s + 3] / 255.0;
                    var under = new[] { back.B, back.G, back.R, (byte)255 };
                    for (var c = 0; c < 4; c++) pixels[d + c] = (byte)Math.Min(255, Math.Round(shot[s + c] + under[c] * (1 - alpha)));
                    // A sheet is up: on screen its dimming covers the web view as it does the XAML around it; here the page's picture lies over XAML's.
                    if (dim > 0) for (var c = 0; c < 3; c++) pixels[d + c] = (byte)Math.Round(pixels[d + c] * (1 - dim));
                }
            }
            if (above is null) continue;
            // XAML drawn over the view: whatever the view's place shows other than its plain background (the colour a little inside its corner: a
            // view that fills a panel meets the panel's rounded corner, which shows the window's base, so the very corner is no reference).
            var inside = Math.Min(16 * scale, Math.Min(w, h) - 1);
            var corner = ((int)Math.Round(origin.Y + inside) * width + (int)Math.Round(origin.X + inside)) * 4;
            if (corner < 0 || corner + 3 >= above.Length) continue;
            // A veil over the whole view (a room dimmed under a card): how much of the window's base colour the corner shows over the panel's.
            var baseColor = Palette.Base.Color;
            var veil = 0.0;
            var gap = new[] { baseColor.B - back.B, baseColor.G - back.G, baseColor.R - back.R };
            var widest = Array.IndexOf(gap.Select(Math.Abs).ToArray(), gap.Select(Math.Abs).Max());
            if (Math.Abs(gap[widest]) > 4) veil = Math.Clamp((above[corner + widest] - new[] { back.B, back.G, back.R }[widest]) / (double)gap[widest], 0, 1);
            if (veil < 0.05) veil = 0;
            var baseBytes = new[] { baseColor.B, baseColor.G, baseColor.R };
            for (var y = 0; y < h; y++)
            {
                var ty = (int)Math.Round(origin.Y) + y;
                if (ty < 0 || ty >= height || ty < clip.Top || ty >= clip.Bottom) continue;
                for (var x = 0; x < w; x++)
                {
                    var tx = (int)Math.Round(origin.X) + x;
                    if (tx < 0 || tx >= width || tx < clip.Left || tx >= clip.Right) continue;
                    var d = (ty * width + tx) * 4;
                    if (veil > 0)
                    {
                        for (var c = 0; c < 3; c++) pixels[d + c] = (byte)Math.Round(pixels[d + c] * (1 - veil) + baseBytes[c] * veil);
                    }
                    var differs = false;
                    for (var c = 0; c < 4; c++) if (Math.Abs(above[d + c] - above[corner + c]) > 2) differs = true;
                    if (!differs) continue;
                    var a = above[d + 3] / 255.0;
                    for (var c = 0; c < 4; c++) pixels[d + c] = (byte)Math.Min(255, Math.Round(above[d + c] + pixels[d + c] * (1 - a)));
                }
            }
        }
    }

    /// Whether the view is on screen: it and every element above it up to `content` are Visible (a pane hidden by its holder keeps the size it had).
    private static bool IsShown(FrameworkElement view, UIElement content)
    {
        for (DependencyObject? at = view; at is not null && at != content; at = VisualTreeHelper.GetParent(at))
        {
            if (at is UIElement { Visibility: not Visibility.Visible }) return false;
        }
        return true;
    }

    private static (double Left, double Top, double Right, double Bottom) Clip(FrameworkElement view, UIElement content, double scale)
    {
        var bounds = (Left: double.MinValue, Top: double.MinValue, Right: double.MaxValue, Bottom: double.MaxValue);
        for (var parent = VisualTreeHelper.GetParent(view) as FrameworkElement; parent is not null && parent != content; parent = VisualTreeHelper.GetParent(parent) as FrameworkElement)
        {
            if (parent is not ScrollViewer) continue;
            var at = parent.TransformToVisual(content).TransformPoint(new Windows.Foundation.Point(0, 0));
            bounds = (Math.Max(bounds.Left, at.X * scale), Math.Max(bounds.Top, at.Y * scale), Math.Min(bounds.Right, (at.X + parent.ActualWidth) * scale), Math.Min(bounds.Bottom, (at.Y + parent.ActualHeight) * scale));
        }
        return bounds;
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            yield return child;
            foreach (var inner in Descendants(child)) yield return inner;
        }
    }
}
