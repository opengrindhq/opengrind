// Ported whole. The run itself is outside `#if !OG_PURE`, so OpenGrind.App.Tests compiles and tests it on a fake clock.
using OpenGrind.Core;
using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
#endif

namespace OpenGrind.App;

/// An online assessment as it goes: part 1's clock, the card between the parts, part 2's clock, the end. Each part is handed in once,
/// whoever asks first, the button or the clock at 0:00. The rooms do the work (`HandInPart1`, `EndPart2`); this keeps the time and the order.
/// Part 2's clock starts on the between card's button, not before.
public sealed class AssessmentRun : Observable
{
    public enum StageType { Part1, Between, Part2, Ended }

    public Guid Id { get; }
    /// The coding language part 1 is written in.
    public CodeLanguage Language { get; }
    private StageType stage = StageType.Part1;
    public StageType Stage { get => stage; private set => Set(ref stage, value); }
    private bool isHandingIn;
    /// A hand-in or the end is under way: the buttons wait, and the clock's own hand-in doesn't come too.
    public bool IsHandingIn { get => isHandingIn; private set => Set(ref isHandingIn, value); }
    private bool isConfirmingHandIn;
    /// Submit part 1's question is up.
    public bool IsConfirmingHandIn { get => isConfirmingHandIn; set => Set(ref isConfirmingHandIn, value); }
    /// Part 2's session, made at Start with everything it needs, opened by Start part 2.
    public CodebaseSession? Part2 { get; set; }
    /// Hands part 1 in: judges every test and saves the attempt; false when the save failed. Set by the app as the room opens.
    public Func<Task<bool>> HandInPart1 { get; set; } = () => Task.FromResult(true);
    /// Ends part 2: Submit if it never was, then the save, and the room goes; false when the save failed.
    public Func<Task<bool>> EndPart2 { get; set; } = () => Task.FromResult(true);
    /// The clock's wait for 0:00, while a part runs. Tests await it after moving their clock.
    public Task? Timer { get; private set; }
    public IInterviewClock Clock { get; }
    private CancellationTokenSource? timerCancel;
    private double partStartedAt;

    public AssessmentRun(CodeLanguage language, IInterviewClock? clock = null, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        Language = language;
        Clock = clock ?? new SystemClock();
    }

    /// The part on screen: 1 until part 1 is handed in, then 2.
    public int Part => Stage == StageType.Part1 ? 1 : 2;

    public static double Minutes(int part) => part == 1 ? AssessmentRunPick.CodingMinutes : AssessmentRunPick.AppMinutes;

    /// What each part's record carries.
    public AssessmentRunMark Mark(int part) => new(Id, part, Minutes(part));

    /// The part's time left: all of part 2's on the between card, none once it has ended.
    public double Remaining => Stage switch
    {
        StageType.Part1 or StageType.Part2 => Math.Max(0, Minutes(Part) * 60 - (Clock.Now - partStartedAt)),
        StageType.Between => Minutes(2) * 60,
        _ => 0,
    };

    /// Part 1's clock starts, as the room opens.
    public void Begin()
    {
        if (Stage != StageType.Part1) return;
        StartClock();
    }

    /// Submit part 1, or its clock at 0:00: judged and saved once, then the between card. A failed save keeps the room, its reason on screen
    /// and Submit there to try again; the clock, already stopped, doesn't hand in again.
    public async Task SubmitPart1()
    {
        if (Stage != StageType.Part1 || IsHandingIn) return;
        IsHandingIn = true;
        IsConfirmingHandIn = false;
        StopClock();
        var saved = await HandInPart1();
        IsHandingIn = false;
        // Left or quit meanwhile: the run has ended, and stays so.
        if (saved && Stage == StageType.Part1) Stage = StageType.Between;
    }

    /// The between card's Start part 2: its clock starts now.
    public void StartPart2()
    {
        if (Stage != StageType.Between) return;
        Stage = StageType.Part2;
        StartClock();
    }

    /// End assessment, or part 2's clock at 0:00: ended once.
    public async Task EndAssessment()
    {
        if (Stage != StageType.Part2 || IsHandingIn) return;
        IsHandingIn = true;
        StopClock();
        var saved = await EndPart2();
        IsHandingIn = false;
        if (saved) Stage = StageType.Ended;
    }

    /// The run is left or the app quits: no clock acts on it any more.
    public void Stop()
    {
        StopClock();
        Stage = StageType.Ended;
    }

    private void StartClock()
    {
        StopClock();
        partStartedAt = Clock.Now;
        var deadline = partStartedAt + Minutes(Part) * 60;
        var part = Part;
        var cancel = new CancellationTokenSource();
        timerCancel = cancel;
        Timer = Wait(deadline, part, cancel);
    }

    private async Task Wait(double deadline, int part, CancellationTokenSource cancel)
    {
        try { await Clock.Sleep(deadline, cancel.Token); } catch (OperationCanceledException) { return; }
        if (cancel.IsCancellationRequested) return;
        // The hand-in runs in this task: it is no longer the clock to stop, so nothing it awaits is cancelled.
        timerCancel = null;
        Timer = null;
        if (part == 1) await SubmitPart1(); else await EndAssessment();
    }

    private void StopClock()
    {
        timerCancel?.Cancel();
        timerCancel = null;
        Timer = null;
    }
}

#if !OG_PURE
/// A part's time left, as the Codebase Interview shows its own: "38:12 left", grey, in the warning colour under five minutes, with no blinking.
public sealed partial class AssessmentCountdown : UserControl
{
    private readonly AssessmentRun run;
    private readonly TextBlock text = Ui.Text("", 11.5, Palette.Label3);
    private readonly DispatcherTimer tick = new() { Interval = TimeSpan.FromSeconds(1) };

    public AssessmentCountdown(AssessmentRun run)
    {
        this.run = run;
        Font.Mono(text, 11.5);
        text.VerticalAlignment = VerticalAlignment.Center;
        text.Help(run.Part == 1 ? "Part 1 has 45 minutes" : "Part 2 has 60 minutes");
        Content = text;
        Show();
        tick.Tick += (_, _) => Show();
        Loaded += (_, _) => tick.Start();
        Unloaded += (_, _) => tick.Stop();
    }

    private void Show()
    {
        var left = run.Remaining;
        text.Text = Format.Clock(left) + " left";
        text.Foreground = left < 5 * 60 ? Palette.Warning : Palette.Label3;
    }
}

/// Between the parts, where the editor was: part 1 is handed in, with no result (the real round shows none), and part 2 starts when the
/// person is ready. With part 2's session made, the card is its plan: the steps, what opens each, the hints-only assistant
/// (`CodebaseKickoffView`, whose button isn't the default action: a Return typed as part 1's clock ends mustn't start part 2's).
public sealed partial class AssessmentBetweenCard : UserControl
{
    public const string TitleText = "Part 1 handed in.";
    public const string NextText = "Part 2: App task · 60 minutes · Hints-only assistant";

    public AssessmentBetweenCard(Action start, CodebaseSession? part2 = null)
    {
        if (part2 is not null)
        {
            var plan = CodebaseKickoffPlan.Make(part2.Question, CodebaseFormat.Assessment, CodebaseKickoffPlan.Setting.Assessment, (int)AssessmentRun.Minutes(2));
            Content = new CodebaseKickoffView(plan, start, returnStarts: false, lead: TitleText);
            IsTabStop = false;
            return;
        }
        var glyph = Ui.Image("checkmark.circle", 28, Palette.Label3);
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        var title = Ui.Text(TitleText, 19, Palette.Label, Microsoft.UI.Text.FontWeights.Bold);
        Font.Display(title, 19, Microsoft.UI.Text.FontWeights.Bold);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        var next = Ui.Text(NextText, 13, Palette.Label2);
        next.HorizontalAlignment = HorizontalAlignment.Center;
        var button = new OpenGrindButton(OpenGrindButton.Words("Start part 2", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 6, 0, 0) };
        button.Click += (_, _) => start();
        var column = Ui.Column(14, glyph, title, next, button);
        column.HorizontalAlignment = HorizontalAlignment.Center;
        column.VerticalAlignment = VerticalAlignment.Center;
        column.Padding = new Thickness(32);
        Content = new Grid { Background = Palette.Panel, Children = { column } };
    }
}

/// The top row's right in a run: the part's time left, then Submit part 1 (asked once) or End assessment.
public sealed partial class AssessmentRunControls : UserControl
{
    public const string HandInQuestion = "Hand in part 1? You can't come back to it.";

    public AssessmentRunControls(AssessmentRun run, PracticeModel model, AppModel app)
    {
        var row = Ui.Row(14);
        if (run.Stage is AssessmentRun.StageType.Part1 or AssessmentRun.StageType.Part2) row.Children.Add(new AssessmentCountdown(run));
        if (run.Stage is AssessmentRun.StageType.Part1 or AssessmentRun.StageType.Part2)
        {
            var part1 = run.Stage == AssessmentRun.StageType.Part1;
            var glyph = Ui.Image(part1 ? "paperplane" : "flag.checkered", 11.5, Palette.OnAccent);
            glyph.VerticalAlignment = VerticalAlignment.Center;
            var label = Ui.Row(7, glyph, OpenGrindButton.Words(part1 ? "Submit part 1" : "End assessment", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
                new KeyHint(KeyHint.Windows("⌘."), KeyHint.StyleKind.OnAccent));
            var button = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
            {
                IsEnabled = !run.IsHandingIn && !model.IsFlagSheetOpen && !app.HoldsRoomActions && !model.IsRunningCode,
            };
            button.Click += async (_, _) =>
            {
                if (part1) run.IsConfirmingHandIn = true; else await run.EndAssessment();
            };
            button.Help(part1 ? "Hand in part 1: every test is judged, and part 2 comes next (Ctrl+.)" : "Hand in part 2 and end the assessment (Ctrl+.)");
            TopRow.Register(button);
            row.Children.Add(button);
        }
        Content = row;
    }

    /// Submit part 1's question, in the system's dialog: Hand in part 1, or Keep working. `shown` gets the dialog, so a hand-in by the clock
    /// can close it.
    public static async Task AskToHandIn(AssessmentRun run, XamlRoot root, Action<ContentDialog?> shown)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = root, Title = HandInQuestion, PrimaryButtonText = "Hand in part 1", CloseButtonText = "Keep working",
            DefaultButton = ContentDialogButton.Close, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        shown(dialog);
        ContentDialogResult answer;
        try { answer = await dialog.ShowAsync(); } catch { answer = ContentDialogResult.None; }
        shown(null);
        if (answer == ContentDialogResult.Primary) await run.SubmitPart1(); else run.IsConfirmingHandIn = false;
    }
}
#endif
