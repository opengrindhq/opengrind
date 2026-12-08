using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// A Codebase question's page (`q/<id>.json` with `domain: codebase`) read into what the room runs on, and its
/// held-back file (`t/<held_hash>`) read on its own. `formats/page.schema.json` says what each part is for.
///
/// The page never carries what the room holds back once it is published. A catalog folder built locally still has it under
/// `heldBack`; `Question(page, hiddenTests)` ignores it, so nothing that reads a question can reach it by accident, and only
/// `HeldBackInQuestionFile` reads it there.
public static class CodebasePage
{
    public abstract class Failure : Exception
    {
        private Failure(string message) : base(message) { }

        public sealed class NotCodebase(string id) : Failure($"\"{id}\" isn't a Codebase question.")
        {
            public string Id { get; } = id;
            public override bool Equals(object? obj) => obj is NotCodebase other && other.Id == Id;
            public override int GetHashCode() => HashCode.Combine(nameof(NotCodebase), Id);
        }

        public sealed class NoProject(string id) : Failure($"\"{id}\" has no starting project in a language this app runs.")
        {
            public string Id { get; } = id;
            public override bool Equals(object? obj) => obj is NoProject other && other.Id == Id;
            public override int GetHashCode() => HashCode.Combine(nameof(NoProject), Id);
        }
    }

    internal sealed record Page
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Title { get; set; } = "";
        public string? Summary { get; set; }
        [JsonRequired] public Difficulty Difficulty { get; set; }
        public string? Track { get; set; }
        public string? Topic { get; set; }
        [JsonRequired] public string Domain { get; set; } = "";
        public string? Statement { get; set; }
        [JsonRequired] public List<string> Formats { get; set; } = [];
        [JsonRequired] public CatalogSignature Signature { get; set; } = null!;
        public CatalogQuestion.CompareType? Compare { get; set; }
        [JsonRequired] public BodyType Codebase { get; set; } = null!;
        [JsonRequired] public TestsType Tests { get; set; } = null!;

        /// `Body` in Swift.
        public sealed record BodyType
        {
            [JsonRequired] public List<CodebasePhase> Phases { get; set; } = [];
            [JsonRequired] public Dictionary<string, StartType> Start { get; set; } = [];
            public List<CodebaseExplainQuestion>? Explain { get; set; }
            public CodebaseNames? Names { get; set; }
        }

        /// `Start` in Swift.
        public sealed record StartType
        {
            [JsonRequired] public string Entry { get; set; } = "";
            [JsonRequired] public Dictionary<string, string> Files { get; set; } = [];
        }

        /// `Tests` in Swift.
        public sealed record TestsType
        {
            [JsonRequired] public List<TestType> Examples { get; set; } = [];
            public List<TestType>? Hidden { get; set; }
        }
    }

    /// `Test` in Swift.
    internal sealed record TestType
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public JSONValue Args { get; set; } = JSONValue.NullValue;
        [JsonRequired] public JSONValue Expected { get; set; } = JSONValue.NullValue;
        public string? Explain { get; set; }
        public List<string>? Covers { get; set; }
        public string? Note { get; set; }
        [JsonRequired] public string Phase { get; set; } = "";
        public TestTimeLimit? TimeMs { get; set; }
    }

    /// An app task's page: no thin class, the start per framework, and its tests named by id.
    internal sealed record AppPage
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Title { get; set; } = "";
        public string? Summary { get; set; }
        [JsonRequired] public Difficulty Difficulty { get; set; }
        public string? Track { get; set; }
        public string? Topic { get; set; }
        [JsonRequired] public string Domain { get; set; } = "";
        public string? Statement { get; set; }
        [JsonRequired] public List<string> Formats { get; set; } = [];
        [JsonRequired] public CodebaseApp App { get; set; } = null!;
        [JsonRequired] public List<string> Stacks { get; set; } = [];
        [JsonRequired] public BodyType Codebase { get; set; } = null!;
        [JsonRequired] public TestsType Tests { get; set; } = null!;

        /// `Body` in Swift.
        public sealed record BodyType
        {
            [JsonRequired] public List<CodebasePhase> Phases { get; set; } = [];
            [JsonRequired] public Dictionary<string, StartType> Start { get; set; } = [];
        }

        /// `Start` in Swift.
        public sealed record StartType
        {
            [JsonRequired] public string Language { get; set; } = "";
            [JsonRequired] public string Title { get; set; } = "";
            [JsonRequired] public string Entry { get; set; } = "";
            [JsonRequired] public Dictionary<string, string> Files { get; set; } = [];
            [JsonRequired] public List<string> ReadOnly { get; set; } = [];
        }

        /// `Tests` in Swift.
        public sealed record TestsType
        {
            [JsonRequired] public List<CodebaseHiddenFiles.Test> Examples { get; set; } = [];
            public CodebaseHiddenFiles? Hidden { get; set; }
        }
    }

    /// `Probe` in Swift's `isApp`.
    internal sealed record AppProbe
    {
        public CodebaseApp? App { get; set; }
    }

    /// Whether a page is an app task's, without reading the rest of it.
    public static bool IsApp(byte[] page)
    {
        try
        {
            return DossierJson.Read<AppProbe>(page).App is not null;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// The question from its page. `hiddenTests` is the served hidden-tests file; without it, hidden tests on the page itself
    /// (a locally built catalog) are used, and with neither the question reads with its examples only (`TestsMissing`).
    public static CodebaseQuestion Question(byte[] page, byte[]? hiddenTests = null)
    {
        if (IsApp(page)) return AppQuestion(page, hiddenTests);
        var decoded = DossierJson.Read<Page>(page);
        if (decoded.Domain != "codebase") throw new Failure.NotCodebase(decoded.Id);
        var hidden = hiddenTests is not null ? DossierJson.Read<List<TestType>>(hiddenTests) : decoded.Tests.Hidden;
        var signature = CatalogQuestion.RunnerSignature(decoded.Signature);
        var phases = decoded.Codebase.Phases;
        var stack = new Dictionary<string, int?>();
        foreach (var phase in phases) stack.TryAdd(phase.Id, phase.StackMb);

        var packed = new Dictionary<string, string>();
        TestCase RunnerTest(TestType test, bool visible)
        {
            var args = new List<JSONValue>();
            if (test.Args is JSONValue.Object { Value: var fields } && fields.Count == 2 && fields.GetValueOrDefault("deflate") is JSONValue.String { Value: var blob }
                && fields.ContainsKey("bytes"))
            {
                packed[test.Id] = blob;
            }
            else
            {
                args = CodebaseQuestion.Positional(test.Args, signature);
            }
            var covers = (test.Covers ?? []).ToHashSet();
            var category = test.TimeMs is not null || covers.Contains("max-size") ? TestCase.CategoryType.Large
                : covers.IsSubsetOf(["typical", "random"]) ? TestCase.CategoryType.Basic : TestCase.CategoryType.Edge;
            return new TestCase(
                test.Id, args, CatalogQuestion.Unpacked(test.Expected), visible ? TestCase.CategoryType.Basic : category,
                visible, visible ? test.Explain : test.Note, test.Phase, test.TimeMs, stack.GetValueOrDefault(test.Phase));
        }
        var tests = decoded.Tests.Examples.Select(t => RunnerTest(t, visible: true)).ToList();
        tests.AddRange((hidden ?? []).Select(t => RunnerTest(t, visible: false)));

        var start = new Dictionary<CodeLanguage, BuildProject>();
        foreach (var (word, project) in decoded.Codebase.Start)
        {
            if (RawEnum.Parse<CodeLanguage>(word) is not { } language || language == CodeLanguage.Sql) continue;
            start[language] = new BuildProject(language, project.Files, project.Entry);
        }
        if (start.Count == 0) throw new Failure.NoProject(decoded.Id);

        var statement = decoded.Statement ?? "";
        var examples = decoded.Tests.Examples.Select(test =>
            new Example(CatalogQuestion.Render(test.Args), CatalogQuestion.Render(test.Expected), test.Explain, stage: test.Phase)).ToList();
        var dossier = new ProblemDossier(
            decoded.Id, decoded.Title, decoded.Difficulty, [], statement, examples, [], signature, [], [], [], [], tests, [],
            TimePlan.Standard45, [], [], [], "", "catalog", schemaVersion: 2, compare: CatalogQuestion.CompareMode(decoded.Compare));
        var methodPhases = new Dictionary<string, string>();
        foreach (var method in decoded.Signature.Methods ?? [])
            if (method.Phase is { } phase) methodPhases.TryAdd(method.Name, phase);
        return new CodebaseQuestion(
            decoded.Id, decoded.Title, decoded.Summary ?? "", decoded.Difficulty, decoded.Track ?? "", decoded.Topic ?? "", statement,
            decoded.Formats.Select(f => RawEnum.Parse<CodebaseFormat>(f)).OfType<CodebaseFormat>().ToList(), phases, start,
            decoded.Codebase.Explain ?? [], methodPhases, dossier, testsMissing: hidden is null,
            packedTests: packed, names: decoded.Codebase.Names);
    }

    /// An app task from its page. Its tests run as the framework's test files, so each test here is an id and a phase with no
    /// calls: the visible ones from the page, the hidden ones from the hidden-tests file, which also holds their files.
    private static CodebaseQuestion AppQuestion(byte[] page, byte[]? hiddenTests)
    {
        var decoded = DossierJson.Read<AppPage>(page);
        if (decoded.Domain != "codebase") throw new Failure.NotCodebase(decoded.Id);
        var hidden = hiddenTests is not null ? DossierJson.Read<CodebaseHiddenFiles>(hiddenTests) : decoded.Tests.Hidden;
        var start = new Dictionary<CodeLanguage, BuildProject>();
        var frameworks = new List<CodebaseFramework>();
        foreach (var stack in decoded.Stacks)
        {
            // One framework per language: the room keys projects by language.
            if (!decoded.Codebase.Start.TryGetValue(stack, out var project) || RawEnum.Parse<CodeLanguage>(project.Language) is not { } language
                || language == CodeLanguage.Sql || start.ContainsKey(language))
                continue;
            start[language] = new BuildProject(language, project.Files, project.Entry, BuildProject.RulesType.App);
            frameworks.Add(new CodebaseFramework(stack, project.Title, language, project.ReadOnly));
        }
        if (start.Count == 0) throw new Failure.NoProject(decoded.Id);
        TestCase RunnerTest(CodebaseHiddenFiles.Test test, bool visible) =>
            new(test.Id, [], JSONValue.NullValue, TestCase.CategoryType.Basic, visible, stage: test.Phase);
        var tests = decoded.Tests.Examples.Select(t => RunnerTest(t, visible: true)).ToList();
        tests.AddRange((hidden?.Tests ?? []).Select(t => RunnerTest(t, visible: false)));
        var statement = decoded.Statement ?? "";
        var dossier = new ProblemDossier(
            decoded.Id, decoded.Title, decoded.Difficulty, [], statement, [], [], new Signature.Design(new DesignSignature("", [], [])),
            [], [], [], [], tests, [], TimePlan.Standard45, [], [], [], "", "catalog", schemaVersion: 2, compare: new CompareMode.Exact());
        return new CodebaseQuestion(
            decoded.Id, decoded.Title, decoded.Summary ?? "", decoded.Difficulty, decoded.Track ?? "", decoded.Topic ?? "", statement,
            decoded.Formats.Select(f => RawEnum.Parse<CodebaseFormat>(f)).OfType<CodebaseFormat>().ToList(), decoded.Codebase.Phases, start,
            [], [], dossier, testsMissing: hidden is null, app: decoded.App, frameworks: frameworks, hiddenFiles: hidden);
    }

    /// The held-back file as the Publisher serves it.
    public static CodebaseHeldBack HeldBack(byte[] data) => DossierJson.Read<CodebaseHeldBack>(data);

    /// The held-back part of a locally built question file, which still has it; null when it has none (a published page).
    public static CodebaseHeldBack? HeldBackInQuestionFile(byte[] data) => DossierJson.Read<File>(data).HeldBack;

    /// `File` in Swift's `heldBack(inQuestionFile:)`.
    internal sealed record File
    {
        public CodebaseHeldBack? HeldBack { get; set; }
    }

    /// Whether a page is a Codebase question's, without reading the rest of it.
    public static bool IsCodebase(byte[] page)
    {
        try
        {
            using var document = JsonDocument.Parse(page);
            return document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("domain", out var domain)
                && domain.ValueKind == JsonValueKind.String && domain.GetString() == "codebase";
        }
        catch (JsonException)
        {
            return false;
        }
    }
}

public sealed partial class ProblemLibrary
{
    /// A Codebase question from a catalog folder.
    public CodebaseQuestion CodebaseQuestion(string id) => CodebasePage.Question(CodebaseFile(id));

    /// What a Codebase question holds back, from a locally built catalog folder. Only the code that needs it calls this.
    public CodebaseHeldBack? CodebaseHeldBack(string id) => CodebasePage.HeldBackInQuestionFile(CodebaseFile(id));

    private byte[] CodebaseFile(string id)
    {
        if (!DossierInvariants.IsSlug(id)) throw new ProblemLibraryError.InvalidID(id);
        if (CatalogFile(id) is not { } file)
            throw IsListed(id) ? new ProblemLibraryError.NotDownloaded(id) : new ProblemLibraryError.NotFound(id);
        return System.IO.File.ReadAllBytes(file);
    }
}
