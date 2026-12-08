using System.Runtime.CompilerServices;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Dossier.Tests;

// An app task's session on the small fixture app (`shared/fixtures/dossier/codebase-app-page.json`): the framework's runs scripted
// by a fake, then one real run of each framework through the runner.

/// Answers each app run with the next scripted report, made from the test files it was given, and remembers what each run sent.
internal sealed class CodebaseFakeAppRunner : ICodeRunner
{
    public sealed record Call(string Framework, Dictionary<string, string> Files, List<string> Tests);

    private readonly Lock gate = new();
    private readonly List<Call> calls = [];
    private readonly List<Func<Call, AppReport>> script = [];

    public List<Call> Runs
    {
        get { lock (gate) return [.. calls]; }
    }

    /// The next runs' reports, in order; a run past the list passes every test it was given.
    public void Then(params Func<Call, AppReport>[] reports)
    {
        lock (gate) script.AddRange(reports);
    }

    public Task<List<CodeLanguage>> AvailableLanguages() =>
        Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python, CodeLanguage.Java, CodeLanguage.JavaScript]);

    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests)
    {
        Assert.Fail("an app task ran as a project");
        return Task.FromResult(new RunResult(RunResult.StatusType.InternalError, language, [], 0));
    }

    public Task<AppReport> Run(Dictionary<string, string> files, string framework, List<string> tests)
    {
        var call = new Call(framework, new Dictionary<string, string>(files), [.. tests]);
        Func<Call, AppReport>? next;
        lock (gate)
        {
            calls.Add(call);
            next = script.Count > 0 ? script[0] : null;
            if (next is not null) script.RemoveAt(0);
        }
        return Task.FromResult(next?.Invoke(call) ?? CodebaseAppFixture.Report(call, []));
    }
}

internal static class CodebaseAppFixture
{
    private static string Page([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", "..", "shared", "fixtures", "dossier", "codebase-app-page.json"));

    public static CodebaseQuestion Question() => CodebasePage.Question(File.ReadAllBytes(Page()));

    /// The fixture's tests by the files that hold them, in Django's names.
    public static readonly Dictionary<string, List<string>> Django = new()
    {
        ["notes/test_task.py"] = ["creates-a-note", "lists-notes-newest-first", "rejects-an-empty-title", "archives-a-note"],
        ["notes/test_hidden.py"] = ["rejects-a-blank-title", "keeps-the-title-trimmed", "archiving-an-unknown-note-is-not-found"],
    };

    /// Django's name for a test id: `Class.test_snake_case`.
    public static string DjangoName(string id) => "NotesTests.test_" + id.Replace("-", "_");

    /// A finished run of the test files `call` was given, every test passing but `failing`, each failure pointing at the service.
    public static AppReport Report(CodebaseFakeAppRunner.Call call, HashSet<string> failing)
    {
        var ids = call.Tests.SelectMany(t => Django.GetValueOrDefault(t) ?? []).ToList();
        return new AppReport
        {
            Compiled = true,
            Tests = ids.Select(id => failing.Contains(id)
                ? new AppReport.TestResult(DjangoName(id), false, "AssertionError: 200 != 201", "notes/service.py", 12, 3)
                : new AppReport.TestResult(DjangoName(id), true, ms: 2)).ToList(),
            RunMs = 900,
        };
    }
}

public class CodebaseAppSessionTests
{
    private static CodebaseSession Session(CodebaseFakeAppRunner runner, CodebaseFormat format = CodebaseFormat.OnYourOwn) =>
        new(CodebaseAppFixture.Question(), format, CodeLanguage.Python, runner, new ManualClock(),
            format.WithAI ? CodebasePages.Assistant(new CodebaseFakeModel()) : null);

    [Fact]
    public async Task ARunSendsTheVisibleTestFilesAndCountsTheFailures()
    {
        var runner = new CodebaseFakeAppRunner();
        runner.Then(c => CodebaseAppFixture.Report(c, ["creates-a-note", "lists-notes-newest-first"]));
        var session = Session(runner);
        Assert.Equal("django", session.Framework?.Id);
        var run = await session.Run();
        Assert.NotNull(run);

        var call = runner.Runs[0];
        Assert.Equal("django", call.Framework);
        Assert.Equal(["notes/test_task.py"], call.Tests);
        Assert.False(call.Files.ContainsKey("notes/test_hidden.py"));
        Assert.Equal(["creates-a-note", "lists-notes-newest-first", "rejects-an-empty-title"], run.Dossier.Tests.Select(t => t.Id));
        Assert.Equal(RunResult.StatusType.Failed, run.Result.Status);
        Assert.Null(run.Opened);
        var line = session.Log.Lines.First(l => l.Action is CodebaseAction.Run);
        Assert.Equal(new CodebaseAction.Run("fix", 1, 3), line.Action);
        Assert.Equal(new CodebaseFailures(new Dictionary<CodebaseTestFailure, int> { [CodebaseTestFailure.Wrong] = 2 }), line.Failed);
    }

    [Fact]
    public async Task ARunThatPassesTheOpenPhaseOpensTheNext()
    {
        var runner = new CodebaseFakeAppRunner();
        runner.Then(c => CodebaseAppFixture.Report(c, ["archives-a-note"]));
        var session = Session(runner);
        var run = await session.Run();
        Assert.Equal("build", run?.Opened);
        Assert.Equal(["fix", "build"], session.Progress.Open.Select(p => p.Id));
        Assert.Equal(new CodebaseAction.PhaseOpened("build"), session.Log.Lines[^1].Action);
    }

    [Fact]
    public async Task FinishRunsTheHiddenTestFilesAndCountsThemUnnamed()
    {
        var runner = new CodebaseFakeAppRunner();
        runner.Then(c => CodebaseAppFixture.Report(c, ["keeps-the-title-trimmed"]));
        var session = Session(runner);
        var verdict = await session.Finish();
        Assert.NotNull(verdict);

        var call = runner.Runs[0];
        Assert.Equal(["notes/test_hidden.py", "notes/test_task.py"], call.Tests);
        Assert.True(call.Files.ContainsKey("notes/test_hidden.py"), "the hidden file is merged into the project for this run only");
        Assert.False(session.Project.Files.ContainsKey("notes/test_hidden.py"));
        var fix = verdict.Outcomes(session.Question.Phases)[0];
        Assert.Equal(new CodebasePhaseOutcome.Count(3, 3), fix.Examples);
        Assert.Equal(new CodebasePhaseOutcome.Count(1, 2), fix.Hidden);
        Assert.Equal(new CodebaseFailures(new Dictionary<CodebaseTestFailure, int> { [CodebaseTestFailure.Wrong] = 1 }), fix.Failed);
        Assert.Empty(session.PhasesPassed);
    }

    [Fact]
    public async Task AnAssessmentsSubmitRunsEveryPhase()
    {
        var runner = new CodebaseFakeAppRunner();
        var session = Session(runner, CodebaseFormat.Assessment);
        var run = await session.Submit();
        Assert.Equal(CodebaseAppFixture.Django.Values.SelectMany(v => v).ToHashSet(), run.Dossier.Tests.Select(t => t.Id).ToHashSet());
        Assert.Equal(["notes/test_hidden.py", "notes/test_task.py"], runner.Runs[0].Tests);
        Assert.Equal(["fix", "build"], session.PhasesPassed);
    }

    [Fact]
    public async Task ACompileErrorCountsEveryTestAsNotCompiled()
    {
        var runner = new CodebaseFakeAppRunner();
        runner.Then(_ => new AppReport
        {
            Compiled = false, CompileErrors = [new AppReport.CompileError("notes/service.py", 7, "SyntaxError: invalid syntax")],
        });
        var session = Session(runner);
        var run = await session.Run();
        Assert.NotNull(run);
        Assert.Equal(RunResult.StatusType.CompileError, run.Result.Status);
        Assert.Equal("notes/service.py:7: SyntaxError: invalid syntax", run.Result.Message);
        var line = session.Log.Lines[0];
        Assert.Equal(new CodebaseFailures(new Dictionary<CodebaseTestFailure, int> { [CodebaseTestFailure.Compile] = 3 }), line.Failed);
        Assert.Equal("3 didn't compile", line.Failed?.Text);
        var output = CodebaseAppRun.Output(run.Report!, run.Dossier.Tests, CodeLanguage.Python);
        Assert.Equal([CodebaseAppRun.Line.KindType.Compile], output.Select(l => l.Kind));
        Assert.Equal("notes/service.py:7: SyntaxError: invalid syntax", output[0].Title);
    }

    [Fact]
    public async Task ATimeoutCountsTheTestsItStoppedAsTooSlow()
    {
        var runner = new CodebaseFakeAppRunner();
        runner.Then(_ => new AppReport
        {
            Compiled = true, Tests = [new AppReport.TestResult(CodebaseAppFixture.DjangoName("creates-a-note"), true)],
            Outcome = AppReport.OutcomeType.TimedOut, Message = "Stopped: the tests took longer than 1 minute.",
        });
        var session = Session(runner);
        var run = await session.Run();
        Assert.NotNull(run);
        Assert.Equal(RunResult.StatusType.Timeout, run.Result.Status);
        Assert.Equal(new CodebaseFailures(new Dictionary<CodebaseTestFailure, int> { [CodebaseTestFailure.Slow] = 2 }), session.Log.Lines[0].Failed);
        var output = CodebaseAppRun.Output(run.Report!, run.Dossier.Tests, CodeLanguage.Python);
        Assert.Equal([CodebaseAppRun.Line.KindType.Stopped, CodebaseAppRun.Line.KindType.Passed], output.Select(l => l.Kind));
    }

    [Fact]
    public async Task TheOutputListsFailingTestsFirstWithTheirPlace()
    {
        var runner = new CodebaseFakeAppRunner();
        runner.Then(c => CodebaseAppFixture.Report(c, ["rejects-an-empty-title"]));
        var session = Session(runner);
        var run = await session.Run();
        Assert.NotNull(run);
        var output = CodebaseAppRun.Output(run.Report!, run.Dossier.Tests, CodeLanguage.Python);
        Assert.Equal(["rejects-an-empty-title", "creates-a-note", "lists-notes-newest-first"], output.Select(l => l.Title));
        Assert.Equal("notes/service.py:12", output[0].Place);
        Assert.Equal("AssertionError: 200 != 201", output[0].Message);
        Assert.DoesNotContain(output, l => l.Title == "archives-a-note");
    }

    [Fact]
    public async Task ATestsOutputShowsWithItAndTheConsoleOnlyForARunOfVisibleTests()
    {
        static AppReport Printed(CodebaseFakeAppRunner.Call call)
        {
            var report = CodebaseAppFixture.Report(call, ["rejects-an-empty-title"]);
            foreach (var test in report.Tests) test.Output = $"printed by {test.Id}";
            report.Output = string.Join("\n", report.Tests.Select(t => t.Output));
            return report;
        }
        var runner = new CodebaseFakeAppRunner();
        runner.Then(Printed, Printed);
        var session = Session(runner);
        var run = await session.Run();
        Assert.NotNull(run);
        var report = run.Report!;
        var output = CodebaseAppRun.Output(report, run.Dossier.Tests.Where(t => t.Visible).ToList(), CodeLanguage.Python);
        Assert.Equal("printed by NotesTests.test_rejects_an_empty_title", output[0].Output);
        Assert.All(output, l => Assert.NotNull(l.Output));
        Assert.Contains("printed by NotesTests.test_creates_a_note", CodebaseAppRun.Console(report, run.Dossier.Tests));
        Assert.Contains("  printed: printed by NotesTests.test_rejects_an_empty_title", CodebaseCandidateScreen.Describe(run));

        var verdict = await session.Finish();
        Assert.NotNull(verdict);
        var judged = verdict.Report!;
        Assert.Null(CodebaseAppRun.Console(judged, verdict.Dossier.Tests));
        var shown = CodebaseAppRun.Output(judged, verdict.Dossier.Tests.Where(t => t.Visible).ToList(), CodeLanguage.Python);
        Assert.DoesNotContain(shown, l => l.Output?.Contains("blank") == true);
    }

    [Fact]
    public async Task ACrashedRunWithHiddenTestsSaysOnlyWhatStoppedIt()
    {
        static AppReport Crashed(CodebaseFakeAppRunner.Call _) => new()
        {
            Compiled = true, Outcome = AppReport.OutcomeType.Crashed,
            Message = "The tests stopped before reporting (exited(1)).\nBody = {\"hidden\":\"data\"}",
        };
        var runner = new CodebaseFakeAppRunner();
        runner.Then(Crashed, Crashed);
        var session = Session(runner);
        var run = await session.Run();
        Assert.Contains("hidden", run?.Report?.Message);
        var verdict = await session.Finish();
        Assert.NotNull(verdict);
        Assert.Equal("The tests stopped before reporting (exited(1)).", verdict.Report?.Message);
        Assert.Equal("The tests stopped before reporting (exited(1)).", verdict.Result.Message);
    }

    [Fact]
    public async Task ASimulatedCandidateSeesTheRunAsTheRoomListsIt()
    {
        var runner = new CodebaseFakeAppRunner();
        runner.Then(c => CodebaseAppFixture.Report(c, ["rejects-an-empty-title"]));
        var session = Session(runner);
        var run = await session.Run();
        Assert.NotNull(run);
        var seen = CodebaseCandidateScreen.Describe(run);
        Assert.StartsWith("1 of 3 tests failed (0.9 s)", seen);
        Assert.Contains("FAIL rejects-an-empty-title at notes/service.py:12\n  AssertionError: 200 != 201", seen);
        Assert.DoesNotContain("archives-a-note", seen);
        var screen = CodebaseCandidateScreen.Render(session, [], [], 1, 1);
        Assert.True(screen.Contains("notes/test_task.py (") && screen.Contains("lines), read-only test file"));
        var opened = new List<string>();
        var edit = new CodebaseMove(CodebaseMove.KindType.Edit, file: "notes/test_task.py", text: "");
        Assert.Equal("notes/test_task.py is a test file you can read but not change", CodebaseSimulation.ApplyEdit(edit, session, opened));
    }

    [Fact]
    public void TheVisibleTestFilesCantBeChanged()
    {
        var session = Session(new CodebaseFakeAppRunner());
        var file = "notes/test_task.py";
        var before = session.Project.Files[file];
        Assert.Equal([file], session.ReadOnly);
        session.Edit(file, "");
        session.Remove(file);
        session.Rename(file, "notes/test_mine.py");
        Assert.Null(session.Paste("x", file, "x"));
        Assert.Equal(before, session.Project.Files[file]);
        Assert.Empty(session.Log.Lines);
    }

    [Fact]
    public void ATestIDIsTheNameInKebabCase()
    {
        foreach (var name in new[] { "createsANote", "test_creates_a_note", "creates a note", "creates-a-note" })
            Assert.Equal("creates-a-note", CodebaseAppRun.TestID(name));
        Assert.Equal(CodebaseAppRun.TestID("test_rejects_401_when_no_token"), CodebaseAppRun.TestID("rejects401WhenNoToken"));
        Assert.Equal("reads-http-headers", CodebaseAppRun.TestID("readsHTTPHeaders"));
        Assert.Equal("creates-a-note", CodebaseAppRun.TestID("NotesTaskTest.createsANote", CodeLanguage.Java));
        Assert.Equal("notes-creates-a-note", CodebaseAppRun.TestID("notes > creates a note.", CodeLanguage.JavaScript));
    }
}

/// One real run of the fixture task in each framework, through the runner and its sandbox, skipped with the reason when the
/// runtime is missing or the packages can't be downloaded. The start has the task's bugs, so its fix tests fail.
public class CodebaseAppRealRunTests
{
    /// The packages in `OPENGRIND_PACKAGES`, or the app's own folder, as `AppRunTests` keeps them.
    private static readonly PackageStore Packages = new(Environment.GetEnvironmentVariable("OPENGRIND_PACKAGES") ?? PackageStore.DefaultRoot);
    private static readonly LocalCodeRunner Runner = new(LocalCodeRunner.ConfigurationType.ForTests());

    /// The real runner with the test packages.
    private sealed class Real : ICodeRunner
    {
        public Task<List<CodeLanguage>> AvailableLanguages() => Runner.AvailableLanguages();
        public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests) =>
            Runner.Run(code, language, dossier, tests);
        public Task<AppReport> Run(Dictionary<string, string> files, string framework, List<string> tests) =>
            Stacks.Named(framework) is { } stack ? Runner.Run(files, stack, tests, Packages) : Task.FromResult(AppReport.Unavailable(framework));
    }

    [Theory]
    [InlineData("django")]
    [InlineData("express")]
    [InlineData("spring-boot")]
    public async Task TheStartFailsItsFixTestsAndFinishJudges(string framework)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the runner's sandbox, the AppContainer, exists on Windows only");
        var stack = Stacks.Named(framework)!;
        TestInputs.Require((await Runner.AvailableLanguages()).Contains(stack.Language), stack.Language.DisplayName, $"an install of {stack.Language.DisplayName}");
        try
        {
            await Packages.Provide(stack);
        }
        catch (Exception error) when (!TestInputs.NoSkips)
        {
            Assert.Skip($"{stack.Name}'s packages couldn't be downloaded: {error.Message}");
        }
        var session = new CodebaseSession(CodebaseAppFixture.Question(), CodebaseFormat.OnYourOwn, stack.Language, new Real(), new ManualClock());
        var run = await session.Run();
        Assert.NotNull(run);
        var report = run.Report!;
        Assert.True(report.Outcome == AppReport.OutcomeType.Finished, report.Message);
        Assert.True(run.Result.TestedCases.Count == 3, string.Join(", ", report.Tests.Select(t => t.Id)));
        Assert.DoesNotContain(run.Result.Cases, c => c.Status == CaseResult.OutcomeType.NotRun);
        Assert.Contains(run.Result.Cases, c => !c.Passed);
        Assert.Null(run.Opened);

        var verdict = await session.Finish();
        Assert.NotNull(verdict);
        Assert.Equal(2, verdict.Outcomes(session.Question.Phases)[0].Hidden.Total);
        Assert.DoesNotContain(verdict.Result.Cases, c => c.Status == CaseResult.OutcomeType.NotRun);
    }
}
