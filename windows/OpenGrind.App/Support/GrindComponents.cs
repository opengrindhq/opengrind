// Ported in part: the section title, the empty states, tags, the pin button, company tiles, the card, the page header with its back button, Ago,
// WithAIMark, QuestionStatusTag, TierTag, FillBar, ProgressRing, ProgressSummary and RowDeleteButton. Missing: Stat, which the library's
// other pages need.
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A section's title, the same on every section's first page, and under it one line about the page when there is something to say.
public sealed partial class ScreenTitle : UserControl
{
    public ScreenTitle() : this("") { }

    public ScreenTitle(string title, string? subtitle = null)
    {
        Title = title;
        Subtitle = subtitle;
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(ScreenTitle), new PropertyMetadata("", (d, _) => ((ScreenTitle)d).Build()));

    public string? Subtitle
    {
        get => (string?)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(ScreenTitle), new PropertyMetadata(null, (d, _) => ((ScreenTitle)d).Build()));

    private void Build()
    {
        var title = new TextBlock { Text = Title, Foreground = Palette.Label };
        Font.Display(title, 26, FontWeights.Bold);
        title.LineHeight = 32;
        title.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
        var column = Ui.Column(4, title);
        if (!string.IsNullOrEmpty(Subtitle))
        {
            var line = Ui.Text(Subtitle, 13, Palette.Label2);
            line.MaxWidth = 720;
            line.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(line);
        }
        Content = column;
        IsTabStop = false;
        AutomationProperties.SetHeadingLevel(this, AutomationHeadingLevel.Level1);
        AutomationProperties.SetName(this, Title);
    }
}

/// An empty state inside a page: a glyph, a line, maybe an action.
public sealed partial class EmptyNote : UserControl
{
    public EmptyNote(string systemImage, string title, string message, UIElement? action = null)
    {
        var tile = new Border
        {
            Width = 42, Height = 42, CornerRadius = new CornerRadius(11), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = Ui.Image(systemImage, 18, Palette.Label2), HorizontalAlignment = HorizontalAlignment.Center,
        };
        var head = Ui.Text(title, 14, Palette.Label, FontWeights.SemiBold);
        var line = Ui.Text(message, 12.5, Palette.Label2);
        line.TextAlignment = TextAlignment.Center;
        line.MaxWidth = 360;
        line.TextWrapping = TextWrapping.Wrap;
        head.HorizontalAlignment = line.HorizontalAlignment = HorizontalAlignment.Center;
        var column = Ui.Column(10, tile, head, line);
        if (action is FrameworkElement a)
        {
            a.Margin = new Thickness(0, 4, 0, 0);
            a.HorizontalAlignment = HorizontalAlignment.Center;
            column.Children.Add(a);
        }
        column.Padding = new Thickness(0, 28, 0, 28);
        column.HorizontalAlignment = HorizontalAlignment.Stretch;
        Content = column;
        IsTabStop = false;
    }
}

/// The one empty state for a catalog with no questions at all (the first update hasn't arrived), on Home and Explore.
public static class NoQuestionsYet
{
    public static FrameworkElement Make() =>
        new EmptyNote("tray", "No questions on this PC yet", "They arrive with the first update.") { Margin = new Thickness(0, 40, 0, 0) };
}

/// A small filled or outlined label: Core, Stretch, No write-up yet, Yours, New, Variant.
public sealed partial class Tag : UserControl
{
    public enum ToneKind { Accent, Neutral, Warning, Positive, OutlineWarning, OutlineAccent }

    /// `truncates`: a tag of someone's own words, which can be longer than the room it has. The rest are a word or two and never give up any.
    public Tag(string text, ToneKind tone = ToneKind.Neutral, bool truncates = false)
    {
        var foreground = tone switch
        {
            ToneKind.Accent or ToneKind.OutlineAccent => Palette.AccentText,
            ToneKind.Neutral => Palette.Label2,
            ToneKind.Warning or ToneKind.OutlineWarning => Palette.Warning,
            _ => Palette.Positive,
        };
        var fill = tone switch
        {
            ToneKind.Accent => Palette.AccentTint,
            ToneKind.Neutral => Palette.Fill,
            ToneKind.Warning => Palette.WarningFill,
            ToneKind.Positive => Palette.PositiveFill,
            _ => null,
        };
        var block = Ui.Text(text, 10.5, foreground, FontWeights.SemiBold);
        block.MaxLines = 1;
        block.VerticalAlignment = VerticalAlignment.Center;
        if (truncates) block.TextTrimming = TextTrimming.CharacterEllipsis;
        var box = new Border { Height = 18, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(4), Background = fill, Child = block };
        if (tone is ToneKind.OutlineWarning or ToneKind.OutlineAccent)
        {
            box.BorderBrush = foreground;
            box.BorderThickness = new Thickness(1);
        }
        Content = box;
        IsTabStop = false;
    }
}

/// Pin or unpin a list or a company: the same control on every page that has one.
public sealed partial class PinButton : UserControl
{
    /// `flush`: on the page's right edge, where its words line up with what's under it.
    public PinButton(bool isPinned, string name, Action action, bool flushTrailing = false)
    {
        var button = new OpenGrindButton(OpenGrindButton.Label(isPinned ? "pin.fill" : "pin", isPinned ? "Pinned" : "Pin", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        button.Click += (_, _) => action();
        button.Help(isPinned ? "Unpin from the sidebar" : "Pin to the sidebar");
        AutomationProperties.SetName(button, isPinned ? $"Unpin {name}" : $"Pin {name}");
        Content = button;
        if (flushTrailing) Margin = new Thickness(0, 0, -OpenGrindButton.Inset(OpenGrindButton.Size.Small), 0);
        IsTabStop = false;
        TopRow.Register(button);
    }
}

/// Copy link: the page on screen's address on the web, which opens the app where it is installed and the page where it isn't. A company's
/// link names the role and level chosen when it is pressed.
public sealed partial class CopyLinkButton : UserControl
{
    public CopyLinkButton(AppModel app)
    {
        OpenGrindButton Make(bool copied)
        {
            var button = new OpenGrindButton(OpenGrindButton.Label(copied ? "checkmark" : "link", copied ? "Copied" : "Copy link", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            button.Help("Copy a link to this page");
            AutomationProperties.SetName(button, "Copy link");
            TopRow.Register(button);
            button.Click += async (_, _) =>
            {
                if (app.PageLink is not { } page) return;
                var package = new Windows.ApplicationModel.DataTransfer.DataPackage();
                package.SetText(page.WebAddress);
                Windows.ApplicationModel.DataTransfer.Clipboard.SetContent(package);
                Content = Make(copied: true);
                await Task.Delay(1500);
                Content = Make(copied: false);
            };
            return button;
        }
        Content = Make(copied: false);
        IsTabStop = false;
    }
}

/// A company's monogram on a soft tile: the first letter of its name.
public sealed partial class CompanyTile : UserControl
{
    public CompanyTile(string name, double size = 26)
    {
        var first = name.EnumerateRunes().Select(r => r.ToString()).FirstOrDefault() ?? "?";
        var letter = Ui.Text(first.ToUpperInvariant(), size * 0.46, Palette.Label2, FontWeights.Bold);
        letter.HorizontalAlignment = HorizontalAlignment.Center;
        letter.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Width = size, Height = size, CornerRadius = new CornerRadius(size * 0.27), Background = Palette.Raised2, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = letter,
        };
        IsTabStop = false;
        Width = size;
        Height = size;
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }
}

/// A raised card on a panel.
public static class Card
{
    public static Border Make(UIElement content, double padding = 16, double radius = 10) => new()
    {
        Padding = new Thickness(padding), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(radius), Child = content,
    };
}

/// The top row of a page in the library: the way back when there is one, the title, and actions on the right. It sits in the window's toolbar
/// row, inside the panel.
public sealed partial class PageHeader : UserControl
{
    public PageHeader(AppModel app, string? title = null, UIElement? actions = null, Brush? background = null)
    {
        var row = new Grid { Padding = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0), Height = Metrics.ToolbarHeight - Metrics.Gutter, ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var lead = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        if (app.CanGoBack) lead.Children.Add(new BackButton(app));
        if (app.RandomRound is not null)
        {
            lead.Children.Add(new Border { Width = 1, Height = 16, Background = Palette.Line2, Margin = new Thickness(2, 0, 2, 0), VerticalAlignment = VerticalAlignment.Center });
            var another = new OpenGrindButton(RandomLabel.Make("Another random question"));
            another.Click += (_, _) => app.OpenAnotherRandomQuestion();
            AutomationProperties.SetName(another, "Another random question");
            TopRow.Register(another);
            lead.Children.Add(another);
        }
        if (title is not null)
        {
            var words = Ui.Text(title, 13, Palette.Label, FontWeights.SemiBold);
            words.VerticalAlignment = VerticalAlignment.Center;
            words.IsHitTestVisible = false;
            lead.Children.Add(words);
        }
        row.Children.Add(lead);
        // Copy link sits before the page's own actions, and moves clear of the caption buttons with them.
        if (app.PageLink is not null) actions = actions is null ? new CopyLinkButton(app) : Ui.Row(10, new CopyLinkButton(app), actions);
        if (actions is FrameworkElement a)
        {
            a.VerticalAlignment = VerticalAlignment.Center;
            CaptionArea.KeepClear(a);
            Grid.SetColumn(a, 2);
            row.Children.Add(a);
        }
        Content = new Border { Background = background ?? Palette.Panel, Child = row };
        IsTabStop = false;
        Canvas.SetZIndex(this, 1);
    }
}

/// "‹ Amazon": Back (Ctrl+[), named for the place it returns to.
public sealed partial class BackButton : UserControl
{
    public BackButton(AppModel app)
    {
        Content = new BackLink(app.BackTitle, "Ctrl+[", app.Back);
        IsTabStop = false;
    }
}

/// How every way back looks and reads: "‹ Amazon", named for where it goes. The report and a practice attempt, which have their own top row,
/// use it too.
public sealed partial class BackLink : UserControl
{
    /// `compresses`: a room's top row is shared with its title, phases and Finish: there the name takes what the row can give it.
    public BackLink(string title, string? shortcut, Action action, bool compresses = false)
    {
        var chevron = Ui.Image("chevron.left", 11, Palette.Label2);
        chevron.FontWeight = FontWeights.Bold;
        chevron.ClearValue(TextBlock.ForegroundProperty);
        var words = OpenGrindButton.Words(title, OpenGrindButton.Kind.Ghost);
        // As wide as the name, up to a long question's title.
        if (!compresses) words.MaxWidth = 380;
        var button = new OpenGrindButton(Ui.Row(5, chevron, words), OpenGrindButton.Kind.Ghost);
        button.Click += (_, _) => action();
        button.Help($"Back to {title}" + (shortcut is null ? "" : $" ({shortcut})"));
        AutomationProperties.SetName(button, $"Back to {title}");
        Content = button;
        Margin = new Thickness(-OpenGrindButton.Inset(OpenGrindButton.Size.Regular), 0, 0, 0);
        IsTabStop = false;
        TopRow.Register(button);
    }
}

/// How long ago, in the one way the app says it: "Today", "11 days ago", "Last month", "3 months ago".
public static class Ago
{
    /// For a date only known to the month, such as "last asked": whole calendar months in UTC.
    public static string Month(DateTimeOffset? date, DateTimeOffset? now = null) =>
        date is not { } d || d <= DateTimeOffset.MinValue.AddYears(1) ? "Not known" : Months(MonthsBetween(d, now ?? DateTimeOffset.Now));

    /// For a date known to the day. Past a month it reads as `Month` does.
    public static string Day(DateTimeOffset? date, DateTimeOffset? now = null)
    {
        if (date is not { } d || d <= DateTimeOffset.MinValue.AddYears(1)) return "Not known";
        var days = (int)(((now ?? DateTimeOffset.Now).ToLocalTime().Date - d.ToLocalTime().Date).TotalDays);
        return days switch
        {
            < 1 => "Today",
            1 => "Yesterday",
            < 30 => $"{days} days ago",
            < 60 => Months(1),
            _ => Months(days / 30),
        };
    }

    /// A sighting or an interview, at the precision its date is known to.
    public static string At(DateTimeOffset date, string precision, DateTimeOffset? now = null) =>
        precision == "day" ? Day(LocalDayOfUtc(date), now) : Month(date, now);

    /// A date known only to the day is stored as midnight UTC. It is that calendar day wherever you read it, so it becomes the same day here.
    private static DateTimeOffset LocalDayOfUtc(DateTimeOffset date)
    {
        var utc = date.UtcDateTime;
        return new DateTimeOffset(new DateTime(utc.Year, utc.Month, utc.Day, 0, 0, 0, DateTimeKind.Local));
    }

    /// The words for a count of whole months back.
    public static string Months(int back) => back switch
    {
        < 1 => "This month",
        1 => "Last month",
        < 24 => $"{back} months ago",
        _ => $"{back / 12} years ago",
    };

    /// Whole calendar months from `date` to `now`, in UTC.
    private static int MonthsBetween(DateTimeOffset date, DateTimeOffset now)
    {
        var a = date.UtcDateTime;
        var b = now.UtcDateTime;
        return (b.Year - a.Year) * 12 + b.Month - a.Month;
    }

    /// A sighting's or an interview's date at its precision, for a tooltip: "30 Oct 2026", "Oct 2026", "Q4 2026".
    public static string Dated(DateTimeOffset date, string precision)
    {
        var utc = date.UtcDateTime;
        var month = System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(utc.Month);
        return precision switch
        {
            "day" => $"{utc.Day} {month} {utc.Year}",
            "quarter" => $"Q{(utc.Month - 1) / 3 + 1} {utc.Year}",
            _ => $"{month} {utc.Year}",
        };
    }
}

/// Your status on a question: an empty ring, half filled (attempted), a tick (solved), a dashed ring for a question seen in interviews and not
/// written up.
public static class StatusGlyph
{
    /// `label` is what it stands for, when that isn't the status: a story written, a card known.
    public static FrameworkElement Make(QuestionStatus status, bool reported, double size = 16, string? label = null)
    {
        var grid = new Grid { Width = size, Height = size };
        var ringSize = size - 1.5;
        Ellipse Ring(Brush stroke) => new() { Width = ringSize, Height = ringSize, Stroke = stroke, StrokeThickness = 1.5 };
        if (reported)
        {
            var dashed = Ring(Palette.Glyph3);
            dashed.StrokeDashArray = [2.5 / 1.5, 2 / 1.5];
            grid.Children.Add(dashed);
        }
        else
        {
            switch (status)
            {
                case QuestionStatus.None:
                    grid.Children.Add(Ring(Palette.Glyph3));
                    break;
                case QuestionStatus.Attempted:
                    grid.Children.Add(Ring(Palette.Warning));
                    // Filled on the left, as Explore's table draws it.
                    var half = new Microsoft.UI.Xaml.Shapes.Path { Fill = Palette.Warning, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                    var r = size / 2;
                    var figure = new PathFigure { StartPoint = new Windows.Foundation.Point(r, 0), IsClosed = true };
                    figure.Segments.Add(new ArcSegment { Point = new Windows.Foundation.Point(r, size), Size = new Windows.Foundation.Size(r, r), SweepDirection = SweepDirection.Counterclockwise });
                    var geometry = new PathGeometry();
                    geometry.Figures.Add(figure);
                    half.Data = geometry;
                    half.Width = size;
                    half.Height = size;
                    grid.Children.Add(half);
                    break;
                default:
                    grid.Children.Add(new Ellipse { Width = size, Height = size, Fill = status == QuestionStatus.Solved ? Palette.Positive : Palette.Faded(Palette.Positive, 0.55) });
                    var tick = Ui.Image("checkmark", size * 0.5, Palette.Panel);
                    tick.FontWeight = FontWeights.Bold;
                    grid.Children.Add(tick);
                    break;
            }
        }
        grid.Help(label ?? (reported ? "Seen in interviews, not written up yet" : status.Title));
        AutomationProperties.SetName(grid, label ?? (reported ? "No write-up yet" : status.Title));
        return grid;
    }
}

/// "With AI": a Codebase format, or a question offering one, where an assistant is in the room. Violet, with the sparkles, on
/// the question page's formats and on list rows. `shortForm` says "AI" alone, beside the name of something an AI runs (the Learn and Interview
/// tiles), with `help` for what that means there.
public sealed partial class WithAIMark : UserControl
{
    public WithAIMark(bool compact = false, bool shortForm = false, string? help = null)
    {
        var row = Ui.Row(3, Ui.Image("sparkles", compact ? 8.5 : 9.5, Palette.Violet));
        if (!compact) row.Children.Add(Ui.Text(shortForm ? "AI" : "With AI", 10.5, Palette.Violet, FontWeights.SemiBold));
        row.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border { Height = 18, Padding = new Thickness(compact ? 4 : 6, 0, compact ? 4 : 6, 0), CornerRadius = new CornerRadius(4), Background = Palette.VioletFill, Child = row };
        IsTabStop = false;
        ToolTipService.SetToolTip(this, help ?? "An AI assistant is in the room, as in the AI-assisted rounds");
        AutomationProperties.SetName(this, "With AI");
    }
}

/// The question's catalog status as a tag: only "No write-up yet". Verified and Reviewed show nothing.
public static class QuestionStatusTag
{
    public static FrameworkElement? Make(string status) => status == "reported" ? new Tag("No write-up yet", Tag.ToneKind.OutlineWarning) : null;
}

/// A figure with its eyebrow: "TIMES · 12 MO" over "86".
public sealed partial class Stat : UserControl
{
    public Stat(string label, string value, double size = 26)
    {
        var number = new TextBlock { Text = value, Foreground = Palette.Label };
        Font.Display(number, size, FontWeights.Bold);
        Content = Ui.Column(6, new SectionLabel(label), number);
        IsTabStop = false;
    }
}
public static class TierTag
{
    public static Tag Make(OpenGrind.Dossier.CatalogLists.Tier tier) =>
        new(tier == OpenGrind.Dossier.CatalogLists.Tier.Core ? "Core" : "Stretch", tier == OpenGrind.Dossier.CatalogLists.Tier.Core ? Tag.ToneKind.Accent : Tag.ToneKind.Neutral);
}

/// A 5 pt bar in the brand gradient (list and goal progress).
public sealed partial class FillBar : UserControl
{
    private readonly Border fill = new() { HorizontalAlignment = HorizontalAlignment.Left, Background = Palette.BrandGradient };
    private double value;

    public FillBar(double value, double height = 5)
    {
        this.value = value;
        Height = height;
        fill.Height = height;
        fill.CornerRadius = new CornerRadius(height / 2);
        var grid = new Grid();
        grid.Children.Add(new Border { Height = height, CornerRadius = new CornerRadius(height / 2), Background = Palette.FillStrong });
        grid.Children.Add(fill);
        Content = grid;
        IsTabStop = false;
        SizeChanged += (_, _) => Fit();
        AutomationProperties.SetName(this, $"{(int)Math.Round(value * 100)} percent");
    }

    public double Value
    {
        get => value;
        set { this.value = value; Fit(); }
    }

    private void Fit() => fill.Width = Math.Max(0, Math.Min(1, value)) * ActualWidth;
}

/// A ring that fills clockwise, for pinned lists in the sidebar and a list's progress.
public sealed partial class ProgressRing : UserControl
{
    public ProgressRing(double value, double size = 14, double line = 2.5)
    {
        // The stroke is centred on the circle of `size`, so the ring is `line` wider than its frame, as SwiftUI's stroke is.
        var grid = new Grid { Width = size, Height = size };
        grid.Children.Add(new Ellipse { Width = size, Height = size, Stroke = Palette.Line2, StrokeThickness = line });
        value = Math.Max(0, Math.Min(1, value));
        if (value >= 0.9999)
        {
            grid.Children.Add(new Ellipse { Width = size, Height = size, Stroke = Palette.AccentColor, StrokeThickness = line });
        }
        else if (value > 0)
        {
            var c = size / 2;
            var r = size / 2;
            var angle = 2 * Math.PI * value;
            var figure = new PathFigure { StartPoint = new Windows.Foundation.Point(c, c - r) };
            figure.Segments.Add(new ArcSegment
            {
                Point = new Windows.Foundation.Point(c + r * Math.Sin(angle), c - r * Math.Cos(angle)), Size = new Windows.Foundation.Size(r, r),
                IsLargeArc = value > 0.5, SweepDirection = SweepDirection.Clockwise,
            });
            var geometry = new PathGeometry();
            geometry.Figures.Add(figure);
            grid.Children.Add(new Microsoft.UI.Xaml.Shapes.Path { Data = geometry, Stroke = Palette.AccentColor, StrokeThickness = line, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round });
        }
        Content = grid;
        IsTabStop = false;
    }
}

/// How far along a list is: a ring and "45 of 150 done", the same on Home and on a list's page.
public sealed partial class ProgressSummary : UserControl
{
    public ProgressSummary(int done, int total, double ringSize = 40)
    {
        var words = Ui.Text("", 13, Palette.Label2);
        words.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = $"{done:N0} of {total:N0}", FontWeight = Typefaces.Weight(FontWeights.SemiBold), Foreground = Palette.Label });
        words.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = " done" });
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = Ui.Row(10, new ProgressRing(HomeProgress.Fraction(done, total), ringSize, 5), words);
        IsTabStop = false;
        AutomationProperties.SetName(this, $"{done:N0} of {total:N0} done");
    }
}

/// A session's Delete on its row, in the slot `Slot` holds for it inside the row's own button: a button can't sit inside a button. Always there,
/// quiet until the row is hovered, as a company row's pin is.
public sealed partial class RowDeleteButton : PlainButton
{
    public const double Size = 28;
    /// From the slot to the row's trailing edge: the chevron, the gap before it and the row's padding.
    public const double Trailing = 10 + 16 + 14;
    private readonly TextBlock glyph;
    private bool rowHovered;

    /// A clear space the size of the button, laid out in the row.
    public static FrameworkElement Slot() => new Border { Width = Size, Height = Size };

    public RowDeleteButton(Action action, string label = "Delete this session")
    {
        glyph = Ui.Image("trash", 12.5, Palette.Glyph3);
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border { Width = Size, Height = Size, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent), Child = glyph };
        Width = Size;
        Height = Size;
        HorizontalAlignment = HorizontalAlignment.Right;
        VerticalAlignment = VerticalAlignment.Center;
        Margin = new Thickness(0, 0, Trailing, 0);
        Click += (_, _) => action();
        AutomationProperties.SetName(this, label);
        this.Help(label);
        Hover.Track(this, (hovering, pressed) => { Opacity = pressed ? 0.7 : 1; glyph.Foreground = hovering || rowHovered ? Palette.Label2 : Palette.Glyph3; });
    }

    /// The row's own hover: the glyph comes up from quiet.
    public bool RowHovered
    {
        set { rowHovered = value; glyph.Foreground = value ? Palette.Label2 : Palette.Glyph3; }
    }
}
