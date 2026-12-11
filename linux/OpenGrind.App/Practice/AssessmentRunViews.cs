using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// An online assessment as it goes: part 1's clock, the card between the parts, part 2's clock, the end. Each part is handed in once,
/// whoever asks first, the button or the clock at 0:00.
public sealed class AssessmentRun : Observable
{
    public enum StageType { Part1, Between, Part2, Ended }

    public Guid Id { get; }
    public CodeLanguage Language { get; }
    private StageType stage = StageType.Part1;
    public StageType Stage { get => stage; private set => Set(ref stage, value); }
    private bool isHandingIn;
    public bool IsHandingIn { get => isHandingIn; private set => Set(ref isHandingIn, value); }
    private bool isConfirmingHandIn;
    public bool IsConfirmingHandIn { get => isConfirmingHandIn; set => Set(ref isConfirmingHandIn, value); }
    public CodebaseSession? Part2 { get; set; }
    public Func<Task<bool>> HandInPart1 { get; set; } = () => Task.FromResult(true);
    public Func<Task<bool>> EndPart2 { get; set; } = () => Task.FromResult(true);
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

    public int Part => Stage == StageType.Part1 ? 1 : 2;
    public static double Minutes(int part) => part == 1 ? AssessmentRunPick.CodingMinutes : AssessmentRunPick.AppMinutes;
    public AssessmentRunMark Mark(int part) => new(Id, part, Minutes(part));

    public double Remaining => Stage switch
    {
        StageType.Part1 or StageType.Part2 => Math.Max(0, Minutes(Part) * 60 - (Clock.Now - partStartedAt)),
        StageType.Between => Minutes(2) * 60,
        _ => 0,
    };

    public void Begin()
    {
        if (Stage != StageType.Part1) return;
        StartClock();
    }

    public async Task SubmitPart1()
    {
        if (Stage != StageType.Part1 || IsHandingIn) return;
        IsHandingIn = true;
        IsConfirmingHandIn = false;
        StopClock();
        var saved = await HandInPart1();
        IsHandingIn = false;
        if (saved && Stage == StageType.Part1) Stage = StageType.Between;
    }

    public void StartPart2()
    {
        if (Stage != StageType.Between) return;
        Stage = StageType.Part2;
        StartClock();
    }

    public async Task EndAssessment()
    {
        if (Stage != StageType.Part2 || IsHandingIn) return;
        IsHandingIn = true;
        StopClock();
        var saved = await EndPart2();
        IsHandingIn = false;
        if (saved) Stage = StageType.Ended;
    }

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
        timerCancel = null;
        Timer = null;
        if (part == 1) await SubmitPart1(); else await EndAssessment();
    }

    private void StopClock()
    {
        timerCancel?.Cancel();
        timerCancel?.Dispose();
        timerCancel = null;
        Timer = null;
    }
}

/// A part's time left, as the Codebase Interview shows its own: "38:12 left", grey, in the warning colour under five minutes, with no blinking.
public sealed class AssessmentCountdown : UserControl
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
        Focusable = false;
        Show();
        tick.Tick += (_, _) => Show();
        AttachedToVisualTree += (_, _) => tick.Start();
        DetachedFromVisualTree += (_, _) => tick.Stop();
    }

    private void Show()
    {
        var left = run.Remaining;
        text.Text = Format.Clock(left) + " left";
        text.Foreground = left < 5 * 60 ? Palette.Warning : Palette.Label3;
    }
}

/// Between the parts, where the editor was: part 1 is handed in, with no result (the real round shows none), and part 2 starts when the
/// person is ready.
public sealed class AssessmentBetweenCard : UserControl
{
    public const string TitleText = "Part 1 handed in.";
    public const string NextText = "Part 2: App task · 60 minutes · Hints-only assistant";

    public AssessmentBetweenCard(Action start, CodebaseSession? part2 = null)
    {
        Focusable = false;
        if (part2 is not null)
        {
            var plan = CodebaseKickoffPlan.Make(part2.Question, CodebaseFormat.Assessment, CodebaseKickoffPlan.Setting.Assessment, (int)AssessmentRun.Minutes(2));
            Content = new CodebaseKickoffView(plan, start, returnStarts: false, lead: TitleText);
            return;
        }
        var glyph = Ui.Image("checkmark.circle", 28, Palette.Label3);
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        var title = Ui.Text(TitleText, 19, Palette.Label, FontWeight.Bold);
        Font.Display(title, 19, FontWeight.Bold);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        var next = Ui.Text(NextText, 13, Palette.Label2);
        next.HorizontalAlignment = HorizontalAlignment.Center;
        var button = new OpenGrindButton(OpenGrindButton.Words("Start part 2", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 6, 0, 0),
        };
        button.Click += (_, _) => start();
        var column = Ui.Column(14, glyph, title, next, button);
        column.HorizontalAlignment = HorizontalAlignment.Center;
        column.VerticalAlignment = VerticalAlignment.Center;
        Content = new Grid { Background = Palette.Panel, Children = { new Border { Padding = new Thickness(32), Child = column } } };
    }
}

/// The top row's right in a run: the part's time left, then Submit part 1 (asked once) or End assessment.
public sealed class AssessmentRunControls : UserControl
{
    public const string HandInQuestion = "Hand in part 1? You can't come back to it.";

    public AssessmentRunControls(AssessmentRun run, PracticeModel model, AppModel app)
    {
        var row = Ui.Row(14);
        if (run.Stage is AssessmentRun.StageType.Part1 or AssessmentRun.StageType.Part2)
        {
            row.Children.Add(new AssessmentCountdown(run));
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
                try
                {
                    if (part1) run.IsConfirmingHandIn = true; else await run.EndAssessment();
                }
                catch (Exception ex) { Log.Error($"Assessment button failed: {ex.Message}"); }
            };
            button.Help(part1 ? "Hand in part 1: every test is judged, and part 2 comes next (Ctrl+.)" : "Hand in part 2 and end the assessment (Ctrl+.)");
            TopRow.Register(button);
            row.Children.Add(button);
        }
        Content = row;
        Focusable = false;
    }

    /// Submit part 1's question: Hand in part 1, or Keep working. `shown` receives the SheetDialog so a timeout can dismiss it.
    public static async Task AskToHandIn(AssessmentRun run, Panel host, Action<SheetDialog?> shown)
    {
        var confirmed = await AccountSheets.ConfirmDialog(host, HandInQuestion, "", "Hand in part 1", "Keep working", primaryIsDefault: false, shown: shown);
        if (confirmed) await run.SubmitPart1(); else run.IsConfirmingHandIn = false;
    }
}
