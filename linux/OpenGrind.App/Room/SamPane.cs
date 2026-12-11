using System.Globalization;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

// Shared interviewer call, caption, and transcript primitives used by both Codebase rooms (M3) and Interview/Learn rooms (M4 adds SamPane).

/// Voice mode on speakers: one quiet line, since an echo of the interviewer can be taken for the candidate.
internal sealed class SpeakersHint : UserControl
{
    public SpeakersHint()
    {
        var glyph = Ui.Image("headphones", 11, Palette.Label3);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 1, 0, 0);
        var words = Ui.Text(OutputRouteWatcher.RoomHint, 11, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        words.TextAlignment = TextAlignment.Center;
        var row = Ui.Row(6, glyph, words);
        row.HorizontalAlignment = HorizontalAlignment.Center;
        Content = row;
        Focusable = false;
        SizeChanged += (_, e) => words.MaxWidth = Math.Max(0, e.NewSize.Width - 11 - 6 - 2);
        this.Help(OutputRouteWatcher.Advice(OutputRoute.Speakers));
    }
}

/// "44:37 left of 45 min" in mono, and under it a thin bar of the time used: the brand gradient, amber at 10 minutes and red at 5, never
/// blinking.
public sealed class ClockView : UserControl
{
    private readonly TextBlock time = Ui.Text("", 30, Palette.Label, mono: true);
    private readonly TextBlock words = Ui.Text("", 11.5, Palette.Label3, FontWeight.Medium);
    private readonly Border track = new() { Height = 3, CornerRadius = new CornerRadius(1.5), Background = Palette.Fill };
    private readonly Border bar = new() { Height = 3, CornerRadius = new CornerRadius(1.5), HorizontalAlignment = HorizontalAlignment.Left };
    private EngineSnapshot snapshot;
    private ClockTone tone;
    private double plannedMinutes;

    public ClockView(EngineSnapshot snapshot, ClockTone tone, double plannedMinutes)
    {
        this.snapshot = snapshot;
        this.tone = tone;
        this.plannedMinutes = plannedMinutes;
        time.LetterSpacing = Font.Tracking(-0.8, 30);
        words.Margin = new Thickness(0, 4, 0, 0);
        var line = new Grid { Height = 3, Margin = new Thickness(0, 12, 0, 0) };
        line.Children.Add(track);
        line.Children.Add(bar);
        line.SizeChanged += (_, _) => Paint();
        Content = Ui.Column(0, time, words, line);
        Focusable = false;
        Paint();
    }

    public void Update(EngineSnapshot snapshot, ClockTone tone, double plannedMinutes)
    {
        this.snapshot = snapshot;
        this.tone = tone;
        this.plannedMinutes = plannedMinutes;
        Paint();
    }

    private void Paint()
    {
        time.Text = Format.Clock(snapshot.Remaining);
        time.Foreground = Color(tone);
        words.Text = Caption;
        words.Foreground = tone == ClockTone.Critical ? Palette.Negative : Palette.Label3;
        bar.Background = BarStyle;
        bar.Width = Math.Max(3, track.Bounds.Width * Used);
        AutomationProperties.SetName(this, $"{Format.Clock(snapshot.Remaining)} left");
    }

    private double Used
    {
        get
        {
            var total = plannedMinutes * 60;
            if (total <= 0) return 0;
            return Math.Min(Math.Max(1 - snapshot.Remaining / total, 0), 1);
        }
    }

    private IBrush BarStyle => tone switch
    {
        ClockTone.Normal => Palette.BrandGradient,
        ClockTone.Warning => Palette.Warning,
        _ => Palette.Negative,
    };

    private string Caption
    {
        get
        {
            if (snapshot.IsPaused) return "paused";
            return tone == ClockTone.Critical ? "left · start wrapping up" : $"left of {(int)plannedMinutes} min";
        }
    }

    public static SolidColorBrush Color(ClockTone tone) => tone switch
    {
        ClockTone.Normal => Palette.Label,
        ClockTone.Warning => Palette.Warning,
        _ => Palette.Negative,
    };
}

/// Sam's orb with the name, the role and what Sam is doing now.
public sealed class InterviewerTile : UserControl
{
    private readonly string name;
    private readonly TextBlock status = Ui.Text("", 11, Palette.AccentText, FontWeight.SemiBold);
    private readonly Ellipse dot = new() { Width = 6, Height = 6, Fill = Palette.AccentText, VerticalAlignment = VerticalAlignment.Center };
    private readonly Border pill;
    private readonly SamOrb orb;
    private bool shownMuted;

    public InterviewerTile(string name, Strictness strictness, InterviewerState state, bool candidateSpeaking = false, double level = 0,
        VoiceLevelMeter? voice = null, bool isDemo = false, bool isMentor = false, double orbSize = 120, string? status = null, bool muted = false)
    {
        this.name = name;
        var large = orbSize >= 120;
        orb = new SamOrb(MoodOf(state, candidateSpeaking), orbSize) { HorizontalAlignment = HorizontalAlignment.Center, Level = level, Voice = voice };
        var title = Ui.Text(name, large ? 17 : 15, Palette.Label, FontWeight.SemiBold);
        title.LetterSpacing = Font.Tracking(-0.3, large ? 17 : 15);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        title.Margin = new Thickness(0, large ? 24 : 16, 0, 0);
        var role = Ui.Text((isMentor ? "Mentor" : $"Interviewer · {Format.Strictness(strictness)}") + (isDemo ? " · scripted demo" : ""), 11.5, Palette.Label3);
        role.HorizontalAlignment = HorizontalAlignment.Center;
        role.Margin = new Thickness(0, 3, 0, 0);
        this.status.VerticalAlignment = VerticalAlignment.Center;
        pill = new Border
        {
            Height = 22,
            Padding = new Thickness(9, 0, 9, 0),
            CornerRadius = new CornerRadius(11),
            Background = Palette.AccentTint,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, large ? 10 : 8, 0, 0),
            Child = Ui.Row(6, dot, this.status),
        };
        Content = Ui.Column(0, orb, title, role, pill);
        Focusable = false;
        Update(state, candidateSpeaking, level, status, muted);
    }

    public void Update(InterviewerState state, bool candidateSpeaking, double level = 0, string? status = null, bool muted = false)
    {
        orb.Mood = MoodOf(state, candidateSpeaking);
        orb.Level = level;
        if (muted != shownMuted)
        {
            shownMuted = muted;
            dot.Fill = muted ? Palette.End : Palette.AccentText;
            this.status.Foreground = muted ? Palette.End : Palette.AccentText;
            pill.Background = muted ? Palette.EndFill : Palette.AccentTint;
        }
        var words = status ?? Describe(MoodOf(state, candidateSpeaking));
        if (this.status.Text == words) return;
        this.status.Text = words;
        AutomationProperties.SetName(this, $"{name}, {words.ToLowerInvariant()}");
    }

    public static SamOrb.MoodType MoodOf(InterviewerState state, bool candidateSpeaking) => SamOrb.MoodOf(state, candidateSpeaking);

    public static string Describe(SamOrb.MoodType mood) => mood switch
    {
        SamOrb.MoodType.Speaking => "Speaking",
        SamOrb.MoodType.Thinking => "Thinking",
        SamOrb.MoodType.Hearing => "Hears you",
        _ => "Listening",
    };
}

/// A caption shown whole: as tall as its text up to `maxHeight`, then scrolling to follow the voice or newest words.
public sealed class FollowingCaption : UserControl
{
    private string text;
    private readonly double size;
    private readonly double lineSpacing;
    private double? maxHeight;
    private bool finished;
    private double? finishedMaxHeight;
    private string? heard;
    private readonly ScrollViewer scroller;
    private readonly TextBlock lines;
    private readonly TextBlock heardLines;
    private bool expanded;

    public FollowingCaption(string text, double size, FontWeight weight, double lineSpacing, double? maxHeight, bool finished = false,
        double? finishedMaxHeight = null, string? heard = null, double tracking = 0, TextAlignment alignment = TextAlignment.Center)
    {
        this.text = text;
        this.size = size;
        this.lineSpacing = lineSpacing;
        this.maxHeight = maxHeight;
        this.finished = finished;
        this.finishedMaxHeight = finishedMaxHeight;
        this.heard = heard;
        expanded = finished;
        lines = Lines(weight, tracking, alignment);
        heardLines = Lines(weight, tracking, alignment);
        heardLines.Opacity = 0;
        heardLines.IsHitTestVisible = false;
        heardLines.VerticalAlignment = VerticalAlignment.Top;
        var stack = new Grid();
        stack.Children.Add(lines);
        stack.Children.Add(heardLines);
        scroller = new ScrollViewer
        {
            Content = stack,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
            Focusable = false,
        };
        Content = scroller;
        Focusable = false;
        lines.SizeChanged += (_, _) => { Lay(); Follow(); };
        heardLines.SizeChanged += (_, _) => Follow();
        SizeChanged += (_, e) => { if (this.maxHeight is null && e.PreviousSize.Height != e.NewSize.Height) Follow(); };
        Paint();
        Lay();
    }

    private TextBlock Lines(FontWeight weight, double tracking, TextAlignment alignment)
    {
        var block = new TextBlock { TextWrapping = TextWrapping.Wrap, TextAlignment = alignment, HorizontalAlignment = HorizontalAlignment.Stretch };
        Font.Ui(block, size, weight);
        block.Foreground = Palette.Label;
        block.LineHeight = Pitch;
        if (tracking != 0) block.LetterSpacing = Font.Tracking(tracking, size);
        return block;
    }

    private double Pitch => Math.Round(size * 1.19) + lineSpacing;

    private double Cap(double height)
    {
        if (Pitch <= 0) return height;
        var rows = Math.Max(1, Math.Floor(height / Pitch));
        return rows * Pitch;
    }

    private double? Limit => (expanded ? finishedMaxHeight ?? maxHeight : maxHeight) is { } h ? Cap(h) : null;
    private string? Spoken => !finished && heard is { } h && text.StartsWith(h, StringComparison.Ordinal) ? h : null;

    public void Limits(double? maxHeight, double? finishedMaxHeight)
    {
        if (this.maxHeight == maxHeight && this.finishedMaxHeight == finishedMaxHeight) return;
        this.maxHeight = maxHeight;
        this.finishedMaxHeight = finishedMaxHeight;
        Lay();
    }

    public void Update(string text, bool finished, string? heard)
    {
        if (text == this.text && finished == this.finished && heard == this.heard) return;
        var old = this.text;
        var finishedChanged = finished != this.finished;
        this.text = text;
        this.heard = heard;
        this.finished = finished;
        Paint();
        Lay();
        if (finishedChanged)
        {
            expanded = finished;
            Lay();
            if (finished) scroller.Offset = new Vector(0, 0); else Follow();
        }
        else if (!text.StartsWith(old, StringComparison.Ordinal))
        {
            scroller.Offset = new Vector(0, 0);
        }
    }

    private void Paint()
    {
        lines.Inlines?.Clear();
        if (Spoken is { } spoken)
        {
            lines.Inlines?.Add(new Run(spoken) { Foreground = Palette.Label });
            lines.Inlines?.Add(new Run(text[spoken.Length..]) { Foreground = Palette.Label3 });
            heardLines.Text = spoken.Length == 0 ? " " : spoken;
        }
        else
        {
            lines.Inlines?.Add(new Run(text) { Foreground = Palette.Label });
            heardLines.Text = "";
        }
    }

    private void Lay()
    {
        var wanted = lines.Bounds.Height;
        if (Bounds.Width > 0)
        {
            lines.Measure(new Size(Bounds.Width, double.PositiveInfinity));
            wanted = Math.Max(wanted, lines.DesiredSize.Height);
        }
        Height = Limit is { } limit ? Math.Min(wanted > 0 ? wanted : Pitch, limit) : double.NaN;
    }

    private void Follow()
    {
        if (finished) return;
        var visible = Limit ?? Cap(Bounds.Height);
        var bottom = Math.Max(0, lines.Bounds.Height - visible);
        var target = Spoken is null ? bottom : Math.Min(bottom, Math.Max(0, heardLines.Bounds.Height - visible * 0.67));
        if (Pitch > 0) target = Math.Min(bottom, Math.Ceiling(target / Pitch) * Pitch);
        scroller.Offset = new Vector(0, target);
    }
}

/// "⌄ Transcript        Ctrl+T".
internal sealed class TranscriptHeader : PlainButton
{
    private readonly RotateTransform turn = new();
    private bool expanded;

    public TranscriptHeader(bool expanded, Action toggle)
    {
        var chevron = Ui.Image("chevron.down", 9.5, Palette.Label3);
        chevron.FontWeight = FontWeight.Bold;
        chevron.RenderTransform = turn;
        chevron.RenderTransformOrigin = RelativePoint.Center;
        var title = Ui.Text("Transcript", 12, Palette.Label, FontWeight.SemiBold);
        title.VerticalAlignment = VerticalAlignment.Center;
        var key = new KeyHint(KeyHint.Windows("⌘T")) { VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { Height = 40, ColumnSpacing = 8, Background = Brushes.Transparent };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(chevron);
        Grid.SetColumn(title, 1);
        row.Children.Add(title);
        Grid.SetColumn(key, 2);
        row.Children.Add(key);
        Content = row;
        Click += (_, _) => toggle();
        Expanded = expanded;
    }

    public bool Expanded
    {
        get => expanded;
        set
        {
            expanded = value;
            turn.Angle = value ? 0 : -90;
            AutomationProperties.SetName(this, value ? "Collapse transcript" : "Expand transcript");
        }
    }
}

/// The conversation so far: newest at the bottom with older lines fading out under the top edge.
public sealed class TranscriptView : UserControl
{
    private readonly string interviewerName;
    private readonly bool learn;
    private readonly SessionFormat format;
    private readonly DesignRound round;
    private readonly ScrollViewer scroller;
    private readonly StackPanel list = new() { Orientation = Orientation.Vertical };
    private readonly LinearGradientBrush fade = new() { StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative) };
    private readonly List<string> keys = [];
    private bool atBottom = true;

    public TranscriptView(List<TranscriptItem> items, string interviewerName, bool learn = false, SessionFormat format = SessionFormat.Coding,
        DesignRound round = DesignRound.Hld)
    {
        this.interviewerName = interviewerName;
        this.learn = learn;
        this.format = format;
        this.round = round;
        scroller = new ScrollViewer
        {
            Content = new Border { Padding = new Thickness(16, 18, 16, 14), Child = list },
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Focusable = false,
        };
        scroller.ScrollChanged += (_, _) => atBottom = scroller.Offset.Y >= scroller.ScrollBarMaximum.Y - 2;
        list.SizeChanged += (_, _) => { if (atBottom) ToBottom(); };
        scroller.SizeChanged += (_, _) => { if (atBottom) ToBottom(); };
        var mask = new Rectangle { Height = 18, VerticalAlignment = VerticalAlignment.Top, IsHitTestVisible = false, Fill = fade };
        var grid = new Grid();
        grid.Children.Add(scroller);
        grid.Children.Add(mask);
        Content = grid;
        Focusable = false;
        PaintFade();
        AttachedToVisualTree += (_, _) => { Palette.Changed -= PaintFade; Palette.Changed += PaintFade; PaintFade(); };
        DetachedFromVisualTree += (_, _) => Palette.Changed -= PaintFade;
        Update(items);
    }

    private void PaintFade()
    {
        fade.GradientStops.Clear();
        fade.GradientStops.Add(new GradientStop { Color = Palette.Panel.Color, Offset = 0 });
        fade.GradientStops.Add(new GradientStop { Color = Palette.WithAlpha(Palette.Panel.Color, 0), Offset = 1 });
    }

    public void Update(List<TranscriptItem> items)
    {
        var lastID = keys.Count == 0 ? null : keys[^1];
        var wanted = items.Select(Key).ToList();
        var same = 0;
        while (same < keys.Count && same < wanted.Count && keys[same] == wanted[same]) same++;
        if (same == keys.Count && same == wanted.Count) return;
        while (list.Children.Count > same) list.Children.RemoveAt(list.Children.Count - 1);
        keys.RemoveRange(same, keys.Count - same);
        for (var i = same; i < items.Count; i++)
        {
            list.Children.Add(items[i] switch
            {
                TranscriptItem.Line line => new TranscriptLine(line.Entry, interviewerName),
                TranscriptItem.PhaseStart phase => new PhaseDivider(phase.Phase, learn, format, round),
                _ => new Grid(),
            });
            keys.Add(wanted[i]);
        }
        if (items.Count > 0 && items[^1].Id != lastID?.Split('|')[0]) ToBottom();
    }

    private static string Key(TranscriptItem item) => item switch
    {
        TranscriptItem.Line line => $"{item.Id}|{line.Entry.Interrupted}|{line.Entry.Text}",
        _ => item.Id,
    };

    private void ToBottom()
    {
        atBottom = true;
        Dispatcher.UIThread.Post(() => scroller.Offset = new Vector(0, scroller.ScrollBarMaximum.Y));
    }
}

/// One spoken line ("Sam  6:12", then the text) or a test-run event.
public sealed class TranscriptLine : UserControl
{
    public TranscriptLine(TranscriptEntry entry, string interviewerName, bool highlighted = false)
    {
        Focusable = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Control body;
        if (entry.Speaker == Speaker.Event)
        {
            var e = new TranscriptEvent(entry.Text);
            var glyph = Ui.Image(e.SystemImage, 12, e.Passed == true ? Palette.Positive : e.Passed == false ? Palette.Negative : Palette.Label3);
            glyph.VerticalAlignment = VerticalAlignment.Top;
            glyph.Margin = new Thickness(0, 1, 0, 0);
            var words = Ui.Text(e.Text, 12, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            var time = Ui.Text(Format.Clock(entry.Start), 10.5, Palette.Label3, mono: true);
            var row = new Grid { ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            row.Children.Add(glyph);
            Grid.SetColumn(words, 1);
            row.Children.Add(words);
            Grid.SetColumn(time, 2);
            row.Children.Add(time);
            body = new Border { Padding = new Thickness(0, 6, 0, 6), Child = row };
        }
        else
        {
            var interviewer = entry.Speaker == Speaker.Interviewer;
            var who = Ui.Text(interviewer ? interviewerName : "You", 11, interviewer ? Palette.AccentText : Palette.Label2, FontWeight.SemiBold);
            var stamp = Ui.Text(Format.Clock(entry.Start), 10.5, Palette.Label3, mono: true);
            var head = Ui.Row(7, who, stamp);
            var text = new SelectableTextBlock
            {
                Text = entry.Text + (entry.Interrupted ? "…" : ""),
                Foreground = interviewer ? Palette.Label : Palette.Label2,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Math.Round(12.5 * 1.19) + 3,
                HorizontalAlignment = HorizontalAlignment.Left,
            };
            Font.Ui(text, 12.5);
            if (entry.Interrupted) text.Help($"Cut off. Planned: {entry.PlannedText ?? entry.Text}");
            body = new Border { Padding = new Thickness(0, 7, 0, 7), Child = Ui.Column(3, head, text) };
        }
        Content = highlighted
            ? new Border { Padding = new Thickness(8, 0, 8, 0), Background = Palette.AccentTint, CornerRadius = new CornerRadius(8), Child = body }
            : body;
    }
}

/// "─── Approach ───": where a phase began.
internal sealed class PhaseDivider : UserControl
{
    public PhaseDivider(Phase phase, bool learn = false, SessionFormat format = SessionFormat.Coding, DesignRound round = DesignRound.Hld)
    {
        var name = format == SessionFormat.SystemDesign ? DesignStage.Of(phase).Title(round)
            : format == SessionFormat.Build ? phase.Name(SessionFormat.Build)
            : learn ? LearnStage.Of(phase).Title
            : phase == Phase.Clarify ? "Clarify" : phase.DisplayName;
        var label = new SectionLabel(name) { VerticalAlignment = VerticalAlignment.Center };
        var left = Hairline.Make();
        var right = Hairline.Make();
        left.VerticalAlignment = VerticalAlignment.Center;
        right.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.Children.Add(left);
        Grid.SetColumn(label, 1);
        row.Children.Add(label);
        Grid.SetColumn(right, 2);
        row.Children.Add(right);
        Content = new Border { Padding = new Thickness(0, 10, 0, 10), Child = row };
        Focusable = false;
    }
}

public sealed partial class LessonStepList
{
    public enum PlaceType { Done, Current, Ahead }

    public static string Heading(LessonProgress lesson) => Heading(lesson.Titles.Count, lesson.Current);
    public static string Heading(int steps, int? current) => current is { } at ? $"Step {at + 1} of {steps}" : $"{steps} steps";

    public static PlaceType Place(int index, int? current)
    {
        if (current is not { } at) return PlaceType.Ahead;
        return index < at ? PlaceType.Done : index == at ? PlaceType.Current : PlaceType.Ahead;
    }
}

/// A transcript event in words: "[ran the tests: 24/24 passed]" → "You ran the tests · 24 of 24 passed".
public sealed partial record TranscriptEvent
{
    public string Text { get; set; }
    public string SystemImage { get; set; }
    public bool? Passed { get; set; }

    public TranscriptEvent(string raw)
    {
        var body = raw.Trim('[', ']', ' ');
        const string prefix = "ran the tests: ";
        if (body.StartsWith(prefix, StringComparison.Ordinal))
        {
            var result = body[prefix.Length..];
            var numbers = Regex.Split(result, @"\D+").Where(p => p.Length > 0 && int.TryParse(p, NumberStyles.None, CultureInfo.InvariantCulture, out _))
                .Select(p => int.Parse(p, CultureInfo.InvariantCulture)).ToList();
            Text = "You ran the tests · " + Fraction().Replace(result, m => $"{m.Groups[1].Value} of {m.Groups[2].Value}");
            Passed = result.Length > 0 && char.IsDigit(result[0]) && numbers.Count >= 2 && numbers[0] == numbers[1];
            SystemImage = Passed == true ? "checkmark.circle.fill" : "xmark.circle.fill";
        }
        else
        {
            Text = body.Length == 0 ? "" : char.ToUpperInvariant(body[0]) + body[1..];
            SystemImage = "info.circle";
            Passed = null;
        }
    }

    [GeneratedRegex(@"(\d+)/(\d+)")]
    private static partial Regex Fraction();
}
