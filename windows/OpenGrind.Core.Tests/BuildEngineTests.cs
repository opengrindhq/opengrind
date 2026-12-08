namespace OpenGrind.Core.Tests;

/// A Build round on the shared engine: stages open on a pass, and the round moves on what the work shows.
/// Both rules were fixed after real mock failures: a round stuck in class design over passing code, and a pass that opened
/// the last stage read as the end of the build.
internal static partial class Fixtures
{
    public static ProblemDossier BuildDossier(BuildFormat format = BuildFormat.Implementation)
    {
        var d = Dossier;
        d.Id = "lld-shelf";
        d.Title = "Shelf";
        d.Build = new BuildBlueprint(
            formats: [BuildFormat.Classic, BuildFormat.Implementation], scenario: new BuildScenario(opener: "Design a shelf.", brief: "A shelf of books."),
            requirements: [], stages: [new BuildStage(id: "fill", title: "Fill", goal: "Put books on it."),
                                       new BuildStage(id: "empty", title: "Empty", goal: "Take them off."),
                                       new BuildStage(id: "lend", title: "Lend", goal: "Lend a book out.")],
            twists: [new BuildTwist(id: "share", say: "Two shelves share one catalog.", listenFor: [])],
            design: new BuildDesign(overview: ""), methodStages: []);
        d.BuildRound = new BuildRoundNotes(format);
        return d;
    }
}

/// Swift's `extension InterviewEngine` test helpers; each runs on the engine's scheduler, as an `await` on the actor does.
internal static class BuildEngineTestHelpers
{
    extension(InterviewEngine engine)
    {
        public Task RecordRunForTest(RunResult result) =>
            engine.Actor.Run(() => engine.TestRuns.Add(new TestRunRecord(engine.Elapsed, engine.Code, result)));

        public Task MoveForTest(Phase target) => engine.Actor.Run(() => engine.SetPhase(target, reason: "test"));

        public Task SetCodeLinesForTest(int n) => engine.Actor.Run(() => { engine.CodeLinesWritten = n; });

        public Task OpenNextBuildStageForTest(RunResult after) => engine.Actor.Run(() => engine.OpenNextBuildStage(after));

        public Task CheckBuildPhasesForTest() => engine.Actor.Run(() => engine.CheckBuildPhases());
    }
}

/// Build round: stages and phases.
public class BuildEngineTests
{
    /// A pass opens the next stage and records the stage it covered; a failing run opens nothing.
    [Fact]
    public async Task APassOpensTheNextStage()
    {
        var h = new Harness(mode: IOMode.Text, dossier: Fixtures.BuildDossier());
        var engine = h.Engine;
        Assert.Equal("fill", await h.Read(e => e.BuildStage));
        await engine.OpenNextBuildStageForTest(Fixtures.PassingRun);
        Assert.True(await h.Read(e => e.BuildStage) == "fill", "one failing test keeps the stage shut");
        Assert.Null(await h.Read(e => e.BuildStagePassed));
        await engine.OpenNextBuildStageForTest(Fixtures.AllPassRun);
        Assert.Equal("empty", await h.Read(e => e.BuildStage));
        Assert.Equal("fill", await h.Read(e => e.BuildStagePassed));
        var directives = await h.Read(e => e.PendingDirectives.ToList());
        Assert.Contains(directives, d => d is Directive.StageOpened { Label: "stage 2 of 3, Empty" });
        await engine.OpenNextBuildStageForTest(Fixtures.AllPassRun);
        await engine.OpenNextBuildStageForTest(Fixtures.AllPassRun);
        Assert.True(await h.Read(e => e.BuildStage) == "lend", "nothing opens after the last stage");
        Assert.Equal("lend", await h.Read(e => e.BuildStagePassed));
    }

    /// A classic round has no stages to open.
    [Fact]
    public async Task ClassicHasNoStages()
    {
        var h = new Harness(mode: IOMode.Text, dossier: Fixtures.BuildDossier(format: BuildFormat.Classic));
        Assert.Null(await h.Read(e => e.BuildStage));
        await h.Engine.OpenNextBuildStageForTest(Fixtures.AllPassRun);
        Assert.Null(await h.Read(e => e.BuildStage));
    }

    /// A run moves the round to Build, and only a pass of the last stage moves it to Test.
    [Fact]
    public async Task PhasesFollowTheWork()
    {
        var h = new Harness(mode: IOMode.Text, dossier: Fixtures.BuildDossier());
        var engine = h.Engine;
        await h.StartThroughIntro();
        await engine.CheckBuildPhasesForTest();
        Assert.True(await h.Phase() == Phase.Clarify, "nothing built yet");
        await engine.RecordRunForTest(Fixtures.PassingRun);
        await engine.CheckBuildPhasesForTest();
        Assert.True(await h.Phase() == Phase.Coding, "a run means they are building");
        await engine.OpenNextBuildStageForTest(Fixtures.AllPassRun);
        await engine.CheckBuildPhasesForTest();
        Assert.True(await h.Phase() == Phase.Coding, "a pass that opens a stage is not the end of the build");
        await engine.OpenNextBuildStageForTest(Fixtures.AllPassRun);
        await engine.OpenNextBuildStageForTest(Fixtures.AllPassRun);
        await engine.CheckBuildPhasesForTest();
        Assert.True(await h.Phase() == Phase.Testing, "every stage passes");
    }

    /// Code of their own moves a round in class design to Build.
    [Fact]
    public async Task CodeMeansBuilding()
    {
        var h = new Harness(mode: IOMode.Text, dossier: Fixtures.BuildDossier(format: BuildFormat.Classic));
        var engine = h.Engine;
        await h.StartThroughIntro();
        await engine.MoveForTest(Phase.Approach);
        await engine.SetCodeLinesForTest(InterviewEngine.BuildingLines);
        await engine.CheckBuildPhasesForTest();
        Assert.Equal(Phase.Coding, await h.Phase());
    }
}
