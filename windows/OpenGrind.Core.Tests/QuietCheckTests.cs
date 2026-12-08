using static OpenGrind.Core.Tests.EngineTestHelpers;
using System.Diagnostics;
using static OpenGrind.Core.Tests.EngineGuardTests;
using static OpenGrind.Core.Tests.QuietCheckTests;

namespace OpenGrind.Core.Tests;

/// Quiet checks: the engine runs settled code on every test and tells only the
/// thinker and the report. Swift's top-level `quietEvents`.
internal static class QuietCheckTests
{
    internal static List<QuietCheck> QuietEvents(Harness h) =>
        h.Sink.Events.Select(e => e.Kind is SessionEvent.KindType.QuietCheck q ? q.Check : null).OfType<QuietCheck>().ToList();
}

internal static class QuietFixtures
{
    public const string Draft = "def has_pair_with_gap(nums, k):\n    return False";
    public const string Other = "def has_pair_with_gap(nums, k):\n    return True";
    public const string Starter = "def has_pair_with_gap(nums, k):\n    pass";
    /// A failing run whose hidden failure has an input no other fixture uses.
    public static RunResult HiddenFailure => new(RunResult.StatusType.Failed, CodeLanguage.Python,
    [
        new CaseResult("ex1", passed: true, visible: true, args: [new List<JSONValue> { 1, 5, 3 }, 2], expected: true, actual: true),
        new CaseResult("zero-k", passed: false, visible: false, args: [new List<JSONValue> { 7, 7, 7 }, 0], expected: true, actual: false),
    ], wallTimeMs: 40);
}

public class QuietCheckEngineTests
{
    [Fact]
    public async Task SettledCodeIsRunOnceQuietly()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(2);
        await h.Engine.CodeChanged(Fixtures.Solution);
        var revision = await h.Read(e => e.WorkRevision);
        await h.Advance(5.5);
        Assert.Empty(h.Runner.RunCodes); // 6 s haven't passed since the last edit
        await h.Advance(1);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        Assert.Equal([Fixtures.Solution], h.Runner.RunCodes);
        Assert.Equal([Fixtures.Dossier.Tests.Count], h.Runner.RunTestCounts); // every test, the hidden one too
        var check = QuietEvents(h).First();
        Assert.True(check.Brief.FailingIDs.SequenceEqual(["zero-k"]) && check.Brief.PassingIDs.SequenceEqual(["ex1"]));
        Assert.True(check.Final is null && check.Language == CodeLanguage.Python);
        await h.Advance(20);
        Assert.Single(h.Runner.RunCodes); // the same code is checked once
        Assert.Empty(await h.Read(e => e.TestRuns.ToList()));
        Assert.Null(await h.Read(e => e.LatestRun));
        Assert.Null((await h.Snapshot()).LatestRun);
        Assert.Equal(revision, await h.Read(e => e.WorkRevision)); // a quiet result leaves the notes current
        Assert.DoesNotContain((await h.Snapshot()).Transcript, e => e.Text.Contains("ran the tests"));
    }

    [Fact]
    public async Task NoCheckWhileTheyType()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        await h.StartThroughIntro();
        for (var i = 0; i < 10; i++)
        {
            await h.Engine.CodeChanged(QuietFixtures.Draft + $"\n    # {i}");
            await h.Advance(2);
        }
        Assert.Empty(h.Runner.RunCodes);
        await h.Advance(4.5);
        await Fakes.Eventually("checked once they stop", () => QuietEvents(h).Count == 1);
        Assert.Equal([QuietFixtures.Draft + "\n    # 9"], h.Runner.RunCodes);
    }

    [Fact]
    public async Task ACheckIsDroppedWhenTheCodeChanges()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        var gate = new Gate();
        h.Runner.Hold([gate]);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("the quiet run started", () => h.Runner.RunCodes.Count == 1);
        await h.Engine.CodeChanged(QuietFixtures.Other);
        await Fakes.Eventually("the held run was cancelled", () => h.Runner.CancelledCalls.SequenceEqual([true]));
        Assert.Empty(QuietEvents(h));
        Assert.Contains(GuardNotes(h), n => n.Contains("cancelled a quiet check: the code changed"));
        await h.Advance(6.25);
        await Fakes.Eventually("the new code is checked", () => QuietEvents(h).Count == 1);
        Assert.Equal([QuietFixtures.Draft, QuietFixtures.Other], h.Runner.RunCodes);
        gate.Open();
    }

    [Fact]
    public async Task TheirRunCancelsAQuietRunAndIsNotHeldByIt()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        var gate = new Gate();
        h.Runner.Hold([gate]);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("the quiet run started", () => h.Runner.RunCodes.Count == 1);
        var result = await h.Engine.RunTests();
        Assert.Equivalent(Fixtures.PassingRun, result, strict: true); // their run returned while the quiet run's gate was still shut
        await Fakes.Eventually("the quiet run was cancelled", () => h.Runner.CancelledCalls.Contains(true));
        Assert.Empty(QuietEvents(h));
        Assert.Single(await h.Read(e => e.TestRuns.ToList()));
        gate.Open();
    }

    [Fact]
    public async Task NoQuietRunWhileTheirRunIsInFlight()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        var gate = new Gate();
        h.Runner.Hold([gate]);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        var own = h.Engine.RunTests();
        await Fakes.Eventually("their run started", () => h.Runner.RunCodes.Count == 1);
        await h.Engine.CodeChanged(QuietFixtures.Other);
        await h.Advance(8);
        Assert.Single(h.Runner.RunCodes); // nothing starts beside their run
        gate.Open();
        _ = await own;
        await h.Advance(0.5);
        await Fakes.Eventually("checked once their run returned", () => QuietEvents(h).Count == 1);
        Assert.Equal([QuietFixtures.Draft, QuietFixtures.Other], h.Runner.RunCodes);
    }

    [Fact]
    public async Task CodeTheyAlreadyRanIsNotRunAgain()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Engine.RunTests();
        await h.Advance(8);
        Assert.Equal([QuietFixtures.Draft], h.Runner.RunCodes);
        await h.Engine.CodeChanged(QuietFixtures.Other);
        await h.Advance(6.25);
        await Fakes.Eventually("other code is checked", () => QuietEvents(h).Count == 1);
        Assert.Equal([QuietFixtures.Draft, QuietFixtures.Other], h.Runner.RunCodes);
    }

    [Fact]
    public async Task StarterOrEmptyCodeIsNotChecked()
    {
        var h = new Harness(mode: IOMode.Text, starterCode: QuietFixtures.Starter, quietChecks: true);
        await h.StartThroughIntro();
        foreach (var text in new[] { QuietFixtures.Starter, "", "def has_pair_with_gap(nums, k):\n    " })
        {
            await h.Engine.CodeChanged(text);
            await h.Advance(7);
        }
        Assert.Empty(h.Runner.RunCodes);
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("their own line is checked", () => QuietEvents(h).Count == 1);
    }

    [Theory]
    [InlineData("learn")]
    [InlineData("design")]
    [InlineData("classic build")]
    [InlineData("off")]
    public async Task SomeSessionsHaveNoQuietChecks(string kind)
    {
        var h = kind switch
        {
            "learn" => new Harness(mode: IOMode.Text, purpose: SessionPurpose.Learn, quietChecks: true),
            "design" => new Harness(mode: IOMode.Text, dossier: Fixtures.DesignDossier, quietChecks: true),
            "classic build" => new Harness(mode: IOMode.Text, dossier: Fixtures.BuildDossier(format: BuildFormat.Classic), quietChecks: true),
            _ => new Harness(mode: IOMode.Text, quietChecks: false),
        };
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(8);
        Assert.Empty(h.Runner.RunCodes);
        Assert.Null((await h.Engine.ReportInput()).QuietChecks); // nil, not empty: nothing could be checked
        await h.Engine.End();
        Assert.Null(await h.Engine.FinalQuietCheck(code: QuietFixtures.Other));
        Assert.Empty(h.Runner.RunCodes);
    }

    [Fact]
    public async Task AnInterviewThatCheckedNothingSaysSoWithAnEmptyList()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        await h.StartThroughIntro();
        Assert.Equal([], (await h.Engine.ReportInput()).QuietChecks);
    }

    [Fact]
    public async Task ARunnerFailureIsNotRecorded()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        h.Runner.SetResult(new RunResult(RunResult.StatusType.Unavailable, CodeLanguage.Python, [], wallTimeMs: 0, message: "no python"));
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("the quiet run happened", () => h.Runner.RunCodes.Count == 1);
        await Fakes.Eventually("and was dropped", () => GuardNotes(h).Any(n => n.Contains("the runner failed (no python)")));
        Assert.Empty(QuietEvents(h));
        Assert.Empty((await h.Snapshot()).Notices); // nothing reaches the room
    }

    [Fact]
    public async Task AQuietCheckLeavesTheTalkerAlone()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        h.Runner.SetResult(QuietFixtures.HiddenFailure);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Typed("Let me write it out.", "Okay.");
        var before = StateText(h.TalkerRequests[^1]);
        await h.Advance(6.25);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        await h.Typed("Still writing.", "Sure.");
        var after = StateText(h.TalkerRequests[^1]);
        foreach (var text in new[] { before, after })
        {
            Assert.Contains("no test run yet", text);
            Assert.DoesNotContain("quiet", text.ToLowerInvariant());
            Assert.True(!text.Contains("7,7,7") && !text.Contains("zero-k") && !text.Contains("hidden"));
        }
    }

    /// A passing quiet check is not their run: follow-ups stay shut until their own run passes.
    [Fact]
    public async Task APassingQuietCheckOpensNoPhase()
    {
        var settings = QuietSettings();
        settings.ThinkerSchedule = settings.ThinkerSchedule with { Enabled = false };
        var h = new Harness(mode: IOMode.Text, settings: settings, quietChecks: true);
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Engine.CodeChanged(Fixtures.Solution);
        await h.Engine.RunTests();   // 1 of 2
        await h.Typed("I'm done.", "[TO_TESTING] Walk me through the first example.");
        Assert.Equal(Phase.Testing, await h.Phase());
        await h.Engine.CodeChanged(Fixtures.Solution + "\n# k == 0 handled");
        h.Runner.SetResult(Fixtures.AllPassRun);
        await h.Advance(6.25);
        await Fakes.Eventually("a passing quiet check", () => QuietEvents(h).LastOrDefault()?.Brief.PassedEveryTest == true);
        await h.Typed("Five minus three is two, so it's true.",
                      "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "What about k equal to zero?");
        Assert.Equal(Phase.Testing, await h.Phase());
        Assert.Contains("their last run passed 1 of 2 tests", StateText(h.TalkerRequests[^1]));
    }

    [Fact]
    public async Task AQuietCheckKeepsNotesCurrent()
    {
        var n = Fixtures.Notebook(hint: EngineStaleAdviceTests.Level2);
        n.Playbook = [new Notebook.PlaybookLine(condition: "they're stuck", say: "What have you tried so far?")];
        var h = new Harness(mode: IOMode.Text, notebook: n, thinkerEnabled: true, quietChecks: true);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Typed("I only have the nested loop.", "Okay.");
        await h.Advance(1.25);
        await Fakes.Eventually("notes written after the edit", async () => await h.Read(e => e.NotebookIsCurrent));
        await h.Advance(5);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        Assert.True(await h.Read(e => e.NotebookIsCurrent));
        Assert.True(await h.Read(e => e.NotebookCoversLatestRun));
        await h.Typed("Still stuck.", "Where could you keep the values you've seen?");
        var state = StateText(h.TalkerRequests[^1]);
        Assert.Contains("What have you tried so far?", state); // ready lines stay
        Assert.Contains("give hint level 2", state); // a due hint is still given
    }

    /// A failing quiet check doesn't switch off the one cut-in coding allows: a misread problem
    /// at high confidence still stands, and still meets the coding gate.
    [Fact]
    public async Task AFailingQuietCheckLeavesAMisunderstandingCutIn()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true, quietChecks: true);
        await h.StartThroughIntro();
        await h.ReachCoding();
        await h.Advance(3);
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("a failing quiet check", () => QuietEvents(h).Count == 1);
        var received = await h.Read(e => e.NotebooksReceived);
        h.Thinker.Enqueue(ScriptedChatModel.Reply.Text(Fixtures.NotebookJSON(EngineStaleAdviceTests.CutIn(0.9))));
        await h.Advance(15);
        await Fakes.Eventually("the notes from that run", async () => await h.Read(e => e.NotebooksReceived) > received);
        Assert.Contains("Quiet check at", StateText(h.Thinker.Requests[^1]));
        // They are silent, so the engine cuts in at once rather than waiting for a breath.
        await Fakes.Eventually("the cut-in is made", () => CutInsLogged(h) == 1);
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.DoesNotContain(GuardNotes(h), n => n.Contains("cut-in"));
    }

    [Fact]
    public async Task BuildQuietCheckRunsTheOpenStagesAndOpensNone()
    {
        var d = Fixtures.BuildDossier();
        d.Signature = new Signature.Design(new DesignSignature(className: "Shelf", constructor: [], methods:
        [
            new DesignSignature.Method("fill", [], new ValueType.Bool()), new DesignSignature.Method("empty", [], new ValueType.Bool()),
        ]));
        d.Build!.MethodStages = new() { ["fill"] = "fill", ["empty"] = "empty" };
        d.Tests =
        [
            new TestCase("fill-1", [new List<JSONValue> { 1 }, 1], true, visible: true, stage: "fill"),
            new TestCase("fill-2", [new List<JSONValue> { 2 }, 1], true, stage: "fill"),
            new TestCase("empty-1", [new List<JSONValue> { 3 }, 1], true, stage: "empty"),
        ];
        var h = new Harness(mode: IOMode.Text, dossier: d, quietChecks: true);
        h.Runner.SetResult(Fixtures.AllPassRun);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged("class Shelf:\n    def fill(self):\n        return True");
        await h.Advance(6.25);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        Assert.Equal([2], h.Runner.RunTestCounts); // only the open stage's tests
        Assert.Equal("fill", QuietEvents(h)[0].Stage);
        Assert.Equal("fill", await h.Read(e => e.BuildStage)); // a quiet pass opens no stage
        Assert.Null(await h.Read(e => e.BuildStagePassed));
        Assert.Empty(await h.Read(e => e.PendingDirectives.ToList()));
    }

    [Fact]
    public async Task LanguageSwitchCancelsAndRechecksInTheNewLanguage()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        var gate = new Gate();
        h.Runner.Hold([gate]);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("the quiet run started", () => h.Runner.RunCodes.Count == 1);
        var java = "class Solution {\n    boolean hasPairWithGap(int[] nums, int k) {\n        return false;\n    }\n}";
        await h.Engine.LanguageChanged(CodeLanguage.Java, code: java, starterCode: "");
        await Fakes.Eventually("the python run was cancelled", () => h.Runner.CancelledCalls.SequenceEqual([true]));
        await h.Advance(6.25);
        await Fakes.Eventually("the java draft is checked", () => QuietEvents(h).Count == 1);
        Assert.Equal([CodeLanguage.Python, CodeLanguage.Java], h.Runner.RunLanguages);
        Assert.Equal(CodeLanguage.Java, QuietEvents(h)[0].Language);
        gate.Open();
    }

    // MARK: The final check

    [Fact]
    public async Task FinalCheckRunsTheEndCode()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(2);
        await h.Engine.End();
        var endedAt = await h.Read(e => e.EndedAt);
        Assert.NotNull(endedAt);
        var checks = await h.Engine.FinalQuietCheck(code: QuietFixtures.Other);
        Assert.NotNull(checks);
        Assert.Equal([QuietFixtures.Other], h.Runner.RunCodes);
        var last = checks.Last();
        Assert.True(last.IsFinal && last.FromTheirRun is null && last.At == endedAt);
        Assert.Equal(last, QuietEvents(h).LastOrDefault());
    }

    [Fact]
    public async Task FinalCheckReusesAnIdenticalCheck()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        await h.Engine.End();
        var checks = await h.Engine.FinalQuietCheck(code: QuietFixtures.Draft);
        Assert.NotNull(checks);
        Assert.Single(h.Runner.RunCodes); // nothing runs again
        Assert.True(checks.Count == 2 && checks[1].IsFinal);
        Assert.Equivalent(checks[0].Brief, checks[1].Brief, strict: true);
    }

    [Fact]
    public async Task FinalCheckReusesTheirOwnRun()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Engine.RunTests();
        await h.Engine.End();
        var checks = await h.Engine.FinalQuietCheck(code: null);
        Assert.NotNull(checks);
        Assert.Single(h.Runner.RunCodes); // their run already ran it
        Assert.True(checks.Count == 1 && checks[0].IsFinal && checks[0].FromTheirRun == true);
        Assert.Equal(["zero-k"], checks[0].Brief.FailingIDs);
    }

    /// A later run the runner failed leaves `testRuns.last` describing other code than the run
    /// that last ran the end code; the final check carries the run that did.
    [Fact]
    public async Task FinalCheckReusesTheRunThatRanTheEndCode()
    {
        var h = new Harness(mode: IOMode.Text, quietChecks: true);
        h.Runner.SetResult(Fixtures.AllPassRun);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Engine.RunTests();
        h.Runner.SetResult(new RunResult(RunResult.StatusType.Unavailable, CodeLanguage.Python, [], wallTimeMs: 0, message: "no runner"));
        await h.Engine.RunTests();
        Assert.Equal(RunResult.StatusType.Unavailable, await h.Read(e => e.TestRuns.LastOrDefault()?.Result.Status));
        await h.Engine.End();
        var checks = await h.Engine.FinalQuietCheck(code: null);
        Assert.NotNull(checks);
        Assert.Equal(2, h.Runner.RunCodes.Count); // nothing runs again
        Assert.True(checks.Count == 1 && checks[0].FromTheirRun == true);
        Assert.True(checks[0].Brief.Status == Fixtures.AllPassRun.Status && checks[0].Brief.PassedEveryTest);
    }

    [Fact]
    public async Task FinalCheckGivesUpAfterItsLimit()
    {
        var settings = new EngineSettings();
        settings.ThinkerSchedule = settings.ThinkerSchedule with { Enabled = false };
        settings.QuietChecks = settings.QuietChecks with { FinalTimeout = 0.2 };
        var h = new Harness(mode: IOMode.Text, settings: settings, quietChecks: true);
        h.Runner.Hold([new Gate()]);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Engine.End();
        var started = Stopwatch.StartNew();
        var checks = await h.Engine.FinalQuietCheck(code: null);
        Assert.NotNull(checks);
        Assert.True(started.Elapsed < TimeSpan.FromSeconds(60), "its 0.2 s limit, not the held run");
        Assert.Empty(checks);
        Assert.Contains(GuardNotes(h), n => n.Contains("gave up the final quiet check"));
        await Fakes.Eventually("the run was cancelled", () => h.Runner.CancelledCalls.SequenceEqual([true]));
    }

    /// The engine ended the interview itself on code it heard last; the screen had more.
    [Fact]
    public async Task FinalCheckAfterTheEngineEndedUsesTheScreenCode()
    {
        var h = new Harness(mode: IOMode.Text, starterCode: QuietFixtures.Starter, quietChecks: true);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Starter);
        await h.Engine.End(reason: EndReason.TimeUp);
        var checks = await h.Engine.FinalQuietCheck(code: QuietFixtures.Draft);
        Assert.NotNull(checks);
        Assert.Equal([QuietFixtures.Draft], h.Runner.RunCodes);
        Assert.True(checks.LastOrDefault()?.IsFinal == true);
    }
}

public class QuietCheckThinkerTests
{
    private static string Reasons(ChatRequest r) =>
        StateText(r).Split('\n').FirstOrDefault(l => l.StartsWith("Why you're running:")) ?? "";

    [Fact]
    public async Task TheThinkerStateCarriesTheQuietCheckMarkedUnseen()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true, quietChecks: true);
        h.Runner.SetResult(QuietFixtures.HiddenFailure);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        var before = h.Thinker.RequestCount;
        await h.Advance(14.5);
        await Fakes.Eventually("the code's thinker run", () => h.Thinker.RequestCount > before);
        var request = h.Thinker.Requests[^1];
        var state = StateText(request);
        Assert.Contains("Quiet check at 0:", state);
        Assert.Contains("on the current code", state);
        Assert.Contains("the candidate has not seen this and it is not a run they made", state);
        Assert.Contains("1 of 2 passed", state);
        Assert.Contains("Failing: zero-k (hidden).", state);
        Assert.Contains("Smallest failing input: (nums = [7, 7, 7], k = 0) expected true, got false.", state);
        Assert.Contains("Tell them nothing of it", state);
        // It describes the code now: never in the cached log.
        var log = string.Join("\n", request.Messages.SkipLast(1).Select(m => m.Text));
        Assert.True(!log.Contains("Quiet check") && !log.Contains("7,7,7"));
    }

    [Fact]
    public async Task ItSaysWhenTheCheckIsOfOlderCode()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true, quietChecks: true);
        var gate = new Gate();
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        h.Runner.Hold([gate]);
        await h.Engine.CodeChanged(QuietFixtures.Other);
        var before = h.Thinker.RequestCount;
        await h.Advance(20.5);
        await Fakes.Eventually("the code's thinker run", () => h.Thinker.RequestCount > before);
        var state = StateText(h.Thinker.Requests[^1]);
        Assert.True(state.Contains("Quiet check at") && state.Contains("on code they have changed since"));
        gate.Open();
    }

    [Fact]
    public async Task AnOwnRunNewerThanTheCheckReplacesIt()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true, quietChecks: true);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        var before = h.Thinker.RequestCount;
        await h.Engine.RunTests();
        await Fakes.Eventually("the run's thinker run", () => h.Thinker.RequestCount > before);
        var state = StateText(h.Thinker.Requests[^1]);
        Assert.Contains("testRun", Reasons(h.Thinker.Requests[^1]));
        Assert.DoesNotContain("Quiet check", state);
    }

    [Fact]
    public async Task ACheckInTheOldLanguageIsLeftOut()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true, quietChecks: true);
        var gate = new Gate();
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Advance(6.25);
        await Fakes.Eventually("a quiet check", () => QuietEvents(h).Count == 1);
        h.Runner.Hold([gate]);
        await h.Engine.LanguageChanged(CodeLanguage.Java, code: "class Solution {\n    boolean f() { return false; }\n}", starterCode: "");
        var before = h.Thinker.RequestCount;
        await h.Advance(20.5);
        await Fakes.Eventually("the code's thinker run", () => h.Thinker.RequestCount > before);
        Assert.DoesNotContain("Quiet check", StateText(h.Thinker.Requests[^1]));
        gate.Open();
    }

    /// The thinker has seen the code; a quiet result arrives afterwards. Only a coarse change wakes it,
    /// and no sooner than 20 s after its previous run.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AChangedOutcomeOnSeenCodeWakesTheThinker(bool changes)
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true, quietChecks: true);
        var gate = new Gate();
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Engine.RunTests();   // 1 of 2: the thinker is told "some failing"
        await Fakes.Eventually("the run's thinker run", () => h.Thinker.Requests.Any(r => Reasons(r).Contains("testRun")));
        h.Runner.Hold([gate]);
        await h.Engine.CodeChanged(QuietFixtures.Other);
        await h.Advance(21);
        await Fakes.Eventually("the thinker saw the new code", () => h.Thinker.Requests.Any(r => Reasons(r).Contains("codeChanged")));
        var seenAt = h.Thinker.RequestCount;
        if (changes) h.Runner.SetResult(Fixtures.AllPassRun);
        gate.Open();
        await Fakes.Eventually("the held quiet run returned", () => QuietEvents(h).Count == 1);
        await h.Advance(10);
        Assert.Equal(seenAt, h.Thinker.RequestCount); // held to 20 s after the previous run
        await h.Advance(12);
        bool Woken() => h.Thinker.Requests.Skip(seenAt).Any(r => Reasons(r).Contains("quietCheck"));
        if (changes)
            await Fakes.Eventually("the thinker is woken", Woken);
        else
            await Fakes.Settle();  // quiet: the thinker isn't woken when nothing changed
        Assert.Equal(changes, Woken());
    }

    [Fact]
    public async Task NoWakeWhilePaused()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true, quietChecks: true);
        var gate = new Gate();
        await h.StartThroughIntro();
        await h.Engine.CodeChanged(QuietFixtures.Draft);
        await h.Engine.RunTests();
        h.Runner.Hold([gate]);
        await h.Engine.CodeChanged(QuietFixtures.Other);
        await h.Advance(21);
        await Fakes.Eventually("the thinker saw the new code", () => h.Thinker.Requests.Any(r => Reasons(r).Contains("codeChanged")));
        await h.Engine.Pause();
        h.Runner.SetResult(Fixtures.AllPassRun);
        gate.Open();
        await Fakes.Eventually("the held quiet run returned", () => QuietEvents(h).Count == 1);
        var count = h.Thinker.RequestCount;
        await h.Advance(30);
        Assert.Equal(count, h.Thinker.RequestCount);
    }
}

public class ThinkerCadenceQuietTests
{
    [Fact]
    public void AQuietCheckIsHeldLikeATurn()
    {
        var c = new ThinkerCadence(new ThinkerSchedule());
        c.Request(ThinkerUpdate.Reason.TestRun, at: 0, delay: 0);
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.TestRun]), c.Check(at: 0, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        c.Request(ThinkerUpdate.Reason.QuietCheck, at: 5, delay: 0);
        Assert.Equal(new ThinkerCadence.Decision.Wait(20), c.Check(at: 5, inFlight: false, phase: Phase.Coding, codeUnsent: false));
        Assert.Equal(new ThinkerCadence.Decision.Run([ThinkerUpdate.Reason.QuietCheck]), c.Check(at: 20, inFlight: false, phase: Phase.Coding, codeUnsent: false));
    }
}
