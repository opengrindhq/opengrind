using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;

namespace OpenGrind.App;

// A small card over the page, under the control that opened it: Home's Change, a list's goal box and its ⋯ menu, More's rounds.
// Drawn in the window and not as a flyout, whose look isn't this design's and which the app's own pictures can't draw (docs/mac/ui.md
// § Dropdowns). The control opens it with `CardPopover.Open`; the library's panel draws it, so no page's scroll view cuts it.

/// Where the cards of everything inside are drawn: a grid with its own content, and over it the card that is open.
public sealed partial class CardPopoverHost : Grid
{
    internal CardPopover? Open { get; set; }

    /// The host around a view, or null for a view that is in none.
    internal static CardPopoverHost? Around(DependencyObject? view)
    {
        for (var at = view; at is not null; at = VisualTreeHelper.GetParent(at)) if (at is CardPopoverHost host) return host;
        return null;
    }
}

/// One card that is up. A click outside it or Escape closes it, and so does its control leaving the window.
public sealed class CardPopover
{
    public enum Edge { Leading, Trailing }

    private const double Margin = 10;
    private readonly CardPopoverHost host;
    private readonly FrameworkElement control;
    private readonly Edge edge;
    private readonly double gap;
    private readonly double shift;
    private readonly bool matchesWidth;
    private readonly bool takesKeyboard;
    private readonly Control? first;
    private readonly Action? closed;
    private readonly Grid layer = new() { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
    private readonly Grid card = new() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
    private readonly ContentPresenter content = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private UIElement? window;
    private readonly KeyEventHandler keys;

    /// Whether it is still up.
    public bool IsOpen { get; private set; }

    private CardPopover(CardPopoverHost host, FrameworkElement control, Edge edge, double gap, double shift, bool matchesWidth, bool takesKeyboard, Control? first, Action? closed)
    {
        this.host = host;
        this.control = control;
        this.edge = edge;
        this.gap = gap;
        this.shift = shift;
        this.matchesWidth = matchesWidth;
        this.takesKeyboard = takesKeyboard;
        this.first = first;
        SecondClick.Watch(card);
        this.closed = closed;
        keys = (_, e) =>
        {
            if (e.Key != Windows.System.VirtualKey.Escape || e.Handled) return;
            e.Handled = true;
            Close();
        };
    }

    /// A card under `control`. `edge` is the side the two share, and with `matchesWidth` the card is as wide as the control, for the names a
    /// field finds. `shift` moves it sideways, so a menu's words stand under a control that has no edge of its own. With `takesKeyboard` false
    /// the keyboard stays where it is (a field being typed in); `first` is what has it otherwise, in place of the card's first control. Null when the control is in no page.
    public static CardPopover? Open(FrameworkElement control, UIElement body, Edge edge = Edge.Leading, double gap = 8, double shift = 0, bool matchesWidth = false,
        bool takesKeyboard = true, Control? first = null, Action? closed = null)
    {
        if (CardPopoverHost.Around(control) is not { } host) return null;
        host.Open?.Close();
        var made = new CardPopover(host, control, edge, gap, shift, matchesWidth, takesKeyboard, first, closed);
        made.Show(body);
        return made;
    }

    /// What the card holds now: a finder's names as the search changes.
    public UIElement? Body
    {
        get => content.Content as UIElement;
        set => content.Content = value;
    }

    private void Show(UIElement body)
    {
        IsOpen = true;
        host.Open = this;
        content.Content = body;
        var shape = new Rectangle { RadiusX = 14, RadiusY = 14, Fill = Palette.Menu };
        var shadow = new Grid();
        card.Children.Add(shadow);
        card.Children.Add(shape);
        // The rim over what the card holds, so a lit row never covers it.
        card.Children.Add(new Border { CornerRadius = new CornerRadius(14), Child = content });
        card.Children.Add(new Border { CornerRadius = new CornerRadius(14), BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), IsHitTestVisible = false });
        Motion.Shadow(shadow, shape, () => Palette.DropShadow.Color, 44, 14);
        layer.Children.Add(card);
        if (host.RowDefinitions.Count > 1) Grid.SetRowSpan(layer, host.RowDefinitions.Count);
        if (host.ColumnDefinitions.Count > 1) Grid.SetColumnSpan(layer, host.ColumnDefinitions.Count);
        Canvas.SetZIndex(layer, 10);
        // A press outside closes it and goes no further; one on the card is the card's own.
        layer.PointerPressed += (_, e) =>
        {
            if (Within(e.OriginalSource as DependencyObject, card)) return;
            e.Handled = true;
            Close();
        };
        // Unseen until it has its place, so it never flashes at the page's corner.
        layer.Opacity = 0;
        host.Children.Add(layer);
        layer.LayoutUpdated += Place;
        control.Unloaded += Gone;
        window = host.XamlRoot?.Content;
        window?.AddHandler(UIElement.KeyDownEvent, keys, false);
        layer.Loaded += (_, _) =>
        {
            Place(null, new object());
            Motion.Ease(layer, TimeSpan.FromMilliseconds(120));
            layer.Opacity = 1;
            if (takesKeyboard && (first ?? FocusManager.FindFirstFocusableElement(card)) is Control it) it.Focus(FocusState.Programmatic);
        };
    }

    private static bool Within(DependencyObject? view, DependencyObject ancestor)
    {
        for (var at = view; at is not null; at = VisualTreeHelper.GetParent(at)) if (ReferenceEquals(at, ancestor)) return true;
        return false;
    }

    private void Gone(object sender, RoutedEventArgs e) => Close();

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        SecondClick.Swallow();
        if (host.Open == this) host.Open = null;
        layer.LayoutUpdated -= Place;
        control.Unloaded -= Gone;
        window?.RemoveHandler(UIElement.KeyDownEvent, keys);
        // The keyboard goes back to what opened the card, when the card had it.
        var hadKeyboard = host.XamlRoot is { } root && Within(FocusManager.GetFocusedElement(root) as DependencyObject, card);
        host.Children.Remove(layer);
        content.Content = null;
        if (hadKeyboard && control.IsLoaded && FocusManager.FindFirstFocusableElement(control) is Control back) back.Focus(FocusState.Programmatic);
        else if (hadKeyboard && control is Control { IsTabStop: true } self) self.Focus(FocusState.Programmatic);
        closed?.Invoke();
    }

    /// Puts the card under its control, over it when there is no room below, and always whole inside the panel. Followed on every layout, so a
    /// page that moves or a window that changes size keeps the two together.
    private void Place(object? sender, object e)
    {
        if (!IsOpen || host.ActualWidth <= 0 || control.ActualWidth <= 0) return;
        Rect box;
        try { box = control.TransformToVisual(host).TransformBounds(new Rect(0, 0, control.ActualWidth, control.ActualHeight)); }
        catch (ArgumentException) { return; }
        if (matchesWidth && Math.Abs((double.IsNaN(card.Width) ? 0 : card.Width) - box.Width) > 0.5) card.Width = box.Width;
        if (card.ActualHeight <= 0) return;
        box.X += shift;
        var origin = Origin(new Size(card.ActualWidth, card.ActualHeight), box, edge, gap, new Size(host.ActualWidth, host.ActualHeight));
        var there = new Thickness(Math.Round(origin.X), Math.Round(origin.Y), 0, 0);
        if (Math.Abs(card.Margin.Left - there.Left) > 0.5 || Math.Abs(card.Margin.Top - there.Top) > 0.5) card.Margin = there;
    }

    public static Point Origin(Size card, Rect control, Edge edge, double gap, Size room)
    {
        var x = edge == Edge.Leading ? control.Left : control.Right - card.Width;
        var below = control.Bottom + gap;
        var above = control.Top - gap - card.Height;
        var y = below + card.Height > room.Height - Margin && above >= Margin ? above : below;
        return new Point(Math.Min(Math.Max(Margin, x), Math.Max(Margin, room.Width - Margin - card.Width)),
                         Math.Min(Math.Max(Margin, y), Math.Max(Margin, room.Height - Margin - card.Height)));
    }
}

/// A menu in a card: `CardMenuItem`s, with `CardMenuRule` between groups. The arrow keys move between its items.
public sealed partial class CardMenu : StackPanel
{
    public CardMenu(IEnumerable<UIElement> items, double width = 208)
    {
        Padding = new Thickness(6, 7, 6, 7);
        Width = width;
        foreach (var item in items) Children.Add(item);
        KeyDown += (_, e) =>
        {
            var step = e.Key switch { Windows.System.VirtualKey.Down => 1, Windows.System.VirtualKey.Up => -1, _ => 0 };
            if (step == 0) return;
            var choices = Children.OfType<CardMenuItem>().Where(i => i.IsEnabled).ToList();
            if (choices.Count == 0) return;
            var at = choices.FindIndex(i => i.FocusState != FocusState.Unfocused);
            choices[Math.Clamp(at < 0 ? 0 : at + step, 0, choices.Count - 1)].Focus(FocusState.Keyboard);
            e.Handled = true;
        };
    }
}

public sealed partial class CardMenuItem : PlainButton
{
    public CardMenuItem(string title, Action action, bool isDestructive = false, bool isChosen = false, bool isEnabled = true)
    {
        var words = Ui.Text(title, 13.5, isDestructive ? Palette.Negative : Palette.Label, FontWeights.Medium);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(words);
        if (isChosen)
        {
            var tick = Ui.Image("checkmark", 11, Palette.AccentText);
            tick.FontWeight = FontWeights.Bold;
            Grid.SetColumn(tick, 1);
            row.Children.Add(tick);
        }
        var face = new Border { Height = 34, Padding = new Thickness(11, 0, 11, 0), CornerRadius = new CornerRadius(8), Child = row, Opacity = isEnabled ? 1 : 0.45 };
        Content = face;
        IsEnabled = isEnabled;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        if (isChosen) AutomationProperties.SetItemStatus(this, "Selected");
        Hover.Track(this, (hovering, _) => face.Background = hovering && IsEnabled ? Palette.Fill : null);
    }
}

public static class CardMenuRule
{
    public static UIElement Make()
    {
        var line = Hairline.Make();
        line.Margin = new Thickness(4, 6, 4, 6);
        return line;
    }
}

/// A line with a box to tick, in a card or a sheet: the whole line is the button.
public sealed partial class CheckLine : PlainButton
{
    private readonly CheckBoxMark box;
    private readonly TextBlock words;
    private bool isOn;

    public CheckLine(string title, bool isOn, Action toggle, UIElement? trailing = null, bool isQuiet = false)
    {
        this.isOn = isOn;
        box = new CheckBoxMark(isOn);
        words = Ui.Text(title, 13.5, isQuiet ? Palette.Label2 : Palette.Label, FontWeights.Medium);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(words, 1);
        row.Children.Add(box);
        row.Children.Add(words);
        if (trailing is FrameworkElement end)
        {
            end.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(end, 2);
            row.Children.Add(end);
        }
        var face = new Border { Height = 34, Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(8), Child = row };
        Content = face;
        Click += (_, _) => toggle();
        Hover.Track(this, (hovering, _) => face.Background = hovering ? Palette.Fill : null);
        AutomationProperties.SetName(this, title);
        Paint();
    }

    public bool IsOn
    {
        get => isOn;
        set { isOn = value; Paint(); }
    }

    private void Paint()
    {
        box.IsOn = isOn;
        AutomationProperties.SetItemStatus(this, isOn ? "Ticked" : "Not ticked");
    }
}

/// The box of a `CheckLine` (`CheckBox` on the Mac, whose name WinUI's own control has here).
public sealed partial class CheckBoxMark : Grid
{
    private readonly Border on;
    private readonly Border off;

    public CheckBoxMark(bool isOn)
    {
        Width = Height = 17;
        VerticalAlignment = VerticalAlignment.Center;
        var tick = Ui.Image("checkmark", 9.5, Palette.OnAccent);
        tick.FontWeight = FontWeights.ExtraBold;
        on = new Border { CornerRadius = new CornerRadius(5), Background = Palette.AccentColor, Child = tick };
        off = new Border { CornerRadius = new CornerRadius(5), BorderBrush = Palette.Glyph3, BorderThickness = new Thickness(1.6) };
        Children.Add(off);
        Children.Add(on);
        IsOn = isOn;
    }

    public bool IsOn
    {
        set
        {
            on.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
            off.Visibility = value ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
