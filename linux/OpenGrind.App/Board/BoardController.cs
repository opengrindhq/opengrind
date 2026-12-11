using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using Xilium.CefGlue.Avalonia;

namespace OpenGrind.App;

/// Owns the Excalidraw whiteboard's CEF OSR browser for one session (`shared/web/board`, the single copy shared with
/// macOS and Windows): creates the browser lazily on `EnsureStarted()`, injects the document-start init script via
/// `/__opengrind_init.js?og=<token>`, and uses `window.webkit.messageHandlers.opengrindReply` to await JS Promises.
public sealed class BoardController
{
    public abstract record Event
    {
        private Event() { }
        public sealed record Snapshot(BoardSnapshot Picture, string Scene) : Event;
        public sealed record Activity : Event;
    }

    public Grid? WebView { get; private set; }
    public event Action<Grid>? WebViewMade;

    public bool IsReady { get; private set; }
    public string? LoadProblem { get; private set; }
    public Action<Event>? OnEvent { get; set; }
    public event Action? ReadyChanged;
    public string? LatestScene { get; private set; }
    public int ElementCount { get; private set; }
    public BoardSnapshot? LastSnapshot { get; private set; }
    public bool HasDrawn { get; private set; }

    public BoardConfiguration Configuration { get; }

    private readonly List<Func<Task>> pending = [];
    private readonly Dictionary<string, TaskCompletionSource<JsonElement?>> waiting = [];
    private readonly string initToken = $"bd-{Guid.NewGuid():N}";
    private readonly object gate = new();
    private Task engineChain = Task.CompletedTask;
    private int engineCalls;
    private int replies;
    private AvaloniaCefBrowser? browser;
    private ColorThemeObserver? themeObserver;
    private bool started;
    private bool counted;
    private bool tornDown;
    private bool appIsDark;

    public const string Host = "board.opengrind.invalid";
    public static string Origin => $"https://{Host}/";
    public const string AccessibilityIdentifier = "opengrind.board";
    public static string PageFolder => Path.Combine(AppContext.BaseDirectory, "Resources", "Board");

    private const int JoinLooks = 40;
    private static readonly TimeSpan JoinLook = TimeSpan.FromMilliseconds(25);
    private const int LoadLooks = 80;
    private static readonly TimeSpan LoadLook = TimeSpan.FromMilliseconds(50);

    private const string KeysScript = """
        window.addEventListener("keydown", (event) => {
          const { ctrlKey, metaKey, altKey, shiftKey, code } = event;
          if (altKey || metaKey || !ctrlKey) return;
          const ours = code === "Tab" || (!shiftKey && (code === "Digit1" || code === "Digit2" || code === "Backslash" || code === "BracketLeft"))
            || (shiftKey && (code === "BracketLeft" || code === "BracketRight"));
          if (ours) event.stopImmediatePropagation();
        }, { capture: true });
        """;

    public BoardController(BoardConfiguration configuration)
    {
        Configuration = configuration;
        appIsDark = configuration.AppIsDark;
        if (configuration.Scene is { } scene) LatestScene = scene;
        Palette.Changed += Restyle;
        themeObserver = new ColorThemeObserver(SetAccent);
    }

    public static string BuildInitScript(BoardConfiguration configuration)
    {
        var sb = new StringBuilder();
        sb.AppendLine(WebPage.Shim);
        sb.AppendLine(configuration.UserScriptSource);
        sb.AppendLine(KeysScript);
        if (ScrollBars.WebScript is { Length: > 0 } scrollbars) sb.AppendLine(scrollbars);
        return sb.ToString();
    }

    public void EnsureStarted()
    {
        lock (gate)
        {
            if (started || tornDown) return;
            started = true;
        }
        if (Dispatcher.UIThread.CheckAccess()) Begin();
        else Dispatcher.UIThread.Post(Begin);
    }

    private void Begin()
    {
        if (tornDown) return;
        var host = new Grid { Background = Palette.Panel };
        WebView = host;
        WebViewMade?.Invoke(host);

        if (!WebPage.UseEmbeddedBrowser) return;

        if (!File.Exists(Path.Combine(PageFolder, "index.html")))
        {
            Fail("The whiteboard's files are missing from the app.");
            Log.Error("Board bundle missing: Resources/Board/index.html not found");
            return;
        }
        if (!WebPage.EnsureInitialized())
        {
            Fail("The whiteboard couldn't start: Chromium runtime isn't available.");
            return;
        }

        WebPage.Loading += 1;
        counted = true;
        WebPage.RegisterInitScript(initToken, BuildInitScript(Configuration));

        try
        {
            var made = new AvaloniaCefBrowser();
            if (!WebPage.Prepare(
                    made,
                    "Whiteboard",
                    HandleBridgeMessage,
                    origin: Origin,
                    editor: false,
                    onRenderProcessTerminated: () =>
                    {
                        Log.Error("Board page's web process ended");
                        IsReady = false;
                        Fail("The whiteboard stopped. Leave the room and open it again.");
                    }))
            {
                Fail("The whiteboard couldn't start.");
                return;
            }
            if (tornDown)
            {
                try { made.Dispose(); } catch { }
                return;
            }
            browser = made;
            host.Children.Add(made);
            made.LoadEnd += (_, e) =>
            {
                if (!e.Frame.IsMain || tornDown) return;
                Dispatcher.UIThread.Post(async () =>
                {
                    await Task.Delay(TimeSpan.FromSeconds(8));
                    if (IsReady || tornDown || browser is null) return;
                    string state;
                    try
                    {
                        state = await browser.EvaluateJavaScript<string>(
                            "document.readyState + ', ' + typeof window.opengrind + ', ' + typeof window.webkit + ', ' + document.scripts.length",
                            timeout: TimeSpan.FromSeconds(2)) ?? "null";
                    }
                    catch (Exception error) { state = error.Message; }
                    Log.Error($"Board page loaded but not ready: {state}");
                });
            };
            made.Address = $"{Origin}index.html?og={Uri.EscapeDataString(initToken)}";
        }
        catch (Exception e)
        {
            Log.Error($"Board CEF creation failed: {e.Message}");
            Fail("The whiteboard couldn't start.");
        }
    }

    private void Fail(string problem)
    {
        LoadProblem = problem;
        Done();
        FinishWaiting();
        ReadyChanged?.Invoke();
    }

    private void Done()
    {
        if (!counted) return;
        counted = false;
        WebPage.Loading -= 1;
    }

    private void FinishWaiting()
    {
        List<TaskCompletionSource<JsonElement?>> all;
        lock (waiting)
        {
            all = [.. waiting.Values];
            waiting.Clear();
        }
        foreach (var each in all) each.TrySetResult(null);
    }

    /// Registers a pending promise reply slot (internal for unit tests and `Await`).
    internal Task<JsonElement?> RegisterPendingReply(string id)
    {
        var done = new TaskCompletionSource<JsonElement?>(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (waiting) waiting[id] = done;
        return done.Task;
    }

    // Messages from the page

    public void Handle(BoardMessage message)
    {
        switch (message)
        {
            case BoardMessage.Ready:
                IsReady = true;
                Log.Notice("Board ready");
                var calls = pending.ToList();
                pending.Clear();
                _ = RunInOrder(calls);
                ReadyChanged?.Invoke();
                break;
            case BoardMessage.Change change:
                LatestScene = change.Scene;
                ElementCount = change.ElementCount;
                HasDrawn = true;
                break;
            case BoardMessage.Snapshot snapshot:
                LastSnapshot = snapshot.Picture;
                ElementCount = snapshot.Picture.ElementCount;
                HasDrawn = true;
                OnEvent?.Invoke(new Event.Snapshot(snapshot.Picture, LatestScene ?? ""));
                break;
            case BoardMessage.Activity:
                HasDrawn = true;
                OnEvent?.Invoke(new Event.Activity());
                break;
            case BoardMessage.Error error:
                Log.Error($"Board page error: {error.Message} ({error.Source ?? "?"}:{error.Line?.ToString() ?? "?"})");
                break;
            case BoardMessage.Board:
                break;
        }
    }

    internal void HandleBridgeMessage(string name, JsonElement body)
    {
        if (name == "opengrindReply")
        {
            if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("id", out var idValue) || idValue.GetString() is not { } id) return;
            TaskCompletionSource<JsonElement?>? done;
            lock (waiting) waiting.Remove(id, out done);
            if (done is null) return;
            if (body.TryGetProperty("error", out var error)) Log.Error($"Board call failed: {error.GetString()}");
            done.TrySetResult(body.TryGetProperty("value", out var value) && value.ValueKind != JsonValueKind.Null ? value.Clone() : null);
            return;
        }
        if (name != "opengrind") return;
        if (BoardMessage.Of(body) is not { } message)
        {
            var text = body.ValueKind == JsonValueKind.Undefined ? "" : body.GetRawText();
            Log.Error($"Board: unrecognised message {text[..Math.Min(200, text.Length)]}");
            return;
        }
        Handle(message);
    }

    private async Task RunInOrder(List<Func<Task>> calls)
    {
        Done();
        foreach (var call in calls) await call();
    }

    // Calls into the page

    private static string JsString(string text) => JsonValue.Create(text)!.ToJsonString();

    private Task<T> OnWindowThread<T>(Func<Task<T>> work)
    {
        if (Dispatcher.UIThread.CheckAccess()) return work();
        return Dispatcher.UIThread.InvokeAsync(work);
    }

    private Task<JsonElement?> Evaluate(string script, string what) => OnWindowThread(async () =>
    {
        if (!IsReady || tornDown || browser is null) return (JsonElement?)null;
        try
        {
            var wrapped = $"JSON.stringify((() => {{ const __r = ({script}); return __r === undefined ? null : __r; }})())";
            var json = await browser.EvaluateJavaScript<string>(wrapped, timeout: TimeSpan.FromSeconds(4));
            if (string.IsNullOrEmpty(json)) return null;
            using var document = JsonDocument.Parse(json);
            return document.RootElement.ValueKind == JsonValueKind.Null ? null : document.RootElement.Clone();
        }
        catch (Exception e)
        {
            Log.Error($"Board {what} failed: {e.Message}");
            return null;
        }
    });

    /// Awaits a JS Promise by posting the settled result back through `window.webkit.messageHandlers.opengrindReply`.
    private Task<JsonElement?> Await(string expression, string what) => OnWindowThread(async () =>
    {
        if (!IsReady || tornDown || browser is null) return (JsonElement?)null;
        string id;
        Task<JsonElement?> replyTask;
        lock (waiting)
        {
            id = $"r{++replies}";
            var tcs = new TaskCompletionSource<JsonElement?>(TaskCreationOptions.RunContinuationsAsynchronously);
            waiting[id] = tcs;
            replyTask = tcs.Task;
        }
        var script = $$"""
            (async () => {
              const post = (body) => window.webkit.messageHandlers.opengrindReply.postMessage(body);
              try { const value = await ({{expression}}); post({ id: {{WebPage.JsString(id)}}, value: value === undefined ? null : value }); }
              catch (e) { post({ id: {{WebPage.JsString(id)}}, error: String(e) }); }
            })();
            """;
        try
        {
            browser.ExecuteJavaScript(script);
        }
        catch (Exception e)
        {
            Log.Error($"Board {what} failed: {e.Message}");
            lock (waiting) waiting.Remove(id);
            return null;
        }
        return await replyTask;
    });

    public async Task<string?> CurrentScene()
    {
        if (!IsReady) return LatestScene;
        if (await Evaluate("window.opengrind.getScene()", "getScene") is { ValueKind: JsonValueKind.String } scene)
        {
            LatestScene = scene.GetString();
            return LatestScene;
        }
        return LatestScene;
    }

    public async Task<BoardSnapshot?> CurrentSnapshot()
    {
        if (WebPage.UseEmbeddedBrowser && !started && LatestScene is not null && File.Exists(Path.Combine(PageFolder, "index.html")))
        {
            EnsureStarted();
            for (var waited = 0; !IsReady && !tornDown && waited < LoadLooks; waited++) await Task.Delay(LoadLook);
        }
        if (!IsReady) return LastSnapshot;
        var answer = await Await("(async () => { const s = await window.opengrind.snapshotNow(); return { type: 'snapshot', ...s }; })()", "snapshotNow");
        if (answer is { } value && BoardMessage.Of(value) is BoardMessage.Snapshot snapshot) return snapshot.Picture;
        return LastSnapshot;
    }

    public Task<BoardResponse?> EngineCall(BoardRequest.OpType op, bool startsPage = true)
    {
        if (startsPage) EnsureStarted();
        Task<BoardResponse?> task;
        lock (gate)
        {
            engineCalls += 1;
            var request = new BoardRequest($"c{engineCalls}", op);
            var previous = engineChain;
            task = Chained(previous, request);
            engineChain = task;
        }
        return task;
    }

    private async Task<BoardResponse?> Chained(Task previous, BoardRequest request)
    {
        try { await previous; } catch { }
        if (tornDown) return null;
        await WhenReady();
        if (tornDown) return null;
        return await Send(request);
    }

    public Task<BoardResponse?> OpenEngine(BoardRoom room, BoardData board, bool startsPage = true) =>
        EngineCall(BoardRequest.OpenOp(room, board), startsPage);

    private async Task<BoardResponse?> Send(BoardRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, CoreJson.Default.BoardRequest);
            var answer = await Await($"window.opengrind.board.call({json})", $"board call {request.Id}");
            if (answer is not { } result) return null;
            var response = JsonSerializer.Deserialize(result.GetRawText(), CoreJson.Default.BoardResponse);
            if (response?.Error is { } error) Log.Error($"Board engine refused {request.Id}: {RawEnum.Of(error.Code)}: {error.Hint}");
            return response;
        }
        catch (Exception e)
        {
            Log.Error($"Board engine call {request.Id} failed: {e.Message}");
            return null;
        }
    }

    private Task WhenReady()
    {
        if (IsReady || tornDown) return Task.CompletedTask;
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        pending.Add(() =>
        {
            done.TrySetResult();
            return Task.CompletedTask;
        });
        return done.Task;
    }

    public void Load(string scene)
    {
        LatestScene = scene;
        Call($"window.opengrind.load({JsString(scene)})");
    }

    public void Adopt(string scene)
    {
        Load(scene);
        HasDrawn = true;
    }

    public void Apply(bool appIsDark)
    {
        this.appIsDark = appIsDark;
        Call($"window.opengrind.setTheme({JsString(appIsDark ? "dark" : "light")})");
    }

    public void SetAccent(ColorTheme theme) => Call($"window.opengrind.setAccent({theme.BoardAccent().ToJsonString()})");

    public void SetBottomInset(double inset) =>
        Call($"window.opengrind.setBottomInset({inset.ToString(CultureInfo.InvariantCulture)})");

    public void Focus()
    {
        if (browser is not null) browser.Focus();
        else WebView?.Focus();
        Call("window.opengrind.focus()");
    }

    public async Task FocusWhenReady()
    {
        await WhenReady();
        var waited = 0;
        while ((WebView is null || !WebView.IsAttachedToVisualTree()) && waited < JoinLooks && !tornDown)
        {
            await Task.Delay(JoinLook);
            waited++;
        }
        if (tornDown || WebView is null || !WebView.IsAttachedToVisualTree() || !WebView.IsVisible) return;
        Focus();
    }

    public void Zoom(BoardZoom zoom) => Call(zoom.Script(commandKey: false));

    public void ZoomKey(BoardZoom zoom)
    {
        if (browser is { IsFocused: true } || WebView is { IsFocused: true }) return;
        Zoom(zoom);
    }

    public async Task<string> PageState()
    {
        if (!IsReady) return "not ready";
        var script = "(document.documentElement.dataset.theme || '?') + ', ' + getComputedStyle(document.body).backgroundColor + ', ' + window.opengrind.getElementCount() + ' elements'";
        return await Evaluate(script, "pageState") is { ValueKind: JsonValueKind.String } text ? text.GetString() ?? "unknown" : "unknown";
    }

    private void Call(string script)
    {
        if (tornDown) return;
        if (!IsReady)
        {
            pending.Add(() =>
            {
                if (browser is not null && !tornDown)
                    try { browser.ExecuteJavaScript(script); } catch (Exception e) { Log.Error($"Board call failed: {e.Message}"); }
                return Task.CompletedTask;
            });
            return;
        }
        if (browser is not null)
        {
            try { browser.ExecuteJavaScript(script); }
            catch (Exception e) { Log.Error($"Board call failed: {e.Message}"); }
        }
    }

    private void Restyle() => Apply(Palette.IsDark);

    public void TearDown()
    {
        if (tornDown) return;
        tornDown = true;
        OnEvent = null;
        var calls = pending.ToList();
        pending.Clear();
        foreach (var call in calls) _ = call();
        Palette.Changed -= Restyle;
        themeObserver?.Stop();
        WebPage.UnregisterInitScript(initToken);
        Done();
        FinishWaiting();
        if (browser is { } old)
        {
            browser = null;
            WebView?.Children.Remove(old);
            try { old.Dispose(); } catch { }
        }
    }
}

public enum BoardZoom { ZoomIn, ZoomOut, Reset }

public static class BoardZoomKeys
{
    public static (string Key, string Code) Key(this BoardZoom zoom) => zoom switch
    {
        BoardZoom.ZoomIn => ("=", "Equal"),
        BoardZoom.ZoomOut => ("-", "Minus"),
        _ => ("0", "Digit0"),
    };

    private const string Target = "((document.activeElement && document.activeElement !== document.body) ? document.activeElement : document.querySelector('.excalidraw'))";

    public static string Script(this BoardZoom zoom, bool commandKey)
    {
        var (key, code) = zoom.Key();
        var held = commandKey ? "metaKey: true" : "ctrlKey: true";
        return $"{Target}.dispatchEvent(new KeyboardEvent('keydown', {{key: '{key}', code: '{code}', {held}, bubbles: true, cancelable: true}}))";
    }
}

/// Holds the board controller's web view container on screen without reloading across pane/layout switches.
public sealed class BoardWebView : Grid
{
    private readonly BoardController controller;
    private readonly bool showsProblem;
    private string? saveProblem;
    private Control? shown;
    private TextBlock? words;

    public BoardWebView(BoardController controller, bool showsProblem = true)
    {
        this.controller = controller;
        this.showsProblem = showsProblem;
        if (controller.WebView is { } web) Hold(web);
        AttachedToVisualTree += (_, _) =>
        {
            controller.WebViewMade -= Hold;
            controller.WebViewMade += Hold;
            if (controller.WebView is { } made) Hold(made);
            if (showsProblem)
            {
                controller.ReadyChanged -= Warn;
                controller.ReadyChanged += Warn;
                Warn();
            }
        };
        DetachedFromVisualTree += (_, _) =>
        {
            controller.WebViewMade -= Hold;
            controller.ReadyChanged -= Warn;
        };
        if (showsProblem) Warn();
    }

    private void Hold(Grid web)
    {
        if (web.Parent is Panel old && !ReferenceEquals(old, this)) old.Children.Remove(web);
        else if (web.Parent is Decorator border) border.Child = null;
        if (!Children.Contains(web)) Children.Insert(0, web);
    }

    public string? SaveProblem
    {
        get => saveProblem;
        set
        {
            if (saveProblem == value) return;
            saveProblem = value;
            Warn();
        }
    }

    private void Warn()
    {
        var problem = (showsProblem ? controller.LoadProblem : null) ?? saveProblem;
        if (problem is null)
        {
            if (shown is not null) Children.Remove(shown);
            shown = null;
            words = null;
            return;
        }
        if (shown is not null)
        {
            words!.Text = problem;
            return;
        }
        var glyph = Ui.Image("exclamationmark.triangle.fill", 12, Palette.Negative);
        words = Ui.Text(problem, 12, Palette.Negative);
        var row = Ui.Row(6, glyph, words);
        row.HorizontalAlignment = HorizontalAlignment.Right;
        row.VerticalAlignment = VerticalAlignment.Top;
        row.Margin = new Thickness(12);
        shown = row;
        Children.Add(row);
    }
}
