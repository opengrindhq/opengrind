using System.Text;

namespace OpenGrind.Core;

/// Live try, the host's part: after a lesson's code run that failed, the learner's own code is recorded on one
/// test it failed and sent to the page by the trace call, so `run yours` can step it; the models learn of it in one line beside
/// the last test run (`formats/cues.json` reading.record, `formats/sheet.json` yours). try's runs are in `InterviewEngine+Drawing.cs`.
public sealed partial class InterviewEngine
{
    /// How long the host holds a code run's news, and a try cue at its word, for a recording (reading.record, reading.notRun).
    /// A record takes 44 to 94 ms.
    internal const double RecordHold = 1.5;

    /// Where the trace and args calls go: the room's chain of calls to the page. Nil records nothing.
    public Task SetBoardPage(BoardPageCall? call) => Actor.Run(() => { BoardPage = call; });

    /// The session records runs: the record flag, a recorder and a page to send them to.
    internal bool RecordsRuns => CueRights.Records(Config) && Deps.RunRecorder is not null;

    // MARK: - The learner's run

    /// What one code run asks of the recorder (reading.record). Swift's `YoursPlan`; the method of that name is `YoursPlan`.
    internal abstract record YoursPlanType
    {
        private YoursPlanType() { }

        /// No run comes of it and nothing is said: every test passed, the code is in a language this Mac can't record, or no test
        /// it failed was seen.
        public sealed record Forget : YoursPlanType;

        /// No run comes of it, and the line says why (a key of sheet.json yours.reasons).
        public sealed record NoRun(string Test, string Why) : YoursPlanType;

        /// Record the code on these tests, at most `RecordMost`, in the order they are offered to the page.
        public sealed record Record(List<CaseResult> Failed) : YoursPlanType
        {
            public bool Equals(Record? other) => other is not null && Failed.SequenceEqual(other.Failed);
            public override int GetHashCode() => Failed.Count;
        }
    }

    /// How many failing tests one code run records, for a page that finds nothing to step on the shorter ones (reading.record).
    internal const int RecordMost = 3;

    /// reading.record's choice: of the tests that ran and failed by a wrong answer or an error, those the learner has seen fail
    /// (every failing example, and when no example fails, the one hidden test the room shows), up to three, those whose arguments
    /// are shortest as JSON first, the earlier in run order on a tie. When every failing test seen ran out of time or memory, none,
    /// ranOut.
    internal static YoursPlanType YoursPlan(RunResult result, bool recordable)
    {
        if (!recordable || !result.Status.RanTests || result.PassedEveryTest) return new YoursPlanType.Forget();
        var seen = result.Cases.Where(c => c.Visible && c.RanAndFailed).ToList();
        if (seen.Count == 0 && result.ShownFailure is { } shown) seen = [shown];
        var eligible = seen.Where(c => c.Status is CaseResult.OutcomeType.Wrong or CaseResult.OutcomeType.Error).ToList();
        if (eligible.Count == 0)
        {
            if (seen.FirstOrDefault(c => c.Status is CaseResult.OutcomeType.Timeout or CaseResult.OutcomeType.MemoryLimit) is { } ranOut)
                return new YoursPlanType.NoRun(ranOut.TestID, "ranOut");
            return new YoursPlanType.Forget();
        }
        static int length(CaseResult c) => new JSONValue.Array(c.Args).CompactText.EnumerateRunes().Count();
        var ordered = eligible.Select((c, offset) => (Case: c, Offset: offset))
            .OrderBy(x => length(x.Case)).ThenBy(x => x.Offset);
        return new YoursPlanType.Record(ordered.Take(RecordMost).Select(x => x.Case).ToList());
    }

    /// After a code run in a lesson that records: records the learner's run as reading.record says and returns once the run's
    /// news may be told to the models, the recording in or 1.5 seconds gone; the screen has the result already (`RunTests`). A recording that lands later is told when it lands. Every code run
    /// sends forget, before its trace or alone when no run of theirs comes of it; a try never does.
    internal async Task RecordYours(RunResult result, string code, CodeLanguage language, double at)
    {
        if (!RecordsRuns || BoardPage is not { } bare || Deps.RunRecorder is not { } recorder) return;
        // forget takes a run of theirs off the board, so its answer carries the page's report.
        BoardPageCall page = async op =>
        {
            var answer = await bare(op);
            if (op is BoardRequest.OpType.Forget && answer?.Report is { } report) await BoardReport(report);
            return answer;
        };
        YoursGeneration += 1;
        var generation = YoursGeneration;
        YoursLine = null;
        YoursHeld = null;
        YoursCode = null;
        var dossier = Config.Dossier;
        EngineTask task;
        var recordable = await recorder.CanRecord(language);
        switch (YoursPlan(result, recordable))
        {
            case YoursPlanType.NoRun noRun:
                task = OnYoursChain(async () => { await page(new BoardRequest.OpType.Forget()); });
                YoursLanded(generation, at, YoursWords.None(noRun.Test, noRun.Why), null);
                break;
            case YoursPlanType.Record recordPlan:
                YoursCode = code;
                var failed = recordPlan.Failed;
                task = OnYoursChain(async () =>
                {
                    Func<Task<bool>> current = async () => await Actor.Run(() => YoursGeneration == generation);
                    var (line, held) = await RecordYoursRuns(failed, code, language, dossier, recorder, page, current);
                    await Actor.Run(() => YoursLanded(generation, at, line, held));
                });
                break;
            default:
                // Forget: no run of theirs comes of it, and nothing is said.
                task = OnYoursChain(async () => { await page(new BoardRequest.OpType.Forget()); });
                break;
        }
        await Wait(task, Now + RecordHold, Deps.Clock);
        YoursToldGeneration = generation;
    }

    /// Puts page work about the learner's runs at the end of their one chain: it starts when the work before it has ended.
    internal EngineTask OnYoursChain(Func<Task> work)
    {
        var earlier = YoursChain;
        var task = Actor.Spawn(async () =>
        {
            if (earlier is not null) await earlier.Value;
            await work();
        });
        YoursChain = task;
        return task;
    }

    /// The learner's code recorded on the tests it failed, in one call, and sent to the page one by one until it holds one: the
    /// line to tell, and the run the page holds. Forget goes first, so the page lets go of every run of their earlier code and
    /// chooses the walk afresh for this code. The next test is sent only when the page refuses the one before as nothing to step
    /// (unbound-name), which a longer input can fix; any other end is final. No run comes of a refusal, an answer the compare
    /// mode accepts (the failure did not repeat), or a run the page refuses.
    internal static async Task<(string? Line, BoardHeld.HeldType? Held)> RecordYoursRuns(
        List<CaseResult> failed, string code, CodeLanguage language, ProblemDossier dossier, IRunRecorder recorder,
        BoardPageCall page, Func<Task<bool>>? isCurrent = null)
    {
        isCurrent ??= () => Task.FromResult(true);
        // A newer code run began while this waited its turn: its own forget follows, and nothing of this code is sent.
        if (!await isCurrent()) return (null, null);
        await page(new BoardRequest.OpType.Forget());
        if (failed.Count == 0) return (null, null);
        var first = failed[0];
        var requests = failed.Select(f => new RunRecordRequest(code, "yours", f.TestID, f.Args, stops: true, language: language)).ToList();
        var outcomes = await recorder.Record(requests, dossier);
        for (var index = 0; index < failed.Count; index++)
        {
            var test = failed[index];
            var outcome = index < outcomes.Count ? outcomes[index] : new RunRecordOutcome.Refused("ranOut", "the recorder gave no answer");
            switch (outcome)
            {
                case RunRecordOutcome.Refused refused:
                    return (YoursWords.None(test.TestID, YoursWords.Reasons.ContainsKey(refused.Code) ? refused.Code : "error"), null);
                case RunRecordOutcome.Recorded recorded:
                {
                    if (recorded.Actual is { } actual && await Accepted(actual, test, dossier, recorder))
                        return (YoursWords.None(test.TestID, "passed"), null);
                    var run = BoardRequest.RecordedRun("yours", test.TestID, Named(test.Args, dossier), test.Expected, recorded.Trace);
                    if (!await isCurrent()) return (null, null);
                    var answer = await page(new BoardRequest.OpType.Trace(run));
                    switch (answer?.Held)
                    {
                        case BoardHeld.Holds holds:
                            return (YoursWords.Held(holds.Run, recorded.Trace, test.Expected), holds.Run);
                        case BoardHeld.Refused { Code: "unbound-name" } when index + 1 < failed.Count:
                            continue;
                        case BoardHeld.Refused refusedHeld:
                        {
                            // Nothing to step on any test tried: the line names the first, the one the learner saw shortest.
                            var named = refusedHeld.Code == "unbound-name" ? first.TestID : test.TestID;
                            return (YoursWords.None(named, refusedHeld.Code == "unbound-name" ? "unstepped" : "unseen"), null);
                        }
                        default:
                            return (null, null);
                    }
                }
            }
        }
        return (null, null);
    }

    /// `RecordYoursRuns` for Python code, the language when none is given.
    internal static Task<(string? Line, BoardHeld.HeldType? Held)> RecordYoursRuns(
        List<CaseResult> failed, string code, ProblemDossier dossier, IRunRecorder recorder, BoardPageCall page,
        Func<Task<bool>>? isCurrent = null) =>
        RecordYoursRuns(failed, code, CodeLanguage.Python, dossier, recorder, page, isCurrent);

    /// Whether a recorded answer passes the test it failed: the same answer the code run gave was judged wrong already, so only
    /// another answer is asked of the comparator.
    internal static async Task<bool> Accepted(JSONValue actual, CaseResult failed, ProblemDossier dossier, IRunRecorder recorder)
    {
        if (failed.Status == CaseResult.OutcomeType.Wrong && failed.Actual == actual) return false;
        return await recorder.Accepts(actual, failed.Expected, failed.Args, dossier);
    }

    /// A test's arguments by parameter name, as the trace call carries them (`formats/board.schema.json` run args): a class
    /// question's are its calls and their inputs.
    internal static Dictionary<string, JSONValue> Named(List<JSONValue> args, ProblemDossier dossier)
    {
        if (dossier.Signature is not Signature.Function function)
            return args.Count == 2 ? new Dictionary<string, JSONValue> { ["calls"] = args[0], ["inputs"] = args[1] } : [];
        var named = new Dictionary<string, JSONValue>();
        foreach (var (param, arg) in function.Value.Params.Zip(args)) named.TryAdd(param.Name, arg);
        return named;
    }

    /// The learner's run landed: its line goes beside the last test run, to the voice while that code run is the last and to the
    /// thinker once. Dropped when a newer code run came first.
    internal void YoursLanded(int generation, double at, string? line, BoardHeld.HeldType? held)
    {
        if (Ended || generation != YoursGeneration) return;
        // Edited while it was recorded: the run is of code that is gone.
        if (YoursCode is { } ran && ran != Code)
        {
            ForgetYours("their code changed while it was recorded");
            return;
        }
        YoursHeld = held;
        if (line is null)
        {
            LogGuard("the learner's run: the board did not answer");
            return;
        }
        YoursLine = (generation, line);
        YoursForThinker.Add((at, line));
        LogGuard("the learner's run: " + line);
        Publish();
        // Landed after its code run's news: the thinker's turn for that run has gone without it, so it gets one of its own.
        if (generation == YoursToldGeneration) RequestThinker(ThinkerUpdate.Reason.BoardChanged, 0);
    }

    /// The line for the voice's state now: the learner's run of the last code run, while it is the last.
    internal string? YoursLineNow
    {
        get
        {
            if (YoursLine is not { } yours || yours.Generation != YoursGeneration) return null;
            return yours.Line;
        }
    }

    /// The lines about the learner's run the thinker has not had; marks them told.
    internal List<(double At, string Line)> YoursForThinkerLog()
    {
        var told = YoursForThinker;
        YoursForThinker = [];
        return told;
    }

    /// Waits until `task` ends or the clock reaches `deadline`, whichever comes first. The task goes on either way.
    internal static async Task Wait(EngineTask task, double until, IInterviewClock clock)
    {
        var once = new Once();
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var sleeperToken = new CancellationTokenSource();
        async Task sleeper()
        {
            try { await clock.Sleep(until, sleeperToken.Token); }
            catch (OperationCanceledException) { }
            if (once.First()) done.TrySetResult();
        }
        async Task finished()
        {
            await task.Value;
            try { sleeperToken.Cancel(); } catch (ObjectDisposedException) { }
            if (once.First()) done.TrySetResult();
        }
        _ = sleeper();
        _ = finished();
        await done.Task;
    }
}

/// True for the first caller only.
file sealed class Once
{
    private readonly Lock gate = new();
    private bool done;

    public bool First()
    {
        lock (gate)
        {
            if (done) return false;
            done = true;
            return true;
        }
    }
}

/// What became of a try cue's run (`formats/cues.json` reading.notRun).
internal abstract record TryRun
{
    private TryRun() { }

    /// Asked of the page, or being recorded.
    public sealed record Asking : TryRun;
    /// The page holds the run: the cue goes.
    public sealed record Ready : TryRun;
    /// No run: the cue is dropped with not-run, and this says why.
    public sealed record Failed(string Value) : TryRun;
    /// The page refused the cue when asked, "<code>: <hint>": told as the page's results are.
    public sealed record Refused(string Value) : TryRun;
}

/// The words of `formats/sheet.json` yours, and how a value is written in them (report.run's value, `formats/figure.json`
/// steps.words), from the bundled copy.
internal static class YoursWords
{
    private static readonly JSONValue sheet = LoadSheet();

    private static JSONValue LoadSheet()
    {
        try { return JSONValue.Parse(BoardFormats.Data("sheet")); }
        catch (Exception) { throw new InvalidOperationException("the bundled Formats/sheet.json can't be read"); }
    }

    private static string Word(string key) =>
        sheet["yours"]?[key]?.StringValue ?? throw new InvalidOperationException($"the bundled Formats/sheet.json has no yours.{key}");

    /// yours.reasons: why no run came, by the recorder's code or the host's own.
    internal static readonly Dictionary<string, string> Reasons = (sheet["yours"]?["reasons"]?.ObjectValue ?? [])
        .Where(pair => pair.Value.StringValue is not null).ToDictionary(pair => pair.Key, pair => pair.Value.StringValue!);

    /// report.run.longest: a value's words longer than this are cut to one less and end in an ellipsis.
    internal static readonly int Longest = (int)(sheet["report"]?["run"]?["longest"]?.IntValue ?? 40);

    internal static string Fill(string text, Dictionary<string, string> slots) =>
        slots.Aggregate(text, (current, slot) => current.Replace("{" + slot.Key + "}", slot.Value, StringComparison.Ordinal));

    /// none: no run of their code on that test, and why.
    internal static string None(string test, string why) =>
        Fill(Word("none"), new Dictionary<string, string> { ["test"] = test, ["why"] = Reasons.GetValueOrDefault(why) ?? Reasons.GetValueOrDefault("error") ?? why });

    /// ready or stopped, from the page's held answer and the run's trace: stopped when its last frame holds an error, ready when
    /// the trace has a result. Nil when it has neither.
    internal static string? Held(BoardHeld.HeldType held, JSONValue trace, JSONValue expected)
    {
        var session = sheet["session"];
        // A class's run steps a call the test makes each: no function is named.
        var by = held.Walk.Steps != "call" ? session?["byLoop"]?.StringValue ?? ""
            : held.Walk.Fn is { } fn ? (session?["byCall"]?.StringValue ?? "").Replace("{fn}", fn, StringComparison.Ordinal)
            : session?["byOperation"]?.StringValue ?? "";
        var slots = new Dictionary<string, string>
        {
            ["test"] = held.Test,
            ["steps"] = held.Steps.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["by"] = by,
            ["shows"] = string.Join(session?["join"]?["list"]?.StringValue ?? ", ", held.Shows),
            ["expected"] = Cut(Words(expected)),
        };
        if (trace["frames"]?.ArrayValue?.LastOrDefault()?["error"]?.StringValue is { } error)
        {
            slots["error"] = Cut(error);
            return Fill(Word("stopped"), slots);
        }
        if (trace["result"] is not { } result) return null;
        slots["value"] = Cut(Words(result));
        return Fill(Word("ready"), slots);
    }

    /// Words longer than report.run.longest, cut to one less with an ellipsis. Counted in code points.
    internal static string Cut(string text)
    {
        var scalars = text.EnumerateRunes().ToList();
        if (scalars.Count <= Longest) return text;
        var sb = new StringBuilder();
        foreach (var rune in scalars.Take(Longest - 1)) sb.Append(rune.ToString());
        return sb.Append('…').ToString();
    }

    /// A value as steps.words writes it: a number in its shortest form, a text in double quotes, a list in square brackets and
    /// a map in curly brackets, items joined by a comma and a space, an endless number as the infinity sign.
    internal static string Words(JSONValue value)
    {
        switch (value)
        {
            case JSONValue.Null: return "null";
            case JSONValue.Bool b: return b.Value ? "true" : "false";
            case JSONValue.Int i: return i.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            case JSONValue.Double d:
                if (double.IsInfinity(d.Value)) return d.Value > 0 ? "∞" : "-∞";
                if (d.Value == Math.Round(d.Value, MidpointRounding.ToEven) && Math.Abs(d.Value) < 1e15)
                    return ((long)d.Value).ToString(System.Globalization.CultureInfo.InvariantCulture);
                return SwiftDouble.Description(d.Value);
            case JSONValue.String s: return "\"" + s.Value + "\"";
            case JSONValue.Array items: return "[" + string.Join(", ", items.Value.Select(Words)) + "]";
            case JSONValue.Object o:
                var fields = o.Value;
                if (fields.Count == 1 && fields.TryGetValue("$", out var markValue) && markValue.StringValue is { } mark && (mark == "inf" || mark == "-inf"))
                    return mark == "inf" ? "∞" : "-∞";
                return "{" + string.Join(", ", fields.Keys.Order(StringComparer.Ordinal).Select(key => $"\"{key}\": {Words(fields[key])}")) + "}";
            default: throw new ArgumentOutOfRangeException(nameof(value));
        }
    }
}
