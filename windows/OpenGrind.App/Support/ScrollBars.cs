// Ported in part: the web views' thumbs and the system's setting. The Mac replaces macOS's own scroller style for the process (`applyAtLaunch`); Windows'
// scroll bars already hide until they are used, as the person's own Settings ask, so there is nothing to override.
#if !OG_PURE
using Microsoft.Web.WebView2.Core;
#endif

namespace OpenGrind.App;

/// Scroll bars that stay out of the way: thin fading thumbs in every web view, unless the person asked Windows to always show scroll bars (Settings ▸
/// Accessibility ▸ Visual effects ▸ Always show scroll bars), which is kept everywhere (docs/mac/ui.md § Scroll bars).
public static class ScrollBars
{
    /// How the system draws scroll bars.
    public enum Setting
    {
        /// No answer from the system: read as the default.
        Automatic,
        /// Hidden until used (Windows' default).
        WhenScrolling,
        Always,
    }

    extension(Setting setting)
    {
        /// Whether the app replaces this setting with "When scrolling" for itself. Never on Windows: its native scroll bars follow the system.
        public bool OverridesNativeScrollers => false;

        /// Whether the web views' thumbs stay visible instead of fading.
        public bool KeepsWebThumbsVisible => setting == Setting.Always;
    }

    /// The system's answer: `autoHides` is Windows' "Always show scroll bars" switched off.
    public static Setting Of(bool? autoHides) => autoHides switch { true => Setting.WhenScrolling, false => Setting.Always, _ => Setting.Automatic };

    /// The script that hands the setting to `scrollbars.js`.
    public static string WebOptions(Setting setting) => $"window.opengrindScrollbars = {{ always: {(setting.KeepsWebThumbsVisible ? "true" : "false")} }};";

#if !OG_PURE
    /// The setting as the app finds it now.
    public static Setting Current
    {
        get
        {
            try { return Of(new Windows.UI.ViewManagement.UISettings().AutoHideScrollBars); }
            catch { return Setting.Automatic; }
        }
    }

    /// Adds the fading thumbs (`Editor/scrollbars.js`, built from editor/src/scrollbars.js) to a web view. Every web view the app owns takes them this
    /// way: the editor and the board. They run before the page draws, so the first frame already has thin bars.
    public static async Task AddWebThumbs(CoreWebView2 core)
    {
        if (WebScript is not { } script) return;
        await core.AddScriptToExecuteOnDocumentCreatedAsync(WebOptions(Current));
        await core.AddScriptToExecuteOnDocumentCreatedAsync(script);
    }

    private static readonly string? WebScript = ReadWebScript();

    private static string? ReadWebScript()
    {
        try { return File.ReadAllText(System.IO.Path.Combine(EditorController.PageFolder, "scrollbars.js")); }
        catch (Exception e)
        {
            Log.Error($"Scroll bar script missing: Editor/scrollbars.js couldn't be read: {e.Message}");
            return null;
        }
    }
#endif
}
