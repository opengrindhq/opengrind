using System.Globalization;
using Microsoft.UI.Xaml.Controls;

namespace OpenGrind.App;

/// How the colour theme reaches the pages the app builds as text and loads whole (the statement, the Learn, Build and
/// approach chapters). Such a page has an empty `<style id="og-theme">` in its head, `Slot`; the theme's accent goes into it when the page
/// loads, and again, by a script of the app's own (the page runs none), when the theme changes under an open page. The page's HTML does
/// not hold the theme, so the web view can tell "a different page" from "the same page in another theme" and only reloads for the first:
/// a change of theme keeps the scroll position, a selection, a measured height.
public static class PageTheme
{
    public const string Slot = "<style id=\"og-theme\"></style>";

    /// `html` with `css` in the slot (a page with no slot comes back as it is).
    public static string Fill(string html, string css)
    {
        var at = html.IndexOf(Slot, StringComparison.Ordinal);
        if (at < 0) return html;
        return string.Concat(html.AsSpan(0, at), $"<style id=\"og-theme\">{css}</style>", html.AsSpan(at + Slot.Length));
    }

    /// The slot's content, replaced in a loaded page.
    public static async void Apply(string css, WebView2 webView)
    {
        if (webView.CoreWebView2 is not { } core) return;
        css = WebPage.ForScheme(css, Palette.IsDark);
        var body = $"(() => {{ const style = document.getElementById('og-theme'); if (style) {{ style.textContent = {WebPage.JsString(css)}; }} }})();";
        try { await core.ExecuteScriptAsync(body); }
        catch (Exception e) { Log.Error($"Colour theme not applied to a page: {e.Message}"); }
    }

    /// `color` laid `fraction` thick over `background` (a `#RRGGBB`), as an opaque `#RRGGBB`.
    public static string Mixed(CSSColor color, string background, double fraction)
    {
        if (CSSColor.Parse(background) is not { } back) return color.Hex;
        int Channel(double top, double bottom) => (int)Math.Round((top * fraction + bottom * (1 - fraction)) * 255, MidpointRounding.AwayFromZero);
        return $"#{Channel(color.Red, back.Red):X2}{Channel(color.Green, back.Green):X2}{Channel(color.Blue, back.Blue):X2}";
    }

    /// `color` with another alpha, as CSS.
    public static string Rgba(CSSColor color, double alpha)
    {
        int Channel(double value) => (int)Math.Round(value * 255, MidpointRounding.AwayFromZero);
        return $"rgba({Channel(color.Red)}, {Channel(color.Green)}, {Channel(color.Blue)}, {alpha.ToString(CultureInfo.InvariantCulture)})";
    }
}

/// Keeps a web view's theme in step with the one the app wants, through loads and changes: a page that is still loading is given its
/// theme as it loads (`Fill`) and checked again when it has loaded, so a change that came while it loaded isn't lost.
public sealed class PageThemeFollower
{
    private ColorTheme? applied;
    private ColorTheme? wanted;
    /// The page in the view has finished loading (WebView2 has no `isLoading` to ask).
    public bool IsLoading { get; set; }

    /// The page was loaded with `theme` in its slot.
    public void Loaded(ColorTheme theme)
    {
        applied = theme;
        wanted = theme;
    }

    /// The app wants `theme` on the page: put into the open page now, or when it has loaded.
    public void Follow(ColorTheme theme, WebView2 webView, Func<ColorTheme, string> css)
    {
        wanted = theme;
        Sync(webView, css);
    }

    /// Puts the wanted theme into the page when it isn't there already and the page is up.
    public void Sync(WebView2 webView, Func<ColorTheme, string> css)
    {
        if (wanted is not { } theme || applied == theme || IsLoading) return;
        applied = theme;
        PageTheme.Apply(css(theme), webView);
    }
}
