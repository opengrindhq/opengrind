using System.Text.Json.Serialization.Metadata;
using OpenGrind.Core;
using OpenGrind.Data;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Session.Tests;

/// A blueprint of two main stages and one twist stage, in our own words.
internal static class BuildFixtures
{
    public static BuildBlueprint Blueprint => new(
        formats: [BuildFormat.Classic, BuildFormat.MachineCoding, BuildFormat.Implementation],
        scenario: new BuildScenario("Design a shelf.", "A shelf holds books."),
        requirements:
        [
            new BuildRequirement("fill", "fill", "Books go on the left.", "Where do books go?", "On the left."),
            new BuildRequirement("empty", "empty", "Taking the last book empties it.", "What empties it?", "The last book."),
            new BuildRequirement("tag", "tag", "A tag names a book.", "How are tags used?", "They name a book."),
        ],
        stages:
        [
            new BuildStage("fill", "Fill", "Put books on."),
            new BuildStage("empty", "Empty", "Take books off."),
            new BuildStage("tag", "Tag", "Name books."),
        ],
        twists: [new BuildTwist("tag", "Now books have tags.", ["A tag is its own thing."], stage: "tag")],
        design: new BuildDesign("A shelf and its books."),
        methodStages: new() { ["put"] = "fill", ["take"] = "empty", ["name_of"] = "tag" });

    public static ProblemDossier Dossier()
    {
        var dossier = new ProblemDossier(
            id: "shelf-of-books", title: "Shelf", difficulty: Difficulty.Easy, topics: [], statement: "A shelf.", examples: [], constraints: [],
            signature: new Signature.Design(new DesignSignature("Shelf", [],
            [
                new DesignSignature.Method("put", [], new ValueType.Int()), new DesignSignature.Method("take", [], new ValueType.Int()),
                new DesignSignature.Method("name_of", [], new ValueType.String()),
            ])),
            clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [],
            tests:
            [
                new TestCase("fill-a", [], 1, visible: true, stage: "fill"),
                new TestCase("fill-b", [], 1, visible: false, stage: "fill"),
                new TestCase("empty-a", [], 1, visible: true, stage: "empty"),
                new TestCase("tag-a", [], 1, visible: true, stage: "tag"),
            ],
            followUps: [], timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "test fixture");
        dossier.Build = Blueprint;
        return dossier;
    }

    public static RunResult Result(ProblemDossier dossier, HashSet<string>? failing = null, RunResult.StatusType? status = null)
    {
        failing ??= [];
        var cases = dossier.Tests.Select(t => new CaseResult(t.Id, passed: !failing.Contains(t.Id), visible: t.Visible, args: t.Args, expected: t.Expected, actual: 1)).ToList();
        return new RunResult(status ?? (failing.Count == 0 ? RunResult.StatusType.Passed : RunResult.StatusType.Failed), CodeLanguage.Python, cases, wallTimeMs: 1);
    }

    public static BuildProject Project(Dictionary<string, string>? extra = null)
    {
        var files = new Dictionary<string, string> { ["solution.py"] = "class Shelf:\n    pass\n" };
        foreach (var (path, text) in extra ?? []) files.TryAdd(path, text);
        return new BuildProject(CodeLanguage.Python, files, "solution.py");
    }
}

/// Build stage rules.
public class BuildProgressTests
{
    private readonly ProblemDossier dossier = BuildFixtures.Dossier();

    private BuildProgress.Change Run(BuildProgress progress, HashSet<string>? failing = null)
    {
        var narrowed = dossier.ForBuildStage(progress.Scope);
        return progress.Record(BuildFixtures.Result(narrowed, failing), narrowed, 10);
    }

    [Fact]
    public void ImplementationOpensTheNextStageWhenEveryTestSoFarPasses()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Implementation);
        Assert.Equal("fill", progress.Scope);
        Assert.Equal(new BuildProgress.Change.None(), Run(progress, ["fill-b"])); // a failing hidden test keeps it shut
        Assert.Equal("fill", progress.Stage);
        Assert.Equal(new BuildProgress.Change.Opened("empty"), Run(progress));
        Assert.Equal(["fill", "empty"], progress.Reached.Select(s => s.Id));
        Assert.Equal(["fill"], progress.Passed);
        Assert.False(progress.CountsAsSolved); // one stage passed doesn't solve it
        Assert.Equal(new BuildProgress.Change.Opened("tag"), Run(progress)); // twist stages open once every main stage passes
        Assert.True(progress.CountsAsSolved);
    }

    [Fact]
    public void ARunStaysInsideItsStageAndCarriesTheEarlierOnes()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Implementation);
        Assert.Equal(["fill-a", "fill-b"], dossier.ForBuildStage(progress.Scope).Tests.Select(t => t.Id));
        Run(progress);
        Assert.Equal(["fill-a", "fill-b", "empty-a"], dossier.ForBuildStage(progress.Scope).Tests.Select(t => t.Id)); // an earlier stage breaking must show
    }

    [Fact]
    public void ANarrowRunNeverReachesTheVerdict()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Implementation);
        Run(progress);
        Assert.Null(progress.LatestFullRun); // passing stage 1 of a question with more must not read as solved
    }

    [Fact]
    public void ATwistThatFailsNeitherLowersNorRaisesTheVerdict()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Implementation, stage: "tag");
        Assert.True(progress.IsFullRun);
        Run(progress, ["tag-a"]);
        Assert.Equal(3, progress.LatestFullRun?.Total); // only the main stages' tests count
        Assert.True(progress.LatestFullRun?.PassedEveryTest);
        Assert.True(progress.CountsAsSolved);
        Run(progress, ["empty-a"]);
        Assert.False(progress.CountsAsSolved); // a main test failing in the latest full run does
    }

    [Fact]
    public void ALiveChangeThatIsntBuiltYetOrThatThrowsNeverLowersTheVerdict()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.MachineCoding);
        Assert.Equal(new BuildProgress.Change.LiveChangeOpened("tag"), Run(progress));
        Assert.True(progress.CountsAsSolved);
        // The new method isn't in the candidate's files yet, so the whole project fails to build and nothing runs.
        var narrowed = dossier.ForBuildStage(progress.Scope);
        var unbuilt = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Python, [], wallTimeMs: 1);
        progress.Record(unbuilt, narrowed, 20);
        Assert.Equal(10, progress.LatestFullRun?.At); // the earlier verdict stays
        Assert.True(progress.CountsAsSolved);
        // A twist test that throws: the main tests all ran and passed.
        progress.Record(BuildFixtures.Result(narrowed, ["tag-a"], RunResult.StatusType.RuntimeError), narrowed, 30);
        Assert.Equal(RunResult.StatusType.Passed, progress.LatestFullRun?.Status);
        Assert.True(progress.CountsAsSolved);
        // A main test failing still lowers it, and a project that no longer builds before any twist is a real record.
        progress.Record(BuildFixtures.Result(narrowed, ["empty-a"]), narrowed, 40);
        Assert.False(progress.CountsAsSolved);
    }

    [Fact]
    public void ATwistThatStopsTheRunCantReachTheMainTests()
    {
        // The order a page gives: every stage's examples, then the hidden tests.
        var page = dossier with { Tests = [.. dossier.Tests.Where(t => t.Visible), .. dossier.Tests.Where(t => !t.Visible)] };
        var narrowed = page.ForBuildStage("tag");
        Assert.Equal(["fill-a", "empty-a", "fill-b", "tag-a"], narrowed.Tests.Select(t => t.Id)); // every main test runs before a twist
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.MachineCoding);
        Assert.Equal(new BuildProgress.Change.LiveChangeOpened("tag"), Run(progress));
        progress.Record(BuildFixtures.Result(narrowed, ["tag-a"], RunResult.StatusType.Timeout), narrowed, 20);
        Assert.Equal(RunResult.StatusType.Passed, progress.LatestFullRun?.Status); // an infinite loop in the twist doesn't touch the verdict
        Assert.True(progress.CountsAsSolved);
    }

    [Fact]
    public void AProjectThatDoesntBuildWithNoTwistInScopeIsARealRecord()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.MachineCoding);
        var unbuilt = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Python, [], wallTimeMs: 1);
        progress.Record(unbuilt, dossier.ForBuildStage(progress.Scope), 5);
        Assert.Equal(RunResult.StatusType.CompileError, progress.LatestFullRun?.Status);
        Assert.False(progress.CountsAsSolved);
    }

    [Fact]
    public void SkippingOpensTheNextStageAndTheAttemptCanNoLongerCount()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Implementation);
        progress.Skip();
        Assert.Equal("empty", progress.Stage);
        Assert.Equal(["fill"], progress.Skipped);
        // A stage skipped on purpose doesn't hold the next one shut.
        Assert.Equal(new BuildProgress.Change.Opened("tag"), Run(progress, ["fill-a", "fill-b"]));
        Assert.False(progress.CountsAsSolved);
        Assert.Null(progress.TallyForHistory); // the attempt then reads as attempted
    }

    [Fact]
    public void MissingHiddenTestsOpenAStageButCantSolveIt()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.MachineCoding, testsMissing: true);
        Run(progress);
        Assert.True(progress.LatestFullRun?.PassedEveryTest);
        Assert.False(progress.CountsAsSolved);
        Assert.Null(progress.TallyForHistory);
    }

    [Fact]
    public void MachineCodingOpensTheLiveChangeAfterEveryMainTestPasses()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.MachineCoding);
        Assert.Null(progress.Scope); // the whole spec, from the start
        Assert.Equal(new BuildProgress.Change.None(), Run(progress, ["empty-a"]));
        Assert.Equal(new BuildProgress.Change.LiveChangeOpened("tag"), Run(progress));
        Assert.Equal("tag", progress.Scope);
        Assert.Equal(["fill", "empty", "tag"], progress.Reached.Select(s => s.Id));
        Assert.True(progress.CountsAsSolved);
    }

    [Fact]
    public void ClassicNeverJudgesAndNeverSolves()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Classic);
        Assert.Equal(new BuildProgress.Change.None(), Run(progress));
        Assert.Null(progress.LatestFullRun);
        Assert.Null(progress.TallyForHistory);
        Assert.False(progress.CountsAsSolved);
        Assert.Empty(progress.Reached); // classic shows no stages
    }

    [Fact]
    public void ARunStoppedEarlySaysNothingAboutTheTestsItDidntReach()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Implementation);
        var narrowed = dossier.ForBuildStage("fill");
        var full = BuildFixtures.Result(narrowed);
        var cut = full with { Cases = full.Cases.SkipLast(1).ToList(), Status = RunResult.StatusType.Timeout };
        Assert.Equal(new BuildProgress.Change.None(), progress.Record(cut, narrowed, 1));
        Assert.Empty(progress.Passed);
    }

    [Fact]
    public void AStageWhoseOwnTestsAllPassedIsCreditedWhenALaterStageTimesOut()
    {
        // Machine coding, whole spec in scope: the first stage passes, the second loops and the rest never run.
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.MachineCoding);
        var tests = dossier.Tests.ToList();
        tests.Insert(3, new TestCase("empty-b", [], 1, visible: false, stage: "empty"));
        var twoEmpty = dossier with { Tests = tests };
        var narrowed = twoEmpty.ForBuildStage(progress.Scope);
        Assert.Equal(["fill-a", "fill-b", "empty-a", "empty-b"], narrowed.Tests.Select(t => t.Id));
        Assert.Empty(progress.Passed);
        var run = BuildFixtures.Result(narrowed, status: RunResult.StatusType.Timeout);
        run.Cases[2] = run.Cases[2] with { Passed = false, Outcome = CaseResult.OutcomeType.Timeout };
        run.Cases[3] = new CaseResult(notRun: narrowed.Tests[3]);
        Assert.Equal(new BuildProgress.Change.None(), progress.Record(run, narrowed, 1)); // the gate stays shut
        Assert.Equal(["fill"], progress.Passed); // fill's own tests all ran and passed
    }

    [Fact]
    public void AResumedDraftKeepsItsPlace()
    {
        var progress = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Implementation, stage: "tag", skipped: ["empty", "gone"]);
        Assert.Equal("tag", progress.Stage);
        Assert.Equal(["empty"], progress.Skipped);
        Assert.Equal(["fill"], progress.Passed);
        var unknown = new BuildProgress(BuildFixtures.Blueprint, BuildFormat.Implementation, stage: "nope");
        Assert.Equal("fill", unknown.Stage); // a stage the catalog no longer has starts over
    }
}

/// Build draft store.
public class BuildDraftStoreTests
{
    private static BuildFiles Files(Dictionary<string, string>? extra = null)
    {
        var files = new BuildFiles(BuildFixtures.Project(extra));
        foreach (var path in (extra ?? []).Keys.Order(StringComparer.Ordinal)) files.Open(path);
        return files;
    }

    private static void Saved(BuildDraftStore store, BuildFiles files, BuildFormat format = BuildFormat.Implementation, string? stage = "fees") =>
        store.Save(files, "shelf-of-books", format, stage, ["fill"], 42);

    private static (BuildFiles Files, BuildDraftState State)? Load(BuildDraftStore store, BuildFormat format = BuildFormat.Implementation, CodeLanguage language = CodeLanguage.Python) =>
        store.Load("shelf-of-books", format, language, "solution.py");

    private static string Dir(TemporaryDirectory temp) => Path.Combine(temp.Url, "shelf-of-books", "implementation", "python");

    [Fact]
    public void ADraftComesBackAsItWasLeft()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        var original = Files(new() { ["models/book.py"] = "class Book: pass\n", ["util.py"] = "x = 1\n" });
        original.Open("util.py");
        Saved(store, original);
        var draft = Load(store) ?? throw new Xunit.Sdk.XunitException("no draft");
        Assert.Equivalent(original.Project, draft.Files.Project, strict: true);
        Assert.Equal("util.py", draft.Files.ActiveFile);
        Assert.Equal(original.OpenFiles, draft.Files.OpenFiles);
        Assert.Equal("fees", draft.State.Stage);
        Assert.Equal(["fill"], draft.State.SkippedStages);
        Assert.Equal(42, draft.State.Elapsed);
        Assert.True(store.Exists("shelf-of-books", BuildFormat.Implementation, CodeLanguage.Python));
    }

    [Fact]
    public void EachFormatAndLanguageHasItsOwnAndStartingOverClearsOne()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        Saved(store, Files(new() { ["a.py"] = "a\n" }));
        Saved(store, Files(new() { ["b.py"] = "b\n" }), format: BuildFormat.MachineCoding);
        Assert.Null(Load(store, language: CodeLanguage.Java)); // a draft in one language never fills another
        store.Clear("shelf-of-books", BuildFormat.Implementation, CodeLanguage.Python);
        Assert.Null(Load(store));
        Assert.Equal("b\n", Load(store, format: BuildFormat.MachineCoding)?.Files.Project.Files["b.py"]);
    }

    [Fact]
    public void ADraftWithARefusedPathIsIgnoredWhole()
    {
        foreach (var hostile in new[] { "../../escape.py", "/etc/passwd.py", "a//b.py", "spec.json", "json.py", ".hidden.py" })
        {
            using var temp = new TemporaryDirectory("opengrind-draft");
            var store = new BuildDraftStore(temp.Url);
            Saved(store, Files());
            var statePath = Path.Combine(Dir(temp), "state.json");
            var state = new Dictionary<string, JSONValue>(((JSONValue.Object)JSONValue.Parse(File.ReadAllBytes(statePath))).Value)
            {
                ["files"] = new List<JSONValue> { "solution.py", hostile },
            };
            File.WriteAllBytes(statePath, SettingsTests.Bytes(new JSONValue.Object(state)));
            Assert.True(Load(store) is null, hostile);
        }
    }

    [Fact]
    public void ASymbolicLinkIsNeverFollowed()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        Saved(store, Files(new() { ["a.py"] = "a\n" }));
        var secret = Path.Combine(temp.Url, "secret.txt");
        File.WriteAllText(secret, "secret");
        var link = Path.Combine(Dir(temp), "files", "a.py");
        File.Delete(link);
        TestEnvironment.CreateFileLinkOrSkip(link, secret);
        Assert.Null(Load(store));
    }

    [Fact]
    public void AFolderThatIsALinkIsNotFollowedEither()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        Saved(store, Files(new() { ["pkg/a.py"] = "a\n" }));
        var outside = Path.Combine(temp.Url, "outside");
        Directory.CreateDirectory(outside);
        File.WriteAllText(Path.Combine(outside, "a.py"), "a\n");
        var folder = Path.Combine(Dir(temp), "files", "pkg");
        Directory.Delete(folder, recursive: true);
        TestEnvironment.CreateFolderLink(folder, outside);
        Assert.Null(Load(store));
    }

    [Fact]
    public void AFileItListsBeingGoneMakesTheDraftUnreadable()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        Saved(store, Files(new() { ["a.py"] = "a\n" }));
        File.Delete(Path.Combine(Dir(temp), "files", "a.py"));
        Assert.Null(Load(store));
    }

    [Fact]
    public void ACrashBetweenWritingFilesAndTheStateLeavesTheOldDraftLoadable()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        Saved(store, Files(new() { ["a.py"] = "a\n" }));
        // What a crash after the new files and before state.json leaves.
        File.WriteAllText(Path.Combine(Dir(temp), "files", "b.py"), "new\n");
        var draft = Load(store) ?? throw new Xunit.Sdk.XunitException("no draft");
        Assert.False(draft.Files.Project.Files.ContainsKey("b.py")); // loading reads only what the state lists
        // And the next save tidies it away.
        Saved(store, Files(new() { ["a.py"] = "a\n" }));
        Assert.False(File.Exists(Path.Combine(Dir(temp), "files", "b.py")));
    }

    [Fact]
    public void ARenamedOrDeletedFileLeavesNothingBehind()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        var current = Files(new() { ["pkg/a.py"] = "a\n" });
        Saved(store, current);
        current.Rename("pkg/a.py", "b.py");
        Saved(store, current);
        Assert.False(File.Exists(Path.Combine(Dir(temp), "files", "pkg", "a.py")));
        Assert.Equal("a\n", Load(store)?.Files.Project.Files["pkg/b.py"]);
        current.Delete("pkg/b.py");
        Saved(store, current);
        Assert.False(Directory.Exists(Path.Combine(Dir(temp), "files", "pkg"))); // an emptied folder goes too
    }

    [Fact]
    public void RenamingOnlyTheCapitalsOfAFileOrAFolderKeepsTheDraft()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        var current = Files(new() { ["spot.py"] = "s\n", ["models/pet.py"] = "p\n" });
        Saved(store, current);
        current.Rename("spot.py", "Spot");
        Saved(store, current);
        var draft = Load(store) ?? throw new Xunit.Sdk.XunitException("a volume that ignores case must not lose the draft");
        Assert.Equal("s\n", draft.Files.Project.Files["Spot.py"]);
        current.Rename("models", "Models");
        Saved(store, current);
        draft = Load(store) ?? throw new Xunit.Sdk.XunitException("no draft");
        Assert.Equal("p\n", draft.Files.Project.Files["Models/pet.py"]);
        var names = Directory.GetFileSystemEntries(Path.Combine(Dir(temp), "files")).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(["Models", "Spot.py", "solution.py"], names); // the names on disk are the names listed
    }

    [Fact]
    public void AFolderHasOneSpellingInAProject()
    {
        Assert.Contains("other capitals", BuildFixtures.Project(new() { ["Models/a.py"] = "", ["models/b.py"] = "" }).Problem() ?? ""); // a volume that ignores case would make them one folder
        Assert.Null(BuildFixtures.Project(new() { ["models/a.py"] = "", ["models/b.py"] = "" }).Problem());
    }

    [Fact]
    public void ALinkInAFolderAboveTheDraftIsReplacedNotWrittenThrough()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        Saved(store, Files());
        var outside = Path.Combine(temp.Url, "outside");
        Directory.CreateDirectory(outside);
        TestEnvironment.CreateFolderLink(Path.Combine(Dir(temp), "files", "models"), outside);
        Saved(store, Files(new() { ["models/spot.py"] = "s\n" }));
        Assert.False(File.Exists(Path.Combine(outside, "spot.py"))); // nothing lands outside the draft
        Assert.Equal("s\n", Load(store)?.Files.Project.Files["models/spot.py"]);
    }

    [Fact]
    public void ASaveThatWasOvertakenDoesNothing()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        var older = store.NextGeneration();
        var newer = store.NextGeneration();
        store.Save(Files(new() { ["a.py"] = "new\n" }), "shelf-of-books", BuildFormat.Implementation, null, [], 0, generation: newer);
        store.Save(Files(new() { ["a.py"] = "old\n" }), "shelf-of-books", BuildFormat.Implementation, null, [], 0, generation: older);
        Assert.Equal("new\n", Load(store)?.Files.Project.Files["a.py"]);
    }

    [Fact]
    public void AQuestionIDThatIsntASlugGoesNowhere()
    {
        using var temp = new TemporaryDirectory("opengrind-draft");
        var store = new BuildDraftStore(temp.Url);
        foreach (var id in new[] { "../up", "a/b", "A", "", "a--b" })
        {
            Assert.Throws<BuildDraftError.BadKey>(() => store.Save(Files(), id, BuildFormat.Classic, null, [], 0));
            Assert.Null(store.Load(id, BuildFormat.Classic, CodeLanguage.Python, "solution.py"));
        }
        Assert.False(store.Exists("../up", BuildFormat.Classic, CodeLanguage.Python));
    }
}

/// Build files.
public class BuildFilesTests
{
    [Fact]
    public void NewFilesGetTheLanguagesExtensionAndAFirstLine()
    {
        var files = new BuildFiles(BuildFixtures.Project());
        Assert.Equal("models.py", files.CreateFile("models"));
        Assert.Equal("models.py", files.ActiveFile);
        Assert.Equal(["solution.py", "models.py"], files.OpenFiles);
        Assert.NotEmpty(files.Project.Files["models.py"]);
        var java = new BuildFiles(new BuildProject(CodeLanguage.Java, new() { ["Shelf.java"] = "class Shelf {}" }, "Shelf.java"));
        Assert.Equal("Book.java", java.CreateFile("Book"));
        Assert.Equal("class Book {\n\n}\n", java.Project.Files["Book.java"]); // a Java file is named after its class, with no package line
    }

    [Fact]
    public void ThePathRulesSpeakWhereTheNameWasTyped()
    {
        var files = new BuildFiles(BuildFixtures.Project());
        foreach (var bad in new[] { "json", "../up", "my file", "harness", "" })
        {
            Assert.Throws<BuildFileProblem>(() => files.CreateFile(bad));
        }
        Assert.Single(files.Project.Files); // nothing refused was made
        var java = new BuildFiles(new BuildProject(CodeLanguage.Java, new() { ["Shelf.java"] = "" }, "Shelf.java"));
        Assert.Throws<BuildFileProblem>(() => java.CreateFolder("models"));
    }

    [Fact]
    public void FoldersHoldFilesAndEmptyOnesAreKept()
    {
        var files = new BuildFiles(BuildFixtures.Project());
        files.CreateFolder("models");
        Assert.True(files.Tree.First().IsFolder);
        Assert.Equal("models", files.Tree.First().Name);
        files.CreateFile("book", "models");
        Assert.True(files.Project.Files.ContainsKey("models/book.py"));
        Assert.Empty(files.Folders); // a folder with a file in it is just a path
        Assert.Equal(["book.py"], files.Tree.First().Children.Select(c => c.Name));
    }

    [Fact]
    public void RenamingKeepsTheTabAndTheWorkAndNeverTouchesTheEntry()
    {
        var files = new BuildFiles(BuildFixtures.Project(new() { ["a.py"] = "text\n" }));
        files.Open("a.py");
        var moves = files.Rename("a.py", "b");
        Assert.True(moves.Count == 1 && moves[0].To == "b.py");
        Assert.Equal("text\n", files.Project.Files["b.py"]);
        Assert.Equal("b.py", files.ActiveFile);
        Assert.Contains("b.py", files.OpenFiles);
        Assert.Throws<BuildFileProblem>(() => files.Rename("solution.py", "main"));
        Assert.Throws<BuildFileProblem>(() => files.Delete("solution.py"));
    }

    [Fact]
    public void ARenameOntoAnotherFileIsRefused()
    {
        var files = new BuildFiles(BuildFixtures.Project(new() { ["a.py"] = "1", ["b.py"] = "2" }));
        Assert.Equal("b.py already exists.", Assert.Throws<BuildFileProblem>(() => files.Rename("a.py", "b")).Message);
    }

    [Fact]
    public void ADeletedFileComesBackAsItStartedAndShows()
    {
        var files = new BuildFiles(BuildFixtures.Project(new() { ["pkg/a.py"] = "1\n" }));
        files.Delete("pkg/a.py");
        files.Restore("pkg/a.py", "1\n");
        Assert.Equal("1\n", files.Project.Files["pkg/a.py"]);
        Assert.True(files.ActiveFile == "pkg/a.py" && files.OpenFiles.Contains("pkg/a.py"));
        Assert.Equal("pkg/a.py already exists.", Assert.Throws<BuildFileProblem>(() => files.Restore("pkg/a.py", "")).Message);
    }

    [Fact]
    public void AFileComesBackOnlyWhereTheProjectsRulesAllow()
    {
        var files = new BuildFiles(BuildFixtures.Project(new() { ["pkg/b.py"] = "b\n" }));
        Assert.Throws<BuildFileProblem>(() => files.Restore("Pkg/a.py", "a\n"));
        Assert.False(files.Project.Files.ContainsKey("Pkg/a.py")); // nothing changed
    }

    [Fact]
    public void ACopyOfTheFilesChangesAloneSoTheStarterStaysAsItStarted()
    {
        // A room's files start as a copy of its starter (`starter with { }`), never the same object, or an edit would change the starter too.
        var starter = new BuildFiles(BuildFixtures.Project(new() { ["a.py"] = "a\n" }));
        var files = starter with { };
        files.SetText("A\n", "a.py");
        Assert.Equal("a\n", starter.Project.Files["a.py"]);
        Assert.Equal("A\n", files.Project.Files["a.py"]);
    }

    [Fact]
    public void RevertPutsTextBackBringsAFileBackOrDeletesANewOne()
    {
        var start = new Dictionary<string, string> { ["main.py"] = "m\n", ["a.py"] = "a\n", ["gone.py"] = "g\n", ["tests/t.py"] = "t\n" };
        var now = new Dictionary<string, string> { ["main.py"] = "m\n", ["a.py"] = "A\n", ["new.py"] = "n\n", ["tests/t.py"] = "T\n" };
        ProjectRevert? Plan(string path) => ProjectRevert.Plan(path, start, now, "main.py", ["tests/t.py"]);
        Assert.Equal(new ProjectRevert.SetText("a\n"), Plan("a.py"));
        Assert.Equal(new ProjectRevert.Restore("g\n"), Plan("gone.py"));
        Assert.Equal(new ProjectRevert.Delete(), Plan("new.py"));
        Assert.Null(Plan("main.py")); // nothing changed
        Assert.Null(Plan("tests/t.py")); // a read-only test isn't the person's to revert
        Assert.Null(ProjectRevert.Plan("main.py", [], new() { ["main.py"] = "x" }, "main.py")); // the entry file never goes
    }

    [Fact]
    public void AFolderMovesAndGoesWithEverythingInIt()
    {
        var files = new BuildFiles(BuildFixtures.Project(new() { ["pkg/a.py"] = "1", ["pkg/sub/b.py"] = "2" }));
        files.Open("pkg/sub/b.py");
        var moves = files.Rename("pkg", "lib");
        Assert.Equal(["lib/a.py", "lib/sub/b.py"], moves.Select(m => m.To).ToHashSet());
        Assert.Equal("lib/sub/b.py", files.ActiveFile);
        var gone = files.Delete("lib");
        Assert.Equal(["lib/a.py", "lib/sub/b.py"], gone.ToHashSet());
        Assert.Equal("solution.py", files.ActiveFile); // the editor always shows a file
        Assert.Equal(["solution.py"], files.Tree.Select(n => n.Path));
    }

    [Fact]
    public void TheEntryFileComesFirstAmongTheFiles()
    {
        var files = new BuildFiles(BuildFixtures.Project(new() { ["a.py"] = "", ["z.py"] = "" }));
        Assert.Equal(["solution.py", "a.py", "z.py"], files.Tree.Select(n => n.Path));
    }

    [Fact]
    public void TheLastTabStays()
    {
        var files = new BuildFiles(BuildFixtures.Project(new() { ["a.py"] = "" }));
        files.Open("a.py");
        files.Close("a.py");
        Assert.Equal("solution.py", files.ActiveFile);
        files.Close("solution.py");
        Assert.Equal(["solution.py"], files.OpenFiles);
    }
}

/// Build questions in the catalog and History.
public class BuildCatalogAndHistoryTests
{
    [Fact]
    public void AConvertedQuestionIsItsOwnDomainAndUnconvertedOnesStayWhereTheyAre()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        using (var db = new SQLiteDatabase(temp.File("catalog.db")))
        {
            db.ExecuteScript("""
                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes, formats)
                  VALUES (900002, 'lld-shelf', 'build', 'lld', 'lld/parking-lot', 'Shelf', 'A shelf', '', 2, 'build', 'verified', 1, 7);
                INSERT INTO question_fts(question_fts) VALUES ('rebuild');
                """);
        }
        var entry = repo.Entry("lld-shelf") ?? throw new InvalidOperationException("no entry");
        Assert.Equal("build", entry.Domain);
        Assert.Equal([BuildFormat.Classic, BuildFormat.MachineCoding, BuildFormat.Implementation], entry.Formats);
        Assert.True(entry.IsBuild);
        Assert.True(entry.HasCodeJudge, "its hidden tests are fetched like any question with a judge");
        var unconverted = repo.Entry("design-a-parking-lot") ?? throw new InvalidOperationException("no entry");
        Assert.Equal("system-design", unconverted.Domain); // an unconverted question is exactly as it was
        Assert.Empty(unconverted.Formats);
        Assert.False(unconverted.IsBuild);
        Assert.False(unconverted.HasCodeJudge);
        Assert.Equal(["lld-shelf"], repo.Explore(new CatalogRepository.ExploreQuery { Domain = "build" }).Select(r => r.Id));
        Assert.DoesNotContain(repo.Explore(new CatalogRepository.ExploreQuery { Domain = "dsa" }), r => r.Id == "lld-shelf");
        Assert.Equal(["design-a-parking-lot"], repo.Explore(new CatalogRepository.ExploreQuery { Domain = "system-design" }).Select(r => r.Id));
        Assert.Equal(["design-a-parking-lot"], repo.SystemDesignListings().Select(l => l.Id)); // a converted question is not a talk-and-board page any more
        var flags = QuestionFlagSubject.Of(entry) ?? throw new InvalidOperationException("no flags");
        Assert.Equal(QuestionFlagKind.Offered(hasTests: true, hasSolution: true).Count, flags.Reasons.Count);
    }

    private static SessionHistoryEntry Entry(BuildFormat? format, DateTimeOffset date)
    {
        var record = SessionRecord.Practice(date, BuildFixtures.Dossier(), false, CodeLanguage.Python, 60, null, new OpenGrindSettings(), sessionID: Guid.NewGuid());
        record.BuildFormat = format;
        var outcome = new PracticeOutcome(date, 1, false, 60, null, null, 0, 0, "", [], false, null, null);
        return new SessionHistoryEntry(Guid.NewGuid().ToString().ToUpperInvariant(), Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString().ToUpperInvariant()),
            record, practice: outcome);
    }

    [Fact]
    public void TheIndexRecordsTheFormatAndTheNewestOneIsRemembered()
    {
        using var temp = new TemporaryDirectory("opengrind-format");
        var user = UserStore.Open(new UserStoreConfig(temp.Url, UserSchema.Bundled(), null, _ => long.MaxValue));
        var store = new UserProgressStore(user);
        var now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
        store.IndexAttempts([Entry(BuildFormat.Classic, now), Entry(BuildFormat.Implementation, now.AddSeconds(60)), Entry(null, now.AddSeconds(120))]);
        Assert.Equal(BuildFormat.Implementation, store.LastBuildFormat("shelf-of-books")); // the newest attempt that has a format
        Assert.Null(store.LastBuildFormat("another"));
        user.Close();
    }

    [Fact]
    public void AFinishedProjectIsWrittenFileByFileAndHistoryStillReadsIt()
    {
        using var temp = new TemporaryDirectory("opengrind-format");
        var store = new SessionStore(new OpenGrindPaths(temp.Url));
        var record = SessionRecord.Practice(
            DateTimeOffset.FromUnixTimeSeconds(1_800_000_000), BuildFixtures.Dossier(), false, CodeLanguage.Python, 60, null, new OpenGrindSettings());
        record.BuildFormat = BuildFormat.MachineCoding;
        var outcome = new PracticeOutcome(
            record.StartedAt, 1, false, 60, null, null, 0, 0, "class Shelf: pass", [], false, null, null)
        {
            BuildFormat = BuildFormat.MachineCoding,
            StagesPassed = ["fill"],
        };
        var directory = store.SavePractice(record, outcome, project: BuildFixtures.Project(new() { ["pkg/a.py"] = "a\n" }));
        Assert.Equal("a\n", File.ReadAllText(Path.Combine(directory.ProjectDirectory, "pkg", "a.py")));
        var read = store.History().First();
        Assert.Equal(BuildFormat.MachineCoding, read.Record.BuildFormat);
        Assert.Equal(["fill"], read.Practice?.StagesPassed!);
        var bad = new BuildProject(CodeLanguage.Python, new() { ["solution.py"] = "", ["../up.py"] = "" }, "solution.py");
        Assert.Throws<BuildDraftError.BadProject>(() => directory.WriteProject(bad));
    }
}
