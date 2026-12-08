using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// One failing test as a quiet check or the fact sheet reports it: abbreviated, so a large hidden input can't swell the thinker's
/// state or the report's input.
public sealed record FailedCase
{
    [JsonRequired, JsonPropertyName("testID")] public string TestID { get; set; } = null!;
    [JsonRequired] public bool Visible { get; set; }
    /// A Build question's stage for this test.
    public string? Stage { get; set; }
    /// The arguments, abbreviated and joined.
    [JsonRequired] public string Input { get; set; } = null!;
    [JsonRequired] public string Expected { get; set; } = null!;
    /// What the code returned, else its error, else "nothing".
    [JsonRequired] public string Got { get; set; } = null!;
    /// How big the input is, by its type (`ValueShape.Measure`): the smallest failing input is the easiest to reason about. A
    /// quiet check saved before 13 Nov holds the input's size in bytes instead; sizes are only ever compared within one file.
    [JsonRequired] public int Size { get; set; }

    public FailedCase(string testID, bool visible, string? stage, string input, string expected, string got, int size)
    {
        TestID = testID; Visible = visible; Stage = stage; Input = input;
        Expected = expected; Got = got; Size = size;
    }

    [JsonConstructor] internal FailedCase() { }

    /// Rendered and sized by type (`CaseText`).
    internal static FailedCase From(CaseResult c, string? stage, CaseText text)
    {
        var r = text.Render(c);
        return new FailedCase(c.TestID, c.Visible, stage, r.Input, r.Expected, r.Got, r.Size);
    }
}

/// A run's result in brief: what passed, what failed and the smallest failing inputs. Built from a quiet check or from one of
/// the candidate's own runs, so the fact sheet reads both alike.
public sealed record RunBrief
{
    [JsonRequired] public RunResult.StatusType Status { get; set; }
    [JsonRequired] public int Passed { get; set; }
    [JsonRequired] public int Total { get; set; }
    [JsonRequired] public List<string> PassingIDs { get; set; } = [];
    [JsonRequired] public List<string> FailingIDs { get; set; } = [];
    /// Tests the runner skipped after a timeout or a kill: neither passing nor failing.
    [JsonRequired] public List<string> NotRunIDs { get; set; } = [];
    /// At most `MaxFailing`, smallest input first, ties in test order.
    [JsonRequired] public List<FailedCase> Failing { get; set; } = [];
    /// The compiler's output or a top-level error, cut to `MaxMessage` characters.
    public string? Message { get; set; }
    /// A Build round's tally by stage ("Stage 1 3/3, Stage 2 0/4").
    public string? Stages { get; set; }
    [JsonRequired] public double WallTimeMs { get; set; }
    /// Why a run that never reached the tests was refused before the language saw it (`RunResult.Rejected`).
    public RunResult.Rejection? Rejected { get; set; }

    internal const int MaxFailing = 10;
    internal const int MaxMessage = 1_500;

    /// - Parameter tests: the tests the run was given; null when its cases already cover them.
    public RunBrief(RunResult result, ProblemDossier dossier, List<TestCase>? tests = null)
    {
        result = tests is null ? result : result.Covering(tests);
        var stageOf = new Dictionary<string, string?>();
        foreach (var test in dossier.Tests) stageOf.TryAdd(test.Id, test.Stage);
        var text = new CaseText(dossier);
        Status = result.Status;
        var ran = result.Cases.Where(c => c.Status != CaseResult.OutcomeType.NotRun).ToList();
        NotRunIDs = result.Cases.Where(c => c.Status == CaseResult.OutcomeType.NotRun).Select(c => c.TestID).ToList();
        PassingIDs = ran.Where(c => c.Passed).Select(c => c.TestID).ToList();
        FailingIDs = ran.Where(c => !c.Passed).Select(c => c.TestID).ToList();
        Passed = PassingIDs.Count;
        Total = result.Cases.Count;
        Failing = ran.Select((c, index) => (c, index)).Where(x => !x.c.Passed)
            .Select(x => (x.index, failure: FailedCase.From(x.c, stageOf.GetValueOrDefault(x.c.TestID), text)))
            .OrderBy(x => x.failure.Size).ThenBy(x => x.index)
            .Take(MaxFailing).Select(x => x.failure).ToList();
        Message = result.Message?.Trim() is { Length: > 0 } trimmed ? Characters.Prefix(trimmed, MaxMessage) : null;
        Stages = dossier.IsBuildRound ? BuildSpec.TallyLine(result, dossier) : null;
        WallTimeMs = result.WallTimeMs;
        Rejected = result.Rejected;
        LoadError = IsLoadError(result) ? true : null;
    }

    [JsonConstructor] internal RunBrief() { }

    /// The code threw while loading, so every test failed with the same error: like a compile error, it says nothing about any
    /// one test. Null when it isn't one.
    public bool? LoadError { get; set; }

    internal static bool IsLoadError(RunResult r)
    {
        var ran = r.Cases.Where(c => c.Status != CaseResult.OutcomeType.NotRun).ToList();
        if (r.Status != RunResult.StatusType.RuntimeError || r.Message is null || ran.Count == 0 || ran.Any(c => c.Passed)) return false;
        return ran.Select(c => c.Error).Distinct().Count() == 1;
    }

    [JsonIgnore] public FailedCase? SmallestFailure => Failing.FirstOrDefault();

    /// The failing tests the candidate can't see in the room. `Failing` holds only the smallest few, so the rest are judged by
    /// the dossier's examples: a test it doesn't list as an example counts as hidden.
    public HashSet<string> HiddenFailingIDs(HashSet<string> examples)
    {
        var listed = new Dictionary<string, bool>();
        foreach (var f in Failing) listed.TryAdd(f.TestID, f.Visible);
        return FailingIDs.Where(id => !(listed.TryGetValue(id, out var visible) ? visible : examples.Contains(id))).ToHashSet();
    }

    [JsonIgnore] public bool PassedEveryTest => Status == RunResult.StatusType.Passed && Total > 0 && Passed == Total;

    /// The run tells something about individual tests: it compiled, loaded and the runner worked.
    [JsonIgnore]
    public bool SaysWhichTestsPass => Status switch
    {
        RunResult.StatusType.CompileError or RunResult.StatusType.Unavailable or RunResult.StatusType.InternalError => false,
        _ => LoadError != true && Total > 0,
    };

    /// A timeout or a memory kill: on a quiet check it may come from a busy machine, not the code.
    [JsonIgnore] public bool MayBeLoad => Status == RunResult.StatusType.Timeout || Status == RunResult.StatusType.MemoryLimit;

    /// Same status, the same tests failing and the same tests passing.
    public bool SameOutcome(RunBrief other) =>
        Status == other.Status && FailingIDs.ToHashSet().SetEquals(other.FailingIDs) && PassingIDs.ToHashSet().SetEquals(other.PassingIDs);

    /// The outcome at the grain that is worth waking the thinker for.
    public enum CoarseType { DoesNotRun, SomeFailing, AllPassing, Unknown }

    [JsonIgnore]
    public CoarseType Coarse
    {
        get
        {
            if (MayBeLoad) return CoarseType.Unknown;
            if (Status == RunResult.StatusType.CompileError || LoadError == true) return CoarseType.DoesNotRun;
            if (Status == RunResult.StatusType.Unavailable || Status == RunResult.StatusType.InternalError) return CoarseType.Unknown;
            return PassedEveryTest ? CoarseType.AllPassing : CoarseType.SomeFailing;
        }
    }

    /// "7 of 9 passed", "it did not compile", "every test passed (9 of 9)". What a run that never reached the tests is called
    /// follows the language (`RunWording`).
    public string Tally(CodeLanguage language)
    {
        switch (Status)
        {
            case RunResult.StatusType.CompileError: return new RunWording(language, Rejected).NotStarted;
            case RunResult.StatusType.Unavailable or RunResult.StatusType.InternalError: return "the runner failed";
            default:
                if (LoadError == true) return "it failed while loading, every test with the same error";
                if (PassedEveryTest) return $"every test passed ({Passed} of {Total}, hidden ones too)";
                var skipped = NotRunIDs.Count == 0 ? "" : $", {NotRunIDs.Count} not run";
                var how = MayBeLoad
                    ? (Status == RunResult.StatusType.Timeout ? " (it timed out" : " (it ran out of memory") + ", possibly because the Mac was busy)"
                    : "";
                return $"{Passed} of {Total} passed{skipped}{how}";
        }
    }
}

/// A quiet check: the app ran the candidate's code on every test without showing anything, after their code had
/// settled, or once at the end.
public sealed record QuietCheck
{
    /// Interview seconds when the code it ran was taken.
    [JsonRequired] public double At { get; set; }
    /// The check of the code as it stood at the end; null for one made during the interview.
    public bool? Final { get; set; }
    /// The final check is the candidate's own last run, which ran that same code: nothing ran again.
    public bool? FromTheirRun { get; set; }
    [JsonRequired] public CodeLanguage Language { get; set; }
    /// The Build stage it ran through; null outside staged Build rounds.
    public string? Stage { get; set; }
    [JsonRequired] public RunBrief Brief { get; set; } = null!;

    public QuietCheck(double at, CodeLanguage language, string? stage, RunBrief brief, bool? final = null, bool? fromTheirRun = null)
    {
        At = at; Final = final; FromTheirRun = fromTheirRun; Language = language; Stage = stage;
        Brief = brief;
    }

    [JsonConstructor] internal QuietCheck() { }

    [JsonIgnore] public bool IsFinal => Final == true;
}

public sealed partial record RunResult
{
    /// The runner, not the code, failed: such a run says nothing about the code.
    [JsonIgnore] public bool IsRunnerFailure => Status == StatusType.Unavailable || Status == StatusType.InternalError;

    /// The failing test whose input, expected and actual output the room shows after a run: the first failing example, else the
    /// first failing hidden test. Every other hidden test is shown only as a pass or fail tick.
    [JsonIgnore]
    public CaseResult? ShownFailure => Cases.FirstOrDefault(c => c.Visible && c.RanAndFailed) ?? Cases.FirstOrDefault(c => !c.Visible && c.RanAndFailed);
}
