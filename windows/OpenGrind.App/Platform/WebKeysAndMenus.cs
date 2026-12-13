namespace OpenGrind.App;

/// The room's keys the editor's page passes to the window, and what its right-click menu keeps. Plain text and numbers, so the tables are tested
/// on any machine (`OG_PURE`); `EditorController` and `WebPage` turn them into WinUI keys and menu items.
public static class RoomKeys
{
    /// The keys, named by `code` (the physical key, because Shift changes `key`), with `alt+` and `shift+` in front: always with Ctrl. They are
    /// the room's menu keys, so Ctrl+Enter (the page's own `run`) and Ctrl+[ (the editor's outdent, the Mac's ⌘[ being Back there) are left out:
    ///   Ctrl+P Go to file, Ctrl+Shift+F Search, Ctrl+L and Ctrl+K a Codebase room's selected lines, Ctrl+Shift+S the problem,
    ///   Ctrl+1 and Ctrl+2 code and board, Ctrl+. finish, Ctrl+Alt+I the assistant, Ctrl+Alt+. and Ctrl+Alt+, a lesson's speed, Ctrl+J the results,
    ///   Ctrl+M mute (the editor's own Ctrl+M switches Tab to move focus), Ctrl+Shift+C captions, Ctrl+Shift+D the debug drawer, Ctrl+T the transcript, Ctrl+Alt+L the theme
    ///   (the editor's own Ctrl+Shift+L selects every match, so the theme takes Alt).
    public static readonly string[] Names =
    [
        "KeyP", "shift+KeyF", "KeyL", "KeyK", "shift+KeyS", "Digit1", "Digit2", "Period", "alt+KeyI", "alt+Period", "alt+Comma", "KeyJ",
        "KeyM", "shift+KeyC", "shift+KeyD", "KeyT", "alt+KeyL",
    ];

    /// The page script that passes them on and keeps them from the editor.
    public static readonly string Script = $$"""
        (() => {
          const keys = new Set([{{string.Join(", ", Names.Select(name => $"\"{name}\""))}}]);
          window.addEventListener("keydown", (event) => {
            if (!event.ctrlKey || event.metaKey || event.isComposing) return;
            const key = (event.altKey ? "alt+" : "") + (event.shiftKey ? "shift+" : "") + event.code;
            if (!keys.has(key)) return;
            event.preventDefault();
            event.stopImmediatePropagation();
            if (!event.repeat) window.chrome.webview.postMessage({ name: "opengrindRoomKey", body: key });
          }, { capture: true });
        })();
        """;

    /// A name's Windows virtual-key code and its modifiers besides Ctrl, as the window's accelerator has them; null for a name that isn't a key.
    public static (int VirtualKey, bool Alt, bool Shift)? Parse(string name)
    {
        var alt = false;
        var shift = false;
        if (name.StartsWith("alt+", StringComparison.Ordinal)) { alt = true; name = name[4..]; }
        if (name.StartsWith("shift+", StringComparison.Ordinal)) { shift = true; name = name[6..]; }
        int? key = name switch
        {
            "Period" => 190,
            "Comma" => 188,
            ['D', 'i', 'g', 'i', 't', var d] when d is >= '0' and <= '9' => 0x30 + (d - '0'),
            ['K', 'e', 'y', var c] when c is >= 'A' and <= 'Z' => 0x41 + (c - 'A'),
            _ => null,
        };
        return key is { } k ? (k, alt, shift) : null;
    }
}

/// What a page's right-click menu keeps. WebView2's default menu is the browser's: Back, Reload, Save as, Print, Inspect. Those do nothing for
/// a page the app draws, or break it (Reload loses a board).
public static class WebMenu
{
    /// A page's menu items that never stay, by WebView2's names for them.
    private static readonly HashSet<string> Browser = new(StringComparer.OrdinalIgnoreCase)
    {
        "back", "forward", "reload", "inspectElement", "viewSource", "saveAs", "savePageAs", "print", "share", "webCapture", "screenshot",
    };

    /// The editor's menu: only these.
    private static readonly HashSet<string> Editor = new(StringComparer.OrdinalIgnoreCase) { "cut", "copy", "paste", "selectAll" };

    /// The items to keep, by position, from a menu given as each item's name (null for a separator or a submenu's own name): the browser's
    /// items dropped, or, for the editor, everything but Cut, Copy, Paste and Select all. No separator is left first, last or doubled.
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
