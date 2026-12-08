using OpenGrind.Core;

namespace OpenGrind.Session;

/// How far a Build attempt has got, as rules: which stages are open, what a Run covers, when the next stage opens and whether the
/// attempt counts as solved. Plain values, so every rule is tested without a room.
public sealed record BuildProgress
{
    public BuildFormat Format { get; }
    public BuildBlueprint Blueprint { get; }
    /// The hidden tests aren't on this computer, so a Run only has the examples: a stage still opens, but the attempt can't count.
    public bool TestsMissing { get; }
    /// Implementation: the stage open now. Machine coding: the live change's stage, once it is open. Classic: null.
    public string? Stage { get; private set; }
    public List<string> Skipped { get; private set; }
    public List<string> Passed { get; private set; }
    /// The newest run that covered every main stage, counting main-stage tests only.
    public PracticeRunTally? LatestFullRun { get; private set; }

    public BuildProgress(BuildBlueprint blueprint, BuildFormat format, bool testsMissing = false, string? stage = null, List<string>? skipped = null)
    {
        Format = format;
        Blueprint = blueprint;
        TestsMissing = testsMissing;
        var known = blueprint.Stages.Select(s => s.Id).ToHashSet();
        Skipped = (skipped ?? []).Where(known.Contains).ToList();
        var resumed = stage is not null && known.Contains(stage) ? stage : null;
        Stage = format switch
        {
            BuildFormat.Classic => null,
            BuildFormat.MachineCoding => resumed is not null && resumed == blueprint.LiveChange?.Stage ? resumed : null,
            _ => resumed ?? blueprint.Stages.FirstOrDefault()?.Id,
        };
        // A resumed draft: what came before the stage it was on was passed, unless it was skipped.
        var current = Stage;
        var reachedBefore = format == BuildFormat.Implementation
            ? blueprint.Stages.TakeWhile(s => s.Id != current).Select(s => s.Id).ToList()
            : [];
        Passed = reachedBefore.Where(id => !Skipped.Contains(id)).ToList();
    }

    /// The stage a Run goes up to and including (`ProblemDossier.ForBuildStage`). Null means every main stage.
    public string? Scope => Format == BuildFormat.Classic ? null : Stage;

    /// The stages a person has reached, in order: what the spec may show.
    public List<BuildStage> Reached
    {
        get
        {
            switch (Format)
            {
                case BuildFormat.Classic:
                    return [];
                case BuildFormat.MachineCoding:
                    return [.. Blueprint.MainStages, .. Blueprint.Stages.Where(s => s.Id == Stage)];
                default:
                    if (Stage is null) return [];
                    var last = Blueprint.Stages.FindIndex(s => s.Id == Stage);
                    return last < 0 ? [] : Blueprint.Stages.Take(last + 1).ToList();
            }
        }
    }

    public BuildStage? CurrentStage => Stage is { } id ? Blueprint.Stages.FirstOrDefault(s => s.Id == id) : null;

    /// 0-based; among all stages, in the order they come.
    public int? CurrentIndex => Stage is { } id && Blueprint.Stages.FindIndex(s => s.Id == id) is var index and >= 0 ? index : null;

    private BuildStage? NextStage =>
        Format == BuildFormat.Implementation && CurrentIndex is { } index && index + 1 < Blueprint.Stages.Count ? Blueprint.Stages[index + 1] : null;

    /// Whether Skip can open anything.
    public bool CanSkip => NextStage is not null;

    public bool IsLiveChangeOpen => Format == BuildFormat.MachineCoding && Stage is not null;

    /// Implementation is on a twist stage, or machine coding on its live change: the main work is behind them.
    public bool IsOnTwist => Stage is { } id && Blueprint.Twists.Any(t => t.Stage == id);

    /// Whether there is something still to open, so a passing run shouldn't end the attempt.
    public bool HasMoreToOpen => Format switch
    {
        BuildFormat.Classic => false,
        BuildFormat.Implementation => NextStage is not null,
        _ => Blueprint.LiveChange is not null && !IsLiveChangeOpen,
    };

    /// A run that covers every main stage.
    public bool IsFullRun
    {
        get
        {
            if (Format == BuildFormat.Classic) return false;
            if (Scope is not { } scope) return true;
            var main = Blueprint.MainStages.Select(s => s.Id).ToList();
            if (main.Count == 0) return false;
            var lastMain = Blueprint.Stages.FindIndex(s => s.Id == main[^1]);
            var index = Blueprint.Stages.FindIndex(s => s.Id == scope);
            if (lastMain < 0 || index < 0) return false;
            return index >= lastMain;
        }
    }

    /// Every test of every main stage passed in one run, nothing skipped, nothing missing, and tests judge this format.
    public bool CountsAsSolved => Format.TestsJudge && Skipped.Count == 0 && !TestsMissing && LatestFullRun?.PassedEveryTest == true;

    /// What goes in `PracticeOutcome.LastRun`: null keeps the attempt at "attempted", and `StagesPassed` says how far it got.
    public PracticeRunTally? TallyForHistory => Format.TestsJudge && Skipped.Count == 0 && !TestsMissing ? LatestFullRun : null;

    public abstract record Change
    {
        public sealed record None : Change;
        /// `Next` is the stage just opened.
        public sealed record Opened(string Next) : Change;
        public sealed record LiveChangeOpened(string Stage) : Change;
    }

    /// Takes in a finished run, made on `dossier` (the narrowed one), at `at` seconds into the attempt.
    public Change Record(RunResult result, ProblemDossier dossier, double at)
    {
        if (!Format.TestsJudge) return new Change.None();
        // A run stopped early (a timeout, a crash) has no word on the tests it didn't reach: they are `notRun`, which the stage tally
        // counts as not passed, so only a stage whose own tests all ran and passed is credited. A run that never reached the tests
        // credits nothing.
        var complete = dossier.Tests.Count > 0 && result.TestedCases.Count == dossier.Tests.Count;
        var tallies = result.StageTallies(dossier);
        var green = complete ? tallies.Where(t => t.Total > 0 && t.Passed == t.Total).Select(t => t.Stage).ToList() : [];
        var passed = Passed.ToList();
        foreach (var id in Blueprint.Stages.Select(s => s.Id)) if (green.Contains(id) && !passed.Contains(id)) passed.Add(id);
        Passed = passed;
        if (IsFullRun && MainTally(result, dossier, at) is { } tally) LatestFullRun = tally;
        // The gate: every test of the current and earlier stages, in this one run. A stage skipped on purpose doesn't hold the next shut.
        var inScope = tallies.Select(t => t.Stage).ToHashSet();
        inScope.ExceptWith(Skipped);
        var gate = complete && inScope.IsSubsetOf(green);
        if (!gate) return new Change.None();
        switch (Format)
        {
            case BuildFormat.Classic:
                return new Change.None();
            case BuildFormat.Implementation:
                if (NextStage is not { } next) return new Change.None();
                Stage = next.Id;
                return new Change.Opened(next.Id);
            default:
                if (IsLiveChangeOpen || Blueprint.LiveChange?.Stage is not { } live) return new Change.None();
                Stage = live;
                return new Change.LiveChangeOpened(live);
        }
    }

    /// Stuck: opens the next stage, and the attempt can no longer count as solved.
    public void Skip()
    {
        if (Stage is not { } stage || NextStage is not { } next) return;
        if (!Skipped.Contains(stage)) Skipped = [.. Skipped, stage];
        Stage = next.Id;
    }

    /// The run as far as the verdict goes: a twist or live change that fails, throws or times out neither lowers nor raises it. Null
    /// keeps the earlier verdict: the run had a twist or live change in it and reached none of the main tests, as when the stage just
    /// opened asks for a method the candidate hasn't added yet and the whole project fails to build.
    private PracticeRunTally? MainTally(RunResult result, ProblemDossier dossier, double at)
    {
        var main = Blueprint.MainStages.Select(s => s.Id).ToHashSet();
        var stageOfTest = new Dictionary<string, string>();
        foreach (var test in dossier.Tests) if (test.Stage is { } s) stageOfTest.TryAdd(test.Id, s);
        bool IsMain(string id) => !stageOfTest.TryGetValue(id, out var s) || main.Contains(s);
        var trimmed = result with { Cases = result.TestedCases.Where(c => IsMain(c.TestID)).ToList() };
        var hasOutsideTests = dossier.Tests.Any(t => !IsMain(t.Id));
        if (trimmed.Cases.Count == 0 && hasOutsideTests && LatestFullRun is not null) return null;
        // Every main test ran and passed: whatever stopped the run (or failed in it) was outside them.
        var mainTests = dossier.Tests.Count(t => IsMain(t.Id));
        if (hasOutsideTests && trimmed.Status != RunResult.StatusType.Passed && trimmed.Cases.Count > 0 && trimmed.Cases.Count == mainTests
            && trimmed.Cases.All(c => c.Passed))
        {
            trimmed = trimmed with { Status = RunResult.StatusType.Passed };
        }
        return new PracticeRunTally(trimmed, at);
    }
}
