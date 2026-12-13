using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// A stepped Socratic lesson: a Socratic lesson on a question with a lesson outline goes by the walkthrough's steps. Each step
/// is framed, then its one deciding question is asked and the teacher waits; once it is answered, the rest of the step carries
/// on by itself (`StepsCarryOnTests`); the second mentor writes each step's question; the code step is the learner's own.
public class StepsTests
{
    private const string Intro = "Hi, I'm Sam. We'll take this one step by step, and I'll ask you one question a step. Ready to start?";

    private static Harness MakeHarness(ProblemDossier? dossier = null, SessionPurpose purpose = SessionPurpose.Learn,
                                       TeachingStyle? style = TeachingStyle.Socratic, bool thinker = false) =>
        new(thinkerEnabled: thinker, purpose: purpose, dossier: dossier ?? Fixtures.WalkDossier, teachingStyle: style);

    /// Starts the lesson with its opening and these replies queued behind it, and waits until the opening was heard.
    private static async Task Begin(Harness h, params string[] replies)
    {
        h.Talker.Enqueue(Intro);
        foreach (var reply in replies) h.Talker.Enqueue(reply);
        await h.Engine.Start();
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
    }

    /// The learner types a turn, and the reply to it is heard as interviewer line `line`.
    private static async Task Answer(Harness h, string text, int line)
    {
        await h.Engine.CandidateTyped(text);
        await h.SpokenLine(line);
        await Fakes.Eventually($"line {line} heard", async () => await h.Read(e => e.Utterance) is null && h.Output!.Lines.Count >= line);
    }

    private static Task<WalkState?> Walk(Harness h) => h.Read(e => e.Walk);

    // MARK: Which lessons step

    [Fact]
    public async Task ASocraticLessonOnAnOutlineGoesByItsSteps()
    {
        static InterviewConfig Config(ProblemDossier d, TeachingStyle? style = TeachingStyle.Socratic, SessionPurpose purpose = SessionPurpose.Learn) =>
            new(d, purpose: purpose) { TeachingStyle = style };
        Assert.True(PromptName.Steps(Config(Fixtures.WalkDossier)));
        Assert.True(PromptName.Steps(Config(Fixtures.WalkDossier, style: null)));   // no style is Socratic
        Assert.True(PromptName.Steps(Config(Fixtures.Dossier)) && PromptName.Steps(Config(Fixtures.SqlWalkDossier))
                    && PromptName.Steps(Config(Fixtures.BuildWalkDossier)));
        Assert.False(PromptName.Steps(Config(Fixtures.WalkDossier, style: TeachingStyle.Walkthrough)));   // a walkthrough walks
        Assert.False(PromptName.Steps(Config(Fixtures.WalkDossier, purpose: SessionPurpose.Help)));   // help keeps today's Socratic
        Assert.False(PromptName.Steps(Config(Fixtures.WalkDossier, purpose: SessionPurpose.Interview)));
        Assert.True(!PromptName.Steps(Config(Fixtures.DesignDossier)) && !PromptName.Steps(Config(Fixtures.SocraticDossier)),
                    "no outline: today's Socratic");
        Assert.Equal(PromptName.DesignLearnSteps, PromptName.Speaker(Config(Fixtures.WalkDossier)));
        Assert.Equal(PromptName.LearnSteps, PromptName.Speaker(Config(Fixtures.Dossier)));
        Assert.Equal(PromptName.LearnSteps, PromptName.Speaker(Config(Fixtures.SqlWalkDossier)));
        Assert.Equal(PromptName.BuildLearnSteps, PromptName.Speaker(Config(Fixtures.BuildWalkDossier)));
        Assert.Equal(PromptName.DesignLearnThinker, PromptName.Watcher(Config(Fixtures.WalkDossier)));   // the second mentor's own prompt, with a slot

        var h = MakeHarness();
        var (stepping, walking) = (await h.Read(e => e.Stepping), await h.Read(e => e.Walking));
        Assert.True(stepping && !walking);
        var s = await h.Read(e => e.Settings);
        Assert.True(s.OutputFilter.MaxSentences == 4 && s.OutputFilter.MaxWords == 60 && s.OutputFilter.KeepsClosingQuestion);
        Assert.True(s.OutputFilter.LongFormMaxSentences == 5 && s.OutputFilter.LongFormMaxWords == 85, "the recap's and a step opening's caps");
        Assert.True(s.OutputFilter.ShortAnswerMaxSentences == 3 && s.OutputFilter.ShortAnswerMaxWords == 55, "an answer to a short question");
        Assert.True(await MakeHarness(thinker: true).Read(e => e.Settings.ThinkerSchedule.Enabled), "the second mentor stays on");
        Assert.False(await MakeHarness(dossier: Fixtures.DesignDossier).Read(e => e.Stepping));
        Assert.False(await MakeHarness(purpose: SessionPurpose.Help, style: null).Read(e => e.Stepping));
    }

    // MARK: The lesson

    [Fact]
    public async Task TheOpeningSaysHowTheStepsGoAndNothingCarriesOn()
    {
        var h = MakeHarness();
        await Begin(h);
        var opening = StateText(h.TalkerRequests[0]);
        Assert.True(opening.Contains("asking them one question a step", StringComparison.Ordinal)
                    && opening.Contains("start it with [STEP 1]", StringComparison.Ordinal)
                    && opening.Contains("Don't ask whether they're ready.", StringComparison.Ordinal));
        Assert.Contains("Lesson: 5 steps, none started yet. Next: step 1, \"The question: who uses the system", opening, StringComparison.Ordinal);
        Assert.Contains("opened with [STEP 1] at the start of this reply, the opening.", opening, StringComparison.Ordinal);
        var progress = (await h.Snapshot()).Lesson;
        Assert.NotNull(progress);
        Assert.True(progress.Asks && !progress.WaitingForGoOn && progress.Titles.Count == 5);
        await h.Engine.GoOn();
        await h.Advance(20);
        Assert.True(h.Talker.RequestCount == 1, "no carry-on and no Go on: it waits for the learner");
    }

    [Fact]
    public async Task TheOpeningOpensStepOneAndWaitsOnItsQuestion()
    {
        var h = MakeHarness();
        h.Talker.Enqueue("[STEP 1] Hi, I'm Sam. We'll take this one step by step. Shoppers read their carts. What must it do first?");
        await h.Engine.Start();
        await Fakes.Eventually("opening heard, on step 1",
            async () => await h.Read(e => e.Walk?.Current) == 0 && await h.Read(e => e.Utterance) is null);
        Assert.True((await h.Snapshot()).ProblemRevealed);
        var w = await h.Read(e => e.Walk);
        Assert.True(w?.AskedIn == 0 && w?.AnsweredIn is null, "the opening asked step 1's question");
        await h.Advance(20);
        Assert.True(h.Talker.RequestCount == 1, "step 1's question waits for the learner");
    }

    [Fact]
    public async Task AStepIsFramedThenItsQuestionIsAskedAndAnswered()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Here's who uses it: shoppers, a million a day. What must it do for them first?",
                    "Yes. They read far more than they write. So the reads come first.");
        await Answer(h, "Yes, ready.", line: 2);
        await Fakes.Eventually("on step 1", async () => (await h.Snapshot()).Lesson?.Current == 0);
        var w = await Walk(h);
        Assert.True(w?.AskedIn == 0 && w.AnsweredIn is null);
        Assert.Contains("Its deciding question: asked. Their next words are their answer", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await Answer(h, "Show them their cart.", line: 3);
        w = await Walk(h);
        Assert.Equal(0, w?.AnsweredIn);
        var asked = StateText(h.TalkerRequests[2]);
        Assert.Contains("Its deciding question: asked and answered. Explain the rest of the step", asked, StringComparison.Ordinal);
        Assert.Contains("Next: step 2, \"What must it do?\", opened with [STEP 2] once this step's goal is met.", asked, StringComparison.Ordinal);
        Assert.True(!asked.Contains("check-in", StringComparison.Ordinal) && !asked.Contains("Any questions so far", StringComparison.Ordinal));
        Assert.Equal(Phase.Approach, await h.Phase());   // the stage follows the step
        await h.Advance(20);
        Assert.True(h.Talker.RequestCount >= 4 && StateText(h.TalkerRequests[3]).Contains("Carry on the lesson", StringComparison.Ordinal),
                    "once answered, the rest of the step carries on by itself");
    }

    [Fact]
    public async Task AStepThatOpensFreshAsksItsQuestionAgain()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes, show the cart.",
                    "[STEP 2] Now what it must store. Which two things does it keep?");
        await Answer(h, "Ready.", line: 2);
        await Answer(h, "Show the cart.", line: 3);
        var w = await Walk(h);
        Assert.Equal(0, w?.AnsweredIn);
        await h.Advance(5);
        await h.SpokenLine(4);
        await Fakes.Eventually("on step 2", async () => (await h.Snapshot()).Lesson?.Current == 1);
        w = await Walk(h);
        Assert.True(w?.AskedIn == 1 && w.AnsweredIn is null, "a new step's question is not answered yet");
    }

    [Fact]
    public async Task APickedStepGoesThere()
    {
        var h = MakeHarness();
        await Begin(h);
        h.Talker.Enqueue("[STEP 3] Let's go to reads. Where does a read go first?");
        await h.Engine.PickStep(3);
        await Fakes.Eventually("asked", () => h.Talker.Requests.Any(r => StateText(r).Contains("They picked step 3", StringComparison.Ordinal)));
        await Fakes.Eventually("there", async () => (await h.Snapshot()).Lesson?.Current == 2);
        await Fakes.Eventually("its question asked", async () => (await Walk(h))?.AskedIn == 2);
    }

    [Fact]
    public async Task AMoveTagIsRefusedWhileOnTheSteps()
    {
        var h = MakeHarness();
        await Begin(h, "[TO_DESIGN] Let's draw it.", "[STEP 1] Shoppers read their carts.");
        await h.Engine.CandidateTyped("Ready.");
        await Fakes.Eventually("asked again", () => h.Talker.RequestCount >= 3);
        Assert.True(StateText(h.TalkerRequests[2]).Contains("a walkthrough moves by its steps", StringComparison.Ordinal)
                    || StateText(h.TalkerRequests[2]).Contains("Don't use that tag now", StringComparison.Ordinal));
    }

    // MARK: The second mentor

    [Fact]
    public async Task TheSecondMentorIsToldTheStepAndRunsWhenOneOpens()
    {
        var h = MakeHarness(thinker: true);
        await Begin(h, "[STEP 1] Here's who uses it: shoppers, a million a day.");
        await Answer(h, "Ready.", line: 2);
        await h.Advance(30);
        var runs = h.Thinker.Requests.Select(r => string.Join("\n", r.Messages.Select(m => m.Text))).ToList();
        var opened = runs.LastOrDefault(r => r.Contains("stepOpened", StringComparison.Ordinal));
        Assert.True(opened is not null, "a run for the step that opened");
        Assert.Contains("Lesson: 5 steps, on step 1, \"The question: who uses the system", opened, StringComparison.Ordinal);
        Assert.True(opened.Contains("Its deciding question: not asked yet.", StringComparison.Ordinal)
                    && opened.Contains("Next: step 2, \"What must it do?\"", StringComparison.Ordinal));
        var prompt = new ThinkerSession(h.Engine.Config).SystemPrompt;
        Assert.Contains("the first playbook line is always the deciding question", prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("deciding question", new ThinkerSession(new InterviewConfig(Fixtures.DesignDossier, purpose: SessionPurpose.Learn)).SystemPrompt,
                              StringComparison.Ordinal);   // today's Socratic mentor has no such line
    }

    // MARK: The code step

    [Fact]
    public async Task TheCodeStepIsTheirsAtOnceWithNoSolutionShown()
    {
        var h = MakeHarness(dossier: Fixtures.CodingWalkDossier);
        var outline = LessonOutline.Of(Fixtures.CodingWalkDossier);
        Assert.NotNull(outline);
        var codeStep = outline.CodeStep;
        Assert.NotNull(codeStep);
        await Begin(h, $"[STEP {codeStep}] A tempting idea: compare neighbours. Why does it fail?",
                    $"[STEP {codeStep + 1}] Now it's yours to write. The starter code is in your editor.");
        await Answer(h, "Ready.", line: 2);
        var before = await h.Read(e => e.LessonLine());
        Assert.NotNull(before);
        Assert.True(!before.Contains("def has_pair_with_gap", StringComparison.Ordinal) && !before.Contains("The solution", StringComparison.Ordinal),
                    "no listing before the code step");
        Assert.Contains($"Next: step {codeStep + 1}, the code, which they write themselves", before, StringComparison.Ordinal);
        Assert.Null((await h.Snapshot()).Lesson?.CodeStep);   // the room has no solution to put up
        Assert.Null(await h.Engine.SolutionCode(CodeLanguage.Python));
        await Answer(h, "It misses pairs that aren't neighbours.", line: 3);
        await Fakes.Eventually("their turn", async () => (await h.Snapshot()).Lesson?.YourTurn == true);
        var (phase, stepping) = (await h.Phase(), await h.Read(e => e.Stepping));
        Assert.True(phase == Phase.Coding && !stepping);
        await h.Engine.ShowSolution(CodeLanguage.Python);
        Assert.Null((await h.Snapshot()).Lesson?.CodeShown);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return False\n");
        Assert.Contains("return False", await h.Read(e => e.Code), StringComparison.Ordinal);   // their code counts
        var line = await h.Read(e => e.LessonLine());
        Assert.NotNull(line);
        Assert.StartsWith("Lesson: the code step, their turn. They write it themselves", line, StringComparison.Ordinal);
        Assert.Contains("the lesson's last steps come as the later stages: Cost and edge cases, A variant.", line, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABuildLessonsCodeStepIsTheBuildStage()
    {
        var h = MakeHarness(dossier: Fixtures.BuildWalkDossier);
        Assert.Equal("lend", await h.Read(e => e.BuildStage));   // every stage open, as a walkthrough's
        var outline = LessonOutline.Of(Fixtures.BuildWalkDossier);
        Assert.NotNull(outline);
        var code = outline.CodeStep;
        Assert.NotNull(code);
        await Begin(h, $"[STEP {code + 1}] Now it's yours to build. The starter is in your editor.");
        await Answer(h, "Ready.", line: 2);
        await Fakes.Eventually("their turn", async () => (await h.Snapshot()).Lesson?.YourTurn == true);
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.Contains("They build it themselves", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
    }

    // MARK: Prompts

    [Fact]
    public void TheTeachersPromptGoesStepByStepWithOneQuestionEach()
    {
        foreach (var (dossier, language, opening) in new[]
                 {
                     (PromptSnapshotTests.WalkDossier(Fixtures.DesignDossier), CodeLanguage.Python, "one system design question"),
                     (Fixtures.CodingWalkDossier, CodeLanguage.Python, "one coding problem"), (Fixtures.SqlWalkDossier, CodeLanguage.Sql, "one coding problem"),
                     (Fixtures.BuildWalkDossier, CodeLanguage.Python, "one low-level design problem"),
                 })
        {
            var config = new InterviewConfig(dossier, language: language, interviewerName: "Sam", candidateName: "Ada", purpose: SessionPurpose.Learn)
            {
                TeachingStyle = TeachingStyle.Socratic,
            };
            var p = new TalkerPrompt(config).SystemPrompt;
            Assert.Contains(opening, p, StringComparison.Ordinal);
            Assert.True(p.Contains("This is a lesson that goes step by step", StringComparison.Ordinal) && p.Contains("# Each step", StringComparison.Ordinal));
            Assert.True(p.Contains("- The deciding question.", StringComparison.Ordinal)
                        && p.Contains("A right answer that isn't the one in your notes is right.", StringComparison.Ordinal));
            Assert.True(p.Contains("[STEP n]", StringComparison.Ordinal) && p.Contains("Open step n with [STEP n]", StringComparison.Ordinal),
                        "the outline, numbered for its tags");
            Assert.True(!p.Contains("Go on", StringComparison.Ordinal) || !p.Contains("press Go on", StringComparison.Ordinal), "no Go on");
            Assert.True(!p.Contains("[YOUR_TURN]", StringComparison.Ordinal) && !p.Contains("[CODE ", StringComparison.Ordinal), "no solution walked");
            Assert.DoesNotContain("carries on with your next stretch by itself", p, StringComparison.Ordinal);
            Assert.Empty(PromptLibrary.Placeholders(p));
            if (!dossier.IsDesign) Assert.True(p.Contains("# The code step", StringComparison.Ordinal) && p.Contains("Nothing of the", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void TheSummaryOfASteppedLessonSaysWhatEachStepSettled()
    {
        static ChatRequest Request(ProblemDossier dossier, TeachingStyle? style)
        {
            var config = new InterviewConfig(dossier, language: CodeLanguage.Python, purpose: SessionPurpose.Learn) { TeachingStyle = style };
            return new LearnSummaryGenerator().Request(new ReportInput(
                config, transcript: [], codeTimeline: [], testRuns: [], evidence: [], finalNotebook: null, phaseTimeline: [],
                hintLevelGiven: 0, endReason: EndReason.Completed, elapsed: 900));
        }
        foreach (var dossier in new[] { PromptSnapshotTests.WalkDossier(Fixtures.DesignDossier), Fixtures.CodingWalkDossier, Fixtures.BuildWalkDossier })
        {
            var steps = Request(dossier, TeachingStyle.Socratic);
            Assert.Equal(LearnSummary.WalkSchema, steps.JsonSchema);   // covered and questions, as a walkthrough's
            Assert.True(steps.System[0].Text.Contains("after a step-by-step lesson", StringComparison.Ordinal)
                        && steps.System[0].Text.Contains("one deciding question", StringComparison.Ordinal));
            Assert.Empty(PromptLibrary.Placeholders(steps.System[0].Text));
        }
        Assert.Equal(LearnSummary.Schema, Request(Fixtures.SocraticDossier, TeachingStyle.Socratic).JsonSchema);   // no outline: today's
    }
}
