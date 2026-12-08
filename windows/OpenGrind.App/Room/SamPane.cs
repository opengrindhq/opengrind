using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using OpenGrind.Core;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;
using Windows.UI.Text;
#endif

namespace OpenGrind.App;

#if !OG_PURE
/// The interviewer's panel, like a call tile with the camera off: time left at the top, Sam's orb, the live caption, then the transcript
/// (collapsible, Ctrl+T).
public sealed partial class SamPane : UserControl
{
    private readonly InterviewModel model;
    private bool showTranscript;
    private readonly ClockView? clock;
    private readonly LearnProgressView? learn;
    private readonly InterviewerTile tile;
    private readonly CaptionView caption;
    private readonly ContentPresenter mention = new() { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 8, 0, 0) };
    private readonly ContentPresenter notice = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(14, 10, 14, 0) };
    private readonly SpeakersHint hint = new() { Margin = new Thickness(22, 8, 22, 0) };
    private readonly RowDefinition spacerRow = new();
    private readonly RowDefinition transcriptRow = new();
    private readonly Rectangle rule = Hairline.Make();
    private readonly TranscriptHeader header;
    private readonly TranscriptView transcript;
    private (string? Text, bool Prominent) mentionShown;
    private Guid? noticeShown;
    private bool observing;

    public SamPane(InterviewModel model)
    {
        this.model = model;
        showTranscript = model.Defaults.Get(RoomDefaults.ShowTranscriptKey) != "false";
        // Help on a card or a story has no stage, no clock and nothing to turn off here: the top row's Back and Done do that.
        FrameworkElement? top = null;
        if (model.Talk is null)
        {
            if (model.IsLearn) top = learn = new LearnProgressView(model);
            else top = clock = new ClockView(model.Snapshot, model.ClockTone, model.Setup.DurationMinutes);
            top.Margin = new Thickness(20, 18, 20, 0);
        }
        tile = new InterviewerTile(model.Setup.InterviewerName, model.Setup.Strictness, model.Snapshot.Interviewer, model.Snapshot.CandidateSpeaking,
            model.MicrophoneLevel, model.VoiceLevel, model.IsDemo, model.IsLearn);
        // While Sam speaks, about seven lines above the transcript (the whole panel without it); once he stops, room for a long line (the
        // intro is ~9) to be read whole. Over the transcript the place is kept whether a line is up or not, so its header doesn't jump every
        // time a line ends.
        caption = new CaptionView { Margin = new Thickness(22, 14, 22, 0) };
        var head = new StackPanel { Orientation = Orientation.Vertical };
        if (top is not null) head.Children.Add(top);
        head.Children.Add(tile);
        // Served before the transcript, so a long line has its height and never runs over the transcript's header.
        head.Children.Add(caption);
        head.Children.Add(mention);
        head.Children.Add(notice);
        head.Children.Add(hint);
        header = new TranscriptHeader(showTranscript, () => ToggleTranscript()) { Margin = new Thickness(16, 0, 16, 0) };
        transcript = new TranscriptView(model.TranscriptItems, model.Setup.InterviewerName, model.IsLearn, model.Format, model.DesignRound);
        Motion.Ease(transcript, TimeSpan.FromMilliseconds(250));
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(spacerRow);
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(transcriptRow);
        grid.Children.Add(head);
        Grid.SetRow(rule, 2);
        grid.Children.Add(rule);
        Grid.SetRow(header, 3);
        grid.Children.Add(header);
        Grid.SetRow(transcript, 4);
        grid.Children.Add(transcript);
        Content = grid;
        IsTabStop = false;
        LayTranscript();
        Refresh();
        Observe(true);
        Loaded += (_, _) => { Observe(true); if (model.UsesMicrophone) model.Route.Start(); Refresh(); };
        Unloaded += (_, _) => { Observe(false); model.Route.Stop(); };
    }

    /// Ctrl+T, and the header's click: the transcript shown or folded away, remembered.
    public void ToggleTranscript()
    {
        showTranscript = !showTranscript;
        model.Defaults.Set(RoomDefaults.ShowTranscriptKey, showTranscript ? "true" : "false");
        LayTranscript();
        Refresh();
    }

    private void LayTranscript()
    {
        header.Expanded = showTranscript;
        tile.Margin = new Thickness(0, model.Talk is not null ? 40 : showTranscript ? 26 : 52, 0, 0);
        caption.Limits(maxHeight: showTranscript ? 170 : 420, finishedMaxHeight: showTranscript ? 280 : 420, keptHeight: showTranscript ? 170 : 48);
        rule.Margin = new Thickness(0, showTranscript ? 14 : 0, 0, 0);
        spacerRow.Height = showTranscript ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
        transcriptRow.Height = showTranscript ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        transcript.Opacity = showTranscript ? 1 : 0;
        transcript.Visibility = showTranscript ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Observe(bool on)
    {
        if (on == observing) return;
        observing = on;
        if (on)
        {
            model.PropertyChanged += Changed;
            model.Panel.PropertyChanged += Changed;
            model.Route.PropertyChanged += Changed;
        }
        else
        {
            model.PropertyChanged -= Changed;
            model.Panel.PropertyChanged -= Changed;
            model.Route.PropertyChanged -= Changed;
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Refresh();

    private void Refresh()
    {
        clock?.Update(model.Snapshot, model.ClockTone, model.Setup.DurationMinutes);
        learn?.Update();
        tile.Update(model.Snapshot.Interviewer, model.Snapshot.CandidateSpeaking, model.MicrophoneLevel);
        caption.Update(model.Caption, model.Snapshot.HeardOfLine, model.CaptionsShown, model.Snapshot.Interviewer != InterviewerState.Speaking);
        var wanted = (model.DrawingMention, model.Panel.BoardNewsWaits);
        if (wanted != mentionShown)
        {
            mentionShown = wanted;
            mention.Content = wanted.DrawingMention is { } text ? new BoardMention(text, wanted.BoardNewsWaits, () => model.ShowPane(PanelPane.Board)) : null;
            mention.Visibility = mention.Content is null ? Visibility.Collapsed : Visibility.Visible;
        }
        var current = model.Notice;
        if (current?.Id != noticeShown)
        {
            noticeShown = current?.Id;
            notice.Content = current is { } n ? new NoticeCard(n, () => model.Dismiss(n)) : null;
            notice.Visibility = notice.Content is null ? Visibility.Collapsed : Visibility.Visible;
        }
        hint.Visibility = model.ShowsSpeakersHint ? Visibility.Visible : Visibility.Collapsed;
        if (showTranscript) transcript.Update(model.TranscriptItems);
    }
}

/// Voice mode on speakers: one quiet line, since an echo of the interviewer can be taken for the candidate. Gone as soon as headphones go in.
internal sealed partial class SpeakersHint : UserControl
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
        IsTabStop = false;
        // A row measures its children without a limit, so the words would stay on one line and be cut at both edges: the text may take what
        // the pane has left after the glyph and the gap, and wraps there (the Mac's text wraps in its row on its own).
        SizeChanged += (_, e) => words.MaxWidth = Math.Max(0, e.NewSize.Width - 11 - 6 - 2);
        this.Help(OutputRouteWatcher.Advice(OutputRoute.Speakers));
    }
}

/// Under the caption while the interviewer's drawing waits on a board that isn't on screen: what happened and the key that shows it. A click
/// shows the board. Prominent (filled with the accent) while the board waits for the candidate to stop typing.
public sealed partial class BoardMention : PlainButton
{
    public BoardMention(string text, bool prominent, Action show)
    {
        var ink = prominent ? Palette.OnAccent : Palette.AccentText;
        var glyph = Ui.Image("pencil.and.scribble", 11, ink);
        glyph.FontWeight = FontWeights.SemiBold;
        var words = Ui.Text(text, 12, ink, prominent ? FontWeights.SemiBold : FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var key = Ui.Text(KeyHint.Windows("⌘2"), 10.5, ink, FontWeights.Medium, mono: true);
        key.VerticalAlignment = VerticalAlignment.Center;
        var cap = new Border
        {
            Height = 17, Padding = new Thickness(5, 0, 5, 0), CornerRadius = new CornerRadius(4), Child = key, BorderThickness = new Thickness(1),
            Background = prominent ? Palette.Faded(Palette.OnAccent, 0.18) : Palette.AccentTint,
            BorderBrush = prominent ? Palette.Faded(Palette.OnAccent, 0.35) : Palette.AccentRing,
        };
        var row = Ui.Row(7, glyph, words, cap);
        row.VerticalAlignment = VerticalAlignment.Center;
        var shape = new CornerRadius(13);
        var hoverLayer = new Border { CornerRadius = shape };
        var face = new Grid { Height = 26 };
        if (prominent)
        {
            var host = new Grid();
            var glowShape = new Rectangle { RadiusX = 13, RadiusY = 13, Fill = Palette.AccentColor };
            var glow = new Grid { IsHitTestVisible = false };
            glow.Children.Add(host);
            glow.Children.Add(glowShape);
            Motion.Shadow(host, glowShape, () => Palette.WithAlpha(Palette.AccentColor.Color, 0.35), 12, 2);
            face.Children.Add(glow);
            face.Children.Add(new Border { CornerRadius = shape, Background = Palette.AccentGradient });
        }
        else
        {
            face.Children.Add(new Border { CornerRadius = shape, Background = Palette.AccentTint });
        }
        face.Children.Add(hoverLayer);
        face.Children.Add(new Border { Padding = new Thickness(10, 0, 6, 0), Child = row });
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Center;
        VerticalAlignment = VerticalAlignment.Top;
        Click += (_, _) => show();
        // The Mac brightens the fill by 6%, or deepens the tint to 1.6 times its opacity.
        Hover.Track(this, (hovering, _) => hoverLayer.Background = !hovering ? null
            : prominent ? new SolidColorBrush(Palette.Rgba(255, 255, 255, 0.08)) : Palette.AccentTint);
        this.Help(prominent ? $"Show the board ({KeyHint.Windows("⌘2")}); it opens when you stop typing" : $"Show the board ({KeyHint.Windows("⌘2")})");
        AutomationProperties.SetName(this, $"{text}. Show the board");
    }
}

/// "44:37 left of 45 min" in mono, and under it a thin bar of the time used: the brand gradient, amber at 10 minutes and red at 5, never
/// blinking.
public sealed partial class ClockView : UserControl
{
    private readonly TextBlock time = Ui.Text("", 30, Palette.Label, mono: true);
    private readonly TextBlock words = Ui.Text("", 11.5, Palette.Label3, FontWeights.Medium);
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
        time.CharacterSpacing = Font.Tracking(-0.8, 30);
        words.Margin = new Thickness(0, 4, 0, 0);
        var line = new Grid { Height = 3, Margin = new Thickness(0, 12, 0, 0) };
        line.Children.Add(track);
        line.Children.Add(bar);
        line.SizeChanged += (_, _) => Paint();
        Content = Ui.Column(0, time, words, line);
        IsTabStop = false;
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
        bar.Width = Math.Max(3, track.ActualWidth * Used);
        AutomationProperties.SetName(this, $"{Format.Clock(snapshot.Remaining)} left");
    }

    /// The share of the booked time already spent, 0…1.
    private double Used
    {
        get
        {
            var total = plannedMinutes * 60;
            if (total <= 0) return 0;
            return Math.Min(Math.Max(1 - snapshot.Remaining / total, 0), 1);
        }
    }

    private Brush BarStyle => tone switch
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

/// Learn's top of the panel, where the interview's countdown is: the stage you're at in large type with what it's for, and a bar of the six
/// stages. No clock unless asked for: the timer button shows the time spent beside the stage, never coloured, never counting down.
/// The interview's amber and red have no meaning here.
public sealed partial class LearnProgressView : UserControl
{
    private readonly InterviewModel model;
    private readonly TextBlock titleText = new();
    private readonly TextBlock detailText = Ui.Text("", 11.5, Palette.Label3, FontWeights.Medium);
    private readonly TextBlock timerGlyph = Ui.Image("timer", 11, Palette.Label3);
    private readonly TextBlock timerText = Ui.Text("", 12, Palette.Label3, FontWeights.Medium, mono: true);
    private readonly Border timerFace = new() { Height = 22, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(6) };
    private readonly PlainButton? timer;
    private readonly List<Border> steps = [];
    private readonly Border stepsHost = new() { Margin = new Thickness(0, 10, 0, 0) };
    private LessonStepList? stepList;
    private Grid? stagesBar;

    private LearnStage Stage => LearnStage.Of(model.Snapshot.Phase);
    private DesignStage? DesignStageNow => model.IsDesign ? DesignStage.Of(model.Snapshot.Phase) : null;
    private string Title => model.Lesson is { } lesson ? LessonStepList.Heading(lesson)
        : DesignStageNow?.Title(model.DesignRound) ?? Stage.Title;
    private string Detail => DesignStageNow is { } design ? design.Detail(model.DesignRound) : Stage.Detail;

    public LearnProgressView(InterviewModel model)
    {
        this.model = model;
        Font.Display(titleText, 26, FontWeights.Bold);
        titleText.Foreground = Palette.Label;
        titleText.TextTrimming = TextTrimming.CharacterEllipsis;
        titleText.MaxLines = 1;
        FrameworkElement action;
        if (model.IsHelp)
        {
            // Help's way back to the practice, with the code as it is. The practice has its own timer.
            var turnOff = new OpenGrindButton(OpenGrindButton.Words("Turn off help", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            turnOff.Click += (_, _) => model.HelpActions?.TurnOff();
            turnOff.Help(model.HelpBackTip);
            action = turnOff;
        }
        else
        {
            timerGlyph.FontWeight = FontWeights.SemiBold;
            timerText.VerticalAlignment = VerticalAlignment.Center;
            var row = Ui.Row(5, timerGlyph, timerText);
            row.VerticalAlignment = VerticalAlignment.Center;
            timerFace.Child = row;
            timer = new PlainButton { Content = timerFace, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            timer.Click += (_, _) => model.ShowsLearnTimer = !model.ShowsLearnTimer;
            action = timer;
        }
        action.VerticalAlignment = VerticalAlignment.Center;
        var top = new Grid { ColumnSpacing = 8 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.Children.Add(titleText);
        Grid.SetColumn(action, 1);
        top.Children.Add(action);
        detailText.MaxLines = 1;
        detailText.TextTrimming = TextTrimming.CharacterEllipsis;
        detailText.Margin = new Thickness(0, 4, 0, 0);
        var column = Ui.Column(0, top, detailText);
        // A walkthrough: its steps in place of the stages, each one a way to go there.
        column.Children.Add(stepsHost);
        {
            var count = model.IsDesign ? Enum.GetValues<DesignStage>().Length : Enum.GetValues<LearnStage>().Length;
            var bar = new Grid { Height = 3, ColumnSpacing = 3, Margin = new Thickness(0, 12, 0, 0) };
            for (var step = 0; step < count; step++)
            {
                bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var capsule = new Border { CornerRadius = new CornerRadius(1.5) };
                Grid.SetColumn(capsule, step);
                bar.Children.Add(capsule);
                steps.Add(capsule);
            }
            column.Children.Add(bar);
            stagesBar = bar;
        }
        Content = column;
        IsTabStop = false;
        Update();
    }

    public void Update()
    {
        titleText.Text = Title;
        var lesson = model.Lesson;
        // A walkthrough's steps say what each is for, so only a pause has a line here.
        detailText.Text = model.Snapshot.IsPaused ? "paused" : Detail;
        detailText.Visibility = lesson is null || model.Snapshot.IsPaused ? Visibility.Visible : Visibility.Collapsed;
        if (lesson is not null)
        {
            if (stepList is null) stepsHost.Child = stepList = new LessonStepList(lesson, model.IsLive && model.StepsNow, index => model.PickStep(index));
            else stepList.Update(lesson, model.IsLive && model.StepsNow);
        }
        else if (stepList is not null)
        {
            stepsHost.Child = null;
            stepList = null;
        }
        if (stagesBar is not null) stagesBar.Visibility = lesson is null ? Visibility.Visible : Visibility.Collapsed;
        if (timer is not null)
        {
            var on = model.ShowsLearnTimer;
            var ink = on ? Palette.Label : Palette.Label3;
            timerGlyph.Foreground = ink;
            timerText.Foreground = ink;
            timerText.Text = model.ClockText ?? "";
            timerText.Visibility = model.ClockText is null ? Visibility.Collapsed : Visibility.Visible;
            timerFace.Background = on ? Palette.Raised : null;
            var help = on ? "Hide the timer" : "Show how long you've been at it (there's no time limit)";
            timer.Help(help);
            AutomationProperties.SetName(timer, on ? "Hide the timer" : "Show the timer");
        }
        var current = DesignStageNow is { } design ? (int)design : Stage.Index;
        for (var step = 0; step < steps.Count; step++)
        {
            steps[step].Background = step <= current ? Palette.BrandGradient : Palette.Fill;
            steps[step].Opacity = step == current ? 1 : step < current ? 0.55 : 1;
        }
        AutomationProperties.SetName(this, lesson is null ? $"Stage: {Title}" : Title);
    }
}

/// A walkthrough's lesson plan beside the board: every step on one line, the one being taught on the accent's tint, the ones taught with the
/// green dot the stage track gives a done stage. A click on a step takes the lesson there. A long plan scrolls within a few rows, kept on the
/// step being taught.
public sealed partial class LessonStepList : UserControl
{
    public const double RowHeight = 24;
    public const double VisibleRows = 6;

    private readonly Action<int> pick;
    private readonly StackPanel rows = new() { Spacing = 1 };
    private readonly ScrollViewer scroller;
    private LessonProgress lesson;
    private bool enabled;
    private int? hovered;
    private int? scrolledTo;

    public LessonStepList(LessonProgress lesson, bool enabled, Action<int> pick)
    {
        this.lesson = lesson;
        this.enabled = enabled;
        this.pick = pick;
        scroller = new ScrollViewer
        {
            Content = rows, MaxHeight = RowHeight * VisibleRows + 5,
            HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollMode = ScrollMode.Enabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, IsTabStop = false,
        };
        Content = scroller;
        IsTabStop = false;
        Draw();
        // The first view is on the current step; later moves follow it, easing.
        Loaded += (_, _) => Follow(animated: false);
    }

    public void Update(LessonProgress lesson, bool enabled)
    {
        var changed = !lesson.Titles.SequenceEqual(this.lesson.Titles) || lesson.Current != this.lesson.Current || enabled != this.enabled;
        this.lesson = lesson;
        this.enabled = enabled;
        if (!changed) return;
        Draw();
        Follow(animated: true);
    }

    private void Draw()
    {
        rows.Children.Clear();
        for (var index = 0; index < lesson.Titles.Count; index++) rows.Children.Add(Row(index, lesson.Titles[index]));
        AutomationProperties.SetName(this, Heading(lesson));
    }

    /// Keeps the step being taught in the middle of the rows when the plan scrolls.
    private void Follow(bool animated)
    {
        if (lesson.Current is not { } current || scrolledTo == current) return;
        scrolledTo = current;
        var offset = Math.Max(0, (RowHeight + 1) * current - (RowHeight * VisibleRows) / 2 + RowHeight / 2);
        DispatcherQueue?.TryEnqueue(() => scroller.ChangeView(null, offset, null, !animated || !Motion.Enabled));
    }

    /// The marker, then the title taking the rest of the row so a long title ends in an ellipsis instead of running past the edge.
    private static Grid RowContent(FrameworkElement marker, FrameworkElement name)
    {
        var grid = new Grid { ColumnSpacing = 8 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(name, 1);
        grid.Children.Add(marker);
        grid.Children.Add(name);
        return grid;
    }

    private FrameworkElement Row(int index, string title)
    {
        var place = Place(index, lesson.Current);
        var marker = new Grid { Width = 16, VerticalAlignment = VerticalAlignment.Center };
        if (place == PlaceType.Done)
        {
            marker.Children.Add(new Ellipse { Width = 5, Height = 5, Fill = Palette.Positive, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
        }
        else
        {
            marker.Children.Add(Ui.Text($"{index + 1}", 10.5, place == PlaceType.Current ? Palette.AccentText : Palette.Label3,
                place == PlaceType.Current ? FontWeights.SemiBold : FontWeights.Medium, mono: true));
        }
        var name = Ui.Text(title, 12, place == PlaceType.Current ? Palette.Label : place == PlaceType.Done ? Palette.Label2 : Palette.Label3,
            place == PlaceType.Current ? FontWeights.SemiBold : FontWeights.Medium);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = RowHeight, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(6),
            Background = place == PlaceType.Current ? Palette.AccentTint : hovered == index && enabled ? Palette.Fill : null,
            Child = RowContent(marker, name),
        };
        var button = new PlainButton { Content = face, IsEnabled = enabled, HorizontalAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => pick(index);
        button.PointerEntered += (_, _) => { hovered = index; if (place != PlaceType.Current && enabled) face.Background = Palette.Fill; };
        button.PointerExited += (_, _) =>
        {
            if (hovered == index) hovered = null;
            if (place != PlaceType.Current) face.Background = null;
        };
        button.Help(title);
        AutomationProperties.SetName(button, $"Step {index + 1}: {title}");
        return button;
    }
}

/// Sam's orb with the name, the role and what Sam is doing now.
public sealed partial class InterviewerTile : UserControl
{
    private readonly string name;
    private readonly TextBlock status = Ui.Text("", 11, Palette.AccentText, FontWeights.SemiBold);
    private readonly Ellipse dot = new() { Width = 6, Height = 6, Fill = Palette.AccentText, VerticalAlignment = VerticalAlignment.Center };
    private readonly Border pill;
    private readonly SamOrb orb;
    private bool shownMuted;

    /// `level` and `voice` move the live orb. `orbSize` is the interview room's 120 or a Codebase room's smaller call, whose name is set
    /// smaller with it; `status` says what the pill says in place of the mood's word (a Codebase call's "Can't hear you" while muted), and
    /// `muted` draws the pill in the end colour, as the dock's microphone button is.
    public InterviewerTile(string name, Strictness strictness, InterviewerState state, bool candidateSpeaking = false, double level = 0,
        VoiceLevelMeter? voice = null, bool isDemo = false, bool isMentor = false, double orbSize = 120, string? status = null, bool muted = false)
    {
        this.name = name;
        var large = orbSize >= 120;
        orb = new SamOrb(MoodOf(state, candidateSpeaking), orbSize) { HorizontalAlignment = HorizontalAlignment.Center, Level = level, Voice = voice };
        var title = Ui.Text(name, large ? 17 : 15, Palette.Label, FontWeights.SemiBold);
        title.CharacterSpacing = Font.Tracking(-0.3, large ? 17 : 15);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        title.Margin = new Thickness(0, large ? 24 : 16, 0, 0);
        var role = Ui.Text((isMentor ? "Mentor" : $"Interviewer · {Format.Strictness(strictness)}") + (isDemo ? " · scripted demo" : ""), 11.5, Palette.Label3);
        role.HorizontalAlignment = HorizontalAlignment.Center;
        role.Margin = new Thickness(0, 3, 0, 0);
        this.status.VerticalAlignment = VerticalAlignment.Center;
        pill = new Border
        {
            Height = 22, Padding = new Thickness(9, 0, 9, 0), CornerRadius = new CornerRadius(11), Background = Palette.AccentTint,
            HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, large ? 10 : 8, 0, 0), Child = Ui.Row(6, dot, this.status),
        };
        Content = Ui.Column(0, orb, title, role, pill);
        IsTabStop = false;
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

    /// The orb's mood for what the interviewer is doing: hearing whenever the candidate speaks.
    public static SamOrb.MoodType MoodOf(InterviewerState state, bool candidateSpeaking) => SamOrb.MoodOf(state, candidateSpeaking);

    public static string Describe(SamOrb.MoodType mood) => mood switch
    {
        SamOrb.MoodType.Speaking => "Speaking",
        SamOrb.MoodType.Thinking => "Thinking",
        SamOrb.MoodType.Hearing => "Hears you",
        _ => "Listening",
    };
}

/// The interviewer's current line as text, centred, in full. Not a bubble. It used to stop at three lines and cut the start off, so a long
/// line lost its beginning ("…wn words"); now it grows to `maxHeight` and then scrolls, following the newest words as they arrive.
internal sealed partial class CaptionView : UserControl
{
    private readonly FollowingCaption following;
    private readonly Grid box = new() { VerticalAlignment = VerticalAlignment.Top };
    private Guid? lineID;

    public CaptionView()
    {
        following = new FollowingCaption(" ", 16, FontWeights.Medium, 4, 170, tracking: -0.15) { VerticalAlignment = VerticalAlignment.Top };
        box.Children.Add(following);
        box.Opacity = 0;
        Motion.Ease(box, TimeSpan.FromMilliseconds(200));
        Content = box;
        IsTabStop = false;
    }

    public void Limits(double maxHeight, double finishedMaxHeight, double keptHeight)
    {
        following.Limits(maxHeight, finishedMaxHeight);
        box.MinHeight = keptHeight;
    }

    public void Update(TranscriptEntry? line, string? heard, bool enabled, bool finished)
    {
        following.Update(line?.Text ?? " ", finished, heard);
        box.Opacity = line is null ? 0 : 1;
        if (line?.Id != lineID)
        {
            lineID = line?.Id;
            AutomationProperties.SetName(this, line is { } l ? $"Caption: {l.Text}" : "");
        }
        AutomationProperties.SetAccessibilityView(this, enabled ? Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Content : Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }
}

/// A caption shown whole: as tall as its text up to `maxHeight` (null: whatever the parent offers), then scrolling.
///
/// While the line is spoken it follows the voice, not the text: each sentence arrives as it is sent to the voice, seconds before it is said,
/// so following the newest text left Sam's first sentence faded under the top edge while he was still saying it.
/// `heard` is the playback's estimate of the words said so far; they are drawn at full strength, the rest dimmed, and the scroll keeps the
/// spoken position about two thirds of the way down. Without `heard` (no voice), it follows the newest text.
///
/// Once the line is `finished` (Sam stopped speaking) it may grow to `finishedMaxHeight`, and if it still doesn't fit it goes back to its
/// start, so a long line can be read from the beginning.
///
/// No fade at the edges: it made the line leaving the top look blurred rather than scrolled away.
public sealed partial class FollowingCaption : UserControl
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
    /// The heard part laid out the same way, invisible, to know how far down the voice is.
    private readonly TextBlock heardLines;
    /// `finished` as the layout uses it, changed together with the scroll back to the start.
    private bool expanded;

    /// `size` and `weight` are the Mac's `font`; `tracking` its `.tracking` on the caller. Centred under the orb; a Codebase call's bar and its
    /// orb-beside layout set `alignment` to the left.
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
        AutomationProperties.SetAccessibilityView(heardLines, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        var stack = new Grid();
        stack.Children.Add(lines);
        stack.Children.Add(heardLines);
        scroller = new ScrollViewer
        {
            Content = stack,
            HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollMode = ScrollMode.Enabled, VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
            IsTabStop = false,
        };
        Content = scroller;
        IsTabStop = false;
        lines.SizeChanged += (_, _) => { Lay(); Follow(animated: true); };
        heardLines.SizeChanged += (_, _) => Follow(animated: true);
        SizeChanged += (_, e) => { if (this.maxHeight is null && e.PreviousSize.Height != e.NewSize.Height) Follow(animated: false); };
        Paint();
        Lay();
    }

    private TextBlock Lines(FontWeight weight, double tracking, TextAlignment alignment)
    {
        var block = new TextBlock { TextWrapping = TextWrapping.Wrap, TextAlignment = alignment, HorizontalAlignment = HorizontalAlignment.Stretch };
        Font.Ui(block, size, weight);
        block.Foreground = Palette.Label;
        block.LineHeight = Pitch;
        if (tracking != 0) block.CharacterSpacing = Font.Tracking(tracking, size);
        return block;
    }

    /// From one line's top to the next one's.
    private double Pitch => Math.Round(size * 1.19) + lineSpacing;

    /// The box's height cap, rounded down to whole lines so the bottom line is never sliced.
    private double Cap(double height)
    {
        if (Pitch <= 0) return height;
        var rows = Math.Max(1, Math.Floor(height / Pitch));
        return rows * Pitch;
    }

    private double? Limit => (expanded ? finishedMaxHeight ?? maxHeight : maxHeight) is { } h ? Cap(h) : null;

    /// The part already said, when it is a real prefix of the line.
    private string? Spoken => !finished && heard is { } h && text.StartsWith(h, StringComparison.Ordinal) ? h : null;

    /// New caps, as the panel around it changes (the transcript folded away or shown again).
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
            if (finished) scroller.ChangeView(null, 0, null, !Motion.Enabled); else Follow(animated: false);
        }
        else if (!text.StartsWith(old, StringComparison.Ordinal))
        {
            // A new line starts at its top; a growing one keeps following.
            scroller.ChangeView(null, 0, null, true);
        }
    }

    private void Paint()
    {
        lines.Inlines.Clear();
        if (Spoken is { } spoken)
        {
            lines.Inlines.Add(new Run { Text = spoken, Foreground = Palette.Label });
            lines.Inlines.Add(new Run { Text = text[spoken.Length..], Foreground = Palette.Label3 });
            heardLines.Text = spoken.Length == 0 ? " " : spoken;
        }
        else
        {
            lines.Inlines.Add(new Run { Text = text, Foreground = Palette.Label });
            heardLines.Text = "";
        }
    }

    private void Lay()
    {
        // The text's height as it is laid out now, not as it was when the last size change was reported: a line that grew a row must not be cut.
        var wanted = lines.ActualHeight;
        if (ActualWidth > 0)
        {
            lines.Measure(new Windows.Foundation.Size(ActualWidth, double.PositiveInfinity));
            wanted = Math.Max(wanted, lines.DesiredSize.Height);
        }
        Height = Limit is { } limit ? Math.Min(wanted > 0 ? wanted : Pitch, limit) : double.NaN;
    }

    /// Keeps the voice's position in view: the line being said about two thirds down, never past the end, moving by whole lines so the top
    /// line is never sliced. With no voice to follow, the newest text.
    private void Follow(bool animated)
    {
        if (finished) return;
        var visible = Limit ?? Cap(ActualHeight);
        var bottom = Math.Max(0, lines.ActualHeight - visible);
        var target = Spoken is null ? bottom : Math.Min(bottom, Math.Max(0, heardLines.ActualHeight - visible * 0.67));
        if (Pitch > 0) target = Math.Min(bottom, Math.Ceiling(target / Pitch) * Pitch);
        scroller.ChangeView(null, target, null, !animated || !Motion.Enabled);
    }
}

/// A message from the engine (a failed model call, the microphone stopped): for the person at the computer, not interview content, so it
/// isn't hidden in the debug drawer.
internal sealed partial class NoticeCard : UserControl
{
    public NoticeCard(EngineNotice notice, Action dismiss)
    {
        var glyph = Ui.Image("exclamationmark.triangle.fill", 12, Palette.Warning);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 1, 0, 0);
        var words = Ui.Text(notice.Message, 12, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        words.IsTextSelectionEnabled = true;
        var close = new PlainButton
        {
            Content = Ui.Image("xmark", 10, Palette.Label2), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
            Width = 16, Height = 16,
        };
        ((TextBlock)close.Content).FontWeight = FontWeights.SemiBold;
        close.Click += (_, _) => dismiss();
        AutomationProperties.SetName(close, "Dismiss");
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        Grid.SetColumn(close, 2);
        row.Children.Add(close);
        Content = new Border { Padding = new Thickness(10), CornerRadius = new CornerRadius(10), Background = Palette.WarningFill, Child = row };
        IsTabStop = false;
    }
}

/// "⌄ Transcript        Ctrl+T".
internal sealed partial class TranscriptHeader : PlainButton
{
    private readonly RotateTransform turn = new();
    private bool expanded;

    public TranscriptHeader(bool expanded, Action toggle)
    {
        var chevron = Ui.Image("chevron.down", 9.5, Palette.Label3);
        chevron.FontWeight = FontWeights.Bold;
        chevron.RenderTransform = turn;
        chevron.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
        var title = Ui.Text("Transcript", 12, Palette.Label, FontWeights.SemiBold);
        title.VerticalAlignment = VerticalAlignment.Center;
        var key = new KeyHint(KeyHint.Windows("⌘T")) { VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { Height = 40, ColumnSpacing = 8, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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

/// The conversation so far: from just under its header while it fits, then newest at the bottom with older lines fading out under the top
/// edge.
public sealed partial class TranscriptView : UserControl
{
    private readonly string interviewerName;
    /// Learn: dividers name Learn's stages (`LearnStage`).
    private readonly bool learn;
    private readonly SessionFormat format;
    private readonly DesignRound round;
    private readonly ScrollViewer scroller;
    private readonly StackPanel list = new() { Orientation = Orientation.Vertical, Padding = new Thickness(16, 18, 16, 14) };
    private readonly LinearGradientBrush fade = new() { StartPoint = new Windows.Foundation.Point(0.5, 0), EndPoint = new Windows.Foundation.Point(0.5, 1) };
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
            Content = list, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, IsTabStop = false,
        };
        scroller.ViewChanged += (_, _) => atBottom = scroller.VerticalOffset >= scroller.ScrollableHeight - 2;
        // Anchored at the bottom as it grows or the panel changes size, unless the person scrolled up to read.
        list.SizeChanged += (_, _) => { if (atBottom) ToBottom(animated: false); };
        scroller.SizeChanged += (_, _) => { if (atBottom) ToBottom(animated: false); };
        // No taller than the space above the first line, which is never faded.
        var mask = new Rectangle { Height = 18, VerticalAlignment = VerticalAlignment.Top, IsHitTestVisible = false, Fill = fade };
        var grid = new Grid();
        grid.Children.Add(scroller);
        grid.Children.Add(mask);
        Content = grid;
        IsTabStop = false;
        PaintFade();
        Loaded += (_, _) => { Palette.Changed -= PaintFade; Palette.Changed += PaintFade; PaintFade(); };
        Unloaded += (_, _) => Palette.Changed -= PaintFade;
        Update(items);
    }

    /// The panel's own colour, clear at the bottom: the Mac's mask over the panel.
    private void PaintFade()
    {
        fade.GradientStops.Clear();
        fade.GradientStops.Add(new GradientStop { Color = Palette.Panel.Color, Offset = 0 });
        fade.GradientStops.Add(new GradientStop { Color = Palette.WithAlpha(Palette.Panel.Color, 0), Offset = 1 });
    }

    /// Draws what changed: lines already drawn stay, a line still arriving and everything after it are drawn again.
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
        if (items.Count > 0 && items[^1].Id != lastID?.Split('|')[0]) ToBottom(animated: true);
    }

    private static string Key(TranscriptItem item) => item switch
    {
        TranscriptItem.Line line => $"{item.Id}|{line.Entry.Interrupted}|{line.Entry.Text}",
        _ => item.Id,
    };

    private void ToBottom(bool animated)
    {
        atBottom = true;
        DispatcherQueue?.TryEnqueue(() => scroller.ChangeView(null, scroller.ScrollableHeight, null, !animated || !Motion.Enabled));
    }
}

/// One spoken line ("Sam  6:12", then the text) or a test-run event.
public sealed partial class TranscriptLine : UserControl
{
    public TranscriptLine(TranscriptEntry entry, string interviewerName, bool highlighted = false)
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        FrameworkElement body;
        if (entry.Speaker == Speaker.Event)
        {
            var e = new TranscriptEvent(entry.Text);
            var glyph = Ui.Image(e.SystemImage, 12, e.Passed == true ? Palette.Positive : e.Passed == false ? Palette.Negative : Palette.Label3);
            glyph.VerticalAlignment = VerticalAlignment.Top;
            glyph.Margin = new Thickness(0, 1, 0, 0);
            var words = Ui.Text(e.Text, 12, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            var time = Ui.Text(Format.Clock(entry.Start), 10.5, Palette.Label3, mono: true);
            var row = new Grid { ColumnSpacing = 8, Padding = new Thickness(0, 6, 0, 6) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(glyph);
            Grid.SetColumn(words, 1);
            row.Children.Add(words);
            Grid.SetColumn(time, 2);
            row.Children.Add(time);
            body = row;
        }
        else
        {
            var interviewer = entry.Speaker == Speaker.Interviewer;
            var who = Ui.Text(interviewer ? interviewerName : "You", 11, interviewer ? Palette.AccentText : Palette.Label2, FontWeights.SemiBold);
            var stamp = Ui.Text(Format.Clock(entry.Start), 10.5, Palette.Label3, mono: true);
            var head = Ui.Row(7, who, stamp);
            var text = Ui.Text(entry.Text + (entry.Interrupted ? "…" : ""), 12.5, interviewer ? Palette.Label : Palette.Label2);
            text.TextWrapping = TextWrapping.Wrap;
            text.LineHeight = Math.Round(12.5 * 1.19) + 3;
            text.IsTextSelectionEnabled = true;
            text.HorizontalAlignment = HorizontalAlignment.Left;
            if (entry.Interrupted) text.Help($"Cut off. Planned: {entry.PlannedText ?? entry.Text}");
            var column = Ui.Column(3, head, text);
            column.Padding = new Thickness(0, 7, 0, 7);
            body = column;
        }
        Content = highlighted
            ? new Border { Padding = new Thickness(8, 0, 8, 0), Background = Palette.AccentTint, CornerRadius = new CornerRadius(8), Child = body }
            : body;
    }
}

/// "─── Approach ───": where a phase began.
internal sealed partial class PhaseDivider : UserControl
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
        var row = new Grid { ColumnSpacing = 10, Padding = new Thickness(0, 10, 0, 10) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(left);
        Grid.SetColumn(label, 1);
        row.Children.Add(label);
        Grid.SetColumn(right, 2);
        row.Children.Add(right);
        Content = row;
        IsTabStop = false;
    }
}
#endif

public sealed partial class LessonStepList
{
    public enum PlaceType { Done, Current, Ahead }

    /// The panel's large line: "Step 4 of 12", or how many steps there are before the first.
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
    /// For test runs: whether everything passed.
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
