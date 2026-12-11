using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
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
    private static readonly ConcurrentDictionary<string, string> InitScripts = new();

    /// Where CEF keeps its browser process's private cache: `<DataRoot>/CEF`. Set once at launch.
    public static string DataRoot { get; set; } = OpenGrind.Runner.DataHome.Root;

    /// Extra switches for the CEF browser process, set at launch before the first page (`OPENGRIND_WEBVIEW_ARGS`).
    public static string BrowserArguments { get; set; } = "";

    /// Disabled automatically in unit-test processes so `Avalonia.Headless` tests never spawn Chromium subprocesses.
    public static bool UseEmbeddedBrowser { get; set; } = !LaunchOptions.IsTestProcess;

    /// Pages on screen that haven't drawn yet: the tour waits for zero before snapping a picture.
    public static int Loading { get; set; }

    /// Whether CEF has been configured and is ready to construct embedded web views in this process.
    public static bool IsReady => initialized;

    /// `window.webkit.messageHandlers.<name>.postMessage(body)` bridged to CEF's registered native object (`__ogBridge`),
    /// queuing early messages (such as `{ type: 'ready' }` at document boot) until `__ogBridge` finishes binding.
    public const string Shim = """
        (() => {
          if (window.webkit && window.webkit.messageHandlers) { return; }
          const pending = [];
          let checking = false;
          const flush = () => {
            if (!(window.__ogBridge && typeof window.__ogBridge.postMessage === 'function')) { return false; }
            while (pending.length) {
              const pair = pending.shift();
              window.__ogBridge.postMessage(pair[0], pair[1]);
            }
            return true;
          };
          const scheduleFlush = () => {
            if (checking) { return; }
            checking = true;
            const retry = () => {
              if (flush()) { checking = false; return; }
              if (window.cefglue && typeof window.cefglue.checkObjectBound === 'function') {
                window.cefglue.checkObjectBound('__ogBridge')
                  .then(() => { checking = false; flush(); })
                  .catch(() => { checking = false; });
                return;
              }
              setTimeout(retry, 15);
            };
            retry();
          };
          const post = (name) => ({
            postMessage: (body) => {
              const key = String(name);
              const payload = JSON.stringify(body === undefined ? null : body);
              if (!flush()) {
                pending.push([key, payload]);
                scheduleFlush();
                return;
              }
              window.__ogBridge.postMessage(key, payload);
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

    /// Parses `--flag` / `--key=value` switches and always prepends `--disable-lcd-text`, `--disable-dev-shm-usage`,
    /// `--disable-gpu`, and `--disable-gpu-compositing` so CEF OSR paints frames reliably on X11, Wayland, Crostini, and VMs.
    /// When `DISPLAY` is set (X11 / XWayland / Crostini), also defaults to `--ozone-platform=x11` unless overridden.
    public static KeyValuePair<string, string>[] BuildCommandLineFlags(string? extraArguments)
    {
        var list = new List<KeyValuePair<string, string>>
        {
            new("disable-lcd-text", ""),
            new("disable-dev-shm-usage", ""),
            new("disable-gpu", ""),
            new("disable-gpu-compositing", ""),
        };
        var hasOzone = false;
        if (!string.IsNullOrWhiteSpace(extraArguments))
        {
            foreach (var raw in extraArguments.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var trimmed = raw.StartsWith("--", StringComparison.Ordinal) ? raw[2..] : raw;
                if (trimmed.Length == 0) continue;
                var eq = trimmed.IndexOf('=');
                var key = eq < 0 ? trimmed : trimmed[..eq];
                var val = eq < 0 ? "" : trimmed[(eq + 1)..];
                if (key.Equals("disable-lcd-text", StringComparison.OrdinalIgnoreCase)
                    || key.Equals("disable-dev-shm-usage", StringComparison.OrdinalIgnoreCase)
                    || key.Equals("disable-gpu", StringComparison.OrdinalIgnoreCase)
                    || key.Equals("disable-gpu-compositing", StringComparison.OrdinalIgnoreCase)) continue;
                if (key.Equals("ozone-platform", StringComparison.OrdinalIgnoreCase)) hasOzone = true;
                list.Add(new KeyValuePair<string, string>(key, val));
            }
        }
        if (!hasOzone && !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DISPLAY")))
            list.Add(new("ozone-platform", "x11"));
        return [.. list];
    }

    /// True when the native CEF runtime (`libcef.so`) is present beside the application binary.
    public static bool HasNativeRuntime() =>
        File.Exists(Path.Combine(AppContext.BaseDirectory, "libcef.so"));

    /// Configures CEF OSR once per process. Returns false in headless tests or when `libcef.so` is absent.
    /// Note: `CefRuntimeLoader.Initialize` registers delayed initialization that completes on the first `new AvaloniaCefBrowser()`.
    public static bool EnsureInitialized()
    {
        if (!UseEmbeddedBrowser) return false;
        lock (InitLock)
        {
            if (initAttempted) return initialized;
            initAttempted = true;
            try
            {
                if (!HasNativeRuntime())
                {
                    Log.Error("CEF initialization skipped: libcef.so not found beside the application.");
                    initialized = false;
                    return false;
                }
                var cacheRoot = Path.Combine(DataRoot, "CEF");
                Directory.CreateDirectory(cacheRoot);
                var baseHasIcu = File.Exists(Path.Combine(AppContext.BaseDirectory, "icudtl.dat"));
                var resourcesDir = Path.Combine(AppContext.BaseDirectory, "Resources");
                var cefResourcesDir = baseHasIcu ? AppContext.BaseDirectory
                    : File.Exists(Path.Combine(resourcesDir, "icudtl.dat")) ? resourcesDir : AppContext.BaseDirectory;
                var cefLocalesDir = Path.Combine(cefResourcesDir, "locales");
                var settings = new CefSettings
                {
                    RootCachePath = cacheRoot,
                    WindowlessRenderingEnabled = true,
                    NoSandbox = true,
                    BrowserSubprocessPath = Xilium.CefGlue.BrowserProcess.CefSubProcess.GetSubProcessPath(),
                    ResourcesDirPath = cefResourcesDir,
                    LocalesDirPath = cefLocalesDir,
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
                initialized = true;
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

    /// Registers a document-start init script for `editor.opengrind.invalid` or `board.opengrind.invalid` (served via
    /// same-origin `/__opengrind_init.js?og=<token>` so it runs before `editor.js`/`board.js` under `script-src 'self'`).
    public static string RegisterInitScript(string token, string script)
    {
        InitScripts[token] = script;
        return token;
    }

    /// Removes a previously registered document-start init script.
    public static void UnregisterInitScript(string token) => InitScripts.TryRemove(token, out _);

    /// Injects `<script src="/__opengrind_init.js?og=<token>"></script>` before the first `<script ` tag in `html`.
    public static string InjectInitScriptTag(string html, string token)
    {
        var tag = $"<script src=\"/__opengrind_init.js?og={Uri.EscapeDataString(token)}\"></script>\n";
        var scriptIndex = html.IndexOf("<script", StringComparison.OrdinalIgnoreCase);
        if (scriptIndex >= 0) return html.Insert(scriptIndex, tag);
        var headClose = html.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
        if (headClose >= 0) return html.Insert(headClose, tag);
        return tag + html;
    }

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
        Action? onRenderProcessTerminated = null,
        Func<bool>? offersSymbols = null,
        Action? onGoToDefinition = null,
        Action? onFindUsages = null)
    {
        AutomationProperties.SetName(view, accessibleName);
        if (!EnsureInitialized()) return false;

        view.Focusable = true;
        view.AddHandler(InputElement.PointerPressedEvent, (_, _) => view.Focus(), RoutingStrategies.Tunnel, handledEventsToo: true);
        view.Opacity = 0;
        var loaded = false;
        var revealed = false;
        var revealTimer = new DispatcherTimer { Interval = DrawnAtMost };
        void RevealNow()
        {
            revealed = true;
            revealTimer.Stop();
            view.Opacity = 1;
        }
        void TryReveal()
        {
            if (revealed || !loaded || !view.IsAttachedToVisualTree()) return;
            if (view.Opacity < 1) revealTimer.Start();
            try
            {
                view.ExecuteJavaScript(Shim);
                view.ExecuteJavaScript(DrawnScript);
            }
            catch (Exception ex)
            {
                Log.Error($"WebPage load script failed: {ex.Message}");
                RevealNow();
            }
        }
        revealTimer.Tick += (_, _) => RevealNow();
        view.AttachedToVisualTree += (_, _) => TryReveal();
        view.DetachedFromVisualTree += (_, _) => revealTimer.Stop();

        var bridge = new MessageBridge((name, bodyJson) =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (name == DrawnMessage)
                {
                    RevealNow();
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
        view.RequestHandler = new ContainedRequestHandler(origin, onRenderProcessTerminated is null
            ? null
            : () => Dispatcher.UIThread.Post(onRenderProcessTerminated));
        view.LifeSpanHandler = new ExternalPopupLifeSpanHandler();
        view.ContextMenuHandler = new TrimmedContextMenuHandler(editor, offersSymbols, onGoToDefinition, onFindUsages);

        view.LoadEnd += (_, e) =>
        {
            if (!e.Frame.IsMain) return;
            Dispatcher.UIThread.Post(() =>
            {
                loaded = true;
                TryReveal();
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
    /// and sets the document background to the target appearance's panel tone so greyscale antialiasing blends seamlessly.
    public static string ForScheme(string html, bool dark)
    {
        var panelHex = dark ? "#131419" : "#FFFFFF";
        return html
            .Replace("@media (prefers-color-scheme: dark)", dark ? "@media all" : "@media not all")
            .Replace("<meta name=\"color-scheme\" content=\"light dark\">", $"<meta name=\"color-scheme\" content=\"{(dark ? "dark" : "light")}\">")
            .Replace(WebFonts.Ui, "\"Inter\", system-ui, sans-serif")
            .Replace("font-src 'none'", MonoFace(dark).Length > 0 ? "font-src data:" : "font-src 'none'")
            .Replace("</head>", $"<style>{MonoFace(dark)}html {{ background: {panelHex}; }}</style></head>");
    }

    private static readonly string LightFace = LoadMonoFace(400, 600);
    private static readonly string DarkFace = LoadMonoFace(340, 540);
    private static string MonoFace(bool dark) => dark ? DarkFace : LightFace;

    private static readonly string LightEditorMonoFace = BuildEditorMonoFaceScript(400, 600);
    private static readonly string DarkEditorMonoFace = BuildEditorMonoFaceScript(340, 540);

    /// Returns a CSP-safe JS snippet installing Cascadia Mono via `FontFace(ArrayBuffer)` for CodeMirror on
    /// `editor.opengrind.invalid` (matching Windows' `EditorController.MonoFace`, bypassing `font-src 'none'`).
    public static string EditorMonoFaceScript(bool dark = false) => dark ? DarkEditorMonoFace : LightEditorMonoFace;

    private static string BuildEditorMonoFaceScript(int regular, int semibold)
    {
        try
        {
            var entries = new List<string>();
            foreach (var (weight, range) in new[] { (regular, "100 500"), (semibold, "550 900") })
            {
                var path = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts", $"CascadiaMono-Page-{weight}.woff2");
                if (!File.Exists(path)) continue;
                var b64 = Convert.ToBase64String(File.ReadAllBytes(path));
                entries.Add($"[{weight}, \"{range}\", \"{b64}\"]");
            }
            if (entries.Count == 0) return "";
            return $$"""
                (() => {
                  for (const [w, range, data] of [{{string.Join(", ", entries)}}]) {
                    try {
                      const text = atob(data);
                      const bytes = new Uint8Array(text.length);
                      for (let i = 0; i < text.length; i++) bytes[i] = text.charCodeAt(i);
                      const face = new FontFace("Cascadia Mono", bytes.buffer, { weight: range, style: "normal" });
                      document.fonts.add(face);
                      face.load().catch(() => {});
                    } catch {}
                  }
                  const apply = () => {
                    let rule = document.getElementById("og-mono-face");
                    if (!rule) {
                      rule = document.createElement("style");
                      rule.id = "og-mono-face";
                      (document.head || document.documentElement).appendChild(rule);
                    }
                    rule.textContent = '.cm-scroller, .cm-content, .cm-vim-panel, .cm-vim-panel input { font-family: "Cascadia Mono", ui-monospace, monospace !important; }';
                  };
                  if (document.head) apply(); else document.addEventListener("DOMContentLoaded", apply, { once: true });
                })();
                """;
        }
        catch { return ""; }
    }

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

    /// Extracts the `og` query parameter value from a URI query string, if present.
    public static string? QueryToken(string? query)
    {
        if (string.IsNullOrEmpty(query)) return null;
        foreach (var part in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var eq = part.IndexOf('=');
            if (eq > 0 && part[..eq].Equals("og", StringComparison.Ordinal))
                return Uri.UnescapeDataString(part[(eq + 1)..]);
        }
        return null;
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

    /// Extracts clean readable text from an HTML page for non-CEF fallback views (headless tests / offline tours),
    /// removing `<style>`, `<script>`, and `<head>` blocks so raw CSS never leaks onto the screen.
    public static string ExtractFallbackText(string html)
    {
        if (string.IsNullOrEmpty(html)) return "";
        var s = System.Text.RegularExpressions.Regex.Replace(html, @"<(head|style|script)\b[^>]*>[\s\S]*?</\1>", " ", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        s = System.Text.RegularExpressions.Regex.Replace(s, @"</(p|div|li|h[1-6]|tr|section|article|blockquote)>|<br\s*/?>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        s = System.Text.RegularExpressions.Regex.Replace(s, @"<[^>]+>", " ");
        s = System.Net.WebUtility.HtmlDecode(s);
        var lines = s.Split('\n').Select(line => System.Text.RegularExpressions.Regex.Replace(line, @"[ \t\r]+", " ").Trim()).Where(line => line.Length > 0);
        return string.Join("\n\n", lines);
    }

    /// Bare MIME type without parameters: CEF's `CefResponse.SetMimeType` rejects `; charset=utf-8` and falls back to `text/plain`.
    public static string MimeTypeFor(string pathOrExtension) => Path.GetExtension(pathOrExtension).ToLowerInvariant() switch
    {
        ".html" or ".htm" => "text/html",
        ".js" or ".mjs" => "application/javascript",
        ".css" => "text/css",
        ".json" => "application/json",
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

    private sealed class TrimmedContextMenuHandler(
        bool editor,
        Func<bool>? offersSymbols,
        Action? onGoToDefinition,
        Action? onFindUsages) : ContextMenuHandler
    {
        private const int GoToDefinitionId = (int)CefMenuId.UserFirst + 1;
        private const int FindUsagesId = (int)CefMenuId.UserFirst + 2;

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

            if (editor && offersSymbols?.Invoke() == true)
            {
                if (model.Count > 0) model.InsertSeparatorAt(0);
                model.InsertItemAt(0, FindUsagesId, "Find usages");
                model.InsertItemAt(0, GoToDefinitionId, "Go to definition");
            }
        }

        protected override bool OnContextMenuCommand(CefBrowser browser, CefFrame frame, CefContextMenuParams state, int commandId, CefEventFlags eventFlags)
        {
            if (commandId == GoToDefinitionId && onGoToDefinition is not null)
            {
                Dispatcher.UIThread.Post(onGoToDefinition);
                return true;
            }
            if (commandId == FindUsagesId && onFindUsages is not null)
            {
                Dispatcher.UIThread.Post(onFindUsages);
                return true;
            }
            return base.OnContextMenuCommand(browser, frame, state, commandId, eventFlags);
        }
    }

    private sealed class DirectorySchemeHandlerFactory(string rootDirectory) : CefSchemeHandlerFactory
    {
        protected override CefResourceHandler Create(CefBrowser browser, CefFrame frame, string schemeName, CefRequest request)
        {
            var handler = new DefaultResourceHandler();
            if (Uri.TryCreate(request.Url, UriKind.Absolute, out var uri))
            {
                var token = QueryToken(uri.Query);
                if (uri.AbsolutePath.Equals("/__opengrind_init.js", StringComparison.Ordinal)
                    && token is not null
                    && InitScripts.TryGetValue(token, out var script))
                {
                    handler.Response = new MemoryStream(Encoding.UTF8.GetBytes(script));
                    handler.MimeType = "application/javascript";
                    handler.Status = 200;
                    handler.StatusText = "OK";
                    handler.Headers["Cache-Control"] = "no-store";
                    return handler;
                }
                if (ResolveAssetFile(rootDirectory, uri.AbsolutePath) is { } file)
                {
                    var mime = MimeTypeFor(file);
                    byte[] bytes;
                    if (token is not null && file.EndsWith(".html", StringComparison.OrdinalIgnoreCase) && InitScripts.ContainsKey(token))
                    {
                        var html = InjectInitScriptTag(File.ReadAllText(file, Encoding.UTF8), token);
                        bytes = Encoding.UTF8.GetBytes(html);
                        handler.Headers["Cache-Control"] = "no-store";
                    }
                    else
                    {
                        bytes = File.ReadAllBytes(file);
                    }
                    handler.Response = new MemoryStream(bytes);
                    handler.MimeType = mime;
                    handler.Status = 200;
                    handler.StatusText = "OK";
                    handler.Headers["Access-Control-Allow-Origin"] = "*";
                    return handler;
                }
            }

            handler.Response = new MemoryStream(Encoding.UTF8.GetBytes("Not found"));
            handler.MimeType = "text/plain";
            handler.Status = 404;
            handler.StatusText = "Not Found";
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
                handler.MimeType = "text/html";
                handler.Status = 200;
                handler.StatusText = "OK";
                handler.Headers["Cache-Control"] = "no-store";
            }
            else
            {
                handler.Response = new MemoryStream(Encoding.UTF8.GetBytes("<!doctype html><html><body></body></html>"));
                handler.MimeType = "text/html";
                handler.Status = 404;
                handler.StatusText = "Not Found";
            }
            return handler;
        }
    }
}
