// Ported whole: the session kinds' words, symbols and the setup's picker, a tile's content and the question page's start strip. Under OG_PURE
// (OpenGrind.App.Tests) only the kinds' words and symbols are compiled.
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
#endif
using OpenGrind.Session;

namespace OpenGrind.App;

/// Learn, Practice or Interview: the symbol, the name and a few words about each.
public static class SessionKindTiles
{
    public static string Symbol(SessionKind kind) => kind switch
    {
        SessionKind.Learn => "graduationcap",
        SessionKind.Interview => "person.wave.2",
        SessionKind.Practice => "pencil.and.scribble",
        _ => "sparkles",
    };

    public static string Title(SessionKind kind) => kind switch
    {
        SessionKind.Learn => "Learn",
        SessionKind.Interview => "Interview",
        SessionKind.Practice => "Practice",
        _ => "Help",
    };

    /// A system design question has no tests, so its Practice is the board alone.
    public static string Detail(SessionKind kind, string interviewer, bool design = false) => kind switch
    {
        SessionKind.Learn => "With a mentor, at your pace",
        SessionKind.Interview => $"{interviewer} asks and reports",
        SessionKind.Practice => design ? "Just you and the board, no AI" : "Just you and the tests, no AI",
        _ => "A mentor on your attempt",
    };

#if !OG_PURE
    /// The setup's picker (the Mac's `SessionKindTiles` view): a tile per room in one row, the chosen one with an accent rim and a soft halo. With
    /// only one room there is nothing to choose, so no tiles.
    public static FrameworkElement? Picker(SessionKind selection, string interviewer, List<SessionKind> kinds, Action<SessionKind> choose,
        SessionTileContent.Layout layout = SessionTileContent.Layout.Stacked, Func<SessionKind, string?>? detail = null, Func<SessionKind, string?>? unavailable = null)
    {
        if (kinds.Count <= 1) return null;
        var row = new Grid { ColumnSpacing = 8 };
        for (var i = 0; i < kinds.Count; i++)
        {
            var kind = kinds[i];
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var tile = ChoiceTile.Make(
                SessionTileContent.Make(kind, null, detail?.Invoke(kind) ?? Detail(kind, interviewer), layout, kind == selection ? SessionTileContent.Tone.Accented : SessionTileContent.Tone.Plain),
                kind == selection, unavailable?.Invoke(kind), () => choose(kind), Title(kind),
                new Thickness(layout == SessionTileContent.Layout.Inline ? 12 : 14, layout == SessionTileContent.Layout.Inline ? 10 : 12,
                    layout == SessionTileContent.Layout.Inline ? 12 : 14, layout == SessionTileContent.Layout.Inline ? 10 : 12));
            Grid.SetColumn(tile, i);
            row.Children.Add(tile);
        }
        return row;
    }
#endif
}

#if !OG_PURE
/// A tile to choose: the panel's colour, a hairline that darkens under the pointer, and when chosen an accent rim with a soft accent halo
/// around it. Off, it fades and says why. The setup's session and format tiles.
public static class ChoiceTile
{
    public static FrameworkElement Make(FrameworkElement content, bool selected, string? unavailable, Action choose, string name, Thickness padding)
    {
        var enabled = unavailable is null;
        content.Margin = padding;
        content.HorizontalAlignment = HorizontalAlignment.Left;
        content.VerticalAlignment = VerticalAlignment.Top;
        var radius = SessionTileContent.Radius;
        var rim = new Border
        {
            CornerRadius = new CornerRadius(radius), Background = Palette.Panel, BorderThickness = new Thickness(selected ? 1.5 : 1),
            BorderBrush = selected ? Palette.AccentColor : Palette.Line2, Child = content,
        };
        // The halo: the accent's tint four points out from the tile.
        var halo = new Border
        {
            CornerRadius = new CornerRadius(radius + 4), Margin = new Thickness(-4), Background = selected ? Palette.AccentTint : null, IsHitTestVisible = false,
        };
        var face = new Grid();
        face.Children.Add(halo);
        face.Children.Add(rim);
        var button = new PlainButton { Content = face, IsEnabled = enabled, Opacity = enabled ? 1 : 0.45 };
        button.Click += (_, _) => choose();
        button.Help(unavailable ?? name);
        AutomationProperties.SetName(button, name);
        if (selected) AutomationProperties.SetItemStatus(button, "Selected");
        Hover.Track(button, (hovering, pressed) =>
        {
            if (!selected) rim.BorderBrush = hovering && enabled ? Palette.Glyph3 : Palette.Line2;
            Motion.SpringScale(button, pressed ? 0.98f : 1f);
        });
        return button;
    }
}

/// What a session tile looks like inside, shared by the setup's picker and the question page's start strip: the corner, the symbol chip,
/// the name and the one-liner. The strip sets them in a row.
public static class SessionTileContent
{
    public enum Layout { Stacked, Inline }
    /// Quiet; the accent on the symbol alone; or white on the accent fill.
    public enum Tone { Plain, Accented, OnAccent }

    public const double Radius = 10;

    public static FrameworkElement Make(SessionKind kind, string? title, string detail, Layout layout, Tone tone, UIElement? accessory = null)
    {
        var glyph = Ui.Image(SessionKindTiles.Symbol(kind), 15, tone == Tone.Plain ? Palette.Label2 : tone == Tone.Accented ? Palette.AccentText : Palette.OnAccent);
        var chip = new Border
        {
            Width = 30, Height = 30, CornerRadius = new CornerRadius(8), Child = glyph, VerticalAlignment = VerticalAlignment.Center,
            Background = tone == Tone.Plain ? Palette.Raised : tone == Tone.Accented ? Palette.AccentTint : Palette.Faded(Palette.OnAccent, 0.2),
        };
        var name = Ui.Text(title ?? SessionKindTiles.Title(kind), 13, tone == Tone.OnAccent ? Palette.OnAccent : Palette.Label, FontWeights.SemiBold);
        name.VerticalAlignment = VerticalAlignment.Center;
        var head = Ui.Row(7, name);
        if (accessory is FrameworkElement a)
        {
            a.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(a);
        }
        var line = Ui.Text(detail, 11.5, tone == Tone.OnAccent ? Palette.Faded(Palette.OnAccent, 0.9) : Palette.Label3);
        line.TextWrapping = TextWrapping.Wrap;
        line.MaxLines = 2;
        line.TextTrimming = TextTrimming.CharacterEllipsis;
        var words = Ui.Column(layout == Layout.Stacked ? 2 : 1, head, line);
        words.VerticalAlignment = VerticalAlignment.Center;
        if (layout == Layout.Stacked)
        {
            chip.Margin = new Thickness(0, 0, 0, 8);
            chip.HorizontalAlignment = HorizontalAlignment.Left;
            return Ui.Column(2, chip, words);
        }
        // A grid, not a row: the words get the tile's width left of the chip, so a long line wraps to its second line instead of being cut.
        var inline = new Grid { ColumnSpacing = 10 };
        inline.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inline.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        inline.Children.Add(chip);
        Grid.SetColumn(words, 1);
        inline.Children.Add(words);
        return inline;
    }
}

/// The ways into a question, as tiles under its title: Learn, Practice, Interview, in that order, only the ones it has.
/// Practice is the filled one and the default; the other two are plain tiles whose symbol alone carries the accent, so they read as
/// choices and not as switched off. Under them, when something would help the person's next step, one quiet line says so (`StartNudge`)
/// and the tile it points at gets an accent rim.
public sealed partial class SessionStartStrip : UserControl
{
    private const double StripWidth = 720;
    private const double Gap = 8;

    public SessionStartStrip(List<SessionKind> kinds, string interviewer, Action<SessionKind> start, bool design = false, string practiceTitle = "Practice",
        string? practiceDetail = null, bool practiceIsOpening = false, StartNudge.Line? nudge = null, Func<SessionKind, string?>? help = null,
        bool isEnabled = true)
    {
        // Three columns of the strip's width, so a question with two rooms has two tiles of the same size, not two wide ones.
        var tile = (StripWidth - 2 * Gap) / 3;
        var row = new Grid { ColumnSpacing = Gap, HorizontalAlignment = HorizontalAlignment.Left, Width = tile * kinds.Count + Gap * Math.Max(kinds.Count - 1, 0) };
        for (var i = 0; i < kinds.Count; i++)
        {
            var kind = kinds[i];
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var detail = kind == SessionKind.Practice && practiceDetail is not null ? practiceDetail : SessionKindTiles.Detail(kind, interviewer, design);
            var action = new ActionTile(kind, kind == SessionKind.Practice ? practiceTitle : null, detail, kind == SessionKind.Practice && practiceIsOpening,
                nudge?.Kind == kind && kind != SessionKind.Practice, help?.Invoke(kind) ?? detail, () => start(kind)) { IsEnabled = isEnabled };
            Grid.SetColumn(action, i);
            row.Children.Add(action);
        }
        var column = Ui.Column(9, row);
        if (nudge is not null) column.Children.Add(NudgeLine(nudge));
        column.MaxWidth = StripWidth;
        column.HorizontalAlignment = HorizontalAlignment.Left;
        Content = column;
        IsTabStop = false;
    }

    private static FrameworkElement NudgeLine(StartNudge.Line line)
    {
        var glyph = Ui.Image(SessionKindTiles.Symbol(line.Kind), 11, Palette.AccentText);
        // The part that says what to do is the accent's; what is so stays quiet.
        var words = Ui.Text("", 12, Palette.Label2);
        words.Inlines.Add(new Run { Text = line.Lead + " " });
        words.Inlines.Add(new Run { Text = line.Next, Foreground = Palette.AccentText, FontWeight = Typefaces.Weight(FontWeights.Medium) });
        words.TextWrapping = TextWrapping.Wrap;
        var row = Ui.Row(6, glyph, words);
        AutomationProperties.SetName(row, line.Text);
        return row;
    }

    /// One tile: the primary or secondary button surface, so a tile looks like the buttons elsewhere, and presses like them.
    private sealed partial class ActionTile : PlainButton
    {
        public ActionTile(SessionKind kind, string? title, string detail, bool isOpening, bool rimmed, string help, Action action)
        {
            var primary = kind == SessionKind.Practice;
            UIElement? accessory = null;
            if (primary)
            {
                accessory = isOpening
                    ? new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 12, Height = 12, IsActive = true, Foreground = Palette.OnAccent }
                    // The tile's text needs the room more than the word does: Enter is its own key's glyph here, as the Mac's keycap is one symbol.
                    : new KeyHint(KeyHint.Windows("⌘↩").Replace("Enter", "↵"), KeyHint.StyleKind.OnAccent);
            }
            var content = SessionTileContent.Make(kind, title, detail, SessionTileContent.Layout.Inline,
                primary ? SessionTileContent.Tone.OnAccent : SessionTileContent.Tone.Accented, accessory);
            content.Margin = new Thickness(12, 10, 12, 10);
            content.HorizontalAlignment = HorizontalAlignment.Left;
            var face = new Grid();
            var hover = new Border();
            FrameworkElement surface = primary ? PrimarySurface.Make(SessionTileContent.Radius, hover) : SecondarySurface.Make(SessionTileContent.Radius);
            if (primary)
            {
                // The glow under the filled tile, in the accent's ring colour.
                var shadowHost = new Grid();
                var shape = new Microsoft.UI.Xaml.Shapes.Rectangle { RadiusX = SessionTileContent.Radius, RadiusY = SessionTileContent.Radius, Fill = Palette.AccentColor };
                face.Children.Add(shadowHost);
                face.Children.Add(shape);
                Motion.Shadow(shadowHost, shape, () => Palette.WithAlpha(Palette.AccentRing.Color, 0.75), 18, 4);
            }
            face.Children.Add(surface);
            if (rimmed && !primary)
            {
                face.Children.Add(new Border { CornerRadius = new CornerRadius(SessionTileContent.Radius), BorderBrush = Palette.AccentColor, BorderThickness = new Thickness(1.5) });
            }
            face.Children.Add(content);
            Content = face;
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
            Click += (_, _) => action();
            ToolTipService.SetToolTip(this, help);
            AutomationProperties.SetName(this, title ?? SessionKindTiles.Title(kind));
            AutomationProperties.SetHelpText(this, detail);
            // Only the Practice tile answers Ctrl+Enter.
            if (primary) KeyboardAccelerators.Add(new KeyboardAccelerator { Key = Windows.System.VirtualKey.Enter, Modifiers = Windows.System.VirtualKeyModifiers.Control });
            Hover.Track(this, (hovering, pressed) =>
            {
                var lit = hovering && IsEnabled;
                if (primary) hover.Background = pressed ? new SolidColorBrush(Palette.Rgba(0, 0, 0, 0.12)) : lit ? new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.08)) : null;
                else ((Border)surface).Background = lit ? Palette.Raised2 : Palette.Raised;
                Motion.SpringScale(this, pressed ? 0.98f : 1f);
            });
            IsEnabledChanged += (_, _) => Opacity = IsEnabled ? 1 : 0.45;
        }
    }
}

/// A button that starts Learn, Practice or Interview, in the kind's own words and symbol, so the place that starts one says so the same way
/// everywhere. The one filled button on its screen is `isPrimary`; the others keep the symbol alone in the accent, as Ask Sam does.
public static class SessionKindButton
{
    /// `title` when it isn't the kind's own name ("Practice again"); `symbol` when the symbol isn't the kind's: a repeat whose kind isn't known.
    public static OpenGrindButton Make(SessionKind kind, Action action, string? title = null, string? symbol = null,
        OpenGrindButton.Size size = OpenGrindButton.Size.Regular, bool isPrimary = false)
    {
        var buttonKind = isPrimary ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var icon = Ui.Image(symbol ?? SessionKindTiles.Symbol(kind), size == OpenGrindButton.Size.Small ? 11 : 12, isPrimary ? Palette.OnAccent : Palette.AccentText);
        var label = Ui.Row(size == OpenGrindButton.Size.Small ? 5 : 6, icon, OpenGrindButton.Words(title ?? SessionKindTiles.Title(kind), buttonKind, size));
        var button = new OpenGrindButton(label, buttonKind, size) { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        button.Click += (_, _) => action();
        return button;
    }
}
#endif
