using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

// Twin of mac/Tests/OpenGrindAppTests/CodebaseStepsTests.swift: the step bar's words, Run's wording, which button is filled, the "step is open" card
// and the kickoff's rows. Rules over `CodebaseProgress` and `CodebaseKickoffPlan`, tested without a room's views.

/// Passes every test it is given, hidden and large ones too, so a run can open every phase and finish them.
internal sealed class PassingRunner : ICodeRunner
{
    public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python]);

    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests)
    {
        var cases = tests.Select(test => new CaseResult(test.Id, passed: true, visible: test.Visible, args: test.Args, expected: test.Expected, actual: test.Expected)).ToList();
        return Task.FromResult(new RunResult(RunResult.StatusType.Passed, language, cases, wallTimeMs: 3));
    }
}

public class CodebaseStepsTests
{
    /// The room's fixture question with an explain phase of `asking` questions in front of its three test phases, each with the minutes a person
    /// would be told.
    private static CodebaseQuestion Question(int asking = 3)
    {
        var question = Codebase.Question();
        question.Phases =
        [
            new CodebasePhase("explain", "Explain the code", CodebasePhaseKind.Explain, "Before you change anything, say what the code does now.\nThen more.")
            {
                Minutes = new() { ["on-your-own"] = 10, ["code-reading"] = 10 },
            },
            .. question.Phases.Select(p => p with { Minutes = new() { ["on-your-own"] = 20 } }),
        ];
        question.Explain = [.. Enumerable.Range(1, asking).Select(i => new CodebaseExplainQuestion($"q{i}", "explain", $"Question {i}?"))];
        return question;
    }

    private static (int Passed, int Total) Examples(CodebasePhase phase) => (1, 3);

    [Fact]
    public void RunSaysWhyItIsOffFromStepNumbersNotFromATitle()
    {
        var progress = new CodebaseProgress(Question(), CodebaseFormat.OnYourOwn);
        Assert.Equal("Submit your 3 answers to open step 2 and Run.", progress.RunLockedReason);
        Assert.Equal("opens in step 2", progress.RunLockedNote);
        var one = new CodebaseProgress(Question(asking: 1), CodebaseFormat.OnYourOwn);
        Assert.Equal("Submit your answer to open step 2 and Run.", one.RunLockedReason);
        Assert.DoesNotContain("Fix the bugs", progress.RunLockedReason); // a phase's title reads as if the person's own answers needed fixing
        Assert.Null(new CodebaseProgress(Codebase.Question(), CodebaseFormat.OnYourOwn).RunLockedNote); // with tests to run it says nothing
    }

    [Fact]
    public void TheStepBarSaysWhatOpensEachLockedStep()
    {
        var progress = new CodebaseProgress(Question(), CodebaseFormat.OnYourOwn);
        var steps = progress.Steps(1, Examples);
        Assert.Equal([CodebaseStep.StateType.Current, CodebaseStep.StateType.Locked, CodebaseStep.StateType.Locked, CodebaseStep.StateType.Locked], steps.Select(s => s.State));
        Assert.Equal("1/3 answered", steps[0].Progress); // an explain step counts the questions with text, saved or drafted
        Assert.Equal("Opens when you submit your 3 answers. Then Run turns on.", steps[1].OpensWhen);
        Assert.Equal("Opens after step 2.", steps[2].OpensWhen); // only the newest locked step has a rule of its own
        Assert.Equal("Opens after step 3.", steps[3].OpensWhen);
        Assert.True(steps[1].Number == 2 && steps[1].Title == "Fix the bugs");
        Assert.True(steps[1].Progress is null && steps[0].OpensWhen is null);
        // All three answers in: step 2 opens, step 1 is done, and a test step shows its examples.
        foreach (var id in new[] { "q1", "q2", "q3" }) progress.Answer(id, "An answer.");
        steps = progress.Steps(3, Examples);
        Assert.Equal([CodebaseStep.StateType.Done, CodebaseStep.StateType.Current, CodebaseStep.StateType.Locked, CodebaseStep.StateType.Locked], steps.Select(s => s.State));
        Assert.Equal("1/3 examples", steps[1].Progress);
        Assert.Equal("Opens when one Run passes every example of step 2.", steps[2].OpensWhen);
        Assert.Equal(3, steps[2].Number);
        Assert.Equal("1/3 tests", progress.Steps(3, Examples, "tests")[1].Progress); // an app task's visible tests are files
        Assert.Null(progress.Steps(3, _ => (0, 0))[1].Progress); // a phase with no example says no count
    }

    [Fact]
    public void AScaleStepIsHeldByEveryTestARunJudges()
    {
        var question = Codebase.Question();
        question.Phases[0] = question.Phases[0] with { Kind = CodebasePhaseKind.Scale };
        var steps = new CodebaseProgress(question, CodebaseFormat.InheritedProject).Steps(0, Examples);
        Assert.Equal("Opens when one Run passes every test a Run judges in step 1.", steps[1].OpensWhen);
    }

    [Fact]
    public async Task OneButtonIsFilledAndItIsTheNextThingToDo()
    {
        var session = new CodebaseSession(Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), new ManualClock());
        Assert.Equal(CodebaseNextAction.SubmitAnswers, session.Progress.NextAction); // the explain step's filled button is Submit, under its questions: Run and Finish aren't
        Assert.False(session.Progress.NextAction.FillsRun || session.Progress.NextAction.FillsFinish);
        foreach (var id in new[] { "q1", "q2", "q3" }) session.Answer(id, "An answer.");
        Assert.True(session.Progress.NextAction == CodebaseNextAction.Run && session.Progress.NextAction.FillsRun && !session.Progress.NextAction.FillsFinish);
        for (var i = 0; i < 4 && !session.Progress.IsComplete; i++) await session.Run();
        Assert.True(session.Progress.IsComplete);
        Assert.True(session.Progress.NextAction == CodebaseNextAction.Finish && session.Progress.NextAction.FillsFinish && !session.Progress.NextAction.FillsRun);
        var steps = session.Progress.Steps(3, phase => CodebaseProgress.Examples(phase, session.Question, session.LastRun));
        Assert.All(steps, s => Assert.Equal(CodebaseStep.StateType.Done, s.State));
    }

    [Fact]
    public void AnAssessmentHasNoExplainStepSoRunIsFilledFromTheStart()
    {
        var progress = new CodebaseProgress(Codebase.Question(), CodebaseFormat.Assessment);
        Assert.Equal(CodebaseNextAction.Run, progress.NextAction);
        Assert.Null(progress.RunLockedReason);
    }

    [Fact]
    public async Task ExamplesCountOnlyACompleteRunsPassedExamples()
    {
        var session = new CodebaseSession(Codebase.Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new FailingHiddenRunner(), new ManualClock());
        var fix = session.Question.Phase("fix")!;
        Assert.Equal((0, 1), CodebaseProgress.Examples(fix, session.Question, null)); // before a run: none of its one example
        await session.Run();
        Assert.Equal((1, 1), CodebaseProgress.Examples(fix, session.Question, session.LastRun));
    }

    [Fact]
    public void ABriefIsCutToItsFirstSentence()
    {
        Assert.Equal("Customers have reported two wrong answers.", CodebaseProgress.FirstSentence("Customers have reported two wrong answers. \"Orders from the road\" and more."));
        Assert.Equal("Make zone_at fast.", CodebaseProgress.FirstSentence("Make `zone_at` fast.\nThen more."));
        Assert.Equal("No full stop here", CodebaseProgress.FirstSentence("No full stop here"));
        Assert.Equal("Is it fast?", CodebaseProgress.FirstSentence("Is it **fast**? Check."));
        Assert.Equal("Step 2 is open: Fix the answers", CodebaseStepNotice.Title(2, new CodebasePhase("fix", "Fix the answers", CodebasePhaseKind.Fix, "")));
    }

    [Fact]
    public void TheKickoffNamesEachStepAndWhatOpensTheNext()
    {
        var plan = CodebaseKickoffPlan.Make(Question(), CodebaseFormat.OnYourOwn, CodebaseKickoffPlan.Setting.Practice, 60);
        Assert.Equal("Your project", plan.Eyebrow);
        Assert.Equal("Four steps. Each one opens the next.", plan.Title);
        Assert.Equal(["Explain the code", "Fix the bugs", "Build it", "Scale it"], plan.Rows.Select(r => r.Title));
        Assert.Equal("Before you change anything, say what the code does now.", plan.Rows[0].Sentence); // the first sentence of the brief
        Assert.Equal("Opens step 2 when you submit all three", plan.Rows[0].Opens);
        Assert.Equal("Opens step 3 when one Run passes every example", plan.Rows[1].Opens);
        Assert.Equal("Opens step 4 when one Run passes every example", plan.Rows[2].Opens);
        Assert.Null(plan.Rows[3].Opens); // the last step opens nothing
        Assert.Equal(["10 min", "20 min", "20 min", "20 min"], plan.Rows.Select(r => r.Minutes));
        Assert.Equal("Finish runs the hidden tests.", plan.Finish);
        Assert.Null(plan.FinishMinutes);
        Assert.Empty(plan.Facts); // On your own has no assistant and no interviewer: no tile
        Assert.Equal("Start step 1", plan.Start);
        // Fewer questions say it as it is; a step with no known pace shows no minutes.
        Assert.Equal("Opens step 2 when you submit both", CodebaseKickoffPlan.Make(Question(2), CodebaseFormat.OnYourOwn, CodebaseKickoffPlan.Setting.Practice, 60).Rows[0].Opens);
        Assert.Equal("Opens step 2 when you submit your answer", CodebaseKickoffPlan.Make(Question(1), CodebaseFormat.OnYourOwn, CodebaseKickoffPlan.Setting.Practice, 60).Rows[0].Opens);
        var unpaced = CodebaseKickoffPlan.Make(Codebase.Question(), CodebaseFormat.InheritedProject, CodebaseKickoffPlan.Setting.Practice, 60);
        Assert.All(unpaced.Rows, r => Assert.Null(r.Minutes));
        Assert.Equal("Opens step 3 when one Run passes every example", unpaced.Rows[1].Opens);
        Assert.Equal("Two steps. Each one opens the next.", CodebaseKickoffPlan.TitleFor(2));
        Assert.Equal("One step, then you finish.", CodebaseKickoffPlan.TitleFor(1));
    }

    [Fact]
    public void TheKickoffsFactTilesAreTrueOfThisRoomOnly()
    {
        var question = Question();
        var wrap = new Dictionary<string, double> { ["explain"] = 10, ["fix"] = 20, ["build"] = 15, ["scale"] = 10, ["wrap-up"] = 5 };
        // An Interview, aloud, with an open mic.
        var voice = CodebaseKickoffPlan.Make(question, CodebaseFormat.CodeReading, CodebaseKickoffPlan.Setting.Interview, 60, wrap);
        Assert.Equal("Your round · 60 minutes", voice.Eyebrow);
        Assert.Equal(
            [new CodebaseKickoffPlan.Fact("Talking", "Open mic. Mute with ⌘M"), new("Assistant", "Reads the files. Can't edit them."), new("Sam sees", "Your edits, runs and prompts")],
            voice.Facts);
        Assert.Equal("Finish runs the hidden tests, and Sam writes your report.", voice.Finish);
        Assert.Equal("5 min", voice.FinishMinutes);
        Assert.Equal(["10 min", "20 min", "15 min", "10 min"], voice.Rows.Select(r => r.Minutes)); // the round's own plan wins over a phase's pacing
        Assert.StartsWith("The clock is running.", voice.Note);
        // Hold to talk, when a talk key is set; typing, when nobody listens.
        var hold = CodebaseKickoffPlan.Make(question, CodebaseFormat.CodeReading, CodebaseKickoffPlan.Setting.Interview, 60, holdKey: "right ⌥");
        Assert.Equal(new CodebaseKickoffPlan.Fact("Talking", "Hold right ⌥ to talk. Mute with ⌘M"), hold.Facts[0]);
        var typed = CodebaseKickoffPlan.Make(question, CodebaseFormat.CodeReading, CodebaseKickoffPlan.Setting.Interview, 60, interviewerName: "Alex", talk: CodebaseKickoffPlan.Talk.Typed);
        Assert.Equal(new CodebaseKickoffPlan.Fact("Talking", "Type to the interviewer"), typed.Facts[0]);
        Assert.True(typed.Facts[2].Label == "Alex sees" && typed.Finish.EndsWith("Alex writes your report.", StringComparison.Ordinal));
        // On your own has no assistant: the interviewer's tile says only what it can see.
        var alone = CodebaseKickoffPlan.Make(question, CodebaseFormat.OnYourOwn, CodebaseKickoffPlan.Setting.Interview, 60);
        Assert.Equal(["Talking", "Sam sees"], alone.Facts.Select(f => f.Label));
        Assert.Equal("Your edits and runs", alone.Facts[1].Text);
        // A practice with the assistant has only its tile.
        var practice = CodebaseKickoffPlan.Make(question, CodebaseFormat.InheritedProject, CodebaseKickoffPlan.Setting.Practice, 60);
        Assert.Equal([new CodebaseKickoffPlan.Fact("Assistant", "Reads the files. Can't edit them.")], practice.Facts);
        // The online assessment's card between the parts: hints only, "Submit" runs the hidden tests.
        var between = CodebaseKickoffPlan.Make(Codebase.Question(), CodebaseFormat.Assessment, CodebaseKickoffPlan.Setting.Assessment, 60);
        Assert.Equal("Assessment · 60 minutes", between.Eyebrow);
        Assert.Equal([new CodebaseKickoffPlan.Fact("Assistant", "Hints only")], between.Facts);
        Assert.Equal("Submit runs the hidden tests.", between.Finish);
        Assert.True(between.Start == "Start part 2" && between.Note is null);
    }

    [Fact]
    public void TheKickoffAfterTheRoundStartedIsDrawnFromTheStepBar()
    {
        var progress = new CodebaseProgress(Question(), CodebaseFormat.OnYourOwn);
        CodebaseKickoffPlan Plan(List<CodebaseStep> steps, bool started = true) =>
            CodebaseKickoffPlan.Make(Question(), CodebaseFormat.OnYourOwn, CodebaseKickoffPlan.Setting.Practice, 60, steps: steps, started: started);
        // Closed once, nothing done yet: step 1 is the current step, the others locked with what opens them.
        var first = Plan(progress.Steps(1, Examples));
        Assert.Equal("Back to step 1", first.Start);
        Assert.Equal([CodebaseStep.StateType.Current, CodebaseStep.StateType.Locked, CodebaseStep.StateType.Locked, CodebaseStep.StateType.Locked], first.Rows.Select(r => r.State));
        Assert.True(first.Rows[0].Progress == "1/3 answered" && first.Rows[0].Opens is null);
        Assert.Equal("Opens when you submit your 3 answers. Then Run turns on.", first.Rows[1].Opens);
        Assert.Equal("Opens after step 2.", first.Rows[2].Opens);
        Assert.Equal("Your files are as you left them.", first.Note);
        // On step 2: step 1 is done (quiet, no line), step 2 is the current one with its count.
        foreach (var id in new[] { "q1", "q2", "q3" }) progress.Answer(id, "An answer.");
        var second = Plan(progress.Steps(3, Examples));
        Assert.Equal("Back to step 2", second.Start);
        Assert.Equal([CodebaseStep.StateType.Done, CodebaseStep.StateType.Current, CodebaseStep.StateType.Locked, CodebaseStep.StateType.Locked], second.Rows.Select(r => r.State));
        Assert.True(second.Rows[0].Opens is null && second.Rows[0].Progress is null);
        Assert.Equal("1/3 examples", second.Rows[1].Progress);
        Assert.Equal("Opens when one Run passes every example of step 2.", second.Rows[2].Opens);
        Assert.Equal(["Explain the code", "Fix the bugs", "Build it", "Scale it"], second.Rows.Select(r => r.Title)); // the rows are the same steps
        // Every step done.
        var done = Enumerable.Range(1, 4).Select(n => new CodebaseStep($"s{n}", n, $"Step {n}", CodebaseStep.StateType.Done)).ToList();
        Assert.Equal("Back to the round", CodebaseKickoffPlan.StartWords(done));
        Assert.Equal("Start step 1", CodebaseKickoffPlan.StartWords([]));
        // A card not yet closed, with no work, reads as it always did; an assessment's between card ignores the steps.
        var fresh = Plan(progress.Steps(3, Examples), started: false);
        Assert.True(fresh.Start == "Start step 1");
        Assert.Equal([CodebaseStep.StateType.Current, CodebaseStep.StateType.Open, CodebaseStep.StateType.Open, CodebaseStep.StateType.Open], fresh.Rows.Select(r => r.State));
        Assert.True(fresh.Rows[0].Opens == "Opens step 2 when you submit all three" && fresh.Note == "Plan, in the top row, shows this again.");
        var between = CodebaseKickoffPlan.Make(Codebase.Question(), CodebaseFormat.Assessment, CodebaseKickoffPlan.Setting.Assessment, 60, steps: done, started: true);
        Assert.Equal("Start part 2", between.Start);
    }

    [Fact]
    public void ARoomIsStartedOnceTheCardIsClosedOrAnyWorkIsDone()
    {
        var room = new CodebaseRoom(new CodebaseSession(Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), new ManualClock()));
        Assert.False(room.HasStarted); // a fresh room shows the plan as it always did
        room.KickoffClosed = true;
        Assert.True(room.HasStarted);
        var worked = new CodebaseRoom(new CodebaseSession(Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), new ManualClock()));
        foreach (var id in new[] { "q1", "q2", "q3" }) worked.Session.Answer(id, "An answer.");
        Assert.True(worked.HasStarted); // step 2 is open
    }

    [Fact]
    public void ARoomCountsTheAnswersWithTextSavedOrDrafted()
    {
        var session = new CodebaseSession(Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), new ManualClock());
        var room = new CodebaseRoom(session);
        Assert.Equal(0, room.AnsweredCount);
        var edits = 0;
        room.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(CodebaseRoom.AnswerDrafts)) edits++; };
        room.SetDraft("q1", "Typed, not saved.");
        room.SetDraft("q2", "   \n");
        Assert.Equal(1, room.AnsweredCount); // a draft with nothing in it isn't an answer
        Assert.Equal(2, edits); // and the step bar is told each time one is typed
        session.Answer("q3", "Saved.");
        Assert.Equal(2, room.AnsweredCount);
        room.SetDraft("q3", "");
        Assert.Equal(1, room.AnsweredCount); // a saved answer cleared in its field has no text
        Assert.Equal("1/3 answered", room.Steps[0].Progress);
        Assert.True(!room.ShowsKickoff && room.OpenedStep is null); // a room made in a test, the tour or by Back's restart opens on its work
    }
}
