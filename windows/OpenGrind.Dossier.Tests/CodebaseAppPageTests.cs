using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// An app task's page as `jobs/verify/apps.py` builds it from the small fixture app (`shared/fixtures/dossier/codebase-app-page.json`,
/// recorded by `jobs/verify/test_apps.py`), read into the question the room runs on. What it reads is recorded by the Mac's
/// test (`codebase-app-decoded.json`, `OPENGRIND_RECORD_APP_DECODED=1 swift test --filter CodebaseAppPageTests`); this test
/// reads the same page into the same record, so when it passes the Windows app reads app tasks as the Mac's does.
public class CodebaseAppPageTests
{
    private static string Folder([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", "..", "shared", "fixtures", "dossier"));

    private static byte[] PageBytes => File.ReadAllBytes(Path.Combine(Folder(), "codebase-app-page.json"));
    private static byte[] DecodedBytes => File.ReadAllBytes(Path.Combine(Folder(), "codebase-app-decoded.json"));

    private static JSONValue Strings(IEnumerable<string> items) => items.Select(s => (JSONValue)s).ToList();

    /// What the room reads from an app task, as plain JSON: the frameworks, each start's files and rules, the phases and the tests.
    private static JSONValue Summary(CodebaseQuestion q)
    {
        var frameworks = q.Frameworks.Select(f =>
        {
            var project = q.StartFor(f.Id);
            return (JSONValue)new Dictionary<string, JSONValue>
            {
                ["id"] = f.Id, ["title"] = f.Title, ["language"] = RawEnum.Of(f.Language),
                ["readOnly"] = Strings(f.ReadOnly), ["entry"] = project?.Entry ?? "",
                ["rules"] = project?.Rules is { } rules ? RawEnum.Of(rules) : "standard",
                ["files"] = Strings((project?.Files.Keys.AsEnumerable() ?? []).Order(StringComparer.Ordinal)),
                ["problem"] = project?.Problem() is { } problem ? problem : JSONValue.NullValue,
            };
        }).ToList();
        return new Dictionary<string, JSONValue>
        {
            ["id"] = q.Id, ["track"] = q.Track, ["topic"] = q.Topic, ["isApp"] = q.IsApp,
            ["app"] = q.App is { } app ? new Dictionary<string, JSONValue> { ["id"] = app.Id, ["title"] = app.Title, ["summary"] = app.Summary } : JSONValue.NullValue,
            ["formats"] = Strings(q.Formats.Select(f => RawEnum.Of(f))),
            ["languages"] = Strings(q.Languages.Select(l => RawEnum.Of(l))),
            ["frameworks"] = frameworks,
            ["phases"] = q.Phases.Select(p => (JSONValue)new Dictionary<string, JSONValue>
                { ["id"] = p.Id, ["kind"] = RawEnum.Of(p.Kind), ["tests"] = Strings(p.Tests ?? []) }).ToList(),
            ["tests"] = q.Dossier.Tests.Select(t => (JSONValue)new Dictionary<string, JSONValue>
                { ["id"] = t.Id, ["stage"] = t.Stage ?? "", ["visible"] = t.Visible }).ToList(),
            ["testsMissing"] = q.TestsMissing,
            ["hiddenFiles"] = (q.HiddenFiles?.Files ?? []).ToDictionary(pair => pair.Key, pair => Strings(pair.Value.Keys.Order(StringComparer.Ordinal))),
        };
    }

    [Fact]
    public void AnAppTaskReadsWithItsFrameworks()
    {
        var q = CodebasePage.Question(PageBytes);
        Assert.Equal(JSONValue.Parse(DecodedBytes), Summary(q));
        Assert.Equal(["spring-boot", "django", "express"], q.Frameworks.Select(f => f.Id).ToList());
        Assert.Null(q.StartFor("django")?.Problem());
        Assert.Equal(["test/inject.js", "test/task.test.js"], q.ReadOnly(CodeLanguage.JavaScript).Order(StringComparer.Ordinal).ToList());
        Assert.Equal(["creates-a-note", "lists-notes-newest-first", "rejects-an-empty-title"], q.Tests(["fix"], hidden: false).Select(t => t.Id).ToList());
    }

    [Fact]
    public void TheServedHiddenFileBringsTheHiddenTests()
    {
        var page = JsonNode.Parse(PageBytes)!.AsObject();
        var tests = page["tests"]!.AsObject();
        var hidden = tests["hidden"]!.DeepClone();
        tests.Remove("hidden");
        var served = Encoding.UTF8.GetBytes(page.ToJsonString());
        var without = CodebasePage.Question(served);
        Assert.True(without.TestsMissing);
        Assert.All(without.Dossier.Tests, t => Assert.True(t.Visible));
        var with = CodebasePage.Question(served, Encoding.UTF8.GetBytes(hidden.ToJsonString()));
        Assert.False(with.TestsMissing);
        Assert.Equal(["src/test/java/com/example/notes/NotesHiddenTest.java"], with.HiddenFiles!.Files["spring-boot"].Keys.Order(StringComparer.Ordinal).ToList());
        Assert.Equal(["rejects-a-blank-title", "keeps-the-title-trimmed", "archiving-an-unknown-note-is-not-found"],
            with.Dossier.Tests.Where(t => !t.Visible).Select(t => t.Id).ToList());
    }

    [Fact]
    public void TheHeldBackPartHasTheBugsAndTheAppAsTheReference()
    {
        var held = CodebasePage.HeldBackInQuestionFile(PageBytes)!;
        Assert.Equal(["N1", "N2"], held.Bugs.Select(b => b.Id).ToList());
        Assert.Equal("fix", held.Bugs[0].Phase);
        Assert.Equal(["django", "express", "spring-boot"], held.Reference.Files.Keys.Order(StringComparer.Ordinal).ToList());
        Assert.Empty(held.Reference.Code);
    }

    [Fact]
    public void TheAppRulesTakeAnAppsShape()
    {
        var files = new Dictionary<string, string>
        {
            ["README.md"] = "# Notes\n", ["src/main/java/com/example/notes/deep/er/still/Note.java"] = "package com.example.notes;\n",
        };
        for (var i = 0; i < 120; i++) files[$"src/f{i}.json"] = "{}";
        var app = new BuildProject(CodeLanguage.Java, files, "README.md", BuildProject.RulesType.App);
        Assert.Null(app.Problem());
        Assert.NotNull(new BuildProject(CodeLanguage.Java, files, "README.md").Problem());  // the standard rules refuse it
        var many = new Dictionary<string, string>(files);
        for (var i = 0; i < 40; i++) many[$"src/g{i}.java"] = "";
        Assert.Equal("a project has at most 150 files", new BuildProject(CodeLanguage.Java, many, "README.md", BuildProject.RulesType.App).Problem());
        Assert.Null(BuildProject.PathProblem("clinic/migrations/0001_initial.py", CodeLanguage.Python, "README.md", BuildProject.RulesType.App));
        Assert.NotNull(BuildProject.PathProblem("run.sh", CodeLanguage.Python, "README.md", BuildProject.RulesType.App));
        Assert.NotNull(BuildProject.PathProblem(string.Join("/", Enumerable.Repeat("a", 12)) + "/x.js", CodeLanguage.JavaScript, "README.md", BuildProject.RulesType.App));
    }
}
