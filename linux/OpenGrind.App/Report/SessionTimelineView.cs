using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;

namespace OpenGrind.App;

/// Where each row of a session's timeline sits, as plain geometry so it is tested without a window: a minute scale, the phases
/// as bands, the numbered pins, then one lane per kind of thing that happened.
public sealed record TimelineGeometry
{
    public abstract record RowType
    {
        public sealed record Axis : RowType;
        public sealed record Bands : RowType;
        public sealed record Pins : RowType;
        public sealed record Lane(int Index) : RowType;
    }

    public const double LabelWidth = 96;
    public const double AxisHeight = 14;
    public const double BandHeight = 24;
    public const double PinHeight = 22;
    public const double LaneHeight = 16;
    public const double ChipLaneHeight = 20;
    public const double Gap = 7;
    public const double PinSize = 18;
    public const double SpanHeight = 6;
    public const double LabelGap = 4;
    public const double MinLabel = 36;

    /// The other side's talk: a pale grey, a step lighter than the lane titles in dark mode so it doesn't vanish.
    public static (uint Light, uint Dark) TheirTalk => (0xC2C3CA, 0x60636F);

    public double Width { get; set; }
    public double Seconds { get; set; }
    public bool HasBands { get; set; }
    public bool HasPins { get; set; }
    public List<SessionTimeline.Style> Lanes { get; set; }

    public TimelineGeometry(double width, double seconds, bool hasBands, bool hasPins, List<SessionTimeline.Style> lanes)
    {
        Width = width;
        Seconds = seconds;
        HasBands = hasBands;
        HasPins = hasPins;
        Lanes = lanes;
    }

    public double Plot => Math.Max(0, Width - LabelWidth);

    public double X(double t) => LabelWidth + Plot * Math.Min(Math.Max(t / Math.Max(Seconds, 1), 0), 1);

    public List<(RowType Row, double Y, double Height)> Rows
    {
        get
        {
            var output = new List<(RowType, double, double)>();
            double y = 0;
            void Add(RowType row, double h)
            {
                output.Add((row, y, h));
                y += h + Gap;
            }
            Add(new RowType.Axis(), AxisHeight);
            if (HasBands) Add(new RowType.Bands(), BandHeight);
            if (HasPins) Add(new RowType.Pins(), PinHeight);
            for (var i = 0; i < Lanes.Count; i++) Add(new RowType.Lane(i), Lanes[i] == SessionTimeline.Style.Chips ? ChipLaneHeight : LaneHeight);
            return output;
        }
    }

    public double Height => Rows.Count > 0 ? Rows[^1].Y + Rows[^1].Height : 0;

    public RowType? Row(double y)
    {
        foreach (var r in Rows) if (y >= r.Y - Gap / 2 && y < r.Y + r.Height + Gap / 2) return r.Row;
        return null;
    }

    public (double Y, double Height)? Frame(RowType row)
    {
        foreach (var r in Rows) if (r.Row == row) return (r.Y, r.Height);
        return null;
    }

    public static double? SecondsStep(double seconds)
    {
        if (!(seconds < 120)) return null;
        foreach (var step in new double[] { 5, 10, 15, 30 }) if (seconds / step <= 8) return step;
        return 30;
    }

    public static double Step(double minutes)
    {
        foreach (var step in new double[] { 1, 2, 5, 10, 15, 20, 30, 60 }) if (minutes / step <= 8) return step;
        return 120;
    }

    public List<double> PinXs(List<SessionTimeline.Pin> pins)
    {
        var size = PinSize + 2;
        var xs = pins.Select(p => X(p.At)).ToList();
        for (var i = 1; i < xs.Count; i++) if (xs[i] < xs[i - 1] + size) xs[i] = xs[i - 1] + size;
        var right = LabelWidth + Plot - PinSize / 2;
        if (xs.Count > 0 && xs[^1] > right)
        {
            xs[^1] = right;
            for (var i = xs.Count - 2; i >= 0; i--) if (xs[i] > xs[i + 1] - size) xs[i] = xs[i + 1] - size;
        }
        return xs.Select(x => Math.Max(x, LabelWidth + PinSize / 2)).ToList();
    }

    public List<double> LabelWidths(List<double> xs)
    {
        var right = LabelWidth + Plot;
        return xs.Select((x, i) =>
        {
            var from = x + PinSize / 2 + LabelGap;
            var to = i + 1 < xs.Count ? xs[i + 1] - PinSize / 2 - LabelGap * 2 : right;
            var room = to - from;
            return room >= MinLabel ? room : 0;
        }).ToList();
    }

    public static string MomentLabel(string text)
    {
        var clause = text.Trim();
        foreach (var separator in new[] { ". ", "; ", ": ", " — ", " – ", " - ", ", ", " (" })
        {
            var at = clause.IndexOf(separator, StringComparison.Ordinal);
            if (at <= 0) continue;
            var before = clause[..at];
            if (separator == ": " && before.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length <= 2) continue;
            clause = before;
        }
        clause = clause.Trim('.', ';', ':', ',', ' ');
        var words = clause.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length <= 5) return string.Join(" ", words);
        var kept = words.Take(5).ToList();
        while (kept.Count > 1 && SmallWords.Contains(kept[^1].ToLowerInvariant())) kept.RemoveAt(kept.Count - 1);
        return string.Join(" ", kept) + "…";
    }

    public static readonly HashSet<string> SmallWords = ["a", "an", "the", "and", "or", "of", "to", "in", "on", "for", "with", "at", "by", "from", "into", "but"];

    public SessionTimeline.Mark? Mark(List<SessionTimeline.Mark> marks, double px, double reach = 7)
    {
        SessionTimeline.Mark? best = null;
        var bestDistance = double.MaxValue;
        foreach (var m in marks)
        {
            double a = X(m.Start), b = X(m.End);
            var d = px < a ? a - px : px > b ? px - b : 0;
            if (d <= reach && d <= bestDistance) { best = m; bestDistance = d; }
        }
        return best;
    }
}

/// A session as one picture across its time: phases, lanes and the report's numbered moments, drawn from a `SessionTimeline`.
public sealed class SessionTimelineView : UserControl
{
    private readonly SessionTimeline timeline;
    private readonly (string Title, Action<SessionTimeline.Pin> Run)? pinAction;
    private readonly Action<SessionTimeline.Pin> onPin;
    private readonly string title;
    private string? selected;
    private string? hovered;
    private double width;
    private bool focused;
    private readonly Canvas chart = new() { Background = Brushes.Transparent, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly Grid caption = new() { MinHeight = 40, Margin = new Thickness(TimelineGeometry.LabelWidth, 0, 0, 0), HorizontalAlignment = HorizontalAlignment.Stretch };

    public string? Selected
    {
        get => selected;
        set
        {
            if (selected == value) return;
            selected = value;
            Draw();
            Caption();
        }
    }

    public event Action<string?>? SelectedChanged;

    public SessionTimelineView(SessionTimeline timeline, string? selected = null, (string Title, Action<SessionTimeline.Pin> Run)? pinAction = null,
        Action<SessionTimeline.Pin>? onPin = null, string title = "How the session went")
    {
        this.timeline = timeline;
        this.selected = selected;
        this.pinAction = pinAction;
        this.onPin = onPin ?? (_ => { });
        this.title = title;
        Focusable = false;
        if (this.selected is null) this.selected = timeline.Pins.FirstOrDefault()?.Id;

        var summary = Ui.Text(timeline.Summary, 12.5, Palette.Label2);
        summary.TextWrapping = TextWrapping.Wrap;
        summary.MaxLines = 2;
        summary.TextTrimming = TextTrimming.CharacterEllipsis;
        var heading = new Grid { ColumnSpacing = 14 };
        heading.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        heading.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var label = new SectionLabel(title) { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 2.5, 0, 0) };
        heading.Children.Add(label);
        Grid.SetColumn(summary, 1);
        heading.Children.Add(summary);

        var focusHost = new ContentControl
        {
            Content = chart,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Top,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Padding = new Thickness(0),
            Focusable = timeline.Pins.Count > 0,
        };
        var column = new StackPanel { Spacing = 12, Children = { heading, focusHost, caption } };
        Content = column;
        AutomationProperties.SetName(this, $"{title}: {timeline.Summary}");

        chart.Height = Geometry.Height;
        chart.SizeChanged += (_, e) =>
        {
            if (Math.Abs(e.NewSize.Width - width) < 0.5) return;
            width = e.NewSize.Width;
            chart.Height = Geometry.Height;
            Draw();
        };
        chart.PointerMoved += (_, e) =>
        {
            var p = e.GetPosition(chart);
            var now = Readout(p, Geometry);
            if (now == hovered) return;
            hovered = now;
            Caption();
        };
        chart.PointerExited += (_, _) => { if (hovered is null) return; hovered = null; Caption(); };
        focusHost.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Left) { Step(-1); e.Handled = true; }
            else if (e.Key == Key.Right) { Step(1); e.Handled = true; }
        };
        focusHost.GotFocus += (_, e) => { if (ReferenceEquals(e.Source, focusHost) && !focused) { focused = true; Draw(); } };
        focusHost.LostFocus += (_, e) => { if (ReferenceEquals(e.Source, focusHost) && focused) { focused = false; Draw(); } };
        chart.PointerPressed += (_, _) => focusHost.Focus();
        AttachedToVisualTree += (_, _) => { Palette.Changed -= Draw; Palette.Changed += Draw; Draw(); Caption(); };
        DetachedFromVisualTree += (_, _) => Palette.Changed -= Draw;
        Caption();
    }

    public static string Spoken(SessionTimeline.Pin pin) =>
        $"Moment {pin.Number}, {Format.Clock(pin.At)}{(pin.Topic is { } topic ? $", {topic}" : "")}: {pin.Text}";

    private TimelineGeometry Geometry =>
        new(width, timeline.Seconds, timeline.Bands.Count > 0, timeline.Pins.Count > 0, timeline.Lanes.Select(l => l.Style).ToList());

    private string? Readout(Point p, TimelineGeometry g)
    {
        if (p.X < TimelineGeometry.LabelWidth || g.Row(p.Y) is not { } row) return null;
        switch (row)
        {
            case TimelineGeometry.RowType.Bands:
                var t = (p.X - TimelineGeometry.LabelWidth) / Math.Max(g.Plot, 1) * timeline.Seconds;
                return timeline.Bands.FirstOrDefault(b => t >= b.Start && t < b.End)?.Help;
            case TimelineGeometry.RowType.Lane lane:
                var l = timeline.Lanes[lane.Index];
                return g.Mark(l.Marks, p.X, l.Style == SessionTimeline.Style.Chips ? 14 : 7)?.Help;
            default:
                return null;
        }
    }

    private void Caption()
    {
        caption.Children.Clear();
        caption.ColumnDefinitions.Clear();
        caption.RowDefinitions.Clear();
        var pin = timeline.Pins.FirstOrDefault(p => p.Id == selected);
        if (hovered is { } words)
        {
            var hoverText = Ui.Text(words, 12.5, Palette.Label2);
            hoverText.TextWrapping = TextWrapping.Wrap;
            caption.Children.Add(hoverText);
            return;
        }
        if (pin is null)
        {
            caption.Children.Add(Ui.Text("Point at a mark to see what it was.", 12.5, Palette.Label3));
            return;
        }
        caption.ColumnSpacing = 10;
        caption.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        caption.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        caption.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var badge = new MomentBadge(pin.Number, on: true) { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 1, 0, 0) };
        caption.Children.Add(badge);

        var head = new TextBlock { TextWrapping = TextWrapping.NoWrap, Inlines = new InlineCollection() };
        head.Inlines.Add(new Run(Format.Clock(pin.At)) { Foreground = Palette.Label3, FontFamily = Typefaces.Mono, FontSize = 11.5 });
        if (pin.Topic is { } topic)
        {
            head.Inlines.Add(new Run("  " + topic)
            {
                Foreground = Palette.Label2,
                FontFamily = Typefaces.Ui(12),
                FontSize = 12,
                FontWeight = FontWeight.SemiBold,
            });
        }
        Font.LineHeight(head, 12);
        var body = ReportText.Wrapped(pin.Text, 13, Palette.Label, selectable: true);
        var text = new StackPanel { Spacing = 3, MaxWidth = Metrics.ReadingWidth, HorizontalAlignment = HorizontalAlignment.Left, Children = { head, body } };
        Grid.SetColumn(text, 1);
        caption.Children.Add(text);

        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Top };
        if (pinAction is { } action)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(action.Title, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            button.Click += (_, _) => action.Run(pin);
            right.Children.Add(button);
        }
        if (timeline.Pins.Count > 1)
        {
            var arrows = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 0 };
            arrows.Children.Add(new IconButton("chevron.left", "The moment before", () => Step(-1), size: 24, iconSize: 10));
            arrows.Children.Add(new IconButton("chevron.right", "The next moment", () => Step(1), size: 24, iconSize: 10));
            right.Children.Add(arrows);
        }
        Grid.SetColumn(right, 2);
        caption.Children.Add(right);
    }

    private void Step(int by)
    {
        var pins = timeline.Pins;
        var i = pins.FindIndex(p => p.Id == selected);
        if (i < 0) { Pick(pins.FirstOrDefault()?.Id, null); return; }
        var next = pins[(i + by + pins.Count) % pins.Count];
        Pick(next.Id, next);
        onPin(next);
    }

    private void Pick(string? id, SessionTimeline.Pin? _)
    {
        selected = id;
        SelectedChanged?.Invoke(id);
        Draw();
        Caption();
    }

    private static SolidColorBrush ToneBrush(SessionTimeline.Tone tone) => tone switch
    {
        SessionTimeline.Tone.You => Palette.AccentColor,
        SessionTimeline.Tone.Other => Palette.Label3,
        SessionTimeline.Tone.Assistant => Palette.Violet,
        SessionTimeline.Tone.Neutral => Palette.Label3,
        SessionTimeline.Tone.Pass => Palette.Positive,
        SessionTimeline.Tone.Fail => Palette.Negative,
        _ => Palette.Warning,
    };

    private static Size Measured(Control element)
    {
        element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return element.DesiredSize;
    }

    private Rectangle Box(double x, double y, double w, double h, IBrush fill, double radius = 0, double opacity = 1)
    {
        var box = new Rectangle
        {
            Width = Math.Max(0, w),
            Height = Math.Max(0, h),
            Fill = fill,
            RadiusX = radius,
            RadiusY = radius,
            Opacity = opacity,
            IsHitTestVisible = false,
        };
        Canvas.SetLeft(box, x);
        Canvas.SetTop(box, y);
        chart.Children.Add(box);
        return box;
    }

    private void Place(Control element, double x, double y)
    {
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        chart.Children.Add(element);
    }

    private void Draw()
    {
        chart.Children.Clear();
        var g = Geometry;
        if (!(g.Plot > 0) || timeline.Seconds <= 0) return;
        DrawScale(g);
        DrawBands(g);
        for (var index = 0; index < timeline.Lanes.Count; index++)
        {
            if (g.Frame(new TimelineGeometry.RowType.Lane(index)) is not { } frame) continue;
            DrawLane(timeline.Lanes[index], g, frame.Y, frame.Height);
            var name = LaneTitle(timeline.Lanes[index]);
            name.TextTrimming = TextTrimming.CharacterEllipsis;
            name.MaxLines = 1;
            Titled(name, frame.Y, frame.Height);
        }
        if (g.Frame(new TimelineGeometry.RowType.Bands()) is { } bands)
        {
            Titled(Ui.Text(timeline.BandsTitle, 11.5, Palette.Label2, FontWeight.Medium), bands.Y, bands.Height);
        }
        if (g.Frame(new TimelineGeometry.RowType.Pins()) is { } pins)
        {
            Titled(Ui.Text("Moments", 11.5, Palette.Label2, FontWeight.Medium), pins.Y, pins.Height);
            var xs = g.PinXs(timeline.Pins);
            var room = g.LabelWidths(xs);
            for (var i = 0; i < timeline.Pins.Count; i++)
            {
                var pin = timeline.Pins[i];
                var on = pin.Id == selected;
                if (room[i] > 0)
                {
                    var words = Ui.Text(TimelineGeometry.MomentLabel(pin.Text), 11.5, on ? Palette.Label : Palette.Label2, on ? FontWeight.SemiBold : FontWeight.Normal);
                    words.TextTrimming = TextTrimming.CharacterEllipsis;
                    words.MaxLines = 1;
                    words.VerticalAlignment = VerticalAlignment.Center;
                    var holder = new Grid { Width = room[i], Height = pins.Height, Background = Brushes.Transparent };
                    holder.Children.Add(words);
                    var captured = pin;
                    holder.PointerPressed += (_, e) => { e.Handled = true; Pick(captured.Id, captured); onPin(captured); };
                    Place(holder, xs[i] + TimelineGeometry.PinSize / 2 + TimelineGeometry.LabelGap, pins.Y);
                }
                var button = new PlainButton
                {
                    Width = TimelineGeometry.PinSize,
                    Height = TimelineGeometry.PinSize,
                    Focusable = false,
                    Padding = new Thickness(0),
                    Content = new MomentBadge(pin.Number, on, ringed: focused && on),
                };
                var pickedPin = pin;
                button.Click += (_, _) => { Pick(pickedPin.Id, pickedPin); onPin(pickedPin); };
                button.Help($"{Format.Clock(pin.At)} · {(pin.Topic is { } t ? $"{t}: " : "")}{pin.Text}");
                AutomationProperties.SetName(button, Spoken(pin));
                Place(button, xs[i] - TimelineGeometry.PinSize / 2, pins.Y + pins.Height / 2 - TimelineGeometry.PinSize / 2);
            }
            if (timeline.Pins.FirstOrDefault(p => p.Id == selected) is { } picked)
            {
                Box(g.X(picked.At) - 0.5, pins.Y + pins.Height, 1, Math.Max(0, g.Height - pins.Y - pins.Height), Palette.AccentColor, opacity: 0.45);
            }
        }
    }

    private static TextBlock LaneTitle(SessionTimeline.Lane lane)
    {
        var title = Ui.Text(lane.Title, 11.5, Palette.Label2, FontWeight.Medium);
        if (lane.Id != "talk" || !lane.Title.StartsWith("You · ", StringComparison.Ordinal)) return title;
        title.Text = null;
        title.Inlines = new InlineCollection
        {
            new Run("You") { Foreground = Palette.AccentText },
            new Run(" · "),
            new Run(lane.Title[6..]) { Foreground = Palette.Label3 },
        };
        return title;
    }

    private void Titled(TextBlock title, double y, double height)
    {
        var holder = new Grid { Width = TimelineGeometry.LabelWidth - 8, Height = height, IsHitTestVisible = false };
        title.VerticalAlignment = VerticalAlignment.Center;
        holder.Children.Add(title);
        Place(holder, 0, y);
    }

    private void DrawScale(TimelineGeometry g)
    {
        var inSeconds = TimelineGeometry.SecondsStep(timeline.Seconds);
        var length = inSeconds is null ? timeline.Seconds / 60 : timeline.Seconds;
        var step = inSeconds ?? TimelineGeometry.Step(length);
        var unit = inSeconds is null ? "min" : "s";
        var last = Math.Floor(length / step + 0.001) * step;
        for (double m = 0; m <= last + 0.001; m += step)
        {
            var x = g.X(inSeconds is null ? m * 60 : m);
            Box(x - 0.5, TimelineGeometry.AxisHeight, 1, g.Height - TimelineGeometry.AxisHeight, Palette.Line);
            var label = m == 0 ? "0" : Math.Abs(m - last) < 0.001 ? $"{(int)m} {unit}" : $"{(int)m}";
            var text = Ui.Text(label, 10, Palette.Label3, mono: true);
            text.IsHitTestVisible = false;
            var size = Measured(text);
            var centre = Math.Min(Math.Max(x, TimelineGeometry.LabelWidth + size.Width / 2), g.Width - size.Width / 2);
            Place(text, centre - size.Width / 2, TimelineGeometry.AxisHeight / 2 - size.Height / 2);
        }
    }

    private void DrawBands(TimelineGeometry g)
    {
        if (g.Frame(new TimelineGeometry.RowType.Bands()) is not { } frame) return;
        const double gap = 2;
        foreach (var band in timeline.Bands)
        {
            double x0 = g.X(band.Start) + gap / 2, x1 = g.X(band.End) - gap / 2;
            if (!(x1 > x0)) continue;
            Box(x0, frame.Y, x1 - x0, frame.Height, Palette.FillStrong, radius: 6);
            var labelEnd = x1;
            if (band.OverFrom is { } over && over < band.End)
            {
                var ox = Math.Max(g.X(over), x0);
                var tail = new Border
                {
                    Width = Math.Max(0, x1 - ox),
                    Height = frame.Height,
                    Background = Palette.WarningFill,
                    IsHitTestVisible = false,
                    CornerRadius = ox <= x0 + 0.5 ? new CornerRadius(6) : new CornerRadius(0, 6, 6, 0),
                };
                Place(tail, ox, frame.Y);
                Box(ox, frame.Y, 1.5, frame.Height, Palette.Warning, opacity: 0.7);
                var plus = Ui.Text($"+{Math.Max(1, (int)Math.Round((band.End - over) / 60, MidpointRounding.AwayFromZero))}", 11, Palette.Warning, FontWeight.SemiBold);
                plus.IsHitTestVisible = false;
                var size = Measured(plus);
                if (size.Width + 6 <= x1 - ox) Place(plus, (ox + x1) / 2 - size.Width / 2, frame.Y + frame.Height / 2 - size.Height / 2);
                labelEnd = ox;
            }
            foreach (var candidate in new[] { band.Title, PhaseTimelineLayout.Abbreviation(band.Title), band.Title[..Math.Min(1, band.Title.Length)] })
            {
                var text = Ui.Text(candidate, 11.5, Palette.Label, FontWeight.SemiBold);
                text.IsHitTestVisible = false;
                var size = Measured(text);
                if (size.Width + 10 <= labelEnd - x0)
                {
                    Place(text, x0 + 6, frame.Y + frame.Height / 2 - size.Height / 2);
                    break;
                }
            }
        }
        if (timeline.Seconds - timeline.Used >= 30)
        {
            double x0 = g.X(timeline.Used) + gap, x1 = g.X(timeline.Seconds);
            if (x1 > x0 + 4)
            {
                var hatch = new Canvas { Width = x1 - x0, Height = frame.Height, IsHitTestVisible = false, ClipToBounds = true };
                for (var x = -frame.Height; x < x1 - x0; x += 6)
                {
                    hatch.Children.Add(new Line
                    {
                        StartPoint = new Point(x, frame.Height),
                        EndPoint = new Point(x + frame.Height, 0),
                        Stroke = Palette.FillStrong,
                        StrokeThickness = 1,
                    });
                }
                Place(hatch, x0, frame.Y);
            }
        }
    }

    private void DrawLane(SessionTimeline.Lane lane, TimelineGeometry g, double y, double height)
    {
        var mid = y + height / 2;
        switch (lane.Style)
        {
            case SessionTimeline.Style.Spans:
                var (light, dark) = TimelineGeometry.TheirTalk;
                var theirs = new SolidColorBrush(Palette.Hex(Palette.IsDark ? dark : light));
                foreach (var m in lane.Marks)
                {
                    var x0 = g.X(m.Start);
                    var fill = m.Tone == SessionTimeline.Tone.Other ? theirs : ToneBrush(m.Tone);
                    Box(x0, mid - TimelineGeometry.SpanHeight / 2, Math.Max(2, g.X(m.End) - x0), TimelineGeometry.SpanHeight, fill,
                        radius: TimelineGeometry.SpanHeight / 2);
                }
                break;
            case SessionTimeline.Style.Ticks:
                foreach (var m in lane.Marks)
                {
                    var x = Math.Min(g.X(m.Start), g.Width - 2);
                    Box(x - 1, y + 3, 2, height - 6, ToneBrush(m.Tone), radius: 1);
                }
                break;
            case SessionTimeline.Style.Dots:
                foreach (var m in lane.Marks)
                {
                    var r = 2.5 + 3.5 * Math.Min(Math.Max(m.Weight, 0), 1);
                    var x = Math.Min(Math.Max(g.X(m.Start), TimelineGeometry.LabelWidth + r), g.Width - r);
                    var dot = new Ellipse
                    {
                        Width = 2 * r,
                        Height = 2 * r,
                        Fill = ToneBrush(m.Tone),
                        Stroke = Palette.Panel,
                        StrokeThickness = 1,
                        Opacity = 0.85,
                        IsHitTestVisible = false,
                    };
                    Place(dot, x - r, mid - r);
                }
                break;
            case SessionTimeline.Style.Chips:
                var runs = lane.Marks.Where(m => m.Passed is not null && m.Total is not null)
                    .Select(m => new SessionLanes.Run(m.Start, m.Passed!.Value, m.Total!.Value, m.Tone == SessionTimeline.Tone.Pass, m.Label)).ToList();
                foreach (var chip in TestLabels.Place(runs, timeline.Seconds, g.Plot))
                {
                    var run = chip.Shown;
                    var w = TestLabels.Width(run);
                    var holder = new Grid { Width = w, Height = height - 2, IsHitTestVisible = false };
                    holder.Children.Add(new Border { CornerRadius = new CornerRadius(4), Background = run.Clean ? Palette.PositiveFill : Palette.NegativeFill });
                    if (TestLabels.Share(run) is { } share && !run.Clean)
                    {
                        holder.Children.Add(new Border
                        {
                            Height = 3,
                            VerticalAlignment = VerticalAlignment.Bottom,
                            Background = Palette.Negative,
                            Opacity = 0.25,
                            CornerRadius = new CornerRadius(0, 0, 4, 4),
                        });
                        holder.Children.Add(new Border
                        {
                            Height = 3,
                            Width = w * share,
                            HorizontalAlignment = HorizontalAlignment.Left,
                            VerticalAlignment = VerticalAlignment.Bottom,
                            Background = Palette.Positive,
                            CornerRadius = new CornerRadius(0, 0, share >= 1 ? 4 : 0, 4),
                        });
                    }
                    var text = Ui.Text(TestLabels.Text(run), 10, run.Clean ? Palette.Positive : Palette.Negative, FontWeight.SemiBold, mono: true);
                    text.HorizontalAlignment = HorizontalAlignment.Center;
                    text.VerticalAlignment = VerticalAlignment.Center;
                    text.Margin = new Thickness(0, 0, 0, run.Clean ? 0 : 2);
                    holder.Children.Add(text);
                    Place(holder, TimelineGeometry.LabelWidth + chip.X, y + 1);
                }
                break;
        }
    }
}

/// A moment's number in a small circle: filled with the accent when picked, and ringed in the accent while the picture has keyboard focus.
public sealed class MomentBadge : UserControl
{
    public MomentBadge(int number, bool on, bool ringed = false)
    {
        var grid = new Grid { Width = TimelineGeometry.PinSize, Height = TimelineGeometry.PinSize, IsHitTestVisible = false, ClipToBounds = false };
        grid.Children.Add(new Ellipse
        {
            Fill = on ? Palette.AccentColor : Palette.AccentTint,
            Stroke = on ? null : Palette.AccentRing,
            StrokeThickness = on ? 0 : 1,
        });
        if (ringed)
        {
            grid.Children.Add(new Ellipse { Width = 23, Height = 23, Stroke = Palette.AccentRing, StrokeThickness = 3, Opacity = 0.7, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
            grid.Children.Add(new Ellipse { Width = 23, Height = 23, Stroke = Palette.AccentColor, StrokeThickness = 1.5, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
        }
        var digit = Ui.Text(number.ToString(), 10.5, on ? Palette.OnAccent : Palette.AccentText, FontWeight.Bold);
        digit.HorizontalAlignment = HorizontalAlignment.Center;
        digit.VerticalAlignment = VerticalAlignment.Center;
        grid.Children.Add(digit);
        Content = grid;
        Width = TimelineGeometry.PinSize;
        Height = TimelineGeometry.PinSize;
        ClipToBounds = false;
        Focusable = false;
    }
}
