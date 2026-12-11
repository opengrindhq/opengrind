using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SharedTourM3Tests : IDisposable
{
    private readonly string tempDir;

    public SharedTourM3Tests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m3-t7-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "shared", "tour.json")))
            dir = dir.Parent;
        Assert.NotNull(dir);
        return dir!.FullName;
    }

    [Fact]
    public void SharedTour_ReadsSharedTourJsonAndExposesM3Stops()
    {
        var tourPath = Path.Combine(RepoRoot(), "shared", "tour.json");
        var file = SharedTour.Read(tourPath);
        Assert.Equal(1512, file.Width);
        Assert.Equal(945, file.Height);
        Assert.True(file.Stops.Count >= 80);

        var ids = file.Stops.Select(s => s.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var expected in new[]
        {
            "start-practice", "practice-room", "practice-run", "practice-passed", "practice-autocomplete",
            "help-start", "codebase-start", "codebase-room", "codebase-assistant", "codebase-explain",
            "assessment-start", "assessment-ready", "assessment-part1", "assessment-between", "assessment-part2",
        })
        {
            Assert.Contains(expected, ids);
        }
    }

    [Fact]
    public void SharedTour_FirstNameAndPrintEdit_WorkAcrossLanguages()
    {
        var files = new Dictionary<string, string>
        {
            ["clinic/time_range.py"] = "class TimeRange:\n    def overlaps(self, other):\n        return True\n",
            ["clinic/services/appointments.py"] = "def book(a, b):\n    return a.overlaps(b)\n",
        };
        var place = SharedTour.FirstName(files, ["time_range"], @"\b(overlaps)\(");
        Assert.NotNull(place);
        Assert.Equal("clinic/time_range.py", place!.Path);
        Assert.Equal(2, place.Line);

        Assert.Equal("clinic/queries/appointments.py", SharedTour.PrintEdit(CodeLanguage.Python)?.File);
        Assert.Equal("src/repositories/appointments.js", SharedTour.PrintEdit(CodeLanguage.JavaScript)?.File);
        Assert.Contains("AppointmentService.java", SharedTour.PrintEdit(CodeLanguage.Java)?.File);
        Assert.Null(SharedTour.PrintEdit(CodeLanguage.Cpp));
    }

    [Fact]
    public void SharedTour_MakeTourChanges_ModifiesCreatesAndDeletesFiles()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var sig = new DesignSignature("App", [], [new DesignSignature.Method("run", [], new OpenGrind.Core.ValueType.Bool())]);
                var dossier = new ProblemDossier(
                    id: "cb-tour", title: "Tour App", difficulty: Difficulty.Medium, topics: ["codebase"],
                    statement: "Inspect.", examples: [], constraints: [], signature: new Signature.Design(sig),
                    clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [], tests: [], followUps: [],
                    timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "test");
                var start = new BuildProject(CodeLanguage.Python, new Dictionary<string, string>
                {
                    ["main.py"] = "def main():\n    x = 1\n    y = 2\n    return x + y\n",
                    ["helper.py"] = "def helper():\n    return 1\n",
                    ["extra.py"] = "def extra():\n    return 2\n",
                }, "main.py");
                var q = new CodebaseQuestion(
                    id: "cb-tour", title: "Tour App", summary: "Tour.", difficulty: Difficulty.Medium,
                    track: "codebase", topic: "backend", statement: "Tour.",
                    formats: [CodebaseFormat.OnYourOwn],
                    phases: [new CodebasePhase("p1", "Fix", CodebasePhaseKind.Fix, "Fix it.")],
                    start: new Dictionary<CodeLanguage, BuildProject> { [CodeLanguage.Python] = start },
                    explain: [], methodPhases: new Dictionary<string, string> { ["run"] = "p1" }, dossier: dossier, testsMissing: false);
                var session = new CodebaseSession(q, CodebaseFormat.OnYourOwn, CodeLanguage.Python, app.Runner);
                var model = new PracticeModel(q.Dossier, CodeLanguage.Python, false, app.Settings, app.Runner, app.Store, codebase: session);

                var changed = SharedTour.MakeTourChanges(model, model.Codebase!);
                Assert.Equal("main.py", changed);
                Assert.Contains("# checked", model.Codebase!.Files.Project.Files["main.py"]);
                Assert.Contains(model.Codebase.Files.Project.Files.Keys, k => k.StartsWith("Notes", StringComparison.Ordinal));
                Assert.Equal(3, model.Codebase.Files.Project.Files.Count); // 3 original + 1 Notes - 1 deleted = 3
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }
}
