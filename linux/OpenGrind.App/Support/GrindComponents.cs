using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;
using ShapePath = Avalonia.Controls.Shapes.Path;

namespace OpenGrind.App;

public sealed class ScreenTitle : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<ScreenTitle, string>(nameof(Title), "");

    public static readonly StyledProperty<string?> SubtitleProperty =
        AvaloniaProperty.Register<ScreenTitle, string?>(nameof(Subtitle));

    public ScreenTitle() : this("") { }

    public ScreenTitle(string title, string? subtitle = null)
    {
        Title = title;
        Subtitle = subtitle;
        Build();
    }

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TitleProperty || change.Property == SubtitleProperty) Build();
    }

    private void Build()
    {
        var title = new TextBlock { Text = Title, Foreground = Palette.Label, HorizontalAlignment = HorizontalAlignment.Left };
        Font.Display(title, 26, FontWeight.Bold);
        var column = Ui.Column(5, title);
        column.HorizontalAlignment = HorizontalAlignment.Left;
        if (!string.IsNullOrEmpty(Subtitle))
        {
            var line = Ui.Text(Subtitle, 13, Palette.Label2);
            line.MaxWidth = 720;
            line.TextWrapping = TextWrapping.Wrap;
            line.HorizontalAlignment = HorizontalAlignment.Left;
            column.Children.Add(line);
        }
        Content = column;
        HorizontalAlignment = HorizontalAlignment.Left;
        Focusable = false;
        AutomationProperties.SetName(this, Title);
    }
}

public sealed class EmptyNote : UserControl
{
    public EmptyNote(string systemImage, string title, string message, Control? action = null)
    {
        var tile = new Border
        {
            Width = 42,
            Height = 42,
            CornerRadius = new CornerRadius(11),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Image(systemImage, 18, Palette.Label2),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        var head = Ui.Text(title, 14, Palette.Label, FontWeight.SemiBold);
        var line = Ui.Text(message, 12.5, Palette.Label2);
        line.TextAlignment = TextAlignment.Center;
        line.MaxWidth = 360;
        line.TextWrapping = TextWrapping.Wrap;
        head.HorizontalAlignment = line.HorizontalAlignment = HorizontalAlignment.Center;
        var column = Ui.Column(10, tile, head, line);
        if (action is not null)
        {
            action.Margin = new Thickness(0, 4, 0, 0);
            action.HorizontalAlignment = HorizontalAlignment.Center;
            column.Children.Add(action);
        }
        Content = new Border { Padding = new Thickness(0, 28, 0, 28), Child = column };
        Focusable = false;
    }
}

public static class NoQuestionsYet
{
    public static Control Make() =>
        new EmptyNote("tray", "No questions on this computer yet", "They arrive with the first update.") { Margin = new Thickness(0, 40, 0, 0) };
}

public sealed class Tag : UserControl
{
    public enum ToneKind { Accent, Neutral, Warning, Positive, OutlineWarning, OutlineAccent }

    public Tag(string text, ToneKind tone = ToneKind.Neutral, bool truncates = false)
    {
        var foreground = tone switch
        {
            ToneKind.Accent or ToneKind.OutlineAccent => Palette.AccentText,
            ToneKind.Neutral => Palette.Label2,
            ToneKind.Warning or ToneKind.OutlineWarning => Palette.Warning,
            _ => Palette.Positive,
        };
        IBrush? fill = tone switch
        {
            ToneKind.Accent => Palette.AccentTint,
            ToneKind.Neutral => Palette.Fill,
            ToneKind.Warning => Palette.WarningFill,
            ToneKind.Positive => Palette.PositiveFill,
            _ => null,
        };
        var block = Ui.Text(text, 10.5, foreground, FontWeight.SemiBold);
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
        Focusable = false;
    }
}

public sealed class PinButton : UserControl
{
    public PinButton(bool isPinned, string name, Action action, bool flushTrailing = false)
    {
        var button = new OpenGrindButton(OpenGrindButton.Label(isPinned ? "pin.fill" : "pin", isPinned ? "Pinned" : "Pin", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        button.Click += (_, _) => action();
        button.Help(isPinned ? "Unpin from the sidebar" : "Pin to the sidebar");
        AutomationProperties.SetName(button, isPinned ? $"Unpin {name}" : $"Pin {name}");
        Content = button;
        if (flushTrailing) Margin = new Thickness(0, 0, -OpenGrindButton.Inset(OpenGrindButton.Size.Small), 0);
        Focusable = false;
        TopRow.Register(button);
    }
}

public sealed class CompanyTile : UserControl
{
    public CompanyTile(string name, double size = 26)
    {
        var first = name.EnumerateRunes().Select(r => r.ToString()).FirstOrDefault() ?? "?";
        var letter = Ui.Text(first.ToUpperInvariant(), size * 0.46, Palette.Label2, FontWeight.Bold);
        letter.HorizontalAlignment = HorizontalAlignment.Center;
        letter.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Width = size,
            Height = size,
            CornerRadius = new CornerRadius(size * 0.27),
            Background = Palette.Raised2,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = letter,
        };
        Focusable = false;
        Width = size;
        Height = size;
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
    }
}

public static class Card
{
    public static Border Make(Control content, double padding = 16, double radius = 10) => new()
    {
        Padding = new Thickness(padding),
        Background = Palette.Raised,
        BorderBrush = Palette.Line,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(radius),
        Child = content,
    };
}

public sealed class BackLink : UserControl
{
    public BackLink(string title, string? shortcut, Action action, bool compresses = false)
    {
        var chevron = Ui.Image("chevron.left", 11, Palette.Label2);
        chevron.ClearValue(TextBlock.ForegroundProperty);
        var words = OpenGrindButton.Words(title, OpenGrindButton.Kind.Ghost);
        if (!compresses) words.MaxWidth = 380;
        var button = new OpenGrindButton(Ui.Row(5, chevron, words), OpenGrindButton.Kind.Ghost);
        button.Click += (_, _) => action();
        button.Help($"Back to {title}" + (shortcut is null ? "" : $" ({shortcut})"));
        AutomationProperties.SetName(button, $"Back to {title}");
        Content = button;
        Margin = new Thickness(-OpenGrindButton.Inset(OpenGrindButton.Size.Regular), 0, 0, 0);
        Focusable = false;
        TopRow.Register(button);
    }
}

public static class Ago
{
    public static string Month(DateTimeOffset? date, DateTimeOffset? now = null) =>
        date is not { } d || d <= DateTimeOffset.MinValue.AddYears(1) ? "Not known" : Months(MonthsBetween(d, now ?? DateTimeOffset.Now));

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

    public static string At(DateTimeOffset date, string precision, DateTimeOffset? now = null) =>
        precision == "day" ? Day(LocalDayOfUtc(date), now) : Month(date, now);

    private static DateTimeOffset LocalDayOfUtc(DateTimeOffset date)
    {
        var utc = date.UtcDateTime;
        return new DateTimeOffset(new DateTime(utc.Year, utc.Month, utc.Day, 0, 0, 0, DateTimeKind.Local));
    }

    public static string Months(int back) => back switch
    {
        < 1 => "This month",
        1 => "Last month",
        < 24 => $"{back} months ago",
        _ => $"{back / 12} years ago",
    };

    private static int MonthsBetween(DateTimeOffset date, DateTimeOffset now)
    {
        var a = date.UtcDateTime;
        var b = now.UtcDateTime;
        return (b.Year - a.Year) * 12 + b.Month - a.Month;
    }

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

public static class StatusGlyph
{
    public static Control Make(QuestionStatus status, bool reported, double size = 16, string? label = null)
    {
        var grid = new Grid { Width = size, Height = size };
        var ringSize = size - 1.5;
        Ellipse Ring(IBrush stroke) => new() { Width = ringSize, Height = ringSize, Stroke = stroke, StrokeThickness = 1.5 };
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
                    var r = size / 2;
                    var figure = new PathFigure
                    {
                        StartPoint = new Point(r, 0),
                        IsClosed = true,
                        Segments = [new ArcSegment { Point = new Point(r, size), Size = new Size(r, r), SweepDirection = SweepDirection.CounterClockwise }],
                    };
                    grid.Children.Add(new ShapePath
                    {
                        Fill = Palette.Warning,
                        Width = size,
                        Height = size,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Data = new PathGeometry { Figures = [figure] },
                    });
                    break;
                default:
                    grid.Children.Add(new Ellipse
                    {
                        Width = size,
                        Height = size,
                        Fill = status == QuestionStatus.Solved ? Palette.Positive : Palette.Faded(Palette.Positive, 0.55),
                    });
                    var tick = Ui.Image("checkmark", size * 0.5, Palette.Panel);
                    grid.Children.Add(tick);
                    break;
            }
        }
        grid.Help(label ?? (reported ? "Seen in interviews, not written up yet" : status.Title));
        AutomationProperties.SetName(grid, label ?? (reported ? "No write-up yet" : status.Title));
        return grid;
    }
}

public sealed class WithAIMark : UserControl
{
    public WithAIMark(bool compact = false)
    {
        var row = Ui.Row(3, Ui.Image("sparkles", compact ? 8.5 : 9.5, Palette.Violet));
        if (!compact) row.Children.Add(Ui.Text("With AI", 10.5, Palette.Violet, FontWeight.SemiBold));
        row.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 18,
            Padding = new Thickness(compact ? 4 : 6, 0, compact ? 4 : 6, 0),
            CornerRadius = new CornerRadius(4),
            Background = Palette.VioletFill,
            Child = row,
        };
        Focusable = false;
        this.Help("An AI assistant is in the room, as in the AI-assisted rounds");
        AutomationProperties.SetName(this, "With AI");
    }
}

public static class QuestionStatusTag
{
    public static Control? Make(string status) => status == "reported" ? new Tag("No write-up yet", Tag.ToneKind.OutlineWarning) : null;
}

public sealed class Stat : UserControl
{
    public Stat(string label, string value, double size = 26)
    {
        var number = new TextBlock { Text = value, Foreground = Palette.Label };
        Font.Display(number, size, FontWeight.Bold);
        Content = Ui.Column(6, new SectionLabel(label), number);
        Focusable = false;
    }
}

public static class TierTag
{
    public static Tag Make(OpenGrind.Dossier.CatalogLists.Tier tier) =>
        new(tier == OpenGrind.Dossier.CatalogLists.Tier.Core ? "Core" : "Stretch",
            tier == OpenGrind.Dossier.CatalogLists.Tier.Core ? Tag.ToneKind.Accent : Tag.ToneKind.Neutral);
}

public sealed class FillBar : UserControl
{
    private readonly Border fill = new() { HorizontalAlignment = HorizontalAlignment.Left, Background = Palette.BrandGradient };
    private double value;

    public FillBar(double value, double height = 5)
    {
        this.value = value;
        Height = height;
        fill.Height = height;
        fill.CornerRadius = new CornerRadius(height / 2);
        Content = new Grid
        {
            Children =
            {
                new Border { Height = height, CornerRadius = new CornerRadius(height / 2), Background = Palette.FillStrong },
                fill,
            },
        };
        Focusable = false;
        SizeChanged += (_, _) => Fit();
        AutomationProperties.SetName(this, $"{(int)Math.Round(value * 100)} percent");
    }

    public double Value
    {
        get => value;
        set { this.value = value; Fit(); }
    }

    private void Fit() => fill.Width = Math.Max(0, Math.Min(1, value)) * Bounds.Width;
}

public sealed class ProgressRing : UserControl
{
    public ProgressRing(double value, double size = 14, double line = 2.5)
    {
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
            var r = Math.Max(1, (size - line) / 2);
            var angle = 2 * Math.PI * value;
            var figure = new PathFigure
            {
                StartPoint = new Point(c, c - r),
                IsClosed = false,
                Segments =
                [
                    new ArcSegment
                    {
                        Point = new Point(c + r * Math.Sin(angle), c - r * Math.Cos(angle)),
                        Size = new Size(r, r),
                        IsLargeArc = value > 0.5,
                        SweepDirection = SweepDirection.Clockwise,
                    },
                ],
            };
            grid.Children.Add(new ShapePath
            {
                Data = new PathGeometry { Figures = [figure] },
                Stroke = Palette.AccentColor,
                StrokeThickness = line,
                StrokeLineCap = PenLineCap.Round,
            });
        }
        Content = grid;
        Focusable = false;
    }
}

public sealed class ProgressSummary : UserControl
{
    public ProgressSummary(int done, int total, double ringSize = 40)
    {
        var words = Ui.Text("", 13, Palette.Label2);
        words.Inlines ??= new InlineCollection();
        words.Inlines.Add(new Run($"{done:N0} of {total:N0}") { FontWeight = Typefaces.Weight(FontWeight.SemiBold), Foreground = Palette.Label });
        words.Inlines.Add(new Run(" done"));
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = Ui.Row(10, new ProgressRing(HomeProgress.Fraction(done, total), ringSize, 5), words);
        Focusable = false;
        AutomationProperties.SetName(this, $"{done:N0} of {total:N0} done");
    }
}

public sealed class RowDeleteButton : PlainButton
{
    public const double Size = 28;
    public const double Trailing = 10 + 16 + 14;
    private readonly TextBlock glyph;
    private bool rowHovered;

    public static Control Slot() => new Border { Width = Size, Height = Size };

    public RowDeleteButton(Action action, string label = "Delete this session")
    {
        glyph = Ui.Image("trash", 12.5, Palette.Glyph3);
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border { Width = Size, Height = Size, Background = Brushes.Transparent, Child = glyph };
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

    public bool RowHovered
    {
        set { rowHovered = value; glyph.Foreground = value ? Palette.Label2 : Palette.Glyph3; }
    }
}
