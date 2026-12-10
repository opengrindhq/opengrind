using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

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

    public static string Detail(SessionKind kind, string interviewer, bool design = false) => kind switch
    {
        SessionKind.Learn => "With a mentor, at your pace",
        SessionKind.Interview => $"{interviewer} asks and reports",
        SessionKind.Practice => design ? "Just you and the board, no AI" : "Just you and the tests, no AI",
        _ => "A mentor on your attempt",
    };

    public static Control? Picker(SessionKind selection, string interviewer, List<SessionKind> kinds, Action<SessionKind> choose,
        SessionTileContent.Layout layout = SessionTileContent.Layout.Stacked, Func<SessionKind, string?>? detail = null, Func<SessionKind, string?>? unavailable = null)
    {
        if (kinds.Count <= 1) return null;
        var row = new Grid { ColumnSpacing = 8 };
        for (var i = 0; i < kinds.Count; i++)
        {
            var kind = kinds[i];
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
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
}

public static class ChoiceTile
{
    public static Control Make(Control content, bool selected, string? unavailable, Action choose, string name, Thickness padding)
    {
        var enabled = unavailable is null;
        content.Margin = padding;
        content.HorizontalAlignment = HorizontalAlignment.Left;
        content.VerticalAlignment = VerticalAlignment.Top;
        var radius = SessionTileContent.Radius;
        var rim = new Border
        {
            CornerRadius = new CornerRadius(radius),
            Background = Palette.Panel,
            BorderThickness = new Thickness(selected ? 1.5 : 1),
            BorderBrush = selected ? Palette.AccentColor : Palette.Line2,
            Child = content,
        };
        var halo = new Border
        {
            CornerRadius = new CornerRadius(radius + 4),
            Margin = new Thickness(-4),
            Background = selected ? Palette.AccentTint : Brushes.Transparent,
            IsHitTestVisible = false,
        };
        var face = new Grid();
        face.Children.Add(halo);
        face.Children.Add(rim);
        var button = new PlainButton { Content = face, IsEnabled = enabled, Opacity = enabled ? 1 : 0.45 };
        button.Click += (_, _) => choose();
        button.Help(unavailable ?? name);
        AutomationProperties.SetName(button, name);
        Hover.Track(button, (hovering, pressed) =>
        {
            if (!selected) rim.BorderBrush = hovering && enabled ? Palette.Glyph3 : Palette.Line2;
            Motion.SpringScale(button, pressed ? 0.98f : 1f);
        });
        return button;
    }
}

public static class SessionTileContent
{
    public enum Layout { Stacked, Inline }
    public enum Tone { Plain, Accented, OnAccent }

    public const double Radius = 10;

    public static Control Make(SessionKind kind, string? title, string detail, Layout layout, Tone tone, Control? accessory = null)
    {
        var glyph = Ui.Image(SessionKindTiles.Symbol(kind), 15, tone == Tone.Plain ? Palette.Label2 : tone == Tone.Accented ? Palette.AccentText : Palette.OnAccent);
        var chip = new Border
        {
            Width = 30,
            Height = 30,
            CornerRadius = new CornerRadius(8),
            Child = glyph,
            VerticalAlignment = VerticalAlignment.Center,
            Background = tone == Tone.Plain ? Palette.Raised : tone == Tone.Accented ? Palette.AccentTint : Palette.Faded(Palette.OnAccent, 0.2),
        };
        var name = Ui.Text(title ?? SessionKindTiles.Title(kind), 13, tone == Tone.OnAccent ? Palette.OnAccent : Palette.Label, FontWeight.SemiBold);
        name.VerticalAlignment = VerticalAlignment.Center;
        var head = Ui.Row(7, name);
        if (accessory is not null)
        {
            accessory.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(accessory);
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
        var inline = new Grid { ColumnSpacing = 10 };
        inline.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inline.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        inline.Children.Add(chip);
        Grid.SetColumn(words, 1);
        inline.Children.Add(words);
        return inline;
    }
}

public sealed class SessionStartStrip : UserControl
{
    private const double StripWidth = 720;
    private const double Gap = 8;

    public SessionStartStrip(List<SessionKind> kinds, string interviewer, Action<SessionKind> start, bool design = false, string practiceTitle = "Practice",
        string? practiceDetail = null, bool practiceIsOpening = false, StartNudge.Line? nudge = null, Func<SessionKind, string?>? help = null,
        bool isEnabled = true)
    {
        var tile = (StripWidth - 2 * Gap) / 3;
        var row = new Grid { ColumnSpacing = Gap, HorizontalAlignment = HorizontalAlignment.Left, Width = tile * kinds.Count + Gap * Math.Max(kinds.Count - 1, 0) };
        for (var i = 0; i < kinds.Count; i++)
        {
            var kind = kinds[i];
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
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
        Focusable = false;
    }

    private static Control NudgeLine(StartNudge.Line line)
    {
        var glyph = Ui.Image(SessionKindTiles.Symbol(line.Kind), 11, Palette.AccentText);
        var words = Ui.Text("", 12, Palette.Label2);
        words.Inlines?.Add(new Run(line.Lead + " "));
        words.Inlines?.Add(new Run(line.Next) { Foreground = Palette.AccentText, FontWeight = Typefaces.Weight(FontWeight.Medium) });
        words.TextWrapping = TextWrapping.Wrap;
        var row = Ui.Row(6, glyph, words);
        AutomationProperties.SetName(row, line.Text);
        return row;
    }

    private sealed class ActionTile : PlainButton
    {
        public ActionTile(SessionKind kind, string? title, string detail, bool isOpening, bool rimmed, string help, Action action)
        {
            var primary = kind == SessionKind.Practice;
            Control? accessory = null;
            if (primary)
            {
                accessory = isOpening
                    ? new ProgressRing(0.65) { Width = 12, Height = 12 }
                    : new KeyHint(KeyHint.Windows("⌘↩").Replace("Enter", "↵"), KeyHint.StyleKind.OnAccent);
            }
            var content = SessionTileContent.Make(kind, title, detail, SessionTileContent.Layout.Inline,
                primary ? SessionTileContent.Tone.OnAccent : SessionTileContent.Tone.Accented, accessory);
            content.Margin = new Thickness(12, 10, 12, 10);
            content.HorizontalAlignment = HorizontalAlignment.Left;
            var face = new Grid();
            var hover = new Border();
            Control surface = primary ? PrimarySurface.Make(SessionTileContent.Radius, hover) : SecondarySurface.Make(SessionTileContent.Radius);
            if (primary && surface is Border pb)
                pb.BoxShadow = new BoxShadows(new BoxShadow { Blur = 18, OffsetY = 4, Color = Palette.WithAlpha(Palette.AccentRing.Color, 0.75) });
            face.Children.Add(surface);
            if (rimmed && !primary)
            {
                face.Children.Add(new Border { CornerRadius = new CornerRadius(SessionTileContent.Radius), BorderBrush = Palette.AccentColor, BorderThickness = new Thickness(1.5), IsHitTestVisible = false });
            }
            face.Children.Add(content);
            Content = face;
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
            Click += (_, _) => action();
            this.Help(help);
            AutomationProperties.SetName(this, title ?? SessionKindTiles.Title(kind));
            Hover.Track(this, (hovering, pressed) =>
            {
                var lit = hovering && IsEnabled;
                if (primary) hover.Background = pressed ? new SolidColorBrush(Palette.Rgba(0, 0, 0, 0.12)) : lit ? new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.08)) : Brushes.Transparent;
                else if (surface is Border b) b.Background = lit ? Palette.Raised2 : Palette.Raised;
                Motion.SpringScale(this, pressed ? 0.98f : 1f);
            });
            PropertyChanged += (_, e) => { if (e.Property == IsEnabledProperty) Opacity = IsEnabled ? 1 : 0.45; };
            Opacity = IsEnabled ? 1 : 0.45;
        }
    }
}

public static class SessionKindButton
{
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

/// "LEARN" or "PRACTICE" beside a title in History and on its page.
public sealed class KindTag : UserControl
{
    public KindTag(SessionKind kind)
    {
        var symbol = Ui.Image(SessionKindTiles.Symbol(kind), 9, Palette.Label2);
        symbol.FontWeight = FontWeight.SemiBold;
        var words = Ui.Text(SessionKindTiles.Title(kind).ToUpperInvariant(), 9.5, Palette.Label2, FontWeight.SemiBold);
        words.LetterSpacing = Font.Tracking(0.6, 9.5);
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 18,
            Padding = new Thickness(6, 0, 6, 0),
            CornerRadius = new CornerRadius(5),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = Ui.Row(4, symbol, words),
        };
        Focusable = false;
        AutomationProperties.SetName(this, SessionKindTiles.Title(kind));
    }
}

public static class NoSolutionYet
{
    public static Control Make() =>
        new EmptyNote("doc", "No solution yet", "This question's solution hasn't been written yet.")
        {
            Margin = new Thickness(0, 42, 0, 0),
            VerticalAlignment = VerticalAlignment.Top,
        };
}
