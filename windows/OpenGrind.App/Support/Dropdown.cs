// Ported in part: the rows of a list (options, groups and the rule between them, a subtitle, a detail, badges, tones, notes, actions that leave
// the list open and an icon in the checkmark's column), the raised face with its chevron, a face of the caller's own, and the list in a flyout
// that filters as you type and can be filled again while it is open. Missing: the type-to-jump keys of short lists and the snapshot registry.
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// One row of a `Dropdown`. `Id` is compared with `Equals`; a null id is a row too ("Any company").
/// `SystemImage` is shown in the checkmark's column when the row isn't the selection (actions, "Open one at random").
/// `Detail` is quiet text at the right (a price, a key's state), in `DetailTone`; `Badges` follow the title; `IsNote` is a line of information that
/// can't be chosen; `KeepsOpen` leaves the list open when chosen (Refresh).
public sealed record DropdownItem(object? Id, string Title, string? Group = null, bool IsEnabled = true, bool LeavesWhenSearched = false, string? Keywords = null,
    string? Subtitle = null, string? SystemImage = null, string? Detail = null, bool DetailMono = false, DropdownTone DetailTone = DropdownTone.Quiet,
    IReadOnlyList<DropdownBadge>? Badges = null, bool TitleMono = false, bool IsNote = false, bool KeepsOpen = false);

/// How a badge or a detail is coloured.
public enum DropdownTone { Quiet, Positive, Warning, Negative, Accent }

/// A small pill after a row's title ("Preview", "Recommended for the talker").
public sealed record DropdownBadge(string Text, DropdownTone Tone = DropdownTone.Quiet);

/// Sizes are fixed per kind of line, so the list's size is known before it is drawn.
public static class DropdownMetrics
{
    public const double Inset = 5;
    public const double RowHeight = 28;
    /// A row with a subtitle under its title.
    public const double RichRowHeight = 42;
    public const double HeaderHeight = 26;
    public const double RuleHeight = 9;
    public const double FilterHeight = 34;
    public const double MaxHeight = 440;
    public const double MaxWidth = 520;
    public const double MinWidth = 150;
    /// Lists with more choices than this filter as you type.
    public const int FilterThreshold = 10;

    private static TextBlock? measurer;

    /// How wide a line of words is, in whole points.
    public static double TextWidth(string text, double size, Windows.UI.Text.FontWeight? weight = null)
    {
        measurer ??= new TextBlock { TextWrapping = TextWrapping.NoWrap };
        measurer.FontFamily = Typefaces.Ui(size);
        measurer.FontSize = size;
        measurer.FontWeight = Typefaces.Weight(weight ?? FontWeights.Normal);
        measurer.Text = text;
        measurer.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
        return Math.Ceiling(measurer.DesiredSize.Width);
    }
}

/// A dropdown: `face` on a raised button (value and chevron), and the list under it on click.
public sealed partial class Dropdown : UserControl
{
    private readonly string title;
    private readonly Func<IReadOnlyList<DropdownItem>> items;
    private readonly object? selection;
    private readonly double? listWidth;
    private readonly bool? filterable;
    private readonly bool searchesNames;
    private readonly Action<object?> choose;
    private readonly bool chrome;
    private readonly FlyoutPlacementMode placement;
    private readonly Action? onOpen;
    private Action? refill;
    private readonly PlainButton button = new();
    private readonly Border box = new();
    private readonly TextBlock chevron;
    private Flyout? open;
    private bool hovering, pressed;

    /// `face` is what the button shows; null shows the selected row's title (or `placeholder`). `chrome` draws the raised button and chevron
    /// around it; off for a face that is its own control. `filterable` null filters lists of more than ten choices. `searchesNames` finds names
    /// by the rule every name search follows, not any text anywhere in a row.
    public Dropdown(string title, IReadOnlyList<DropdownItem> items, object? selection, Action<object?> onChoose, string placeholder = "Choose…", double? listWidth = null,
        bool? filterable = null, bool searchesNames = false, FrameworkElement? face = null, bool chrome = true)
        : this(title, () => items, selection, onChoose, placeholder, listWidth, filterable, searchesNames, face, chrome) { }

    /// A face of the caller's own that opens rows made as the list opens, under its right edge: a menu of actions (Random).
    public Dropdown(string title, FrameworkElement face, Func<IReadOnlyList<DropdownItem>> items, Action<object?> onChoose, double listWidth = 300)
        : this(title, items, null, onChoose, listWidth: listWidth, filterable: false, face: face, chrome: false, placement: FlyoutPlacementMode.BottomEdgeAlignedRight) { }

    /// Rows made as the list opens, and again on `Refresh` while it stays open; `onOpen` runs as it opens (a server's models are asked for then).
    public Dropdown(string title, Func<IReadOnlyList<DropdownItem>> items, object? selection, Action<object?> onChoose, Action? onOpen, string placeholder = "Choose…",
        double? listWidth = null, bool? filterable = null, FrameworkElement? face = null, bool chrome = true)
        : this(title, items, selection, onChoose, placeholder, listWidth, filterable, false, face, chrome, FlyoutPlacementMode.BottomEdgeAlignedLeft, onOpen) { }

    /// Draws the open list again from the rows' function: what arrived while it was open.
    public void Refresh() => refill?.Invoke();

    private Dropdown(string title, Func<IReadOnlyList<DropdownItem>> items, object? selection, Action<object?> onChoose, string placeholder = "Choose…",
        double? listWidth = null, bool? filterable = null, bool searchesNames = false, FrameworkElement? face = null, bool chrome = true,
        FlyoutPlacementMode placement = FlyoutPlacementMode.BottomEdgeAlignedLeft, Action? onOpen = null)
    {
        this.onOpen = onOpen;
        this.title = title;
        this.items = items;
        this.placement = placement;
        this.selection = selection;
        this.listWidth = listWidth;
        this.filterable = filterable;
        this.searchesNames = searchesNames;
        choose = onChoose;
        this.chrome = chrome;
        var selected = face is null ? items().FirstOrDefault(i => Equals(i.Id, selection)) : null;
        var shown = face ?? Ui.Text(selected?.Title ?? placeholder, 12.5, Palette.Label, FontWeights.Medium);
        if (shown is TextBlock text) { text.MaxLines = 1; text.TextTrimming = TextTrimming.CharacterEllipsis; text.VerticalAlignment = VerticalAlignment.Center; }
        chevron = Ui.Image("chevron.up.chevron.down", 9, Palette.Label3);
        chevron.FontWeight = FontWeights.SemiBold;
        if (chrome)
        {
            var row = Ui.Row(8, shown, chevron);
            box.Height = 28;
            box.Padding = new Thickness(10, 0, 8, 0);
            box.CornerRadius = new CornerRadius(7);
            box.BorderBrush = Palette.Line2;
            box.BorderThickness = new Thickness(1);
            box.Child = row;
            button.Content = box;
        }
        else button.Content = shown;
        button.HorizontalAlignment = HorizontalAlignment.Left;
        button.VerticalAlignment = VerticalAlignment.Center;
        button.Click += (_, _) => Show();
        Hover.Track(button, (h, p) => { hovering = h && IsEnabled; pressed = p; Paint(); });
        IsEnabledChanged += (_, _) => { Opacity = IsEnabled ? 1 : 0.45; Paint(); };
        Content = button;
        IsTabStop = false;
        AutomationProperties.SetName(button, title);
        TopRow.Register(button);
        Paint();
    }

    private void Paint()
    {
        if (!chrome) return;
        box.Background = pressed ? Palette.FillStrong : hovering || open is not null ? Palette.Raised2 : Palette.Raised;
        box.BorderBrush = open is not null ? Palette.AccentColor : Palette.Line2;
        chevron.Foreground = open is not null ? Palette.AccentText : Palette.Label3;
    }

    private void Show()
    {
        onOpen?.Invoke();
        var all = items();
        var canFilter = filterable ?? all.Count(i => i.IsEnabled) > DropdownMetrics.FilterThreshold;
        var width = Math.Clamp(Math.Max(listWidth ?? DropdownMetrics.MinWidth, ActualWidth), DropdownMetrics.MinWidth, DropdownMetrics.MaxWidth);
        var list = new StackPanel { Padding = new Thickness(DropdownMetrics.Inset) };
        var scroll = new ScrollViewer { Content = list, MaxHeight = DropdownMetrics.MaxHeight, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var field = new PromptedField("Filter", "Filter", well: false);
        var flyout = new Flyout { Placement = placement, ShowMode = FlyoutShowMode.Standard };
        var style = new Style(typeof(FlyoutPresenter));
        style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(0)));
        style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.Menu));
        style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.Line2));
        style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1)));
        style.Setters.Add(new Setter(Control.CornerRadiusProperty, new CornerRadius(10)));
        style.Setters.Add(new Setter(FrameworkElement.MinWidthProperty, width));
        style.Setters.Add(new Setter(FrameworkElement.MaxWidthProperty, DropdownMetrics.MaxWidth));
        flyout.FlyoutPresenterStyle = style;

        var typed = "";
        void Fill(string text)
        {
            typed = text;
            list.Children.Clear();
            var shown = Filtered(all, text);
            if (shown.Count == 0)
            {
                var none = Ui.Text(text.Length == 0 ? "Nothing to choose" : "No match", 13, Palette.Label3);
                none.Margin = new Thickness(8, 6, 8, 6);
                list.Children.Add(none);
                return;
            }
            string? group = null;
            var first = true;
            foreach (var item in shown)
            {
                if (item.Group != group)
                {
                    if (!first) list.Children.Add(new Microsoft.UI.Xaml.Shapes.Rectangle { Height = 1, Fill = Palette.Line, Margin = new Thickness(8, 4, 8, 4) });
                    if (item.Group is { Length: > 0 } name) list.Children.Add(new SectionLabel(name) { Margin = new Thickness(8, 6, 8, 4) });
                    group = item.Group;
                }
                first = false;
                list.Children.Add(Row(item, flyout));
            }
        }

        var column = new StackPanel();
        if (canFilter)
        {
            var glass = Ui.Image("magnifyingglass", 12, Palette.Label3);
            var line = new Grid { Height = DropdownMetrics.FilterHeight, Padding = new Thickness(12, 0, 12, 0), ColumnSpacing = 8 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(field, 1);
            line.Children.Add(glass);
            line.Children.Add(field);
            column.Children.Add(line);
            column.Children.Add(Hairline.Make());
            field.Box.TextChanged += (_, _) => Fill(field.Box.Text);
            field.Box.KeyDown += (_, e) =>
            {
                if (e.Key != VirtualKey.Enter) return;
                if (Filtered(all, field.Box.Text).FirstOrDefault(i => i.IsEnabled) is { } first) { flyout.Hide(); choose(first.Id); }
                e.Handled = true;
            };
        }
        Fill("");
        column.Children.Add(scroll);
        flyout.Content = column;
        refill = () => { all = items(); Fill(typed); };
        flyout.Opened += (_, _) => { open = flyout; Paint(); if (canFilter) field.Box.Focus(FocusState.Programmatic); };
        flyout.Closed += (_, _) => { open = null; refill = null; Paint(); };
        open = flyout;
        flyout.ShowAt(button);
    }

    /// The rows a typed filter leaves: names by the rule every name search follows, or any text anywhere in a row.
    private List<DropdownItem> Filtered(IReadOnlyList<DropdownItem> all, string text)
    {
        if (text.Trim().Length == 0) return [.. all];
        if (searchesNames)
            return CatalogRepository.ClosestNamesFirst([.. all.Where(i => !i.LeavesWhenSearched)], CatalogRepository.SearchWords(text), i => i.Title);
        return [.. all.Where(i => i.Title.Contains(text.Trim(), StringComparison.CurrentCultureIgnoreCase) || (i.Keywords?.Contains(text.Trim(), StringComparison.CurrentCultureIgnoreCase) ?? false))];
    }

    private static SolidColorBrush Ink(DropdownTone tone) => tone switch
    {
        DropdownTone.Positive => Palette.Positive,
        DropdownTone.Warning => Palette.Warning,
        DropdownTone.Negative => Palette.Negative,
        DropdownTone.Accent => Palette.AccentText,
        _ => Palette.Label3,
    };

    private FrameworkElement Row(DropdownItem item, Flyout flyout)
    {
        var chosen = selection is not null && Equals(item.Id, selection);
        var leading = new Grid { Width = 14, VerticalAlignment = VerticalAlignment.Center };
        if (chosen)
        {
            var tick = Ui.Image("checkmark", 11, Palette.AccentText);
            tick.FontWeight = FontWeights.Bold;
            leading.Children.Add(tick);
        }
        else if (item.SystemImage is { } name) leading.Children.Add(Ui.Image(name, 11, item.IsNote && item.DetailTone == DropdownTone.Warning ? Palette.Warning : Palette.Label2));
        var words = Ui.Text(item.Title, item.TitleMono ? 12 : 13, Palette.Label, FontWeights.Medium, mono: item.TitleMono);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var head = Ui.Row(7, words);
        foreach (var badge in item.Badges ?? [])
        {
            var pill = Ui.Text(badge.Text, 10, badge.Tone == DropdownTone.Quiet ? Palette.Label2 : Ink(badge.Tone), FontWeights.SemiBold);
            pill.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(new Border
            {
                Height = 18, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(9), VerticalAlignment = VerticalAlignment.Center, Child = pill,
                Background = badge.Tone switch { DropdownTone.Warning => Palette.WarningFill, DropdownTone.Accent => Palette.AccentTint, DropdownTone.Positive => Palette.PositiveFill, DropdownTone.Negative => Palette.NegativeFill, _ => Palette.Fill },
            });
        }
        var text = Ui.Column(2, head);
        if (item.Subtitle is { } subtitle)
        {
            var under = Ui.Text(subtitle, 11.5, item.IsNote && item.DetailTone == DropdownTone.Warning ? Palette.Warning : Palette.Label3);
            under.MaxLines = item.IsNote ? 3 : 1;
            under.TextWrapping = item.IsNote ? TextWrapping.Wrap : TextWrapping.NoWrap;
            under.TextTrimming = TextTrimming.CharacterEllipsis;
            text.Children.Add(under);
        }
        text.VerticalAlignment = VerticalAlignment.Center;
        var line = new Grid { Padding = new Thickness(8, 0, 8, 0), ColumnSpacing = 8 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(text, 1);
        line.Children.Add(leading);
        line.Children.Add(text);
        if (item.Detail is { } detail)
        {
            var quiet = Ui.Text(detail, item.DetailMono ? 11 : 11.5, Ink(item.DetailTone), FontWeights.Medium, mono: item.DetailMono);
            quiet.VerticalAlignment = VerticalAlignment.Center;
            quiet.MaxLines = 1;
            Grid.SetColumn(quiet, 2);
            line.Children.Add(quiet);
        }
        var rich = item.Subtitle is not null || item.IsNote;
        var face = new Border
        {
            MinHeight = rich ? DropdownMetrics.RichRowHeight : DropdownMetrics.RowHeight, CornerRadius = new CornerRadius(6), Child = line,
            Opacity = item.IsEnabled ? 1 : 0.45,
        };
        if (item.IsNote)
        {
            face.Padding = new Thickness(0, 4, 0, 4);
            AutomationProperties.SetName(face, string.Join(", ", new[] { item.Title, item.Subtitle }.OfType<string>()));
            return face;
        }
        var rowButton = new PlainButton { Content = face, IsEnabled = item.IsEnabled };
        // A dimmed row is drawn as such, not with the system's disabled look.
        rowButton.Resources["ButtonForegroundDisabled"] = Palette.Label;
        rowButton.Click += (_, _) => { if (!item.KeepsOpen) flyout.Hide(); choose(item.Id); };
        Hover.Track(rowButton, (hovering, pressed) =>
            face.Background = item.IsEnabled && (hovering || pressed) ? (pressed ? Palette.Faded(Palette.AccentRing, 0.55) : Palette.AccentTint) : null);
        AutomationProperties.SetName(rowButton, string.Join(", ", new[] { item.Title, item.Subtitle }.OfType<string>()));
        return rowButton;
    }
}
