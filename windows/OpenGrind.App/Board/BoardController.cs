using System.Text.Json;
using OpenGrind.Core;
#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
#endif

namespace OpenGrind.App;

/// Owns the whiteboard's WebView2 for one session and speaks the page's contract (docs/mac/modules/board.md): loads the bundled Excalidraw page
/// (`shared/web/board`, the copy both apps load), injects the starting state, turns posted messages into events, and calls `window.opengrind`
/// with real arguments.
///
/// One board per session, living as long as the session, not as long as a view: the panel shows, hides and moves it (tabs, stacked, side by side)
/// without ever reloading it, so the drawing, undo history and zoom survive every switch.
///
/// The web view and its page are made the first time the board is shown, or something needs the page (`EnsureStarted`); until then the controller
/// is only its state and the calls waiting for the page.
public sealed class BoardController
{
    /// What the room acts on.
    public abstract record Event
    {
        private Event() { }
        public sealed record Snapshot(BoardSnapshot Picture, string Scene) : Event;
        public sealed record Activity : Event;
    }

#if !OG_PURE
    /// Made by `EnsureStarted`: null until the page is first needed.
    public WebView2? WebView { get; private set; }
    /// The web view has just been made, on the window's thread: the host puts it in its place.
    public event Action<WebView2>? WebViewMade;
#endif
    public bool IsReady { get; private set; }
    public string? LoadProblem { get; private set; }
    public Action<Event>? OnEvent { get; set; }
    /// The page said ready, or failed to load: what the room's tour waits on.
    public event Action? ReadyChanged;
    /// The scene as the page last reported it (`change`), `.excalidraw` JSON.
    public string? LatestScene { get; private set; }
    /// Things drawn, as of the last `change` or picture.
    public int ElementCount { get; private set; }
    /// The last picture the page sent.
    public BoardSnapshot? LastSnapshot { get; private set; }
    /// Whether the candidate has drawn anything this session (a loaded scene doesn't count).
    public bool HasDrawn { get; private set; }

    public BoardConfiguration Configuration { get; }

    /// Calls made before the page said `ready`, run in order once it does.
    private readonly List<Func<Task>> pending = [];
    private bool tornDown;
    /// The appearance the page takes when it starts: the app's, as it was last told.
    private bool appIsDark;

    /// The host the page is served from: the app's own folder under a name that can't be a real site (`.invalid`).
    public const string Host = "board.opengrind.invalid";
    public static string Origin => $"https://{Host}/";

    /// Names the board's web view for the snapshot tour (`WindowSnapshot`).
    public const string AccessibilityIdentifier = "opengrind.board";

    /// `Resources/Board` beside the app: `shared/web/board`, copied there by the build.
    public static string PageFolder => System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", "Board");

#if !OG_PURE
    private ColorThemeObserver? themeObserver;
    private bool started;
#endif

    public BoardController(BoardConfiguration configuration)
    {
        Configuration = configuration;
        appIsDark = configuration.AppIsDark;
        if (configuration.Scene is { } scene) LatestScene = scene;
#if !OG_PURE
        Palette.Changed += Restyle;
        themeObserver = new ColorThemeObserver(theme => SetAccent(theme));
#endif
    }

    /// Makes the web view and loads the page, the first time the board is shown or a call needs the page (the interviewer's drawing). A room whose
    /// board is never looked at never makes one: a web view starts a browser and loads a page. Calls made before it goes wait in `pending`, so nothing
    /// written to the board meanwhile is lost. Safe from any thread; the web view is made on the window's.
    public void EnsureStarted()
    {
#if !OG_PURE
        lock (gate)
        {
            if (started || tornDown) return;
            started = true;
        }
        // On the window's thread, and after whatever called this (a layout pass) has finished.
        if (ui is null) Begin();
        else ui.TryEnqueue(Begin);
#endif
    }

    // MARK: - Messages from the page

    /// A parsed message. Public so tests can stand in for the page.
    public void Handle(BoardMessage message)
    {
        switch (message)
        {
            case BoardMessage.Ready:
                List<Func<Task>> calls;
                lock (gate)
                {
                    IsReady = true;
                    calls = TakePending();
                }
                Log.Notice("Board ready");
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
                // The page flushes its `change` just before a picture, so the scene matches it.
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
                // The engine's answer posted for a host that can't await; this one awaits `board.call`, so it is already handled.
                break;
        }
    }

    private async Task RunInOrder(List<Func<Task>> calls)
    {
        // The first frame is drawn before the tour may take its picture.
        Done();
        foreach (var call in calls) await call();
    }

    // MARK: - Calls into the page

    /// Text as a JavaScript string literal (`<` and everything outside ASCII escaped, so a scene can't close a script).
    private static string JsString(string text) => System.Text.Json.Nodes.JsonValue.Create(text)!.ToJsonString();

    /// The scene right now (never debounced); the last reported one if the page can't answer.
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

    /// A picture of the board right now, whatever the timing (practice's Finish, which may come less than 2 s after the last stroke). Null if the
    /// page can't answer.
    public async Task<BoardSnapshot?> CurrentSnapshot()
    {
#if !OG_PURE
        // A drawing the board holds but never showed (a saved one, or one handed back from help) is pictured by a page started now.
        if (!started && LatestScene is not null && File.Exists(System.IO.Path.Combine(PageFolder, "index.html")))
        {
            EnsureStarted();
            for (var waited = 0; !IsReady && !tornDown && LoadProblem is null && waited < LoadLooks; waited++) await Task.Delay(LoadLook);
        }
#endif
        if (!IsReady) return LastSnapshot;
        var answer = await Await("(async () => { const s = await window.opengrind.snapshotNow(); return { type: 'snapshot', ...s }; })()", "snapshotNow");
        if (answer is { } value && BoardMessage.Of(value) is BoardMessage.Snapshot snapshot) return snapshot.Picture;
        return LastSnapshot;
    }

    // MARK: - The new board

    /// The last call into `window.opengrind.board.call`: each call waits for the one before, so a cue never reaches the page before the open it
    /// depends on, and reports come back in the order the cues went.
    private Task engineChain = Task.CompletedTask;
    private int engineCalls;
    private readonly object gate = new();

    /// One call to the page's board engine, after every call before it, once the page is ready. Null when the page can't answer (logged); a
    /// response with ok false is returned as it came. A call starts the page, unless it is one the room makes whether or not anything is drawn
    /// (`startsPage` false: a reply heard): those wait, in order, for a page started by the board being shown or by a call that does.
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

    /// Opens a board session on a question's board data, in a lesson's or an interview's room, and starts the page: its interviewer will draw,
    /// and a drawing's pre-flight trial can't wait for a page still loading.
    public Task<BoardResponse?> OpenEngine(BoardRoom room, BoardData board) =>
        EngineCall(BoardRequest.OpenOp(room, board));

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

    /// Returns once the page has said `ready`, failed to load, or been torn down. Runs on the engine's chain, off the UI thread, so `pending` is
    /// read and written under `gate`, with the page's state checked inside it: a `ready` or a teardown between the check and the add would
    /// otherwise leave the call waiting for good.
    private Task WhenReady()
    {
        lock (gate)
        {
            if (IsReady || tornDown || LoadProblem is not null) return Task.CompletedTask;
            var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            pending.Add(() =>
            {
                done.TrySetResult();
                return Task.CompletedTask;
            });
            return done.Task;
        }
    }

    /// Everything waiting for the page, taken out. Under `gate`.
    private List<Func<Task>> TakePending()
    {
        var calls = pending.ToList();
        pending.Clear();
        return calls;
    }

    /// Replaces the drawing (clears undo history). Sends no picture: the loaded scene is the baseline.
    public void Load(string scene)
    {
        LatestScene = scene;
        Call($"window.opengrind.load({JsString(scene)})");
    }

    /// Takes a drawing made elsewhere as this board's own work (help's room handing a practice's board back): loaded, and counted
    /// as drawn, so it is saved with the attempt.
    public void Adopt(string scene)
    {
        Load(scene);
        HasDrawn = true;
    }

    /// Light or dark with the app, live; the canvas is the panel's colour in each.
    public void Apply(bool appIsDark)
    {
        this.appIsDark = appIsDark;
#if !OG_PURE
        if (core is not null) WebPage.Appearance(core, appIsDark);
#endif
        Call($"window.opengrind.setTheme({JsString(appIsDark ? "dark" : "light")})");
    }

    /// The colour theme's accent, live (`mac/board/src/accent.js`): the board's chrome, the pen-tip dot, the ink of new drawings, and the
    /// interviewer's drawings already on the board that are in the previous theme's ink. Both appearances go.
    public void SetAccent(ColorTheme theme) => Call($"window.opengrind.setAccent({theme.BoardAccent().ToJsonString()})");

    /// Room for what floats over the board's bottom edge (the interview's dock), in points.
    public void SetBottomInset(double inset) =>
        Call($"window.opengrind.setBottomInset({inset.ToString(System.Globalization.CultureInfo.InvariantCulture)})");

    public void Focus()
    {
#if !OG_PURE
        WebView?.Focus(FocusState.Programmatic);
#endif
        Call("window.opengrind.focus()");
    }

    /// Gives the board the keyboard as a page opens: once the page is ready and the view is in a window and showing, so the pen is under the
    /// first key. A board not on screen (hidden, or in no window yet after a second) is left alone.
    public async Task FocusWhenReady()
    {
        await WhenReady();
#if !OG_PURE
        var waited = 0;
        while (WebView?.XamlRoot is null && waited < JoinLooks && !tornDown)
        {
            await Task.Delay(JoinLook);
            waited++;
        }
        if (tornDown || WebView?.XamlRoot is null || WebView.Visibility != Visibility.Visible) return;
#endif
        Focus();
    }

    /// How long `FocusWhenReady` waits for the view to join a window: 40 looks, 25 ms apart.
    private const int JoinLooks = 40;
    private static readonly TimeSpan JoinLook = TimeSpan.FromMilliseconds(25);
    /// How long `CurrentSnapshot` waits for a page it has just started: 80 looks, 50 ms apart.
    private const int LoadLooks = 80;
    private static readonly TimeSpan LoadLook = TimeSpan.FromMilliseconds(50);

    /// Zooms the board a step, as the keys do in the page itself (they are Excalidraw's own: Ctrl+plus, Ctrl+minus and Ctrl+0). The room's
    /// accelerators are what catch the keys when the board hasn't the keyboard, so this sends the page the same key.
    public void Zoom(BoardZoom zoom) => Call(zoom.Script(commandKey: false));

    /// The room's own key for it. With the board holding the keyboard the page answers the key itself, so a key that reached the room's
    /// accelerator as well must not zoom a second time. The page says whether it has the keyboard: the view's `FocusState` doesn't, as it
    /// stays focused after a click on the room's empty space, which takes the keyboard from the page.
    public void ZoomKey(BoardZoom zoom) => Call(zoom.KeyScript());

    /// The page's theme and background ("dark, rgb(19, 20, 25)") and its element count, for the snapshot tour's log.
    public async Task<string> PageState()
    {
        if (!IsReady) return "not ready";
        var script = "(document.documentElement.dataset.theme || '?') + ', ' + getComputedStyle(document.body).backgroundColor + ', ' + window.opengrind.getElementCount() + ' elements'";
        return await Evaluate(script, "pageState") is { ValueKind: JsonValueKind.String } text ? text.GetString() ?? "unknown" : "unknown";
    }

    private void Call(string script)
    {
        lock (gate)
        {
            if (!IsReady)
            {
                pending.Add(async () => await Evaluate(script, script[..Math.Min(40, script.Length)]));
                return;
            }
        }
        _ = Evaluate(script, script[..Math.Min(40, script.Length)]);
    }

    /// Unhooks the page; call when the session's room is closed. Calls still waiting for a page that never started are let go, so nothing is left
    /// suspended on it.
    public void TearDown()
    {
        List<Func<Task>> calls;
        lock (gate)
        {
            tornDown = true;
            calls = TakePending();
        }
        OnEvent = null;
        foreach (var call in calls) _ = call();
#if !OG_PURE
        Palette.Changed -= Restyle;
        themeObserver?.Stop();
        Done();
        FinishWaiting();
        try { WebView?.Close(); } catch { }
#endif
    }

#if OG_PURE
    // The page's own side needs a window: without one a call has no page to answer it.
    private Task<JsonElement?> Evaluate(string script, string what) => Task.FromResult<JsonElement?>(null);
    private Task<JsonElement?> Await(string expression, string what) => Task.FromResult<JsonElement?>(null);
    private void Done() { }
#else
    private CoreWebView2? core;
    private bool counted;
    private int replies;
    private readonly Dictionary<string, TaskCompletionSource<JsonElement?>> waiting = [];

    /// The web view, made on the window's thread, and its page started.
    private void Begin()
    {
        if (tornDown) return;
        var view = new WebView2();
        WebView = view;
        WebPage.Loading += 1;
        counted = true;
        WebViewMade?.Invoke(view);
        _ = Start(view, Configuration);
    }

    private async Task Start(WebView2 view, BoardConfiguration configuration)
    {
        if (!File.Exists(System.IO.Path.Combine(PageFolder, "index.html")))
        {
            Fail("The whiteboard's files are missing from the app.");
            Log.Error("Board bundle missing: Resources/Board/index.html not found");
            return;
        }
        core = await WebPage.Prepare(view, "Whiteboard", Received, Origin);
        if (core is null)
        {
            Fail("The whiteboard couldn't start: WebView2 isn't available.");
            return;
        }
        if (tornDown) return;
        core.SetVirtualHostNameToFolderMapping(Host, PageFolder, CoreWebView2HostResourceAccessKind.DenyCors);
        // Excalidraw has its own zoom; a pinch must reach it, not magnify the page.
        core.Settings.IsPinchZoomEnabled = false;
        // The page's `window.webkit` shim and its starting state, before its own script runs; then the app's keys, then the scroll thumbs.
        await core.AddScriptToExecuteOnDocumentCreatedAsync(WebPage.Shim + "\n" + configuration.UserScriptSource + "\n" + KeysScript);
        await ScrollBars.AddWebThumbs(core);
        WebPage.Appearance(core, appIsDark);
        core.ProcessFailed += (_, _) =>
        {
            Log.Error("Board page's web process ended");
            IsReady = false;
            Fail("The whiteboard stopped. Leave the room and open it again.");
        };
        core.NavigationCompleted += async (_, e) =>
        {
            if (e.IsSuccess)
            {
                // A page that loaded and never said ready: its script didn't run (or the web view is hidden and hasn't been let run). Said in the
                // log with what the page has.
                await Task.Delay(TimeSpan.FromSeconds(8));
                if (IsReady || tornDown || core is null) return;
                string state;
                try { state = await core.ExecuteScriptAsync("document.readyState + ', ' + typeof window.opengrind + ', ' + typeof window.webkit + ', ' + document.scripts.length"); }
                catch (Exception error) { state = error.Message; }
                Log.Error($"Board page loaded but not ready: {state}");
                return;
            }
            Log.Error($"Board page didn't load: {e.WebErrorStatus}");
            Fail("The whiteboard's page didn't load.");
        };
        // Through the control's own Source, not `core.Navigate`, as the editor does.
        view.Source = new Uri(Origin + "index.html");
    }

    private void Fail(string problem)
    {
        List<Func<Task>> calls;
        lock (gate)
        {
            LoadProblem = problem;
            calls = TakePending();
        }
        Done();
        FinishWaiting();
        // Nothing will say ready now: what waited for the page goes (an engine call gets no answer, as with no page), not left hanging.
        foreach (var call in calls) _ = call();
        ReadyChanged?.Invoke();
    }

    private void Done()
    {
        if (!counted) return;
        counted = false;
        WebPage.Loading -= 1;
    }

    /// Answers every call still waiting for the page with nothing: the page is gone.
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

    /// The app's own keys, kept from Excalidraw as the Mac's page does with its menu's (`mac/board/src/keys.js`, written for the Command key):
    /// Ctrl+1 and Ctrl+2 (code, board), Ctrl+Tab and Ctrl+Shift+Tab, Ctrl+\ (layout), Ctrl+[ (Back, which costs Excalidraw's send backward) and
    /// Ctrl+Shift+[ and ] (next and previous). The page doesn't act on them and the window's accelerators get them. Ctrl+] stays Excalidraw's bring
    /// forward. Matched by `code`, the physical key, because Shift changes `key`.
    private const string KeysScript = """
        window.addEventListener("keydown", (event) => {
          const { ctrlKey, metaKey, altKey, shiftKey, code } = event;
          if (altKey || metaKey || !ctrlKey) return;
          const ours = code === "Tab" || (!shiftKey && (code === "Digit1" || code === "Digit2" || code === "Backslash" || code === "BracketLeft"))
            || (shiftKey && (code === "BracketLeft" || code === "BracketRight"));
          if (ours) event.stopImmediatePropagation();
        }, { capture: true });
        """;

    private void Received(string name, JsonElement body)
    {
        if (name == "opengrindReply")
        {
            if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("id", out var idValue) || idValue.GetString() is not { } id) return;
            TaskCompletionSource<JsonElement?>? done;
            lock (waiting)
            {
                waiting.Remove(id, out done);
            }
            if (done is null) return;
            if (body.TryGetProperty("error", out var error)) Log.Error($"Board call failed: {error.GetString()}");
            done.TrySetResult(body.TryGetProperty("value", out var value) && value.ValueKind != JsonValueKind.Null ? value : null);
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

    /// The window's thread, which a web view belongs to: the session's engine calls arrive from its own scheduler.
    private readonly Microsoft.UI.Dispatching.DispatcherQueue? ui = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();

    private Task<T> OnWindowThread<T>(Func<Task<T>> work)
    {
        if (ui is null || ui.HasThreadAccess) return work();
        var done = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        var queued = ui.TryEnqueue(async () =>
        {
            try { done.SetResult(await work()); }
            catch (Exception error) { done.SetException(error); }
        });
        if (!queued) done.SetException(new InvalidOperationException("The window is closed."));
        return done.Task;
    }

    /// The page's answer to `script`, as JSON; null if the page isn't ready or the call failed.
    private Task<JsonElement?> Evaluate(string script, string what) => OnWindowThread(async () =>
    {
        if (!IsReady || WebPage.IsGone(core)) return (JsonElement?)null;
        try
        {
            var json = await core.ExecuteScriptAsync(script);
            using var document = JsonDocument.Parse(json);
            return document.RootElement.ValueKind == JsonValueKind.Null ? null : document.RootElement.Clone();
        }
        catch (Exception e)
        {
            Log.Error($"Board {what} failed: {e.Message}");
            return null;
        }
    });

    /// The answer of an expression that is a promise: `ExecuteScriptAsync` doesn't wait for one, so the page posts the settled value back by its
    /// id. Null if the page isn't ready, the call failed or the page went away.
    private Task<JsonElement?> Await(string expression, string what) => OnWindowThread(async () =>
    {
        if (!IsReady || WebPage.IsGone(core)) return (JsonElement?)null;
        var done = new TaskCompletionSource<JsonElement?>(TaskCreationOptions.RunContinuationsAsynchronously);
        string id;
        lock (waiting)
        {
            id = $"r{++replies}";
            waiting[id] = done;
        }
        var script = $$"""
            (async () => {
              const post = (body) => window.chrome.webview.postMessage({ name: "opengrindReply", body });
              try { const value = await ({{expression}}); post({ id: {{WebPage.JsString(id)}}, value: value === undefined ? null : value }); }
              catch (e) { post({ id: {{WebPage.JsString(id)}}, error: String(e) }); }
            })();
            """;
        try { await core.ExecuteScriptAsync(script); }
        catch (Exception e)
        {
            Log.Error($"Board {what} failed: {e.Message}");
            lock (waiting) waiting.Remove(id);
            return null;
        }
        return await done.Task;
    });

    private void Restyle()
    {
        Apply(Palette.IsDark);
    }
#endif
}

/// A step of the board's zoom, one of the three keys the page answers with Command (Control on Windows).
public enum BoardZoom
{
    ZoomIn,
    ZoomOut,
    Reset,
}

public static class BoardZoomKeys
{
    /// The page's own shortcut for it: the key and its physical code, which is what Excalidraw reads.
    public static (string Key, string Code) Key(this BoardZoom zoom) => zoom switch
    {
        BoardZoom.ZoomIn => ("=", "Equal"),
        BoardZoom.ZoomOut => ("-", "Minus"),
        _ => ("0", "Digit0"),
    };

    /// Where the key goes: Excalidraw hears keys inside its own container, so the element with the focus there, else the container.
    private const string Target = "((document.activeElement && document.activeElement !== document.body) ? document.activeElement : document.querySelector('.excalidraw'))";

    /// The script that sends the page this key, held with Command (`commandKey`) or with Control.
    public static string Script(this BoardZoom zoom, bool commandKey)
    {
        var (key, code) = zoom.Key();
        var held = commandKey ? "metaKey: true" : "ctrlKey: true";
        return $"{Target}.dispatchEvent(new KeyboardEvent('keydown', {{key: '{key}', code: '{code}', {held}, bubbles: true, cancelable: true}}))";
    }

    /// The script for the room's key: the same key, sent only when the page hasn't the keyboard, as with it the page has had the key already.
    public static string KeyScript(this BoardZoom zoom) => $"if (!document.hasFocus()) {zoom.Script(commandKey: false)}";
}

#if !OG_PURE
/// Holds the controller's web view on screen. Hidden rather than removed when its pane isn't shown: the view stays in the window, so nothing is
/// ever reloaded, and a hidden page draws nothing.
public sealed partial class BoardWebView : Grid
{
    private readonly BoardController controller;

    private readonly bool showsProblem;

    /// `showsProblem`: the controller's load problem is drawn here, top right (a host that draws its own beside other things says false).
    public BoardWebView(BoardController controller, bool showsProblem = true)
    {
        this.controller = controller;
        this.showsProblem = showsProblem;
        // The web view is made when the page starts, which may be after this view is in the window.
        if (controller.WebView is { } web) Hold(web);
        Loaded += (_, _) =>
        {
            controller.WebViewMade -= Hold;
            controller.WebViewMade += Hold;
            if (controller.WebView is { } made) Hold(made);
        };
        Unloaded += (_, _) => controller.WebViewMade -= Hold;
        if (!showsProblem) return;
        Warn();
        controller.ReadyChanged += Warn;
        Unloaded += (_, _) => controller.ReadyChanged -= Warn;
    }

    private void Hold(WebView2 web)
    {
        Rehost.Into(this, web, index: 0);
    }

    private string? saveProblem;

    /// Why the room could not keep the drawing, drawn where the load problem is; null when it can again (the Mac's `saveProblem`).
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

    /// The warning where the Mac shows it, top right: the load problem, else the save problem.
    private FrameworkElement? shown;
    private TextBlock? words;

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
#endif
