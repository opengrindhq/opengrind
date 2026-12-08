using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// One run of an Apps question's tests in its framework: the project's files and the test files to run go into a fresh run folder,
/// the real framework compiles and runs them in the runner's sandbox (no network, writes only in the run folder, no new process
/// while the tests run), and the result comes back as one `AppReport`.
///
/// - Java: `javac` over the main and test sources with the stack's jars, the resources copied beside the classes, then JUnit's
///   console launcher on the given test classes; its XML report is read here.
/// - Python: `shared/harness/apps/django_runner.py` runs the given test modules in its own process with Django's test runner.
/// - JavaScript: `shared/harness/apps/node_runner.mjs` imports the given node:test files into its own process.
///
/// No build tool runs and nothing is fetched: the packages are already unpacked by `PackageStore`. The run's own files go in the
/// project's `.opengrind` folder.
///
/// What the code prints or logs comes back twice: with the test that printed it (JUnit's captured output, and our runners' own),
/// and as the run's whole output, as a terminal shows it, with the runtime's and the framework's own noise left out.
internal sealed record FrameworkRun(Stack Stack, Toolchain Toolchain, string Packages, Launcher Launcher, LocalCodeRunner.ConfigurationType Configuration)
{
    /// What an app project may hold: about 150 files, 2 MB, 12 folders deep.
    public const int MaxFiles = 150;
    public const int MaxBytes = 2 << 20;
    public const int MaxDepth = 12;
    /// Folders the run makes in the project, which the project may not have.
    public static readonly string[] Reserved = [".opengrind", "node_modules"];
    /// The longest message kept for a test or a crash.
    public const int MessageLimit = 4000;
    /// The most of one test's output kept, and of the whole run's.
    public const int TestOutputLines = 200, TestOutputBytes = 16 << 10;
    public const int RunOutputLines = 2000, RunOutputBytes = 128 << 10;

    /// Why the project can't run as it is, or null.
    public static string? ProjectProblem(Dictionary<string, string> files, List<string> tests)
    {
        if (files.Count > MaxFiles) return $"The project has {files.Count} files; an app may have {MaxFiles}.";
        var bytes = files.Values.Sum(t => System.Text.Encoding.UTF8.GetByteCount(t));
        if (bytes > MaxBytes) return $"The project is {bytes >> 10} KB; an app may be {MaxBytes >> 20} MB.";
        foreach (var path in files.Keys.Order(StringComparer.Ordinal))
        {
            var parts = path.Split('/');
            if (parts.Length - 1 > MaxDepth) return $"{path} is more than {MaxDepth} folders deep.";
            if (Reserved.Contains(parts[0])) return $"{path}: the run makes its own {parts[0]} folder.";
        }
        if (tests.Count == 0) return "No test file was given to run.";
        foreach (var test in tests)
            if (!files.ContainsKey(test)) return $"The test file {test} isn't in the project.";
        return null;
    }

    public async Task<AppReport> Run(Dictionary<string, string> files, List<string> tests, CancellationToken cancellationToken = default)
    {
        if (ProjectProblem(files, tests) is { } problem) return AppReport.Unavailable(problem);
        if (!Stack.Accepts(Toolchain))
            return AppReport.Unavailable($"{Stack.Name} needs {Stack.Language.DisplayName} {Stack.Runtime} or later; this PC has {Toolchain.Version}.");
        // Granted when the packages were unpacked; again here (once per launch) in case that was before the container existed.
        if (Launcher.Sandboxed) Sandbox.GrantRead(Packages);
        Workspace workspace;
        try
        {
            workspace = Workspace.Create(Configuration.WorkDirectory);
            foreach (var (path, text) in files) workspace.Write(path, text);
            Directory.CreateDirectory(workspace.File(".opengrind"));
        }
        catch (Exception error)
        {
            return AppReport.Unavailable(error.Message);
        }
        try
        {
            return Stack.Language switch
            {
                CodeLanguage.Java => await RunJava(files, tests, workspace, cancellationToken),
                CodeLanguage.Python => await RunPython(tests, workspace, cancellationToken),
                CodeLanguage.JavaScript => await RunNode(tests, workspace, cancellationToken),
                _ => AppReport.Unavailable($"{Stack.Language.DisplayName} has no framework runs."),
            };
        }
        finally
        {
            if (!Configuration.KeepWorkDirectories) workspace.Remove();
        }
    }

    // MARK: - Java

    private async Task<AppReport> RunJava(Dictionary<string, string> files, List<string> tests, Workspace workspace, CancellationToken cancellationToken)
    {
        var report = new AppReport();
        var jars = Jars(Packages);
        var classes = workspace.File(".opengrind/classes");
        var sources = files.Keys.Where(k => k.EndsWith(".java", StringComparison.Ordinal)
            && (k.StartsWith("src/main/java/", StringComparison.Ordinal) || k.StartsWith("src/test/java/", StringComparison.Ordinal))).Order(StringComparer.Ordinal);
        try
        {
            var lines = new List<string> { "-cp", ArgfileLine(string.Join(Path.PathSeparator, jars)) };
            lines.AddRange(sources.Select(ArgfileLine));
            workspace.Write(".opengrind/javac.args", string.Join("\n", lines) + "\n");
        }
        catch (Exception error)
        {
            return AppReport.Unavailable(error.Message);
        }
        var compiler = Toolchain.Compiler ?? Toolchain.Executable;
        var compile = new Command(compiler, [
            "-encoding", "UTF-8", "-parameters", "-proc:none", "-g", "-nowarn", "--release", Stack.Runtime, "-d", classes,
            "@.opengrind/javac.args",
        ]);
        var compileStarted = MonotonicClock.Now;
        var compiled = await Launcher.RunToCompletion(compile, workspace, allowProcessCreation: true, TimeSpan.FromMilliseconds(Stack.Limits.CompileMs),
            memoryLimitMB: 2048, log: ".opengrind/compile.log", cancellationToken);
        report.CompileMs = Milliseconds(compileStarted);
        switch (compiled)
        {
            case Termination.Finished { Exit: ChildProcess.Exit.Exited { Code: 0 } }:
                break;
            case Termination.Finished { Exit: ChildProcess.Exit.Exited }:
                var log = workspace.Read(".opengrind/compile.log") ?? "";
                report.CompileErrors = JavacErrors(log);
                if (report.CompileErrors.Count == 0) report.CompileErrors = [new("", 0, log.Length > MessageLimit ? log[^MessageLimit..] : log)];
                return report;
            default:
                var stopped = Ending(compiled, workspace.Tail(".opengrind/compile.log", MessageLimit), Stack.Limits, Compiling);
                stopped.CompileMs = report.CompileMs;
                return stopped;
        }
        try
        {
            foreach (var folder in new[] { "src/main/resources", "src/test/resources" }) CopyContents(workspace.File(folder), classes);
            if (Launcher.Sandboxed) Sandbox.PrepareJavaClasses(classes);
        }
        catch (Exception error)
        {
            return AppReport.Unavailable($"couldn't copy the resources: {error.Message}");
        }
        report.Compiled = true;

        try
        {
            workspace.Write(".opengrind/java.args", "-cp\n" + ArgfileLine(string.Join(Path.PathSeparator, new[] { classes }.Concat(jars))) + "\n");
        }
        catch (Exception error)
        {
            return AppReport.Unavailable(error.Message);
        }
        var arguments = JavaOptions(Stack.Limits.MemoryMB, workspace.Path);
        // The project's own logging at INFO, as a Spring Boot app logs by default; the framework's stays at WARN.
        arguments.AddRange(ProjectPackages(files).Select(p => $"-Dlogging.level.{p}=INFO"));
        // Mockito's inline mocks need an agent; one named at start-up is used, where attaching one later would start a process.
        arguments.AddRange(jars.Where(IsMockitoCore).Select(j => "-javaagent:" + j));
        arguments.AddRange(["@.opengrind/java.args", "org.junit.platform.console.ConsoleLauncher", "execute", "--disable-banner",
            "--disable-ansi-colors", "--details=none", "--reports-dir", workspace.File(".opengrind/reports"),
            // Each test's output in its report, still printed as it comes.
            "--config=junit.platform.output.capture.stdout=true", "--config=junit.platform.output.capture.stderr=true"]);
        arguments.AddRange(tests.SelectMany(t => new[] { "--select-class", JavaClass(t) }));
        var (termination, ms) = await Supervised(new Command(Toolchain.Executable, arguments), workspace, cancellationToken);
        report.RunMs = ms;
        var reportsFolder = workspace.File(".opengrind/reports");
        var reports = Directory.Exists(reportsFolder) ? Directory.GetFiles(reportsFolder).Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal).ToList() : [];
        foreach (var name in reports.Where(n => n.EndsWith(".xml", StringComparison.Ordinal)))
        {
            try { report.Tests.AddRange(JUnitTests(File.ReadAllText(Path.Combine(reportsFolder, name)), files.Keys.ToHashSet())); }
            catch (IOException) { }
        }
        return Finish(report, termination, workspace, hasResults: reports.Count > 0);
    }

    /// The JVM's options: a heap below the run's memory (the JVM itself needs the rest), the quick start-up compiler, one time zone
    /// and locale everywhere, temporary files in the run folder (macOS's Java ignores TMPDIR), Byte Buddy (Mockito) on a JDK newer
    /// than it knows, and Spring's start-up noise off.
    public static List<string> JavaOptions(int memoryMB, string temporary) =>
    [
        $"-Xmx{Math.Max(256, memoryMB - 512)}m", "-XX:+UseSerialGC", "-XX:TieredStopAtLevel=1", "-XX:-UsePerfData", "-Xshare:auto",
        "-XX:+ExitOnOutOfMemoryError", "-Djava.awt.headless=true", "-Dfile.encoding=UTF-8", "-Dstdout.encoding=UTF-8",
        "-Dstderr.encoding=UTF-8", "-Duser.timezone=UTC", "-Duser.language=en",
        "-Duser.country=US", "-Djava.io.tmpdir=" + temporary, "-Dnet.bytebuddy.experimental=true", "-Dspring.main.banner-mode=off",
        "-Dspring.main.log-startup-info=false", "-Dlogging.level.root=WARN",
    ];

    /// The project's packages, at most two names deep, from its main sources: `src/main/java/com/clinic/web/A.java` → `com.clinic`.
    public static List<string> ProjectPackages(Dictionary<string, string> files)
    {
        const string root = "src/main/java/";
        var packages = new HashSet<string>();
        foreach (var path in files.Keys)
        {
            if (!path.StartsWith(root, StringComparison.Ordinal) || !path.EndsWith(".java", StringComparison.Ordinal)) continue;
            var folders = path[root.Length..].Split('/', StringSplitOptions.RemoveEmptyEntries)[..^1];
            if (folders.Length > 0) packages.Add(string.Join(".", folders.Take(2)));
        }
        return packages.Order(StringComparer.Ordinal).ToList();
    }

    public static List<string> Jars(string packages)
    {
        var folder = Path.Combine(packages, "jars");
        if (!Directory.Exists(folder)) return [];
        return Directory.GetFiles(folder, "*.jar").Order(StringComparer.Ordinal).ToList();
    }

    public static bool IsMockitoCore(string jar)
    {
        var name = Path.GetFileName(jar);
        return name.StartsWith("mockito-core-", StringComparison.Ordinal) && name.EndsWith(".jar", StringComparison.Ordinal);
    }

    /// `src/test/java/com/clinic/BookingTest.java` → `com.clinic.BookingTest`.
    public static string JavaClass(string testFile)
    {
        var name = testFile.EndsWith(".java", StringComparison.Ordinal) ? testFile[..^5] : testFile;
        foreach (var root in new[] { "src/test/java/", "src/main/java/" })
            if (name.StartsWith(root, StringComparison.Ordinal)) name = name[root.Length..];
        return name.Replace('/', '.');
    }

    /// One token of a javac or java @argfile: quoted, with its backslashes and quotes escaped.
    public static string ArgfileLine(string token) => "\"" + token.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    /// `src/main/java/a/B.java:12: error: cannot find symbol` lines.
    public static List<AppReport.CompileError> JavacErrors(string log)
    {
        var errors = new List<AppReport.CompileError>();
        foreach (var raw in log.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var text = raw.Trim();
            var at = text.IndexOf(": error: ", StringComparison.Ordinal);
            if (at < 0) continue;
            var place = text[..at];
            var colon = place.LastIndexOf(':');
            if (colon < 0 || !int.TryParse(place[(colon + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out var number)) continue;
            var file = place[..colon].Replace('\\', '/');
            if (!file.EndsWith(".java", StringComparison.Ordinal)) continue;
            errors.Add(new(file, number, text[(at + ": error: ".Length)..]));
        }
        return errors;
    }

    /// The tests of one JUnit XML report.
    public static List<AppReport.TestResult> JUnitTests(string xml, HashSet<string> files)
    {
        XDocument document;
        try { document = XDocument.Parse(xml); }
        catch (XmlException) { return []; }
        var results = new List<AppReport.TestResult>();
        foreach (var item in document.Descendants("testcase"))
        {
            var fullClass = (string?)item.Attribute("classname") ?? "";
            var className = fullClass.Split('.')[^1];
            var name = (string?)item.Attribute("name") ?? "";
            if (name.IndexOf('(') is var paren and >= 0 && name.EndsWith(')')) name = name[..paren];
            var seconds = double.TryParse((string?)item.Attribute("time"), NumberStyles.Float, CultureInfo.InvariantCulture, out var s) ? s : 0;
            var problem = item.Element("failure") ?? item.Element("error");
            var result = new AppReport.TestResult($"{className}.{name}", problem is null, ms: Math.Round(seconds * 1000 * 1000) / 1000);
            if (problem is not null)
            {
                var trace = problem.Value;
                result.Message = JavaFailureMessage((string?)problem.Attribute("type") ?? "", (string?)problem.Attribute("message") ?? "", trace);
                if (JavaPlace(trace, files) is { } place) (result.File, result.Line) = (place.File, place.Line);
            }
            else if (item.Element("skipped") is { } skipped)
            {
                var why = (string?)skipped.Attribute("message") ?? "";
                result.Message = why.Length == 0 ? "Skipped" : $"Skipped: {why}";
            }
            var blocks = item.Elements().Where(e => e.Name == "system-out" || e.Name == "system-err").Select(e => e.Value)
                .Where(b => !IsJUnitHeader(b)).Select(b => b.Trim('\n', '\r')).Where(b => b.Length > 0);
            result.Output = TestOutput(string.Join("\n", blocks), CodeLanguage.Java);
            results.Add(result);
        }
        return results;
    }

    /// The block JUnit's XML report writes into every test's output first: `unique-id: [engine:…]` and `display-name: …`.
    public static bool IsJUnitHeader(string block)
    {
        var lines = block.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries);
        return lines.Length > 0 && lines.All(l => l.StartsWith("unique-id: ", StringComparison.Ordinal) || l.StartsWith("display-name: ", StringComparison.Ordinal));
    }

    /// The exception's own message, cut to its first line, and the root cause's when there is one: a Spring context that didn't load
    /// says why only at the end of its chain.
    public static string JavaFailureMessage(string type, string message, string trace)
    {
        var first = message.Split('\n', 2)[0];
        var kind = type.Split('.')[^1];
        var text = kind.Length == 0 ? first : $"{kind}: {first}";
        if (text.Length > 500) text = text[..500] + "…";
        var causes = trace.Split('\n')
            .Select(line => line.TrimStart(' ', '\t'))
            .Where(line => line.StartsWith("Caused by: ", StringComparison.Ordinal) && !line.StartsWith("Caused by: [CIRCULAR REFERENCE", StringComparison.Ordinal))
            .Select(line => line["Caused by: ".Length..].TrimEnd('\r'))
            .ToList();
        if (causes.Count > 0)
        {
            var root = causes[^1];
            text += "\nCaused by: " + (root.Length > 1000 ? root[..1000] : root);
        }
        return text;
    }

    /// The first frame of a Java stack trace in a project file: `at com.clinic.Booking.book(Booking.java:42)`.
    public static (string File, int Line)? JavaPlace(string trace, HashSet<string> files)
    {
        var sorted = files.Order(StringComparer.Ordinal).ToList();
        foreach (var raw in trace.Split('\n'))
        {
            var text = raw.Trim();
            if (!text.StartsWith("at ", StringComparison.Ordinal) || !text.EndsWith(')')) continue;
            var open = text.LastIndexOf('(');
            if (open < 0) continue;
            var place = text[(open + 1)..^1];
            var colon = place.LastIndexOf(':');
            if (colon < 0 || !int.TryParse(place[(colon + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out var number)) continue;
            var fileName = place[..colon];
            if (!fileName.EndsWith(".java", StringComparison.Ordinal)) continue;
            // The frame's class names its package: the file is <package path>/<file name> under a source root.
            var method = text[3..open];
            if (method.LastIndexOf('/') is var slash and >= 0) method = method[(slash + 1)..];
            var parts = method.Split('.');
            var package = string.Join('/', parts.Take(Math.Max(0, parts.Length - 2)));
            var tail = package.Length == 0 ? fileName : package + "/" + fileName;
            if (sorted.FirstOrDefault(f => f == tail || f.EndsWith("/" + tail, StringComparison.Ordinal)) is { } file) return (file, number);
        }
        return null;
    }

    public static void CopyContents(string folder, string target)
    {
        if (!Directory.Exists(folder)) return;
        foreach (var source in Directory.EnumerateFileSystemEntries(folder, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(target, Path.GetRelativePath(folder, source));
            if (Directory.Exists(source)) Directory.CreateDirectory(destination);
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(source, destination, overwrite: true);
            }
        }
    }

    // MARK: - Python and JavaScript

    private async Task<AppReport> RunPython(List<string> tests, Workspace workspace, CancellationToken cancellationToken)
    {
        try
        {
            workspace.Write(".opengrind/django_runner.py", HarnessFiles.Text("apps/django_runner.py"));
        }
        catch (Exception error)
        {
            return AppReport.Unavailable(error.Message);
        }
        var site = Path.Combine(Packages, "site");
        var command = new Command(Toolchain.Executable,
            ["-I", "-B", "-X", "utf8", workspace.File(".opengrind/django_runner.py"), workspace.File(".opengrind/report.json"), site, .. tests.Select(PythonLabel)],
            new() { ["PYTHONDONTWRITEBYTECODE"] = "1", ["PYTHONIOENCODING"] = "utf-8", ["TZ"] = "UTC" });
        return await RunHarness(command, workspace, cancellationToken);
    }

    private async Task<AppReport> RunNode(List<string> tests, Workspace workspace, CancellationToken cancellationToken)
    {
        try
        {
            workspace.Write(".opengrind/node_runner.mjs", HarnessFiles.Text("apps/node_runner.mjs"));
            workspace.Write(".opengrind/node_reporter.mjs", HarnessFiles.Text("apps/node_reporter.mjs"));
            Links.Directory(workspace.File("node_modules"), Path.Combine(Packages, "node_modules"));
        }
        catch (Exception error)
        {
            return AppReport.Unavailable(error.Message);
        }
        var reporter = new Uri(workspace.File(".opengrind/node_reporter.mjs")).AbsoluteUri;
        var command = new Command(Toolchain.Executable,
            [.. Executables.NodeFlags, $"--max-old-space-size={Math.Max(128, Stack.Limits.MemoryMB - 256)}", "--test-reporter=" + reporter, "--test-reporter-destination=stdout",
             workspace.File(".opengrind/node_runner.mjs"), workspace.File(".opengrind/report.json"), .. tests],
            new() { ["TZ"] = "UTC" });
        return await RunHarness(command, workspace, cancellationToken);
    }

    /// `books/tests/test_api.py` → `books.tests.test_api`.
    public static string PythonLabel(string testFile)
    {
        var name = testFile.EndsWith(".py", StringComparison.Ordinal) ? testFile[..^3] : testFile;
        return name.Replace('/', '.');
    }

    /// Runs one of our runners, which writes `.opengrind/report.json`, and reads it.
    private async Task<AppReport> RunHarness(Command command, Workspace workspace, CancellationToken cancellationToken)
    {
        var (termination, ms) = await Supervised(command, workspace, cancellationToken);
        var report = new AppReport { RunMs = ms };
        if (workspace.Read(".opengrind/report.json", 64 << 20) is { } text)
        {
            AppHarnessReport? written = null;
            try { written = JsonSerializer.Deserialize(text, RunnerJson.Reading.GetTypeInfo<AppHarnessReport>()); }
            catch (JsonException) { }
            if (written is not null)
            {
                report.Compiled = written.Compiled;
                report.CompileErrors = written.CompileErrors;
                report.Tests = written.Tests.Select(t => t with { Output = t.Output is { } printed ? TestOutput(printed, Stack.Language) : null }).ToList();
                return Finish(report, termination, workspace, hasResults: true);
            }
        }
        return Finish(report, termination, workspace, hasResults: false);
    }

    // MARK: - Running

    /// Runs the tests' command in the sandbox, with no new process allowed, under the stack's time and memory limits.
    private async Task<(Termination, double)> Supervised(Command command, Workspace workspace, CancellationToken cancellationToken)
    {
        var started = MonotonicClock.Now;
        ChildProcess child;
        try
        {
            child = Launcher.Launch(command, workspace, allowProcessCreation: false, cpuSeconds: Stack.Limits.RunMs / 1000 * 2 + 5,
                stdout: ".opengrind/run.log", stderr: null);
        }
        catch (Exception error)
        {
            try { workspace.Write(".opengrind/run.log", error.Message); } catch { }
            return (new Termination.Finished(new ChildProcess.Exit.Exited(127)), 0);
        }
        var watch = new Watch
        {
            Deadline = MonotonicClock.Now + TimeSpan.FromMilliseconds(Stack.Limits.RunMs),
            MemoryLimit = (ulong)Stack.Limits.MemoryMB << 20,
            OutputFiles = [workspace.File(".opengrind/run.log")],
            OutputLimit = Configuration.OutputLimitTotalBytes,
            PollInterval = TimeSpan.FromMilliseconds(20),
        };
        var termination = await Supervision.Supervise(child, watch, cancellationToken: cancellationToken);
        return (termination, Milliseconds(started));
    }

    /// The report with how the run ended. A run that wrote its results finished, whatever its exit code (a failing test is exit 1).
    private AppReport Finish(AppReport report, Termination termination, Workspace workspace, bool hasResults)
    {
        report = report with { Output = RunOutput(workspace.Read(".opengrind/run.log", 4 << 20) ?? "", Stack.Language) };
        if (termination is Termination.Finished && hasResults) return report;
        var log = workspace.Tail(".opengrind/run.log", MessageLimit);
        var ended = Ending(termination, log, Stack.Limits, Testing);
        ended.Compiled = report.Compiled;
        ended.CompileErrors = report.CompileErrors;
        ended.Tests = report.Tests;
        ended.CompileMs = report.CompileMs;
        ended.RunMs = report.RunMs;
        ended.Output = report.Output;
        return ended;
    }

    // MARK: - Output

    /// One test's output as the room shows it: without the runtime's noise, cut at `TestOutputLines` lines or `TestOutputBytes`.
    public static string? TestOutput(string text, CodeLanguage language) =>
        Cut(WithoutNoise(text, language), TestOutputLines, TestOutputBytes);

    /// The run's whole output as the room's console shows it, cut at `RunOutputLines` lines or `RunOutputBytes`.
    public static string? RunOutput(string log, CodeLanguage language) =>
        Cut(WithoutNoise(log, language), RunOutputLines, RunOutputBytes);

    /// `text` without the lines the runtime and the framework print on their own, which aren't the code's: the JVM's warnings
    /// about how the libraries use it, Spring's test set-up before its logging is configured, JUnit's closing summary (the room
    /// lists the results), Django's note that its checks found nothing, and Node's notes on experimental features. MockMvc's dump of a
    /// failed request becomes one line.
    public static string WithoutNoise(string text, CodeLanguage language)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n').ToList();
        switch (language)
        {
            case CodeLanguage.Java:
                var end = lines.FindLastIndex(l => l.StartsWith("Test run finished after ", StringComparison.Ordinal));
                if (end >= 0)
                {
                    var failures = lines.Take(end).ToList().FindLastIndex(l => l.StartsWith("Failures (", StringComparison.Ordinal) && l.EndsWith("):", StringComparison.Ordinal));
                    lines = lines.Take(failures >= 0 ? failures : end).ToList();
                }
                lines.RemoveAll(line =>
                    (line.StartsWith("OpenJDK ", StringComparison.Ordinal) || line.StartsWith("Java HotSpot(TM) ", StringComparison.Ordinal))
                        && line.Contains(" VM warning: ", StringComparison.Ordinal)
                    || line.StartsWith("WARNING: ", StringComparison.Ordinal) && JavaWarnings.Any(w => line.Contains(w, StringComparison.Ordinal))
                    || IsSpringSetUp(line));
                lines = CollapsingMockMvc(lines);
                break;
            case CodeLanguage.Python:
                lines.RemoveAll(l => l.StartsWith("System check identified no issues (", StringComparison.Ordinal));
                break;
            case CodeLanguage.JavaScript:
                var kept = new List<string>();
                var afterWarning = false;
                foreach (var line in lines)
                {
                    var warning = line.StartsWith("(node:", StringComparison.Ordinal) && line.Contains(") ExperimentalWarning: ", StringComparison.Ordinal);
                    if (!(warning || afterWarning && line.StartsWith("(Use `node --trace-warnings", StringComparison.Ordinal))) kept.Add(line);
                    afterWarning = warning;
                }
                lines = kept;
                break;
        }
        return string.Join("\n", lines);
    }

    /// What the JVM's own warnings are about: a library reaching into the JDK, an agent, native access.
    public static readonly string[] JavaWarnings =
    [
        "sun.misc.Unsafe", "final field", "Final field", "final-field", "Java agent", "-javaagent",
        "EnableDynamicAgentLoading", "serviceability tool", "native access", "--enable-native-access",
        "Restricted methods", "restricted method", "Please consider reporting this to the maintainers",
    ];

    /// Spring's test set-up logging before Spring Boot configures logging: `12:00:01.234 [main] INFO org.springframework…`, any
    /// thread name (`[Test worker]`).
    public static bool IsSpringSetUp(string line) => SpringSetUp.IsMatch(line);

    public static readonly System.Text.RegularExpressions.Regex SpringSetUp =
        new(@"^\d\d:\d\d:\d\d\.\d{3} \[[^\]]*\] (TRACE|DEBUG|INFO) org\.springframework\.", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    /// MockMvc's dump of a failed request (Spring prints it on a failure when the test class has `@AutoConfigureMockMvc`), from
    /// `MockHttpServletRequest:` to the response's `Cookies = […]`, as one line with the response's status and body: the rest is
    /// pages of the framework's fields.
    public static List<string> CollapsingMockMvc(List<string> lines)
    {
        var output = new List<string>();
        bool inDump = false, inResponse = false;
        string status = "", body = "";
        foreach (var line in lines)
        {
            var text = line.Trim(' ', '\t');
            if (text == "MockHttpServletRequest:")
            {
                if (inDump) output.Add(MockMvcLine(status, body));
                (inDump, inResponse, status, body) = (true, false, "", "");
                continue;
            }
            if (!inDump) { output.Add(line); continue; }
            if (text == "MockHttpServletResponse:") { inResponse = true; continue; }
            if (!inResponse) continue;
            if (text.StartsWith("Status = ", StringComparison.Ordinal)) status = text["Status = ".Length..];
            else if (text.StartsWith("Body = ", StringComparison.Ordinal)) body = text["Body = ".Length..];
            else if (text.StartsWith("Cookies = ", StringComparison.Ordinal))
            {
                output.Add(MockMvcLine(status, body));
                (inDump, inResponse) = (false, false);
            }
        }
        if (inDump) output.Add(MockMvcLine(status, body));
        return output;
    }

    /// `MockMvc response: status 400, body {"error":"…"}`, the body cut at 300 characters.
    public static string MockMvcLine(string status, string body)
    {
        var line = "MockMvc response: status " + (status.Length == 0 ? "?" : status);
        if (body.Length > 0) line += ", body " + (body.Length > 300 ? body[..300] + "…" : body);
        return line;
    }

    /// `text` without blank lines at either end, kept to `maxLines` lines and `maxBytes` UTF-8 bytes, with a last line saying how
    /// many lines were cut; null when nothing is left.
    public static string? Cut(string text, int maxLines, int maxBytes)
    {
        var all = text.Split('\n').Select(l => l.EndsWith('\r') ? l[..^1] : l).ToList();
        while (all.Count > 0 && string.IsNullOrWhiteSpace(all[0])) all.RemoveAt(0);
        while (all.Count > 0 && string.IsNullOrWhiteSpace(all[^1])) all.RemoveAt(all.Count - 1);
        if (all.Count == 0) return null;
        var kept = new List<string>();
        var bytes = 0;
        var partial = false;
        foreach (var line in all)
        {
            if (kept.Count >= maxLines) break;
            var size = Encoding.UTF8.GetByteCount(line) + 1;
            if (bytes + size > maxBytes)
            {
                // The start of a long line, to a character's edge.
                var part = new StringBuilder();
                var partBytes = 0;
                var elements = StringInfo.GetTextElementEnumerator(line);
                while (elements.MoveNext())
                {
                    var character = elements.GetTextElement();
                    var characterBytes = Encoding.UTF8.GetByteCount(character);
                    if (bytes + partBytes + characterBytes + 1 > maxBytes) break;
                    part.Append(character);
                    partBytes += characterBytes;
                }
                if (part.Length > 0) { kept.Add(part + "…"); partial = true; }
                break;
            }
            kept.Add(line);
            bytes += size;
        }
        var left = all.Count - kept.Count + (partial ? 1 : 0);
        var output = string.Join("\n", kept);
        return left == 0 ? output : output + $"\n[… {left} more {(left == 1 ? "line" : "lines")} not shown]";
    }

    public const string Compiling = "The compile", Testing = "The tests";

    /// A run that didn't write its results: why, from how it was stopped and the end of what it printed.
    public static AppReport Ending(Termination termination, string log, Stack.LimitsType limits, string what)
    {
        var output = log.Trim();
        var outOfMemory = output.Contains("java.lang.OutOfMemoryError", StringComparison.Ordinal) || output.Contains("heap out of memory", StringComparison.Ordinal)
            || output.Contains("MemoryError", StringComparison.Ordinal);
        switch (termination)
        {
            case Termination.Killed { Reason: KillReason.Timeout }:
                var limit = RunJob.Format(TimeSpan.FromMilliseconds(what == Compiling ? limits.CompileMs : limits.RunMs));
                return new AppReport { Outcome = AppReport.OutcomeType.TimedOut, Message = $"Stopped: {what.ToLowerInvariant()} took longer than {limit}." };
            case Termination.Killed { Reason: KillReason.Memory memory }:
                return new AppReport
                {
                    Outcome = AppReport.OutcomeType.OutOfMemory,
                    Message = $"Stopped: {what.ToLowerInvariant()} used {memory.Bytes >> 20} MB, over the limit of {limits.MemoryMB} MB.",
                };
            case Termination.Killed { Reason: KillReason.Output }:
                return new AppReport { Outcome = AppReport.OutcomeType.Crashed, Message = $"Stopped: {what.ToLowerInvariant()} printed more than the output limit." };
            case Termination.Killed:
                return new AppReport { Outcome = AppReport.OutcomeType.Crashed, Message = "cancelled" };
            case Termination.Finished when outOfMemory:
                return new AppReport { Outcome = AppReport.OutcomeType.OutOfMemory, Message = $"Ran out of memory (limit {limits.MemoryMB} MB).\n" + output };
            case Termination.Finished finished:
                return new AppReport { Outcome = AppReport.OutcomeType.Crashed, Message = $"{what} stopped before reporting ({finished.Exit}).\n" + output };
            default:
                return new AppReport { Outcome = AppReport.OutcomeType.Crashed, Message = output };
        }
    }

    public static double Milliseconds(TimeSpan since) => Math.Round((MonotonicClock.Now - since).TotalMilliseconds);
}
