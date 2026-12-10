using Avalonia.Input;

namespace OpenGrind.App;

/// The room's keyboard shortcuts passed from embedded CEF pages (CodeMirror/Excalidraw) to the Avalonia window,
/// and the right-click context-menu allow/deny rules.
public static class RoomKeys
{
    /// Physical key codes (always paired with Ctrl, plus optional `alt+` / `shift+` prefixes) forwarded to the app.
    public static readonly string[] Names =
    [
        "KeyP", "shift+KeyF", "KeyL", "KeyK", "shift+KeyS", "Digit1", "Digit2", "Period", "alt+KeyI", "alt+Period", "alt+Comma", "KeyJ",
        "KeyM", "shift+KeyC", "shift+KeyD", "KeyT",
    ];

    /// Page script injected into embedded editor/board views to forward room shortcuts to the host app.
    public static readonly string Script = $$"""
        (() => {
          const keys = new Set([{{string.Join(", ", Names.Select(name => $"\"{name}\""))}}]);
          window.addEventListener("keydown", (event) => {
            if (!event.ctrlKey || event.metaKey || event.isComposing) return;
            const key = (event.altKey ? "alt+" : "") + (event.shiftKey ? "shift+" : "") + event.code;
            if (!keys.has(key)) return;
            event.preventDefault();
            event.stopImmediatePropagation();
            if (!event.repeat) window.webkit?.messageHandlers?.opengrindRoomKey?.postMessage(key);
          }, { capture: true });
        })();
        """;

    /// Parses a room-key name into its Avalonia `Key` and modifiers (in addition to Ctrl).
    public static (Key Key, bool Alt, bool Shift)? Parse(string name)
    {
        var alt = false;
        var shift = false;
        if (name.StartsWith("alt+", StringComparison.Ordinal)) { alt = true; name = name[4..]; }
        if (name.StartsWith("shift+", StringComparison.Ordinal)) { shift = true; name = name[6..]; }
        Key? key = name switch
        {
            "Period" => Key.OemPeriod,
            "Comma" => Key.OemComma,
            ['D', 'i', 'g', 'i', 't', var d] when d is >= '0' and <= '9' => Key.D0 + (d - '0'),
            ['K', 'e', 'y', var c] when c is >= 'A' and <= 'Z' => Key.A + (c - 'A'),
            _ => null,
        };
        return key is { } k ? (k, alt, shift) : null;
    }
}

/// What a web page's right-click context menu keeps: strips browser chrome items (Back, Reload, Save, Print, Inspect)
/// and restricts the editor menu to Cut, Copy, Paste, and Select all, without leaving leading, trailing, or doubled separators.
public static class WebMenu
{
    private static readonly HashSet<string> Browser = new(StringComparer.OrdinalIgnoreCase)
    {
        "back", "forward", "reload", "inspectElement", "viewSource", "saveAs", "savePageAs", "print", "share", "webCapture", "screenshot",
    };

    private static readonly HashSet<string> Editor = new(StringComparer.OrdinalIgnoreCase) { "cut", "copy", "paste", "selectAll" };

    public static List<int> Keep(IReadOnlyList<string?> names, bool editor)
    {
        var kept = new List<int>();
        var lastWasSeparator = true;
        for (var i = 0; i < names.Count; i++)
        {
            var name = names[i];
            var separator = string.IsNullOrEmpty(name);
            if (separator)
            {
                if (lastWasSeparator) continue;
                kept.Add(i);
                lastWasSeparator = true;
                continue;
            }
            if (editor ? !Editor.Contains(name!) : Browser.Contains(name!)) continue;
            kept.Add(i);
            lastWasSeparator = false;
        }
        if (kept.Count > 0 && string.IsNullOrEmpty(names[kept[^1]])) kept.RemoveAt(kept.Count - 1);
        return kept;
    }
}
