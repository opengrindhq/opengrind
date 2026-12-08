using System.Text.Json;
using System.Text.Json.Nodes;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A message the editor page posts to `window.webkit.messageHandlers.opengrind` (docs/mac/modules/editor.md § Messages to Swift). Parsing is
/// separate from the web view so the contract is unit-tested.
public abstract record EditorMessage
{
    public sealed record Ready : EditorMessage;
    /// The candidate edited; debounced by the page (300 ms, at least every 2 s while typing). `Path` is the file, in a project.
    public sealed record Change(string Code, int Version, string? Path = null) : EditorMessage;
    /// The candidate's first edit, then at most once per 5 s.
    public sealed record Activity : EditorMessage;
    /// 1-based line and column, and the selection's first and last line while it spans text.
    public sealed record Cursor(int Line, int Column, string? Path = null, EditorLines? Lines = null) : EditorMessage;
    /// Ctrl+Enter in the editor, with the exact text to run.
    public sealed record Run(string Code, int Version, string? Path = null) : EditorMessage;
    /// The candidate pasted `Text`; the document now reads `Code`. Sent in place of the `change` the paste would have made.
    public sealed record Paste(string Text, string Code, int Version, string? Path = null) : EditorMessage;
    /// A file read as formatted text showed its source on the page's own account (Ctrl+F pressed in the reading text).
    public sealed record SourceShown(string Path) : EditorMessage;
    /// Go to definition chose a declaration: where it is, its name's length, and where the jump left from.
    public sealed record Definition(CodePlace To, int Length, CodePlace From) : EditorMessage;
    /// Find usages: the name, and every use the page found.
    public sealed record Usages(string Name, List<ProjectSearch.Usage> Found) : EditorMessage;
    /// Back (Ctrl+-) or Forward (Ctrl+Shift+-) pressed in the editor.
    public sealed record History(bool Back) : EditorMessage;
    /// Revert was pressed in a file's diff: the app asks first, then puts the file back as it started.
    public sealed record RevertRequested(string Path) : EditorMessage;
    /// A file's diff closed, on the page's own account or the app's.
    public sealed record DiffClosed(string Path) : EditorMessage;
    /// An uncaught page error. Diagnostic only.
    public sealed record Error(string Message, string? Source, int? Line) : EditorMessage;

    /// Null for anything that isn't a well-formed message (a newer page's message type, a missing field): the bridge logs and ignores it
    /// rather than guessing. (`init?(body:)` in Swift.)
    public static EditorMessage? Of(JsonElement body)
    {
        if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("type", out var typeValue) || typeValue.ValueKind != JsonValueKind.String) return null;
        int? Int(string key) => body.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out var d) ? (int)d : null;
        string? Str(string key) => body.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        var path = Str("path");
        switch (typeValue.GetString())
        {
            case "ready":
                return new Ready();
            case "change":
                return Str("code") is { } code && Int("version") is { } version ? new Change(code, version, path) : null;
            case "activity":
                return new Activity();
            case "cursor":
                var lines = Int("firstLine") is { } first && Int("lastLine") is { } last ? new EditorLines(first, last) : null;
                return Int("line") is { } line && Int("column") is { } column ? new Cursor(line, column, path, lines) : null;
            case "run":
                return Str("code") is { } runCode && Int("version") is { } runVersion ? new Run(runCode, runVersion, path) : null;
            case "paste":
                return Str("text") is { } text && Str("code") is { } pasteCode && Int("version") is { } pasteVersion ? new Paste(text, pasteCode, pasteVersion, path) : null;
            case "source":
                return path is { } shown ? new SourceShown(shown) : null;
            case "definition":
                static CodePlace? Place(JsonElement o)
                {
                    if (o.ValueKind != JsonValueKind.Object) return null;
                    int? N(string key) => o.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out var d) ? (int)d : null;
                    var p = o.TryGetProperty("path", out var pv) && pv.ValueKind == JsonValueKind.String ? pv.GetString() : null;
                    var name = o.TryGetProperty("name", out var nv) && nv.ValueKind == JsonValueKind.String ? nv.GetString() : null;
                    return p is { } && N("line") is { } l && N("column") is { } c ? new CodePlace(p, l, c, name) : null;
                }
                return Place(body) is { } to && Int("length") is { } length && body.TryGetProperty("from", out var fromValue) && Place(fromValue) is { } from
                    ? new Definition(to, length, from) : null;
            case "usages":
                if (Str("name") is not { } name || !body.TryGetProperty("hits", out var hits) || hits.ValueKind != JsonValueKind.Array) return null;
                var found = new List<ProjectSearch.Usage>();
                foreach (var hit in hits.EnumerateArray())
                {
                    if (hit.ValueKind != JsonValueKind.Object) continue;
                    int? H(string key) => hit.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out var d) ? (int)d : null;
                    string? S(string key) => hit.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
                    if (S("path") is { } hitPath && H("line") is { } hitLine && H("column") is { } hitColumn && H("length") is { } hitLength && S("text") is { } hitText)
                        found.Add(new ProjectSearch.Usage(hitPath, hitLine, hitColumn, hitLength, hitText));
                }
                return new Usages(name, found);
            case "back":
            case "forward":
                return new History(typeValue.GetString() == "back");
            case "revert":
                return path is { } reverted ? new RevertRequested(reverted) : null;
            case "diffClosed":
                return path is { } closed ? new DiffClosed(closed) : null;
            case "error":
                return new Error(Str("message") ?? "unknown error", Str("source"), Int("line"));
            default:
                return null;
        }
    }
}

/// Where the caret goes when the editor is given code (the page's `caret.js`).
public abstract record EditorCaret
{
    /// A fresh starter: in the first empty function body, at its indentation; Python's `pass`, selected; SQL's end.
    public sealed record Start : EditorCaret;
    /// Code of the person's own, met again: its end.
    public sealed record End : EditorCaret;
    /// Where they left it, 1-based.
    public sealed record At(int Line, int Column) : EditorCaret;

    /// As the page takes it: `"start"`, `"end"` or `{line, column}`.
    public JsonNode PageValue => this switch
    {
        Start => JsonValue.Create("start"),
        End => JsonValue.Create("end"),
        At at => new JsonObject { ["line"] = at.Line, ["column"] = at.Column },
        _ => throw new InvalidOperationException(),
    };
}

/// The first and last line of the editor's selection, 1-based, while it spans text (the page's `selectedLines`).
public sealed record EditorLines(int First, int Last);

/// Drops editor messages that were in flight when the app replaced the document.
///
/// `setCode` returns the document's new version and never posts a `change`; a `change` (or a `run`) already on its way carries a lower
/// version and describes the old document. Applying it would put the previous text back in the engine's mirror (docs/mac/modules/editor.md
/// § Versions).
public sealed record EditorVersionGate
{
    /// The version the last `setCode` returned; 0 for the page's starting document.
    public int Floor { get; private set; }

    public void DocumentReplaced(int version) => Floor = Math.Max(Floor, version);

    public bool Accepts(int version) => version >= Floor;
}

/// What the editor starts with, injected as `window.opengrindConfig` before the page's script runs, so the first frame already has the right
/// code, theme and font (no flash of an empty editor).
public sealed record EditorConfiguration(string Code, CodeLanguage Language, EditorSettings Settings)
{
    /// A project's files and the one to show. The page then shows that instead of `code`.
    /// `Starts`: each file's text when the room started, for the page's change marks and diff; null marks nothing.
    public sealed record Project(Dictionary<string, string> Files, string Active, Dictionary<string, string>? Starts = null)
    {
        /// Sorted, so the same project always gives the same page.
        public JsonObject PageValue
        {
            get
            {
                var value = new JsonObject { ["files"] = PageFiles(Files), ["active"] = Active };
                if (Starts is not null) value["starts"] = PageFiles(Starts);
                return value;
            }
        }

        /// Files as the page takes them: `{path, code}`, by path.
        public static JsonArray PageFiles(Dictionary<string, string> files) =>
            new([.. files.Keys.Order(StringComparer.Ordinal).Select(path => (JsonNode)new JsonObject { ["path"] = path, ["code"] = files[path] })]);
    }

    public bool ReadOnly { get; init; }
    /// Whether the app is dark as the room opens, for a theme that matches the app.
    public bool AppIsDark { get; init; }
    public Project? ProjectFiles { get; init; }
    /// The colour theme's accent as the page opens, as `ColorTheme.EditorAccent` gives it; `EditorController` sends the new
    /// one when it changes. (The Mac keeps the theme itself here; its colours are app-side types on Windows, which the tests don't build.)
    public JsonObject? Accent { get; init; }
    /// Where the caret starts in `code`; null, the top.
    public EditorCaret? Caret { get; init; }

    /// The JavaScript that defines `window.opengrindConfig`. JSON is valid JavaScript, and the serializer escapes the code safely (quotes,
    /// backslashes, backticks, newlines, and `<` so a `</script>` in the code can't end anything).
    public string UserScriptSource
    {
        get
        {
            var theme = Settings.Theme.Resolved(AppIsDark);
            var sorted = new SortedDictionary<string, JsonNode?>(StringComparer.Ordinal)
            {
                ["code"] = Code,
                ["language"] = RawEnum.Of(Language),
                ["theme"] = RawEnum.Of(theme),
                ["fontSize"] = Settings.ClampedFontSize,
                ["vimMode"] = Settings.VimMode,
                ["autocomplete"] = Settings.Autocomplete,
                ["indentSize"] = Settings.ClampedIndentSize,
                ["readOnly"] = ReadOnly,
            };
            if (Accent is not null) sorted["accent"] = Accent.DeepClone();
            if (ProjectFiles is not null) sorted["project"] = ProjectFiles.PageValue;
            if (Caret is not null) sorted["caret"] = Caret.PageValue;
            var json = new JsonObject();
            foreach (var (key, value) in sorted) json[key] = value;
            return $"window.opengrindConfig = {json.ToJsonString()};";
        }
    }
}
