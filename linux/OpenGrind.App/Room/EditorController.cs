using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xilium.CefGlue.Avalonia;

namespace OpenGrind.App;

/// Owns the CodeMirror editor's CEF OSR browser for one session (`shared/web/editor`, the single copy shared with
/// macOS and Windows): registers a CSP-safe document-start init script (`/__opengrind_init.js?og=<token>`), turns
/// posted messages into `Event` records, and invokes `window.opengrind.*` methods.
///
/// The browser lives as long as the session, not as long as a view: switching layouts or tabs never reloads the page,
/// preserving undo history and cursor position.
public sealed class EditorController
{
    public abstract record Event
    {
        public sealed record Change(string Code) : Event;
        public sealed record Run(string Code) : Event;
        public sealed record Cursor(int Line, int Column) : Event;
        public sealed record FileChange(string Path, string Code) : Event;
        public sealed record FileRun(string Path, string Code) : Event;
        public sealed record FilePaste(string Path, string Pasted, string Code) : Event;
        public sealed record FileSelection(string Path, EditorLines? Lines) : Event;
        public sealed record FileSource(string Path) : Event;
        public sealed record FileDefinition(CodePlace To, int Length, CodePlace From) : Event;
        public sealed record FileUsages(string Name, List<ProjectSearch.Usage> Found) : Event;
        public sealed record FileHistory(bool Back) : Event;
        public sealed record FileRevert(string Path) : Event;
        public sealed record DiffClosed(string Path) : Event;
    }

    /// Host container that mounts the `AvaloniaCefBrowser` (or an empty surface in headless unit tests).
    public Grid WebView { get; } = new() { Background = Palette.Panel };
    public bool OffersSymbols { get; private set; }
    public bool IsReady { get; private set; }
    public string? LoadProblem { get; private set; }
    public EditorCaret? Caret { get; private set; }
    public Action<Event>? OnEvent { get; set; }
    public event Action? ReadyChanged;
    public event Action<Key, KeyModifiers>? RoomKey;

    private readonly EditorVersionGate gate = new();
    private readonly Lock pendingGate = new();
    private readonly List<Func<Task>> pending = [];
    private readonly Dictionary<string, TaskCompletionSource<JsonNode?>> waiting = [];
    private readonly string initToken = $"ed-{Guid.NewGuid():N}";
    private int replies;
    private AvaloniaCefBrowser? browser;
    private bool wantsFocus;
    private bool counted;
    private bool tornDown;
    private ColorThemeObserver? themeObserver;

    public const string Host = "editor.opengrind.invalid";
    public static string Origin => $"https://{Host}/";
    public static string PageFolder => Path.Combine(AppContext.BaseDirectory, "Resources", "Editor");

    public EditorController(EditorConfiguration configuration)
    {
        AutomationProperties.SetName(WebView, "Code editor");
        Settings = configuration.Settings;
        Palette.Changed += Restyle;
        themeObserver = new ColorThemeObserver(SetAccent);
        WebView.AttachedToVisualTree += (_, _) => FocusIfWanted();
        WebView.SizeChanged += (_, _) => FocusIfWanted();
        Start(configuration);
    }

    /// Builds the complete document-start script injected via `/__opengrind_init.js?og=<token>` before `editor.js`.
    public static string BuildInitScript(EditorConfiguration configuration)
    {
        var sb = new StringBuilder();
        sb.AppendLine(WebPage.Shim);
        sb.AppendLine(configuration.UserScriptSource);
        sb.AppendLine(RoomKeys.Script);
        if (ScrollBars.WebScript is { Length: > 0 } scrollbars) sb.AppendLine(scrollbars);
        var dark = configuration.Settings.Theme.Resolved(configuration.AppIsDark) == EditorTheme.Dark;
        var mono = WebPage.EditorMonoFaceScript(dark);
        if (mono.Length > 0) sb.AppendLine(mono);
        return sb.ToString();
    }

    private void Start(EditorConfiguration configuration)
    {
        if (!WebPage.UseEmbeddedBrowser) return;

        if (!File.Exists(Path.Combine(PageFolder, "index.html")))
        {
            Fail("The editor's files are missing from the app.");
            Log.Error("Editor bundle missing: Resources/Editor/index.html not found");
            return;
        }
        if (!WebPage.EnsureInitialized())
        {
            Fail("The editor couldn't start: Chromium runtime isn't available.");
            return;
        }

        WebPage.Loading += 1;
        counted = true;
        WebPage.RegisterInitScript(initToken, BuildInitScript(configuration));

        try
        {
            var made = new AvaloniaCefBrowser();
            if (!WebPage.Prepare(
                    made,
                    "Code editor",
                    HandleBridgeMessage,
                    origin: Origin,
                    editor: true,
                    onRenderProcessTerminated: () =>
                    {
                        Log.Error("Editor page's web process ended");
                        lock (pendingGate) IsReady = false;
                        Fail("The editor stopped. Leave the room and open it again.");
                    },
                    offersSymbols: () => OffersSymbols,
                    onGoToDefinition: GoToDefinition,
                    onFindUsages: FindUsages))
            {
                Fail("The editor couldn't start.");
                return;
            }
            bool isGone;
            lock (pendingGate) isGone = tornDown;
            if (isGone)
            {
                try { made.Dispose(); } catch { }
                return;
            }
            browser = made;
            WebView.Children.Clear();
            WebView.Children.Add(made);
            made.LoadEnd += (_, e) =>
            {
                if (!e.Frame.IsMain) return;
                Dispatcher.UIThread.Post(() => _ = ProbeReadinessAsync());
            };
            made.Address = $"{Origin}index.html?og={Uri.EscapeDataString(initToken)}";
        }
        catch (Exception e)
        {
            Log.Error($"Editor CEF creation failed: {e.Message}");
            Fail("The editor couldn't start.");
        }
    }

    private async Task ProbeReadinessAsync()
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(8));
            if (IsReady || tornDown || browser is null) return;
            Log.Error("Editor page loaded but did not report ready within 8s.");
        }
        catch { }
    }

    private void Fail(string problem)
    {
        LoadProblem = problem;
        Done();
        ReadyChanged?.Invoke();
    }

    private void Done()
    {
        if (!counted) return;
        counted = false;
        WebPage.Loading -= 1;
    }

    // Messages from the page (internal so unit tests can drive protocol handling without spawning Chromium)

    internal void HandleBridgeMessage(string name, JsonElement body)
    {
        if (name == "opengrindReply")
        {
            if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("id", out var idValue) || idValue.GetString() is not { } id) return;
            TaskCompletionSource<JsonNode?>? done;
            lock (waiting) waiting.Remove(id, out done);
            if (done is null) return;
            if (body.TryGetProperty("error", out var error)) Log.Error($"Editor call failed: {error.GetString()}");
            var node = body.TryGetProperty("value", out var value) && value.ValueKind != JsonValueKind.Null
                ? JsonNode.Parse(value.GetRawText())
                : null;
            done.TrySetResult(node);
            return;
        }
        if (name == "opengrindRoomKey")
        {
            if (body.ValueKind == JsonValueKind.String && RoomKeys.Parse(body.GetString() ?? "") is var (key, alt, shift))
            {
                var modifiers = KeyModifiers.Control | (alt ? KeyModifiers.Alt : 0) | (shift ? KeyModifiers.Shift : 0);
                RoomKey?.Invoke(key, modifiers);
            }
            return;
        }
        if (name != "opengrind") return;
        if (EditorMessage.Of(body) is not { } message)
        {
            var text = body.ValueKind == JsonValueKind.Undefined ? "" : body.GetRawText();
            Log.Error($"Editor: unrecognised message {text[..Math.Min(200, text.Length)]}");
            return;
        }
        switch (message)
        {
            case EditorMessage.Ready:
                List<Func<Task>> calls;
                lock (pendingGate)
                {
                    if (tornDown) return;
                    IsReady = true;
                    calls = [.. pending];
                    pending.Clear();
                }
                Log.Notice("Editor ready");
                _ = RunInOrder(calls);
                ReadyChanged?.Invoke();
                FocusIfWanted();
                break;
            case EditorMessage.Change change:
                if (!gate.Accepts(change.Version)) return;
                OnEvent?.Invoke(change.Path is { } changed ? new Event.FileChange(changed, change.Code) : new Event.Change(change.Code));
                break;
            case EditorMessage.Run run:
                if (!gate.Accepts(run.Version)) return;
                OnEvent?.Invoke(run.Path is { } ran ? new Event.FileRun(ran, run.Code) : new Event.Run(run.Code));
                break;
            case EditorMessage.Paste paste:
                if (!gate.Accepts(paste.Version) || paste.Path is not { } pasted) return;
                OnEvent?.Invoke(new Event.FilePaste(pasted, paste.Text, paste.Code));
                break;
            case EditorMessage.Cursor cursor:
                Caret = new EditorCaret.At(cursor.Line, cursor.Column);
                OnEvent?.Invoke(new Event.Cursor(cursor.Line, cursor.Column));
                if (cursor.Path is { } selected) OnEvent?.Invoke(new Event.FileSelection(selected, cursor.Lines));
                break;
            case EditorMessage.SourceShown source:
                OnEvent?.Invoke(new Event.FileSource(source.Path));
                break;
            case EditorMessage.Definition definition:
                OnEvent?.Invoke(new Event.FileDefinition(definition.To, definition.Length, definition.From));
                break;
            case EditorMessage.Usages usages:
                OnEvent?.Invoke(new Event.FileUsages(usages.Name, usages.Found));
                break;
            case EditorMessage.History history:
                OnEvent?.Invoke(new Event.FileHistory(history.Back));
                break;
            case EditorMessage.RevertRequested revert:
                OnEvent?.Invoke(new Event.FileRevert(revert.Path));
                break;
            case EditorMessage.DiffClosed closed:
                OnEvent?.Invoke(new Event.DiffClosed(closed.Path));
                break;
            case EditorMessage.Activity:
                break;
            case EditorMessage.Error error:
                Log.Error($"Editor page error: {error.Message} ({error.Source ?? "?"}:{error.Line?.ToString() ?? "?"})");
                break;
        }
    }

    private async Task RunInOrder(List<Func<Task>> calls)
    {
        Done();
        foreach (var call in calls) await call();
    }

    // Calls into the page

    private void ExecuteOnUi(string script, Action<Exception>? onError = null)
    {
        void Run()
        {
            if (tornDown || browser is null) return;
            try { browser.ExecuteJavaScript(script); }
            catch (Exception e)
            {
                if (onError is not null) onError(e);
                else Log.Error($"Editor call failed: {e.Message}");
            }
        }
        if (Dispatcher.UIThread.CheckAccess()) Run();
        else Dispatcher.UIThread.Post(Run);
    }

    private async Task<JsonNode?> Evaluate(string script, string what)
    {
        lock (pendingGate)
            if (!IsReady || tornDown || browser is null) return null;
        string id;
        TaskCompletionSource<JsonNode?> tcs;
        lock (waiting)
        {
            id = $"e{++replies}";
            tcs = new TaskCompletionSource<JsonNode?>(TaskCreationOptions.RunContinuationsAsynchronously);
            waiting[id] = tcs;
        }
        var replyTask = tcs.Task;
        var wrapped = $$"""
            (async () => {
              const post = (body) => window.webkit.messageHandlers.opengrindReply.postMessage(body);
              try { const value = await ({{script}}); post({ id: {{WebPage.JsString(id)}}, value: value === undefined ? null : value }); }
              catch (e) { post({ id: {{WebPage.JsString(id)}}, error: String(e) }); }
            })();
            """;
        ExecuteOnUi(wrapped, e =>
        {
            Log.Error($"Editor {what} failed: {e.Message}");
            lock (waiting) waiting.Remove(id);
            tcs.TrySetResult(null);
        });
        var done = await Task.WhenAny(replyTask, Task.Delay(TimeSpan.FromSeconds(4)));
        if (done == replyTask) return await replyTask;
        lock (waiting) waiting.Remove(id);
        Log.Error($"Editor {what} timed out");
        return null;
    }

    public async Task<string?> CurrentCode() =>
        await Evaluate("window.opengrind.getCode()", "getCode") is JsonValue value && value.TryGetValue<string>(out var code) ? code : null;

    public async Task TourTypeAtEnd(string text) =>
        await Evaluate("(() => { const content = document.querySelector('.cm-content'); if (!content) return false; content.focus(); "
            + "content.dispatchEvent(new KeyboardEvent('keydown', {key: 'End', code: 'End', ctrlKey: true, bubbles: true, cancelable: true})); "
            + $"document.execCommand('insertText', false, {WebPage.JsString(text)}); return true; }})()", "type");

    public async Task SetCode(string code, EditorCaret? caret = null)
    {
        lock (pendingGate)
        {
            if (tornDown) return;
            if (!IsReady)
            {
                pending.Add(() => SetCode(code, caret));
                return;
            }
        }
        if (await Evaluate($"window.opengrind.setCode({WebPage.JsString(code)}, {CaretOptions(caret)})", "setCode") is JsonValue value
            && value.TryGetValue<double>(out var version))
            gate.DocumentReplaced((int)version);
    }

    public void ReplaceCode(string code, EditorCaret? caret = null) =>
        Call($"window.opengrind.replaceCode({WebPage.JsString(code)}, {CaretOptions(caret)})");

    private static string CaretOptions(EditorCaret? caret) => new JsonObject { ["caret"] = caret?.PageValue }.ToJsonString();

    public async Task OpenProject(Dictionary<string, string> files, string active, Dictionary<string, string>? starts = null, EditorCaret? caret = null)
    {
        lock (pendingGate)
        {
            if (tornDown) return;
            if (!IsReady)
            {
                pending.Add(() => OpenProject(files, active, starts, caret));
                return;
            }
        }
        var project = new EditorConfiguration.Project(files, active, starts).PageValue;
        var startsJson = project["starts"]?.ToJsonString() ?? "null";
        if (await Evaluate($"window.opengrind.openProject({project["files"]!.ToJsonString()}, {WebPage.JsString(active)}, {startsJson}, {CaretOptions(caret)})", "openProject") is JsonValue value
            && value.TryGetValue<double>(out var version))
            gate.DocumentReplaced((int)version);
    }

    public async Task<Dictionary<string, string>?> CurrentFiles()
    {
        if (await Evaluate("window.opengrind.getFiles()", "getFiles") is not JsonObject files) return null;
        var out_ = new Dictionary<string, string>();
        foreach (var (path, code) in files)
            if (code is JsonValue v && v.TryGetValue<string>(out var text)) out_[path] = text;
        return out_;
    }

    public void ShowFile(string path) => Call($"window.opengrind.showFile({WebPage.JsString(path)})");
    public void AddFile(string path, string code) => Call($"window.opengrind.addFile({WebPage.JsString(path)}, {WebPage.JsString(code)})");
    public void RemoveFile(string path) => Call($"window.opengrind.removeFile({WebPage.JsString(path)})");
    public void RenameFile(string from, string to) => Call($"window.opengrind.renameFile({WebPage.JsString(from)}, {WebPage.JsString(to)})");
    public void SetFileText(string path, string code) => Call($"window.opengrind.setFileText({WebPage.JsString(path)}, {WebPage.JsString(code)})");
    public void RevealLine(string? path, int line) => Call($"window.opengrind.revealLine({(path is null ? "null" : WebPage.JsString(path))}, {line})");
    public void SelectLines(string path, int first, int last) => Call($"window.opengrind.selectLines({WebPage.JsString(path)}, {first}, {last})");
    public void SelectMatch(string path, int line, int column, int length, string? text = null) =>
        Call($"window.opengrind.selectMatch({WebPage.JsString(path)}, {line}, {column}, {length}, {(text is null ? "null" : WebPage.JsString(text))})");
    public void OpenFind() => Call("window.opengrind.openFind()");
    public void RevealRange(string path, int? first, int? last) =>
        Call($"window.opengrind.revealRange({WebPage.JsString(path)}, {first?.ToString(CultureInfo.InvariantCulture) ?? "null"}, {last?.ToString(CultureInfo.InvariantCulture) ?? "null"})");
    public void PointAt(string? path, int? first, int? last) =>
        Call($"window.opengrind.pointAt({(path is null ? "null" : WebPage.JsString(path))}, {first?.ToString(CultureInfo.InvariantCulture) ?? "null"}, {last?.ToString(CultureInfo.InvariantCulture) ?? "null"})");
    public void SetPreview(string path, string? html) =>
        Call($"window.opengrind.setPreview({WebPage.JsString(path)}, {(html is null ? "null" : WebPage.JsString(html))})");

    public void ShowDiff(string path, string? start, bool deleted)
    {
        var startJs = start is null ? "null" : WebPage.JsString(start);
        Call(deleted ? $"window.opengrind.showDiff({WebPage.JsString(path)}, {startJs}, null)" : $"window.opengrind.showDiff({WebPage.JsString(path)}, {startJs})");
    }

    public void CloseDiff() => Call("window.opengrind.closeDiff()");
    public void ClearErrorHighlights() => Call("window.opengrind.clearHighlights('error')");

    public void SetSymbols(bool enabled)
    {
        OffersSymbols = enabled;
        Call($"window.opengrind.setSymbols({(enabled ? "true" : "false")})");
    }

    public void GoToDefinition() => Call("window.opengrind.goToDefinition()");
    public void FindUsages() => Call("window.opengrind.findUsages()");
    public void SetLanguage(CodeLanguage language) => Call($"window.opengrind.setLanguage({WebPage.JsString(RawEnum.Of(language))})");
    public void SetReadOnly(bool readOnly) => Call($"window.opengrind.setReadOnly({(readOnly ? "true" : "false")})");

    public void Apply(EditorSettings settings, bool appIsDark)
    {
        Settings = settings;
        var theme = settings.Theme.Resolved(appIsDark);
        Call($"window.opengrind.setTheme({WebPage.JsString(RawEnum.Of(theme))})");
        var mono = WebPage.EditorMonoFaceScript(theme == EditorTheme.Dark);
        if (mono.Length > 0) Call(mono);
        Call($"window.opengrind.setFontSize({settings.ClampedFontSize})");
        Call($"window.opengrind.setVimMode({(settings.VimMode ? "true" : "false")})");
        Call($"window.opengrind.setAutocomplete({(settings.Autocomplete ? "true" : "false")})");
        Call($"window.opengrind.setIndentSize({settings.ClampedIndentSize})");
    }

    public EditorSettings? Settings { get; set; }

    private void Restyle()
    {
        if (Settings is { } settings) Apply(settings, Palette.IsDark);
    }

    public void SetAccent(ColorTheme theme) => Call($"window.opengrind.setAccent({theme.EditorAccent.ToJsonString()})");

    public async Task<string> PageTheme()
    {
        if (!IsReady) return "not ready";
        var script = "(document.documentElement.dataset.theme || '?') + ', ' + getComputedStyle(document.querySelector('.cm-editor')).backgroundColor";
        return await Evaluate(script, "pageTheme") is JsonValue v && v.TryGetValue<string>(out var text) ? text : "unknown";
    }

    public void Focus()
    {
        if (browser is not null) browser.Focus();
        else WebView.Focus();
        Call("window.opengrind.focus()");
    }

    public void FocusWhenReady()
    {
        wantsFocus = true;
        FocusIfWanted();
    }

    public void CancelFocusWhenReady() => wantsFocus = false;

    private void FocusIfWanted()
    {
        if (!wantsFocus || !IsReady || !OnScreen()) return;
        wantsFocus = false;
        Focus();
    }

    private bool OnScreen()
    {
        if (!WebView.IsAttachedToVisualTree() || WebView.Bounds.Width <= 0) return false;
        for (Visual? node = WebView; node is not null; node = node.GetVisualParent())
            if (node is Visual { IsVisible: false }) return false;
        return true;
    }

    private void Call(string script)
    {
        lock (pendingGate)
        {
            if (tornDown) return;
            if (!IsReady)
            {
                pending.Add(() =>
                {
                    ExecuteOnUi(script);
                    return Task.CompletedTask;
                });
                return;
            }
        }
        ExecuteOnUi(script);
    }

    public void TearDown()
    {
        lock (pendingGate)
        {
            if (tornDown) return;
            tornDown = true;
            pending.Clear();
        }
        Palette.Changed -= Restyle;
        themeObserver?.Stop();
        OnEvent = null;
        WebPage.UnregisterInitScript(initToken);
        Done();
        lock (waiting)
        {
            foreach (var tcs in waiting.Values) tcs.TrySetResult(null);
            waiting.Clear();
        }
        if (browser is { } old)
        {
            browser = null;
            WebView.Children.Remove(old);
            try { old.Dispose(); } catch { }
        }
    }
}

public static class ColorThemeEditorAccent
{
    extension(ColorTheme theme)
    {
        public JsonObject EditorAccent
        {
            get
            {
                static JsonObject Tones(ColorTheme.Tones t) => new() { ["stroke"] = t.AccentStroke.Css, ["text"] = t.AccentText.Css, ["tint"] = t.AccentTint.Css };
                return new JsonObject { ["light"] = Tones(theme.Light), ["dark"] = Tones(theme.Dark) };
            }
        }
    }
}

/// Holds the controller's web view container on screen without reloading when switching panes/layouts.
public sealed class EditorWebView : Grid
{
    private readonly EditorController controller;

    public EditorWebView(EditorController controller)
    {
        this.controller = controller;
        var web = controller.WebView;
        if (web.Parent is Panel old) old.Children.Remove(web);
        else if (web.Parent is Decorator border) border.Child = null;
        Children.Add(web);
        if (controller.LoadProblem is { } problem) Children.Add(Problem(problem));
        AttachedToVisualTree += (_, _) =>
        {
            controller.ReadyChanged -= OnReadyChanged;
            controller.ReadyChanged += OnReadyChanged;
            OnReadyChanged();
        };
        DetachedFromVisualTree += (_, _) => controller.ReadyChanged -= OnReadyChanged;
    }

    private void OnReadyChanged()
    {
        if (controller.LoadProblem is { } later && Children.Count == 1) Children.Add(Problem(later));
    }

    private static Control Problem(string text)
    {
        var glyph = Ui.Image("exclamationmark.triangle.fill", 12, Palette.Negative);
        var words = Ui.Text(text, 12, Palette.Negative);
        var row = Ui.Row(6, glyph, words);
        row.HorizontalAlignment = HorizontalAlignment.Right;
        row.VerticalAlignment = VerticalAlignment.Top;
        row.Margin = new Thickness(12);
        return row;
    }
}
