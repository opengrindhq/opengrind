using System.Runtime.CompilerServices;
using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// The editor page's messages, the version gate and the starting state (docs/mac/modules/editor.md).
public class EditorBridgeTests
{
    private static JsonElement Body(string json) => JsonDocument.Parse(json).RootElement.Clone();

    [Fact]
    public void ParsesEveryMessageThePagePosts()
    {
        Assert.Equal(new EditorMessage.Ready(), EditorMessage.Of(Body("""{"type":"ready"}""")));
        Assert.Equal(new EditorMessage.Change("x = 1", 3), EditorMessage.Of(Body("""{"type":"change","code":"x = 1","version":3}""")));
        Assert.Equal(new EditorMessage.Activity(), EditorMessage.Of(Body("""{"type":"activity"}""")));
        Assert.Equal(new EditorMessage.Cursor(2, 7), EditorMessage.Of(Body("""{"type":"cursor","line":2,"column":7}""")));
        Assert.Equal(new EditorMessage.Run("print(1)", 9), EditorMessage.Of(Body("""{"type":"run","code":"print(1)","version":9}""")));
        Assert.Equal(new EditorMessage.Error("boom", "editor.js", 4), EditorMessage.Of(Body("""{"type":"error","message":"boom","source":"editor.js","line":4}""")));
        Assert.Equal(new EditorMessage.SourceShown("README.md"), EditorMessage.Of(Body("""{"type":"source","path":"README.md"}""")));
    }

    [Fact]
    public void TheDiffNamesItsFileWhenItAsksToRevertOrCloses()
    {
        Assert.Equal(new EditorMessage.RevertRequested("pkg/a.py"), EditorMessage.Of(Body("""{"type":"revert","path":"pkg/a.py"}""")));
        Assert.Equal(new EditorMessage.DiffClosed("pkg/a.py"), EditorMessage.Of(Body("""{"type":"diffClosed","path":"pkg/a.py"}""")));
        Assert.Null(EditorMessage.Of(Body("""{"type":"revert"}""")));
        var project = new EditorConfiguration.Project(new() { ["b.py"] = "2", ["a.py"] = "1" }, "a.py", new() { ["a.py"] = "0" });
        Assert.Equal("""[{"path":"a.py","code":"0"}]""", project.PageValue["starts"]!.ToJsonString());
        Assert.Null(new EditorConfiguration.Project(new() { ["a.py"] = "1" }, "a.py").PageValue["starts"]); // no starts, no marks
    }

    [Fact]
    public void RejectsWhatIsntAWellFormedMessage()
    {
        Assert.Null(EditorMessage.Of(Body("\"ready\"")));
        Assert.Null(EditorMessage.Of(Body("""{"kind":"ready"}""")));
        // A change without a version can't be ordered.
        Assert.Null(EditorMessage.Of(Body("""{"type":"change","code":"x"}""")));
        // A run must carry its code.
        Assert.Null(EditorMessage.Of(Body("""{"type":"run","version":1}""")));
        // A source message names its file.
        Assert.Null(EditorMessage.Of(Body("""{"type":"source"}""")));
        // Unknown types are ignored, not guessed.
        Assert.Null(EditorMessage.Of(Body("""{"type":"selection"}""")));
    }

    [Fact]
    public void ACursorCarriesItsSelectionsLinesOnlyWhenBothAreThere()
    {
        Assert.Equal(new EditorMessage.Cursor(43, 5, "zones/zone.py", new EditorLines(40, 43)),
            EditorMessage.Of(Body("""{"type":"cursor","line":43,"column":5,"path":"zones/zone.py","firstLine":40,"lastLine":43}""")));
        Assert.Equal(new EditorMessage.Cursor(4, 1), EditorMessage.Of(Body("""{"type":"cursor","line":4,"column":1,"firstLine":2}""")));
    }

    [Fact]
    public void GoToDefinitionFindUsagesAndHistoryCarryTheirPlaces()
    {
        var definition = EditorMessage.Of(Body("""{"type":"definition","path":"Repo.java","line":24,"column":22,"length":18,"from":{"path":"Service.java","line":58,"column":26,"name":"findDoctorOverlaps"}}"""));
        Assert.Equal(new EditorMessage.Definition(new CodePlace("Repo.java", 24, 22), 18, new CodePlace("Service.java", 58, 26, "findDoctorOverlaps")), definition);
        // A jump says where it left from.
        Assert.Null(EditorMessage.Of(Body("""{"type":"definition","path":"Repo.java","line":24,"column":22,"length":18}""")));
        var usages = EditorMessage.Of(Body("""{"type":"usages","name":"f","hits":[{"path":"a.py","line":3,"column":4,"length":1,"text":"x = f()"},{"path":"b.py"}]}""")) as EditorMessage.Usages;
        Assert.Equal("f", usages?.Name);
        Assert.Equal([new ProjectSearch.Usage("a.py", 3, 4, 1, "x = f()")], usages?.Found);
        Assert.Null(EditorMessage.Of(Body("""{"type":"usages","name":"f"}""")));
        Assert.Equal(new EditorMessage.History(true), EditorMessage.Of(Body("""{"type":"back"}""")));
        Assert.Equal(new EditorMessage.History(false), EditorMessage.Of(Body("""{"type":"forward"}""")));
    }

    [Fact]
    public void StaleMessagesFromAReplacedDocumentAreDropped()
    {
        var gate = new EditorVersionGate();
        // The starting document is version 0.
        Assert.True(gate.Accepts(0) && gate.Accepts(5));
        gate.DocumentReplaced(12);
        // A change in flight when setCode ran describes the old text.
        Assert.False(gate.Accepts(11));
        Assert.True(gate.Accepts(12));
        Assert.True(gate.Accepts(13));
        gate.DocumentReplaced(4);
        // Versions never go down within a page load.
        Assert.Equal(12, gate.Floor);
    }

    [Fact]
    public void TheStartingStateIsInjectedAsJSONTheCodeSurvivesIntact()
    {
        const string tricky = "def f(s):\n    return `${s}` + \"\\\\\" + '</script>'\n";
        var settings = new EditorSettings { Theme = EditorTheme.Dark, FontSize = 99, VimMode = true, Autocomplete = true };
        var source = new EditorConfiguration(tricky, CodeLanguage.Java, settings).UserScriptSource;
        Assert.StartsWith("window.opengrindConfig = {", source);
        Assert.EndsWith("};", source);
        var json = source["window.opengrindConfig = ".Length..^1];
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        Assert.Equal(tricky, root.GetProperty("code").GetString());
        Assert.Equal("java", root.GetProperty("language").GetString());
        Assert.Equal("dark", root.GetProperty("theme").GetString());
        // Clamped to the editor's range.
        Assert.Equal(36, root.GetProperty("fontSize").GetInt32());
        Assert.True(root.GetProperty("vimMode").GetBoolean());
        Assert.True(root.GetProperty("autocomplete").GetBoolean());
        Assert.False(root.GetProperty("readOnly").GetBoolean());
        // Four spaces unless Settings say two; no caret asked for: the top.
        Assert.Equal(4, root.GetProperty("indentSize").GetInt32());
        Assert.False(root.TryGetProperty("caret", out _));
    }

    [Fact]
    public void TheCaretAndTheIndentGoInTheStartingState()
    {
        var settings = new EditorSettings { IndentSize = 2 };
        JsonElement Root(EditorCaret? caret)
        {
            var source = new EditorConfiguration("x", CodeLanguage.Java, settings) { Caret = caret }.UserScriptSource;
            return JsonDocument.Parse(source["window.opengrindConfig = ".Length..^1]).RootElement;
        }
        Assert.Equal(2, Root(null).GetProperty("indentSize").GetInt32());
        Assert.Equal("start", Root(new EditorCaret.Start()).GetProperty("caret").GetString());
        Assert.Equal("end", Root(new EditorCaret.End()).GetProperty("caret").GetString());
        var at = Root(new EditorCaret.At(3, 9)).GetProperty("caret");
        Assert.Equal(3, at.GetProperty("line").GetInt32());
        Assert.Equal(9, at.GetProperty("column").GetInt32());
    }

    [Fact]
    public void AutocompleteStartsOffInTheStartingState()
    {
        var source = new EditorConfiguration("", CodeLanguage.Python, new EditorSettings()).UserScriptSource;
        using var document = JsonDocument.Parse(source["window.opengrindConfig = ".Length..^1]);
        // The page gets it off unless the setting is on.
        Assert.False(document.RootElement.GetProperty("autocomplete").GetBoolean());
    }

    /// The one copy both apps load (`shared/web/editor`): the page and its script beside it.
    [Fact]
    public void TheEditorPageIsInTheResourceBundle()
    {
        var folder = Path.Combine(Repo(), "shared", "web", "editor");
        Assert.True(File.Exists(Path.Combine(folder, "index.html")));
        // editor.js sits next to index.html.
        Assert.True(File.Exists(Path.Combine(folder, "editor.js")));
    }

    private static string Repo([CallerFilePath] string file = "") => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", ".."));
}

/// The editor's language and a draft per language.
public class EditorDraftsTests
{
    private static readonly Dictionary<CodeLanguage, string> Starters = new()
    {
        [CodeLanguage.Python] = "def f():\n    pass\n", [CodeLanguage.Java] = "class Solution {\n}\n", [CodeLanguage.Cpp] = "class Solution {};\n",
        [CodeLanguage.JavaScript] = "function f() {\n}\n",
    };

    [Fact]
    public void TheStarterSwitchesAtOnceAndOwnCodeAsksFirst()
    {
        var drafts = new EditorDrafts(CodeLanguage.Python, Starters);
        Assert.Equal(new EditorDrafts.Decision.SwitchNow(CodeLanguage.Java), drafts.Request(CodeLanguage.Java, "def f():\n    pass\n"));
        Assert.Null(drafts.Pending);
        // Whitespace at the ends is no edit.
        Assert.Equal(new EditorDrafts.Decision.SwitchNow(CodeLanguage.Java), drafts.Request(CodeLanguage.Java, "  def f():\n    pass\n\n\n"));
        Assert.Equal(new EditorDrafts.Decision.Confirm(CodeLanguage.Java), drafts.Request(CodeLanguage.Java, "def f():\n    return 1\n"));
        Assert.Equal(CodeLanguage.Java, drafts.Pending);
        drafts.Cancel();
        // Cancelling changes nothing.
        Assert.True(drafts.Pending is null && drafts.Language == CodeLanguage.Python);
        Assert.Equal(new EditorDrafts.Decision.Unchanged(), drafts.Request(CodeLanguage.Python, "anything"));
    }

    [Fact]
    public void AnIndentedEmptyBodyLineIsNoEditEitherWay()
    {
        const string java = "class Solution {\n    int f() {\n        \n    }\n}\n";
        var drafts = new EditorDrafts(CodeLanguage.Java, new() { [CodeLanguage.Java] = java });
        Assert.False(drafts.IsEdited(java));
        Assert.False(drafts.IsEdited(java.Replace("{\n        \n", "{\n\n"))); // the line's spaces gone
        Assert.False(drafts.IsEdited(java.Replace("{\n        \n", "{\n            \n"))); // more of them
        Assert.True(drafts.IsEdited(java.Replace("{\n        \n", "{\n        x\n"))); // a letter typed is an edit
        Assert.True(drafts.IsEdited(java.Replace("    int f()", "  int f()"))); // indentation inside a line counts
    }

    [Fact]
    public void EachLanguageKeepsItsCaret()
    {
        var drafts = new EditorDrafts(CodeLanguage.Python, Starters);
        // A starter opens where its code goes.
        Assert.Equal(new EditorCaret.Start(), drafts.CaretFor(CodeLanguage.Python, Starters[CodeLanguage.Python]));
        var java = drafts.SwitchTo(CodeLanguage.Java, "def f():\n    return 1\n", 30, new EditorCaret.At(2, 13));
        Assert.Equal(new EditorCaret.Start(), drafts.CaretFor(CodeLanguage.Java, java));
        var python = drafts.SwitchTo(CodeLanguage.Python, "class Solution { int x; }\n", 60, new EditorCaret.At(1, 17));
        // Back where it was left.
        Assert.Equal(new EditorCaret.At(2, 13), drafts.CaretFor(CodeLanguage.Python, python));
        Assert.Equal(new EditorCaret.At(1, 17), drafts.CaretFor(CodeLanguage.Java, "class Solution { int x; }\n"));
        // Code of their own with no place kept: its end.
        Assert.Equal(new EditorCaret.End(), new EditorDrafts(CodeLanguage.Python, Starters).CaretFor(CodeLanguage.Python, "def f():\n    return 2\n"));
    }

    [Fact]
    public void AProjectFileOpensAtItsStartersPlaceOrItsEnd()
    {
        const string starter = "class A:\n    def f(self):\n        pass\n";
        // The starter's own text: where its code goes.
        Assert.Equal(new EditorCaret.Start(), EditorDrafts.ProjectCaret(starter, starter));
        // Spaces at a line's end are no edit.
        Assert.Equal(new EditorCaret.Start(), EditorDrafts.ProjectCaret(starter.Replace("pass\n", "pass  \n\n"), starter));
        // Code of their own: its end.
        Assert.Equal(new EditorCaret.End(), EditorDrafts.ProjectCaret(starter.Replace("pass", "return 1"), starter));
        // A file the starter has none of is theirs.
        Assert.Equal(new EditorCaret.End(), EditorDrafts.ProjectCaret(starter, null));
    }

    [Fact]
    public void StartersFollowTheIndentSetting()
    {
        var dossier = new ProblemDossier(
            id: "pair-gap", title: "Pair With Gap", difficulty: Difficulty.Easy, topics: [], statement: "S", examples: [], constraints: [],
            signature: new Signature.Function(new FunctionSignature("has_pair_with_gap", [], new OpenGrind.Core.ValueType.Bool())), clarifications: [],
            solutionLadder: [], wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: TimePlan.Standard45, rubric: [], neverReveal: [],
            vocabulary: [], interviewerNotes: "", provenance: "test fixture");
        var two = EditorDrafts.StartersFor(dossier, 2);
        var four = EditorDrafts.StartersFor(dossier);
        Assert.Contains("\n    public", four[CodeLanguage.Java]);
        Assert.Contains("\n  public", two[CodeLanguage.Java]);
        Assert.DoesNotContain("\n    public", two[CodeLanguage.Java]);
        Assert.Contains("\n  pass", two[CodeLanguage.Python]);
    }

    [Fact]
    public void AShownSolutionKeepsNoDraft()
    {
        var drafts = new EditorDrafts(CodeLanguage.Python, Starters);
        drafts.SwitchTo(CodeLanguage.Java, "def f():\n    return 1\n", 30);
        drafts.ShowSolution(CodeLanguage.Cpp, 60);
        // The solution moving to C++ keeps nothing of Java's screen as a draft; their Python stays.
        Assert.True(drafts.Language == CodeLanguage.Cpp && drafts.HasDraft(CodeLanguage.Python) && !drafts.HasDraft(CodeLanguage.Java));
        Assert.Equal(CodeLanguage.Cpp, drafts.Switches[^1].To);
        Assert.Equal("def f():\n    return 1\n", drafts.Code(CodeLanguage.Python));
    }

    [Fact]
    public void YourTurnGivesBackTheDraftOfTheLanguageTheSolutionMovedTo()
    {
        // Their Python was kept when the solution went up; the solution then moved to Java, where an earlier draft waits.
        var drafts = new EditorDrafts(CodeLanguage.Python, Starters);
        drafts.SwitchTo(CodeLanguage.Java, "def f():\n    return 1\n", 30);
        drafts.SwitchTo(CodeLanguage.Python, "class Solution { int x; }\n", 60);
        drafts.ShowSolution(CodeLanguage.Java, 90);
        Assert.Equal("class Solution { int x; }\n", drafts.Code(CodeLanguage.Java));
        drafts.ShowSolution(CodeLanguage.Python, 120);
        Assert.True(drafts.Language == CodeLanguage.Python && drafts.HasDraft(CodeLanguage.Java), "back in the kept language, the other draft is still theirs");
    }

    [Fact]
    public void EachLanguageKeepsItsDraftAndComesBackExactly()
    {
        var drafts = new EditorDrafts(CodeLanguage.Python, Starters);
        const string python = "def f():\n    return 1   \n# trailing\n";
        // The first visit opens the starter.
        Assert.Equal(Starters[CodeLanguage.Java], drafts.SwitchTo(CodeLanguage.Java, python, 60));
        Assert.True(drafts.HasDraft(CodeLanguage.Python) && !drafts.HasDraft(CodeLanguage.Cpp) && !drafts.HasDraft(CodeLanguage.Java));
        const string java = "class Solution { int x; }\n";
        Assert.Equal(Starters[CodeLanguage.Cpp], drafts.SwitchTo(CodeLanguage.Cpp, java, 120));
        // Restored byte for byte.
        Assert.Equal(python, drafts.SwitchTo(CodeLanguage.Python, Starters[CodeLanguage.Cpp], 180));
        Assert.Equal(java, drafts.SwitchTo(CodeLanguage.Java, python, 240));
        Assert.Equal([CodeLanguage.Java, CodeLanguage.Cpp, CodeLanguage.Python, CodeLanguage.Java], drafts.Switches.Select(s => s.To));
        Assert.Equal([60.0, 120, 180, 240], drafts.Switches.Select(s => s.At));
        // C++ was left as its starter: nothing of the candidate's to keep.
        Assert.Equivalent(new List<CodeDraft> { new(CodeLanguage.Python, python) }, drafts.OtherDrafts, strict: true);
        Assert.True(drafts.StartLanguage == CodeLanguage.Python && drafts.Language == CodeLanguage.Java);
    }
}
