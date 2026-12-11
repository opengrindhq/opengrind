using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// An online assessment as it goes: part 1's clock, the card between the parts, part 2's clock, the end
/// (Assessment UI controls expand in Task 4).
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
