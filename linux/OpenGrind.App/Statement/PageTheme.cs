using System.Globalization;
using Xilium.CefGlue.Avalonia;

namespace OpenGrind.App;

/// Live accent-theme injection into HTML pages via `<style id="og-theme">` without reloading the document.
public static class PageTheme
{
    public const string Slot = "<style id=\"og-theme\"></style>";

    public static string Fill(string html, string css)
    {
        var at = html.IndexOf(Slot, StringComparison.Ordinal);
        if (at < 0) return html;
        return string.Concat(html.AsSpan(0, at), $"<style id=\"og-theme\">{css}</style>", html.AsSpan(at + Slot.Length));
    }

    public static void Apply(string css, AvaloniaCefBrowser browser)
    {
        if (!browser.IsBrowserInitialized) return;
        css = WebPage.ForScheme(css, Palette.IsDark);
        var body = $"(() => {{ const style = document.getElementById('og-theme'); if (style) {{ style.textContent = {WebPage.JsString(css)}; }} }})();";
        try { browser.ExecuteJavaScript(body); }
        catch (Exception e) { Log.Error($"Colour theme not applied to a page: {e.Message}"); }
    }

    public static string Mixed(CSSColor color, string background, double fraction)
    {
        if (CSSColor.Parse(background) is not { } back) return color.Hex;
        int Channel(double top, double bottom) => (int)Math.Round((top * fraction + bottom * (1 - fraction)) * 255, MidpointRounding.AwayFromZero);
        return $"#{Channel(color.Red, back.Red):X2}{Channel(color.Green, back.Green):X2}{Channel(color.Blue, back.Blue):X2}";
    }

    public static string Rgba(CSSColor color, double alpha)
    {
        int Channel(double value) => (int)Math.Round(value * 255, MidpointRounding.AwayFromZero);
        return $"rgba({Channel(color.Red)}, {Channel(color.Green)}, {Channel(color.Blue)}, {alpha.ToString(CultureInfo.InvariantCulture)})";
    }
}

/// Keeps a CEF browser's theme slot synchronized with `ColorTheme.Current` across loads and live theme switches.
public sealed class PageThemeFollower
{
    private ColorTheme? applied;
    private ColorTheme? wanted;

    public bool IsLoading { get; set; }

    public void Loaded(ColorTheme theme)
    {
        applied = theme;
        wanted = theme;
    }

    public void Follow(ColorTheme theme, AvaloniaCefBrowser browser, Func<ColorTheme, string> css)
    {
        wanted = theme;
        Sync(browser, css);
    }

    public void Sync(AvaloniaCefBrowser browser, Func<ColorTheme, string> css)
    {
        if (wanted is not { } theme || applied == theme || IsLoading) return;
        applied = theme;
        PageTheme.Apply(css(theme), browser);
    }
}
