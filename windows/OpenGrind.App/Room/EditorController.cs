using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using OpenGrind.Core;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// Owns the editor's WebView2 for one session and speaks the page's contract (docs/mac/modules/editor.md): loads the bundled CodeMirror page
/// (`shared/web/editor`, the copy both apps load), injects the starting state, turns posted messages into events, and calls `window.opengrind`
/// with real arguments.
///
/// The web view lives as long as the session, not as long as a view: a rebuilt web view would lose the candidate's undo history and cursor.
public sealed class EditorController
{
    /// What the room acts on.
    public abstract record Event
    {
        public sealed record Change(string Code) : Event;
        public sealed record Run(string Code) : Event;
        public sealed record Cursor(int Line, int Column) : Event;
        /// The same, for one file of a project.
        public sealed record FileChange(string Path, string Code) : Event;
        public sealed record FileRun(string Path, string Code) : Event;
        /// The candidate pasted `Pasted` into a file, which now reads `Code` (a Codebase room's work log counts pastes).
        public sealed record FilePaste(string Path, string Pasted, string Code) : Event;
        /// The selection in a project's file: its first and last line while it spans text, null for a bare cursor.
        public sealed record FileSelection(string Path, EditorLines? Lines) : Event;
        /// A file read as formatted text shows its source now (Ctrl+F in the reading text).
        public sealed record FileSource(string Path) : Event;
        /// Go to definition chose a declaration (F12, Ctrl+click): where it is, its name's length, and where the jump left from.
        public sealed record FileDefinition(CodePlace To, int Length, CodePlace From) : Event;
        /// Find usages (Shift+F12): the name, and every use of it the page found.
        public sealed record FileUsages(string Name, List<ProjectSearch.Usage> Found) : Event;
        /// Back (Ctrl+-) or Forward (Ctrl+Shift+-) pressed in the editor.
        public sealed record FileHistory(bool Back) : Event;
        /// Revert was pressed in a file's diff.
        public sealed record FileRevert(string Path) : Event;
        /// A file's diff closed.
        public sealed record DiffClosed(string Path) : Event;
    }

    public WebView2 WebView { get; } = new();
    /// The context menu leads with Go to definition and Find usages (`SetSymbols`).
    public bool OffersSymbols { get; private set; }
    public bool IsReady { get; private set; }
    public string? LoadProblem { get; private set; }
    /// Where the caret is, as the page last said: kept with a language's draft when the language changes.
    public EditorCaret? Caret { get; private set; }
    /// The room wants the keyboard in the editor as soon as the page is ready and on screen (`FocusWhenReady`).
    private bool wantsFocus;
    public Action<Event>? OnEvent { get; set; }
    /// The page said ready, or failed to load: what the room's tour waits on.
    public event Action? ReadyChanged;
    /// A room's key pressed while the page has the keyboard (`RoomKeys.Script`): a web view keeps its keys from the window's accelerators.
    public event Action<VirtualKey, VirtualKeyModifiers>? RoomKey;

    private readonly EditorVersionGate gate = new();
    /// Calls made before the page said `ready`, run in order once it does.
    private readonly List<Func<Task>> pending = [];
    private CoreWebView2? core;
    private bool counted;
    private bool tornDown;

    /// The host the page is served from: the app's own folder under a name that can't be a real site (`.invalid`).
    public const string Host = "editor.opengrind.invalid";
    public static string Origin => $"https://{Host}/";

    private ColorThemeObserver? themeObserver;

    public EditorController(EditorConfiguration configuration)
    {
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(WebView, "Code editor");
        WebPage.Loading += 1;
        counted = true;
        Palette.Changed += Restyle;
        themeObserver = new ColorThemeObserver(theme => SetAccent(theme));
        // On screen at last (in the window, or shown after a hidden pane): a room waiting to give the editor the keyboard can.
        WebView.Loaded += (_, _) => FocusIfWanted();
        WebView.SizeChanged += (_, _) => FocusIfWanted();
        _ = Start(configuration);
    }

    /// `Resources/Editor` beside the app: `shared/web/editor`, copied there by the build.
    public static string PageFolder => System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", "Editor");

    private async Task Start(EditorConfiguration configuration)
    {
        if (!File.Exists(System.IO.Path.Combine(PageFolder, "index.html")))
        {
            Fail("The editor's files are missing from the app.");
            Log.Error("Editor bundle missing: Resources/Editor/index.html not found");
            return;
        }
        core = await WebPage.Prepare(WebView, "Code editor", Received, Origin);
        if (core is null)
        {
            Fail("The editor couldn't start: WebView2 isn't available.");
            return;
        }
        if (tornDown) return;
        core.SetVirtualHostNameToFolderMapping(Host, PageFolder, CoreWebView2HostResourceAccessKind.DenyCors);
        // The page's `window.webkit` shim and its starting state, before its own script runs; then the scroll thumbs and the mono face.
        await core.AddScriptToExecuteOnDocumentCreatedAsync(WebPage.Shim + "\n" + configuration.UserScriptSource + "\n" + RoomKeys.Script);
        await ScrollBars.AddWebThumbs(core);
        if (MonoFaceScript is { } mono) await core.AddScriptToExecuteOnDocumentCreatedAsync(mono);
        WebPage.Appearance(core, configuration.Settings.Theme.Resolved(configuration.AppIsDark) == EditorTheme.Dark);
        // Pinching the code does nothing: the text's size is the editor's setting.
        core.Settings.IsPinchZoomEnabled = false;
        core.ContextMenuRequested += SymbolMenu;
        core.ProcessFailed += (_, _) =>
        {
            Log.Error("Editor page's web process ended");
            IsReady = false;
            Fail("The editor stopped. Leave the room and open it again.");
        };
        core.NavigationCompleted += async (_, e) =>
        {
            if (e.IsSuccess)
            {
                // A page that loaded and never said ready: its script didn't run. Said in the log with what the page has.
                await Task.Delay(TimeSpan.FromSeconds(8));
                if (IsReady || tornDown || core is null) return;
                string state;
                try { state = await core.ExecuteScriptAsync("document.readyState + ', ' + typeof window.opengrind + ', ' + typeof window.webkit + ', ' + document.scripts.length"); }
                catch (Exception error) { state = error.Message; }
                Log.Error($"Editor page loaded but not ready: {state}");
                return;
            }
            Log.Error($"Editor page didn't load: {e.WebErrorStatus}");
            Fail("The editor's page didn't load.");
        };
        // Through the control's own Source, not `core.Navigate`: a WebView2 that joins the window after the load began starts its Source
        // again, which cancelled a load made on the core (OperationCanceled,).
        WebView.Source = new Uri(Origin + "index.html");
    }

    /// The editor's right-click menu: Cut, Copy, Paste and Select all, and, in a room with a file tree, Go to definition and Find usages at its
    /// top. The page moves the cursor to a right-click outside the selection first, so they act where the click was.
    private void SymbolMenu(CoreWebView2 sender, CoreWebView2ContextMenuRequestedEventArgs e)
    {
        WebPage.TrimMenu(e.MenuItems, editor: true);
        if (!OffersSymbols) return;
        CoreWebView2ContextMenuItem Item(string label, Action action)
        {
            var item = sender.Environment.CreateContextMenuItem(label, null, CoreWebView2ContextMenuItemKind.Command);
            item.CustomItemSelected += (_, _) => action();
            return item;
        }
        var at = 0;
        e.MenuItems.Insert(at++, Item("Go to definition", GoToDefinition));
        e.MenuItems.Insert(at++, Item("Find usages", FindUsages));
        if (e.MenuItems.Count > at) e.MenuItems.Insert(at, sender.Environment.CreateContextMenuItem("", null, CoreWebView2ContextMenuItemKind.Separator));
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

    private static string? Read(string name)
    {
        try { return File.ReadAllText(System.IO.Path.Combine(PageFolder, name)); }
        catch (Exception e)
        {
            Log.Error($"Editor: {name} couldn't be read: {e.Message}");
            return null;
        }
    }

    /// Cascadia Mono for the code, where the Mac's page has SF Mono. Windows has no Cascadia Mono and the page's CSP allows no font loads, so
    /// the app's cut of it is handed to the page as bytes (`FontFace` from a buffer loads nothing), and the page's mono rule is given it first.
    private static readonly string? MonoFaceScript = MakeMonoFace();

    private static string? MakeMonoFace()
    {
        try
        {
            var faces = new List<string>();
            foreach (var weight in new[] { 400, 600 })
            {
                var bytes = File.ReadAllBytes(System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts", $"CascadiaMono-Page-{weight}.woff2"));
                faces.Add($"[{weight}, \"{Convert.ToBase64String(bytes)}\"]");
            }
            return $$"""
                (() => {
                  for (const [weight, data] of [{{string.Join(", ", faces)}}]) {
                    const text = atob(data);
                    const bytes = new Uint8Array(text.length);
                    for (let i = 0; i < text.length; i++) bytes[i] = text.charCodeAt(i);
                    const face = new FontFace("Cascadia Mono", bytes.buffer, { weight: String(weight) });
                    document.fonts.add(face);
                    face.load().catch(() => {});
                  }
                  const style = () => {
                    const rule = document.createElement("style");
                    rule.textContent = '.cm-scroller, .cm-vim-panel, .cm-vim-panel input { font-family: "Cascadia Mono", Consolas, monospace !important; }';
                    document.head.appendChild(rule);
                  };
                  if (document.head) style(); else document.addEventListener("DOMContentLoaded", style, { once: true });
                })();
                """;
        }
        catch (Exception e)
        {
            Log.Error($"Editor: the mono face couldn't be read: {e.Message}");
            return null;
        }
    }

    // Messages from the page

    /// `RoomKeys`' name for a key, as the window's accelerator would have it.
    private static (VirtualKey, VirtualKeyModifiers)? RoomKeyOf(string name)
    {
        if (RoomKeys.Parse(name) is not var (key, alt, shift)) return null;
        var modifiers = VirtualKeyModifiers.Control;
        if (alt) modifiers |= VirtualKeyModifiers.Menu;
        if (shift) modifiers |= VirtualKeyModifiers.Shift;
        return ((VirtualKey)key, modifiers);
    }

    private void Received(string name, JsonElement body)
    {
        if (name == "opengrindRoomKey")
        {
            if (body.ValueKind == JsonValueKind.String && RoomKeyOf(body.GetString() ?? "") is var (key, modifiers)) RoomKey?.Invoke(key, modifiers);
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
                IsReady = true;
                Log.Notice("Editor ready");
                var calls = pending.ToList();
                pending.Clear();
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
                // The engine learns about typing from `change`; activity is for policies that want the leading edge, and none does yet.
                break;
            case EditorMessage.Error error:
                Log.Error($"Editor page error: {error.Message} ({error.Source ?? "?"}:{error.Line?.ToString() ?? "?"})");
                break;
        }
    }

    private async Task RunInOrder(List<Func<Task>> calls)
    {
        // The first frame is drawn before the tour may take its picture.
        Done();
        foreach (var call in calls) await call();
    }

    // Calls into the page

    /// The page's answer to `script`, as JSON; null if the page isn't ready or the call failed.
    private async Task<JsonNode?> Evaluate(string script, string what)
    {
        if (!IsReady || WebPage.IsGone(core)) return null;
        try
        {
            var json = await core.ExecuteScriptAsync(script);
            return JsonNode.Parse(json);
        }
        catch (Exception e)
        {
            Log.Error($"Editor {what} failed: {e.Message}");
            return null;
        }
    }

    /// The editor's text right now (never debounced). Null if the page isn't ready or failed.
    public async Task<string?> CurrentCode() =>
        await Evaluate("window.opengrind.getCode()", "getCode") is JsonValue value && value.TryGetValue<string>(out var code) ? code : null;

    /// For a tour: puts the cursor at the end of the code and types `text` as a candidate does (only typing opens the Autocomplete list).
    /// The key is Ctrl+End: CodeMirror's Mod-ArrowDown is the Mac's alone, and with it the text was typed at the start.
    public async Task TourTypeAtEnd(string text) =>
        await Evaluate("(() => { const content = document.querySelector('.cm-content'); content.focus(); "
            + "content.dispatchEvent(new KeyboardEvent('keydown', {key: 'End', code: 'End', ctrlKey: true, bubbles: true, cancelable: true})); "
            + $"document.execCommand('insertText', false, {WebPage.JsString(text)}); return true; }})()", "type");

    /// Replaces the document (clears undo history). Later messages from the old document are dropped. `caret` says where the caret goes
    /// (`EditorCaret`); null, the top, as for the teacher's code.
    public async Task SetCode(string code, EditorCaret? caret = null)
    {
        if (!IsReady)
        {
            pending.Add(() => SetCode(code, caret));
            return;
        }
        if (await Evaluate($"window.opengrind.setCode({WebPage.JsString(code)}, {CaretOptions(caret)})", "setCode") is JsonValue value && value.TryGetValue<double>(out var version))
            gate.DocumentReplaced((int)version);
    }

    /// Replaces the document as one edit the person made, for Reset to starter code: Ctrl+Z brings the old code back, and the page sends its
    /// `change` as for typing.
    public void ReplaceCode(string code, EditorCaret? caret = null) => Call($"window.opengrind.replaceCode({WebPage.JsString(code)}, {CaretOptions(caret)})");

    /// `{caret}` as the page's `setCode` and `replaceCode` take it.
    private static string CaretOptions(EditorCaret? caret) => new JsonObject { ["caret"] = caret?.PageValue }.ToJsonString();

    // A project of several files

    /// Replaces everything with a project: one document per file, each with its own undo history. `starts`, each file's text when the
    /// room started, turns on the change marks and the diff. `caret` says where the caret goes in the active file (`EditorCaret`); null,
    /// the top, and no edit either way.
    public async Task OpenProject(Dictionary<string, string> files, string active, Dictionary<string, string>? starts = null, EditorCaret? caret = null)
    {
        if (!IsReady)
        {
            pending.Add(() => OpenProject(files, active, starts, caret));
            return;
        }
        var project = new EditorConfiguration.Project(files, active, starts).PageValue;
        var startsJson = project["starts"]?.ToJsonString() ?? "null";
        if (await Evaluate($"window.opengrind.openProject({project["files"]!.ToJsonString()}, {WebPage.JsString(active)}, {startsJson}, {CaretOptions(caret)})", "openProject") is JsonValue value
            && value.TryGetValue<double>(out var version))
            gate.DocumentReplaced((int)version);
    }

    /// Every file as the page has it now. Null if the page isn't ready or failed.
    public async Task<Dictionary<string, string>?> CurrentFiles()
    {
        if (await Evaluate("window.opengrind.getFiles()", "getFiles") is not JsonObject files) return null;
        var out_ = new Dictionary<string, string>();
        foreach (var (path, code) in files) if (code is JsonValue v && v.TryGetValue<string>(out var text)) out_[path] = text;
        return out_;
    }

    public void ShowFile(string path) => Call($"window.opengrind.showFile({WebPage.JsString(path)})");
    public void AddFile(string path, string code) => Call($"window.opengrind.addFile({WebPage.JsString(path)}, {WebPage.JsString(code)})");
    public void RemoveFile(string path) => Call($"window.opengrind.removeFile({WebPage.JsString(path)})");
    public void RenameFile(string from, string to) => Call($"window.opengrind.renameFile({WebPage.JsString(from)}, {WebPage.JsString(to)})");
    public void SetFileText(string path, string code) => Call($"window.opengrind.setFileText({WebPage.JsString(path)}, {WebPage.JsString(code)})");
    /// A file at a line, marked as an error, with the caret there: null is the single document.
    public void RevealLine(string? path, int line) => Call($"window.opengrind.revealLine({(path is null ? "null" : WebPage.JsString(path))}, {line})");
    /// Opens a file with whole lines selected and in view, for a citation the candidate clicked.
    public void SelectLines(string path, int first, int last) => Call($"window.opengrind.selectLines({WebPage.JsString(path)}, {first}, {last})");
    /// Opens a file with one Search view hit selected and in view. `Text` is the name that was there (Find usages, a jump): if edits moved
    /// it, the page selects its nearest occurrence instead.
    public void SelectMatch(string path, int line, int column, int length, string? text = null) =>
        Call($"window.opengrind.selectMatch({WebPage.JsString(path)}, {line}, {column}, {length}, {(text is null ? "null" : WebPage.JsString(text))})");
    /// The editor's find panel, as Ctrl+F in the editor opens it.
    public void OpenFind() => Call("window.opengrind.openFind()");
    /// Opens a file with the lines an assistant reply cited in view and tinted, for a citation the candidate clicked; no lines opens the file
    /// alone.
    public void RevealRange(string path, int? first, int? last) =>
        Call($"window.opengrind.revealRange({WebPage.JsString(path)}, {first?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "null"}, {last?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "null"})");
    /// The teacher points at lines: the file (null for a single document) comes forward with the lines in view and marked in the accent until
    /// the next lines or new code; no lines (`first` null) takes the mark away. The cursor and the focus stay.
    public void PointAt(string? path, int? first, int? last) =>
        Call($"window.opengrind.pointAt({(path is null ? "null" : WebPage.JsString(path))}, {first?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "null"}, {last?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "null"})");
    /// Shows a project file as formatted reading text, the HTML rendered from it, in place of its source while it is on screen; null shows its
    /// source again.
    public void SetPreview(string path, string? html) =>
        Call($"window.opengrind.setPreview({WebPage.JsString(path)}, {(html is null ? "null" : WebPage.JsString(html))})");
    /// A file's changes against its start, read-only, over the editor. `start` null for a file the person made; `deleted` for one they
    /// deleted, which the page no longer has.
    public void ShowDiff(string path, string? start, bool deleted)
    {
        var startJs = start is null ? "null" : WebPage.JsString(start);
        Call(deleted ? $"window.opengrind.showDiff({WebPage.JsString(path)}, {startJs}, null)" : $"window.opengrind.showDiff({WebPage.JsString(path)}, {startJs})");
    }
    public void CloseDiff() => Call("window.opengrind.closeDiff()");
    public void ClearErrorHighlights() => Call("window.opengrind.clearHighlights('error')");

    /// Names as links in a room with a file tree: Go to definition, Find usages, the count lines over classes and methods, Back and Forward,
    /// and the two items at the top of the editor's context menu.
    public void SetSymbols(bool enabled)
    {
        OffersSymbols = enabled;
        Call($"window.opengrind.setSymbols({(enabled ? "true" : "false")})");
    }
    /// Go to definition at the cursor, as F12 in the editor does.
    public void GoToDefinition() => Call("window.opengrind.goToDefinition()");
    /// Find usages at the cursor, as Shift+F12 in the editor does.
    public void FindUsages() => Call("window.opengrind.findUsages()");

    /// Syntax, indentation and comment rules for another language (the document is unchanged; `SetCode` follows with that language's draft).
    public void SetLanguage(CodeLanguage language) => Call($"window.opengrind.setLanguage({WebPage.JsString(RawEnum.Of(language))})");

    public void SetReadOnly(bool readOnly) => Call($"window.opengrind.setReadOnly({(readOnly ? "true" : "false")})");

    /// Theme, font size, Vim mode and Autocomplete from Settings, applied live; called again whenever the app switches between light and dark, so a theme
    /// that matches the app follows it.
    public void Apply(EditorSettings settings, bool appIsDark)
    {
        var theme = settings.Theme.Resolved(appIsDark);
        if (core is not null) WebPage.Appearance(core, theme == EditorTheme.Dark);
        Call($"window.opengrind.setTheme({WebPage.JsString(RawEnum.Of(theme))})");
        Call($"window.opengrind.setFontSize({settings.ClampedFontSize})");
        Call($"window.opengrind.setVimMode({(settings.VimMode ? "true" : "false")})");
        Call($"window.opengrind.setAutocomplete({(settings.Autocomplete ? "true" : "false")})");
        Call($"window.opengrind.setIndentSize({settings.ClampedIndentSize})");
    }

    /// The settings the page was last given, so a change of appearance can apply them again.
    public EditorSettings? Settings { get; set; }

    private void Restyle()
    {
        if (Settings is { } settings) Apply(settings, Palette.IsDark);
    }

    /// The colour theme's accent, live: the caret, current line, selection and marked lines. Both appearances go, so the page needs no word
    /// when the app switches between light and dark.
    public void SetAccent(ColorTheme theme) => Call($"window.opengrind.setAccent({theme.EditorAccent.ToJsonString()})");

    /// The page's theme and the editor's background ("dark, rgb(19, 20, 25)"), for the snapshot tour's log.
    public async Task<string> PageTheme()
    {
        if (!IsReady) return "not ready";
        var script = "(document.documentElement.dataset.theme || '?') + ', ' + getComputedStyle(document.querySelector('.cm-editor')).backgroundColor";
        return await Evaluate(script, "pageTheme") is JsonValue v && v.TryGetValue<string>(out var text) ? text : "unknown";
    }

    public void Focus()
    {
        WebView.Focus(FocusState.Programmatic);
        Call("window.opengrind.focus()");
    }

    /// The code is the person's to type: the editor takes the keyboard once the page is ready and on screen, whichever comes last. A room
    /// calls it as it opens; nothing happens if it never shows.
    public void FocusWhenReady()
    {
        wantsFocus = true;
        FocusIfWanted();
    }

    /// The room no longer wants the keyboard in the editor (the board came forward, a typed reply took it).
    public void CancelFocusWhenReady() => wantsFocus = false;

    private void FocusIfWanted()
    {
        if (!wantsFocus || !IsReady || !OnScreen()) return;
        wantsFocus = false;
        Focus();
    }

    /// In a window, with a size, and no hidden pane around it.
    private bool OnScreen()
    {
        if (WebView.XamlRoot is null || WebView.ActualWidth <= 0) return false;
        for (DependencyObject? node = WebView; node is not null; node = VisualTreeHelper.GetParent(node))
        {
            if (node is UIElement { Visibility: Visibility.Collapsed }) return false;
        }
        return true;
    }

    private void Call(string script)
    {
        // A room that has closed its page can still finish after it (the end of an interview makes the editor read-only): nothing is left to call.
        if (tornDown) return;
        if (!IsReady)
        {
            pending.Add(async () => await Evaluate(script, script[..Math.Min(40, script.Length)]));
            return;
        }
        _ = Evaluate(script, script[..Math.Min(40, script.Length)]);
    }

    /// Unhooks the page; call when the session is closed.
    public void TearDown()
    {
        tornDown = true;
        Palette.Changed -= Restyle;
        themeObserver?.Stop();
        OnEvent = null;
        Done();
        try { WebView.Close(); } catch { }
    }
}

public static class ColorThemeEditorAccent
{
    extension(ColorTheme theme)
    {
        /// What the editor page takes as the accent (`mac/editor/src/theme.js` `checkAccent`): for each appearance the colour of the caret and
        /// marks, of small text, and of the wash the page's see-through colours borrow from. The page works the rest out.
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

/// Holds the controller's web view on screen. Hidden rather than removed while another pane is shown, so the page is never reloaded; the
/// web view moves to the newest host, as the Mac's box does, so a room drawn again never shows two.
public sealed partial class EditorWebView : Grid
{
    public EditorWebView(EditorController controller)
    {
        var web = controller.WebView;
        if (web.Parent is Panel old) old.Children.Remove(web);
        else if (web.Parent is Border border) border.Child = null;
        Children.Add(web);
        if (controller.LoadProblem is { } problem) Children.Add(Problem(problem));
        controller.ReadyChanged += () =>
        {
            if (controller.LoadProblem is { } later && Children.Count == 1) Children.Add(Problem(later));
        };
    }

    private static FrameworkElement Problem(string text)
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
