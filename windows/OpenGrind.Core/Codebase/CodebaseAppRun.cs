using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// An app task's run read the way the room reads a project's: the files and test files a run sends to the framework, the
/// framework's report turned into one result per test of the question, and what the room's output lists.
public static class CodebaseAppRun
{
    /// The ending of a language's test files: `jobs/verify/apps.py` passes the same files to a run.
    public static string TestSuffix(CodeLanguage language) => language switch
    {
        CodeLanguage.Java => ".java",
        CodeLanguage.Python => ".py",
        _ => ".js",
    };

    /// A test's id from its name in any framework, so the three agree: createsANote, test_creates_a_note and 'creates a note' are all
    /// creates-a-note. The same rule as `jobs/verify/apps.py`'s `test_id`.
    public static string TestID(string name)
    {
        var text = name.StartsWith("test_", StringComparison.Ordinal) ? name[5..] : name;
        text = Regex.Replace(text, "([a-z])([A-Z])", "$1 $2");
        text = Regex.Replace(text, "([A-Z])([A-Z][a-z])", "$1 $2");
        text = Regex.Replace(text, "([A-Za-z])([0-9])|([0-9])([A-Za-z])", "$1$3 $2$4");
        return string.Join("-", Regex.Split(text, "[^A-Za-z0-9]+").Where(w => w.Length > 0).Select(w => w.ToLowerInvariant()));
    }

    /// The id of a test the report names: JUnit and Django name a test `Class.method`, the node runner by its title (Swift's
    /// `testID(reported:language:)`).
    public static string TestID(string reported, CodeLanguage language)
    {
        var dot = reported.LastIndexOf('.');
        if (language == CodeLanguage.JavaScript || dot < 0) return TestID(reported);
        return TestID(reported[(dot + 1)..]);
    }

    /// What a run sends: the project as it is now with the visible test files as the task gave them (the candidate can't change
    /// them), the framework's hidden test files when `hidden`, and the test files to run among them.
    public static (Dictionary<string, string> Files, List<string> Tests) Files(
        BuildProject project, BuildProject? start, CodebaseFramework framework, CodebaseHiddenFiles? hidden)
    {
        var files = new Dictionary<string, string>(project.Files);
        foreach (var path in framework.ReadOnly)
            if (start?.Files.GetValueOrDefault(path) is { } text) files[path] = text;
        var suffix = TestSuffix(framework.Language);
        var tests = framework.ReadOnly.Where(p => p.EndsWith(suffix, StringComparison.Ordinal) && files.ContainsKey(p)).ToList();
        foreach (var (path, text) in hidden?.Files.GetValueOrDefault(framework.Id) ?? [])
        {
            files[path] = text;
            if (path.EndsWith(suffix, StringComparison.Ordinal)) tests.Add(path);
        }
        tests.Sort(StringComparer.Ordinal);
        return (files, tests);
    }

    /// One result per test of `tests`, in their order, from the framework's report. A test the report doesn't name didn't run, or
    /// was stopped with the run: timed out, out of memory or crashed.
    public static RunResult Result(AppReport report, List<TestCase> tests, CodeLanguage language)
    {
        var reported = ByID(report, language);
        var compileError = report.Outcome == AppReport.OutcomeType.Finished && (!report.Compiled || report.CompileErrors.Count > 0);
        var status = report.Outcome switch
        {
            AppReport.OutcomeType.Unavailable => RunResult.StatusType.Unavailable,
            AppReport.OutcomeType.TimedOut => RunResult.StatusType.Timeout,
            AppReport.OutcomeType.OutOfMemory => RunResult.StatusType.MemoryLimit,
            AppReport.OutcomeType.Crashed => RunResult.StatusType.RuntimeError,
            _ => compileError ? RunResult.StatusType.CompileError
                : tests.All(t => reported.GetValueOrDefault(t.Id)?.Passed == true) ? RunResult.StatusType.Passed : RunResult.StatusType.Failed,
        };
        var stopped = report.Outcome switch
        {
            AppReport.OutcomeType.TimedOut => CaseResult.OutcomeType.Timeout,
            AppReport.OutcomeType.OutOfMemory => CaseResult.OutcomeType.MemoryLimit,
            AppReport.OutcomeType.Crashed => CaseResult.OutcomeType.Error,
            _ => CaseResult.OutcomeType.NotRun,
        };
        var cases = tests.Select(test =>
        {
            if (compileError || !reported.TryGetValue(test.Id, out var found))
                return new CaseResult(test.Id, passed: false, visible: test.Visible, args: [], expected: JSONValue.NullValue, actual: null,
                    error: compileError ? null : report.Message, outcome: compileError ? CaseResult.OutcomeType.NotRun : stopped);
            return new CaseResult(test.Id, passed: found.Passed, visible: test.Visible, args: [], expected: JSONValue.NullValue, actual: null,
                error: found.Passed ? null : found.Message, timeMs: found.Ms,
                outcome: found.Passed ? CaseResult.OutcomeType.Passed : CaseResult.OutcomeType.Wrong);
        }).ToList();
        return new RunResult(status, language, cases, report.CompileMs + report.RunMs, Message(report));
    }

    /// A run that held hidden tests, as the room may show it: what stopped it says only its first line, since the rest is the end
    /// of the run's output, which can hold a hidden test's request, response or data.
    public static AppReport WithHiddenTests(AppReport report) =>
        report with { Message = report.Message?.Split('\n', 2)[0] };

    /// The report's tests by their ids; the first of two with one id counts.
    internal static Dictionary<string, AppReport.TestResult> ByID(AppReport report, CodeLanguage language)
    {
        var tests = new Dictionary<string, AppReport.TestResult>();
        foreach (var test in report.Tests) tests.TryAdd(TestID(test.Id, language), test);
        return tests;
    }

    /// The run's own message: the compile errors as `file:line: message`, or what stopped it.
    internal static string? Message(AppReport report) =>
        report.CompileErrors.Count > 0 ? string.Join("\n", report.CompileErrors.Select(Place)) : report.Message;

    internal static string Place(AppReport.CompileError error) =>
        error.File.Length == 0 ? error.Message : $"{error.File}:{error.Line}: {error.Message}";

    /// The first line of a run's output: "2 of 3 tests failed", "Didn't compile", "Timed out".
    public static string Headline(RunResult.StatusType status, int passed, int total) => status switch
    {
        RunResult.StatusType.Passed => total == 1 ? "The test passed" : $"All {total} tests passed",
        RunResult.StatusType.CompileError => "Didn't compile",
        RunResult.StatusType.Timeout => "Timed out",
        RunResult.StatusType.MemoryLimit => "Ran out of memory",
        RunResult.StatusType.RuntimeError => "Stopped before the tests finished",
        RunResult.StatusType.Unavailable or RunResult.StatusType.InternalError => "Couldn't run",
        _ => $"{total - passed} of {total} tests failed",
    };

    /// One line of the room's output after a run.
    public sealed record Line(Line.KindType Kind, string Title, string? Message = null, string? Place = null, string? Output = null)
    {
        public enum KindType { Compile, Stopped, Failed, Passed }
    }

    /// What the room lists after a run of `tests`: the compile errors, then what stopped the run, then the failing tests, each
    /// with its message and place, then the passing ones. Only the tests given are named, so a hidden test never is.
    public static List<Line> Output(AppReport report, List<TestCase> tests, CodeLanguage language)
    {
        var lines = report.CompileErrors.Select(e => new Line(Line.KindType.Compile, Place(e))).ToList();
        if ((report.Outcome != AppReport.OutcomeType.Finished || (lines.Count == 0 && !report.Compiled)) && report.Message is { Length: > 0 } message)
            lines.Add(new Line(Line.KindType.Stopped, message));
        var found = ByID(report, language);
        var failed = new List<Line>();
        var passed = new List<Line>();
        foreach (var test in tests)
        {
            if (!found.TryGetValue(test.Id, out var result)) continue;
            if (result.Passed)
            {
                passed.Add(new Line(Line.KindType.Passed, test.Id, Output: result.Output));
            }
            else
            {
                var place = result.File is { } file ? (result.Line is { } line ? $"{file}:{line}" : file) : null;
                failed.Add(new Line(Line.KindType.Failed, test.Id, result.Message, place, result.Output));
            }
        }
        return [.. lines, .. failed, .. passed];
    }

    /// The run's whole output, as a terminal shows it, for the room's Console. Null when the run printed nothing, and for a run
    /// that held hidden tests: what one of them printed could carry its input, and its output can't be told from the rest.
    public static string? Console(AppReport report, List<TestCase> tests)
    {
        if (!tests.All(t => t.Visible) || report.Output is not { Length: > 0 } output) return null;
        return output;
    }
}
