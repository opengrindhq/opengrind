using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The sample apps in `shared/fixtures/apps`, run by the real frameworks in the real sandbox. Each has four tests, one failing on
/// purpose. The packages are kept in `OPENGRIND_PACKAGES`, or the app's own folder, so they are downloaded once per PC; a test skips,
/// with the reason, when the runtime is missing or the download fails.
public class AppRunTests
{
    private static readonly PackageStore Packages = new(Environment.GetEnvironmentVariable("OPENGRIND_PACKAGES") ?? PackageStore.DefaultRoot);

    /// `OPENGRIND_KEEP_RUNS=<folder>` keeps each run's folder there, to read its `.opengrind/run.log`.
    private static LocalCodeRunner Runner => Environment.GetEnvironmentVariable("OPENGRIND_KEEP_RUNS") is { Length: > 0 } keep
        ? new(LocalCodeRunner.ConfigurationType.ForTests(workDirectory: keep, keepWorkDirectories: true))
        : Fixtures.SharedRunner;

    private static string Samples => Path.Combine(Fixtures.RepoRoot, "shared", "fixtures", "apps");

    /// A sample app's files, path to text.
    internal static Dictionary<string, string> Sample(string stack) => ReadProject(Path.Combine(Samples, stack));

    internal static Dictionary<string, string> ReadProject(string root) =>
        Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(root, f).Replace('\\', '/'), File.ReadAllText);

    /// Runs, after making sure the runtime and packages are here (skipping otherwise).
    private static async Task<AppReport> Run(string stackId, Dictionary<string, string> files, List<string> tests, Stack.LimitsType? limits = null)
    {
        var stack = Stacks.Named(stackId) ?? throw new InvalidOperationException(stackId);
        if (limits is not null) stack = stack with { Limits = limits };
        await Fixtures.RequireInstalled(stack.Language);
        try
        {
            await Packages.Provide(stack);
        }
        catch (Exception error) when (!TestInputs.NoSkips)
        {
            Assert.Skip($"{stack.Name}'s packages couldn't be downloaded: {error.Message}");
        }
        var report = await Runner.Run(files, stack, tests, Packages);
        Console.Error.WriteLine($"{stack.Name} sample: compile {report.CompileMs} ms, run {report.RunMs} ms, {report.Tests.Count(t => t.Passed)}/{report.Tests.Count} passed");
        return report;
    }

    /// Three tests pass, and the one that fails on purpose says why and where.
    private static void ExpectSampleResults(AppReport report, string failing, string file, int line, string message)
    {
        Assert.True(report.Outcome == AppReport.OutcomeType.Finished, report.Message);
        Assert.True(report.Compiled, string.Join("\n", report.CompileErrors));
        Assert.Equal(4, report.Tests.Count);
        Assert.True(report.Tests.Count(t => t.Passed) == 3, string.Join("\n", report.Tests.Select(t => $"{t.Id}: {t.Message}")));
        var failed = report.Tests.FirstOrDefault(t => !t.Passed);
        Assert.Equal(failing, failed?.Id);
        Assert.Equal(file, failed?.File);
        Assert.Equal(line, failed?.Line);
        Assert.Contains(message, failed?.Message ?? "");
    }

    // MARK: Spring Boot

    private const string SpringTest = "src/test/java/sample/BookControllerTest.java";

    [Fact]
    public async Task SpringBootSample()
    {
        var report = await Run("spring-boot", Sample("spring-boot"), [SpringTest]);
        ExpectSampleResults(report, "BookControllerTest.rejectsABookWithNoTitle", SpringTest, 47, "Status expected:<422> but was:<400>");
    }

    [Fact]
    public async Task SpringBootCompileError()
    {
        var files = Sample("spring-boot");
        const string controller = "src/main/java/sample/BookController.java";
        files[controller] = files[controller].Replace("return books.findAll();", "return books.findEverything();");
        var report = await Run("spring-boot", files, [SpringTest]);
        Assert.False(report.Compiled);
        Assert.Empty(report.Tests);
        Assert.Equal(controller, report.CompileErrors.FirstOrDefault()?.File);
        Assert.Equal(23, report.CompileErrors.FirstOrDefault()?.Line);
    }

    /// What the code prints and logs comes back with the test that ran it, and in the run's whole output, without the JVM's and
    /// Spring's own lines.
    [Fact]
    public async Task SpringBootPrintedOutput()
    {
        var files = Sample("spring-boot");
        const string controller = "src/main/java/sample/BookController.java";
        files[controller] = files[controller].Replace("return books.findAll();", """
            System.out.println("listing " + books.count() + " books");
                    System.err.println("to stderr");
                    org.slf4j.LoggerFactory.getLogger(BookController.class).info("listed at info");
                    return books.findAll();
            """);
        var report = await Run("spring-boot", files, [SpringTest]);
        var output = report.Tests.First(t => t.Id == "BookControllerTest.listsTheSeededBooks").Output;
        Assert.NotNull(output);
        Assert.Contains("listing 2 books", output);
        Assert.Contains("to stderr", output);
        Assert.Contains("listed at info", output);
        Assert.Null(report.Tests.First(t => t.Id == "BookControllerTest.missingBookIs404").Output);
        Assert.NotNull(report.Output);
        Assert.Contains("listing 2 books", report.Output);
        foreach (var noise in new[] { "sun.misc.Unsafe", "VM warning", "Test run finished", "tests successful", "INFO org.springframework", "Started " })
            Assert.DoesNotContain(noise, report.Output);
    }

    // MARK: Django

    private const string DjangoTest = "books/tests/test_books.py";

    [Fact]
    public async Task DjangoSample()
    {
        var report = await Run("django", Sample("django"), [DjangoTest]);
        ExpectSampleResults(report, "BookTests.test_rejects_a_book_with_no_title", DjangoTest, 27, "400 != 422");
    }

    [Fact]
    public async Task DjangoSyntaxError()
    {
        var files = Sample("django");
        files["books/views.py"] = files["books/views.py"].Replace("def book(request, book_id):", "def book(request, book_id)");
        var report = await Run("django", files, [DjangoTest]);
        Assert.False(report.Compiled);
        Assert.Equal("books/views.py", report.CompileErrors.FirstOrDefault()?.File);
        Assert.Equal(21, report.CompileErrors.FirstOrDefault()?.Line);
    }

    [Fact]
    public async Task DjangoPrintedOutput()
    {
        var files = Sample("django");
        files["books/views.py"] = "import logging\nimport sys\n" + files["books/views.py"].Replace("    return JsonResponse([b.as_json()", """
                print("listing", Book.objects.count(), "books")
                print("to stderr", file=sys.stderr)
                logging.getLogger(__name__).warning("listed at warning")
                return JsonResponse([b.as_json()
            """.Replace("\r\n", "\n"));
        var report = await Run("django", files, [DjangoTest]);
        var output = report.Tests.First(t => t.Id == "BookTests.test_lists_the_seeded_books").Output;
        Assert.NotNull(output);
        Assert.Contains("listing 2 books", output);
        Assert.Contains("to stderr", output);
        Assert.Contains("listed at warning", output);
        Assert.Null(report.Tests.First(t => t.Id == "BookTests.test_missing_book_is_404").Output);
        Assert.NotNull(report.Output);
        Assert.Contains("listing 2 books", report.Output);
        Assert.DoesNotContain("Ran 4 tests", report.Output);
    }

    // MARK: Express

    private const string ExpressTest = "test/books.test.js";

    [Fact]
    public async Task ExpressSample()
    {
        var report = await Run("express", Sample("express"), [ExpressTest]);
        ExpectSampleResults(report, "books > rejects a book with no title", ExpressTest, 27, "400 !== 422");
    }

    [Fact]
    public async Task ExpressPrintedOutput()
    {
        var files = Sample("express");
        files["src/app.js"] = files["src/app.js"].Replace("  res.json(store.all());", """
              console.log('listing', store.all().length, 'books');
              console.error('to stderr');
              res.json(store.all());
            """);
        files[ExpressTest] += """

            console.log('loaded the tests');
            describe('other', { concurrency: 2 }, () => {
              it('lists the seeded books', async () => { await new Promise((r) => setTimeout(r, 30)); console.log('late from other'); });
              it('runs beside it', async () => { console.log('beside'); await new Promise((r) => setTimeout(r, 60)); });
            });

            """;
        var report = await Run("express", files, [ExpressTest]);
        var output = report.Tests.First(t => t.Id == "books > lists the seeded books").Output;
        Assert.NotNull(output);
        Assert.Contains("listing 2 books", output);
        Assert.Contains("to stderr", output);
        Assert.Null(report.Tests.First(t => t.Id == "books > returns 404 for a missing book").Output);
        Assert.DoesNotContain("late from other", output);
        Assert.Equal("late from other", report.Tests.First(t => t.Id == "other > lists the seeded books").Output);
        Assert.Equal("beside", report.Tests.First(t => t.Id == "other > runs beside it").Output);
        Assert.NotNull(report.Output);
        Assert.Contains("loaded the tests", report.Output);
        Assert.Contains("listing 2 books", report.Output);
    }

    [Fact]
    public async Task ExpressLoadError()
    {
        var files = Sample("express");
        files["src/store.js"] = files["src/store.js"].Replace("exports.all = () => books.slice();", "exports.all = () => books.slice(;");
        var report = await Run("express", files, [ExpressTest]);
        Assert.False(report.Compiled);
        Assert.Equal("src/store.js", report.CompileErrors.FirstOrDefault()?.File);
        Assert.Equal(7, report.CompileErrors.FirstOrDefault()?.Line);
    }

    [Fact]
    public async Task ExpressRunThatNeverEndsIsStopped()
    {
        var files = Sample("express");
        files[ExpressTest] += "\nit('spins', () => { for (;;) {} });\n";
        var report = await Run("express", files, [ExpressTest], new Stack.LimitsType { CompileMs = 0, RunMs = 3000, MemoryMB = 768 });
        Assert.Equal(AppReport.OutcomeType.TimedOut, report.Outcome);
    }

    /// The sandbox: a test that reaches for the network fails.
    [Fact]
    public async Task ExpressSandboxHasNoNetwork() => await ExpectSandboxTest("""
        // 192.0.2.1 is an address for documentation, routed nowhere: outside a sandbox the attempt waits; inside one it is refused at once.
        it('cannot connect out', async () => {
          const net = require('node:net');
          const outcome = await new Promise((resolve) => {
            const socket = net.connect(80, '192.0.2.1');
            socket.once('error', (error) => resolve('refused: ' + error.code));
            socket.once('connect', () => { socket.destroy(); resolve('connected'); });
            setTimeout(() => { socket.destroy(); resolve('waited'); }, 3000);
          });
          assert.match(outcome, /^refused/);
        });
        """);

    /// The sandbox: a run can't start a process. On Windows the job's one-process limit leaves Node waiting on the child it asked
    /// for, so the run is stopped at its limit instead; either way nothing ran.
    [Fact]
    public async Task ExpressSandboxStartsNoProcess() => await ExpectSandboxTest("""
        it('cannot start a process', async () => {
          const { spawn } = require('node:child_process');
          const outcome = await new Promise((resolve) => {
            let child;
            try {
              child = spawn(process.platform === 'win32' ? 'C:\\Windows\\System32\\whoami.exe' : '/bin/echo', ['hi']);
            } catch (error) {
              resolve('refused: ' + error.code);
              return;
            }
            child.once('error', (error) => resolve('refused: ' + error.code));
            child.once('exit', (code) => resolve('ran: ' + code));
            setTimeout(() => resolve('waited'), 3000);
          });
          assert.doesNotMatch(outcome, /^ran: 0/);
        });
        """, mayTimeOut: true);

    // 20 s: a cold machine (a fresh CI runner) can take over 10 s to start Node and the sample in the sandbox.
    private static async Task ExpectSandboxTest(string body, bool mayTimeOut = false)
    {
        var files = Sample("express");
        files["test/sandbox.test.js"] = "const { it } = require('node:test');\nconst assert = require('node:assert/strict');\n" + body + "\n";
        var report = await Run("express", files, ["test/sandbox.test.js"], new Stack.LimitsType { CompileMs = 0, RunMs = 20_000, MemoryMB = 768 });
        if (mayTimeOut && report.Outcome == AppReport.OutcomeType.TimedOut) return;
        Assert.True(report.Outcome == AppReport.OutcomeType.Finished, report.Message);
        Assert.Single(report.Tests);
        Assert.True(report.Tests.All(t => t.Passed), string.Join("\n", report.Tests.Select(t => $"{t.Id}: {t.Message}")));
    }

    /// Any app project through the app's own runner: `OPENGRIND_APP_PROJECT=<folder> OPENGRIND_APP_STACK=spring-boot` runs every test
    /// file in it (`src/test/java/**/*.java`, `test_*.py` anywhere under a `tests` folder, or `**/tests.py`, `**/*.test.js`). Not set, it does nothing.
    [Fact]
    public async Task AnAppProjectFromTheEnvironment()
    {
        if (Environment.GetEnvironmentVariable("OPENGRIND_APP_PROJECT") is not { } folder || Environment.GetEnvironmentVariable("OPENGRIND_APP_STACK") is not { } stackId)
            return;
        var files = ReadProject(folder);
        var tests = files.Keys.Where(p =>
            (p.StartsWith("src/test/java/", StringComparison.Ordinal) && p.EndsWith(".java", StringComparison.Ordinal))
            || (p.EndsWith(".py", StringComparison.Ordinal) && ((p.Contains("/tests/", StringComparison.Ordinal) && p.Split('/')[^1].StartsWith("test_", StringComparison.Ordinal))
                || p.EndsWith("/tests.py", StringComparison.Ordinal)))
            || p.EndsWith(".test.js", StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToList();
        var report = await Run(stackId, files, tests);
        foreach (var test in report.Tests)
        {
            Console.Error.WriteLine($"  {(test.Passed ? "pass" : "FAIL")} {test.Id} {test.Message}");
            if (test.Output is { } output) Console.Error.WriteLine("    | " + output.Replace("\n", "\n    | "));
        }
        Console.Error.WriteLine($"  the run's output: {report.Output?.Split('\n').Length ?? 0} lines");
        Assert.True(report.Outcome == AppReport.OutcomeType.Finished, report.Message);
        Assert.True(report.Compiled, string.Join("\n", report.CompileErrors));
    }
}
