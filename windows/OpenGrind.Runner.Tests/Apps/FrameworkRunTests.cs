using System.Text;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The pieces of a framework run that read what the tools write.
public class FrameworkRunTests
{
    [Fact]
    public void ReadsJavacErrors()
    {
        var log = """
            src/main/java/sample/Book.java:12: error: cannot find symbol
                return titel;
                       ^
              symbol:   variable titel
            src/test/java/sample/BookTest.java:3: error: ';' expected
            Note: some input files use unchecked operations.
            2 errors
            """;
        Assert.Equal(
            [
                new AppReport.CompileError("src/main/java/sample/Book.java", 12, "cannot find symbol"),
                new AppReport.CompileError("src/test/java/sample/BookTest.java", 3, "';' expected"),
            ],
            FrameworkRun.JavacErrors(log));
    }

    [Fact]
    public void ReadsJUnitsReport()
    {
        var xml = """
            <?xml version="1.0" encoding="UTF-8"?>
            <testsuite name="JUnit Jupiter" tests="3">
            <testcase name="listsBooks()" classname="sample.BookTest" time="0.25"/>
            <testcase name="rejectsEmpty()" classname="sample.BookTest" time="0.012">
            <failure message="Status expected:&lt;422&gt; but was:&lt;400&gt;" type="java.lang.AssertionError">java.lang.AssertionError: Status expected:&lt;422&gt; but was:&lt;400&gt;
            	at org.springframework.test.util.AssertionErrors.fail(AssertionErrors.java:61)
            	at sample.BookTest.rejectsEmpty(BookTest.java:47)
            </failure>
            </testcase>
            <testcase name="later()" classname="sample.BookTest" time="0"><skipped message="not yet"/></testcase>
            </testsuite>
            """;
        var tests = FrameworkRun.JUnitTests(xml, ["src/test/java/sample/BookTest.java", "src/main/java/sample/Book.java"]);
        Assert.Equivalent(new List<AppReport.TestResult>
        {
            new("BookTest.listsBooks", true, ms: 250),
            new("BookTest.rejectsEmpty", false, "AssertionError: Status expected:<422> but was:<400>", "src/test/java/sample/BookTest.java", 47, 12),
            new("BookTest.later", true, "Skipped: not yet", ms: 0),
        }, tests, strict: true);
    }

    [Fact]
    public void ReadsEachTestsOutputFromJUnitsReport()
    {
        var xml = """
            <?xml version="1.0" encoding="UTF-8"?>
            <testsuite name="JUnit Jupiter" tests="2">
            <testcase name="listsBooks()" classname="sample.BookTest" time="0.25">
            <system-out><![CDATA[
            unique-id: [engine:junit-jupiter]/[class:sample.BookTest]/[method:listsBooks()]
            display-name: listsBooks()
            ]]></system-out>
            <system-out><![CDATA[
            listing 2 books
            ]]></system-out>
            <system-err><![CDATA[
            WARNING: sun.misc.Unsafe::objectFieldOffset has been called by a library
            to stderr
            ]]></system-err>
            </testcase>
            <testcase name="quiet()" classname="sample.BookTest" time="0.01">
            <system-out><![CDATA[
            unique-id: [engine:junit-jupiter]/[class:sample.BookTest]/[method:quiet()]
            display-name: quiet()
            ]]></system-out>
            </testcase>
            </testsuite>
            """;
        var tests = FrameworkRun.JUnitTests(xml, []);
        Assert.Equal(["listing 2 books\nto stderr", null], tests.Select(t => t.Output));
    }

    [Fact]
    public void LeavesOutTheRuntimesOwnLines()
    {
        var java = """
            WARNING: Final field allParameters in class org.junit.platform.console.options.MainCommand has been mutated reflectively
            13:05:37.775 [main] INFO org.springframework.test.context.support.AnnotationConfigContextLoaderUtils -- Could not detect default configuration
            13:05:37.811 [Test worker] INFO org.springframework.boot.test.context.SpringBootTestContextBootstrapper -- Found @SpringBootConfiguration
            OpenJDK 64-Bit Server VM warning: Sharing is only supported for boot loader classes because bootstrap classpath has been appended
            listing books
            WARNING: my own warning
            Failures (1):
              JUnit Jupiter:BookTest:rejectsEmpty()
            Test run finished after 1588 ms
            [         4 tests found           ]
            """;
        Assert.Equal("listing books\nWARNING: my own warning", FrameworkRun.WithoutNoise(java, CodeLanguage.Java));
        Assert.Equal("listing 2", FrameworkRun.WithoutNoise("System check identified no issues (0 silenced).\nlisting 2", CodeLanguage.Python));
        var node = "(node:42) ExperimentalWarning: something new\n(Use `node --trace-warnings ...` to show where the warning was created)\nlisting 2";
        Assert.Equal("listing 2", FrameworkRun.WithoutNoise(node, CodeLanguage.JavaScript));
    }

    [Fact]
    public void CollapsesMockMvcsDumpToItsResponse()
    {
        var body = new string('x', 320);
        var dump = $$"""
            book: doctor 1

            MockHttpServletRequest:
                  HTTP Method = POST
                         Body = {"secret":"request"}

            MockHttpServletResponse:
                       Status = 409
                      Headers = [Content-Type:"application/json"]
                         Body = {{body}}
                      Cookies = []
            after
            """;
        Assert.Equal($"book: doctor 1\n\nMockMvc response: status 409, body {new string('x', 300)}…\nafter", FrameworkRun.WithoutNoise(dump, CodeLanguage.Java));
    }

    [Fact]
    public void CutsLongOutputAndSaysHowMuch()
    {
        Assert.Null(FrameworkRun.Cut("\n\n  \n", 5, 100));
        Assert.Equal("one\ntwo", FrameworkRun.Cut("\none\ntwo\n\n", 5, 100));
        var many = string.Join("\n", Enumerable.Range(1, 10).Select(i => $"line {i}"));
        Assert.Equal("line 1\nline 2\nline 3\n[… 7 more lines not shown]", FrameworkRun.Cut(many, 3, 1000));
        Assert.Equal("abcde…\n[… 2 more lines not shown]", FrameworkRun.Cut("abcdefghij\nk", 10, 6));
        Assert.Equal("abc\nd…\n[… 1 more line not shown]", FrameworkRun.Cut("abc\ndefghij", 10, 6));
    }

    [Fact]
    public void NamesTheProjectsPackagesForItsLogging()
    {
        var files = new Dictionary<string, string>
        {
            ["src/main/java/com/clinic/web/BookingController.java"] = "", ["src/main/java/com/clinic/App.java"] = "",
            ["src/main/java/sample/A.java"] = "", ["src/test/java/org/x/T.java"] = "", ["src/main/java/Top.java"] = "",
        };
        Assert.Equal(["com.clinic", "sample"], FrameworkRun.ProjectPackages(files));
    }

    [Fact]
    public void AFailuresMessageEndsWithItsRootCause()
    {
        var trace = """
            java.lang.IllegalStateException: Failed to load ApplicationContext for [a very long description]
            	at org.springframework.test.context.cache.DefaultCacheAwareContextLoaderDelegate.loadContext(X.java:1)
            Caused by: org.springframework.beans.factory.BeanCreationException: Error creating bean
            Caused by: org.h2.jdbc.JdbcSQLSyntaxErrorException: Table "BOOK" not found
            Caused by: [CIRCULAR REFERENCE: something]
            """;
        var message = FrameworkRun.JavaFailureMessage("java.lang.IllegalStateException",
            "Failed to load ApplicationContext for [a very long description]\nmore", trace);
        Assert.Equal("IllegalStateException: Failed to load ApplicationContext for [a very long description]\n"
            + "Caused by: org.h2.jdbc.JdbcSQLSyntaxErrorException: Table \"BOOK\" not found", message);
    }

    [Fact]
    public void FindsTheFirstProjectFrame()
    {
        var trace = """
            	at java.base/java.util.Objects.requireNonNull(Objects.java:259)
            	at sample.service.Booking$Inner.book(Booking.java:42)
            	at sample.BookTest.books(BookTest.java:9)
            """;
        var place = FrameworkRun.JavaPlace(trace, ["src/main/java/sample/service/Booking.java", "src/test/java/sample/BookTest.java"]);
        Assert.Equal("src/main/java/sample/service/Booking.java", place?.File);
        Assert.Equal(42, place?.Line);
        Assert.Null(FrameworkRun.JavaPlace("\tat java.base/java.util.Objects.requireNonNull(Objects.java:259)", ["a.java"]));
    }

    [Fact]
    public void NamesTestsAsTheirRunnersDo()
    {
        Assert.Equal("com.clinic.BookingTest", FrameworkRun.JavaClass("src/test/java/com/clinic/BookingTest.java"));
        Assert.Equal("books.tests.test_api", FrameworkRun.PythonLabel("books/tests/test_api.py"));
        Assert.Equal("\"C:\\\\Users\\\\a b\\\\x.jar\"", FrameworkRun.ArgfileLine(@"C:\Users\a b\x.jar"));
    }

    [Fact]
    public void RefusesAProjectOverTheAppRules()
    {
        var ok = new Dictionary<string, string> { ["src/app.js"] = "x", ["test/a.test.js"] = "y" };
        Assert.Null(FrameworkRun.ProjectProblem(ok, ["test/a.test.js"]));
        Assert.NotNull(FrameworkRun.ProjectProblem(ok, ["test/b.test.js"]));
        Assert.NotNull(FrameworkRun.ProjectProblem(ok, []));
        Assert.NotNull(FrameworkRun.ProjectProblem(new(ok) { ["node_modules/x/index.js"] = "" }, ["test/a.test.js"]));
        var many = Enumerable.Range(0, FrameworkRun.MaxFiles + 1).ToDictionary(i => $"f{i}.js", _ => "");
        Assert.NotNull(FrameworkRun.ProjectProblem(many, ["f0.js"]));
        var deep = string.Join('/', Enumerable.Range(0, FrameworkRun.MaxDepth + 1).Select(i => $"d{i}")) + "/a.js";
        Assert.NotNull(FrameworkRun.ProjectProblem(new() { [deep] = "" }, [deep]));
        Assert.NotNull(FrameworkRun.ProjectProblem(new() { ["big.js"] = new string('x', FrameworkRun.MaxBytes + 1) }, ["big.js"]));
    }

    [Fact]
    public void ARunThatWroteNothingSaysWhy()
    {
        var limits = new Stack.LimitsType { CompileMs = 1000, RunMs = 60_000, MemoryMB = 512 };
        Assert.Equal(AppReport.OutcomeType.TimedOut, FrameworkRun.Ending(new Termination.Killed(new KillReason.Timeout()), "", limits, FrameworkRun.Testing).Outcome);
        Assert.Equal(AppReport.OutcomeType.OutOfMemory,
            FrameworkRun.Ending(new Termination.Killed(new KillReason.Memory(600UL << 20)), "", limits, FrameworkRun.Testing).Outcome);
        Assert.Equal(AppReport.OutcomeType.OutOfMemory, FrameworkRun.Ending(new Termination.Finished(new ChildProcess.Exit.Exited(3)),
            "java.lang.OutOfMemoryError: Java heap space", limits, FrameworkRun.Testing).Outcome);
        var crash = FrameworkRun.Ending(new Termination.Finished(new ChildProcess.Exit.Exited(1)), "Error: boom", limits, FrameworkRun.Testing);
        Assert.Equal(AppReport.OutcomeType.Crashed, crash.Outcome);
        Assert.Contains("boom", crash.Message);
    }
}
