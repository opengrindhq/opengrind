// Ported in full, as code-built controls. On Windows "Show in Finder" is "Show in File Explorer", and Export as Markdown uses the system's save picker.
using System.Diagnostics;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using OpenGrind.Core;
using OpenGrind.Session;
using Windows.Foundation;
using Windows.System;
using Windows.UI.Text;
using Windows.UI;

namespace OpenGrind.App;

/// What the report's toolbar does besides showing the report.
public sealed record ReportActions(
    /// The back capsule's label ("History", "Library").
    string BackTitle,
    /// What the back capsule does.
    Action Back,
    /// "Practice again"; null hides it. On a Learn or system design page it is "Practice", straight into practice on the problem.
    Action? PractiseAgain = null,
    /// Learn's "Interview": the problem's setup with Interview chosen; null hides it.
    Action? InterviewOnThis = null,
    /// Shown when the report is missing and can be written now.
    Func<Task>? WriteReport = null,
    bool IsWritingReport = false,
    string? WriteProblem = null,
    /// Shown instead of "No report yet" when the report model failed (`ReportFailureCard`).
    UIElement? FailureCard = null,
    /// Shown instead of "No report yet" while the end screen asks whether to write it (`ReportChoiceCard`).
    UIElement? ChoiceCard = null,
    /// What writing the report would cost, for the Write report button and the line under it.
    ReportCostEstimate? Estimate = null,
    /// Why there is no report, when the caller knows better than the saved outcome.
    string? MissingReason = null,
    /// The reports in this format before this one, oldest first, for each skill row's line; null leaves the lines out.
    Func<Task<List<SkillTrendPoint>>>? SkillHistory = null,
    /// The last report on the same question before this one: dashed on the radar and the verdict scale, and each row's change; null leaves
    /// them out.
    Func<Task<EarlierScores?>>? EarlierScores = null,
    /// The question's reference design as a figure page's SVG, for "Yours | Reference" beside a design's board; null, or a null answer, shows no
    /// reference.
    Func<Task<string?>>? ReferenceFigure = null);

/// The text every part of the report sets: wrapped, at the Mac's line spacing.
internal static class ReportText
{
    public static TextBlock Wrapped(string text, double size, Brush color, FontWeight? weight = null, double lineSpacing = 0, bool selectable = false, bool mono = false)
    {
        var block = Ui.Text(text, size, color, weight, mono);
        block.TextWrapping = TextWrapping.Wrap;
        if (lineSpacing > 0) block.LineHeight = Math.Round(size * 1.19) + lineSpacing;
        block.IsTextSelectionEnabled = selectable;
        block.HorizontalAlignment = HorizontalAlignment.Left;
        return block;
    }

    /// A display heading: bold, tracked in by 3.5% of its size.
    public static TextBlock Display(string text, double size, Brush color, bool selectable = false)
    {
        var block = new TextBlock { Text = text, Foreground = color, TextLineBounds = TextLineBounds.Full, IsTextSelectionEnabled = selectable };
        Font.Display(block, size);
        return block;
    }

    /// A chevron that turns a quarter when its section is open.
    public static (TextBlock Glyph, RotateTransform Turn) Chevron(double size, Brush color, FontWeight? weight = null)
    {
        var glyph = Ui.Image("chevron.right", size, color);
        glyph.FontWeight = weight ?? FontWeights.Bold;
        glyph.RenderTransformOrigin = new Point(0.5, 0.5);
        var turn = new RotateTransform();
        glyph.RenderTransform = turn;
        return (glyph, turn);
    }
}

/// The skill picked out on the radar and its row, by hovering either (the Mac's `@Binding var focused`).
internal sealed class SkillFocus
{
    public string? Value { get; private set; }
    public event Action? Changed;

    public void Set(string? value)
    {
        if (Value == value) return;
        Value = value;
        Changed?.Invoke();
    }
}

/// The report: a document page, not a settings form. A scored report opens with the verdict, its first sentence and the five-step scale, then
/// the skills as a radar beside where to focus (a design's board, or the reference, beside them), all in the first screen; then how the time
/// went, the skills as rows with their change and line, and the strengths; then (below the fold) the final code, the last run and the
/// solution. The transcript opens in a sheet, also from any quote's time.
public sealed partial class ReportView : UserControl
{
    private readonly ReportDocument document;
    private readonly ReportActions actions;
    private readonly SkillFocus focus = new();
    private readonly SessionTimeline timeline;
    /// A lesson's steps as boards, with each step's picture decoded; empty when the lesson kept no pictures or has no stages.
    private readonly List<LearnStep> learnSteps;
    private readonly Dictionary<string, ImageSource> learnImages = [];
    private readonly ScoredTop? scoredTop;
    private readonly SkillsBand? bands;
    /// A design's board, or the reference, across the page under the top.
    private readonly ContentPresenter designSection = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly RadialGradientBrush glow = new() { MappingMode = BrushMappingMode.RelativeToBoundingBox, Center = new Point(0.5, 0.5), GradientOrigin = new Point(0.5, 0.5), RadiusX = 0.5, RadiusY = 0.5 };
    private readonly StackPanel page = new() { HorizontalAlignment = HorizontalAlignment.Stretch };
    /// The reference opened larger, over the page.
    private readonly ContentPresenter over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private CancellationTokenSource? loading;
    private EarlierScores? earlier;
    private List<SkillTrendPoint> history = [];
    private string? reference;

    /// From this wide the skills' rows have the strengths beside them.
    public const double BesideAt = 1000;

    /// Whether the page shows a design's board or reference under the top: a Design or Build interview with either.
    public static bool ShowsDesignSection(ReportDocument document, string? reference) =>
        !document.IsLearn && document.Report is not null && ReferenceFigure.BoardFigureID(document.Format) is not null
        && DesignBoardSidesWords.Of(document.BoardImage is not null, reference is not null) is not null;

    /// Whether the top waits for the reference before it is laid out: a design with no board of yours could otherwise lay the page out without
    /// its design section, then push everything under it down when the reference arrives.
    public static bool HoldsTop(ReportDocument document, bool canLookUp, string? lookedUp) =>
        canLookUp && !document.IsLearn && document.Report is not null && document.BoardImage is null
        && ReferenceFigure.BoardFigureID(document.Format) is not null && lookedUp != document.SessionID;

    /// The top's height while it waits for the reference.
    private const double HeldTopHeight = 420;

    public ReportView(ReportDocument document, ReportActions actions)
    {
        this.document = document;
        this.actions = actions;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;

        // The session's picture, built when the page opens (a report arriving builds a new page).
        timeline = document.IsLearn ? SessionTimeline.Learn(document) : SessionTimeline.Interview(document);
        // A lesson's steps and their pictures, decoded once here rather than on every redraw.
        learnSteps = document.IsLearn ? LearnStep.Steps(document, timeline.Pins) : [];
        foreach (var step in learnSteps)
        {
            if (step.Board is LearnStep.BoardType.Picture picture) learnImages[step.Id] = LearnStepBoards.Decode(picture.Png);
        }

        page.Children.Add(Header());
        if (document.IsLearn && document.Summary is { } summary)
        {
            // A lesson's pattern, its key insight and what to do next, before the picture.
            page.Children.Add(new LearnSummaryTop(summary, actions) { Margin = new Thickness(0, 22, 0, 0) });
        }
        else if (!document.IsLearn && document.Report is { } report)
        {
            // A scored report's verdict, radar and where to focus in the first screen.
            scoredTop = new ScoredTop(report, document.Format, document.DesignRound, focus, null, Jump) { Margin = new Thickness(0, 22, 0, 0) };
            if (HoldsTop(document, actions.ReferenceFigure is not null, null))
            {
                // A moment's blank, the top's height, while the reference is looked up.
                scoredTop.Opacity = 0;
                scoredTop.MinHeight = HeldTopHeight;
                scoredTop.MaxHeight = HeldTopHeight;
            }
            page.Children.Add(scoredTop);
            // A design's board, or the reference, across the page under them.
            ShowDesignSection();
            page.Children.Add(designSection);
        }
        // The session as a picture first, across the page: the phases, who talked, the code and the runs, and the report's
        // moments as numbers on it.
        (string Title, Action<SessionTimeline.Pin> Run)? pinAction = null;
        if (document.Transcript.Count > 0) pinAction = ("Show in transcript", pin => Jump(pin.At / 60));
        page.Children.Add(new SessionTimelineView(
            timeline, pinAction: pinAction, title: document.IsLearn ? "How the lesson went" : "How the session went") { Margin = new Thickness(0, 28, 0, 0) });
        if (learnSteps.Count > 0)
            page.Children.Add(new LearnStepBoards(learnSteps, learnImages, document.Summary?.Mistakes ?? []) { Margin = new Thickness(0, 24, 0, 0) });
        page.Children.Add(Rule(20));
        if (document.IsLearn)
        {
            if (document.Summary is { } summaryBlocks)
                page.Children.Add(new LearnSummaryBlocks(summaryBlocks, actions, timeline.Pins, Jump));
            else
                page.Children.Add(new MissingSummary(document, actions) { Margin = new Thickness(0, 34, 0, 34) });
        }
        else if (document.Report is { } scored)
        {
            bands = new SkillsBand(scored, focus, Jump) { Margin = new Thickness(0, 28, 0, 0) };
            bands.Show(SkillRows(scored), ScoredTop.ShownFocus(scored));
            page.Children.Add(bands);
        }
        else
        {
            page.Children.Add(new MissingReport(document, actions) { Margin = new Thickness(0, 34, 0, 34) });
        }
        page.Children.Add(Rule(32));
        // The last board is shown here unless the steps above or the top already show it (a board on top needs no reference).
        page.Children.Add(new BelowTheFold(document, showsBoard: learnSteps.Count == 0 && !ShowsDesignSection(document, null)) { Margin = new Thickness(0, 24, 0, 0) });

        var scroller = new ScrollViewer
        {
            Content = new Border { Padding = new Thickness(Metrics.PageMargin, 28, Metrics.PageMargin, 56), Child = page },
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            HorizontalScrollMode = ScrollMode.Disabled,
        };
        page.SizeChanged += (_, e) => WidthChanged(e.NewSize.Width);

        // The verdict's soft light, as on setup. Behind the bar too, so it ends only at the panel's own edge.
        var light = new Microsoft.UI.Xaml.Shapes.Ellipse
        {
            Width = 700, Height = 700, Fill = glow, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top, RenderTransform = new TranslateTransform { X = 300, Y = -360 },
        };
        var bar = ActionBar();
        var root = new Grid { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.Children.Add(light);
        Grid.SetRowSpan(light, 3);
        var rule = Hairline.Make();
        rule.Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0);
        Grid.SetRow(rule, 1);
        Grid.SetRow(scroller, 2);
        root.Children.Add(bar);
        root.Children.Add(rule);
        root.Children.Add(scroller);
        // The bar is above the page: a scroll view near it would take its clicks.
        Canvas.SetZIndex(bar, 1);
        Canvas.SetZIndex(rule, 1);
        Grid.SetRowSpan(over, 3);
        Canvas.SetZIndex(over, 2);
        root.Children.Add(over);
        var clip = new Grid { Background = Palette.Panel };
        clip.Children.Add(root);
        clip.SizeChanged += (_, e) => clip.Clip = new RectangleGeometry { Rect = new Rect(0, 0, e.NewSize.Width, e.NewSize.Height) };
        Content = clip;
        PaintGlow();
        Loaded += (_, _) => { Palette.Changed += PaintGlow; PaintGlow(); _ = Load(); };
        Unloaded += (_, _) => { Palette.Changed -= PaintGlow; loading?.Cancel(); };
    }

    private void PaintGlow()
    {
        var tint = Palette.AccentTint.Color;
        glow.GradientStops.Clear();
        glow.GradientStops.Add(new GradientStop { Color = Color.FromArgb((byte)Math.Min(255, tint.A * 1.2), tint.R, tint.G, tint.B), Offset = 0 });
        glow.GradientStops.Add(new GradientStop { Color = Color.FromArgb(0, tint.R, tint.G, tint.B), Offset = 1 });
    }

    private static Microsoft.UI.Xaml.Shapes.Rectangle Rule(double top)
    {
        var line = Hairline.Make();
        line.Margin = new Thickness(0, top, 0, 0);
        return line;
    }

    private List<SkillScoreRow> SkillRows(Report report) =>
        SkillScoreRow.Rows(report, document.Format, document.DesignRound, document.StartedAt, earlier, history);

    /// A design's board or reference under the top, or nothing when it has neither. A new pair each time (this page is one report's), so its
    /// toggle never carries over from another report.
    private void ShowDesignSection()
    {
        var shows = ShowsDesignSection(document, reference);
        designSection.Content = shows ? new DesignBoardPair(document.BoardImage, reference, build: document.Format == SessionFormat.Build, expand: Expand) : null;
        designSection.Margin = new Thickness(0, shows ? 28 : 0, 0, 0);
    }

    private void Expand(ExpandedFigure figure) => over.Content = new ExpandedFigureView(figure, () => over.Content = null);

    /// The last report on the same question, the reports before this one and the reference, asked for as the page opens; never the last
    /// page's outline, lines or reference under this one.
    private async Task Load()
    {
        if (document.IsLearn || document.Report is not { } report || scoredTop is null) return;
        loading?.Cancel();
        var mine = loading = new CancellationTokenSource();
        var figure = actions.ReferenceFigure is { } loadFigure ? await loadFigure() : null;
        var found = actions.EarlierScores is { } loadEarlier ? await loadEarlier() : null;
        var points = actions.SkillHistory is { } loadHistory ? await loadHistory() : [];
        if (mine.IsCancellationRequested) return;
        earlier = found;
        history = points;
        reference = figure;
        scoredTop.Earlier = found;
        ShowDesignSection();
        scoredTop.Opacity = 1;
        scoredTop.MinHeight = 0;
        scoredTop.MaxHeight = double.PositiveInfinity;
        bands?.Show(SkillRows(report), ScoredTop.ShownFocus(report));
    }

    private void WidthChanged(double width)
    {
        bands?.SetWidth(width);
        scoredTop?.SetWidth(width);
    }

    /// Opens the transcript at a moment.
    private void Jump(double minute) => OpenTranscript(ReportDocument.EntryID(minute, document.Transcript));

    // Header

    private FrameworkElement Header() =>
        new ReportHeader(document.IsLearn ? PageKind.Learn : PageKind.Interview, document.Problem.Title, document.StartedAt,
            lead: document.IsRandom ? "Random interview. The problem was" : null, difficulty: document.Problem.Difficulty, facts: Facts);

    private List<string> Facts
    {
        get
        {
            var parts = document.IsDesign ? [] : new List<string> { document.LanguageLabel };
            if (document.Outcome is { } outcome)
                parts.Add(document.IsLearn ? Format.Duration(outcome.Elapsed) : Format.MinutesUsed(outcome.Elapsed, document.DurationMinutes));
            else parts.Add("interrupted");
            parts.Add(Format.Mode(document.Mode));
            parts.Add(document.IsLearn ? $"with {document.InterviewerName}" : $"{Format.Strictness(document.Strictness)} interviewer");
            return parts;
        }
    }

    // Action bar

    /// Back on the left; the transcript (when anything was said), exporting, then the page's own buttons, the last its primary. In the page
    /// rather than the window's toolbar, so it sits on the report's own panel.
    private FrameworkElement ActionBar()
    {
        var trailing = new List<UIElement>();
        if (actions.InterviewOnThis is { } interview)
            trailing.Add(SessionKindButton.Make(SessionKind.Interview, interview).Help("Set up a mock interview on this problem"));
        if (actions.PractiseAgain is { } practiseAgain)
        {
            if (document.IsLearn || document.IsDesign)
            {
                // Both go straight to practice: a lesson's "Practice", and a design's board.
                trailing.Add(SessionKindButton.Make(SessionKind.Practice, practiseAgain, isPrimary: true)
                    .Help(document.IsLearn ? "Solve it again now in Practice, on your own" : "Draw it on the board, nothing graded"));
            }
            else
            {
                // The start sheet with this interview's choices filled in: it repeats the interview.
                trailing.Add(SessionKindButton.Make(SessionKind.Interview, practiseAgain, title: "Interview again", symbol: "arrow.clockwise", isPrimary: true)
                    .Help("Start this interview again, with the same choices"));
            }
        }
        return new PageActions(actions.BackTitle, actions.Back,
            transcript: document.Transcript.Count > 0 ? () => OpenTranscript(null) : null,
            export: new PageExport(Markdown: () => _ = Export(), Folder: document.Directory), trailing: trailing);
    }

    // Export

    private async Task Export()
    {
        try
        {
            var picker = new Windows.Storage.Pickers.FileSavePicker { SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary, SuggestedFileName = ReportMarkdown.SuggestedFileName(document) };
            picker.FileTypeChoices.Add("Markdown", [".md"]);
            // An unpackaged desktop app tells the picker which window it belongs to.
            WinRT.Interop.InitializeWithWindow.Initialize(picker, Process.GetCurrentProcess().MainWindowHandle);
            var file = await picker.PickSaveFileAsync();
            if (file is null) return;
            await File.WriteAllBytesAsync(file.Path, System.Text.Encoding.UTF8.GetBytes(ReportMarkdown.Render(document)));
        }
        catch (Exception error)
        {
            await Problem("Export failed", error.Message);
        }
    }

    private async Task Problem(string title, string message)
    {
        if (XamlRoot is not { } root) return;
        var dialog = new ContentDialog { XamlRoot = root, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light, Title = title, Content = message, CloseButtonText = "OK", DefaultButton = ContentDialogButton.Close };
        try { await dialog.ShowAsync(); } catch { }
    }

    // The transcript

    /// The whole conversation, opened at a line which is washed in accent for a moment.
    private async void OpenTranscript(Guid? highlighted)
    {
        if (XamlRoot is not { } root) return;
        var dialog = new SheetDialog(root);
        dialog.Present(new TranscriptSheet(document, highlighted, dialog.Hide));
        await dialog.ShowAsync();
    }
}

/// The face of the Export button: a secondary button's, since the list it opens is its own control.
internal sealed partial class ExportFace : UserControl
{
    public ExportFace()
    {
        var label = OpenGrindButton.Label("square.and.arrow.up", "Export");
        foreach (var child in label.Children.OfType<TextBlock>()) child.Foreground = Palette.Label;
        label.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 30, Padding = new Thickness(OpenGrindButton.Inset(OpenGrindButton.Size.Regular), 0, OpenGrindButton.Inset(OpenGrindButton.Size.Regular), 0),
            CornerRadius = new CornerRadius(8), Background = Palette.Raised, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), Child = label,
        };
        Content = face;
        IsTabStop = false;
        Hover.Track(this, (hovering, _) => face.Background = hovering ? Palette.Raised2 : Palette.Raised);
    }
}

// Sections

/// A scored report's first screen: "Verdict", the verdict and the headline's first sentence on one line, the five-step scale under them (the
/// last report on this question dashed), then the skills as a small radar (`SkillRadar` small, its frame fitted round the chart) with the note on
/// its dashed shape right under it, beside the places to focus, which take the rest of the width.
public sealed partial class ScoredTop : UserControl
{
    private readonly Report report;
    private readonly SessionFormat format;
    private readonly DesignRound round;
    private readonly SkillFocus focused;
    private readonly Action<double> jump;
    private readonly ContentPresenter scale = new() { HorizontalContentAlignment = HorizontalAlignment.Left };
    private readonly ContentPresenter lower = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private EarlierScores? earlier;
    private SkillRadar? radar;
    private double width;
    private bool? stacked;

    /// How many places to focus the top shows beside the radar; the rest are with the strengths below.
    public const int FocusShown = 3;

    /// The insights the top shows beside the radar: where to focus (up to `limit`), or the strengths when there is nothing to focus on.
    public static (int Focus, bool Strengths) ShownFocus(Report report, int limit = FocusShown) =>
        report.FocusAreas.Count == 0 ? (0, true) : (Math.Min(report.FocusAreas.Count, limit), false);

    /// From this much wider than the radar, where to focus stands beside it.
    public const double FocusBesideRadar = 340;

    private List<Report.DimensionAssessment> Rows => report.DimensionsInRubricOrder(format, round);
    private List<SkillScore> Skills => Rows.Select(r => new SkillScore(r.Dimension, r.Score)).ToList();

    internal ScoredTop(Report report, SessionFormat format, DesignRound round, SkillFocus focused, EarlierScores? earlier, Action<double> jump)
    {
        this.report = report;
        this.format = format;
        this.round = round;
        this.focused = focused;
        this.earlier = earlier;
        this.jump = jump;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;

        var label = new SectionLabel("Verdict");
        var verdict = ReportText.Display(report.Overall.DisplayName, 34, Palette.Label);
        verdict.MaxLines = 1;
        verdict.TextWrapping = TextWrapping.NoWrap;
        var sentence = ReportText.Wrapped(CodebaseAttemptReview.FirstSentence(report.Headline), 16, Palette.Label, selectable: true);
        sentence.MaxWidth = Metrics.ReadingWidth;
        sentence.Help(report.Headline);
        var headline = new VerdictRow(verdict, sentence) { Margin = new Thickness(0, 2, 0, 0) };
        scale.Margin = new Thickness(0, 6, 0, 0);
        lower.Margin = new Thickness(0, 18, 0, 0);
        Content = Ui.Column(0, label, headline, scale, lower);
        Build();
    }

    /// The last report on the same question: dashed on the radar and the scale, and said in a line under the radar.
    internal EarlierScores? Earlier
    {
        get => earlier;
        set
        {
            if (earlier is null && value is null) return;
            earlier = value;
            Build();
        }
    }

    /// The page's width: where to focus stands beside the radar when both fit, under it when they don't; the scale narrows too.
    internal void SetWidth(double value)
    {
        width = value;
        var next = width < SkillRadar.FrameSize(Skills).Width + FocusBesideRadar;
        if (next == stacked) return;
        Build();
    }

    private void Build()
    {
        scale.Content = new VerdictScale(report.Overall, earlier?.Overall, width: width > 0 && width < 600 ? 300 : 430);
        var skills = Skills;
        FrameworkElement? radarColumn = null;
        if (skills.Count >= 3)
        {
            radar = new SkillRadar(skills, id => focused.Set(id), earlier: earlier?.Scores) { Focused = focused.Value, Margin = new Thickness(0, 6, 0, 0) };
            focused.Changed -= SyncFocus;
            focused.Changed += SyncFocus;
            var column = Ui.Column(10, radar);
            if (earlier is not null && SkillRadar.EarlierScores(skills, earlier.Scores) is not null)
                column.Children.Add(new EarlierNote(earlier.Date, "interview on this question"));
            column.HorizontalAlignment = HorizontalAlignment.Left;
            column.VerticalAlignment = VerticalAlignment.Top;
            radarColumn = column;
        }
        var list = FocusList(FocusShown);
        var rowAt = SkillRadar.FrameSize(skills).Width + FocusBesideRadar;
        stacked = width > 0 && width < rowAt;
        var parts = new List<FrameworkElement>();
        if (radarColumn is not null) parts.Add(radarColumn);
        if (list is not null) parts.Add(list);
        lower.Content = new StackOrRow(rowAt, 16, 36, parts);
    }

    private InsightList? FocusList(int limit)
    {
        var shown = ShownFocus(report, limit);
        // Nothing to focus on and no strengths either (a short session): the radar stands alone.
        if (shown.Strengths && report.Strengths.Count == 0) return null;
        return new InsightList(
            shown.Strengths ? "Strengths" : "Where to focus", shown.Strengths ? "checkmark.seal.fill" : "scope",
            shown.Strengths ? Palette.Positive : Palette.AccentText,
            shown.Strengths ? report.Strengths : report.FocusAreas.Take(shown.Focus).ToList(), numbered: !shown.Strengths, jump: jump)
        { HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Top };
    }

    private void SyncFocus()
    {
        if (radar is not null) radar.Focused = focused.Value;
    }
}

/// The verdict and its sentence on one line when they fit, the sentence under the verdict when they don't (`ViewThatFits`).
internal sealed partial class VerdictRow : Panel
{
    private readonly TextBlock verdict, sentence;
    private bool beside;

    public VerdictRow(TextBlock verdict, TextBlock sentence)
    {
        this.verdict = verdict;
        this.sentence = sentence;
        Children.Add(verdict);
        Children.Add(sentence);
    }

    protected override Size MeasureOverride(Size available)
    {
        var width = double.IsFinite(available.Width) ? available.Width : double.PositiveInfinity;
        verdict.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        // The sentence as one line, to see whether both fit.
        sentence.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        var single = sentence.DesiredSize;
        beside = verdict.DesiredSize.Width + 18 + single.Width <= width;
        if (beside)
        {
            var below = Math.Max(verdict.DesiredSize.Height - verdict.BaselineOffset, single.Height - sentence.BaselineOffset);
            var above = Math.Max(verdict.BaselineOffset, sentence.BaselineOffset);
            return new Size(verdict.DesiredSize.Width + 18 + single.Width, above + below);
        }
        sentence.Measure(new Size(width, double.PositiveInfinity));
        return new Size(Math.Min(width, Math.Max(verdict.DesiredSize.Width, sentence.DesiredSize.Width)), verdict.DesiredSize.Height + 8 + sentence.DesiredSize.Height);
    }

    protected override Size ArrangeOverride(Size final)
    {
        if (beside)
        {
            var top = Math.Max(verdict.BaselineOffset, sentence.BaselineOffset);
            verdict.Arrange(new Rect(0, top - verdict.BaselineOffset, verdict.DesiredSize.Width, verdict.DesiredSize.Height));
            sentence.Arrange(new Rect(verdict.DesiredSize.Width + 18, top - sentence.BaselineOffset, sentence.DesiredSize.Width, sentence.DesiredSize.Height));
        }
        else
        {
            verdict.Arrange(new Rect(0, 0, verdict.DesiredSize.Width, verdict.DesiredSize.Height));
            sentence.Arrange(new Rect(0, verdict.DesiredSize.Height + 8, Math.Min(final.Width, sentence.DesiredSize.Width), sentence.DesiredSize.Height));
        }
        return final;
    }
}

/// Views in a row from `rowAt` wide, one under the other below it: an `HStack(alignment: .top)` or a `VStack` by the width it has.
internal sealed partial class StackOrRow : Panel
{
    private readonly double rowAt, stackSpacing, rowSpacing;
    private bool row;

    public StackOrRow(double rowAt, double stackSpacing, double rowSpacing, IEnumerable<FrameworkElement> children)
    {
        this.rowAt = rowAt;
        this.stackSpacing = stackSpacing;
        this.rowSpacing = rowSpacing;
        foreach (var child in children) Children.Add(child);
    }

    protected override Size MeasureOverride(Size available)
    {
        var width = double.IsFinite(available.Width) ? available.Width : double.PositiveInfinity;
        row = width >= rowAt;
        double x = 0, y = 0, line = 0, widest = 0;
        foreach (var child in Children.Cast<FrameworkElement>())
        {
            if (row)
            {
                child.Measure(new Size(Math.Max(0, width - x), double.PositiveInfinity));
                x += (x > 0 ? rowSpacing : 0) + child.DesiredSize.Width;
                line = Math.Max(line, child.DesiredSize.Height);
            }
            else
            {
                child.Measure(new Size(width, double.PositiveInfinity));
                y += (y > 0 ? stackSpacing : 0) + child.DesiredSize.Height;
                widest = Math.Max(widest, child.DesiredSize.Width);
            }
        }
        return row ? new Size(Math.Min(x, double.IsFinite(width) ? width : x), line) : new Size(widest, y);
    }

    protected override Size ArrangeOverride(Size final)
    {
        double x = 0, y = 0;
        foreach (var child in Children.Cast<FrameworkElement>())
        {
            if (row)
            {
                if (x > 0) x += rowSpacing;
                // The last one takes what is left, as a flexible view does in an `HStack` (its own `MaxWidth` still stops it).
                var last = child == Children[^1];
                child.Arrange(new Rect(x, 0, last ? Math.Max(child.DesiredSize.Width, final.Width - x) : child.DesiredSize.Width, child.DesiredSize.Height));
                x += child.DesiredSize.Width;
            }
            else
            {
                if (y > 0) y += stackSpacing;
                child.Arrange(new Rect(0, y, Math.Min(final.Width, child.DesiredSize.Width), child.DesiredSize.Height));
                y += child.DesiredSize.Height;
            }
        }
        return final;
    }
}

/// The line under a radar with an earlier attempt's outline: what the dashed shape is.
public sealed partial class EarlierNote : UserControl
{
    public EarlierNote(DateTimeOffset date, string what)
    {
        var dash = new Microsoft.UI.Xaml.Shapes.Line
        {
            X1 = 0, Y1 = 1, X2 = 16, Y2 = 1, Stroke = Palette.Label3, StrokeThickness = 1.5, StrokeDashArray = [4 / 1.5, 3 / 1.5], Width = 16, Height = 2,
            VerticalAlignment = VerticalAlignment.Center,
        };
        var words = Ui.Text($"Your last {what}, {Ago.Day(date).ToLowerInvariant()}", 11.5, Palette.Label3);
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = Ui.Row(6, dash, words);
        IsTabStop = false;
        HorizontalAlignment = HorizontalAlignment.Left;
    }
}

/// The rest of the headline, the skills as rows (`SkillScoreRows`: score, change since last time on this question, the line over the last
/// reports in this format, and the quotes under each chevron), and beside them from `ReportView.BesideAt` wide (else under them) the strengths
/// and any place to focus the top didn't show. The rows are made again when the earlier report and the history arrive.
internal sealed partial class SkillsBand : UserControl
{
    private readonly Report report;
    private readonly SkillFocus focused;
    private readonly Action<double> jump;
    private readonly ContentPresenter rowsHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly StackPanel main;
    private InsightColumns? insights;
    private double width;
    private bool? beside;

    public SkillsBand(Report report, SkillFocus focused, Action<double> jump)
    {
        this.report = report;
        this.focused = focused;
        this.jump = jump;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        main = Ui.Column(0);
        if (CodebaseAttemptReview.AfterFirstSentence(report.Headline) is { } rest)
        {
            var folded = new FoldedText(rest, 2, 13.5) { MaxWidth = Metrics.ReadingWidth, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 18) };
            main.Children.Add(folded);
        }
        main.Children.Add(rowsHost);
    }

    /// The rows, and what the top already shows of the insights.
    public void Show(List<SkillScoreRow> rows, (int Focus, bool Strengths) shownAbove)
    {
        rowsHost.Content = new SkillScoreRows(rows, maxScore: 5, focused: focused, jump: jump);
        insights = new InsightColumns(report, shownAbove, jump);
        beside = null;
        Lay();
    }

    public void SetWidth(double value)
    {
        width = value;
        Lay();
    }

    private void Lay()
    {
        if (insights is null) return;
        var next = width >= ReportView.BesideAt;
        if (next == beside) { if (next) insights.Width = Math.Min(400, (width - 40) * 0.38); return; }
        beside = next;
        insights.Stacked = next;
        // The views move to the new layout: removed from the old one first.
        if (Content is Panel old) old.Children.Clear();
        if (next)
        {
            insights.Width = Math.Min(400, (width - 40) * 0.38);
            insights.VerticalAlignment = VerticalAlignment.Top;
            var grid = new Grid { ColumnSpacing = 40 };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.Children.Add(main);
            Grid.SetColumn(insights, 1);
            grid.Children.Add(insights);
            Content = grid;
        }
        else
        {
            insights.Width = double.NaN;
            Content = Ui.Column(40, main, insights);
        }
    }
}

/// A quote, its time (which opens the transcript there) and why it matters.
internal sealed partial class QuoteLine : UserControl
{
    public QuoteLine(Report.EvidenceQuote quote, Action<double> jump)
    {
        IsTabStop = false;
        var words = ReportText.Wrapped(quote.IsCode ? quote.Quote : $"“{quote.Quote}”", quote.IsCode ? 12 : 13, Palette.Label, selectable: true, mono: quote.IsCode);
        if (!quote.IsCode) words.FontStyle = Windows.UI.Text.FontStyle.Italic;
        var column = Ui.Column(3, words);
        if (quote.Comment.Length > 0) column.Children.Add(ReportText.Wrapped(quote.Comment, 12, Palette.Label3));
        column.MaxWidth = Metrics.ReadingWidth;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        if (quote.Minute is { } minute)
        {
            var chip = new TimeChip(minute, jump) { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 1, 0, 0) };
            row.Children.Add(chip);
        }
        Grid.SetColumn(column, 1);
        row.Children.Add(column);
        Content = row;
    }
}

/// A moment in the session; pressing it opens the transcript there.
internal sealed partial class TimeChip : PlainButton
{
    public TimeChip(double minute, Action<double> jump)
    {
        var play = Ui.Image("play.fill", 7, Palette.AccentText);
        var time = Ui.Text(Format.Clock(minute * 60), 11, Palette.AccentText, FontWeights.SemiBold, mono: true);
        time.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 18, Padding = new Thickness(5, 0, 5, 0), CornerRadius = new CornerRadius(5), Background = Palette.AccentTint,
            Child = Ui.Row(4, play, time),
        };
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        HorizontalContentAlignment = HorizontalAlignment.Left;
        Click += (_, _) => jump(minute);
        AutomationProperties.SetName(this, $"Show {Format.Clock(minute * 60)} in the transcript");
        this.Help("Show this moment in the transcript");
    }
}

/// What the top didn't show: the strengths, and any place to focus past those the top showed (numbered on from them), as two columns of
/// cards, or one over the other beside the skills.
internal sealed partial class InsightColumns : UserControl
{
    private readonly ContentPresenter host = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly List<Func<InsightList>> lists = [];
    private bool stacked;

    public InsightColumns(Report report, (int Focus, bool Strengths) shownAbove, Action<double> jump)
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var strengths = shownAbove.Strengths ? [] : report.Strengths;
        var focus = report.FocusAreas.Skip(shownAbove.Focus).ToList();
        if (strengths.Count == 0 && focus.Count == 0)
        {
            Visibility = Visibility.Collapsed;
            return;
        }
        if (strengths.Count > 0) lists.Add(() => new InsightList("Strengths", "checkmark.seal.fill", Palette.Positive, strengths, numbered: false, jump: jump));
        if (focus.Count > 0) lists.Add(() => new InsightList("Where to focus", "scope", Palette.AccentText, focus, numbered: true, firstNumber: shownAbove.Focus + 1, jump: jump));
        Content = host;
        Build();
    }

    /// One over the other: beside the skills there isn't the width for two columns of cards.
    public bool Stacked
    {
        get => stacked;
        set { if (stacked == value) return; stacked = value; Build(); }
    }

    private void Build()
    {
        if (lists.Count == 0) return;
        var made = lists.Select(make => (FrameworkElement)make()).ToList();
        if (stacked)
        {
            host.Content = Ui.Column(28, [.. made]);
            return;
        }
        var row = new Grid { ColumnSpacing = 20 };
        for (var i = 0; i < made.Count; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(made[i], i);
            row.Children.Add(made[i]);
        }
        host.Content = row;
    }
}

/// A titled column of insight cards.
internal sealed partial class InsightList : UserControl
{
    public InsightList(string title, string systemImage, Brush tint, List<Report.Insight> items, bool numbered, Action<double> jump, int firstNumber = 1)
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var mark = Ui.Image(systemImage, 10.5, tint);
        mark.FontWeight = FontWeights.SemiBold;
        mark.VerticalAlignment = VerticalAlignment.Center;
        var head = Ui.Row(6, mark, new SectionLabel(title));
        var column = Ui.Column(8, head);
        for (var index = 0; index < items.Count; index++)
            column.Children.Add(new InsightCard(items[index], numbered ? firstNumber + index : null, jump));
        Content = column;
    }
}

internal sealed partial class InsightCard : UserControl
{
    /// `number` is the rank of a focus area: the first would change the result most.
    public InsightCard(Report.Insight item, int? number, Action<double> jump)
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var row = new Grid { ColumnSpacing = 11 };
        var text = Ui.Column(4, ReportText.Wrapped(item.Title, 13.5, Palette.Label, FontWeights.SemiBold));
        if (number is { } n)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var badge = new Border
            {
                Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Background = Palette.AccentTint, VerticalAlignment = VerticalAlignment.Top,
                Child = Ui.Text($"{n}", 12, Palette.AccentText, FontWeights.Bold),
            };
            ((TextBlock)badge.Child).HorizontalAlignment = HorizontalAlignment.Center;
            ((TextBlock)badge.Child).VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(badge);
        }
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        if (item.Detail.Length > 0) text.Children.Add(ReportText.Wrapped(item.Detail, 13, Palette.Label2, lineSpacing: 3, selectable: true));
        if (item.NextTime is { Length: > 0 } next)
        {
            var arrow = Ui.Image("arrow.turn.down.right", 10, Palette.AccentText);
            arrow.FontWeight = FontWeights.SemiBold;
            arrow.VerticalAlignment = VerticalAlignment.Top;
            arrow.Margin = new Thickness(0, 4, 0, 0);
            arrow.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
            arrow.RenderTransform = new Microsoft.UI.Xaml.Media.ScaleTransform { ScaleX = -1 };
            // A grid, not a row: a row measures its text at infinite width, so long advice would run off the card instead of wrapping.
            var advice = ReportText.Wrapped(next, 13, Palette.Label, FontWeights.Medium, selectable: true);
            var line = new Grid { ColumnSpacing = 6 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(advice, 1);
            line.Children.Add(arrow);
            line.Children.Add(advice);
            line.Margin = new Thickness(0, 2, 0, 0);
            text.Children.Add(line);
        }
        if (item.Dimension is not null || item.Minute is not null)
        {
            var meta = Ui.Row(8);
            if (item.Dimension is { } dimension) meta.Children.Add(Ui.Text(Format.RubricDimension(dimension), 11.5, Palette.Label3));
            if (item.Minute is { } minute) meta.Children.Add(new TimeChip(minute, jump));
            meta.Margin = new Thickness(0, 2, 0, 0);
            text.Children.Add(meta);
        }
        Grid.SetColumn(text, number is null ? 0 : 1);
        row.Children.Add(text);
        Content = new Border
        {
            Padding = new Thickness(14, 12, 14, 12), CornerRadius = new CornerRadius(10), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = row,
        };
    }
}

/// No report: why, and Write Report when the inputs exist.
internal sealed partial class MissingReport : UserControl
{
    private readonly ReportDocument document;
    private readonly ReportActions actions;

    public MissingReport(ReportDocument document, ReportActions actions)
    {
        this.document = document;
        this.actions = actions;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        if (actions.FailureCard is { } failure && document.CanWriteReport) Content = failure;
        else if (actions.ChoiceCard is { } choice && document.CanWriteReport) Content = choice;
        else Content = ReasonAndButton();
    }

    private UIElement ReasonAndButton()
    {
        var column = Ui.Column(10, new SectionLabel("Overall signal"), Ui.Text("No report yet", 26, Palette.Label, FontWeights.Bold));
        var reason = ReportText.Wrapped(Reason, 14, Palette.Label2, selectable: true);
        reason.MaxWidth = Metrics.ReadingWidth;
        column.Children.Add(reason);
        if (actions.WriteReport is { } write && document.CanWriteReport)
        {
            var button = new OpenGrindButton(
                OpenGrindButton.Words(actions.IsWritingReport ? "Writing…" : actions.Estimate?.ButtonTitle("Write report") ?? "Write report", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Large),
                OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Large) { IsEnabled = !actions.IsWritingReport };
            button.Click += async (_, _) => await write();
            var row = Ui.Row(10, button);
            if (actions.IsWritingReport) row.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center });
            row.Margin = new Thickness(0, 6, 0, 0);
            column.Children.Add(row);
            if (actions.Estimate is { } estimate) column.Children.Add(new ReportEstimateLine(estimate));
        }
        if (actions.WriteProblem is { } problem) column.Children.Add(ReportText.Wrapped(problem, 12.5, Palette.Negative, selectable: true));
        return column;
    }

    private string Reason
    {
        get
        {
            if (actions.MissingReason is { } reason) return reason;
            if (document.Outcome?.ReportError is { } error) return error;
            if (document.Outcome is null)
            {
                return document.CanWriteReport
                    ? "The app quit before the report was written. Everything it needs was saved."
                    : "The interview was interrupted before it was saved, so there's nothing to write a report from.";
            }
            return "The report was skipped when the interview ended. Everything it needs was saved.";
        }
    }
}

// Below the fold

/// Final code (what changed, for a Build round), the last run, the final whiteboard, the optimal solution.
internal sealed partial class BelowTheFold : UserControl
{
    private readonly ReportDocument document;
    private readonly StackPanel solutionBody = Ui.Column(0);

    /// `showsBoard` is false when a lesson's steps above already show its last board.
    public BelowTheFold(ReportDocument document, bool showsBoard = true)
    {
        this.document = document;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var column = Ui.Column(36);
        if (document.Changes is { } changes)
        {
            // A Build round's work spans files: what changed against the start, not one long text.
            column.Children.Add(Ui.Column(12, LastRunLine(), new WhatYouChanged(changes, RawEnum.Of(document.Language))));
        }
        else if (!document.IsDesign && (document.FinalCode is not null || document.LastRun is not null))
        {
            var code = Ui.Column(12,
                new SectionLabel(document.StartLanguage is null ? "Final code" : $"Final code · {document.Language.DisplayName}"), LastRunLine());
            if (document.FinalCode is { } finalCode) code.Children.Add(new CodeBlock(finalCode, RawEnum.Of(document.Language)));
            if (document.DraftsNote is { } note) code.Children.Add(ReportText.Wrapped(note, 12.5, Palette.Label3));
            column.Children.Add(code);
        }
        if (document.BoardImage is { } board && showsBoard)
            column.Children.Add(Ui.Column(12, new SectionLabel("Whiteboard"), new BoardPicture(board)));
        if (document.Report?.OptimalSolution is { } solution) column.Children.Add(Solution(solution));
        Content = column;
    }

    private UIElement LastRunLine()
    {
        if (document.LastRun is { } run)
        {
            var summary = new RunSummary(run);
            var success = summary.Tone == RunSummary.ToneType.Success;
            var row = Ui.Row(8, Ui.Image(success ? "checkmark.circle.fill" : "xmark.circle.fill", 13, success ? Palette.Positive : Palette.Negative),
                Ui.Text(summary.Headline, 13, Palette.Label, FontWeights.SemiBold));
            if (summary.HiddenCount is { } hidden) row.Children.Add(Ui.Text(hidden, 12.5, Palette.Label2));
            foreach (var child in row.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
            return row;
        }
        if (document.Outcome?.LastRun is { } tally)
            return Ui.Text($"{tally.Passed} of {Format.Count(tally.Total, "test")} passed", 13, Palette.Label2);
        return Ui.Text("The code was never run.", 13, Palette.Label2);
    }

    private UIElement Solution(Report.OptimalSolutionType solution)
    {
        var (glyph, turn) = ReportText.Chevron(10, Palette.Label, FontWeights.SemiBold);
        var title = Ui.Text($"{(document.IsDesign ? "Reference design" : "Optimal solution")}: {solution.Name}", 14, Palette.Label, FontWeights.SemiBold);
        var button = new PlainButton { Content = Ui.Row(8, glyph, title), HorizontalAlignment = HorizontalAlignment.Left, HorizontalContentAlignment = HorizontalAlignment.Left };
        AutomationProperties.SetName(button, title.Text);
        var body = new OptimalSolutionView(solution, RawEnum.Of(document.Language)) { Visibility = Visibility.Collapsed };
        button.Click += (_, _) =>
        {
            var shown = body.Visibility != Visibility.Visible;
            body.Visibility = shown ? Visibility.Visible : Visibility.Collapsed;
            turn.Angle = shown ? 90 : 0;
        };
        return Ui.Column(12, button, body);
    }
}

public sealed partial class OptimalSolutionView : UserControl
{
    public OptimalSolutionView(Report.OptimalSolutionType solution, string language = "")
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var words = Ui.Column(10, ReportText.Wrapped(solution.Idea, 14, Palette.Label, selectable: true));
        if (solution.TimeComplexity.Length > 0)
            words.Children.Add(ReportText.Wrapped($"Time {solution.TimeComplexity} · Space {solution.SpaceComplexity}", 12.5, Palette.Label2, selectable: true, mono: true));
        if (solution.Explanation.Length > 0) words.Children.Add(ReportText.Wrapped(solution.Explanation, 13.5, Palette.Label, lineSpacing: 5, selectable: true));
        if (solution.ComparedToCandidate.Length > 0)
            words.Children.Add(ReportText.Wrapped($"Compared with yours: {solution.ComparedToCandidate}", 13, Palette.Label2, selectable: true));
        words.MaxWidth = Metrics.ReadingWidth;
        words.HorizontalAlignment = HorizontalAlignment.Left;
        var column = Ui.Column(10, words);
        if (solution.Code.Length > 0) column.Children.Add(new CodeBlock(solution.Code, language));
        Content = column;
    }
}

/// The whiteboard's last picture, as the models saw it: dark strokes on white in either appearance (docs/mac/modules/board.md § The picture), on a
/// card with the panel's rim. Never wider than the picture itself, so a small sketch isn't blown up.
public sealed partial class BoardPicture : UserControl
{
    /// `label` is what a screen reader says it is. `maxHeight`: the tallest the card is, its margin included; a taller picture is scaled down to fit.
    /// `fills`: the card takes the width it is given, the picture centred on it, as tall as the picture at that width (never more than `maxHeight`): a
    /// design's board across the page.
    public BoardPicture(byte[] png, string label = "The whiteboard at the end", double maxHeight = 484, bool fills = false)
    {
        IsTabStop = false;
        HorizontalAlignment = fills ? HorizontalAlignment.Stretch : HorizontalAlignment.Left;
        var bitmap = new BitmapImage();
        var image = new Image { Source = bitmap, Stretch = Stretch.Uniform, HorizontalAlignment = fills ? HorizontalAlignment.Center : HorizontalAlignment.Left };
        AutomationProperties.SetName(image, label);
        var card = new Border
        {
            Padding = new Thickness(12), CornerRadius = new CornerRadius(10), Background = new SolidColorBrush(Microsoft.UI.Colors.White),
            BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), Child = image,
            HorizontalAlignment = fills ? HorizontalAlignment.Stretch : HorizontalAlignment.Left,
        };
        Content = card;
        // The picture is taken at up to twice its size on the board; shown at board size.
        bitmap.ImageOpened += (_, _) =>
        {
            var width = Math.Min(bitmap.PixelWidth / 2.0, 820);
            image.MaxWidth = width;
            image.MaxHeight = maxHeight - 24;
        };
        _ = Load(bitmap, png);
    }

    private static async Task Load(BitmapImage bitmap, byte[] png)
    {
        try
        {
            using var stream = new Windows.Storage.Streams.InMemoryRandomAccessStream();
            await stream.WriteAsync(png.AsBuffer());
            stream.Seek(0);
            await bitmap.SetSourceAsync(stream);
        }
        catch (Exception error)
        {
            Log.Error($"A board picture couldn't be shown: {error.Message}");
        }
    }
}

/// The whole conversation, opened at a line which is washed in accent for a moment.
internal sealed partial class TranscriptSheet : UserControl, ISheetView
{
    private readonly Action close;
    private readonly Guid? highlighted;
    private readonly Dictionary<Guid, (Border Wash, FrameworkElement Line)> lines = [];

    public TranscriptSheet(ReportDocument document, Guid? highlighted, Action close)
    {
        this.close = close;
        this.highlighted = highlighted;
        IsTabStop = false;
        var done = new OpenGrindButton(OpenGrindButton.Words("Done", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
        done.Click += (_, _) => close();
        var list = new StackPanel { Spacing = 2, Padding = new Thickness(24, 16, 24, 16) };
        foreach (var entry in document.Transcript)
        {
            var wash = new Border { CornerRadius = new CornerRadius(8), Child = new TranscriptLine(entry, document.InterviewerName) };
            lines[entry.Id] = (wash, wash);
            list.Children.Add(wash);
        }
        var scroller = new ScrollViewer { Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        var column = new Grid();
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var header = new SheetHeader("Transcript", document.Problem.Title, done);
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        Grid.SetRow(scroller, 2);
        column.Children.Add(header);
        column.Children.Add(rule);
        column.Children.Add(scroller);
        Content = new Border { Background = Palette.Panel, Child = column, Width = 620, Height = 680 };
        Width = 620;
        Height = 680;
    }

    public void Cancel() => close();
    public void Confirm() => close();

    public void Opened()
    {
        if (highlighted is not { } id || !lines.TryGetValue(id, out var found)) return;
        found.Wash.Background = Palette.AccentTint;
        found.Wash.Padding = new Thickness(8, 0, 8, 0);
        DispatcherQueue.TryEnqueue(() => found.Line.StartBringIntoView(new BringIntoViewOptions { VerticalAlignmentRatio = 0.5, AnimationDesired = false }));
        // Washed in accent for a moment.
        var timer = DispatcherQueue.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(1.5);
        timer.IsRepeating = false;
        timer.Tick += (_, _) =>
        {
            found.Wash.Background = null;
            found.Wash.Padding = new Thickness(0);
        };
        timer.Start();
    }
}

/// Code on a quiet block, monospaced and selectable, in the editor's colours when its language is known. A long line wraps: a sideways scroll
/// hid its end behind a scroller that only shows while scrolling.
public sealed partial class CodeBlock : UserControl
{
    /// `language` is a language name or file extension (`CodeColours`); empty leaves the code plain.
    public CodeBlock(string code, string language = "")
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var text = new TextBlock { Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true };
        Font.Mono(text, 13);
        text.LineHeight = Math.Round(13 * 1.19) + 5;
        foreach (var piece in CodeColours.Attributed(Trim(code), language))
        {
            var run = new Run { Text = piece.Text };
            if (CodeTokenBrushes.Of(piece.Kind) is { } brush) run.Foreground = brush;
            if (piece.Bold) run.FontWeight = FontWeights.SemiBold;
            text.Inlines.Add(run);
        }
        Content = new Border
        {
            Padding = new Thickness(18), CornerRadius = new CornerRadius(12), Background = Palette.Sunken, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = text,
        };
    }

    private static string Trim(string code) => code.Trim('\n', '\r', '\v', '\f', '\u0085', (char)0x2028, (char)0x2029);
}
