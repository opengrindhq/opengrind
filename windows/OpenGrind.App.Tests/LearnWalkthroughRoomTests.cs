// Ported in part: the step list's heading and places, the walkthrough's demo teachers, Go on and a picked step reaching the teacher through the
// session, and a DSA lesson's code step and the teacher's Your turn there. Missing: the Mac suite's room cases (the pause surviving a sheet, a
// message typed while paused, Return on an empty box, the solution read only, a language switch, the Your turn button, Your turn before the code step
// leaving their code alone, code typed before the code step coming back at Your turn, Back asking while only that kept code exists, the code step's note that a
// Build reference is in another language, and a stepped lesson's room flags: the step list on, no Pause and no Go on), which run `InterviewModel`; the Windows room needs the window, so they are tried in the tour's `learn-walkthrough` and `learn-code-step` stops.
using OpenGrind.App;
using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

public class LearnWalkthroughRoomTests
{
    /// A system design question with a written lesson of three steps.
    private static ProblemDossier Dossier() => new(
        id: "hld-sample", title: "Sample System", difficulty: Difficulty.Hard, topics: [], statement: "S", examples: [], constraints: [],
        signature: new Signature.Function(new FunctionSignature("solve", [], new OpenGrind.Core.ValueType.Bool())), clarifications: [], solutionLadder: [],
        wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [],
        interviewerNotes: "", provenance: "test fixture")
    {
        Design = new DesignNotes("expert", "High-level design", "REFERENCE", ["A million a day."]),
        Teaching = new TeachingNotes("", lesson:
        [
            new("What must it do?", "Names the reads and the writes."),
            new("Where does a read go?", "Follows a read to the store."),
            new("What breaks first?", "Finds the hot key."),
        ]),
    };

    /// A teacher that opens, then takes the steps in order, and goes to a picked step when asked.
    private static ScriptedChatModel Teacher()
    {
        string[] lines =
        [
            "Hi, I'm Sam. I'll walk you through this one, and you can stop me any time. It's on your screen now.",
            "[STEP 1] First, what it must do. There are reads and there are writes, and reads win by far.",
            "[STEP 2] Now one read, from the front to the store. It asks the store every time.",
            "Good question. A plain store works at first; we'll see where it stops.",
        ];
        var count = -1;
        return new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((request, _) =>
            {
                var text = request.Messages.Count == 0 ? "" : request.Messages[^1].Text;
                if (text.Contains("They picked step 3", StringComparison.Ordinal))
                    return Task.FromResult(new ScriptedChatModel.Response("[STEP 3] Going to what breaks first. The hot key goes first."));
                var index = Interlocked.Increment(ref count);
                return Task.FromResult(new ScriptedChatModel.Response(lines[Math.Min(index, lines.Length - 1)]));
            }),
            ScriptedChatModel.Pacing.Instant, providerName: "walk-talker");
    }

    private static async Task<InterviewSession> Started(TeachingStyle teaching, ProblemDossier? dossier = null)
    {
        dossier ??= Dossier();
        var setup = new InterviewSetup(dossier, CodeLanguage.Python, 45, mode: IOMode.Text, kind: SessionKind.Learn) { Teaching = teaching };
        var models = DemoInterview.Models(dossier, CodeLanguage.Python, learn: true, walkthrough: setup.Walks);
        models.Talker = Teacher();
        var session = new InterviewSession(
            setup, new OpenGrindSettings(), new SessionServices(new SessionServices.ModelsSource.Provided(models), baseEngineSettings: DemoInterview.EngineSettings));
        await session.Prepare();
        await session.Start();
        return session;
    }

    private static int TeacherLines(InterviewSession session) =>
        session.LatestSnapshot?.Transcript.Count(t => t.Speaker == Speaker.Interviewer && t.End is not null) ?? 0;

    [Fact]
    public async Task TheStepListShowsOnlyInALessonThatGoesByItsSteps()
    {
        var unwritten = Dossier();
        unwritten.Teaching = null;
        var socratic = await Started(TeachingStyle.Socratic, unwritten);
        await Wait.Eventually(() => TeacherLines(socratic) >= 1, "the opening");
        Assert.Null(socratic.LatestSnapshot?.Lesson);   // a Socratic lesson with no outline keeps its stages

        var walk = await Started(TeachingStyle.Walkthrough);
        await Wait.Eventually(() => TeacherLines(walk) >= 1, "the opening");
        var lesson = walk.LatestSnapshot?.Lesson;
        Assert.NotNull(lesson);
        Assert.Equal(["The question", "What must it do?", "Where does a read go?", "What breaks first?", "Recap"], lesson.Titles);
        Assert.Equal("5 steps", LessonStepList.Heading(lesson));
        Assert.Equal("Step 2 of 5", LessonStepList.Heading(5, 1));
        Assert.Equal([LessonStepList.PlaceType.Done, LessonStepList.PlaceType.Current, LessonStepList.PlaceType.Ahead, LessonStepList.PlaceType.Ahead, LessonStepList.PlaceType.Ahead],
            Enumerable.Range(0, 5).Select(i => LessonStepList.Place(i, 1)));
        Assert.All(Enumerable.Range(0, 5), i => Assert.Equal(LessonStepList.PlaceType.Ahead, LessonStepList.Place(i, null)));
    }

    /// A Socratic lesson on an outline shows the same step list, which a click moves along, but no Pause and no Go on: it
    /// waits for the learner's answer, never for a button.
    [Fact]
    public async Task ASteppedLessonHasTheStepListButNoPauseOrGoOn()
    {
        var session = await Started(TeachingStyle.Socratic);
        await Wait.Eventually(() => TeacherLines(session) >= 1, "the opening");
        var lesson = session.LatestSnapshot?.Lesson;
        Assert.NotNull(lesson);
        Assert.True(lesson.Asks && lesson.Titles.Count == 5 && lesson.CodeStep is null && !lesson.WaitingForGoOn);
        await session.GoOn();
        await Wait.Quiet(300);
        Assert.Null(session.LatestSnapshot?.Lesson?.Current);   // no Go on
        await session.PickStep(3);
        await Wait.Eventually(() => session.LatestSnapshot?.Lesson?.Current == 2, "step 3, picked");
        Assert.False(session.LatestSnapshot?.Lesson?.WaitingForGoOn);
    }

    [Fact]
    public async Task GoOnAndAPickedStepReachTheTeacher()
    {
        var session = await Started(TeachingStyle.Walkthrough);
        // Typed and read: the teacher waits for Go on after each stretch.
        bool Waiting() => session.LatestSnapshot?.Lesson?.WaitingForGoOn == true;
        int? Current() => session.LatestSnapshot?.Lesson?.Current;
        await Wait.Eventually(Waiting, "waiting after the opening");
        await session.GoOn();
        await Wait.Eventually(() => Current() == 0, "step 1");
        await Wait.Eventually(Waiting, "waiting after step 1");
        await session.GoOn();
        await Wait.Eventually(() => Current() == 1, "step 2");

        await Wait.Eventually(Waiting, "waiting after step 2");
        await session.PickStep(3);
        await Wait.Eventually(() => Current() == 2, "step 3, picked");
        await session.PickStep(9);
        await Wait.Quiet(300);
        Assert.Equal(2, Current());
    }

    [Fact]
    public void TheDemoWalkthroughTeacherOpensEachStepWithItsTag()
    {
        var lines = DemoInterview.DesignWalkthroughScript(DemoCues.None);
        Assert.StartsWith("Hi, I'm Sam.", lines[0]);
        Assert.StartsWith("[STEP 1]", lines[1]);
        Assert.StartsWith("[END]", lines[^1]);
        Assert.Equal(lines, DemoInterview.Script(Dossier(), learn: true, board: null, walkthrough: true));
        Assert.NotEqual(lines, DemoInterview.Script(Dossier(), learn: true, board: null));
    }

    // MARK: A DSA walkthrough: the code step and Your turn

    /// A DSA question whose best approach has code: the problem, Seen set, the code (step 3), cost, a variant and the recap.
    private static ProblemDossier CodingDossier()
    {
        var best = new SolutionStep("set", "Seen set", "Remember values; look up x - k and x + k.", "O(n)", "O(n)", true,
            "Look up the partner instead of scanning for it.", "def has_pair_with_gap(nums, k):\n    seen = set()  # SHOWN\n    return False\n");
        return new ProblemDossier(
            id: "pair-gap", title: "Pair With Gap", difficulty: Difficulty.Easy, topics: [], statement: "S", examples: [], constraints: [],
            signature: new Signature.Function(new FunctionSignature("has_pair_with_gap", [], new OpenGrind.Core.ValueType.Bool())), clarifications: [],
            solutionLadder: [best], wrongApproaches: [], hints: [], tests: [], followUps: [new FollowUp("What if it doesn't fit in memory?", "Sort externally.")],
            timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "test fixture");
    }

    [Fact]
    public void TheDemoCodingWalkthroughOffersYourTurnAtTheCodeStep()
    {
        var dossier = CodingDossier();
        var outline = LessonOutline.Of(dossier);
        Assert.NotNull(outline);
        Assert.Equal(2, outline.CodeStep);
        var lines = DemoInterview.CodingWalkthroughScript(outline);
        Assert.StartsWith("[STEP 3]", lines[3]);
        Assert.Contains("press Your turn", lines[3], StringComparison.Ordinal);
        Assert.StartsWith("[END]", lines[^1]);
        Assert.Equal(lines, DemoInterview.Script(dossier, learn: true, board: null, walkthrough: true));
        var setup = new InterviewSetup(dossier, CodeLanguage.Python, 45, mode: IOMode.Text, kind: SessionKind.Learn) { Teaching = TeachingStyle.Walkthrough };
        Assert.True(setup.Walks);
    }

    [Fact]
    public async Task TheCodeStepShowsAndTheTeachersYourTurnHandsOver()
    {
        var dossier = CodingDossier();
        var setup = new InterviewSetup(dossier, CodeLanguage.Python, 45, mode: IOMode.Text, kind: SessionKind.Learn) { Teaching = TeachingStyle.Walkthrough };
        var models = DemoInterview.Models(dossier, CodeLanguage.Python, learn: true, walkthrough: true);
        string[] lines =
        [
            "Hi, I'm Sam. I'll walk you through this one; stop me any time.",
            "[STEP 1] The problem: two values whose difference is k.",
            "[STEP 2] Seen set: look up the partner instead of scanning.",
            "[STEP 3] Now the code, on your screen.",
            "[YOUR_TURN] Sure, it's yours. The starter code is back.",
        ];
        var count = -1;
        models.Talker = new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((_, _) =>
                Task.FromResult(new ScriptedChatModel.Response(lines[Math.Min(Interlocked.Increment(ref count), lines.Length - 1)]))),
            ScriptedChatModel.Pacing.Instant, providerName: "walk-coding-talker");
        var session = new InterviewSession(
            setup, new OpenGrindSettings(), new SessionServices(new SessionServices.ModelsSource.Provided(models), baseEngineSettings: DemoInterview.EngineSettings));
        await session.Prepare();
        await session.Start();
        bool Waiting() => session.LatestSnapshot?.Lesson?.WaitingForGoOn == true;
        for (var step = 0; step < 3; step++)
        {
            await Wait.Eventually(Waiting, $"waiting before step {step + 1}");
            await session.GoOn();
            var at = step;
            await Wait.Eventually(() => session.LatestSnapshot?.Lesson?.Current == at, $"step {step + 1}");
        }
        Assert.Equal(2, session.LatestSnapshot?.Lesson?.CodeStep);
        // The room's part as the code step plays: the solution on screen.
        await session.ShowSolution(CodeLanguage.Python);
        await Wait.Eventually(() => session.LatestSnapshot?.Lesson?.CodeShown == CodeLanguage.Python, "shown");
        Assert.Null(await session.RunTests("def has_pair_with_gap(nums, k):\n    return False\n"));   // Run is refused
        await Wait.Eventually(Waiting, "waiting after the code step");
        await session.GoOn();
        await Wait.Eventually(() => session.LatestSnapshot?.Lesson is { YourTurn: true, CodeShown: null }, "handed over");
    }
}
