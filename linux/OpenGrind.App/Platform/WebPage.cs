using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xilium.CefGlue;
using Xilium.CefGlue.Avalonia;
using Xilium.CefGlue.Common;
using Xilium.CefGlue.Common.Handlers;
using Xilium.CefGlue.Common.Shared;

namespace OpenGrind.App;

/// Embedded Chromium (CEF OSR via `CefGlue.Next.Avalonia`) host for statements, editor, board, and editorial pages.
/// Provides greyscale font smoothing (`--disable-lcd-text`), private `<DataRoot>/CEF` storage, custom `https://*.opengrind.invalid/`
/// scheme handlers, and the exact `window.webkit.messageHandlers` Proxy shim shared with macOS and Windows.
public static class WebPage
{
    public const string PageOrigin = "https://page.opengrind.invalid/";
    public const string EditorOrigin = "https://editor.opengrind.invalid/";
    public const string BoardOrigin = "https://board.opengrind.invalid/";

    public const string GreyscaleText = "--disable-lcd-text";

    private const string DrawnMessage = "opengrindPageDrawn";
    private const string DrawnScript = """
        requestAnimationFrame(() => requestAnimationFrame(() => {
          if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.opengrindPageDrawn) {
            window.webkit.messageHandlers.opengrindPageDrawn.postMessage(null);
          }
        }));
        """;

    private static readonly TimeSpan DrawnAtMost = TimeSpan.FromSeconds(2);
    private static readonly object InitLock = new();
    private static bool initAttempted;
    private static bool initialized;

    private static readonly ConcurrentDictionary<string, string> InMemoryPages = new();

    /// Where CEF keeps its browser process's private cache: `<DataRoot>/CEF`. Set once at launch.
    public static string DataRoot { get; set; } = OpenGrind.Runner.DataHome.Root;

    /// Extra switches for the CEF browser process, set at launch before the first page (`OPENGRIND_WEBVIEW_ARGS`).
    public static string BrowserArguments { get; set; } = "";

    /// Disabled automatically in unit-test processes so `Avalonia.Headless` tests never spawn Chromium subprocesses.
    public static bool UseEmbeddedBrowser { get; set; } = !LaunchOptions.IsTestProcess;

    /// Pages on screen that haven't drawn yet: the tour waits for zero before snapping a picture.
    public static int Loading { get; set; }

    /// Whether CEF is ready to render embedded web views in this process.
    public static bool IsReady => initialized && CefRuntimeLoader.IsLoaded;

    /// `window.webkit.messageHandlers.<name>.postMessage(body)` bridged to CEF's registered native object (`__ogBridge`).
    public const string Shim = """
        (() => {
          if (window.webkit && window.webkit.messageHandlers) { return; }
          const post = (name) => ({
            postMessage: (body) => {
              if (window.__ogBridge && typeof window.__ogBridge.postMessage === 'function') {
                window.__ogBridge.postMessage(String(name), JSON.stringify(body === undefined ? null : body));
              }
            }
          });
          window.webkit = { messageHandlers: new Proxy({}, { get: (_, name) => post(String(name)) }) };
        })();
        """;

    /// Crash-loop limiter: at most 3 browser rebuilds per minute; resets after 1 minute of stability.
    public sealed class Rebuilds
    {
        private const int Most = 3;
        private readonly Func<DateTimeOffset> clock;
        private int count;
        private DateTimeOffset last = DateTimeOffset.MinValue;

        public Rebuilds(Func<DateTimeOffset>? clock = null) => this.clock = clock ?? (() => DateTimeOffset.Now);

        public bool Allowed()
        {
            var now = clock();
            if (now - last > TimeSpan.FromMinutes(1)) count = 0;
            last = now;
            return ++count <= Most;
        }
    }

    /// Releases a web view's renderer 1 second after leaving the visual tree, unless it re-attaches in time.
    public sealed class Leaving
    {
        private static readonly TimeSpan Grace = TimeSpan.FromSeconds(1);
        private DispatcherTimer? timer;

        public void Begin(Control element, Func<bool> busy, Action release)
        {
            timer?.Stop();
            var wait = new DispatcherTimer { Interval = Grace };
            wait.Tick += (_, _) =>
            {
                wait.Stop();
                if (element.IsAttachedToVisualTree()) return;
                if (busy()) wait.Start();
                else release();
            };
            timer = wait;
            wait.Start();
        }

        public void Cancel()
        {
            timer?.Stop();
            timer = null;
        }
    }

    /// Parses `--flag` / `--key=value` switches and always prepends `--disable-lcd-text`.
    public static KeyValuePair<string, string>[] BuildCommandLineFlags(string? extraArguments)
    {
        var list = new List<KeyValuePair<string, string>>
        {
            new("disable-lcd-text", ""),
        };
        if (string.IsNullOrWhiteSpace(extraArguments)) return [.. list];
        foreach (var raw in extraArguments.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var trimmed = raw.StartsWith("--", StringComparison.Ordinal) ? raw[2..] : raw;
            if (trimmed.Length == 0) continue;
            var eq = trimmed.IndexOf('=');
            var key = eq < 0 ? trimmed : trimmed[..eq];
            var val = eq < 0 ? "" : trimmed[(eq + 1)..];
            if (key.Equals("disable-lcd-text", StringComparison.OrdinalIgnoreCase)) continue;
            list.Add(new KeyValuePair<string, string>(key, val));
        }
        return [.. list];
    }

    /// Initializes CEF OSR once per process. Returns false when running in headless tests or if native CEF libraries are unavailable.
    public static bool EnsureInitialized()
    {
        if (!UseEmbeddedBrowser) return false;
        lock (InitLock)
        {
            if (initAttempted) return initialized;
            initAttempted = true;
            try
            {
                var cacheRoot = Path.Combine(DataRoot, "CEF");
                Directory.CreateDirectory(cacheRoot);
                var settings = new CefSettings
                {
                    RootCachePath = cacheRoot,
                    WindowlessRenderingEnabled = true,
                    NoSandbox = true,
                    LogSeverity = CefLogSeverity.Warning,
                    LogFile = Path.Combine(DataRoot, "cef.log"),
                };
                var flags = BuildCommandLineFlags(BrowserArguments);
                var schemes = new[]
                {
                    MakeScheme("editor.opengrind.invalid", new DirectorySchemeHandlerFactory(Path.Combine(AppContext.BaseDirectory, "Resources", "Editor"))),
                    MakeScheme("board.opengrind.invalid", new DirectorySchemeHandlerFactory(Path.Combine(AppContext.BaseDirectory, "Resources", "Board"))),
                    MakeScheme("page.opengrind.invalid", new PageSchemeHandlerFactory()),
                };
                CefRuntimeLoader.Initialize(settings, flags, schemes);
                initialized = CefRuntimeLoader.IsLoaded;
            }
            catch (Exception e)
            {
                Log.Error($"CEF initialization failed: {e.Message}");
                initialized = false;
            }
            return initialized;
        }
    }

    private static CustomScheme MakeScheme(string domain, CefSchemeHandlerFactory factory) => new()
    {
        SchemeName = "https",
        DomainName = domain,
        IsStandard = true,
        IsSecure = true,
        IsCorsEnabled = true,
        IsFetchEnabled = true,
        SchemeHandlerFactory = factory,
    };

    /// Registers an in-memory HTML document under `https://page.opengrind.invalid/<id>` and returns its URL.
    public static string RegisterPage(string pageId, string html)
    {
        InMemoryPages[pageId] = html;
        return $"{PageOrigin}{pageId}";
    }

    /// Removes an in-memory HTML document when its view is released.
    public static void UnregisterPage(string pageId) => InMemoryPages.TryRemove(pageId, out _);

    /// Configures an `AvaloniaCefBrowser` with navigation containment, context menu trimming, JS message bridge, and 2-rAF reveal.
    public static bool Prepare(
        AvaloniaCefBrowser view,
        string accessibleName,
        Action<string, JsonElement>? received = null,
        string? origin = null,
        bool editor = false,
        Action? onRenderProcessTerminated = null)
    {
        AutomationProperties.SetName(view, accessibleName);
        if (!EnsureInitialized()) return false;

        view.Opacity = 0;
        var revealTimer = new DispatcherTimer { Interval = DrawnAtMost };
        revealTimer.Tick += (_, _) =>
        {
            revealTimer.Stop();
            view.Opacity = 1;
        };

        var bridge = new MessageBridge((name, bodyJson) =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (name == DrawnMessage)
                {
                    revealTimer.Stop();
                    view.Opacity = 1;
                    return;
                }
                if (received is null) return;
                try
                {
                    using var doc = JsonDocument.Parse(string.IsNullOrEmpty(bodyJson) ? "null" : bodyJson);
                    received(name, doc.RootElement.Clone());
                }
                catch (JsonException) { }
            });
        });

        view.RegisterJavascriptObject(bridge, "__ogBridge");
        view.RequestHandler = new ContainedRequestHandler(origin, onRenderProcessTerminated);
        view.LifeSpanHandler = new ExternalPopupLifeSpanHandler();
        view.ContextMenuHandler = new TrimmedContextMenuHandler(editor);

        view.LoadEnd += (_, e) =>
        {
            if (!e.Frame.IsMain) return;
            Dispatcher.UIThread.Post(() =>
            {
                if (view.Opacity < 1) revealTimer.Start();
                try
                {
                    view.ExecuteJavaScript(Shim);
                    view.ExecuteJavaScript(DrawnScript);
                }
                catch (Exception ex)
                {
                    Log.Error($"WebPage load script failed: {ex.Message}");
                    revealTimer.Stop();
                    view.Opacity = 1;
                }
            });
        };

        return true;
    }

    private static void OpenOutside(string uri)
    {
        if (!Uri.TryCreate(uri, UriKind.Absolute, out var url) || url.Scheme is not ("http" or "https" or "mailto")) return;
        _ = PackageUpdates.OpenUrl(url);
    }

    /// Rewrites a page's HTML for the active appearance (light/dark), substitutes bundled Inter + base64 Cascadia Mono,
    /// and sets the document background to `Palette.Panel` so greyscale antialiasing blends seamlessly.
    public static string ForScheme(string html, bool dark) => html
        .Replace("@media (prefers-color-scheme: dark)", dark ? "@media all" : "@media not all")
        .Replace("<meta name=\"color-scheme\" content=\"light dark\">", $"<meta name=\"color-scheme\" content=\"{(dark ? "dark" : "light")}\">")
        .Replace(WebFonts.Ui, "\"Inter\", system-ui, sans-serif")
        .Replace("font-src 'none'", MonoFace(dark).Length > 0 ? "font-src data:" : "font-src 'none'")
        .Replace("</head>", $"<style>{MonoFace(dark)}html {{ background: #{Palette.Panel.Color.R:X2}{Palette.Panel.Color.G:X2}{Palette.Panel.Color.B:X2}; }}</style></head>");

    private static readonly string LightFace = LoadMonoFace(400, 600);
    private static readonly string DarkFace = LoadMonoFace(340, 540);
    private static string MonoFace(bool dark) => dark ? DarkFace : LightFace;

    private static string LoadMonoFace(int regular, int semibold)
    {
        try
        {
            var faces = new StringBuilder();
            foreach (var (weight, range) in new[] { (regular, "100 500"), (semibold, "550 900") })
            {
                var path = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts", $"CascadiaMono-Page-{weight}.woff2");
                if (!File.Exists(path)) return "";
                var bytes = File.ReadAllBytes(path);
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

    /// Waits up to 500 ms for the page's inline `@font-face` rules to finish loading.
    public static async Task FontsReady(AvaloniaCefBrowser browser)
    {
        for (var i = 0; i < 20; i++)
        {
            try
            {
                var status = await browser.EvaluateJavaScript<string>("document.fonts ? document.fonts.status : 'loaded'", timeout: TimeSpan.FromMilliseconds(250));
                if (!string.Equals(status, "loading", StringComparison.OrdinalIgnoreCase)) return;
            }
            catch { return; }
            await Task.Delay(25);
        }
    }

    /// Encodes `text` as a safe JavaScript string literal.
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
                    if (c < ' ' || c == (char)0x2028 || c == (char)0x2029) out_.Append($"\\u{(int)c:X4}");
                    else out_.Append(c);
                    break;
            }
        }
        return out_.Append('"').ToString();
    }

    /// Safely resolves a request path under `rootDirectory`, preventing directory traversal outside `rootDirectory`.
    public static string? ResolveAssetFile(string rootDirectory, string requestPath)
    {
        if (string.IsNullOrEmpty(rootDirectory)) return null;
        var rootFull = Path.GetFullPath(rootDirectory);
        if (!rootFull.EndsWith(Path.DirectorySeparatorChar)) rootFull += Path.DirectorySeparatorChar;

        var withoutQuery = requestPath.Split('?', '#')[0];
        var decoded = Uri.UnescapeDataString(withoutQuery).TrimStart('/');
        if (decoded.Length == 0) decoded = "index.html";
        var candidate = Path.GetFullPath(Path.Combine(rootFull, decoded));
        if (!candidate.StartsWith(rootFull, StringComparison.Ordinal)) return null;
        if (Directory.Exists(candidate)) candidate = Path.Combine(candidate, "index.html");
        return File.Exists(candidate) ? candidate : null;
    }

    public static string MimeTypeFor(string pathOrExtension) => Path.GetExtension(pathOrExtension).ToLowerInvariant() switch
    {
        ".html" or ".htm" => "text/html; charset=utf-8",
        ".js" or ".mjs" => "application/javascript; charset=utf-8",
        ".css" => "text/css; charset=utf-8",
        ".json" => "application/json; charset=utf-8",
        ".svg" => "image/svg+xml",
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".woff2" => "font/woff2",
        ".woff" => "font/woff",
        ".ttf" => "font/ttf",
        ".wasm" => "application/wasm",
        _ => "application/octet-stream",
    };

    // Native CEF bridge & handlers

    public sealed class MessageBridge(Action<string, string> onMessage)
    {
        public void PostMessage(string name, string bodyJson) => onMessage(name, bodyJson);
    }

    private sealed class ContainedRequestHandler(string? origin, Action? onRenderProcessTerminated) : RequestHandler
    {
        protected override bool OnBeforeBrowse(CefBrowser browser, CefFrame frame, CefRequest request, bool userGesture, bool isRedirect)
        {
            var uri = request.Url ?? "";
            var own = uri == "about:blank"
                || uri.StartsWith("data:", StringComparison.Ordinal)
                || uri.StartsWith(PageOrigin, StringComparison.Ordinal)
                || (origin is not null && uri.StartsWith(origin, StringComparison.Ordinal));
            if (own) return false;
            OpenOutside(uri);
            return true;
        }

        protected override void OnRenderProcessTerminated(CefBrowser browser, CefTerminationStatus status, int error_code, string error)
        {
            Log.Error($"CEF render process terminated ({status}, {error_code}): {error}");
            onRenderProcessTerminated?.Invoke();
        }
    }

    private sealed class ExternalPopupLifeSpanHandler : LifeSpanHandler
    {
        protected override bool OnBeforePopup(
            CefBrowser browser, CefFrame frame, int popupId, string targetUrl, string targetFrameName,
            CefWindowOpenDisposition targetDisposition, bool userGesture, CefPopupFeatures popupFeatures,
            CefWindowInfo windowInfo, ref CefClient client, CefBrowserSettings settings,
            ref CefDictionaryValue extraInfo, ref bool noJavascriptAccess)
        {
            OpenOutside(targetUrl ?? "");
            return true;
        }
    }

    private sealed class TrimmedContextMenuHandler(bool editor) : ContextMenuHandler
    {
        protected override void OnBeforeContextMenu(CefBrowser browser, CefFrame frame, CefContextMenuParams state, CefMenuModel model)
        {
            var count = (int)model.Count;
            var names = new List<string?>(count);
            for (var i = 0; i < count; i++)
            {
                var idx = (UIntPtr)i;
                if (model.GetItemTypeAt(idx) == CefMenuItemType.Separator)
                {
                    names.Add(null);
                }
                else
                {
                    var label = model.GetLabelAt(idx)?.Replace("&", "").Trim();
                    names.Add(label?.ToLowerInvariant() switch
                    {
                        "cut" => "cut",
                        "copy" => "copy",
                        "paste" => "paste",
                        "select all" => "selectAll",
                        "back" => "back",
                        "forward" => "forward",
                        "reload" => "reload",
                        "save as..." or "save as…" => "saveAs",
                        "print..." or "print…" => "print",
                        "inspect" => "inspectElement",
                        _ => label,
                    });
                }
            }
            var keep = WebMenu.Keep(names, editor);
            for (var i = count - 1; i >= 0; i--)
                if (!keep.Contains(i)) model.RemoveAt((UIntPtr)i);
        }
    }

    private sealed class DirectorySchemeHandlerFactory(string rootDirectory) : CefSchemeHandlerFactory
    {
        protected override CefResourceHandler Create(CefBrowser browser, CefFrame frame, string schemeName, CefRequest request)
        {
            var handler = new DefaultResourceHandler();
            if (Uri.TryCreate(request.Url, UriKind.Absolute, out var uri) && ResolveAssetFile(rootDirectory, uri.AbsolutePath) is { } file)
            {
                handler.Response = new MemoryStream(File.ReadAllBytes(file));
                handler.MimeType = MimeTypeFor(file);
                handler.Status = 200;
                handler.StatusText = "OK";
                handler.Headers["Access-Control-Allow-Origin"] = "*";
            }
            else
            {
                handler.Response = new MemoryStream(Encoding.UTF8.GetBytes("Not found"));
                handler.MimeType = "text/plain; charset=utf-8";
                handler.Status = 404;
                handler.StatusText = "Not Found";
            }
            return handler;
        }
    }

    private sealed class PageSchemeHandlerFactory : CefSchemeHandlerFactory
    {
        protected override CefResourceHandler Create(CefBrowser browser, CefFrame frame, string schemeName, CefRequest request)
        {
            var handler = new DefaultResourceHandler();
            var id = Uri.TryCreate(request.Url, UriKind.Absolute, out var uri) ? uri.AbsolutePath.TrimStart('/') : "";
            if (InMemoryPages.TryGetValue(id, out var html))
            {
                handler.Response = new MemoryStream(Encoding.UTF8.GetBytes(html));
                handler.MimeType = "text/html; charset=utf-8";
                handler.Status = 200;
                handler.StatusText = "OK";
                handler.Headers["Cache-Control"] = "no-store";
            }
            else
            {
                handler.Response = new MemoryStream(Encoding.UTF8.GetBytes("<!doctype html><html><body></body></html>"));
                handler.MimeType = "text/html; charset=utf-8";
                handler.Status = 404;
                handler.StatusText = "Not Found";
            }
            return handler;
        }
    }
}
