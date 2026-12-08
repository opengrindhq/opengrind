// Ported in part: the form as cards (`OpenGrindFormStyle`), a row's label and control (`OpenGrindRowStyle`, `SettingLabel`), the switch row and the slider.
// SwiftUI's `Form` of `Section`s becomes a list of `SettingsSection`s built by each pane; the look is applied here once.
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace OpenGrind.App;

// How every Settings pane looks, applied once by the Settings shell (`SettingsPaneView`), so a pane is written as a list of sections and rows
// and comes out in OpenGrind's style: each section a card with a small header, rows split by hairlines, the label (and an optional second line)
// on the left and the control on the right.

/// One section of a pane: a small header, the rows of its card, and a footer under the card.
public sealed class SettingsSection(string? header, IEnumerable<UIElement> rows, UIElement? footer = null)
{
    public string? Header { get; } = header;
    /// A header that is more than words ("Claude" and a "Needed" dot).
    public UIElement? HeaderView { get; init; }
    public List<UIElement> Rows { get; } = [.. rows];
    public UIElement? Footer { get; } = footer;
    /// Drawn without its card: a header of the pane's own, a button, a warning box (the Mac's `settingsBare()`).
    public bool Bare { get; init; }
    /// Stays in the column of the section before it, however many columns the page has (the Mac's `settingsKeepsWithPrevious()`).
    public bool KeepsWithPrevious { get; set; }

    public SettingsSection(string? header, UIElement row, UIElement? footer = null) : this(header, [row], footer) { }

    /// A footer of words.
    public static TextBlock FooterText(string text)
    {
        var line = Ui.Text(text, 11.5, Palette.Label3);
        line.TextWrapping = TextWrapping.Wrap;
        line.LineHeight = 11.5 * 1.19 + 2;
        return line;
    }
}

/// A form as cards: Settings' sections.
public static class OpenGrindFormStyle
{
    /// Past one column, cards side by side: fields keep their widths and the page is used. A card with the width to itself lays its rows across.
    public static ScrollViewer Build(IEnumerable<SettingsSection> sections)
    {
        var masonry = new PageMasonry(480, 26, maxColumns: 3) { Margin = new Thickness(Metrics.PageMargin, 22, Metrics.PageMargin, 44) };
        foreach (var section in sections) masonry.Children.Add(PageMasonry.KeepsWithPrevious(new SettingsSectionCard(section), section.KeepsWithPrevious));
        return new ScrollViewer
        {
            Content = masonry, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            HorizontalScrollMode = ScrollMode.Disabled, VerticalAlignment = VerticalAlignment.Stretch,
        };
    }
}

public sealed partial class SettingsSectionCard : UserControl
{
    /// A label and its control. A card as wide as two of these, which is one with the width to itself, lays its rows across, with a line between them
    /// so that a control is read with its own label and not the next one along.
    private const double RowMinimum = 460;

    public SettingsSectionCard(SettingsSection section)
    {
        var column = new StackPanel { Spacing = 8 };
        if (section.HeaderView is { } custom)
        {
            custom.SetValue(MarginProperty, new Thickness(2, 0, 0, 0));
            column.Children.Add(custom);
        }
        else if (!string.IsNullOrEmpty(section.Header))
        {
            var header = Ui.Text(section.Header.ToUpperInvariant(), 10, Palette.Label3, FontWeights.SemiBold);
            header.CharacterSpacing = Font.Tracking(0.8, 10);
            header.Margin = new Thickness(2, 0, 0, 0);
            column.Children.Add(header);
        }
        var rows = section.Rows;
        if (section.Bare)
        {
            // Drawn by the section itself, with no card.
            var bare = new StackPanel { Spacing = 8 };
            foreach (var row in rows) bare.Children.Add(row);
            column.Children.Add(bare);
            if (section.Footer is { } under)
            {
                under.SetValue(MarginProperty, new Thickness(2, 0, 2, 0));
                column.Children.Add(under);
            }
            Content = column;
            IsTabStop = false;
            return;
        }
        var grid = new RowGrid(rows.Count, i => Row(rows[i]), RowRule.Between(16, 0), minimum: RowMinimum, spacing: 0, columnRule: true, fillsWidth: true);
        var card = new Border
        {
            Background = Palette.Card, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Child = grid,
        };
        column.Children.Add(card);
        if (section.Footer is { } footer)
        {
            footer.SetValue(MarginProperty, new Thickness(2, 0, 2, 0));
            column.Children.Add(footer);
        }
        Content = column;
        IsTabStop = false;
    }

    private static FrameworkElement Row(UIElement row) => new Border
    {
        Padding = new Thickness(16, 11, 16, 11), MinHeight = 50, Child = row, HorizontalAlignment = HorizontalAlignment.Stretch,
    };
}

/// Rows of a form: the label (and any second line under it) on the left, the content on the right.
public static class SettingsRows
{
    /// A setting's label: the first line as the name, any after it as a quieter line beneath.
    public static StackPanel Label(string name, params string?[] lines)
    {
        var column = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
        var title = Ui.Text(name, 13, Palette.Label, FontWeights.Medium);
        title.TextWrapping = TextWrapping.Wrap;
        column.Children.Add(title);
        foreach (var line in lines.OfType<string>())
        {
            var quiet = Ui.Text(line, 11.5, Palette.Label3);
            quiet.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(quiet);
        }
        return column;
    }

    /// `LabeledContent`: the label left, the control right. `stretch` gives the control the room left over (a slider). A control that fits itself to the room
    /// it is offered (buttons side by side or stacked) is laid out by `AdaptiveLabeledRow`, which offers it what the label leaves.
    public static FrameworkElement Labeled(UIElement label, FrameworkElement content, bool stretch = false)
    {
        if (content is SideBySideOrStacked) return new AdaptiveLabeledRow(label, content);
        var row = new Grid { ColumnSpacing = 16 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = stretch ? GridLength.Auto : new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = stretch ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
        if (label is FrameworkElement l) { l.MinWidth = 0; }
        Grid.SetColumn(content, 1);
        if (content is FrameworkElement c)
        {
            c.VerticalAlignment = VerticalAlignment.Center;
            c.HorizontalAlignment = stretch ? HorizontalAlignment.Stretch : HorizontalAlignment.Right;
        }
        row.Children.Add(label);
        row.Children.Add(content);
        return row;
    }

    public static FrameworkElement Labeled(string name, FrameworkElement content, params string?[] lines) => Labeled(Label(name, lines), content);

    /// A control's value as text: 13 pt in the second label colour.
    public static TextBlock Value(string text, Brush? color = null, bool mono = false)
    {
        var value = Ui.Text(text, mono ? 12 : 13, color ?? Palette.Label2, mono: mono);
        value.TextWrapping = TextWrapping.Wrap;
        value.TextAlignment = TextAlignment.Right;
        value.IsTextSelectionEnabled = true;
        return value;
    }

    /// A switch with its label: the whole row flips it, its words too, as a checkbox's title does.
    public static FrameworkElement Toggle(string name, string? line, bool isOn, Action<bool> changed)
    {
        var toggle = new OpenGrindSwitch(isOn, changed, name);
        var row = new Grid { ColumnSpacing = 12, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var label = Label(name, line);
        toggle.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(toggle, 1);
        row.Children.Add(label);
        row.Children.Add(toggle);
        row.Tapped += (_, e) =>
        {
            if (e.OriginalSource is DependencyObject source && IsInside(source, toggle)) return;
            toggle.Flip();
        };
        AutomationProperties.SetName(row, name);
        return row;
    }

    private static bool IsInside(DependencyObject node, DependencyObject ancestor)
    {
        for (var at = node; at is not null; at = VisualTreeHelper.GetParent(at)) if (ReferenceEquals(at, ancestor)) return true;
        return false;
    }

    /// A row that is only words: a note inside a card.
    public static TextBlock Note(string text, Brush? color = null)
    {
        var note = Ui.Text(text, 13, color ?? Palette.Label2);
        note.TextWrapping = TextWrapping.Wrap;
        return note;
    }
}

/// A label and a control that fits itself to the room it is offered: the label takes its natural width first (a gap of 16 on each side of the spacer), the
/// control is offered what is left, and the label takes what the control leaves, wrapping. This is what SwiftUI's `HStack` with a `ViewThatFits` inside does.
public sealed partial class AdaptiveLabeledRow : Panel
{
    private const double Gap = 32;
    private readonly UIElement label, content;

    public AdaptiveLabeledRow(UIElement label, UIElement content)
    {
        this.label = label;
        this.content = content;
        Children.Add(label);
        Children.Add(content);
    }

    protected override Windows.Foundation.Size MeasureOverride(Windows.Foundation.Size available)
    {
        var width = double.IsFinite(available.Width) ? available.Width : 10_000;
        label.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
        content.Measure(new Windows.Foundation.Size(Math.Max(0, width - label.DesiredSize.Width - Gap), double.PositiveInfinity));
        var contentWidth = content.DesiredSize.Width;
        label.Measure(new Windows.Foundation.Size(Math.Max(0, width - contentWidth - 16), double.PositiveInfinity));
        return new Windows.Foundation.Size(width, Math.Max(label.DesiredSize.Height, content.DesiredSize.Height));
    }

    protected override Windows.Foundation.Size ArrangeOverride(Windows.Foundation.Size final)
    {
        var contentWidth = content.DesiredSize.Width;
        label.Arrange(new Windows.Foundation.Rect(0, (final.Height - label.DesiredSize.Height) / 2, Math.Max(0, final.Width - contentWidth - 16), label.DesiredSize.Height));
        content.Arrange(new Windows.Foundation.Rect(Math.Max(0, final.Width - contentWidth), (final.Height - content.DesiredSize.Height) / 2, contentWidth, content.DesiredSize.Height));
        return final;
    }
}

/// A slider of steps with a word at each end ("Patient", "Snappy"): a track with ticks and a knob that stops on a tick.
public sealed partial class SettingsSlider : UserControl
{
    private readonly int steps;
    private readonly Action<int> changed;
    private readonly Grid track = new() { Height = 22, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
    private readonly Border bar = new() { Height = 4, CornerRadius = new CornerRadius(2), Background = Palette.FillStrong, VerticalAlignment = VerticalAlignment.Center };
    // The Mac's stepped slider is a grey track with no accent fill.
    private readonly Border filled = new() { Height = 4, CornerRadius = new CornerRadius(2), Background = Palette.FillStrong, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly Border knob = new()
    {
        Width = 18, Height = 18, CornerRadius = new CornerRadius(9), Background = Palette.Thumb, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1),
        HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center,
    };
    private readonly Canvas ticks = new() { IsHitTestVisible = false };
    private int index;

    public SettingsSlider(int steps, int index, string low, string high, Action<int> changed, string label)
    {
        this.steps = steps;
        this.index = index;
        this.changed = changed;
        track.Children.Add(bar);
        track.Children.Add(filled);
        track.Children.Add(ticks);
        track.Children.Add(knob);
        track.Margin = new Thickness(9, 0, 9, 0);
        var lowWords = Ui.Text(low, 11, Palette.Label2);
        var highWords = Ui.Text(high, 11, Palette.Label2);
        lowWords.VerticalAlignment = highWords.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 6 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(track, 1);
        Grid.SetColumn(highWords, 2);
        row.Children.Add(lowWords);
        row.Children.Add(track);
        row.Children.Add(highWords);
        Content = row;
        IsTabStop = true;
        AutomationProperties.SetName(this, label);
        track.SizeChanged += (_, _) => Place();
        track.PointerPressed += (_, e) => { track.CapturePointer(e.Pointer); Pick(e); };
        track.PointerMoved += (_, e) => { if (track.PointerCaptures?.Count > 0) Pick(e); };
        track.PointerReleased += (_, e) => track.ReleasePointerCapture(e.Pointer);
        KeyDown += (_, e) =>
        {
            var step = e.Key switch { Windows.System.VirtualKey.Left or Windows.System.VirtualKey.Down => -1, Windows.System.VirtualKey.Right or Windows.System.VirtualKey.Up => 1, _ => 0 };
            if (step == 0) return;
            e.Handled = true;
            Move(Math.Clamp(this.index + step, 0, steps - 1));
        };
        Place();
    }

    private void Pick(PointerRoutedEventArgs e)
    {
        var width = Math.Max(1, track.ActualWidth - knob.Width);
        var x = e.GetCurrentPoint(track).Position.X - knob.Width / 2;
        Move(Math.Clamp((int)Math.Round(x / width * (steps - 1)), 0, steps - 1));
    }

    private void Move(int to)
    {
        if (to == index) return;
        index = to;
        Place();
        changed(to);
    }

    private void Place()
    {
        var room = Math.Max(0, track.ActualWidth - knob.Width);
        var x = steps <= 1 ? 0 : room * index / (steps - 1);
        knob.Margin = new Thickness(x, 0, 0, 0);
        filled.Width = x + knob.Width / 2;
        ticks.Children.Clear();
        for (var i = 0; i < steps; i++)
        {
            var at = steps <= 1 ? 0 : room * i / (steps - 1) + knob.Width / 2;
            var tick = new Microsoft.UI.Xaml.Shapes.Rectangle { Width = 1, Height = 6, Fill = Palette.Glyph3 };
            Canvas.SetLeft(tick, at - 0.5);
            Canvas.SetTop(tick, 8);
            ticks.Children.Add(tick);
        }
    }
}
