namespace OpenGrind.App;

/// Scroll bars that stay out of the way: thin fading thumbs in every embedded CEF view unless the user requests permanent scrollbars.
public static class ScrollBars
{
    public enum Setting
    {
        Automatic,
        WhenScrolling,
        Always,
    }

    extension(Setting setting)
    {
        public bool OverridesNativeScrollers => false;
        public bool KeepsWebThumbsVisible => setting == Setting.Always;
    }

    public static Setting Of(bool? autoHides) => autoHides switch
    {
        true => Setting.WhenScrolling,
        false => Setting.Always,
        _ => Setting.Automatic,
    };

    public static string WebOptions(Setting setting) =>
        $"window.opengrindScrollbars = {{ always: {(setting.KeepsWebThumbsVisible ? "true" : "false")} }};";

    public static Setting Current
    {
        get
        {
            var gtkOverlay = Environment.GetEnvironmentVariable("GTK_OVERLAY_SCROLLING");
            if (gtkOverlay == "0") return Setting.Always;
            return Setting.WhenScrolling;
        }
    }

    public static string? WebScript => ReadWebScript();

    private static string? ReadWebScript()
    {
        try
        {
            var file = Path.Combine(AppContext.BaseDirectory, "Resources", "Editor", "scrollbars.js");
            return File.Exists(file) ? File.ReadAllText(file) : null;
        }
        catch (Exception e)
        {
            Log.Error($"Scroll bar script missing: Editor/scrollbars.js couldn't be read: {e.Message}");
            return null;
        }
    }
}
