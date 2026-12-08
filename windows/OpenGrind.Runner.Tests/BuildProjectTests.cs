using System.Text.Json;
using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner.Tests;

// MARK: - A small project in every language

/// A thin class that delegates to a class in another file, which uses a third file.
/// `total` belongs to the second stage, so a project without it is a candidate still on the first.
file static class Shelf
{
    public static readonly CodeLanguage[] Languages = [CodeLanguage.Python, CodeLanguage.JavaScript, CodeLanguage.Java, CodeLanguage.Cpp];

    /// A JSON list, as Swift writes one as a literal.
    public static JSONValue L(params JSONValue[] items) => new List<JSONValue>(items);

    public static readonly JSONValue Nil = JSONValue.NullValue;

    public static readonly List<BuildStage> Stages =
    [
        new("basics", "Basics", "Add and count."),
        new("totals", "Totals", "Add up the stock."),
        new("extras", "Extras", "A twist."),
    ];

    public static readonly TestCase BasicsTest = new(
        "basics-count", [L("Store", "add", "add", "count"), L(L(5), L("a", 7), L("b", 2), L())],
        L(Nil, Nil, Nil, 2), visible: true, stage: "basics");
    public static readonly TestCase TotalsTest = new(
        "totals-capped", [L("Store", "add", "add", "total"), L(L(5), L("a", 7), L("b", 2), L())],
        L(Nil, Nil, Nil, 7), stage: "totals");
    public static readonly TestCase ExtrasTest = new("extras-empty", [L("Store", "extra"), L(L(5), L())], L(Nil, 0), stage: "extras");

    public static ProblemDossier Dossier()
    {
        var @int = ValueType.Parse("int");
        var @void = ValueType.Parse("void");
        var @string = ValueType.Parse("string");
        var dossier = Fixtures.MakeDossier("shelf", new Signature.Design(new DesignSignature(
            "Store", [new Param("limit", @int)],
            [
                new("add", [new Param("name", @string), new Param("qty", @int)], @void),
                new("count", [], @int),
                new("total", [], @int),
                new("extra", [], @int),
            ])));
        dossier.Tests = [BasicsTest, TotalsTest, ExtrasTest];
        dossier.Examples = [new Example("a", "b", stage: "basics"), new Example("c", "d", stage: "totals")];
        dossier.Build = new BuildBlueprint(
            formats: [BuildFormat.Implementation], scenario: new BuildScenario("", ""), requirements: [], stages: Stages,
            twists: [new BuildTwist("extras", "", [], stage: "extras")],
            design: new BuildDesign(""),
            methodStages: new() { ["add"] = "basics", ["count"] = "basics", ["total"] = "totals", ["extra"] = "extras" });
        return dossier;
    }

    public static BuildProject Project(CodeLanguage language, bool withTotal = true, Dictionary<string, string>? replacing = null)
    {
        Dictionary<string, string> files;
        string entry;
        switch (language)
        {
            case CodeLanguage.Python:
                entry = "solution.py";
                files = new()
                {
                    [entry] = $$"""
                        from models.shelf import Shelf

                        class Store:
                            def __init__(self, limit):
                                self.shelf = Shelf(limit)
                            def add(self, name, qty):
                                self.shelf.add(name, qty)
                            def count(self):
                                return self.shelf.count()
                        {{(withTotal ? "    def total(self):\n        return self.shelf.total()" : "")}}
                        """,
                    ["models/shelf.py"] = """
                        from . import rules
                        from .rules import capped

                        class Shelf:
                            def __init__(self, limit):
                                self.limit, self.items = limit, {}
                            def add(self, name, qty):
                                self.items[name] = capped(qty, self.limit)
                            def count(self):
                                return len(self.items)
                            def total(self):
                                return sum(self.items.values())
                        """,
                    ["models/rules.py"] = """
                        def capped(qty, limit):
                            return min(qty, limit)
                        """,
                };
                break;
            case CodeLanguage.JavaScript:
                entry = "solution.js";
                files = new()
                {
                    [entry] = $$"""
                        const { Shelf } = require('./models/shelf');

                        class Store {
                            constructor(limit) { this.shelf = new Shelf(limit); }
                            add(name, qty) { this.shelf.add(name, qty); }
                            count() { return this.shelf.count(); }
                            {{(withTotal ? "total() { return this.shelf.total(); }" : "")}}
                        }
                        """,
                    ["models/shelf.js"] = """
                        const { capped } = require('./rules');

                        class Shelf {
                            constructor(limit) { this.limit = limit; this.items = new Map(); }
                            add(name, qty) { this.items.set(name, capped(qty, this.limit)); }
                            count() { return this.items.size; }
                            total() { let sum = 0; for (const qty of this.items.values()) sum += qty; return sum; }
                        }
                        module.exports = { Shelf };
                        """,
                    ["models/rules.js"] = """
                        function capped(qty, limit) {
                            return Math.min(qty, limit);
                        }
                        module.exports = { capped };
                        """,
                };
                break;
            case CodeLanguage.Java:
                entry = "Store.java";
                files = new()
                {
                    [entry] = $$"""
                        class Store {
                            private final Shelf shelf;
                            public Store(int limit) { shelf = new Shelf(limit); }
                            public void add(String name, int qty) { shelf.add(name, qty); }
                            public int count() { return shelf.count(); }
                            {{(withTotal ? "public int total() { return shelf.total(); }" : "")}}
                        }
                        """,
                    ["Shelf.java"] = """
                        class Shelf {
                            private final int limit;
                            private final Map<String, Integer> items = new HashMap<>();
                            Shelf(int limit) { this.limit = limit; }
                            void add(String name, int qty) { items.put(name, Rules.capped(qty, limit)); }
                            int count() { return items.size(); }
                            int total() { int sum = 0; for (int qty : items.values()) sum += qty; return sum; }
                        }
                        """,
                    ["Rules.java"] = """
                        class Rules {
                            static int capped(int qty, int limit) {
                                return Math.min(qty, limit);
                            }
                        }
                        """,
                };
                break;
            case CodeLanguage.Cpp:
                entry = "solution.cpp";
                files = new()
                {
                    [entry] = $$"""
                        #include "models/shelf.hpp"

                        class Store {
                            Shelf shelf;
                        public:
                            Store(int limit) : shelf(limit) {}
                            void add(string name, int qty) { shelf.add(name, qty); }
                            int count() { return shelf.count(); }
                            {{(withTotal ? "int total() { return shelf.total(); }" : "")}}
                        };
                        """,
                    ["models/shelf.hpp"] = """
                        #pragma once

                        class Shelf {
                            int limit;
                            map<string, int> items;
                        public:
                            Shelf(int limit);
                            void add(const string& name, int qty);
                            int count() const;
                            int total() const;
                        };
                        """,
                    ["models/shelf.cpp"] = """
                        #include "models/shelf.hpp"
                        #include "rules.hpp"

                        Shelf::Shelf(int limit) : limit(limit) {}
                        void Shelf::add(const string& name, int qty) { items[name] = capped(qty, limit); }
                        int Shelf::count() const { return (int)items.size(); }
                        int Shelf::total() const { int sum = 0; for (auto& item : items) sum += item.second; return sum; }
                        """,
                    ["models/rules.hpp"] = """
                        #pragma once
                        int capped(int qty, int limit);
                        """,
                    ["models/rules.cpp"] = """
                        #include "models/rules.hpp"

                        int capped(int qty, int limit) {
                            return min(qty, limit);
                        }
                        """,
                };
                break;
            default:
                throw new InvalidOperationException("SQL is not a project");
        }
        // The text is read with the line endings this file happens to have.
        foreach (var path in files.Keys.ToList()) files[path] = files[path].ReplaceLineEndings("\n");
        foreach (var (path, text) in replacing ?? []) files[path] = text;
        return new BuildProject(language, files, entry);
    }

    /// The narrowed dossier and project of a candidate who has reached only the first stage.
    public static (ProblemDossier, BuildProject) FirstStage(CodeLanguage language) =>
        (Dossier().ForBuildStage("basics"), Project(language, withTotal: false));

    /// The file holding the deepest helper, and the line inside `capped`.
    public static string RulesFile(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "models/rules.py",
        CodeLanguage.JavaScript => "models/rules.js",
        CodeLanguage.Java => "Rules.java",
        _ => "models/rules.cpp",
    };
}

// MARK: - Running a project

/// A project of several files.
public class BuildProjectRunTests
{
    public static TheoryData<CodeLanguage> Languages => new(Shelf.Languages);

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task ThinClassDelegatesAcrossFiles(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var result = await Fixtures.SharedRunner.Run(Shelf.Project(language), dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.Equal(2, result.Cases.Count);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task AMethodNotYetReachedIsNotAsked(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var (dossier, project) = Shelf.FirstStage(language);
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.Equal(new[] { "basics-count" }, result.Cases.Select(c => c.TestID));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task OneStagesTestsCanRunAlone(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var only = dossier.Tests.Where(t => t.Stage == "totals").ToList();
        var result = await Fixtures.SharedRunner.Run(Shelf.Project(language), dossier, only);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.Equal(new[] { "totals-capped" }, result.Cases.Select(c => c.TestID));
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task ABadProjectIsRefusedBeforeAnythingRuns(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var project = Shelf.Project(language);
        var reserved = language switch
        {
            CodeLanguage.Python => "harness.py",
            CodeLanguage.JavaScript => "harness.js",
            CodeLanguage.Java => "OpenGrindHarness.java",
            _ => "main.cpp",
        };
        project.Files[reserved] = "";
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.Equal(RunResult.StatusType.CompileError, result.Status);
        Assert.True(result.Message?.Contains("used by the runner", StringComparison.Ordinal) == true, result.DebugText);
        Assert.True(result.Cases.Count == dossier.Tests.Count && result.Cases.All(c => c.Status == CaseResult.OutcomeType.NotRun));
        // A rule of the app's, not the language's.
        Assert.Equal(RunResult.Rejection.Project, result.Rejected);
    }

    [Fact]
    public async Task AHeaderNamedLikeASystemOneDoesNotReplaceIt()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var project = Shelf.Project(CodeLanguage.Cpp, replacing: new() { ["models/cmath.h"] = "#error this header must not be picked up", ["math.h"] = "#error nor this one" });
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Fact]
    public async Task JavaOwnListNodeReplacesTheHarnesssInAnyFile()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Java);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var project = Shelf.Project(CodeLanguage.Java, replacing: new() { ["ListNode.java"] = "class ListNode { int val; ListNode next; ListNode() {} ListNode(int val) { this.val = val; } }" });
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Fact]
    public async Task JavaPackageLineIsReportedBeforeCompiling()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Java);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var project = Shelf.Project(CodeLanguage.Java, replacing: new() { ["Rules.java"] = "// a comment\npackage garage;\nclass Rules { static int capped(int a, int b) { return a; } }" });
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.Equal(RunResult.StatusType.CompileError, result.Status);
        Assert.True(result.Message == "Rules.java: Java files must not declare a package", result.DebugText);
    }

    [Fact]
    public async Task PythonDataclassWithPostponedAnnotationsLoads()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var (dossier, _) = Shelf.FirstStage(CodeLanguage.Python);
        var code = """
            from __future__ import annotations
            from dataclasses import dataclass

            @dataclass
            class Item:
                name: str
                qty: int

            class Store:
                def __init__(self, limit):
                    self.items = []
                def add(self, name, qty):
                    self.items.append(Item(name, qty))
                def count(self):
                    return len(self.items)
            """.ReplaceLineEndings("\n");
        var project = new BuildProject(CodeLanguage.Python, new() { ["solution.py"] = code }, "solution.py");
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Fact]
    public async Task PythonImportingTheEntryDoesNotRunItAgain()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var (dossier, _) = Shelf.FirstStage(CodeLanguage.Python);
        var project = new BuildProject(CodeLanguage.Python, new()
        {
            ["solution.py"] = """
                import helper

                LOADS = []
                LOADS.append(1)

                class Store:
                    def __init__(self, limit):
                        pass
                    def add(self, name, qty):
                        pass
                    def count(self):
                        return helper.times_loaded() + 1
                """.ReplaceLineEndings("\n"),
            ["helper.py"] = """
                def times_loaded():
                    import solution
                    return len(solution.LOADS)
                """.ReplaceLineEndings("\n"),
        }, "solution.py");
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Fact]
    public async Task JavaScriptEntryMayKeepItsModuleExportsHabit()
    {
        await Fixtures.RequireInstalled(CodeLanguage.JavaScript);
        var (dossier, project) = Shelf.FirstStage(CodeLanguage.JavaScript);
        project.Files["solution.js"] += "\nmodule.exports = { Store };\n";
        dossier.Tests = dossier.Tests.Where(t => t.Stage == "basics").ToList();
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Fact]
    public async Task ThePrecompiledRuntimeStillLoadsWithAProject()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var cache = Path.Combine(Path.GetTempPath(), $"opengrind-test-project-cache-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        try
        {
            var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(
                perTestTimeout: TimeSpan.FromSeconds(5), totalTimeout: TimeSpan.FromSeconds(30), cacheDirectory: cache));
            Assert.True(await runner.WarmUp(CodeLanguage.Cpp));
            List<string> CachedFiles() =>
                Directory.Exists(cache)
                    ? Directory.EnumerateFiles(cache, "*", SearchOption.AllDirectories)
                        .Select(f => Path.GetRelativePath(cache, f)).Where(f => f.EndsWith(".pch", StringComparison.Ordinal)).ToList()
                    : [];
            var before = CachedFiles();
            Assert.NotEmpty(before);
            var dossier = Shelf.Dossier().ForBuildStage("totals");
            var result = await runner.Run(Shelf.Project(CodeLanguage.Cpp), dossier, dossier.Tests);
            Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
            // A compile the cache was blamed for deletes the entry, so a surviving file means -iquote didn't upset the PCH.
            Assert.Equal(before, CachedFiles());
        }
        finally
        {
            try { Directory.Delete(cache, recursive: true); } catch { }
        }
    }
}

// MARK: - Errors name the right file

/// Errors in a project name the file.
public class BuildProjectErrorTests
{
    public static TheoryData<CodeLanguage> Languages => new(Shelf.Languages);

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task CompileErrorInAnotherFile(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var file = Shelf.RulesFile(language);
        var (broken, line) = language switch
        {
            CodeLanguage.Python => ("def capped(qty, limit):\n    return min(qty,, limit)\n", 2),
            CodeLanguage.JavaScript => ("function capped(qty, limit) {\n    return Math.min(qty,, limit);\n}\nmodule.exports = { capped };\n", 2),
            CodeLanguage.Java => ("class Rules {\n    static int capped(int qty, int limit) {\n        return missingThing;\n    }\n}\n", 3),
            _ => ("#include \"models/rules.hpp\"\n\nint capped(int qty, int limit) {\n    return missingThing;\n}\n", 4),
        };
        var result = await Fixtures.SharedRunner.Run(Shelf.Project(language, replacing: new() { [file] = broken }), dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.CompileError, result.DebugText);
        Assert.True(result.Message?.StartsWith($"{file} line {line}:", StringComparison.Ordinal) == true, result.DebugText);
    }

    [Fact]
    public async Task ClangErrorInAHeaderNamesTheHeader()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var project = Shelf.Project(CodeLanguage.Cpp, replacing: new() { ["models/rules.hpp"] = "#pragma once\nint capped(int qty, int limit)\nint broken;\n" });
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.CompileError, result.DebugText);
        Assert.True(result.Message?.StartsWith("models/rules.hpp line 2:", StringComparison.Ordinal) == true, result.DebugText);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task AFailureInAnotherFileNamesItAndItsLine(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var file = Shelf.RulesFile(language);
        var (failing, line) = language switch
        {
            CodeLanguage.Python => ("def capped(qty, limit):\n\n    raise ValueError('no')\n", 3),
            CodeLanguage.JavaScript => ("function capped(qty, limit) {\n\n    throw new Error('no');\n}\nmodule.exports = { capped };\n", 3),
            CodeLanguage.Java => ("class Rules {\n    static int capped(int qty, int limit) {\n\n        throw new IllegalStateException(\"no\");\n    }\n}\n", 4),
            _ => ("#include \"models/rules.hpp\"\n\nint capped(int qty, int limit) {\n\n    return INT_MAX + qty;\n}\n", 5),
        };
        var result = await Fixtures.SharedRunner.Run(Shelf.Project(language, replacing: new() { [file] = failing }), dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        var error = result.Cases.FirstOrDefault()?.Error ?? "";
        Assert.True(error.Contains($"({file} line {line})", StringComparison.Ordinal), result.DebugText);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task AFailureInTheEntryKeepsThePlainLine(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var (dossier, baseProject) = Shelf.FirstStage(language);
        var throwing = language switch
        {
            CodeLanguage.Python => "class Store:\n    def __init__(self, limit):\n        pass\n    def add(self, name, qty):\n        raise ValueError('no')\n    def count(self):\n        return 0\n",
            CodeLanguage.JavaScript => "class Store {\n    constructor(limit) {}\n    add(name, qty) {\n\n        throw new Error('no');\n    }\n    count() { return 0; }\n}\n",
            CodeLanguage.Java => "class Store {\n    public Store(int limit) {}\n    public void add(String name, int qty) {\n\n        throw new IllegalStateException(\"no\");\n    }\n    public int count() { return 0; }\n}\n",
            _ => "class Store {\npublic:\n    Store(int limit) {}\n    void add(string name, int qty) {\n        int big = INT_MAX;\n        big += qty;\n    }\n    int count() { return 0; }\n};\n",
        };
        var expected = language switch
        {
            CodeLanguage.Python => "(line 5)",
            CodeLanguage.Cpp => "(line 6)",
            _ => "(line 5)",
        };
        var project = baseProject;
        project.Files[project.Entry] = throwing;
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        Assert.True(result.Cases.FirstOrDefault()?.Error?.Contains(expected, StringComparison.Ordinal) == true, result.DebugText);
    }

    [Fact]
    public async Task RunawayRecursionInAnotherFileIsReportedInTime()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var project = Shelf.Project(CodeLanguage.Python, replacing: new() { ["models/rules.py"] = "def capped(qty, limit):\n    return capped(qty + 1, limit)\n" });
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        Assert.True(result.Cases.FirstOrDefault()?.Error?.Contains("RecursionError", StringComparison.Ordinal) == true, result.DebugText);
        Assert.True(result.Cases.FirstOrDefault()?.Error?.Contains("(models/rules.py line 2)", StringComparison.Ordinal) == true, result.DebugText);
    }

    [Fact]
    public async Task PythonFileThatFailsToImportIsNamedNotTheImportLine()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        var project = Shelf.Project(CodeLanguage.Python, replacing: new() { ["models/rules.py"] = "\n\nraise ValueError('at import')\n" });
        var result = await Fixtures.SharedRunner.Run(project, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        Assert.True(result.Message?.Contains("(models/rules.py line 3)", StringComparison.Ordinal) == true, result.DebugText);
    }

    [Fact]
    public void DiagnosticsNameProjectFiles()
    {
        HashSet<string> files = ["solution.cpp", "models/spot.cpp", "models/spot.hpp", "shared.hpp"];
        var clang = """
            models/spot.cpp:3:9: error: use of undeclared identifier 'x'
            ./models/spot.hpp:7:1: error: unknown type name 'Foo'
            models/../shared.hpp:2:1: error: expected ';'
            """.ReplaceLineEndings("\n");
        Assert.Equal("""
            models/spot.cpp line 3: error: use of undeclared identifier 'x'
            models/spot.hpp line 7: error: unknown type name 'Foo'
            shared.hpp line 2: error: expected ';'
            """.ReplaceLineEndings("\n"), CompileDiagnostics.Clang(clang, sourceFile: "solution.cpp", projectFiles: files));
        var javac = "Spot.java:4: error: cannot find symbol\n        size++;\n        ^\n  symbol:   variable size\n1 error\n";
        Assert.StartsWith("Spot.java line 4: error: cannot find symbol",
            CompileDiagnostics.Javac(javac, sourceFile: "Lot.java", projectFiles: ["Lot.java", "Spot.java"]));
        var (message, _) = CrashDiagnostics.Explain(
            new ChildProcess.Exit.Signaled(Signals.SIGABRT), CodeLanguage.Cpp, captured: "", stderr: "",
            sourceFile: "solution.cpp", sanitizerLog: "./models/spot.cpp:12:9: runtime error: signed integer overflow", projectFiles: files);
        Assert.Equal("Runtime error: signed integer overflow (models/spot.cpp line 12)", message);
    }
}

// MARK: - One file behaves as it always has

/// A run of one file is unchanged.
public class SingleFileUnchangedTests
{
    public static TheoryData<CodeLanguage> Languages => new(Shelf.Languages);

    /// spec.json as written before projects existed, and the run directory it left, per language. The Mac's file names: the
    /// compiled program is `Executables.Name("solution")` here.
    private static readonly Dictionary<string, (string Spec, string[] Files)> stored = new()
    {
        ["python-fn"] = ("""{"outputLimit":8192,"sourceFile":"solution.py","signature":{"kind":"function","function":{"name":"two_sum","params":[{"type":"list<int>","name":"nums"},{"type":"int","name":"target"}],"returns":"list<int>"}},"entry":"two_sum","tests":[[[2,7,11,15],9],[[3,2,4],6],[[3,3],6]],"methodNames":{}}""",
                         ["harness.py", "results.jsonl", "solution.py", "spec.json", "stderr-1.log", "stdout-1.log"]),
        ["python-class"] = ("""{"signature":{"design":{"constructor":[{"name":"start","type":"int"}],"className":"Counter","methods":[{"returns":"int","name":"add_one","params":[{"name":"by","type":"int"}]}]},"kind":"design"},"entry":"Counter","methodNames":{"add_one":"add_one"},"outputLimit":8192,"tests":[[["Counter","add_one"],[[1],[2]]]],"sourceFile":"solution.py"}""",
                            ["harness.py", "results.jsonl", "solution.py", "spec.json", "stderr-1.log", "stdout-1.log"]),
        ["javascript-fn"] = ("""{"sourceFile":"solution.js","entry":"twoSum","signature":{"kind":"function","function":{"params":[{"name":"nums","type":"list<int>"},{"name":"target","type":"int"}],"returns":"list<int>","name":"two_sum"}},"tests":[[[2,7,11,15],9],[[3,2,4],6],[[3,3],6]],"outputLimit":8192,"methodNames":{}}""",
                             ["harness.js", "results.jsonl", "solution.js", "spec.json", "stderr-1.log", "stdout-1.log"]),
        ["javascript-class"] = ("""{"sourceFile":"solution.js","entry":"Counter","signature":{"design":{"constructor":[{"name":"start","type":"int"}],"className":"Counter","methods":[{"returns":"int","name":"add_one","params":[{"name":"by","type":"int"}]}]},"kind":"design"},"tests":[[["Counter","add_one"],[[1],[2]]]],"outputLimit":8192,"methodNames":{"add_one":"addOne"}}""",
                                ["harness.js", "results.jsonl", "solution.js", "spec.json", "stderr-1.log", "stdout-1.log"]),
        ["java-fn"] = ("""{"sourceFile":"Solution.java","entry":"twoSum","signature":{"kind":"function","function":{"params":[{"name":"nums","type":"list<int>"},{"name":"target","type":"int"}],"returns":"list<int>","name":"two_sum"}},"tests":[[[2,7,11,15],9],[[3,2,4],6],[[3,3],6]],"outputLimit":8192,"methodNames":{}}""",
                       ["ListNode.java", "OpenGrindHarness.java", "Solution.java", "TreeNode.java", "classes", "compile.log", "results.jsonl", "spec.json", "stderr-1.log", "stdout-1.log"]),
        ["java-class"] = ("""{"outputLimit":8192,"methodNames":{"add_one":"addOne"},"entry":"Counter","tests":[[["Counter","add_one"],[[1],[2]]]],"sourceFile":"Counter.java","signature":{"design":{"className":"Counter","methods":[{"returns":"int","name":"add_one","params":[{"name":"by","type":"int"}]}],"constructor":[{"name":"start","type":"int"}]},"kind":"design"}}""",
                          ["Counter.java", "ListNode.java", "OpenGrindHarness.java", "TreeNode.java", "classes", "compile.log", "results.jsonl", "spec.json", "stderr-1.log", "stdout-1.log"]),
        ["cpp-fn"] = ("""{"outputLimit":8192,"methodNames":{},"entry":"twoSum","tests":[[[2,7,11,15],9],[[3,2,4],6],[[3,3],6]],"sourceFile":"solution.cpp","signature":{"kind":"function","function":{"name":"two_sum","params":[{"name":"nums","type":"list<int>"},{"name":"target","type":"int"}],"returns":"list<int>"}}}""",
                      ["case_out.txt", "compile.log", "main.cpp", "results.jsonl", Executables.Name("solution"), "solution.cpp", "spec.json", "stderr-1.log", "stdout-1.log"]),
        ["cpp-class"] = ("""{"outputLimit":8192,"methodNames":{"add_one":"addOne"},"entry":"Counter","tests":[[["Counter","add_one"],[[1],[2]]]],"sourceFile":"solution.cpp","signature":{"design":{"className":"Counter","methods":[{"returns":"int","name":"add_one","params":[{"name":"by","type":"int"}]}],"constructor":[{"name":"start","type":"int"}]},"kind":"design"}}""",
                         ["compile.log", "main.cpp", "solution.cpp", "spec.json"]),
    };

    /// The same JSON with its keys in one order, so two writers' spellings compare equal.
    private static string Canonical(string text) => JSONValue.Parse(text).CompactText;

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task TheSpecAndRunDirectoryMatchTheStoredCopy(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var counter = Fixtures.MakeDossier("d", new Signature.Design(new DesignSignature(
            "Counter", [new Param("start", ValueType.Parse("int"))],
            [new("add_one", [new Param("by", ValueType.Parse("int"))], ValueType.Parse("int"))])));
        List<TestCase> counterTests = [new("d1", [Shelf.L("Counter", "add_one"), Shelf.L(Shelf.L(1), Shelf.L(2))], Shelf.L(Shelf.Nil, 3))];
        foreach (var (name, dossier, tests) in new[] { ("fn", Fixtures.TwoSum, Fixtures.TwoSumTests), ("class", counter, counterTests) })
        {
            var directory = Path.Combine(Path.GetTempPath(), $"opengrind-test-single-{Guid.NewGuid().ToString().ToUpperInvariant()}");
            Directory.CreateDirectory(directory);
            try
            {
                var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(
                    perTestTimeout: TimeSpan.FromSeconds(5), totalTimeout: TimeSpan.FromSeconds(30), workDirectory: directory, keepWorkDirectories: true));
                _ = await runner.Run(TwoSumCode.Correct(language), language, dossier, tests);
                var runs = Directory.GetDirectories(directory);
                Assert.NotEmpty(runs);
                var run = runs[0];
                var spec = File.ReadAllText(Path.Combine(run, "spec.json"));
                var (storedSpec, storedFiles) = stored[$"{language.Id}-{name}"];
                Assert.Equal(Canonical(storedSpec), Canonical(spec));
                Assert.DoesNotContain("\"files\"", spec);
                Assert.Equal(storedFiles.Order(StringComparer.Ordinal),
                    Directory.GetFileSystemEntries(run).Select(p => Path.GetFileName(p)).Order(StringComparer.Ordinal));
            }
            finally
            {
                try { Directory.Delete(directory, recursive: true); } catch { }
            }
        }
    }

    [Fact]
    public void OneFileCompilesWithTheSameCommand()
    {
        var toolchain = new Toolchain(CodeLanguage.Cpp, "test", "clang++");
        var one = new CppAdapter(toolchain, new BuildProject(CodeLanguage.Cpp, new() { ["solution.cpp"] = "" }, "solution.cpp"), CachedRuntime: null);
        var workspace = new Workspace("/nonexistent");
        // The linker's flags are Windows' own: none anywhere else.
        var link = Executables.LinkFlags(Launcher.AvailableStackKB());
        Assert.Equal(
            [.. CppAdapter.Flags(null), "-include", "opengrind_runtime.hpp", "-o", Executables.Name("solution"), "main.cpp", "opengrind_runtime.cpp", .. link],
            one.CompileCommand(workspace)?.Arguments);
        var two = new CppAdapter(toolchain, new BuildProject(CodeLanguage.Cpp,
            new() { ["solution.cpp"] = "", ["b.cpp"] = "", ["a/c.cpp"] = "", ["a/d.hpp"] = "" }, "solution.cpp"), CachedRuntime: null);
        Assert.Equal(
            [.. CppAdapter.Flags(null), "-iquote", ".", "-include", "opengrind_runtime.hpp", "-o", Executables.Name("solution"), "main.cpp", "a/c.cpp", "b.cpp", "opengrind_runtime.cpp", .. link],
            two.CompileCommand(workspace)?.Arguments);
    }

    [Fact]
    public async Task OneFileIsNotHeldToTheProjectRules()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        // Over a project's per-file limit, and fine on this path.
        var padding = "# " + new string('x', BuildProject.MaxFileBytes) + "\n";
        var result = await Fixtures.SharedRunner.Run(padding + TwoSumCode.Correct(CodeLanguage.Python), CodeLanguage.Python, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }
}

// MARK: - The path rules

/// Project path rules.
public class BuildProjectRuleTests
{
    public static TheoryData<CodeLanguage> Languages => new(Shelf.Languages);

    private static string? Problem(CodeLanguage language, Dictionary<string, string> extra, string? entry = null)
    {
        var project = Shelf.Project(language);
        if (entry is not null) project.Entry = entry;
        foreach (var (path, text) in extra) project.Files[path] = text;
        return project.Problem();
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void AGoodProjectHasNoProblem(CodeLanguage language)
    {
        Assert.Null(Shelf.Project(language).Problem());
    }

    [Fact]
    public void BadPaths()
    {
        (string Path, string Expected)[] bad =
        [
            ("/etc/passwd.py", "can't start with /"),
            ("../up.py", ". or .."),
            ("a/../../up.py", ". or .."),
            ("./here.py", ". or .."),
            ("a//b.py", "a name is"),
            ("a/", "a name is"),
            ("a\\b.py", "a name is"),
            ("a\0b.py", "a name is"),
            ("a\nb.py", "a name is"),
            (".hidden.py", "a name is"),
            ("with space.py", "a name is"),
            ("é.py", "a name is"),
            (new string('a', 65) + ".py", "a name is"),
            ("a/b/c/d/e.py", "levels of folders"),
            ("notes.txt", "not a Python 3 file"),
            ("my-module.py", "importable"),
            ("two.dots.py", "importable"),
            ("9lives.py", "importable"),
            ("my-pkg/a.py", "importable"),
            ("harness.py", "used by the runner"),
            ("Harness.py", "used by the runner"),
            ("sub/solution.py", "only the entry file"),
            ("json.py", "standard library"),
            ("Json.py", "standard library"),
            ("collections/mine.py", "standard library"),
        ];
        foreach (var (path, expected) in bad)
        {
            var found = Problem(CodeLanguage.Python, new() { [path] = "" });
            Assert.True(found?.Contains(expected, StringComparison.Ordinal) == true,
                $"{JsonSerializer.Serialize(path, CoreJson.Default.String)} gave {found ?? "nil"}");
        }
    }

    [Fact]
    public void ReservedNames()
    {
        (CodeLanguage Language, string Path)[] cases =
        [
            (CodeLanguage.JavaScript, "harness.js"), (CodeLanguage.JavaScript, "stdout-1.js"), (CodeLanguage.JavaScript, "stderr-x.js"),
            (CodeLanguage.JavaScript, "ubsan.1.js"), (CodeLanguage.JavaScript, "classes/a.js"), (CodeLanguage.Cpp, "main.cpp"),
            (CodeLanguage.Cpp, "opengrind_runtime.cpp"), (CodeLanguage.Cpp, "opengrind_runtime.hpp"),
            (CodeLanguage.Cpp, "opengrind_hardening.hpp"), (CodeLanguage.Cpp, "opengrind_kinds.hpp"),
            (CodeLanguage.Java, "OpenGrindHarness.java"), (CodeLanguage.Java, "opengrindharness.java"),
        ];
        foreach (var (language, path) in cases)
        {
            var found = Problem(language, new() { [path] = "" });
            Assert.True(found?.Contains("used by the runner", StringComparison.Ordinal) == true, $"{path} gave {found ?? "nil"}");
        }
    }

    [Fact]
    public void WholeProjectRules()
    {
        Assert.Equal("two files differ only in capital letters", Problem(CodeLanguage.Python, new() { ["Other.py"] = "", ["other.py"] = "" }));
        Assert.True(Problem(CodeLanguage.Cpp, new() { ["a.h"] = "", ["a.h/b.h"] = "" })?.Contains("cannot also be a folder", StringComparison.Ordinal) == true);
        Assert.True(Problem(CodeLanguage.Java, new() { ["sub/Thing.java"] = "" })?.Contains("directly in the folder", StringComparison.Ordinal) == true);
        Assert.True(Problem(CodeLanguage.Python, new() { ["big.py"] = new string('x', BuildProject.MaxFileBytes + 1) })?.Contains("larger than 256 KB", StringComparison.Ordinal) == true);
        Assert.True(Problem(CodeLanguage.Python, new() { ["nul.py"] = "a\0b" })?.Contains("NUL", StringComparison.Ordinal) == true);
        Assert.True(Problem(CodeLanguage.Python, [], entry: "missing.py")?.Contains("entry file", StringComparison.Ordinal) == true);

        var many = new Dictionary<string, string>();
        for (var i = 0; i < BuildProject.MaxFiles; i++) many[$"f{i}.py"] = "";
        Assert.Equal("a project has at most 20 files", Problem(CodeLanguage.Python, many));

        var large = new Dictionary<string, string>();
        for (var i = 0; i < 5; i++) large[$"f{i}.py"] = new string('x', BuildProject.MaxFileBytes);
        Assert.Equal("a project is at most 1 MB", Problem(CodeLanguage.Python, large));

        var units = new Dictionary<string, string>();
        for (var i = 0; i < BuildProject.MaxCppFiles; i++) units[$"u{i}.cpp"] = "";
        Assert.Equal("a project has at most 8 .cpp files", Problem(CodeLanguage.Cpp, units));
    }

    [Fact]
    public void JavaContentRules()
    {
        Assert.Equal("A.java: Java files must not declare a package", Problem(CodeLanguage.Java, new() { ["A.java"] = "package p;\nclass A {}" }));
        Assert.Null(Problem(CodeLanguage.Java, new() { ["A.java"] = "/* package p; */\nclass A { String s = \"package q;\"; }" }));
        Assert.True(Problem(CodeLanguage.Java, new() { ["A.java"] = "class OpenGrindHarness {}" })?.Contains("used by the runner", StringComparison.Ordinal) == true);
        Assert.Null(Problem(CodeLanguage.Java, new() { ["ListNode.java"] = "class ListNode {}" }));
    }

    [Fact]
    public void NewFiles()
    {
        var project = Shelf.Project(CodeLanguage.Python);
        Assert.Null(BuildProject.Problem("extra.py", project));
        Assert.Equal("models/rules.py already exists", BuildProject.Problem("models/rules.py", project));
        Assert.True(BuildProject.Problem("../x.py", project)?.Contains(". or ..", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void EntryFileNames()
    {
        var design = new Signature.Design(new DesignSignature("ParkingLot", [], []));
        Assert.Equal("solution.py", BuildProject.EntryFile(CodeLanguage.Python, design));
        Assert.Equal("solution.js", BuildProject.EntryFile(CodeLanguage.JavaScript, design));
        Assert.Equal("solution.cpp", BuildProject.EntryFile(CodeLanguage.Cpp, design));
        Assert.Equal("ParkingLot.java", BuildProject.EntryFile(CodeLanguage.Java, design));
        Assert.Equal("Solution.java", BuildProject.EntryFile(CodeLanguage.Java, Fixtures.TwoSum.Signature));
    }

    [Fact]
    public void TheWorkspaceRefusesToLeaveItself()
    {
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-test-ws-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        try
        {
            var workspace = Workspace.Create(root);
            var outside = Path.Combine(root, "outside");
            Directory.CreateDirectory(outside);
            foreach (var name in new[] { "../escaped.py", "/tmp/escaped.py", "a/../../escaped.py", "", "a//b.py", "./a.py" })
                Assert.ThrowsAny<Workspace.Failure>(() => workspace.Write(name, "x"));
            workspace.Write("deep/er/file.py", "x");
            Assert.Equal("x", workspace.Read("deep/er/file.py"));
            // Writing the same project twice must work: the C++ cache fallback does.
            workspace.Write("deep/er/file.py", "y");
            Assert.Equal("y", workspace.Read("deep/er/file.py"));

            // A link needs a privilege Windows gives only to developers and administrators: without it the rest still holds.
            var linked = false;
            try
            {
                Directory.CreateSymbolicLink(workspace.File("link"), outside);
                linked = true;
            }
            catch (Exception error) when (error is UnauthorizedAccessException or IOException or PlatformNotSupportedException) { }
            if (linked)
            {
                Assert.ThrowsAny<Workspace.Failure>(() => workspace.Write("link/escaped.py", "x"));
                Assert.False(File.Exists(Path.Combine(outside, "escaped.py")));
            }

            var project = new BuildProject(CodeLanguage.Python, new() { ["solution.py"] = "" }, "solution.py");
            Assert.ThrowsAny<Workspace.Failure>(() => workspace.Write("harness.py", "x", project));
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { }
        }
    }
}

// MARK: - Stages

/// Build stages.
public class BuildStageTests
{
    private static List<string> Methods(ProblemDossier dossier) =>
        dossier.Signature is Signature.Design design ? design.Value.Methods.Select(m => m.Name).ToList() : [];

    [Fact]
    public void NarrowingKeepsTheStageAndEverythingBefore()
    {
        var dossier = Shelf.Dossier();
        var first = dossier.ForBuildStage("basics");
        Assert.Equal(["add", "count"], Methods(first));
        Assert.Equal(["basics-count"], first.Tests.Select(t => t.Id));
        Assert.Equal(["a"], first.Examples.Select(e => e.Input));

        var second = dossier.ForBuildStage("totals");
        Assert.Equal(["add", "count", "total"], Methods(second));
        Assert.Equal(["basics-count", "totals-capped"], second.Tests.Select(t => t.Id));
        Assert.Equal(["a", "c"], second.Examples.Select(e => e.Input));

        var last = dossier.ForBuildStage("extras");
        Assert.Equal(["add", "count", "total", "extra"], Methods(last));
        Assert.Equal(3, last.Tests.Count);
    }

    [Fact]
    public void NilMeansEveryMainStageAndNoTwist()
    {
        var dossier = Shelf.Dossier();
        var main = dossier.ForBuildStage(null);
        Assert.Equal(["add", "count", "total"], Methods(main));
        Assert.Equal(["basics-count", "totals-capped"], main.Tests.Select(t => t.Id));
    }

    [Fact]
    public void ADossierWithoutABlueprintIsLeftAlone()
    {
        Assert.Same(Fixtures.TwoSum, Fixtures.TwoSum.ForBuildStage("basics"));
    }

    [Fact]
    public void TalliesFollowTheBlueprintsOrder()
    {
        var dossier = Shelf.Dossier().ForBuildStage("totals");
        CaseResult Result(string id, bool passed) => new(id, passed, visible: false, args: [], expected: JSONValue.NullValue, actual: null);
        var run = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python,
            [Result("totals-capped", false), Result("basics-count", true), Result("unknown", true)], wallTimeMs: 0);
        Assert.Equal(
            [new BuildStageTally("basics", 1, 1), new BuildStageTally("totals", 0, 1)],
            run.StageTallies(dossier));
    }

    [Fact]
    public void UnknownFormatsAreDroppedWhenRead()
    {
        var json = """{"formats":["classic","pair-programming","implementation"],"scenario":{"opener":"o","brief":"b"},"requirements":[],"stages":[],"twists":[],"design":{"overview":"","classes":[],"flows":[],"choices":[]},"methodStages":{}}""";
        var blueprint = JsonSerializer.Deserialize(json, CoreJson.Default.BuildBlueprint);
        Assert.NotNull(blueprint);
        Assert.Equal([BuildFormat.Classic, BuildFormat.Implementation], blueprint.Formats);
    }

    [Fact]
    public void FormatBitsMatchTheCatalog()
    {
        Assert.Equal([BuildFormat.Classic, BuildFormat.MachineCoding, BuildFormat.Implementation], BuildFormat.Formats(7));
        Assert.Equal([BuildFormat.Classic, BuildFormat.Implementation], BuildFormat.Formats(5));
        Assert.Empty(BuildFormat.Formats(null));
        Assert.False(BuildFormat.Classic.TestsJudge);
        Assert.True(BuildFormat.Implementation.TestsJudge);
    }
}

// MARK: - The converted questions' reference solutions

/// One converted question, read from its folder in the catalog: the tests and the code are the real files.
file sealed class Pilot(string id)
{
    public string Id => id;

    public static readonly string[] All = ["lld-parking-lot", "lld-lru-cache", "lld-splitwise", "lld-bank-system", "lld-rate-limiter"];

    private string Folder => Path.Combine(Fixtures.RepoRoot, "catalog", "questions", "system-design", "lld", id);

    public List<TestCase> Tests(string stage, string file, bool visible)
    {
        var path = Path.Combine(Folder, "tests", stage, $"{file}.json");
        var raw = JSONValue.Parse(File.ReadAllBytes(path)).ArrayValue ?? throw new InvalidDataException($"{path} is not a list");
        return raw.Select(test =>
        {
            var args = test["args"]!;
            return new TestCase(test["id"]!.StringValue!, [args["calls"]!, args["inputs"]!], test["expected"]!, visible: visible, stage: stage);
        }).ToList();
    }

    private static string? Field(string line, string key)
    {
        var trimmed = line.Trim(' ', '\t');
        return trimmed.StartsWith($"{key}:", StringComparison.Ordinal) ? trimmed[(key.Length + 1)..].Trim(' ', '\t', '"', '\'') : null;
    }

    private static readonly Regex paramPattern = new(@"\{\s*name:\s*(\w+),\s*type:\s*""?([^},""]+?)""?\s*\}");

    private static Param? ParamOf(string line) =>
        paramPattern.Match(line) is { Success: true } m ? new Param(m.Groups[1].Value, ValueType.Parse(m.Groups[2].Value)) : null;

    /// The parts of build.yaml a run needs. The app reads the built page instead; a test can't depend on the build step.
    public ProblemDossier Dossier()
    {
        var text = File.ReadAllText(Path.Combine(Folder, "build.yaml"), System.Text.Encoding.UTF8).ReplaceLineEndings("\n");
        string section = "", className = "";
        var constructor = new List<Param>();
        var methods = new List<DesignSignature.Method>();
        var methodStages = new Dictionary<string, string>();
        var stageIDs = new List<string>();
        var twists = new List<BuildTwist>();
        string name = "", returns = "";
        var @params = new List<Param>();
        var inConstructor = false;

        foreach (var line in text.Split('\n'))
        {
            if (line.Length > 0 && line[0] != ' ' && line[0] != '#' && line.IndexOf(':') is >= 0 and var colon)
            {
                section = line[..colon];
                continue;
            }
            switch (section)
            {
                case "signature":
                    if (line.StartsWith("  name:", StringComparison.Ordinal))
                        className = Field(line, "name") ?? "";
                    else if (line.StartsWith("  constructor:", StringComparison.Ordinal))
                        inConstructor = true;
                    else if (line.StartsWith("  methods:", StringComparison.Ordinal))
                        inConstructor = false;
                    else if (inConstructor && ParamOf(line) is { } constructed)
                        constructor.Add(constructed);
                    else if (line.StartsWith("    - name:", StringComparison.Ordinal))
                    {
                        name = Field(line[6..], "name") ?? "";
                        @params = [];
                    }
                    else if (ParamOf(line) is { } parsed)
                        @params.Add(parsed);
                    else if (Field(line, "returns") is { } value)
                        returns = value;
                    else if (Field(line, "stage") is { } stage)
                    {
                        methods.Add(new DesignSignature.Method(name, @params, ValueType.Parse(returns)));
                        methodStages[name] = stage;
                    }
                    break;
                case "stages":
                    if (line.StartsWith("  - id:", StringComparison.Ordinal)) stageIDs.Add(Field(line[4..], "id") ?? "");
                    break;
                case "twists":
                    if (line.StartsWith("  - id:", StringComparison.Ordinal))
                        twists.Add(new BuildTwist(Field(line[4..], "id") ?? "", "", []));
                    else if (Field(line, "stage") is { } twistStage && twists.Count > 0)
                        twists[^1].Stage = twistStage;
                    break;
            }
        }

        var dossier = Fixtures.MakeDossier(id, new Signature.Design(new DesignSignature(className, constructor, methods)));
        dossier.Tests = stageIDs.SelectMany(stage => Tests(stage, "examples", visible: true).Concat(Tests(stage, "hidden", visible: false))).ToList();
        dossier.Build = new BuildBlueprint(
            formats: [], scenario: new BuildScenario("", ""), requirements: [],
            stages: stageIDs.Select(s => new BuildStage(s, s, "")).ToList(), twists: twists,
            design: new BuildDesign(""), methodStages: methodStages);
        return dossier;
    }

    public BuildProject Project(CodeLanguage language, Signature signature)
    {
        var root = Path.GetFullPath(Path.Combine(Folder, "solutions", language == CodeLanguage.Python ? "python" : "java"));
        var files = new Dictionary<string, string>();
        foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
            files[Path.GetRelativePath(root, file).Replace('\\', '/')] = File.ReadAllText(file, System.Text.Encoding.UTF8);
        return new BuildProject(language, files, BuildProject.EntryFile(language, signature));
    }
}

/// Converted questions run per stage.
public class PilotReferenceTests
{
    public static TheoryData<string> Pilots => new(Pilot.All);

    private static async Task Check(string pilotID, CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var pilot = new Pilot(pilotID);
        var dossier = pilot.Dossier();
        var build = dossier.Build;
        Assert.NotNull(build);
        Assert.NotEmpty(build.Stages);
        Assert.True(dossier.Tests.Count >= build.Stages.Count * 5);
        var project = pilot.Project(language, dossier.Signature);
        Assert.True(project.Problem() is null, project.Problem() ?? "");

        foreach (var stage in build.Stages)
        {
            var narrowed = dossier.ForBuildStage(stage.Id);
            var own = narrowed.Tests.Where(t => t.Stage == stage.Id).ToList();
            Assert.NotEmpty(own);
            var alone = await Fixtures.SharedRunner.Run(project, narrowed, own);
            Assert.True(alone.Status == RunResult.StatusType.Passed, $"{stage.Id} alone: {alone.DebugText}");
            Assert.Equal(own.Count, alone.Cases.Count);

            var cumulative = await Fixtures.SharedRunner.Run(project, narrowed, narrowed.Tests);
            Assert.True(cumulative.Status == RunResult.StatusType.Passed, $"through {stage.Id}: {cumulative.DebugText}");
            var tallies = cumulative.StageTallies(narrowed);
            Assert.Equal(build.StageIDs(stage.Id), tallies.Select(t => t.Stage));
            Assert.True(tallies.All(t => t.Passed == t.Total && t.Total > 0));
        }

        var main = dossier.ForBuildStage(null);
        Assert.True(main.Tests.All(test => build.MainStages.Any(s => s.Id == test.Stage)));
        var full = await Fixtures.SharedRunner.Run(project, main, main.Tests);
        Assert.True(full.Status == RunResult.StatusType.Passed, $"main stages: {full.DebugText}");
    }

    [Theory]
    [MemberData(nameof(Pilots))]
    public Task PythonReference(string pilot) => Check(pilot, CodeLanguage.Python);

    [Theory]
    [MemberData(nameof(Pilots))]
    public Task JavaReference(string pilot) => Check(pilot, CodeLanguage.Java);
}
