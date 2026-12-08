namespace OpenGrind.Core.Tests;

/// Help in an On your own Codebase room: the teacher joins at the room's work as it stands, holds each
/// bug's words and the later phases back as the Interview does, and climbs each bug's hint ladder one step at a time.
public class CodebaseHelpTests
{
    internal static ProblemDossier Dossier
    {
        get
        {
            var d = CodebaseInterviewTests.Dossier;
            d.CodebaseRound!.Format = CodebaseFormat.OnYourOwn;
            return d;
        }
    }

    internal static TestRunRecord FailingRun => new(at: 240, code: "=== sheet.py ===\nstart\n", result: Fixtures.PassingRun);

    internal static HelpSeed Seed(List<TestRunRecord>? runs = null, List<string>? open = null)
    {
        List<CodebaseWorkLogLine> log =
        [
            new CodebaseWorkLogLine(id: 1, at: 30_000, action: new CodebaseAction.Open("sheet.py")),
            new CodebaseWorkLogLine(id: 2, at: 240_000, action: new CodebaseAction.Run("fix", 1, 2)),
        ];
        return new HelpSeed("=== sheet.py ===\nstart\n", runs: runs ?? [FailingRun], openSeconds: 420, starter: "=== sheet.py ===\nstart\n",
                            codebase: new HelpSeed.CodebaseWork(log, open ?? ["fix"]));
    }

    /// A teacher whose every line is new, so the repetition guard drops none. The first line it says once help starts is the
    /// second of these, and so on: the ladder's tests word what the notes asked for after them.
    internal static readonly string[] TeacherLines =
    [
        "Your run fails the far example. What are you stuck on?", "What did that example expect back?",
        "Follow it through the code that reads names.", "What does it do with each letter?",
        "Is that the same letter you expected there?", "What would you change in that code?",
    ];

    /// (Swift's `harness(_:dossier:lines:)`; C# can't name a method after its return type.)
    internal static Harness HarnessFor(HelpSeed? seed = null, ProblemDossier? dossier = null, string[]? lines = null)
    {
        var said = lines ?? TeacherLines;
        return new Harness(mode: IOMode.Text, durationMinutes: 60, starterCode: "=== sheet.py ===\nstart\n",
                           talkerFallback: request => ScriptedChatModel.Reply.Text(said[Math.Min(said.Length - 1, request.Messages.Count / 2)]),
                           purpose: SessionPurpose.Help, dossier: dossier ?? Dossier, help: seed ?? Seed());
    }

    [Fact]
    public void TheTeachersPromptHoldsNoBugNoLaterPhaseNoKeyAndTheSecondMentorsHasTheLadder()
    {
        var config = new InterviewConfig(Dossier, durationMinutes: 60, mode: IOMode.Text, strictness: Strictness.Standard, purpose: SessionPurpose.Help);
        config.Help = Seed();
        var talker = new TalkerPrompt(config).SystemPrompt;
        foreach (var held in new[]
        {
            "column number", "ordering trick", "The letters lose a carry", "Work out only what changed", "Big sheets",
            "REFERENCE_LINE", "CHAPTER_TEXT", "The far one", "Show them the files", "Ask what they would change next",
        })
        {
            Assert.False(talker.Contains(held, StringComparison.Ordinal), $"the teacher's prompt holds {held}");
        }
        Assert.True(talker.Contains("Open for 7:00 before help was asked for.", StringComparison.Ordinal)
            && talker.Contains("They had opened sheet.py.", StringComparison.Ordinal));
        Assert.Contains("never give the fix", talker, StringComparison.Ordinal);
        Assert.Empty(PromptLibrary.Placeholders(talker));
        var thinker = new ThinkerSession(config).SystemPrompt;
        Assert.True(thinker.Contains("column number", StringComparison.Ordinal) && thinker.Contains("Big sheets", StringComparison.Ordinal)
            && thinker.Contains("CHAPTER_TEXT", StringComparison.Ordinal));
        Assert.Contains("# The hint ladder", thinker, StringComparison.Ordinal);
        // Only help in a Codebase room asks the notebook for the ladder.
        var schema = Notebook.Schema(SessionFormat.Codebase, ladder: true);
        Assert.NotNull(schema["properties"]?["ladder"]);
        Assert.Null(Notebook.Schema(SessionFormat.Codebase)["properties"]?["ladder"]);
    }

    [Fact]
    public async Task ItJoinsAtTheWorkWithTheRoomsOpenPhasesAndTheBugsItsRunsFound()
    {
        var h = HarnessFor(Seed(runs: [new TestRunRecord(at: 240, code: "x", result: Fixtures.AllPassRun)], open: ["fix", "build"]));
        await h.Engine.Start();
        await Fakes.Eventually("the first request", () => h.TalkerRequests.Count > 0);
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.Equal(["fix", "build"], await h.Read(e => e.CodebaseOpen.ToList()));
        Assert.Equal(["D1"], await h.Read(e => e.CodebaseFound.ToList()));
        var state = h.TalkerRequests[0].Messages.LastOrDefault(m => m.Role == ChatMessage.RoleType.System)?.Text ?? "";
        Assert.True(state.Contains("Work out only what changed", StringComparison.Ordinal) && !state.Contains("Big sheets", StringComparison.Ordinal));
        Assert.Contains("The solution: not in this room", state, StringComparison.Ordinal);
    }

    /// What the second mentor's notes said when each step was asked for: the teacher's next line is the one that gives it.
    internal static readonly Dictionary<int, string> Asks = new()
    {
        [1] = "Have them follow it through the code that reads names.",
        [2] = "Ask what the code does with each letter, whether it is the letter they expected, and what they would change in it.",
        [3] = "Say what goes wrong there and ask what they would change.",
    };

    internal const string Said = "I read that code twice and still don't see it.";

    /// Waits until the teacher has finished `count` lines.
    private static async Task TeacherLine(Harness h, int count) =>
        await Fakes.Eventually($"line {count}", async () =>
            (await h.Snapshot()).Transcript.Count(t => t.Speaker == Speaker.Interviewer && t.End is not null) >= count);

    private static Task TookLadder(Harness h, List<Notebook.LadderStep> steps, string? asked = null) =>
        h.Engine.OnActor(e => e.TakeLadder(steps, asked));

    private static Task<int?> LadderStep(Harness h, string bug) =>
        h.Read(e => e.CodebaseLadder.TryGetValue(bug, out var standing) ? (int?)standing.Step : null);

    private static Task<bool> Leaks(Harness h, string line) =>
        h.Read(e => e.OutputFilter.Leaks(line, e.FilterContext([])));

    private static async Task FirstLine(Harness h)
    {
        await h.Engine.Start();
        await Fakes.Eventually("the first line", async () =>
            (await h.Snapshot()).Transcript.Any(t => t.Speaker == Speaker.Interviewer && t.End is not null));
    }

    [Fact]
    public async Task ABugsWordsUnlockOnlyAtTheTopOfItsLadderOneStepAtATime()
    {
        var h = HarnessFor();
        await FirstLine(h);
        var line = "So what does the column number come to there?";
        Assert.True(await Leaks(h, line));
        // A jump is taken as one step.
        await TookLadder(h, [new Notebook.LadderStep("D1", 3)], Asks[1]);
        Assert.Equal(1, await LadderStep(h, "D1"));
        // No turn of theirs and no line of the teacher's since: the next step waits.
        await TookLadder(h, [new Notebook.LadderStep("D1", 2)], Asks[2]);
        Assert.Equal(1, await LadderStep(h, "D1"));
        foreach (var (n, step) in new[] { (2, 2), (3, 3) })
        {
            await h.Engine.CandidateTyped(Said);
            await TeacherLine(h, n);
            await TookLadder(h, [new Notebook.LadderStep("D1", step)], Asks[step]);
            Assert.Equal(step, await LadderStep(h, "D1"));
            var leaks = await Leaks(h, line);
            Assert.True(leaks == (step < 3), $"step {step}");
        }
        // A bug of a locked phase, or none planted, is ignored; the dossier's own words stay held.
        await TookLadder(h, [new Notebook.LadderStep("Z9", 1)]);
        Assert.Null(await LadderStep(h, "Z9"));
        Assert.True(await Leaks(h, "Did you try the ordering trick?"));
    }

    [Fact]
    public async Task TwoShortRepliesDontClimbTheLadderButARunOrAnEditBetweenStepsDoes()
    {
        var h = HarnessFor();
        await FirstLine(h);
        await TookLadder(h, [new Notebook.LadderStep("D1", 1)], Asks[1]);
        Assert.Equal(1, await LadderStep(h, "D1"));
        // "ok" and "yes" are not a try, whatever the teacher says in between.
        await h.Engine.CandidateTyped("ok");
        await TeacherLine(h, 2);
        await TookLadder(h, [new Notebook.LadderStep("D1", 2)], Asks[1]);
        Assert.Equal(1, await LadderStep(h, "D1"));
        await h.Engine.CandidateTyped("yes, go on");
        await TeacherLine(h, 3);
        await TookLadder(h, [new Notebook.LadderStep("D1", 3)], Asks[1]);
        Assert.True(await LadderStep(h, "D1") == 1, "two short replies don't climb");
        // A run since the step is a try.
        await h.Engine.CodebaseRan(Fixtures.PassingRun, Dossier, []);
        await TookLadder(h, [new Notebook.LadderStep("D1", 2)], Asks[2]);
        Assert.Equal(2, await LadderStep(h, "D1"));
        // An edit is one too, once the teacher has said a line since the step.
        await h.Engine.CandidateTyped("hm");
        await TeacherLine(h, 4);
        await TookLadder(h, [new Notebook.LadderStep("D1", 3)], Asks[3]);
        Assert.True(await LadderStep(h, "D1") == 2, "no try since the run");
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 3, at: 300_000, action: new CodebaseAction.Edit("sheet.py", 2, 1)));
        await TookLadder(h, [new Notebook.LadderStep("D1", 3)], Asks[3]);
        Assert.Equal(3, await LadderStep(h, "D1"));
    }

    [Fact]
    public async Task AStepCountsOnlyWhenTheTeachersLineIsTheOneThatGaveIt()
    {
        var h = HarnessFor(lines: ["Go on.", "Take your time with it.", "Sure, whenever you are ready.", "No rush at all here.",
                                    "Keep going, I am here.", "Whenever you like."]);
        await FirstLine(h);
        await TookLadder(h, [new Notebook.LadderStep("D1", 1)], Asks[1]);
        // They tried hard, and the teacher said something else: the step stays.
        await h.Engine.CandidateTyped(Said);
        await TeacherLine(h, 2);
        await h.Engine.CodebaseWork(new CodebaseWorkLogLine(id: 3, at: 300_000, action: new CodebaseAction.Edit("sheet.py", 2, 1)));
        await TookLadder(h, [new Notebook.LadderStep("D1", 2)], Asks[2]);
        Assert.Equal(1, await LadderStep(h, "D1"));
    }

    [Fact]
    public async Task OneBugClimbsAtATimeAndEachStepNeedsATryOfTheirsAndTheStepGivenByTheTeacher()
    {
        var d = Dossier;
        d.CodebaseRound!.Bugs.Add(new CodebaseHeldBack.Bug("D2", null, "The range stops short.", ["other"], ["far corner"], "fix"));
        d.NeverReveal.Add("far corner");
        var seed = Seed();
        seed.Runs = [];
        var h = HarnessFor(seed, d);
        await FirstLine(h);
        // Both listed: only the first starts.
        await TookLadder(h, [new Notebook.LadderStep("D1", 1), new Notebook.LadderStep("D2", 1)], Asks[1]);
        {
            var a = await LadderStep(h, "D1"); var b = await LadderStep(h, "D2");
            Assert.True(a == 1 && b is null);
        }
        // The teacher's earlier lines don't count, and lines of its own alone aren't enough.
        await TookLadder(h, [new Notebook.LadderStep("D1", 2)], Asks[2]);
        Assert.Equal(1, await LadderStep(h, "D1"));
        await h.Engine.CandidateTyped(Said);
        await TeacherLine(h, 2);
        await TookLadder(h, [new Notebook.LadderStep("D1", 2), new Notebook.LadderStep("D2", 1)], Asks[2]);
        {
            var a = await LadderStep(h, "D1"); var b = await LadderStep(h, "D2");
            Assert.True(a == 2 && b is null);
        }
        await h.Engine.CandidateTyped("I followed it through by hand and the letters look fine.");
        await TeacherLine(h, 3);
        await TookLadder(h, [new Notebook.LadderStep("D1", 3)], Asks[3]);
        Assert.Equal(3, await LadderStep(h, "D1"));
        // D1 at the top: D2 may start, and its words are still held.
        await TookLadder(h, [new Notebook.LadderStep("D2", 1)], Asks[1]);
        Assert.Equal(1, await LadderStep(h, "D2"));
        Assert.True(await Leaks(h, "Check the far corner."));
    }

    [Fact]
    public void TheSeedNoteNeverShowsAHiddenOrLargeTestsValues()
    {
        var run = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python,
        [
            new CaseResult("fix-example", passed: false, visible: true, args: [1], expected: "one", actual: "uno"),
            new CaseResult("fix-secret-edge", passed: false, visible: false, args: ["SECRET-INPUT"], expected: "SECRET-EXPECTED", actual: "SECRET-GOT"),
        ], wallTimeMs: 40);
        var shown = InterviewEngine.CodebaseAnonymous(run, DossierWithStages);
        var config = new InterviewConfig(Dossier, durationMinutes: 60, mode: IOMode.Text, strictness: Strictness.Standard, purpose: SessionPurpose.Help);
        config.Help = Seed(runs: [new TestRunRecord(at: 60, code: "x", result: shown)]);
        var note = TalkerPrompt.CodebaseAttemptNote(config);
        Assert.True(note.Contains("fix-example", StringComparison.Ordinal) && note.Contains("uno", StringComparison.Ordinal));
        foreach (var secret in new[] { "SECRET", "fix-secret-edge" })
            Assert.False(note.Contains(secret, StringComparison.Ordinal), secret);
    }

    internal static ProblemDossier DossierWithStages
    {
        get
        {
            var d = Dossier;
            d.Tests =
            [
                new TestCase("fix-example", [1], "one", visible: true, stage: "fix"),
                new TestCase("fix-secret-edge", ["SECRET-INPUT"], "SECRET-EXPECTED", visible: false, stage: "fix"),
            ];
            return d;
        }
    }

    [Fact]
    public async Task AFailingRunInHelpIsAnsweredAndNoCloseIsPushed()
    {
        var h = HarnessFor();
        await FirstLine(h);
        await h.Engine.CodebaseRan(Fixtures.PassingRun, Dossier, []);
        Assert.Equal(false, await h.Read(e => e.RunReaction?.Passed));
        Assert.False(await h.Read(e => e.PendingDirectives.Any(d => d is Directive.CodebaseAllPassed)));
        var text = new Directive.RanTests(Passed: false, Yours: false, Run: 1).TextFor(SessionFormat.Codebase);
        Assert.Contains("Don't name the bug or the fix", text, StringComparison.Ordinal);
    }
}
