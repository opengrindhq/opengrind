using System.Text.Json;
using System.Text.Json.Nodes;
using OpenGrind.Core;

namespace OpenGrind.App;

/// A message the board page posts to `window.webkit.messageHandlers.opengrind` (docs/mac/modules/board.md § Messages to Swift). Parsing is
/// separate from the web view so the contract is unit-tested.
public abstract record BoardMessage
{
    private BoardMessage() { }

    public sealed record Ready : BoardMessage;
    /// The scene as `.excalidraw` JSON, debounced (500 ms, at least every 5 s while drawing).
    public sealed record Change(string Scene, int ElementCount) : BoardMessage;
    /// A picture for the models, sent once the board has been still for 2 s and only if it changed since the last one.
    public sealed record Snapshot(BoardSnapshot Picture) : BoardMessage;
    /// The candidate's first stroke, then at most one every 5 s.
    public sealed record Activity : BoardMessage;
    /// An uncaught page error, or a bad starting setting. Diagnostic only.
    public sealed record Error(string Message, string? Source, int? Line) : BoardMessage;
    /// The board engine's answer to a call that asked for it to be posted too (`formats/board.schema.json` response). The app
    /// awaits its calls, so it only names the message.
    public sealed record Board(string Id) : BoardMessage;

    /// Null for anything that isn't a well-formed message (an unknown type, a missing field, a picture that isn't base64 or is bigger than the
    /// models are promised): the controller logs and ignores it rather than guessing. (`init?(body:)` in Swift.)
    public static BoardMessage? Of(JsonElement body)
    {
        if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("type", out var typeValue) || typeValue.ValueKind != JsonValueKind.String) return null;
        int? Int(string key) => body.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out var d) ? (int)d : null;
        string? Str(string key) => body.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        switch (typeValue.GetString())
        {
            case "ready":
                return new Ready();
            case "change":
                return Str("scene") is { } scene && Int("elementCount") is { } changed ? new Change(scene, changed) : null;
            case "snapshot":
            {
                if (Str("png") is not { } base64 || Int("width") is not { } width || Int("height") is not { } height || Int("elementCount") is not { } count) return null;
                byte[] png;
                try { png = Convert.FromBase64String(base64); }
                catch (FormatException) { return null; }
                if (png.Length == 0 || width <= 0 || height <= 0 || Math.Max(width, height) > BoardSnapshot.MaxLongEdge || count < 0) return null;
                // A page from before the interviewer drew doesn't say; every picture was the candidate's.
                var byCandidate = !body.TryGetProperty("byCandidate", out var by) || by.ValueKind is not (JsonValueKind.True or JsonValueKind.False) || by.GetBoolean();
                // Likewise unsaid before the page counted; a count that makes no sense is no count.
                int? candidateElements = Int("candidateElements") is { } own && own >= 0 && own <= count ? own : null;
                return new Snapshot(new BoardSnapshot(png, width, height, count, byCandidate, candidateElements));
            }
            case "activity":
                return new Activity();
            case "board":
                return Str("id") is { } id ? new Board(id) : null;
            case "error":
                return new Error(Str("message") ?? "unknown error", Str("source"), Int("line"));
            default:
                return null;
        }
    }
}

/// The app's own Reduce animations, as `AppModel` last set it, for a board opened now.
public static class BoardMotion
{
    public static bool Reduced { get; set; }
}

/// What the board starts with, injected as `window.opengrindConfig` before the page's script runs, so the first frame already has the right
/// colours and drawing.
public sealed record BoardConfiguration
{
    /// A scene to open with (`.excalidraw` JSON): the demo's sample. Null for an empty board.
    public string? Scene { get; set; }
    public bool AppIsDark { get; set; }
    /// Room for the interview's floating dock over the board's bottom edge, in points.
    public double BottomInset { get; set; }
    /// What an empty board says.
    public BoardHint Hint { get; set; } = BoardHint.Interview("the interviewer");
    /// The app's colour theme as the page opens; `BoardController` sends the new one when it changes.
    public ColorTheme ColorTheme { get; set; } = ColorTheme.Current;
    /// The app's own Reduce animations as the page opens: figures then come in, change stage and leave without moving. Windows' own
    /// animation setting reaches the page by itself.
    public bool ReduceMotion { get; set; } = BoardMotion.Reduced;

    public string UserScriptSource
    {
        get
        {
            var json = new JsonObject
            {
                ["accent"] = ColorTheme.BoardAccent(),
                ["bottomInset"] = BottomInset,
                ["hint"] = new JsonObject { ["detail"] = Hint.Detail, ["title"] = Hint.Title },
                ["reduceMotion"] = ReduceMotion,
                ["theme"] = AppIsDark ? "dark" : "light",
            };
            if (Scene is not null) json["scene"] = Scene;
            return $"window.opengrindConfig = {json.ToJsonString()};";
        }
    }
}

public static class BoardBridgeExtensions
{
    extension(ColorTheme theme)
    {
        /// What the board page takes as the accent (`mac/board/src/accent.js` `checkAccent`): for each appearance, the colours its chrome and the
        /// interviewer's ink are made from. The page works the rest out.
        public JsonObject BoardAccent()
        {
            static JsonObject Tones(ColorTheme.Tones t) => new()
            {
                ["accent"] = t.Accent.Css, ["text"] = t.AccentText.Css, ["tint"] = t.AccentTint.Css, ["ring"] = t.AccentRing.Css,
                ["stroke"] = t.AccentStroke.Css,
            };
            return new JsonObject { ["dark"] = Tones(theme.Dark), ["light"] = Tones(theme.Light) };
        }
    }
}

/// The empty board's two lines.
public sealed record BoardHint(string Title, string Detail)
{
    public static BoardHint Interview(string interviewer) =>
        new("Whiteboard", $"Sketch arrays, trees and pointers. {interviewer} sees the board when you pause.");

    /// Learn: the mentor draws here too.
    public static BoardHint Learn(string mentor) =>
        new("Whiteboard", $"Sketch it out; {mentor} sees the board when you pause, and draws here too.");

    /// System design practice: draw the system, then compare it with the solution.
    public static readonly BoardHint SystemDesign =
        new("Whiteboard", "Draw the system: clients, services, stores and the lines between them. It's kept on this PC.");

    /// A system design session: the board is where the design goes.
    public static BoardHint DesignRoom(string with, bool learn) => new("Whiteboard", learn
        ? $"Draw the system here as you work it out; {with} sees it when you pause, and draws here too."
        : $"Draw the system: clients, services, stores and the lines between them. {with} sees it when you pause.");

    /// A Build round: the board is for the classes and how they connect, not arrays and pointers.
    public static BoardHint BuildRoom(string with, bool learn) => new("Whiteboard", learn
        ? $"Sketch the classes and the lines between them as you work it out; {with} sees it when you pause, and draws here too."
        : $"Sketch the classes, what each holds, and the lines between them. {with} sees the board when you pause.");

    public static readonly BoardHint Practice = new("Whiteboard", "Sketch arrays, trees and pointers. It's saved with the attempt.");
}
