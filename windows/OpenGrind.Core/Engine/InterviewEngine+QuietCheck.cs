using System.Diagnostics;

namespace OpenGrind.Core;

/// What a quiet check ran: the code, its language and the Build stage a run covers.
internal sealed record QuietKey
{
    public string Code { get; set; }
    public CodeLanguage Language { get; set; }
    public string? Stage { get; set; }

    public QuietKey(string code, CodeLanguage language, string? stage)
    {
        Code = code; Language = language; Stage = stage;
    }
}

/// Quiet checks. Once the candidate's code
/// has settled, the runner runs it on every test their own Run covers, hidden ones included, and
/// shows nothing. The result goes to the thinker as a fact and to the report's fact sheet. It never
/// touches what their own runs feed: `latestRun`, `testRuns`, `workRevision`, the phase guards,
/// Build's stages, the talker's state or the snapshot.
public sealed partial class InterviewEngine
{
    /// Interviews in coding, SQL and staged Build rounds, with a runner. A classic Build round is
    /// left out: its tests cover requirements the candidate hasn't been given.
    internal bool QuietChecksCanRun =>
        Settings.QuietChecks.Enabled && !Teaching && !Config.Dossier.IsDesign && !Config.Dossier.IsTalk && Deps.CodeRunner is not null
            && (Config.Dossier.BuildRound is { } round ? round.Staged : true);

    internal QuietKey CurrentQuietKey => new(Code, Language, BuildStage);

    /// The code is theirs to check: not empty, not the starter, and with a line of their own (`OwnCode`).
    internal bool WorthChecking(string text)
    {
        if (text.Trimmed.Length == 0 || text == StarterCode) return false;
        return OwnCode.Count(text, starter: StarterCode) > 0;
    }

    /// The code changed: a check is due once it has stayed the same for `settleAfter`.
    internal void ScheduleQuietCheck()
    {
        if (!QuietChecksCanRun || !Started || Ended) return;
        var due = Elapsed + Settings.QuietChecks.SettleAfter;
        QuietDue = due;
        ScheduleWakeAtElapsed(due);
    }

    /// Stops the quiet run in flight; whatever it returns is dropped.
    internal void CancelQuietCheck(string why)
    {
        if (QuietTask is not { } task) return;
        task.Cancel();
        QuietGeneration += 1;
        LogGuard($"cancelled a quiet check: {why}");
    }

    /// From `evaluate()`, so never while paused or after the end.
    internal void CheckQuietCheck()
    {
        if (QuietDue is not { } due || QuietTask is not null || OwnRunsInFlight != 0 || !(Elapsed >= due)) return;
        var settle = Settings.QuietChecks.SettleAfter;
        if (LastTypedAt is { } typed && Elapsed - typed < settle)
        {
            QuietDue = typed + settle;
            ScheduleWakeAtElapsed(typed + settle);
            return;
        }
        QuietDue = null;
        var key = CurrentQuietKey;
        if (!QuietChecksCanRun || !ProblemRevealed || !WorthChecking(key.Code) || key == LastQuietKey || key == LastOwnRunKey
            || Deps.CodeRunner is not { } runner)
            return;
        QuietGeneration += 1;
        var generation = QuietGeneration;
        var at = Elapsed;
        var dossier = RunDossier(through: key.Stage);
        var build = Config.Dossier.IsBuildRound;
        var signature = Config.Dossier.Signature;
        var clock = Stopwatch.GetTimestamp();
        QuietTask = Actor.Spawn(async ct =>
        {
            var result = await Execute(runner, key.Code, key.Language, dossier, build: build, signature: signature, cancellationToken: ct);
            QuietFinished(generation, key: key, at: at, result: result, dossier: dossier, took: Stopwatch.GetElapsedTime(clock));
        });
    }

    internal void QuietFinished(int generation, QuietKey key, double at, RunResult result, ProblemDossier dossier, TimeSpan took)
    {
        QuietTask = null;
        var ms = (int)Math.Round(took.TotalMilliseconds, MidpointRounding.AwayFromZero);
        if (generation != QuietGeneration || Ended)
        {
            LogGuard($"dropped a quiet check that was cancelled (it returned after {ms} ms)");
            return;
        }
        if (key != CurrentQuietKey)
        {
            LogGuard($"dropped a quiet check: the code changed while it ran ({ms} ms)");
            return;
        }
        if (result.IsRunnerFailure)
        {
            // Not a fact about the code; logged only, as `notice()` would reach the room.
            LogGuard($"dropped a quiet check: the runner failed ({result.Message ?? RawEnum.Of(result.Status)})");
            return;
        }
        var check = new QuietCheck(at, key.Language, key.Stage, new RunBrief(result, dossier, dossier.Tests));
        QuietChecks.Add(check);
        LastQuietKey = key;
        Log(new SessionEvent.KindType.QuietCheck(check));
        WakeThinker(check);
    }

    /// A result the thinker hasn't seen wakes it only when it changes the picture at a coarse
    /// grain (it now runs, now fails, now passes every test, or a test that passed fails), on code
    /// it has already been sent; otherwise the next run carries it. Never while paused, and
    /// never for a timeout, which may be the Mac and not the code. `ThinkerCadence` keeps it
    /// `minTurnInterval` after the previous run.
    internal void WakeThinker(QuietCheck check)
    {
        if (!Settings.ThinkerSchedule.Enabled || PausedAt is not null || ThinkerCodeSent != Code) return;
        var brief = check.Brief;
        if (brief.Coarse == RunBrief.CoarseType.Unknown) return;
        if (ThinkerToldBrief is { } told && told.Coarse != RunBrief.CoarseType.Unknown)
        {
            var regression = brief.FailingIDs.Any(told.PassingIDs.Contains);
            if (!(brief.Coarse != told.Coarse || regression)) return;
        }
        RequestThinker(ThinkerUpdate.Reason.QuietCheck, delay: 0);
    }

    /// The quiet check the thinker is shown on this run: the latest, when no run of theirs is newer
    /// and it is in the language they use now.
    internal QuietCheckNote? QuietCheckForThinker()
    {
        if (QuietChecks.LastOrDefault() is not { } last || last.Language != Language
            || !(last.At > (TestRuns.LastOrDefault()?.At ?? double.NegativeInfinity)))
            return null;
        return new QuietCheckNote(
            check: last, ofCurrentCode: LastQuietKey == CurrentQuietKey,
            examples: Config.Dossier.Tests.Where(t => t.Visible).Select(t => t.Id).ToHashSet());
    }

    /// The check of the code as it stood at the end, for the report's fact sheet. Allowed after
    /// `end()`. `finalCode` is the editor's text at the end (the engine may have ended before
    /// the last edit reached it). Nothing runs again when the latest check or the candidate's own
    /// latest run already ran that code. A run that hasn't returned within `finalTimeout` of real
    /// time is abandoned and nothing is recorded; cancelling the calling task does the same.
    ///
    /// `cancellationToken` is Swift's cancelling of the calling task.
    ///
    /// - Returns: every check, the final one last; nil when this interview has no quiet checks.
    public Task<List<QuietCheck>?> FinalQuietCheck(string? code, CancellationToken cancellationToken = default) =>
        Actor.Run<List<QuietCheck>?>(async () =>
    {
        // Swift returns its array, a copy.
        List<QuietCheck> Checks() => [.. QuietChecks];
        var finalCode = code;
        if (!QuietChecksCanRun || !Started || Deps.CodeRunner is not { } runner) return null;
        if (QuietChecks.LastOrDefault()?.IsFinal == true) return Checks();
        var key = new QuietKey(finalCode ?? Code, Language, BuildStage);
        var at = EndedAt ?? Elapsed;
        if (!WorthChecking(key.Code)) return Checks();
        var dossier = RunDossier(through: key.Stage);
        if (key == LastOwnRunKey && LastOwnRunResult is { } run)
        {
            Record(new QuietCheck(at, key.Language, key.Stage, new RunBrief(run, dossier, dossier.Tests), final: true, fromTheirRun: true));
            return Checks();
        }
        if (key == LastQuietKey && QuietChecks.LastOrDefault() is { } last)
        {
            Record(new QuietCheck(at, key.Language, key.Stage, last.Brief, final: true));
            return Checks();
        }
        var build = Config.Dossier.IsBuildRound;
        var signature = Config.Dossier.Signature;
        // Swift's `work.cancel()` is this token's cancelling.
        var workCancel = new CancellationTokenSource();
        var work = Task.Run(() => Execute(runner, key.Code, key.Language, dossier, build: build, signature: signature, cancellationToken: workCancel.Token));
        var limit = Settings.QuietChecks.FinalTimeout;
        var answer = new FirstAnswer<RunResult>();
        _ = Task.Run(async () => answer.Give(await work));
        using var timerCancel = new CancellationTokenSource();
        _ = Task.Run(async () =>
        {
            try { await Task.Delay(TimeSpan.FromSeconds(limit), timerCancel.Token); } catch (OperationCanceledException) { }
            answer.Give(null);
        });
        var waiter = new TaskCompletionSource<RunResult?>(TaskCreationOptions.RunContinuationsAsynchronously);
        RunResult? result;
        using (cancellationToken.Register(() => answer.Give(null)))
        {
            answer.Wait(waiter);
            result = await waiter.Task;
        }
        timerCancel.Cancel();
        if (result is null)
        {
            workCancel.Cancel();
            LogGuard($"gave up the final quiet check: no result within {(int)limit} s, or the session stopped waiting");
            return Checks();
        }
        if (result.IsRunnerFailure)
        {
            LogGuard($"dropped the final quiet check: the runner failed ({result.Message ?? RawEnum.Of(result.Status)})");
            return Checks();
        }
        Record(new QuietCheck(at, key.Language, key.Stage, new RunBrief(result, dossier, dossier.Tests), final: true));
        return Checks();
    });

    private void Record(QuietCheck check)
    {
        QuietChecks.Add(check);
        Log(new SessionEvent.KindType.QuietCheck(check));
    }
}

/// The first of several answers, given once to whoever waits; later ones are ignored.
internal sealed class FirstAnswer<TValue> where TValue : class
{
    private readonly Lock gate = new();
    private bool given;
    private TValue? value;
    private TaskCompletionSource<TValue?>? waiter;

    public void Wait(TaskCompletionSource<TValue?> continuation)
    {
        bool ready;
        TValue? readyValue;
        lock (gate)
        {
            ready = given;
            readyValue = value;
            if (!given) waiter = continuation;
        }
        if (ready) continuation.TrySetResult(readyValue);
    }

    public void Give(TValue? value)
    {
        TaskCompletionSource<TValue?>? toResume;
        lock (gate)
        {
            if (given) return;
            given = true;
            this.value = value;
            toResume = waiter;
            waiter = null;
        }
        toResume?.TrySetResult(value);
    }
}
