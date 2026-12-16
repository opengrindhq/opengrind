using static OpenGrind.Core.Tests.EngineGuardTests;
using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// A written lesson (a story question's `lesson.yaml`): its steps are taught as written. No big picture comes first; each step is
/// framed, asked, its answer taken as the step expects, its beats said in order, and its exit check asked and waited for.
internal static partial class Fixtures
{
    public static readonly StoryTerm CountTerm = new("counter row", "a row that holds one running count", "one-table");

    public static ProblemDossier StoryDossier
    {
        get
        {
            var d = DesignDossier;
            var first = new StoryStep(
                "one-table", "Count every view", "Views come in fast.", ["One row per page"],
                wrong: [new StoryWrongAnswer("A file per view", "nothing ever adds them up", "load")],
                hint: "Think of one row for each page.",
                beats: [new StoryBeat("Each view adds one to its page's row.", "diagram:one-table", "view → +1")],
                exit: "Why does one row per page work for a small site?", term: CountTerm, map: "diagram:one-table");
            var second = new StoryStep(
                "batch", "Add up views in memory", "At peak there are too many writes.", ["Add up, then write once"],
                hint: "What if a server waited a second?", beats: [new StoryBeat("Each server adds up its views for a second.")],
                map: "diagram:batch");
            d.Teaching = new TeachingNotes("", lesson:
            [
                new("What's the simplest way to count views?", "They can answer: Why does one row per page work for a small site?",
                    ["load", "diagram:one-table"], first),
                new("How do we write less often?", "Add up, then write once", ["diagram:batch"], second),
            ], recap: [new StoryBeat("Views are added up, then written once a second.", "diagram:batch")], terms: [CountTerm]);
            return d;
        }
    }
}

public class StoryLessonTests
{
    private const string Intro = "Hi, I'm Sam. We'll take this one step by step, and I'll ask you one question a step. Ready to start?";

    private static Harness MakeHarness(TeachingStyle? style = TeachingStyle.Socratic) =>
        new(thinkerEnabled: false, purpose: SessionPurpose.Learn, dossier: Fixtures.StoryDossier, teachingStyle: style);

    private static async Task Answer(Harness h, string text, int line)
    {
        await h.Engine.CandidateTyped(text);
        await h.SpokenLine(line);
        await Fakes.Eventually($"line {line} heard", async () => await h.Read(e => e.Utterance) is null && h.Output!.Lines.Count >= line);
    }

    [Fact]
    public void AWrittenLessonHasNoBigPictureAndEachStepKeepsItsTitleAndMapStage()
    {
        var teaching = Fixtures.StoryDossier.Teaching!;
        Assert.True(teaching.IsStory && !DossierRenderer.OpensWithMap(teaching));
        var outline = LessonOutline.Of(Fixtures.StoryDossier)!;
        Assert.Equal(["The question", "Count every view", "Add up views in memory", "Recap"], outline.Steps.Select(s => s.Title));
        Assert.Null(outline.OpeningStep);   // no big picture: the map grows from the first step
        Assert.True(outline.MapPart(1) == "diagram:one-table" && outline.MapPart(2) == "diagram:batch");
        Assert.Equal("diagram:all", outline.MapPart(3));   // the recap shows the map whole
        Assert.Equal("Why does one row per page work for a small site?", outline.Steps[1].Story?.Exit);
    }

    [Fact]
    public void TheTeacherIsGivenEachStepAsWritten()
    {
        var walker = DossierRenderer.Render(Fixtures.StoryDossier, DossierRenderer.Audience.Walker);
        foreach (var line in new[]
                 {
                     "2. Count every view", "   Frame: Views come in fast.", "   Question: What's the simplest way to count views?",
                     "   A right answer says: One row per page",
                     "   A known wrong answer: \"A file per view\". It breaks because nothing ever adds them up. Show: load",
                     "   The hint, once, when they are stuck: Think of one row for each page.",
                     "   - Each view adds one to its page's row. [board: diagram:one-table] [note: view → +1]",
                     "   Exit check: Why does one row per page work for a small site?",
                     "   The word it teaches: counter row, meaning a row that holds one running count",
                     "- counter row: a row that holds one running count (taught in: Count every view)",
                     "- Views are added up, then written once a second. [board: diagram:batch]",
                 })
        {
            Assert.Contains(line, walker, StringComparison.Ordinal);
        }
        Assert.DoesNotContain("The big picture", walker, StringComparison.Ordinal);
        var teacher = DossierRenderer.Render(Fixtures.StoryDossier, DossierRenderer.Audience.Teacher);
        Assert.True(teacher.Contains("The lesson, written step by step, in order (follow it", StringComparison.Ordinal)
                    && teacher.Contains("1. Count every view", StringComparison.Ordinal));
        var config = new InterviewConfig(Fixtures.StoryDossier, purpose: SessionPurpose.Learn) { TeachingStyle = TeachingStyle.Socratic };
        var prompt = new TalkerPrompt(config).SystemPrompt;
        Assert.True(prompt.Contains("This lesson is written step by step.", StringComparison.Ordinal)
                    && prompt.Contains("The exit check.", StringComparison.Ordinal));
        Assert.DoesNotContain("Your notes say to pose a step's question", prompt, StringComparison.Ordinal);
    }

    /// A Build question's written lesson: its steps on the classes' map, with the reference project for its code step.
    private static ProblemDossier BuildDossier
    {
        get
        {
            var d = Fixtures.BuildWalkDossier;
            var term = new StoryTerm("strategy pattern", "a rule you can swap", "rule");
            var step = new StoryStep("rule", "Give lending a class of its own", "The library changes its rule.", ["Only the rule's class"],
                hint: "Which class should know it?", beats: [new StoryBeat("The shelf asks a rule.", "classes-map:rule")],
                exit: "Which class changes?", term: term, map: "classes-map:rule", stage: "late");
            d.Teaching = new TeachingNotes(intuition: "", lesson: [new("What changes?", "Says which", ["classes:rule"], step)],
                recap: [new StoryBeat("A rule says who may borrow.", "classes-map"), new StoryBeat("One call runs through.", "move")], terms: [term]);
            return d;
        }
    }

    [Fact]
    public void ABuildQuestionsWrittenLessonIsTaughtAsWritten()
    {
        var board = new BoardData(JSONValue.Parse("""{"figures": [{"id": "classes"}, {"id": "classes-map"}, {"id": "move"}]}"""));
        var outline = LessonOutline.Of(BuildDossier, board)!;
        // no big picture first; the code step stays
        Assert.Equal(["Give lending a class of its own", "The code", "Recap"], outline.Steps.Select(s => s.Title));
        Assert.Single(outline.Steps[0].Story!.Beats);
        Assert.Equal("classes-map:rule", outline.MapPart(0));
        // the spec on screen shows the stages up to the step's; the code step opens every stage
        Assert.Equal("late", outline.Stage(null));
        Assert.Equal("late", outline.Stage(0));
        Assert.Null(outline.Stage(1));
        Assert.Null(outline.Stage(9));
        var recap = outline.Steps[2];
        Assert.Equal(["classes-map", "move"], recap.Figures);
        Assert.StartsWith("The recap's beats", recap.Goal, StringComparison.Ordinal);
        Assert.True(outline.RecapWalksTheMap(recap));
        var plain = LessonOutline.Of(Fixtures.BuildWalkDossier, board)!;
        Assert.False(plain.RecapWalksTheMap(plain.Steps[^1]));   // a lesson that isn't written keeps its one-stretch recap
        var notes = DossierRenderer.Render(BuildDossier, DossierRenderer.Audience.Walker, lesson: outline);
        foreach (var line in new[]
        {
            "1. Give lending a class of its own", "   Frame: The library changes its rule.", "   - The shelf asks a rule. [board: classes-map:rule]",
            "   Exit check: Which class changes?", "- strategy pattern: a rule you can swap (taught in: Give lending a class of its own)",
            "2. Question: How does the project say it, file by file?", "- A rule says who may borrow. [board: classes-map]",
        })
        {
            Assert.Contains(line, notes, StringComparison.Ordinal);
        }
        var config = new InterviewConfig(BuildDossier, purpose: SessionPurpose.Learn) { TeachingStyle = TeachingStyle.Socratic };
        Assert.Contains("This lesson is written step by step.", new TalkerPrompt(config).SystemPrompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AStepIsAskedThenItsBeatsCarryOnThenItsExitCheckWaits()
    {
        var h = MakeHarness();
        h.Talker.Enqueue(Intro);
        foreach (var reply in new[]
                 {
                     "[STEP 2] Views come in fast. What's the simplest way to count them?", "Yes. One row per page.",
                     "Each view adds one. Why does one row per page work for a small site?",
                     "Right, it stays small. [STEP 3] At peak there are too many writes. How do we write less often?",
                 })
        {
            h.Talker.Enqueue(reply);
        }
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Ready.", line: 2);
        await Fakes.Eventually("on the first written step", async () => (await h.Snapshot()).Lesson?.Current == 1);
        var w = await h.Read(e => e.Walk);
        Assert.Equal(1, w?.AskedIn);
        Assert.Contains("Its question: asked. Their next words are their answer.", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        Assert.False(await h.Read(e => e.OverrunExitDue));   // the step's question isn't answered yet
        await Answer(h, "One row per page.", line: 3);
        Assert.True(await h.Read(e => e.OverrunExitDue));   // an overrun now asks the exit check before the next step
        Assert.Contains("Its question: asked and answered. Now say the step's beats in order", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        Assert.Contains("end one stretch on its exit check, \"Why does one row per page work", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        await h.Advance(20);
        await h.SpokenLine(4);
        // the carry-on while the exit check is due ends on it, not on the next step
        Assert.Contains("end this stretch on its exit check", StateText(h.TalkerRequests[3]), StringComparison.Ordinal);
        Assert.DoesNotContain("open the next one with its step tag", StateText(h.TalkerRequests[3]), StringComparison.Ordinal);
        await Fakes.Eventually("the exit check heard", async () => (await h.Read(e => e.Walk))?.ExitAskedIn == 1);
        Assert.False(await h.Read(e => e.StepCarriesOn));   // the exit check waits for their answer
        Assert.False(await h.Read(e => e.OverrunExitDue));   // asked: an overrun opens the next step
        Assert.Contains("Its exit check: asked.", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        var asked = h.Talker.RequestCount;
        await h.Advance(20);
        Assert.Equal(asked, h.Talker.RequestCount);   // nothing carries on while it waits
        await h.Engine.CandidateTyped("Because a small site has few views.");
        await Fakes.Eventually("answered", async () => (await h.Read(e => e.Walk))?.ExitAnsweredIn == 1);
        await Fakes.Eventually("asked for the reply", () => Task.FromResult(h.Talker.RequestCount > asked));
        Assert.Contains("Its exit check: asked and answered.", StateText(h.TalkerRequests[asked]), StringComparison.Ordinal);
        await h.SpokenLine(5);
        await Fakes.Eventually("on the next step", async () => (await h.Snapshot()).Lesson?.Current == 2);
        w = await h.Read(e => e.Walk);
        Assert.True(w?.ExitAskedIn is null && w?.ExitAnsweredIn is null, "a new step starts afresh");
    }

    // MARK: The map's part waits for the answer

    private static Harness MapHarness(TeachingStyle style, params string[] replies) => MapHarness(style, lost: false, replies);

    private static Harness MapHarness(TeachingStyle style, bool lost, params string[] replies)
    {
        var json = new Dictionary<string, JSONValue>(CuesPromptTests.Board.Facts.ObjectValue!)
        {
            ["figures"] = JSONValue.Parse("""[{"id": "diagram", "parts": ["app", "store"], "groups": ["one-table", "batch"]}]"""),
        };
        var h = new Harness(thinkerEnabled: false, purpose: SessionPurpose.Learn, dossier: Fixtures.StoryDossier,
            board: new BoardData(new JSONValue.Object(json)), teachingStyle: style, lost: lost);
        h.Talker.Enqueue(Intro);
        foreach (var reply in replies) h.Talker.Enqueue(reply);
        return h;
    }

    private static List<string> Lit(Harness h) => h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.InterviewerDrew>()
        .Select(d => d.Tag).Where(t => t.Contains("show diagram", StringComparison.Ordinal)).ToList();

    [Fact]
    public async Task AWrittenStepsPartIsLitOnlyOnceItsQuestionIsAnswered()
    {
        var h = MapHarness(TeachingStyle.Socratic, "[STEP 2] Views come in fast. What's the simplest way to count them?",
            "Not quite. What would each page need?", "Yes. One row per page.",
            "Each view adds one. Why does one row per page work for a small site?",
            "Right, it stays small. [STEP 3] At peak there are too many writes. How do we write less often?");
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Ready.", line: 2);
        Assert.Empty(Lit(h));   // the part is the answer: nothing lit as the step opens
        Assert.Contains("Its part of the map: diagram:one-table. It shows the answer to the step's question, so it isn't up yet",
            await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await Answer(h, "A file for every view.", line: 3);
        Assert.Empty(Lit(h));   // a wrong answer, and the question asked again
        await Answer(h, "One row per page.", line: 4);
        Assert.Empty(Lit(h));   // the reply that takes the answer
        Assert.Contains("The step's question is settled, so the app lights it now", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(20);
        await h.SpokenLine(5);
        await Fakes.Eventually("lit with the first beat", () => Task.FromResult(Lit(h).SequenceEqual(["[BOARD show diagram:one-table]"])));
        await Fakes.Eventually("the exit check heard", async () => (await h.Read(e => e.Walk))?.ExitAskedIn == 1);
        await Answer(h, "Because a small site has few views.", line: 6);
        await Fakes.Eventually("on the next step", async () => (await h.Snapshot()).Lesson?.Current == 2);
        Assert.Equal(["[BOARD show diagram:one-table]"], Lit(h));   // lit once, and the next step's part waits in its turn
    }

    [Fact]
    public async Task AStepLeftInTheReplyToItsAnswerHasItsPartLitAsTheNextOpens()
    {
        var h = MapHarness(TeachingStyle.Socratic, "[STEP 2] Views come in fast. What's the simplest way to count them?",
            "[STEP 3] At peak there are too many writes. How do we write less often?");
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "One row per page.", line: 3);
        await Fakes.Eventually("on the next step", async () => (await h.Snapshot()).Lesson?.Current == 2);
        Assert.Equal(["[BOARD show diagram:one-table]"], Lit(h));   // the step left, not the one just asked
    }

    [Fact]
    public async Task AWrittenStepWhoseQuestionIsDroppedIsLitAsItOpens()
    {
        var h = MapHarness(TeachingStyle.Socratic, lost: true, "Sure, I'll teach.", "[STEP 2] Views come in fast. One row per page counts them.");
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Just teach me.", line: 2);
        await Answer(h, "Just tell me.", line: 3);
        Assert.True(await h.Read(e => e.Lost.TeachRequests) >= 2);
        Assert.Equal(["[BOARD show diagram:one-table]"], Lit(h));
    }

    [Fact]
    public async Task AWrittenWalkthroughStillLightsAStepAsItOpens()
    {
        var h = MapHarness(TeachingStyle.Walkthrough, "[STEP 2] Views come in fast. One row per page counts them.");
        await h.Engine.Start();
        await h.SpokenLine(1);
        await h.Advance(20);
        await h.SpokenLine(2);
        await Fakes.Eventually("lit", () => Task.FromResult(Lit(h).SequenceEqual(["[BOARD show diagram:one-table]"])));
        Assert.Contains("The app lights it as the step opens, so don't show it again;", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheNextStepWaitsWhileTheExitCheckIsStillToAsk()
    {
        var h = MakeHarness();
        h.Talker.Enqueue(Intro);
        foreach (var reply in new[]
                 {
                     "[STEP 2] Views come in fast. What's the simplest way to count them?",
                     "Yes. One row per page. [STEP 3] At peak there are too many writes. How do we write less often?",
                     "Each view adds one. Why does one row per page work for a small site?",
                 })
        {
            h.Talker.Enqueue(reply);
        }
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "One row per page.", line: 3);
        Assert.Equal("Yes. One row per page.", h.Output!.Lines[2].Text);   // the reply ends before the next step
        Assert.Equal(1, (await h.Snapshot()).Lesson?.Current);   // the step stays open
        Assert.Contains(GuardNotes(h), n => n.Contains("held [STEP 3]", StringComparison.Ordinal));
        await h.Advance(20);
        await h.SpokenLine(4);
        Assert.Contains("end this stretch on its exit check", StateText(h.TalkerRequests[3]), StringComparison.Ordinal);   // the carry-on asks it
    }

    [Fact]
    public async Task AQuestionInTheReplyToTheFollowUpsAnswerIsTheExitCheckAndWaits()
    {
        var h = MakeHarness();
        h.Talker.Enqueue(Intro);
        foreach (var reply in new[]
                 {
                     "[STEP 2] Views come in fast. What's the simplest way to count them?", "Close. What would each page need?",
                     "Yes, a row each. So why does that work for a small site?", "Right, it stays small. On we go.",
                 })
        {
            h.Talker.Enqueue(reply);
        }
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Count them all.", line: 3);
        Assert.True((await h.Read(e => e.Walk))?.FollowUpWaits);   // the reply's question is the one follow-up
        await Answer(h, "A row.", line: 4);
        var w = await h.Read(e => e.Walk);
        Assert.Equal(1, w?.ExitAskedIn);   // the follow-up used, the next question in a reply to an answer is the exit check
        Assert.Equal(1, w?.QuestionWaitsIn);
        Assert.False(await h.Read(e => e.StepCarriesOn));   // it waits for their words
        var asked = h.Talker.RequestCount;
        await h.Advance(20);
        Assert.Equal(asked, h.Talker.RequestCount);   // no carry-on answers it for them
    }

    [Fact]
    public async Task AQuestionAfterTheExitCheckWaitsForTheirWords()
    {
        var h = MakeHarness();
        h.Talker.Enqueue(Intro);
        foreach (var reply in new[]
                 {
                     "[STEP 2] Views come in fast. What's the simplest way to count them?", "Yes. One row per page.",
                     "Each view adds one. Why does one row per page work for a small site?",
                     "Right. And what happens to that row at peak?", "Yes, it gets hot. On we go.",
                 })
        {
            h.Talker.Enqueue(reply);
        }
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "One row per page.", line: 3);
        await h.Advance(20);
        await h.SpokenLine(4);
        await Fakes.Eventually("the exit check heard", async () => (await h.Read(e => e.Walk))?.ExitAskedIn == 1);
        await Answer(h, "Because a small site has few views.", line: 5);
        Assert.Equal(1, (await h.Read(e => e.Walk))?.QuestionWaitsIn);
        Assert.False(await h.Read(e => e.StepCarriesOn));   // the question in the reply waits for their words
        var asked = h.Talker.RequestCount;
        await h.Advance(20);
        Assert.Equal(asked, h.Talker.RequestCount);   // nothing carries on over it
        await Answer(h, "It gets written too often.", line: 6);
        Assert.Null((await h.Read(e => e.Walk))?.QuestionWaitsIn);
        Assert.True(await h.Read(e => e.StepCarriesOn));   // answered: the step carries on
    }

    [Fact]
    public async Task AnAnswerEndingOnACheckIsAnAnswerAndAQuestionAloneIsNot()
    {
        var h = MakeHarness();
        h.Talker.Enqueue(Intro);
        h.Talker.Enqueue("[STEP 2] Views come in fast. What's the simplest way to count them?");
        h.Talker.Enqueue("A row is a line in a table.");
        h.Talker.Enqueue("Yes, one row per page.");
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Ready.", line: 2);
        await Fakes.Eventually("on the first written step", async () => (await h.Snapshot()).Lesson?.Current == 1);
        await Answer(h, "What do you mean by a row?", line: 3);
        Assert.Null((await h.Read(e => e.Walk))?.AnsweredIn);   // only a question to the teacher
        await Answer(h, "We keep one row per page and add one each view, is that right?", line: 4);
        Assert.Equal(1, (await h.Read(e => e.Walk))?.AnsweredIn);   // an answer that ends on a check
    }

    [Fact]
    public async Task ATagThatSkipsAheadIsIgnoredAndTheTeacherIsTold()
    {
        var h = MakeHarness();
        h.Talker.Enqueue(Intro);
        h.Talker.Enqueue("[STEP 2] Views come in fast. What's the simplest way to count them?");
        h.Talker.Enqueue("[STEP 4] Views are added up, then written once a second.");
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
        await Answer(h, "Ready.", line: 2);
        await Fakes.Eventually("on the first written step", async () => (await h.Snapshot()).Lesson?.Current == 1);
        await Answer(h, "Can we skip to the end?", line: 3);
        Assert.Equal(1, (await h.Snapshot()).Lesson?.Current);   // the recap's tag skipped a step, so it stays shut
        Assert.Equal(4, (await h.Read(e => e.Walk))?.OutOfOrder);
        Assert.Contains("Your tag [STEP 4] was out of order, so it was ignored", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AWrittenStepsTimeGrowsWithItsBeats()
    {
        var h = MakeHarness();
        var outline = LessonOutline.Of(Fixtures.StoryDossier)!;
        Assert.Equal([90.0, 180, 180, 180], await h.Read(e => e.StepShares(outline)));   // a one-beat step keeps the plain share
        outline.Steps[1].Story = outline.Steps[1].Story! with { Beats = Enumerable.Repeat(new StoryBeat("One more beat."), 6).ToList() };
        Assert.Equal(45.0 * 9, (await h.Read(e => e.StepShares(outline)))[1]);   // six beats, the frame, the answer and the exit
        // Written steps too long for a lesson are scaled down together to fit it.
        var written = Enumerable.Range(0, outline.Steps.Count).Where(i => outline.Steps[i].Story is not null).ToList();
        foreach (var i in written)
            outline.Steps[i].Story = outline.Steps[i].Story! with { Beats = Enumerable.Repeat(new StoryBeat("One more beat."), 40).ToList() };
        var shares = await h.Read(e => e.StepShares(outline));
        Assert.True(Math.Abs(written.Sum(i => shares[i]) - 2400) < 1e-6);   // they fill the written lesson's time and no more
        Assert.Equal(90.0, shares[0]);   // the question step keeps its share
    }

    [Fact]
    public void ASteppedOpeningAsksForItsStepTagAndNoOther()
    {
        var opening = new Directive.StepsIntro("Sam").TextFor(SessionFormat.SystemDesign);
        Assert.True(opening.Contains("start it with [STEP 1]", StringComparison.Ordinal)
                    && opening.Contains("[STEP 1] is the only tag before the greeting", StringComparison.Ordinal));
        Assert.DoesNotContain("No tag on this turn", opening, StringComparison.Ordinal);
    }

    [Fact]
    public void ALongWrittenLessonsRecapTakesMoreStretches()
    {
        var outline = LessonOutline.Of(Fixtures.StoryDossier)!;
        Assert.Equal(3, InterviewEngine.RecapStretches(outline));   // two written steps: the map recap's three
        outline.Steps.InsertRange(2, Enumerable.Repeat(outline.Steps[1], 9));
        Assert.Equal(6, InterviewEngine.RecapStretches(outline));   // eleven: about two a stretch
    }

    [Fact]
    public void AnOverrunTagStaysWithinTheFirstSentenceAndAWrittenStepAsksItsExitFirst()
    {
        var close = new Directive.StepOverrun().TextFor(SessionFormat.SystemDesign);
        Assert.True(close.Contains("one sentence at most", StringComparison.Ordinal)
                    && close.Contains("Then the tag, at the start of a sentence", StringComparison.Ordinal));
        var exit = new Directive.StepOverrunExit().TextFor(SessionFormat.SystemDesign);
        Assert.True(exit.Contains("end the reply on the step's exit check", StringComparison.Ordinal)
                    && !exit.Contains("tag", StringComparison.Ordinal));
    }

    [Fact]
    public void TheStepLineBeforeItsQuestionGivesTheFrame()
    {
        var step = Fixtures.StoryDossier.Teaching!.Lesson[0];
        var line = InterviewEngine.StoryState(step.Story!, step.Ask, new WalkState(new LessonOutline([]), asks: true), 1);
        Assert.Contains("Open the step with its frame, \"Views come in fast.\", on the board as it stands", line, StringComparison.Ordinal);
        Assert.Contains("\"What's the simplest way to count views?\"", line, StringComparison.Ordinal);
    }
}
