using System.Text.Json;
using static OpenGrind.Core.Tests.EngineGuardTests;

namespace OpenGrind.Core.Tests;

/// Help: the teacher joins a practice attempt from a `HelpSeed`. The stage it joins at, its one hint ladder, what
/// it holds back until the solution is shown, the help room's rights, and its prompts.
public class HelpTests
{
    internal static TestRunRecord FailingRun => new(at: 300, code: Fixtures.Solution, result: Fixtures.PassingRun);

    internal static HelpSeed Seed(string? code = null, List<TestRunRecord>? runs = null, List<HelpSeed.HintShown>? hints = null,
                                  double? solutionShownAt = null) =>
        new(code ?? Fixtures.Solution, runs: runs, hints: hints, solutionShownAt: solutionShownAt, openSeconds: 420,
            earlier: [new HelpSeed.EarlierHelp([new TranscriptEntry(Speaker.Candidate, "I keep every pair in a list.", 1)])],
            past: [new HelpSeed.PastAttempt(how: "learned", outcome: "learned")]);

    internal static Harness HarnessFor(HelpSeed seed, BoardData? board = null) =>
        new(mode: IOMode.Text, starterCode: Fixtures.PythonStarter, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help,
            help: seed, board: board);

    // MARK: The stage at the join

    [Fact]
    public void TheStageComesFromTheWork()
    {
        Assert.Equal(Phase.Approach, Seed(code: "").JoinStage(Fixtures.PythonStarter));
        Assert.Equal(Phase.Approach, Seed(code: Fixtures.PythonStarter).JoinStage(Fixtures.PythonStarter));  // the starter is not theirs
        Assert.Equal(Phase.Coding, Seed().JoinStage(Fixtures.PythonStarter));
        Assert.Equal(Phase.Testing, Seed(runs: [FailingRun]).JoinStage(Fixtures.PythonStarter));
        var passed = new TestRunRecord(at: 300, code: Fixtures.Solution, result: Fixtures.AllPassRun);
        Assert.Equal(Phase.Coding, Seed(runs: [passed]).JoinStage(Fixtures.PythonStarter));
        Assert.Equivalent(FailingRun, Seed(runs: [FailingRun]).LastRunOfCodeNow, strict: true);
        Assert.Null(Seed(code: Fixtures.Solution + "\n# more", runs: [FailingRun]).LastRunOfCodeNow);
    }

    [Fact]
    public async Task TheEngineJoinsAtThatStageWithTheirCodeAndOpensOnTheirWork()
    {
        var h = HarnessFor(Seed(runs: [FailingRun]));
        await h.Engine.Start();
        await Fakes.Eventually("the first request", () => h.TalkerRequests.Count > 0);
        Assert.Equal(Phase.Testing, await h.Phase());
        var snapshot = await h.Snapshot();
        Assert.True(snapshot.ProblemRevealed);
        Assert.Equivalent(Fixtures.PassingRun, snapshot.LatestRun, strict: true);
        Assert.Equal(Fixtures.Solution, await h.Read(e => e.Code));
        var request = h.TalkerRequests[0];
        var state = request.Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.System)?.Text ?? "";
        Assert.True(state.Contains("Stage: testing", StringComparison.Ordinal) && state.Contains("Last test run", StringComparison.Ordinal)
            && state.Contains("zero-k", StringComparison.Ordinal));
        Assert.Contains(new Directive.HelpJoin().TextFor(SessionFormat.Coding), state, StringComparison.Ordinal);
        Assert.Contains("Solution: not opened", state, StringComparison.Ordinal);
        var system = request.System[0].Text;
        Assert.True(system.Contains("# Joining their attempt", StringComparison.Ordinal) && system.Contains("Open for 7:00 before help was asked for.", StringComparison.Ordinal));
        Assert.True(system.Contains("The code now is what their last run ran.", StringComparison.Ordinal) && system.Contains("- at 5:00, Python", StringComparison.Ordinal));
        Assert.True(system.Contains("- Learner: I keep every pair in a list.", StringComparison.Ordinal) && system.Contains("- learned, learned", StringComparison.Ordinal));
        Assert.True(!system.Contains("Their written summary comes after the session", StringComparison.Ordinal)
            && !system.Contains("say their summary is on its way", StringComparison.Ordinal));
        Assert.Empty(PromptLibrary.Placeholders(system));
        var thinker = new ThinkerSession(h.Engine.Config).SystemPrompt;
        Assert.True(thinker.Contains("This session joined their own practice partway", StringComparison.Ordinal) && thinker.Contains("Open for 7:00", StringComparison.Ordinal));
        Assert.DoesNotContain("what the summary at the end should remember", thinker, StringComparison.Ordinal);
    }

    [Fact]
    public void ALessonsPromptsHaveNoneOfHelps()
    {
        var lesson = new InterviewConfig(Fixtures.SocraticDossier, mode: IOMode.Text, purpose: SessionPurpose.Learn);
        var teacher = new TalkerPrompt(lesson).SystemPrompt;
        Assert.True(!teacher.Contains("Joining their attempt", StringComparison.Ordinal)
            && teacher.Contains("Their written summary comes after the session.", StringComparison.Ordinal));
        Assert.True(teacher.Contains("- Intro: greet them", StringComparison.Ordinal) && teacher.Contains("explain it fully and kindly", StringComparison.Ordinal));
        var mentor = new ThinkerSession(lesson).SystemPrompt;
        Assert.True(!mentor.Contains("Joining their attempt", StringComparison.Ordinal)
            && mentor.Contains("what the summary at the end should remember", StringComparison.Ordinal));
    }

    /// The last run failed on the code still in the editor: it is recorded for `run yours` before the first line, which then
    /// carries the line about it.
    [Fact]
    public async Task AFailingRunOfTheCodeNowIsRecordedBeforeTheFirstLine()
    {
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: false), false));
        var page = new FakeBoardPage(op => op["run"] is not null ? LiveTry.Held : LiveTry.Ok);
        var code = "def has_pair_with_gap(nums, k):\n    return False";
        var seed = new HelpSeed(code, runs: [new TestRunRecord(at: 60, code: code, result: LiveTry.Failing)], openSeconds: 120);
        var h = new CueHarness(LiveTry.LessonFacts(), SessionPurpose.Help, mode: IOMode.Text, recorder: recorder,
            runner: new FakeCodeRunner(LiveTry.Failing), dossier: LiveTry.Dossier, help: seed);
        var client = LiveTry.ClientWithRunVerbs();
        await h.Engine.OnActor(e => e.UseBoardClient(client));
        await h.Engine.SetBoardPage(page.Call);
        h.Talker.Enqueue("Your code returns false on the first example.");
        await h.Engine.Start();
        await Fakes.Eventually("the first request", () => h.Talker.Requests.Count > 0);
        Assert.Equal(["forget", "trace yours ex1"], page.Said);
        var state = h.Talker.Requests[0].Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.System)?.Text ?? "";
        Assert.True(state.Contains("Their code's run, for run yours on ex1", StringComparison.Ordinal), state);
        Assert.Contains("Stage: testing", state, StringComparison.Ordinal);
    }

    // MARK: One hint ladder

    [Fact]
    public async Task TheLadderStartsFromTheHintsShownAndTellsTheRoomOnlyOfTheTeachers()
    {
        var h = HarnessFor(Seed(hints: [new HelpSeed.HintShown(level: 1, at: 120)]));
        var told = new HintsTold();
        await h.Engine.SetHintObserver(told.Add);
        await h.Engine.Start();
        Assert.Equal(1, (await h.Snapshot()).HintLevelGiven);
        // The second mentor's notes say the teacher gave level 2: the room is told, once.
        await h.Engine.OnActor(e => e.HandleNotebook(Fixtures.Notebook(hint: new Notebook.HintAdvice(levelGiven: 2, due: false, nextLevel: 3, wording: null))));
        Assert.Equal(2, (await h.Snapshot()).HintLevelGiven);
        await h.Engine.OnActor(e => e.HandleNotebook(Fixtures.Notebook(hint: new Notebook.HintAdvice(levelGiven: 2, due: false, nextLevel: 3, wording: null))));
        Assert.Equal([2], told.Levels);
        // A hint the learner opens moves the ladder and is told to the models, not back to the room.
        await h.Engine.HintShown(level: 3);
        Assert.Equal(3, (await h.Snapshot()).HintLevelGiven);
        Assert.Equal([2], told.Levels);
        Assert.Contains((await h.Snapshot()).Transcript, e => e.Speaker == Speaker.Event && e.Text == "[they opened hint 3 themselves]");
        // A lesson has no room to tell.
        var lesson = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Learn);
        await lesson.Engine.SetHintObserver(told.Add);
        await lesson.Engine.OnActor(e => e.HandleNotebook(Fixtures.Notebook(hint: new Notebook.HintAdvice(levelGiven: 1, due: false, nextLevel: 2, wording: null))));
        Assert.Equal([2], told.Levels);
    }

    // MARK: What help holds back

    internal static BoardData Board => new(new JSONValue.Object(new Dictionary<string, JSONValue>
    {
        ["has"] = new JSONValue.Object(new() { ["tests"] = true, ["figures"] = true }),
        ["runs"] = new JSONValue.Array(
        [
            new JSONValue.Object(new() { ["solution"] = "seen-set", ["test"] = "ex1" }),
            new JSONValue.Object(new() { ["solution"] = "all-pairs", ["test"] = "ex1", ["wrong"] = true }),
        ]),
        ["figures"] = new JSONValue.Array(
        [
            new JSONValue.Object(new()
            {
                ["id"] = "pairs",
                ["groups"] = new JSONValue.Array(["input", "seen", "answer"]),
                ["roles"] = new JSONValue.Array(
                [
                    new JSONValue.Array(["input", "example", JSONValue.NullValue]), new JSONValue.Array(["seen", "setup", JSONValue.NullValue]),
                    new JSONValue.Array(["answer", "answer", JSONValue.NullValue]),
                ]),
            }),
        ]),
    }));

    [Fact]
    public async Task UntilTheSolutionIsShownTheReferenceAndAnswersStayOffTheBoard()
    {
        var h = HarnessFor(Seed(), board: Board);
        await h.Engine.Start();
        Assert.Equal(BoardRoom.Help, await h.Read(e => e.BoardRoom));
        var engine = h.Engine;
        Assert.NotNull(await engine.Read(e => e.HelpWithholds("run seen-set")));
        Assert.NotNull(await engine.Read(e => e.HelpWithholds("run seen-set on ex1")));
        Assert.Null(await engine.Read(e => e.HelpWithholds("run yours")));
        Assert.Null(await engine.Read(e => e.HelpWithholds("run all-pairs")));  // a wrong idea may go up
        Assert.NotNull(await engine.Read(e => e.HelpWithholds("try ex1")));  // nothing of theirs is on the board
        Assert.Null(await engine.Read(e => e.HelpWithholds("show pairs")));  // the first group is an example
        Assert.NotNull(await engine.Read(e => e.HelpWithholds("show pairs:all")));
        Assert.NotNull(await engine.Read(e => e.HelpWithholds("show pairs:seen")));
        Assert.NotNull(await engine.Read(e => e.HelpWithholds("add pairs:answer")));
        Assert.Null(await engine.Read(e => e.HelpWithholds("point pairs:1")));
        var context = new OutputFilter.Context(Phase.Coding, hintLevelReached: 0);
        Assert.True(await engine.Read(e => e.OutputFilter.Leaks("Keep them in a hash set.", context)));

        await engine.SolutionShown();
        Assert.Equal(BoardRoom.Lesson, await engine.Read(e => e.BoardRoom));
        Assert.Null(await engine.Read(e => e.HelpWithholds("run seen-set")));
        Assert.Null(await engine.Read(e => e.HelpWithholds("show pairs:all")));
        Assert.Null(await engine.Read(e => e.HelpWithholds("try ex1")));
        Assert.False(await engine.Read(e => e.OutputFilter.Leaks("Keep them in a hash set.", context)));
        Assert.Contains((await h.Snapshot()).Transcript, e => e.Speaker == Speaker.Event && e.Text == "[they opened the solution]");
        Assert.Contains("Solution: they have opened it.", await engine.Read(e => e.TurnState([]).Render()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ASolutionShownBeforeTheJoinHoldsNothingBack()
    {
        var h = HarnessFor(Seed(solutionShownAt: 200), board: Board);
        await h.Engine.Start();
        Assert.Equal(BoardRoom.Lesson, await h.Read(e => e.BoardRoom));
        Assert.Null(await h.Read(e => e.HelpWithholds("run seen-set")));
        Assert.False(await h.Read(e => e.OutputFilter.Leaks("Keep them in a hash set.", new OutputFilter.Context(Phase.Coding))));
    }

    // MARK: The help room

    /// A help room has a lesson's rights but try, which tries a run of the reference with no run of theirs up, and draw, the drawer
    /// being a lesson's (`formats/cues.json` rights.verbs, 20 Nov); once the solution is shown the room is a lesson and has both.
    [Fact]
    public void TheHelpRoomHasALessonsRightsAndOpensThePageAsALesson()
    {
        Assert.True(CueRights.Room(SessionPurpose.Help) == BoardRoom.Help && CueRights.Room(SessionPurpose.Learn) == BoardRoom.Lesson);
        var every = new BoardHas(tests: true, estimates: true, figures: true, stages: true);
        foreach (var has in new[] { new BoardHas(), new BoardHas(tests: true), new BoardHas(estimates: true), every })
        {
            Assert.True(CueReader.Rights(BoardRoom.Help, has).SetEquals(CueReader.Rights(BoardRoom.Lesson, has).Where(v => v != "try" && v != "draw")));
        }
        Assert.True(BoardRoom.Help.LimitsKey == "lesson" && BoardRoom.Help.PageRoom == BoardRoom.Lesson && BoardRoom.Interview.PageRoom == BoardRoom.Interview);
        var open = Assert.IsType<BoardRequest.OpType.Open>(BoardRequest.OpenOp(BoardRoom.Help,
            new BoardData(new JSONValue.Object([]), runs: [new JSONValue.Object([])])));
        Assert.True(open.Room == BoardRoom.Lesson && open.Runs?.Count == 1);
        // The sheet names its room, and help's words say what it holds back.
        var sheet = new SessionSheet(new SheetFacts(Board.Facts), BoardRoom.Help, ClientInfo.Current.Verbs).Text;
        Assert.True(sheet.Contains("Room: help.", StringComparison.Ordinal) && sheet.Contains("only its example groups go up", StringComparison.Ordinal));
        var config = new InterviewConfig(Fixtures.Dossier, mode: IOMode.Text, purpose: SessionPurpose.Help, board: Board) { Help = Seed() };
        Assert.True(config.IsLearning && config.IsHelp && config.DrawingPolicy == BoardDrawingPolicy.Teaching);
        Assert.Contains("Room: help.", TalkerPrompt.BoardNote(config), StringComparison.Ordinal);
    }

    [Fact]
    public void AHelpConfigRoundTripsAndAnOlderOneHasNone()
    {
        var config = new InterviewConfig(Fixtures.Dossier, purpose: SessionPurpose.Help)
        {
            Help = Seed(runs: [FailingRun], hints: [new HelpSeed.HintShown(1, 60)]),
        };
        var back = JsonSerializer.Deserialize(JsonSerializer.Serialize(config, CoreJson.Default.InterviewConfig), CoreJson.Default.InterviewConfig)!;
        // A record compares its lists by reference, and a dossier's saved form is a property of itself: compare what each writes.
        Assert.Equal(JsonSerializer.Serialize(config, CoreJson.Default.InterviewConfig), JsonSerializer.Serialize(back, CoreJson.Default.InterviewConfig));
        Assert.Equal(SessionPurpose.Help, back.Purpose);
        var plain = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new InterviewConfig(Fixtures.Dossier), CoreJson.Default.InterviewConfig));
        Assert.Null(plain["help"]);
        var bare = JsonSerializer.Deserialize("""{"code": "x = 1"}""", CoreJson.Default.HelpSeed)!;
        Assert.Equivalent(new HelpSeed(code: "x = 1"), bare, strict: true);
    }

    // MARK: The seeded run, the ladder's top, wrap-up, and the rest of the review's findings

    /// The attempt's last run isn't re-recorded in the session's runs (the thinker and the report would count it twice), but the
    /// engine reads it as the last run: for `try ... yours`, for the phase guards' failing-code check and for the talker's state.
    [Fact]
    public async Task TheSeededRunIsTheLastRunWithoutBeingRecordedTwice()
    {
        var h = HarnessFor(Seed(runs: [FailingRun]));
        await h.Engine.Start();
        Assert.True(await h.Read(e => e.TestRuns.Count == 0));
        var yours = await h.Read(e => e.LastCodeRun);
        Assert.True(yours?.Code == Fixtures.Solution && yours?.Language == Fixtures.PassingRun.Language);
        var facts = await h.Read(e => e.PhaseFacts());
        Assert.True(facts.LastRunIsOfCurrentCode && facts.CurrentCodeFails, "moving on is guarded while their code fails");
        // Once they run again in the session, that run is the last one.
        await h.Engine.RecordRunForTest(Fixtures.AllPassRun);
        Assert.Equivalent(Fixtures.AllPassRun, (await h.Read(e => e.LastRunRecord))?.Result, strict: true);
        // Code changed since the seed's run: not the current code's run.
        var edited = HarnessFor(Seed(code: Fixtures.Solution + "\n# more", runs: [FailingRun]));
        await edited.Engine.Start();
        Assert.False((await edited.Read(e => e.PhaseFacts())).LastRunIsOfCurrentCode);
        Assert.Equal(Fixtures.Solution, (await edited.Read(e => e.LastCodeRun))?.Code);
    }

    [Fact]
    public void EveryFormatsLessonTakesHelpsSlots()
    {
        foreach (var dossier in new[] { Fixtures.Dossier, Fixtures.DesignDossier, Fixtures.MlDossier, Fixtures.BuildDossier() })
        {
            var config = new InterviewConfig(dossier, mode: IOMode.Text, purpose: SessionPurpose.Help) { Help = Seed() };
            Assert.Contains("# Joining their attempt", new TalkerPrompt(config).SystemPrompt, StringComparison.Ordinal);
            Assert.Contains("This session joined their own practice partway", new ThinkerSession(config).SystemPrompt, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task TheTechniqueStaysHeldThroughHelpsWrapUpUntilTheSolutionIsShown()
    {
        var h = HarnessFor(Seed());
        await h.Engine.Start();
        await h.Engine.MoveForTest(Phase.WrapUp);
        var sentence = "Keep them in a hash set.";
        var context = await h.Read(e => e.FilterContext([]));
        Assert.True(await h.Read(e => e.OutputFilter.Leaks(sentence, context)));
        await h.Engine.SolutionShown();
        context = await h.Read(e => e.FilterContext([]));
        Assert.False(await h.Read(e => e.OutputFilter.Leaks(sentence, context)));
        // A session that isn't help lifts the hold at wrap-up, as before.
        Assert.False(new OutputFilter(Fixtures.Dossier).Leaks(sentence, new OutputFilter.Context(Phase.WrapUp)));
    }

    [Fact]
    public async Task AFigureWithNoGroupsDoesNotTrapAShowOrAdd()
    {
        var empty = new BoardData(new JSONValue.Object(new Dictionary<string, JSONValue>
        {
            ["has"] = new JSONValue.Object(new() { ["figures"] = true }),
            ["figures"] = new JSONValue.Array([new JSONValue.Object(new() { ["id"] = "bare", ["groups"] = new JSONValue.Array([]) })]),
        }));
        var h = HarnessFor(Seed(), board: empty);
        await h.Engine.Start();
        Assert.Null(await h.Read(e => e.HelpWithholds("show bare:x")));
        Assert.Null(await h.Read(e => e.HelpWithholds("add bare:x")));
        Assert.Equal([], InterviewEngine.GroupsThrough("b", []));
        Assert.Equal(["a", "b"], InterviewEngine.GroupsThrough("b", ["a", "b", "c"]));
        Assert.Equal(["a", "b", "c"], InterviewEngine.GroupsThrough("zz", ["a", "b", "c"]));
    }

    /// The solution shown after the join widens the rights, frees the technique's words, wakes the thinker once and is told once.
    [Fact]
    public async Task TheSolutionShownAfterTheJoinWidensTheRightsAndFreesTheWords()
    {
        var h = HarnessFor(Seed(), board: Board);
        await h.Engine.Start();
        var context = new OutputFilter.Context(Phase.Coding);
        Assert.Equal(BoardRoom.Help, await h.Read(e => e.BoardRoom));
        Assert.True(await h.Read(e => e.HelpHoldsBack));
        Assert.True(await h.Read(e => e.OutputFilter.Leaks("Keep them in a hash set.", context)));
        await h.Engine.SolutionShown();
        Assert.Equal(BoardRoom.Lesson, await h.Read(e => e.BoardRoom));
        Assert.False(await h.Read(e => e.HelpHoldsBack));
        Assert.False(await h.Read(e => e.OutputFilter.Leaks("Keep them in a hash set.", context)));
        // Said again, nothing changes and nothing is told twice.
        await h.Engine.SolutionShown();
        var events = (await h.Snapshot()).Transcript.Where(e => e.Text == "[they opened the solution]").ToList();
        Assert.Single(events);
    }

    [Fact]
    public async Task TheLadderStopsAtItsTopWhoeverRaisesIt()
    {
        var told = new HintsTold();
        var h = HarnessFor(Seed());
        await h.Engine.SetHintObserver(told.Add);
        await h.Engine.Start();
        await h.Engine.HintShown(level: 9);
        Assert.True((await h.Snapshot()).HintLevelGiven == 3, "the fixture's ladder has three rungs");
        Assert.Contains((await h.Snapshot()).Transcript, e => e.Text == "[they opened hint 3 themselves]");
        var other = HarnessFor(Seed());
        await other.Engine.SetHintObserver(told.Add);
        await other.Engine.Start();
        await other.Engine.OnActor(e => e.HandleNotebook(Fixtures.Notebook(hint: new Notebook.HintAdvice(levelGiven: 7, due: false, nextLevel: null, wording: null))));
        Assert.Equal(3, (await other.Snapshot()).HintLevelGiven);
        Assert.Equal([3], told.Levels);
    }

    /// The observer fires on the thinker's path: a hint the second mentor's notes say the teacher gave.
    [Fact]
    public async Task TheObserverHearsAHintTheThinkerSaysWasGiven()
    {
        var h = HarnessFor(Seed(hints: [new HelpSeed.HintShown(level: 1, at: 100)]));
        var told = new HintsTold();
        await h.Engine.SetHintObserver(told.Add);
        await h.Engine.Start();
        await h.Engine.OnActor(e => e.HandleNotebook(Fixtures.Notebook(hint: new Notebook.HintAdvice(levelGiven: 2, due: false, nextLevel: 3, wording: null))));
        Assert.Equal([2], told.Levels);
        Assert.Equal(2, (await h.Snapshot()).HintLevelGiven);
    }

    [Fact]
    public async Task AHelpOpenerThatHitTheTokenLimitFallsBackToHelpsOwnLine()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings(), starterCode: Fixtures.PythonStarter, purpose: SessionPurpose.Help, help: Seed());
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("[NOTE: look at their code and say what you see", stopReason: ChatCompletion.StopReasonType.MaxTokens));
        await h.Engine.Start();
        await Fakes.Eventually("the opener", async () => (await InterviewerLines(h)).FirstOrDefault() is not null);
        var lines = await InterviewerLines(h);
        Assert.Equal(new EngineSettings().Lines.HelpFallback, lines.First());
        Assert.NotEqual(new EngineSettings().Lines.IntroFallback, lines.First());
        Assert.Contains(new EngineSettings().Lines.HelpFallback, new EngineSettings().Lines.All);
    }
}

/// Swift's `Mutex<[Int]>` the tests' hint observers append to.
internal sealed class HintsTold
{
    private readonly Lock gate = new();
    private readonly List<int> levels = [];

    public void Add(int level) { lock (gate) levels.Add(level); }

    public List<int> Levels { get { lock (gate) return [.. levels]; } }
}
