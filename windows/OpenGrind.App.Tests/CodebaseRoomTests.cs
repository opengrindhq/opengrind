using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

// Twin of mac/Tests/OpenGrindAppTests/CodebaseRoomTests.swift, for what doesn't need the room's `PracticeModel` (the editor's page, the board
// and the app's windows), which this project can't compile: the output's words, the room's rows, the session's work log and the assistant. The
// Mac's tests that press Run, Finish and a language's menu through the model (`opensEditsPastesAndCopiesReachTheWorkLog`, `openingFilesIsNotWork...`,
// `finishJudgesEveryTest...`) drive the session here instead, and the model's own parts are checked in the VM's tour.

/// The Codebase room's fixture: a question with a hidden test in two phases and a large one, a runner that fails every hidden test and prints
/// what it must never show, and a room over a session.
internal static class Codebase
{
    public static CodebaseQuestion Question()
    {
        var dossier = new ProblemDossier(
            id: "cb-fixture", title: "Fixture", difficulty: Difficulty.Medium, topics: [], statement: "The brief.", examples: [], constraints: [],
            signature: new Signature.Design(new DesignSignature("Sheet", [], [])), clarifications: [], solutionLadder: [],
            wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [],
            interviewerNotes: "", provenance: "test fixture");
        static JSONValue S(string text) => new JSONValue.String(text);
        dossier = dossier with
        {
            Tests =
            [
                new TestCase("fix-example", [new JSONValue.Int(1)], S("one"), visible: true, stage: "fix"),
                new TestCase("fix-column-zz-narrow-edge", [S("SECRET-INPUT")], S("SECRET-EXPECTED"), visible: false, note: "SECRET-NOTE", stage: "fix"),
                new TestCase("build-example", [new JSONValue.Int(2)], S("two"), visible: true, stage: "build"),
                new TestCase("scale-example", [new JSONValue.Int(3)], S("three"), visible: true, stage: "scale"),
                new TestCase("scale-ladder-of-diamonds", [new JSONValue.Int(3)], S("big"), visible: false, stage: "scale", timeMs: new TestTimeLimit.All(4000)),
                new TestCase("scale-empty-sheet-edge", [S("SECRET-SCALE-INPUT")], S("x"), visible: false, stage: "scale"),
            ],
            Examples =
            [
                new Example("1", "\"one\"") { Stage = "fix" },
                new Example("2", "\"two\"") { Stage = "build" },
                new Example("3", "\"three\"") { Stage = "scale" },
            ],
        };
        return new CodebaseQuestion(
            id: "cb-fixture", title: "Fixture", summary: "", difficulty: Difficulty.Medium, track: "projects", topic: "engines", statement: "The brief.",
            formats: [CodebaseFormat.InheritedProject, CodebaseFormat.OnYourOwn],
            phases:
            [
                new CodebasePhase("fix", "Fix the bugs", CodebasePhaseKind.Fix, "Fix them."),
                new CodebasePhase("build", "Build it", CodebasePhaseKind.Build, "Build it."),
                new CodebasePhase("scale", "Scale it", CodebasePhaseKind.Scale, "Make it fast."),
            ],
            start: new()
            {
                [CodeLanguage.Python] = new BuildProject(CodeLanguage.Python,
                    new() { ["solution.py"] = "import pkg\n", ["pkg/a.py"] = "x = 1\n", ["pkg/sheet.py"] = "class Sheet:\n    pass\n" }, "solution.py"),
            },
            explain: [], methodPhases: [], dossier: dossier, testsMissing: false);
    }

    /// A room over a session of the fixture, as `PracticeModel` makes one.
    public static (CodebaseRoom Room, CodebaseSession Session) Room(CodebaseFormat format, ICodeRunner? runner = null, CodebaseQuestion? question = null)
    {
        var assistant = format.WithAI ? CodebaseDemoAssistant.Make(format, ScriptedChatModel.Pacing.Instant) : null;
        var session = new CodebaseSession(question ?? Question(), format, CodeLanguage.Python, runner ?? new FailingHiddenRunner(), new ManualClock(), assistant);
        return (new CodebaseRoom(session), session);
    }

    /// Runs until every phase is open (three runs with the stand-in runner), and returns each run.
    public static async Task<List<CodebaseRun>> RunToTheEnd(CodebaseSession session)
    {
        var runs = new List<CodebaseRun>();
        for (var i = 0; i < 3; i++)
        {
            if (await session.Run() is { } run) runs.Add(run);
        }
        return runs;
    }
}

/// Passes the examples, fails every hidden test, and prints in each.
internal sealed class FailingHiddenRunner : ICodeRunner
{
    public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python]);

    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests)
    {
        var cases = tests.Select(test =>
        {
            var result = new CaseResult(test.Id, passed: test.Visible, visible: test.Visible, args: test.Args, expected: test.Expected,
                actual: test.Visible ? test.Expected : new JSONValue.String("SECRET-ACTUAL"))
            {
                Stdout = $"printed by {test.Id} {string.Join(",", test.Args)}",
            };
            if (!test.Visible) result.Error = "SECRET-ERROR";
            return result;
        }).ToList();
        return Task.FromResult(new RunResult(cases.All(c => c.Passed) ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, language, cases, wallTimeMs: 3));
    }
}

public class CodebaseRoomTests
{
    [Fact]
    public async Task TheOutputNeverShowsWhatAHiddenTestHeld()
    {
        var (room, session) = Codebase.Room(CodebaseFormat.OnYourOwn);
        var runs = await Codebase.RunToTheEnd(session);
        Assert.True(runs.Count == 3 && session.Progress.Open.Count == 3);
        var rows = runs.SelectMany(run => CodebaseRoom.Rows(run, room.Question, CodeLanguage.Python)).ToList();
        Assert.DoesNotContain(rows.SelectMany(r => r.Tests), t => t.Kind == CodebaseOutputRow.Test.KindType.Hidden); // a run of the round has no hidden test to show
        var large = rows.SelectMany(r => r.Tests).First(t => t.Kind == CodebaseOutputRow.Test.KindType.Large);
        Assert.True(large.Name == "Large test 1" && !large.Passed && large.Example is null && large.Actual is null && large.Error is null);
        var shown = string.Join(" ", rows.SelectMany(r => r.Tests).Select(t => t.ToString())) + string.Join(" ", runs.Select(CodebaseRoom.Printed));
        foreach (var secret in new[] { "SECRET-INPUT", "SECRET-EXPECTED", "SECRET-NOTE", "SECRET-ACTUAL", "SECRET-ERROR", "SECRET-SCALE", "fix-column-zz", "ladder-of-diamonds", "empty-sheet-edge" })
            Assert.DoesNotContain(secret, shown);
        // The example's own values are the room's to show.
        Assert.Equal("\"one\"", rows.SelectMany(r => r.Tests).First(t => t.Id == "fix-example").Example?.Output);
        Assert.Contains("fix-example", CodebaseRoom.Printed(runs[0]));
    }

    /// What the output view itself draws: no hidden test is counted or named before Finish, and a large test is its number and its time. The
    /// work log's run lines count only what each run judged.
    [Fact]
    public async Task TheOutputViewAndTheWorkLogCountNoHiddenTest()
    {
        var (room, session) = Codebase.Room(CodebaseFormat.OnYourOwn);
        var runs = await Codebase.RunToTheEnd(session);
        var text = string.Join("\n", runs.SelectMany(run => CodebaseOutput.DrawnText(room, run)));
        Assert.False(text.Contains("Hidden") || text.Contains("hidden test"), text);
        Assert.Contains("Large test 1 · ", text);
        foreach (var secret in new[] { "fix-column-zz", "ladder-of-diamonds", "empty-sheet-edge", "SECRET" }) Assert.DoesNotContain(secret, text);
        var counts = session.Log.Lines.Select(l => l.Action).OfType<CodebaseAction.Run>().Select(r => r.Of).ToList();
        Assert.Equal([1, 2, 4], counts); // examples, then the scale phase's large test; never a hidden one
        var log = session.Log.JsonLines();
        Assert.DoesNotContain("column-zz", log);
        Assert.DoesNotContain("empty-sheet", log);
    }

    [Fact]
    public async Task FinishJudgesEveryTestAndHistoryShowsCountsPerPhase()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var (room, session) = Codebase.Room(CodebaseFormat.OnYourOwn);
        await Codebase.RunToTheEnd(session);
        Assert.Null(session.Verdict);
        // What `PracticeModel.Finish` does for a Codebase room: the judge, then the attempt saved as History keeps every practice.
        await session.Finish();
        var verdict = session.Verdict!;
        Assert.Equal(room.Question.Dossier.Tests.Select(t => t.Id).ToHashSet(), verdict.Dossier.Tests.Select(t => t.Id).ToHashSet()); // Finish judged every test
        var directory = store.SaveCodebasePractice(session.Attempt(), room.Question, DateTimeOffset.UtcNow, null, null, new OpenGrindSettings());
        var saved = store.Load(directory.Id).Directory.ReadCodebase()!;
        Assert.Equal(["build"], saved.PhasesPassed); // the verdict's phases: fix and scale each failed a held-back test
        Assert.False(session.IsJudgedDone); // a Finish not all done shows no solve card
        var lines = CodebaseVerdictSection.Lines(saved);
        Assert.Equal(
        [
            "Fix the bugs: not passed · examples 1 of 1 · hidden tests 0 of 1",
            "Build it: passed · examples 1 of 1",
            "Scale it: not passed · examples 1 of 1 · hidden tests 0 of 1 · large tests 0 of 1",
        ], lines);
        foreach (var secret in new[] { "column-zz", "ladder", "empty-sheet", "SECRET" }) Assert.DoesNotContain(secret, string.Join("", lines));
        Assert.False(store.Load(directory.Id).Entry.Practice?.FinalTally?.PassedEveryTest);
    }

    [Fact]
    public void TheRoomOpensOnTheFileThatHoldsTheClass()
    {
        var (room, _) = Codebase.Room(CodebaseFormat.OnYourOwn);
        Assert.Equal("pkg/sheet.py", room.Files.ActiveFile);
    }

    [Fact]
    public void OpeningFilesIsNotWorkAndARenameIsOneLine()
    {
        var (room, session) = Codebase.Room(CodebaseFormat.OnYourOwn);
        session.Open("pkg/a.py");
        Assert.False(room.HasWork); // reading isn't worth a History row
        session.Rename("pkg/a.py", "pkg/b.py");
        Assert.Equal(new CodebaseAction.Rename("pkg/a.py", "pkg/b.py"), session.Log.Lines.Last().Action);
        Assert.True(room.HasWork);
    }

    [Fact]
    public void RevertingAFileAsksFirstAndIsAnEditInTheWorkLog()
    {
        var (room, session) = Codebase.Room(CodebaseFormat.OnYourOwn);
        session.Edit("pkg/a.py", "x = 2\n");
        session.Edit("pkg/b.py", "y = 1\n");
        session.Remove("pkg/sheet.py");
        Assert.Equal("x = 1\n", room.Start["pkg/a.py"]); // the room keeps the start, though the session changes its files in place
        var changes = new ProjectChanges(room.Start, session.Project.Files, session.Project.Entry);
        Assert.Equal(["pkg/a.py", "pkg/b.py", "pkg/sheet.py"], changes.Files.Select(f => f.Path));
        Assert.True(changes.Status("pkg/sheet.py") == ProjectChanges.File.StatusType.Removed && changes.Touches("pkg"));
        var question = new RevertQuestion("pkg/a.py", ProjectChanges.File.StatusType.Changed);
        Assert.Equal(("Revert a.py?", "Revert"), (question.Title, question.Action)); // Revert asks first
        // A new file's Revert deletes it and says so.
        Assert.Contains("your edits in it are lost", new RevertQuestion("pkg/b.py", ProjectChanges.File.StatusType.Added).Message);
        Assert.Equal(new ProjectRevert.SetText("x = 1\n"), ProjectRevert.Plan("pkg/a.py", room.Start, session.Project.Files, session.Project.Entry, session.ReadOnly));
        session.Edit("pkg/a.py", "x = 1\n");
        Assert.Equal(new CodebaseAction.Edit("pkg/a.py", 1, 1), session.Log.Lines.Last().Action);
        Assert.Equal(new ProjectRevert.Restore("class Sheet:\n    pass\n"),
            ProjectRevert.Plan("pkg/sheet.py", room.Start, session.Project.Files, session.Project.Entry, session.ReadOnly));
        Assert.Equal(new ProjectRevert.Delete(), ProjectRevert.Plan("pkg/b.py", room.Start, session.Project.Files, session.Project.Entry, session.ReadOnly));
        Assert.Null(ProjectRevert.Plan("pkg/a.py", room.Start, session.Project.Files, session.Project.Entry, session.ReadOnly)); // nothing left to revert
    }

    [Fact]
    public async Task RunningWithoutTheHiddenTestsSaysSo()
    {
        var question = Codebase.Question();
        question.TestsMissing = true;
        question.Dossier = question.Dossier with { Tests = question.Dossier.Tests.Where(t => t.Visible).ToList() };
        var (room, session) = Codebase.Room(CodebaseFormat.OnYourOwn, question: question);
        await session.Run();
        Assert.Contains("The hidden and large tests aren't downloaded yet", string.Join("", CodebaseOutput.DrawnText(room, session.LastRun!)));
        Assert.Null(await session.Finish()); // Finish can't judge without them
    }

    [Fact]
    public void TheTestsViewShowsOnlyTheOpenPhasesExamples()
    {
        var (room, _) = Codebase.Room(CodebaseFormat.OnYourOwn);
        Assert.Equal(["\"one\""], room.VisibleExamples.Select(e => e.Output));
        Assert.DoesNotContain("Build it", CodebaseTaskContent.Markdown(room));
    }

    [Fact]
    public async Task OpensEditsPastesAndCopiesReachTheWorkLog()
    {
        var (room, session) = Codebase.Room(CodebaseFormat.InheritedProject);
        session.Open("pkg/a.py");
        session.Edit("pkg/a.py", "x = 2\n");
        room.Prompt = "What does a.py do?";
        await session.Ask(room.Prompt, room.Context.Attachments("pkg/a.py", null, session.Project));
        var turn = session.Chat.Last();
        session.Copy(turn.Id, 0);
        var block = turn.Reply.CodeBlocks[0];
        session.Paste(block, "pkg/a.py", "x = 2\n" + block);
        // The open file goes with the prompt, and the demo assistant searches once before it answers.
        Assert.Equal(["open", "edit", "prompt", "attach", "lookup", "reply", "copy", "paste"], session.Log.Lines.Select(l => l.Action.Kind));
        Assert.Equal(new CodebaseAction.Attach(3, CodebaseAttached.KindType.File, "pkg/a.py", 1), session.Log.Lines[3].Action);
        var paste = Assert.IsType<CodebaseAction.Paste>(session.Log.Lines.Last().Action);
        Assert.Equal(turn.ReplyLine, paste.Reply);
        Assert.Equal("x = 2\n" + block, session.Project.Files["pkg/a.py"]);
    }

    /// The model's part (the tree and tabs following) is checked in the VM's tour; here, what it does with the session, the history and the list.
    [Fact]
    public void DefinitionsUsagesAndBackMoveTheRoom()
    {
        var (_, session) = Codebase.Room(CodebaseFormat.InheritedProject);
        var navigation = new NavigationHistory();
        session.Open("solution.py");
        navigation.Jumped(new CodePlace("solution.py", 1, 7), new CodePlace("pkg/sheet.py", 1, 6));
        session.Open("pkg/sheet.py");
        Assert.Equal(new CodebaseAction.Open("pkg/sheet.py"), session.Log.Lines.Last().Action);
        Assert.Equal([new CodePlace("solution.py", 1, 7)], navigation.Back);
        var usages = ProjectSearch.Usages([new("solution.py", 1, 7, 5, "import Sheet")]);
        Assert.Equal("1 usage in 1 file", usages.UsageSummary);
        Assert.Equal("solution.py", navigation.GoBack(new CodePlace("pkg/sheet.py", 1, 6))?.Path);
        Assert.True(navigation.CanGoForward);
        Assert.Equal("pkg/sheet.py", navigation.GoForward(new CodePlace("solution.py", 1, 7))?.Path);
    }

    [Fact]
    public void OnlyAWithAIRoomHasAnAssistant()
    {
        var (_, alone) = Codebase.Room(CodebaseFormat.OnYourOwn);
        Assert.Null(alone.Rights);
        Assert.Throws<CodebaseSessionError.NoAssistant>(() => alone.Ask("Help").GetAwaiter().GetResult());
        Assert.Empty(alone.Chat);
        // On your own never builds a model, and a With AI format won't start without one.
        Assert.NotNull(CodebaseDemoAssistant.Make(CodebaseFormat.InheritedProject, ScriptedChatModel.Pacing.Instant).Strong);
        Assert.Throws<CodebaseSessionError.AssistantMissing>(() => new CodebaseSession(Codebase.Question(), CodebaseFormat.InheritedProject, CodeLanguage.Python, new FailingHiddenRunner()));
    }

    [Fact]
    public void AnAppRunsHeadlineSaysHowItEnded()
    {
        Assert.Equal("2 of 3 tests failed", CodebaseAppRun.Headline(RunResult.StatusType.Failed, 1, 3));
        Assert.Equal("All 3 tests passed", CodebaseAppRun.Headline(RunResult.StatusType.Passed, 3, 3));
        Assert.Equal("Didn't compile", CodebaseAppRun.Headline(RunResult.StatusType.CompileError, 0, 3));
        Assert.Equal("Timed out", CodebaseAppRun.Headline(RunResult.StatusType.Timeout, 1, 3));
    }

    [Fact]
    public void ATestsOutputDisclosureCountsItsLines()
    {
        Assert.Equal("Output (1 line)", CodebaseOutput.OutputLabel("one"));
        Assert.Equal("Output (2+ lines)", CodebaseOutput.OutputLabel("one\ntwo\n[… 3 more lines not shown]"));
        Assert.Equal("Output (2 lines)", CodebaseOutput.OutputLabel("one\ntwo"));
    }

    [Fact]
    public void AReplySplitsIntoProseAndNumberedBlocks()
    {
        var segments = CodebaseReplySegments.Split("Look:\n```python\na = 1\n```\nThen\n~~~\nb = 2\n~~~");
        Assert.Equal<CodebaseReplySegments>([new CodebaseReplySegments.Text("Look:"), new CodebaseReplySegments.Code("a = 1", 0), new CodebaseReplySegments.Text("Then"),
            new CodebaseReplySegments.Code("b = 2", 1)], segments);
    }

    // 27 Nov: two large tests failed on wrong answers, the room showed a time and a cross, and the person went after speed.
    [Fact]
    public async Task AFailedTestSaysWhyAndEachHasACopyThatNamesItsOwnInputAndOutput()
    {
        var (room, session) = Codebase.Room(CodebaseFormat.OnYourOwn);
        var runs = await Codebase.RunToTheEnd(session);
        var rows = runs.SelectMany(run => CodebaseRoom.Rows(run, room.Question, CodeLanguage.Python)).ToList();
        var large = rows.SelectMany(r => r.Tests).First(t => t.Kind == CodebaseOutputRow.Test.KindType.Large);
        Assert.Equal(CodebaseTestFailure.Wrong, large.Failure); // it returned a wrong answer: not a speed problem
        Assert.Equal("Large test 1 · wrong answer", CodebaseOutput.LargeLine(large));
        var slow = large with { Failure = CodebaseTestFailure.Slow, TimedOut = true, LimitMs = 4000 };
        Assert.Equal("Large test 1 · too slow · over 4.0 s", CodebaseOutput.LargeLine(slow));
        // How long it took goes beside the cause, so a wrong answer near the limit says so.
        var timed = large with { TimeMs = 3900, LimitMs = 4000 };
        Assert.Equal("Large test 1 · wrong answer · 3.9 s of 4.0 s", CodebaseOutput.LargeLine(timed));
        slow = slow with { TimeMs = 4600 };
        Assert.Equal("Large test 1 · too slow · 4.6 s, over 4.0 s", CodebaseOutput.LargeLine(slow));
        foreach (var (why, words) in new[] { (CodebaseTestFailure.Crashed, "crashed"), (CodebaseTestFailure.Memory, "out of memory") })
            Assert.Equal($"Large test 1 · {words}", CodebaseOutput.LargeLine(large with { Failure = why }));
        // A large test's Copy says how it ended and that its input is kept back; it never holds the input.
        Assert.StartsWith("Test: Large test 1\nResult: wrong answer\nInput: a large file the room keeps back; it is not shown", large.CopyText);
        Assert.DoesNotContain("SECRET", large.CopyText);
        // A failed example's Copy has its own labelled input, expected and actual: pasting one test's input beside another's output was a bug.
        var example = rows.SelectMany(r => r.Tests).First(t => t.Id == "fix-example");
        var failed = example with { Passed = false, Failure = CodebaseTestFailure.Wrong, Actual = "\"nine\"", ActualValue = new JSONValue.String("nine") };
        Assert.Equal("Test: fix-example\nResult: wrong answer\nInput: 1\nExpected: \"one\"\nActual: \"nine\"", CodebaseRoom.CopyText(failed));
        // Its Ask attaches the same labelled lines, under the test's name; a large test's input stays held back there too.
        Assert.Equal(new CodebaseFailureNote("fix-example", "Result: wrong answer\nInput: 1\nExpected: \"one\"\nActual: \"nine\""), CodebaseRoom.FailureNote(failed));
        Assert.DoesNotContain("SECRET", CodebaseRoom.FailureNote(large).Message);
        // Failing tests lead a phase's list; the passing ones follow.
        var row = new CodebaseOutputRow("p", "P", [example, large, failed]);
        Assert.Equal([large.Id, failed.Id], CodebaseOutput.Failing(row).Select(t => t.Id));
        Assert.Equal([example.Id], CodebaseOutput.PassedExamples(row).Select(t => t.Id));
    }

    [Fact]
    public void RunSaysWhyItIsOffWhileOnlyAnExplainPhaseIsOpen()
    {
        var question = Codebase.Question();
        question.Phases = [new CodebasePhase("explain", "Explain", CodebasePhaseKind.Explain, "Say what it does.\nThen more."), .. question.Phases];
        question.Explain = [.. Enumerable.Range(1, 3).Select(i => new CodebaseExplainQuestion($"q{i}", "explain", $"Question {i}?"))];
        var progress = new CodebaseProgress(question, CodebaseFormat.OnYourOwn);
        Assert.Empty(progress.OpenTestPhases);
        Assert.Equal("Submit your 3 answers to open step 2 and Run.", progress.RunLockedReason); // worded from step numbers, never from a phase's title
        Assert.Equal("opens in step 2", progress.RunLockedNote);
        Assert.Null(new CodebaseProgress(Codebase.Question(), CodebaseFormat.OnYourOwn).RunLockedReason); // with tests to run it says nothing
        Assert.Equal("Say what it does.", CodebaseTaskContent.FirstLine("Say what it does.\nThen more."));
    }

    // Continue is on the newest cut reply only, and off while a reply is on its way, including the moment before the session starts it.
    [Fact]
    public async Task ContinueIsOnTheNewestCutReplyAndOffWhileOneComes()
    {
        var (room, session) = Codebase.Room(CodebaseFormat.InheritedProject);
        await session.Ask("ok " + CodebaseDemoAssistant.LongAnswerPrompt);
        var cut = session.Chat.Last();
        Assert.True(cut.Cut == CodebaseChatTurn.CutType.Limit && room.OffersContinue(cut));
        room.IsContinuing = true;
        Assert.False(room.OffersContinue(cut)); // set the moment Continue is pressed, so a second click finds it
        room.IsContinuing = false;
        await session.Ask("and another thing");
        Assert.False(room.OffersContinue(session.Chat[0])); // an older reply has no Continue
    }

    [Fact]
    public async Task ACutReplyCarriesOnIntoTheSameReply()
    {
        var (_, session) = Codebase.Room(CodebaseFormat.InheritedProject);
        await session.Ask("ok " + CodebaseDemoAssistant.LongAnswerPrompt);
        var before = session.Chat.Last().Reply.Text;
        await session.ContinueReply();
        Assert.Single(session.Chat);
        Assert.StartsWith(before, session.Chat[0].Reply.Text);
        Assert.Null(session.Chat[0].Cut);
        Assert.Contains("Third, a formula that refers to itself", session.Chat[0].Reply.Text);
    }

    [Fact]
    public void TheQuestionsTabCountsDraftsAndTheBriefLeadsAgainWhenAPhaseOpens()
    {
        var question = Codebase.Question();
        question.Phases = [new CodebasePhase("explain", "Explain", CodebasePhaseKind.Explain, "Say what a.py does, and sheet.py."), .. question.Phases];
        question.Explain = [new CodebaseExplainQuestion("what", "explain", "What does it do?"), new CodebaseExplainQuestion("why", "explain", "Why?")];
        var (codebase, session) = Codebase.Room(CodebaseFormat.OnYourOwn, question: question);
        Assert.Equal(CodebaseTaskTab.Brief, codebase.TaskTab); // it opens on the brief
        Assert.True(codebase.AnswersDue && codebase.OpenQuestion == "what");
        Assert.Equal("Next: 2 questions about a.py and sheet.py", CodebaseTaskContent.NextCard(codebase)?.Title);
        codebase.ChooseTab(CodebaseTaskTab.Questions);
        codebase.SetDraft("what", "It counts. sheet.py 1");
        Assert.True(codebase.AnsweredCount == 1 && codebase.QuestionCount == 2); // a draft counts as answered
        Assert.Equal("Questions 1/2", CodebaseTaskContent.TabTitle(CodebaseTaskTab.Questions, codebase));
        Assert.Equal([new CodebaseLines("pkg/sheet.py", 1, 1)], codebase.Citations("what"));
        codebase.Selection = new CodebaseLines("pkg/a.py", 1, 1);
        Assert.True(codebase.CanCite && codebase.OpenQuestionNumber == 1);
        // Submit saves each in order; the last opens Fix, whose brief leads.
        codebase.SetDraft("why", "Because.");
        codebase.SubmitAnswers();
        Assert.Equal("fix", session.Progress.Current?.Id);
        Assert.Equal(CodebaseTaskTab.Brief, codebase.TaskTab); // a new phase's brief leads
        Assert.True(!codebase.AnswersDue && codebase.OpenQuestion is null);
        Assert.Equal("Your answers 2/2", CodebaseTaskContent.TabTitle(CodebaseTaskTab.Questions, codebase));
        Assert.Null(CodebaseTaskContent.NextCard(codebase));
    }

    [Fact]
    public void ALargeTestSaysItsTimeAgainstItsLimit()
    {
        var test = new CodebaseOutputRow.Test { Id = "scale-chain", Passed = true, TimeMs = 1400, LimitMs = 4000, TimedOut = false };
        Assert.Equal("1.4 s of 4.0 s", CodebaseOutput.Time(test));
        var slow = test with { TimedOut = true, Passed = false };
        Assert.Equal("ran out of time (4.0 s)", CodebaseOutput.Time(slow));
    }

    [Fact]
    public async Task AReplyIsUnreadUntilTheFullPanelShowsIt()
    {
        var (room, session) = Codebase.Room(CodebaseFormat.InheritedProject);
        Assert.False(room.HasUnread());
        // A reply still being written isn't unread yet: while it streams its turn is not finished.
        var asking = session.Ask("What does a.py do?");
        await asking;
        Assert.True(room.HasUnread());
        // Nothing showed it, so the hidden column's tile and the strip keep saying so.
        Assert.Equal("New reply", new CodebaseSideState(null, room).News);
        room.RepliesSeen();
        Assert.False(room.HasUnread());
        Assert.Null(new CodebaseSideState(null, room).News);
        // An Interview's interviewer lines count the same way, and what was seen stays seen.
        Assert.True(room.HasUnread(said: 2));
        room.SaidSeen(1);
        Assert.True(room.HasUnread(said: 2));
        room.SaidSeen(2);
        room.SaidSeen(1);
        Assert.False(room.HasUnread(said: 2));
    }

    [Fact]
    public void ExpectedAndGotPrintAlikeWithTheDifferenceMarked()
    {
        // A bug showed `expected [null, null, "2"]` against `got [null,null,"2"]`: two renderers.
        Assert.Equal("[null, null, \"2\"]", CodebaseRoom.Render(new JSONValue.Array([JSONValue.NullValue, JSONValue.NullValue, new JSONValue.String("2")])));
        var c = ValueComparison.Compare(new JSONValue.Array([JSONValue.NullValue, JSONValue.NullValue, new JSONValue.String("2")]),
            new JSONValue.Array([JSONValue.NullValue, JSONValue.NullValue, new JSONValue.String("#ERROR!")]));
        Assert.Equal("[null, null, \"2\"]", string.Concat(c.Expected.Select(p => p.Text)));
        Assert.Equal("[null, null, \"#ERROR!\"]", string.Concat(c.Got.Select(p => p.Text)));
        Assert.Equal(["\"2\""], c.Expected.Where(p => p.Differs).Select(p => p.Text));
        Assert.Equal(["\"#ERROR!\""], c.Got.Where(p => p.Differs).Select(p => p.Text));
        // A shorter list: the item it lacks is the difference.
        var shorter = ValueComparison.Compare(new JSONValue.Array([new JSONValue.Int(1), new JSONValue.Int(2)]), new JSONValue.Array([new JSONValue.Int(1)]));
        Assert.Equal(["2"], shorter.Expected.Where(p => p.Differs).Select(p => p.Text));
        Assert.True(shorter.Got.All(p => !p.Differs));
        // Anything but two lists differs whole, or not at all.
        Assert.Equal([new ValueComparison.Part("\"a\"")], ValueComparison.Compare(new JSONValue.String("a"), new JSONValue.String("a")).Got);
        Assert.Equal([new ValueComparison.Part("\"3\"", true)], ValueComparison.Compare(new JSONValue.Int(3), new JSONValue.String("3")).Got);
    }

    [Fact]
    public void SeenCountsOnlyGrowAndAReplySplitsProseFromCode()
    {
        var seen = new CodebaseSeen();
        Assert.False(seen.HasUnread(0, 0));
        seen = seen.Mark(replies: 3);
        Assert.True(!seen.HasUnread(3, 0) && seen.HasUnread(4, 0));
        var segments = CodebaseReplySegments.Split("```python\nprint(1)\n```\nHere is   a small\ncheck.");
        Assert.Equal(new CodebaseReplySegments.Code("print(1)", 0), segments.First());
        Assert.Equal(new CodebaseReplySegments.Text("Here is   a small\ncheck."), segments.Last());
    }
}

/// A folder that goes with the test, as `TemporaryDirectory` is on the Mac.
internal sealed class TemporaryFolder : IDisposable
{
    public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "opengrind-codebase-" + Guid.NewGuid().ToString("N"));

    public TemporaryFolder() => Directory.CreateDirectory(Path);

    public void Dispose()
    {
        try { Directory.Delete(Path, recursive: true); } catch { }
    }
}
