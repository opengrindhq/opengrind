using System.Text.Json;
using System.Text.Json.Nodes;

namespace OpenGrind.Core.Tests;

/// What a report shows first: the changed files and their diffs, the assistant's pasted lines among them, and a
/// Codebase attempt's timeline, all from what the session saved. The fixtures are made up here, never a real session.
public class ReportPicturesTests
{
    // MARK: Diff

    [Fact]
    public void ADiffKeepsTheCommonLinesAndReplacesTheRest()
    {
        var lines = LineDiff.Lines("a\nb\nc\nd\n", "a\nB\nc\nd\ne");
        Assert.Equal(
            [LineDiff.KindType.Same, LineDiff.KindType.Removed, LineDiff.KindType.Added, LineDiff.KindType.Same, LineDiff.KindType.Same, LineDiff.KindType.Added],
            lines.Select(l => l.Kind));
        Assert.True(lines[1].Text == "b" && lines[1].Old == 2 && lines[1].New is null);
        Assert.True(lines[2].Text == "B" && lines[2].New == 2);
        Assert.Equal(5, lines.Last().New);
    }

    [Fact]
    public void ALastNewlineOrCarriageReturnsChangeNothing()
    {
        Assert.All(LineDiff.Lines("x\r\ny", "x\ny\n\n"), l => Assert.Equal(LineDiff.KindType.Same, l.Kind));
    }

    [Fact]
    public void AFileAddedOrRemovedIsAllOneKind()
    {
        Assert.Equal([LineDiff.KindType.Added, LineDiff.KindType.Added], LineDiff.Lines("", "one\ntwo").Select(l => l.Kind));
        Assert.Equal([LineDiff.KindType.Removed, LineDiff.KindType.Removed], LineDiff.Lines("one\ntwo", "").Select(l => l.Kind));
    }

    // MARK: Changed files

    [Fact]
    public void OnlyChangedFilesAreListedAndTheRestCounted()
    {
        var start = new Dictionary<string, string> { ["Main.java"] = "class Main {}\n", ["Zone.java"] = "a\nb\nc\n", ["Box.java"] = "x\ny\n", ["Geo.java"] = "g\n" };
        var end = new Dictionary<string, string>
        {
            ["Main.java"] = "class Main {}", ["Zone.java"] = "a\nB\nc\nd\n", ["Box.java"] = "x\n", ["New.java"] = "n1\nn2\n", ["Geo.java"] = "g\n",
        };
        var changes = new ProjectChanges(start, end, entry: "Main.java");
        Assert.True(changes.Files.Select(f => f.Path).SequenceEqual(["Box.java", "New.java", "Zone.java"]), "unchanged ones aren't listed; by path");
        Assert.True(changes.Unchanged == 2, "Main.java (only its last newline differs) and Geo.java");
        var zone = changes.Files.First(f => f.Path == "Zone.java");
        Assert.True(zone.Status == ProjectChanges.File.StatusType.Changed && zone.Added == 2 && zone.Removed == 1);
        Assert.Equal(ProjectChanges.File.StatusType.Added, changes.Files.First(f => f.Path == "New.java").Status);
        Assert.True(changes.Added == 4 && changes.Removed == 2);
    }

    [Fact]
    public void TheEntryFileComesFirstWhenItChanged()
    {
        var changes = new ProjectChanges(
            new() { ["b.py"] = "1", ["main.py"] = "1" }, new() { ["b.py"] = "2", ["main.py"] = "2" }, entry: "main.py");
        Assert.Equal(["main.py", "b.py"], changes.Files.Select(f => f.Path));
    }

    [Fact]
    public void TheTreeMarksEachFileByHowItDiffersAndEveryFolderAboveOne()
    {
        var start = new Dictionary<string, string>
        {
            ["app/api/routes.py"] = "a\n", ["app/models.py"] = "m\n", ["app/gone.py"] = "g\n", ["main.py"] = "1\n", ["docs/notes.md"] = "n\n",
        };
        var now = new Dictionary<string, string>
        {
            ["app/api/routes.py"] = "a\nb\n", ["app/models.py"] = "m\n", ["app/new.py"] = "x\n", ["main.py"] = "1\n", ["docs/notes.md"] = "n",
        };
        var changes = new ProjectChanges(start, now);
        Assert.Equal(ProjectChanges.File.StatusType.Changed, changes.Status("app/api/routes.py"));
        Assert.Equal(ProjectChanges.File.StatusType.Added, changes.Status("app/new.py"));
        Assert.Equal(ProjectChanges.File.StatusType.Removed, changes.Status("app/gone.py"));
        Assert.Null(changes.Status("app/models.py"));
        Assert.Null(changes.Status("docs/notes.md"));
        Assert.True(changes.Touches("app") && changes.Touches("app/api"));
        Assert.True(!changes.Touches("docs") && !changes.Touches("ap"));
    }

    [Fact]
    public void LinesFromTheAssistantsPastesAreMarkedOncePerPastedLine()
    {
        var start = new Dictionary<string, string> { ["Zone.java"] = "int size;\n}\n" };
        var end = new Dictionary<string, string>
        {
            ["Zone.java"] = "int size;\nint area = w * h;\nint area = w * h;\nreturn area;\n}\n}\n", ["Other.java"] = "return area;\n",
        };
        var pastes = new List<ProjectChanges.Paste>
        {
            new("Zone.java", "int area = w * h;\n}\nreturn area;"),
            new("Other.java", "something else"),
        };
        var changes = new ProjectChanges(start, end, pastes: pastes);
        var zone = changes.Files.First(f => f.Path == "Zone.java");
        var marked = zone.Lines.Where(l => l.FromAssistant).Select(l => l.Text).ToList();
        Assert.True(marked.SequenceEqual(["int area = w * h;", "return area;"]), "one pasted line marks one line; a lone bracket marks nothing");
        Assert.Equal(2, zone.FromAssistant);
        Assert.True(changes.Files.First(f => f.Path == "Other.java").FromAssistant == 0, "a paste counts only in its own file");
    }

    [Fact]
    public void HunksShowTheChangesWithContextAndCountWhatTheyLeaveOut()
    {
        var old = Enumerable.Range(1, 20).Select(i => $"line {i}").ToList();
        var @new = old.ToList();
        @new[1] = "changed 2";
        @new[15] = "changed 16";
        var file = new ProjectChanges(new() { ["f"] = string.Join("\n", old) }, new() { ["f"] = string.Join("\n", @new) }).Files[0];
        var hunks = file.Hunks(context: 2);
        Assert.Equal(2, hunks.Count);
        Assert.Equal(0, hunks[0].SkippedBefore);
        Assert.True(hunks[1].SkippedBefore == 9, "lines 5 to 13 are left out between them");
        Assert.Equal(2, hunks[1].SkippedAfter);
        Assert.Equal(4, hunks.SelectMany(h => h.Lines).Count(l => l.Kind != LineDiff.KindType.Same));
    }

    // MARK: Codebase timeline

    static readonly List<(string Id, string Title)> Phases = [("explain", "Explain the code"), ("fix", "Fix the answers"), ("speed-up", "Speed it up")];

    static readonly List<CodebaseWorkLogLine> Log =
    [
        new(id: 1, at: 5_000, action: new CodebaseAction.Open("Zone.java")),
        new(id: 2, at: 9_000, action: new CodebaseAction.Prompt(CodebaseAssistantModel.Fast, Words: 12)),
        new(id: 3, at: 11_000, action: new CodebaseAction.Reply(Prompt: 2, Lines: 20, CodeLines: 8)),
        new(id: 4, at: 60_000, action: new CodebaseAction.PhaseOpened("fix")),
        new(id: 5, at: 70_000, action: new CodebaseAction.Paste("Zone.java", Lines: 8, Reply: 3)),
        new(id: 6, at: 75_000, action: new CodebaseAction.Run("fix", Passed: 1, Of: 3),
            failed: new CodebaseFailures(new Dictionary<CodebaseTestFailure, int> { [CodebaseTestFailure.Wrong] = 2 })),
        new(id: 7, at: 90_000, action: new CodebaseAction.Edit("Zone.java", Added: 1, Removed: 1)),
        new(id: 8, at: 95_000, action: new CodebaseAction.Run("fix", Passed: 3, Of: 3)),
        new(id: 9, at: 100_000, action: new CodebaseAction.Say(CodebaseAction.Speaker.Candidate, "I think the last side is missing")),
    ];

    [Fact]
    public void ACodebaseTimelineHasItsPhasesLanesAndCounts()
    {
        var t = SessionTimeline.Codebase(Log, seconds: 120, phases: Phases, report: null, withAI: true, interview: false);
        Assert.True(t.Bands.Select(b => b.Title).SequenceEqual(["Explain the code", "Fix the answers"]), "a phase never opened has no band");
        Assert.True(t.Bands[0].Start == 0 && t.Bands[0].End == 60 && t.Bands[1].End == 120);
        Assert.True(t.Lanes.Select(l => l.Id).SequenceEqual(["prompts", "pastes", "edits", "opened", "runs"]),
            "empty lanes and an interview's talk are left out");
        var runs = t.Lanes.First(l => l.Id == "runs").Marks;
        Assert.Equal([SessionTimeline.Tone.Fail, SessionTimeline.Tone.Pass], runs.Select(r => r.Tone));
        Assert.True(runs.Select(r => r.Passed).SequenceEqual([1, 3]) && runs.Select(r => r.Total).SequenceEqual([3, 3]));
        Assert.True(runs[0].Help.EndsWith("1 of 3 passed (2 wrong answers)", StringComparison.Ordinal), $"why a run failed, when it kept it: {runs[0].Help}");
        Assert.Equal(SessionTimeline.Tone.Assistant, t.Lanes.First(l => l.Id == "pastes").Marks.First().Tone);
        Assert.Equal("2:00 · 2 of 3 phases opened · 1 prompt · 2 runs · 1 paste of its code", t.Summary);
        Assert.Empty(t.Pins);
    }

    [Fact]
    public void AnInterviewShowsTheTalkAndOnYourOwnHasNoPrompts()
    {
        var t = SessionTimeline.Codebase(Log, seconds: 120, phases: Phases, report: null, withAI: false, interview: true);
        Assert.Equal(["talk"], t.Lanes.Select(l => l.Id).Take(1)); // you and the interviewer share one strip
        Assert.DoesNotContain(t.Lanes, l => l.Id == "prompts");
        var said = t.Lanes.First(l => l.Id == "talk").Marks[0];
        Assert.True(said.Tone == SessionTimeline.Tone.You && said.End == 100 && said.Start < 100, "a typed line ends when it was sent");
        Assert.Equal("2:00 · 2 of 3 phases opened · 2 runs · you said 100% of the words", t.Summary); // the share comes from the say lines
    }

    [Fact]
    public void TheTalkStripDrawsTheOtherSideFirstAndYouOverIt()
    {
        var lane = SessionTimeline.Talk([(10, 20)], [(0, 12), (30, 40)], "Sam", "Sam");
        Assert.True(lane.Id == "talk" && lane.Title == "You · Sam" && lane.Style == SessionTimeline.Style.Spans); // the title is the strip's key
        Assert.Equal([SessionTimeline.Tone.Other, SessionTimeline.Tone.Other, SessionTimeline.Tone.You], lane.Marks.Select(m => m.Tone));
        Assert.Equal("Sam, 0:00–0:12", lane.Marks[0].Help);
        Assert.Equal(0.25, SessionTimeline.Share(1, 3));
        Assert.Null(SessionTimeline.Share(0, 0));
        Assert.Equal("you said 43% of the words", SessionTimeline.Said(0.426));
    }

    static CodebaseReport MakeReport(List<(CodebaseDimension Dimension, int Line)> moments, List<CodebaseMeasures.Bug>? bugs = null, HashSet<string>? passed = null)
    {
        passed ??= [];
        var attempt = new CodebaseAttempt(
            question: "q", format: CodebaseFormat.CodeReading, language: CodeLanguage.Java,
            project: new BuildProject(CodeLanguage.Java, [], "Main.java"),
            phasesOpened: [], phasesPassed: [], answers: [], chat: [], log: Log, lastRun: null, submission: null, seconds: 120);
        var measures = new CodebaseMeasures(attempt, [], [], [], [], []);
        measures.Bugs = bugs ?? [];
        var dims = moments.GroupBy(m => m.Dimension).Select(g =>
            new CodebaseReport.DimensionType(g.Key, score: 2, summary: "", moments: g.Select(m => new CodebaseReport.Moment(m.Line, $"line {m.Line}")).ToList())).ToList();
        return new CodebaseReport(
            kind: CodebaseReportKind.Review, format: CodebaseFormat.CodeReading,
            outcome: Phases.Select(p => new CodebaseReportPhase(p.Id, p.Title, opened: true, passed: passed.Contains(p.Id))).ToList(),
            measures: measures, strip: new CodebaseStrip(Log, 120), headline: "", dimensions: dims, explain: [], nextTime: [], droppedMoments: 0);
    }

    [Fact]
    public void PinsAreTheReportsMomentsNumberedInTimeOrder()
    {
        var report = MakeReport([(CodebaseDimension.ReadingTheCode, 8), (CodebaseDimension.ReadingTheCode, 1), (CodebaseDimension.ProblemSolving, 6), (CodebaseDimension.ProblemSolving, 99)]);
        var t = SessionTimeline.Codebase(Log, seconds: 120, phases: Phases, report: report, withAI: true, interview: false);
        Assert.True(t.Pins.Select(p => p.Text).SequenceEqual(["line 1", "line 6", "line 8"]), "a line not in the log has no pin");
        Assert.Equal([1, 2, 3], t.Pins.Select(p => p.Number));
        Assert.True(t.Pins[0].Id == SessionTimeline.PinID(CodebaseDimension.ReadingTheCode, 1) && t.Pins[0].Topic == "Reading the code");
    }

    [Fact]
    public void BugChipsSayOnlyWhatSomethingJudged()
    {
        static CodebaseMeasures.Bug Bug(string id, int? fixedAt, bool? withAssistant, string? reported = null, string phase = "fix", bool? atFinish = null) =>
            new(id, phase, fixedAt, withAssistant) { Reported = reported, AtFinish = atFinish };
        var report = MakeReport([], bugs:
        [
            Bug("R1", fixedAt: 8, withAssistant: true, reported: "Orders on the edge go nowhere"),
            Bug("R2", fixedAt: 8, withAssistant: false),
            Bug("B3", fixedAt: null, withAssistant: null, atFinish: true),
            Bug("B4", fixedAt: null, withAssistant: null, atFinish: false),
            Bug("B5", fixedAt: null, withAssistant: null, phase: "speed-up"),
            Bug("B6", fixedAt: null, withAssistant: null, phase: "fix"),
        ], passed: ["fix"]);
        var chips = CodebaseBugChip.Chips(report);
        Assert.True(chips.Select(c => c.State).SequenceEqual([
            CodebaseBugChip.StateType.WithAssistant, CodebaseBugChip.StateType.ByYou, CodebaseBugChip.StateType.ByFinish,
            CodebaseBugChip.StateType.NotFixed, CodebaseBugChip.StateType.NotChecked, CodebaseBugChip.StateType.ByFinish]),
            "a bug nothing judged is not checked; an older report's bug in a phase that passed at Finish was fixed by it");
        Assert.Equal(["Orders on the edge go nowhere", "Bug 1", "Bug 2", "Bug 3", "Bug 4", "Bug 5"], chips.Select(c => c.Label));
    }

    /// A Finish run of hidden tests, as `codebase.json` keeps it.
    static CodebaseAttempt.Run FinishRun(List<string> passed, List<string> failed, string status = "failed")
    {
        var cases = new JsonArray();
        foreach (var (id, ok) in passed.Select(i => (i, true)).Concat(failed.Select(i => (i, false))))
        {
            cases.Add(new JsonObject
            {
                ["testID"] = id, ["passed"] = ok, ["visible"] = false, ["args"] = new JsonArray(), ["expected"] = null, ["actual"] = null,
                ["outcome"] = ok ? "passed" : "wrong", ["stdout"] = "", ["timeMs"] = 1.0,
            });
        }
        var run = new JsonObject
        {
            ["at"] = 100.0, ["status"] = status,
            ["phases"] = new JsonArray(new JsonObject { ["stage"] = "fix", ["passed"] = passed.Count, ["total"] = passed.Count + failed.Count }),
            ["result"] = new JsonObject { ["cases"] = cases, ["language"] = "java", ["status"] = status, ["wallTimeMs"] = 10.0 },
        };
        return (CodebaseAttempt.Run)JsonSerializer.Deserialize(run.ToJsonString(), typeof(CodebaseAttempt.Run), CoreJson.Default)!;
    }

    [Fact]
    public void EachBugsFinishResultComesFromItsOwnTests()
    {
        var attempt = new CodebaseAttempt(
            question: "q", format: CodebaseFormat.CodeReading, language: CodeLanguage.Java,
            project: new BuildProject(CodeLanguage.Java, [], "Main.java"),
            phasesOpened: ["fix"], phasesPassed: [], answers: [], chat: [], log: Log, runs: [], lastRun: null, submission: null, seconds: 120);
        var bugs = new[] { "h1", "h2", "h3" }.Select(id => new CodebaseHeldBack.Bug(id, reported: null, what: "", tests: [id], neverReveal: [], phase: "fix")).ToList();
        List<bool?> AtFinish() => new CodebaseMeasures(attempt, [], bugs, [], [], []).Bugs.Select(b => b.AtFinish).ToList();
        Assert.Equal(new List<bool?> { null, null, null }, AtFinish());  // no Finish: nothing judged them
        attempt.Verdict = FinishRun(["h1"], ["h2"]);
        Assert.Equal(new List<bool?> { true, false, null }, AtFinish());  // each by its own tests, in a phase that failed; h3's tests weren't there
        attempt.Verdict = FinishRun([], [], status: "compileError");
        Assert.Equal(new List<bool?> { false, false, false }, AtFinish());  // a project that didn't run at Finish fixed nothing
    }

    // MARK: Older attempts and big files

    [Fact]
    public void AnOlderCodebaseAttemptTakesItsStartFromTheQuestionAndOnlyTheAssistantsPastesAreTinted()
    {
        var log = Log.ToList();
        log.Add(new CodebaseWorkLogLine(id: 10, at: 110_000, action: new CodebaseAction.Paste("Zone.java", Lines: 1, Reply: null)));
        var attempt = new CodebaseAttempt(
            question: "q", format: CodebaseFormat.CodeReading, language: CodeLanguage.Java,
            project: new BuildProject(CodeLanguage.Java, new() { ["Zone.java"] = "a\nmine();\ntheirs();\n" }, "Zone.java"),
            phasesOpened: [], phasesPassed: [], answers: [], chat: [], log: log, pasted: new() { [5] = "theirs();", [10] = "mine();" },
            lastRun: null, submission: null, seconds: 120);
        var older = ProjectChanges.Attempt(start: null, project: null, codebase: attempt, questionStart: new() { ["Zone.java"] = "a\n" });
        var zone = older?.Files.FirstOrDefault();
        Assert.Equal(2, zone?.Added);
        Assert.True(zone?.Lines.Where(l => l.FromAssistant).Select(l => l.Text).SequenceEqual(["theirs();"]) == true,
            "a paste of their own (no reply) isn't the assistant's");
        Assert.True(ProjectChanges.Attempt(start: null, project: new() { ["a"] = "1" }, codebase: null, questionStart: new() { ["a"] = "0" }) is null,
            "a Build attempt without its start shows no changes");
        Assert.Equal(1, ProjectChanges.Attempt(start: new() { ["a"] = "0" }, project: new() { ["a"] = "1" }, codebase: null, questionStart: null)?.Files.Count);
    }

    [Fact]
    public void AFileTooBigToMatchSaysSoAndStaysOutOfTheTotals()
    {
        var n = 2_100;
        var old = new List<string> { "top" }.Concat(Enumerable.Range(0, n).Select(i => $"old {i}")).Append("bottom").ToList();
        var @new = new List<string> { "TOP" }.Concat(Enumerable.Range(0, n).Select(i => $"new {i}")).Append("BOTTOM").ToList();
        Assert.True((long)old.Count * @new.Count > LineDiff.Largest);
        var (_, matched) = LineDiff.Diff(old, @new);
        Assert.False(matched);
        var changes = new ProjectChanges(
            new() { ["big"] = string.Join("\n", old), ["s"] = "1" }, new() { ["big"] = string.Join("\n", @new), ["s"] = "2" });
        Assert.False(changes.Files.First(f => f.Path == "big").Compared);
        Assert.True(changes.Added == 1 && changes.Removed == 1, "only the file that was compared counts");
        Assert.True(LineDiff.Diff(["a", "b"], ["a", "c"]).Matched);
    }

    [Fact]
    public void FilesReadFirstAreTheOpensBeforeTheFirstPrompt()
    {
        Assert.Equal(["Zone.java"], CodebaseWorkLogLine.ReadFirst(Log));
        Assert.Equal([], CodebaseWorkLogLine.ReadFirst(Log.Skip(1).ToList()));
        Assert.True(CodebaseWorkLogLine.ReadFirst([Log[0]]) is null, "no prompt, nothing to be before");
    }
}
