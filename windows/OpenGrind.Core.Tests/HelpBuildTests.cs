namespace OpenGrind.Core.Tests;

/// Help on a Build question: the Build lesson's prompts take help's slots, and the engine joins the
/// attempt at its own stage, with its skipped stages holding nothing shut.
public class HelpBuildTests
{
    /// The Build fixture with a test per stage, and the round's notes, so `ForBuildRound(format)` can make each format's round.
    internal static ProblemDossier Dossier(BuildFormat format = BuildFormat.Implementation)
    {
        var d = Fixtures.BuildDossier(format);
        // A Build question's class: a run covers only the stages open.
        d.Signature = new Signature.Design(new DesignSignature("Shelf", [], []));
        d.Tests =
        [
            new TestCase("fill-a", [], 1, visible: true, stage: "fill"),
            new TestCase("empty-a", [], 1, visible: true, stage: "empty"),
            new TestCase("lend-a", [], 1, visible: true, stage: "lend"),
        ];
        return d;
    }

    internal static RunResult Run(Dictionary<string, bool> passed)
    {
        var cases = new[] { "fill-a", "empty-a", "lend-a" }.Where(passed.ContainsKey)
            .Select(id => new CaseResult(id, passed[id], visible: true, args: [], expected: 1, actual: passed[id] ? 1 : 0)).ToList();
        return new RunResult(cases.All(c => c.Passed) ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, CodeLanguage.Python, cases, wallTimeMs: 5);
    }

    internal static HelpSeed Seed(HelpSeed.BuildAttempt attempt) =>
        new(code: "=== shelf.py ===\nclass Shelf:\n    def put(self): return 1\n", openSeconds: 600, build: attempt);

    [Fact]
    public void ABuildHelpPromptSaysItJoinedTheAttempt()
    {
        var staged = new HelpSeed.BuildAttempt(BuildFormat.MachineCoding, stage: "empty", skipped: ["fill"]);
        var config = new InterviewConfig(Dossier(), mode: IOMode.Text, purpose: SessionPurpose.Help) { Help = Seed(staged) };
        var teacher = new TalkerPrompt(config).SystemPrompt;
        Assert.True(teacher.Contains("# Joining their attempt", StringComparison.Ordinal) && teacher.Contains("Open for 10:00 before help was asked for.", StringComparison.Ordinal));
        Assert.True(teacher.Contains("They were practising machine coding", StringComparison.Ordinal) && teacher.Contains("They skipped stage 1 of 3, Fill", StringComparison.Ordinal));
        Assert.True(teacher.Contains("- Intro: none.", StringComparison.Ordinal) && teacher.Contains("The full solution is not yours to give", StringComparison.Ordinal));
        Assert.True(!teacher.Contains("Their written summary comes after the session", StringComparison.Ordinal)
            && !teacher.Contains("say their summary is on its way", StringComparison.Ordinal));
        Assert.Empty(PromptLibrary.Placeholders(teacher));
        var mentor = new ThinkerSession(config).SystemPrompt;
        Assert.True(mentor.Contains("This session joined their own practice partway", StringComparison.Ordinal)
            && mentor.Contains("a later help session on this question", StringComparison.Ordinal));
        Assert.Contains("then say the solution button has it", mentor, StringComparison.Ordinal);

        var classic = new InterviewConfig(Dossier(BuildFormat.Classic), mode: IOMode.Text, purpose: SessionPurpose.Help)
        {
            Help = Seed(new HelpSeed.BuildAttempt(BuildFormat.Classic, drawnOut: ["Where do books go?"])),
        };
        var talk = new TalkerPrompt(classic).SystemPrompt;
        Assert.True(talk.Contains("They were practising the classic round", StringComparison.Ordinal)
            && talk.Contains("they have drawn out \"Where do books go?\".", StringComparison.Ordinal));

        // A Build lesson keeps its own words.
        var lesson = new InterviewConfig(Dossier(), mode: IOMode.Text, purpose: SessionPurpose.Learn);
        var teaching = new TalkerPrompt(lesson).SystemPrompt;
        Assert.True(!teaching.Contains("Joining their attempt", StringComparison.Ordinal) && teaching.Contains("Ask what things in it they'd start from", StringComparison.Ordinal));
        Assert.True(teaching.Contains("a class at a time", StringComparison.Ordinal) && teaching.Contains("the decision that shaped the design most", StringComparison.Ordinal));
        Assert.Contains("the classes and their jobs in a few plain sentences", new ThinkerSession(lesson).SystemPrompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheEngineJoinsAtTheAttemptsStage()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, dossier: Dossier(),
                            help: Seed(new HelpSeed.BuildAttempt(BuildFormat.Implementation, stage: "empty")));
        await h.Engine.Start();
        Assert.Equal("empty", await h.Read(e => e.BuildStage));
        Assert.Equal("fill", await h.Read(e => e.BuildStagePassed));
        Assert.True((await h.Read(e => e.BuildStageLine))?.Contains("stage 2 of 3, Empty", StringComparison.Ordinal) == true);
    }

    [Fact]
    public async Task ASkippedStageHoldsNothingShut()
    {
        var h = new Harness(mode: IOMode.Text, talkerFallback: _ => ScriptedChatModel.Reply.Text("[WAIT]"), purpose: SessionPurpose.Help, dossier: Dossier(),
                            help: Seed(new HelpSeed.BuildAttempt(BuildFormat.Implementation, stage: "empty", skipped: ["fill"])));
        await h.Engine.Start();
        await h.Engine.OnActor(e => e.OpenNextBuildStage(Run(new() { ["fill-a"] = false, ["empty-a"] = false })));
        Assert.True(await h.Read(e => e.BuildStage) == "empty", "the open stage's own test fails");
        await h.Engine.OnActor(e => e.OpenNextBuildStage(Run(new() { ["fill-a"] = false, ["empty-a"] = true })));
        Assert.True(await h.Read(e => e.BuildStage) == "lend", "the skipped stage's failing test doesn't hold it shut");

        // Without help, every test of the stages open must pass, as before.
        var lesson = new Harness(mode: IOMode.Text, dossier: Dossier());
        await lesson.Engine.OnActor(e => e.OpenNextBuildStage(Run(new() { ["fill-a"] = true })));
        Assert.Equal("empty", await lesson.Read(e => e.BuildStage));
    }

    [Fact]
    public void ClassicJoinsOnTheWorkNotOnAFailingRun()
    {
        var failing = new TestRunRecord(at: 60, code: "x", result: Run(new() { ["fill-a"] = false }));
        var classic = new HelpSeed(code: "x", runs: [failing], starter: "", build: new HelpSeed.BuildAttempt(BuildFormat.Classic));
        Assert.Equal(Phase.Coding, classic.JoinStage(""));  // classic's tests don't decide it
        var staged = new HelpSeed(code: "x", runs: [failing], build: new HelpSeed.BuildAttempt(BuildFormat.Implementation, stage: "fill"));
        Assert.Equal(Phase.Testing, staged.JoinStage(""));
        // The room's own starter is not theirs.
        Assert.Equal(Phase.Approach, new HelpSeed(code: "# note\n", starter: "# note\n").JoinStage("something else"));
    }

    [Fact]
    public void MachineCodingRunsAsImplementation()
    {
        var dossier = Dossier();
        dossier.Build!.Dossier = new BuildDossier(
            clarifications: [], entities: [], approaches: [], wrongApproaches: [], hints: [], deepDives: [], followUps: [], rubric: [],
            neverReveal: [], interviewerNotes: "");
        Assert.Equal(BuildFormat.Implementation, dossier.ForBuildRound(BuildFormat.MachineCoding)?.BuildRound?.Format);
        Assert.Equal(BuildFormat.Classic, dossier.ForBuildRound(BuildFormat.Classic)?.BuildRound?.Format);
    }
}
