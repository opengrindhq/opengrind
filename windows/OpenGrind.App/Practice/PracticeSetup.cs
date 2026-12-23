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

/// Practice, Learn or Interview, in that order: the symbol, the name and a few words about each.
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

    /// A tile's one-liner on the start sheet. The question page's are `StartTile`'s.
    public static string Detail(SessionKind kind, string interviewer) => kind switch
    {
        SessionKind.Learn => "With a mentor, at your pace",
        SessionKind.Interview => $"{interviewer} asks and reports",
        SessionKind.Practice => "Just you and the tests, no AI",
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
            var start = kind == SessionKind.Learn ? StartTile.Learn : kind == SessionKind.Interview ? StartTile.Interview : StartTile.Practice;
            var facts = new StartTileFacts { Interviewer = interviewer };
            var hasAI = start.HasAI(facts);
            var tile = ChoiceTile.Make(
                SessionTileContent.Make(Symbol(kind), Title(kind), detail?.Invoke(kind) ?? Detail(kind, interviewer), layout,
                    kind == selection ? SessionTileContent.Tone.Accented : SessionTileContent.Tone.Plain, hasAI ? [new WithAIMark(shortForm: true, help: start.AIHelp(facts))] : []),
                kind == selection, unavailable?.Invoke(kind), () => choose(kind), StartTile.Spoken(Title(kind), hasAI),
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
/// the name and the one-liner. The picker stacks the chip over the words; the start sheet sets them in a row, and the strip does the same a
/// size smaller, on one line each.
public static class SessionTileContent
{
    public enum Layout { Stacked, Inline, Strip }
    /// The symbol chip: quiet; the accent on its tint; white on the accent, for the default; or With AI's violet.
    public enum Tone { Plain, Accented, Filled, AI }

    public const double Radius = 10;

    /// `accessories` are beside the name: the AI mark, the shortcut, or the spinner.
    public static FrameworkElement Make(string symbol, string title, string detail, SessionTileContent.Layout layout, SessionTileContent.Tone tone, List<FrameworkElement> accessories)
    {
        var strip = layout == SessionTileContent.Layout.Strip;
        var (color, fill) = tone switch
        {
            SessionTileContent.Tone.Accented => (Palette.AccentText, Palette.AccentTint),
            SessionTileContent.Tone.Filled => (Palette.OnAccent, Palette.AccentColor),
            SessionTileContent.Tone.AI => (Palette.Violet, Palette.VioletFill),
            _ => (Palette.Label2, Palette.Raised),
        };
        var side = strip ? 28 : 30;
        var chip = new Border
        {
            Width = side, Height = side, CornerRadius = new CornerRadius(8), Child = Ui.Image(symbol, strip ? 14 : 15, color),
            VerticalAlignment = VerticalAlignment.Center, Background = fill,
        };
        var name = Ui.Text(title, 13, Palette.Label, FontWeights.SemiBold);
        name.VerticalAlignment = VerticalAlignment.Center;
        var head = Ui.Row(7, name);
        foreach (var accessory in accessories)
        {
            accessory.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(accessory);
        }
        var line = Ui.Text(detail, strip ? 11 : 11.5, Palette.Label3);
        if (!strip)
        {
            line.TextWrapping = TextWrapping.Wrap;
            line.MaxLines = 2;
            line.TextTrimming = TextTrimming.CharacterEllipsis;
        }
        var words = Ui.Column(layout == SessionTileContent.Layout.Stacked ? 2 : strip ? 0 : 1, head, line);
        words.VerticalAlignment = VerticalAlignment.Center;
        if (layout == SessionTileContent.Layout.Stacked)
        {
            chip.Margin = new Thickness(0, 0, 0, 8);
            chip.HorizontalAlignment = HorizontalAlignment.Left;
            return Ui.Column(2, chip, words);
        }
        // A grid, not a row: the words get the tile's width left of the chip, so a long line wraps to its second line instead of being cut.
        // The strip's tiles are as wide as their words, so there it is the words that set the column.
        var inline = new Grid { ColumnSpacing = 10 };
        inline.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inline.ColumnDefinitions.Add(new ColumnDefinition { Width = strip ? GridLength.Auto : new GridLength(1, GridUnitType.Star) });
        inline.Children.Add(chip);
        Grid.SetColumn(words, 1);
        inline.Children.Add(words);
        return inline;
    }
}

/// The page's Solution tile: what it needs beyond its words. `IsReading`: the page is still reading the question, so whether there is a
/// solution isn't known, and the tile keeps its place, unseen. `IsOpening`: pressed, and still loading. `Failure`: why it couldn't be
/// opened, said under the strip.
public sealed record SolutionTile(Action Open, bool IsReading = false, bool IsOpening = false, string? Failure = null);

/// The ways into a question, as tiles under its title: Practice, Solution, Learn, Interview, in that order, only the ones it has
/// (`StartTile`). Every tile has the same quiet surface and is as wide as its words; they wrap where the page is narrow. Practice is the
/// default, by its filled symbol and its shortcut alone. What has an AI in it says so, in With AI's violet. Under them, when something would
/// help the person's next step, one quiet line says so (`StartNudge`) and the tile it points at gets an accent rim.
public sealed partial class SessionStartStrip : UserControl
{
    private readonly Dictionary<StartTile, ActionTile> tiles = [];
    /// The tile the keyboard goes to once this strip is on the page.
    private (StartTile Tile, FocusState State)? keyboard;

    /// `solution` is null where the question has none to read. `practiceTitle` is "Continue" while a Build draft is waiting. `canStart` is
    /// whether a session can start now; the solution is read either way, since reading starts none. `help` is a tile's tooltip; null is its
    /// one-liner.
    public SessionStartStrip(List<SessionKind> kinds, StartTileFacts facts, SolutionTile? solution, Action<SessionKind> start, string practiceTitle = "Practice",
        bool practiceIsOpening = false, bool canStart = true, StartNudge.Line? nudge = null, Func<SessionKind, string?>? help = null)
    {
        var row = new ChipFlow(8);
        foreach (var tile in StartTile.Shown(kinds, solution is not null))
        {
            if (tile.Kind() is { } kind)
            {
                var practice = kind == SessionKind.Practice;
                row.Children.Add(tiles[tile] = new ActionTile(tile, facts, practice ? practiceTitle : tile.Title(), practice && practiceIsOpening, nudge?.Kind == kind && !practice,
                    help?.Invoke(kind), () => start(kind)) { IsEnabled = canStart });
            }
            else if (solution is not null)
            {
                var read = new ActionTile(tile, facts, tile.Title(), solution.IsOpening, false, "Read the solution (Ctrl+R)", solution.Open);
                if (solution.IsReading)
                {
                    read.IsEnabled = false;
                    read.Opacity = 0;
                    AutomationProperties.SetAccessibilityView(read, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
                }
                row.Children.Add(tiles[tile] = read);
            }
        }
        var column = Ui.Column(9, row);
        if (solution?.Failure is { } failure) column.Children.Add(FailureLine(failure));
        if (nudge is not null) column.Children.Add(NudgeLine(nudge));
        Content = column;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        IsTabStop = false;
    }

    /// Takes the keyboard over from the strip this one replaces: a tile pressed keeps it while its spinner comes and goes. Called before that
    /// strip leaves the page. A strip replaced before it was drawn hands on what it was to have.
    public void TakeKeyboard(SessionStartStrip? last)
    {
        if (last is null) return;
        keyboard = last.keyboard ?? last.tiles.Where(t => t.Value.FocusState != FocusState.Unfocused)
            .Select(t => ((StartTile, FocusState)?)(t.Key, t.Value.FocusState)).FirstOrDefault();
        if (keyboard is not { } held) return;
        if (!tiles.TryGetValue(held.Tile, out var tile))
        {
            keyboard = null;
            return;
        }
        tile.Loaded += (_, _) =>
        {
            if (keyboard is null) return;
            keyboard = null;
            tile.Focus(held.State);
        };
    }

    private static FrameworkElement FailureLine(string failure)
    {
        var words = Ui.Text($"The solution couldn't be loaded. {failure}", 12, Palette.Label2);
        return Line(Ui.Image("exclamationmark.triangle", 11, Palette.Warning), words, words.Text);
    }

    private static FrameworkElement NudgeLine(StartNudge.Line line)
    {
        // The part that says what to do is the accent's; what is so stays quiet.
        var words = Ui.Text("", 12, Palette.Label2);
        words.Inlines.Add(new Run { Text = line.Lead + " " });
        words.Inlines.Add(new Run { Text = line.Next, Foreground = Palette.AccentText, FontWeight = Typefaces.Weight(FontWeights.Medium) });
        return Line(Ui.Image(SessionKindTiles.Symbol(line.Kind), 11, Palette.AccentText), words, line.Text);
    }

    private static Grid Line(TextBlock glyph, TextBlock words, string name)
    {
        words.TextWrapping = TextWrapping.Wrap;
        var line = new Grid { ColumnSpacing = 6, MaxWidth = 720, HorizontalAlignment = HorizontalAlignment.Left };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        line.Children.Add(words);
        AutomationProperties.SetName(line, name);
        return line;
    }

    /// One tile: the secondary button's surface, so a tile looks like the buttons elsewhere, and presses like them.
    private sealed partial class ActionTile : PlainButton
    {
        public ActionTile(StartTile tile, StartTileFacts facts, string title, bool isOpening, bool rimmed, string? help, Action action)
        {
            var detail = tile.Detail(facts);
            var hasAI = tile.HasAI(facts);
            var tone = tile switch
            {
                StartTile.Practice => SessionTileContent.Tone.Filled,
                StartTile.Solution => SessionTileContent.Tone.Accented,
                _ => SessionTileContent.Tone.AI,
            };
            var accessories = new List<FrameworkElement>();
            if (hasAI) accessories.Add(new WithAIMark(shortForm: true, help: tile.AIHelp(facts)));
            if (isOpening) accessories.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 12, Height = 12, MinWidth = 12, MinHeight = 12, IsActive = true, Foreground = Palette.Label2 });
            else if (tile == StartTile.Practice) accessories.Add(new KeyHint(KeyHint.Windows("⌘↩")));
            var content = SessionTileContent.Make(tile.Symbol(), title, detail, SessionTileContent.Layout.Strip, tone, accessories);
            content.Margin = new Thickness(10, 0, 14, 0);
            content.VerticalAlignment = VerticalAlignment.Center;
            var surface = SecondarySurface.Make(SessionTileContent.Radius);
            var face = new Grid { Height = 48 };
            face.Children.Add(surface);
            if (rimmed) face.Children.Add(new Border { CornerRadius = new CornerRadius(SessionTileContent.Radius), BorderBrush = Palette.AccentColor, BorderThickness = new Thickness(1.5) });
            face.Children.Add(content);
            Content = face;
            // Under the pointer when a row's double-click has just opened the page: only the pointer's click can be that second one, never a key's.
            var pressed = false;
            AddHandler(PointerPressedEvent, new PointerEventHandler((_, _) => pressed = true), handledEventsToo: true);
            Click += (_, _) =>
            {
                var byPointer = pressed;
                pressed = false;
                if (byPointer) RowClick.OnFirst(action); else action();
            };
            ToolTipService.SetToolTip(this, help ?? detail);
            AutomationProperties.SetName(this, StartTile.Spoken(title, hasAI));
            AutomationProperties.SetHelpText(this, detail);
            // Ctrl+Enter is Practice's, where the window leaves it (`PageKeys`). Ctrl+R, the solution's, is the window's (`OpenGrindCommands`).
            if (tile == StartTile.Practice) KeyboardAccelerators.Add(new KeyboardAccelerator { Key = Windows.System.VirtualKey.Enter, Modifiers = Windows.System.VirtualKeyModifiers.Control });
            KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
            Hover.Track(this, (hovering, pressed) =>
            {
                surface.Background = hovering && IsEnabled ? Palette.Raised2 : Palette.Raised;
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
