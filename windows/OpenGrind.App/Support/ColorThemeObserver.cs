namespace OpenGrind.App;

/// Tells a web view's controller when the colour theme changes, so a page the app owns takes the new accent live. The
/// controllers (the editor's and the board's) own their web views for as long as a session, not as long as a screen, so they follow the theme
/// themselves instead of being told by whichever screen shows them.
///
/// The Mac's asks Observation; here the palette says when it was recoloured (`AppModel.ColorTheme` does that after it changes the theme), and
/// the theme is read then.
public sealed class ColorThemeObserver
{
    private readonly Action<ColorTheme> apply;
    private bool stopped;
    private ColorTheme last = ColorTheme.Current;

    /// `apply` is called with the new theme after each change, never with the one already on screen.
    public ColorThemeObserver(Action<ColorTheme> apply)
    {
        this.apply = apply;
        Palette.Changed += Changed;
    }

    public void Stop()
    {
        stopped = true;
        Palette.Changed -= Changed;
    }

    private void Changed()
    {
        if (stopped) return;
        var now = ColorTheme.Current;
        if (now == last) return;
        last = now;
        apply(now);
    }
}
