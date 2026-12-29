using System.Globalization;
using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Dossier.Tests;

/// The two pilot questions as the catalog build writes them (`jobs/build/build.py <dir> --ids=spreadsheet-formulas,trace-explorer`;
/// the directory in `OPENGRIND_CODEBASE_DIST`, else `dist/`). A locally built file still has its hidden tests and what the room
/// holds back, which is what these tests need: the room's own loading must leave the held-back part out.
internal static class CodebasePilots
{
    internal static readonly string[] Ids = ["spreadsheet-formulas", "trace-explorer"];

    internal static string Repository => BuiltCatalog.Root;

    internal static string Directory =>
        Environment.GetEnvironmentVariable("OPENGRIND_CODEBASE_DIST") is { } path ? path : Path.Combine(Repository, "dist");

    /// With `OPENGRIND_CODEBASE_DIST` set (`jobs/local/local.sh check` sets it) the suite always runs, and missing pages fail it.
    internal static void Need() =>
        TestInputs.Require(
            Environment.GetEnvironmentVariable("OPENGRIND_CODEBASE_DIST") is not null || Ids.All(id => File.Exists(FilePath(id))),
            "the built Codebase questions", "jobs/local/local.sh tests (it builds them into a folder of their own)");

    internal static string FilePath(string id) => Path.Combine(Directory, "q", $"{id}.json");

    internal static CodebaseQuestion Question(string id) => CodebasePage.Question(File.ReadAllBytes(FilePath(id)));

    internal static CodebaseHeldBack Held(string id) =>
        Assert.IsType<CodebaseHeldBack>(CodebasePage.HeldBackInQuestionFile(File.ReadAllBytes(FilePath(id))));

    /// A project from the catalog's source folder: a wrong version, say.
    internal static BuildProject Project(string id, string folder, CodeLanguage language, string entry)
    {
        var root = Path.GetFullPath(Path.Combine(Repository, "catalog", "questions", "codebase", id, folder, RawEnum.Of(language)));
        var files = new Dictionary<string, string>();
        foreach (var path in System.IO.Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            if (Path.GetExtension(path) is not (".py" or ".java")) continue;
            files[Path.GetRelativePath(root, path).Replace('\\', '/')] = File.ReadAllText(path);
        }
        return new BuildProject(language, files, entry);
    }
}

// Codebase pilots.
public class CodebasePilotTests
{
    public static TheoryData<string> PilotIds => new(CodebasePilots.Ids);

    [Theory, MemberData(nameof(PilotIds))]
    public void APilotLoadsWithItsLargeTestsPacked(string id)
    {
        CodebasePilots.Need();
        var q = CodebasePilots.Question(id);
        var shipped = System.IO.Directory.GetFileSystemEntries(Path.Combine(CodebasePilots.Repository, "catalog", "questions", "codebase", id, "start"))
            .Select(Path.GetFileName).Where(n => !n!.StartsWith('.')).ToHashSet();
        Assert.True(q.Languages.Select(l => RawEnum.Of(l)).ToHashSet().SetEquals(shipped!), "every language the project has a start folder for");
        Assert.False(q.TestsMissing);
        Assert.NotEmpty(q.PackedTests);
        var inflated = q.Inflated();
        foreach (var test in inflated.Dossier.Tests.Where(t => t.TimeMs is not null))
        {
            if (test.Args.FirstOrDefault() is not JSONValue.Array calls) { Assert.Fail($"{test.Id} has no calls"); continue; }
            Assert.True(calls.Value.Count > 100, $"{test.Id} inflated to its calls");
        }
    }

    private static int Count(string text) => new StringInfo(text).LengthInTextElements;

    private static string Trimmed(string text) => text.Trim(' ', '\t');

    /// Everything a pilot holds back, in pieces long enough to mean something, leaving out what the project or the brief says
    /// itself (a bug's held-back words may be a file's name).
    internal static List<string> HeldPieces(CodebaseQuestion q, CodebaseHeldBack held)
    {
        var open = string.Join("\n", q.Start.Values.SelectMany(p => p.Files.Values).Concat(q.Start.Values.SelectMany(p => p.Files.Keys)).Append(q.Statement)
            .Concat(q.Phases.SelectMany(p => new[] { p.Title, p.Brief })));
        var pieces = new List<string>();
        foreach (var bug in held.Bugs)
        {
            pieces.Add(bug.What);
            pieces.AddRange(bug.NeverReveal);
            if (bug.Reported is { } reported) pieces.Add(reported);
        }
        pieces.AddRange(held.Explain.Select(e => e.Key));
        pieces.AddRange(q.Dossier.Tests.Where(t => !t.Visible).Select(t => t.Id));
        var inflated = q.Inflated();
        foreach (var test in inflated.Dossier.Tests.Where(t => t.TimeMs is not null))
        {
            var text = new JSONValue.Array(test.Args).CompactText;
            var info = new StringInfo(text);
            var from = Count(text) / 2;
            pieces.Add(info.SubstringByTextElements(from, Math.Min(60, info.LengthInTextElements - from)));
        }
        foreach (var files in held.Reference.Files.Values)
        {
            foreach (var (path, text) in files)
            {
                if (q.Start.Values.Any(p => p.Files.GetValueOrDefault(path) == text)) continue;
                var startLines = q.Start.Values.SelectMany(p => p.Files.Values).SelectMany(f => f.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(Trimmed)).ToHashSet();
                pieces.AddRange(text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(Trimmed).Where(l => Count(l) >= 30 && !startLines.Contains(l)));
            }
        }
        foreach (var format in (held.Chapter?.Formats ?? []).Values)
        {
            foreach (var part in format.Parts)
            {
                var plain = Regex.Replace(part.Html, "<[^>]+>", " ");
                pieces.AddRange(plain.Split(". ").Select(s => s.Trim()).Where(s => Count(s) >= 40));
            }
        }
        return pieces.Where(p => p.Length > 0 && !open.Contains(p, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    [Theory, MemberData(nameof(PilotIds))]
    public async Task TheAssistantsRequestHoldsNothingFromOutsideTheProject(string id)
    {
        CodebasePilots.Need();
        var q = CodebasePilots.Question(id);
        var pieces = HeldPieces(q, CodebasePilots.Held(id));
        Assert.True(pieces.Count > 20, "the check has something to look for");
        foreach (var format in q.Formats.Where(f => f.WithAI))
        {
            foreach (var language in q.Languages)
            {
                // The assistant searches everything and reads the files: what its lookups bring back is the project only.
                var files = (q.Start.TryGetValue(language, out var start) ? start.Files.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList() : [])
                    .Take(CodebaseLookup.MaxLookups - 1).ToList();
                var model = new CodebaseFakeModel([.. new[] { "LOOKUP search ." }.Concat(files.Select(f => $"LOOKUP read {f}")).Append("Done.")]);
                var session = new CodebaseSession(q, format, language, new CodebaseFakeRunner(), new ManualClock(), CodebasePages.Assistant(model));
                // Open every phase the format runs, so every brief is in the request.
                foreach (var phase in session.Phases.ToList())
                {
                    foreach (var question in session.OpenQuestions) session.Answer(question.Id, "an answer");
                    _ = await session.Run();
                }
                Assert.Equal(session.Phases.Count, session.Progress.Open.Count);
                await session.Ask("Walk me through the project.");
                Assert.Equal(files.Count + 1, session.Chat[^1].Lookups.Count);
                var request = model.Requests.Last();
                var sent = string.Join("\n", request.System.Select(s => s.Text).Concat(request.Messages.Select(m => m.Text)));
                foreach (var piece in pieces)
                {
                    Assert.False(sent.Contains(piece, StringComparison.OrdinalIgnoreCase),
                        $"{id} {format} {language}: \"{piece[..Math.Min(80, piece.Length)]}\" reached the assistant");
                }
                Assert.True(!sent.Contains("neverReveal", StringComparison.Ordinal) && !sent.Contains("heldBack", StringComparison.Ordinal));
            }
        }
    }

    // MARK: - The runner's limits on a real pilot

    internal static readonly LocalCodeRunner Runner = new(LocalCodeRunner.ConfigurationType.ForTests());
    /// The app's own limits (2 s a test), for the test that a scale test's own longer limit replaces them.
    internal static readonly LocalCodeRunner AppLimits =
        new(new LocalCodeRunner.ConfigurationType { WorkDirectory = TestCaches.Runs, CacheDirectory = TestCaches.CppRuntime });

    internal static async Task Require(CodeLanguage language)
    {
        CodebasePilots.Need();
        TestInputs.Require((await Runner.AvailableLanguages()).Contains(language), language.DisplayName, $"an install of {language.DisplayName}");
    }

    /// Spreadsheet's long chain, with the dossier a scale run uses.
    internal static (ProblemDossier, TestCase) LongChain(int? stackMb)
    {
        var q = CodebasePilots.Question("spreadsheet-formulas").Inflated();
        var chain = q.Dossier.Tests.First(t => t.Id == "scale-long-chain") with { };
        Assert.True(chain.StackMb == 8, "the scale phase's stack reaches its tests");
        chain.StackMb = stackMb;
        var phases = q.Phases.Select(p => p.Id).ToHashSet();
        return (q.DossierFor(phases, [chain]), chain);
    }

    [Fact]
    public async Task ARecursiveSheetFailsTheLongChainOnAnEightMegabyteJavaStackAndTheReferencePasses()
    {
        await Require(CodeLanguage.Java);
        var (dossier, chain) = LongChain(8);
        var recursive = CodebasePilots.Project("spreadsheet-formulas", "wrong/recursive-with-cache", CodeLanguage.Java, "Sheet.java");
        var caught = await Runner.Run(recursive, dossier, [chain]);
        Assert.True(caught.Cases.FirstOrDefault()?.Passed == false, $"{caught.Summary} {caught.Message}");
        Assert.True(caught.Cases.FirstOrDefault()?.Status != CaseResult.OutcomeType.NotRun, $"it ran and failed: {caught.Summary}");

        var held = CodebasePilots.Held("spreadsheet-formulas");
        var reference = new BuildProject(CodeLanguage.Java, held.Reference.Files["java"], "Sheet.java");
        var passed = await Runner.Run(reference, dossier, [chain]);
        Assert.True(passed.Status == RunResult.StatusType.Passed, $"{passed.Summary} {passed.Message}");

        // The same recursion survives on a roomy stack: the phase's stackMb is what stops it. Not on the harness's own 64 MB, which it
        // only just fits: a machine slow to compile the methods runs more of them interpreted, on bigger frames, and overflows it.
        var (open, roomy) = LongChain(256);
        var survives = await Runner.Run(recursive, open, [roomy]);
        Assert.True(survives.Status == RunResult.StatusType.Passed, $"{survives.Summary} {survives.Message}");
    }

    [Fact]
    public async Task TestsOfPhasesWithDifferentStacksRunApartAndComeBackInOrder()
    {
        await Require(CodeLanguage.Java);
        var q = CodebasePilots.Question("spreadsheet-formulas").Inflated();
        var held = CodebasePilots.Held("spreadsheet-formulas");
        var reference = new BuildProject(CodeLanguage.Java, held.Reference.Files["java"], "Sheet.java");
        var tests = q.Tests(["fix", "scale"]).Where(t => t.Id is "scale-long-chain" or "fix-column-after-z" or "fix-column-zz").ToList();
        Assert.Equal(2, tests.Select(t => t.StackMb).Distinct().Count());
        var result = await Runner.Run(reference, q.DossierFor(q.Phases.Select(p => p.Id).ToHashSet(), tests), tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.Summary);
        Assert.Equal(tests.Select(t => t.Id).ToList(), result.Cases.Select(c => c.TestID).ToList());
    }

    [Fact]
    public async Task TheReferencePassesEveryScaleTestWithinItsOwnLimitNotTheRunnersTwoSeconds()
    {
        await Require(CodeLanguage.Python);
        var q = CodebasePilots.Question("spreadsheet-formulas").Inflated();
        var held = CodebasePilots.Held("spreadsheet-formulas");
        var reference = new BuildProject(CodeLanguage.Python, held.Reference.Files["python"], "solution.py");
        var tests = q.Tests(["scale"], examples: false);
        Assert.Contains(tests, t => (t.TimeMs?.Milliseconds(CodeLanguage.Python) ?? 0) > 2000);
        var result = await AppLimits.Run(reference, q.DossierFor(q.Phases.Select(p => p.Id).ToHashSet(), tests), tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, $"{result.Summary} {result.Message}");
    }
}
