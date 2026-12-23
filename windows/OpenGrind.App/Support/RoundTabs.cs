using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;
using Windows.Foundation;

namespace OpenGrind.App;

/// One tab of a row of rounds: Home's, or an open list's with "3 of 28" beside the name.
public sealed record RoundTab(string Id, string Title, string? Detail = null);

/// Tabs over a rule, each for a kind of round. Those that don't fit are under More, which takes the name of the one picked there
/// (`HomeFile.TabsThatFit`). `tools` stand at the end of the same row.
public sealed partial class RoundTabs : Grid
{
    public const double RowHeight = 44;
    private readonly Action<string> choose;
    private readonly Grid room = new();
    private readonly StackPanel row = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly Border underline = new()
    {
        Height = 2, CornerRadius = new CornerRadius(1), Background = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom,
        HorizontalAlignment = HorizontalAlignment.Left, IsHitTestVisible = false, Opacity = 0,
    };
    private IReadOnlyList<RoundTab> tabs = [];
    private string selected = "";
    private string drawn = "";
    private readonly Dictionary<string, RoundTabButton> buttons = [];
    private RoundTabButton? more;
    private RoundTabButton? lit;
    private double lastX = -1, lastWidth = -1;
    private bool placed;
    private CardPopover? menu;

    public RoundTabs(Action<string> choose, FrameworkElement? tools = null)
    {
        this.choose = choose;
        Height = RowHeight;
        ColumnSpacing = 16;
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var rule = Hairline.Make();
        rule.VerticalAlignment = VerticalAlignment.Bottom;
        SetColumnSpan(rule, 2);
        Children.Add(rule);
        room.Children.Add(row);
        room.Children.Add(underline);
        Children.Add(room);
        if (tools is not null)
        {
            tools.VerticalAlignment = VerticalAlignment.Center;
            SetColumn(tools, 1);
            Children.Add(tools);
        }
        room.SizeChanged += (_, _) => Draw();
        // The lit tab moves when another's words change or More takes its place: the line follows at once, with no spring.
        row.LayoutUpdated += (_, _) => { if (Moved()) Slide(animated: false); };
        AutomationProperties.SetName(this, "Rounds");
        HomeTourRequest.Shared.Follow(this, box => { if (box is HomeTourRequest.BoxType.More) OpenMore(); else menu?.Close(); });
    }

    public void Show(IReadOnlyList<RoundTab> tabs, string selected)
    {
        this.tabs = tabs;
        this.selected = selected;
        Draw();
    }

    private double Gap => tabs.Count > 5 ? 22 : 26;

    private void Draw()
    {
        if (tabs.Count == 0) return;
        var widths = tabs.Select(Width).ToList();
        // The widest More can get: the longest name that can stand in its place, with the chevron.
        var widestMore = widths.Max() + RoundTabButton.Chevron;
        var count = room.ActualWidth > 0 ? HomeFile.TabsThatFit(widths, Gap, widestMore, room.ActualWidth) : tabs.Count;
        var picked = tabs.Skip(count).FirstOrDefault(t => t.Id == selected);
        var signature = $"{count}/{picked?.Id}/{string.Join("|", tabs.Select(t => $"{t.Id}·{t.Title}·{t.Detail}"))}";
        if (signature != drawn)
        {
            drawn = signature;
            menu?.Close();
            row.Children.Clear();
            buttons.Clear();
            more = null;
            row.Spacing = Gap;
            foreach (var tab in tabs.Take(count))
            {
                var button = new RoundTabButton(tab, opensMenu: false, () => choose(tab.Id));
                buttons[tab.Id] = button;
                row.Children.Add(button);
            }
            if (count < tabs.Count)
            {
                more = new RoundTabButton(picked ?? new RoundTab("more", "More"), opensMenu: true, OpenMore);
                AutomationProperties.SetName(more, picked is null ? "More rounds" : $"{picked.Title}, more rounds");
                row.Children.Add(more);
            }
        }
        foreach (var (id, button) in buttons) button.Selected = id == selected;
        if (more is not null) more.Selected = picked is not null;
        var now = buttons.GetValueOrDefault(selected) ?? (picked is not null ? more : null);
        if (ReferenceEquals(now, lit)) return;
        lit = now;
        underline.Opacity = lit is null ? 0 : placed ? 1 : 0;
        Slide(animated: placed);
    }

    private void OpenMore()
    {
        if (more is not { } button) return;
        if (menu is { IsOpen: true }) { menu.Close(); return; }
        var rest = tabs.Skip(buttons.Count).Select(tab => (UIElement)new CardMenuItem(tab.Title, () =>
        {
            menu?.Close();
            choose(tab.Id);
        }, isChosen: tab.Id == selected));
        menu = CardPopover.Open(button, new CardMenu(rest), gap: -2, shift: -15);
    }

    private static double Width(RoundTab tab) =>
        DropdownMetrics.TextWidth(tab.Title, 14, FontWeights.SemiBold) + (tab.Detail is { } detail ? 7 + DropdownMetrics.TextWidth(detail, 12.5, FontWeights.Medium) : 0);

    private bool Moved()
    {
        if (lit is not { ActualWidth: > 0, IsLoaded: true } tab) return false;
        var x = tab.TransformToVisual(room).TransformPoint(new Point(0, 0)).X;
        return Math.Abs(x - lastX) > 0.5 || Math.Abs(tab.ActualWidth - lastWidth) > 0.5;
    }

    private void Slide(bool animated)
    {
        if (lit is not { ActualWidth: > 0, IsLoaded: true } tab) return;
        var x = tab.TransformToVisual(room).TransformPoint(new Point(0, 0)).X;
        lastX = x;
        lastWidth = tab.ActualWidth;
        underline.Width = tab.ActualWidth;
        var offset = new System.Numerics.Vector3((float)x, 0, 0);
        if (animated) Motion.SpringTranslate(underline, offset, 0.28, 0.1); else Motion.Place(underline, offset);
        underline.Opacity = 1;
        placed = true;
    }
}

internal sealed partial class RoundTabButton : PlainButton
{
    public const double Chevron = 16;
    private readonly TextBlock words;
    private readonly TextBlock? chevron;
    private bool selected, hovering;

    public RoundTabButton(RoundTab tab, bool opensMenu, Action action)
    {
        // As wide as its bold self, so choosing a tab moves no other.
        var widest = Ui.Text(tab.Title, 14, Palette.Label, FontWeights.SemiBold);
        widest.Opacity = 0;
        AutomationProperties.SetAccessibilityView(widest, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        words = Ui.Text(tab.Title, 14, Palette.Label3, FontWeights.Medium);
        words.HorizontalAlignment = HorizontalAlignment.Center;
        var stack = new Grid { VerticalAlignment = VerticalAlignment.Center };
        stack.Children.Add(widest);
        stack.Children.Add(words);
        var row = Ui.Row(7, stack);
        if (tab.Detail is { } detail)
        {
            var count = Ui.Text(detail, 12.5, Palette.Label3, FontWeights.Medium);
            Microsoft.UI.Xaml.Documents.Typography.SetNumeralAlignment(count, FontNumeralAlignment.Tabular);
            count.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(count);
        }
        if (opensMenu)
        {
            chevron = Ui.Image("chevron.down", 9, Palette.Label3);
            chevron.FontWeight = FontWeights.Bold;
            chevron.Width = Chevron - 7;
            row.Children.Add(chevron);
        }
        Content = new Border { Height = RoundTabs.RowHeight, Child = row, Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Top;
        Click += (_, _) => action();
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        AutomationProperties.SetName(this, tab.Detail is { } said ? $"{tab.Title}, {said}" : tab.Title);
        Paint();
    }

    public bool Selected
    {
        get => selected;
        set { if (selected == value) return; selected = value; Paint(); }
    }

    private void Paint()
    {
        words.Foreground = selected ? Palette.Label : hovering ? Palette.Label2 : Palette.Label3;
        words.FontWeight = Typefaces.Weight(selected ? FontWeights.SemiBold : FontWeights.Medium);
        if (chevron is not null) chevron.Foreground = selected ? Palette.Label : Palette.Label3;
        AutomationProperties.SetItemStatus(this, selected ? "Selected" : "");
    }
}
