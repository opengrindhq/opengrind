using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// How a Codebase round runs. The raw values are the words in page JSON, codebase.yaml and attempt.format.
[JsonConverter(typeof(RawEnum<CodebaseFormat>))]
public enum CodebaseFormat
{
    [JsonStringEnumMemberName("inherited-project")] InheritedProject,
    [JsonStringEnumMemberName("code-reading")] CodeReading,
    Assessment,
    [JsonStringEnumMemberName("on-your-own")] OnYourOwn,
}

public static class CodebaseFormatExtensions
{
    extension(CodebaseFormat)
    {
        /// The formats set in `question.formats`, in the usual order; none for no bits.
        public static List<CodebaseFormat> Formats(int? bits) =>
            bits is { } b ? Enum.GetValues<CodebaseFormat>().Where(f => (b & f.Bit) != 0).ToList() : [];
    }

    extension(CodebaseFormat format)
    {
        public string Id => RawEnum.Of(format);

        /// The bit of this format in `question.formats` for a Codebase question.
        public int Bit => format switch
        {
            CodebaseFormat.InheritedProject => 1,
            CodebaseFormat.CodeReading => 2,
            CodebaseFormat.Assessment => 4,
            CodebaseFormat.OnYourOwn => 8,
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };

        public string Title => format switch
        {
            CodebaseFormat.InheritedProject => "Inherited project",
            CodebaseFormat.CodeReading => "Code reading",
            CodebaseFormat.Assessment => "Assessment",
            CodebaseFormat.OnYourOwn => "On your own",
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };

        /// Every format but On your own has the assistant in the room.
        public bool WithAI => format != CodebaseFormat.OnYourOwn;

        /// What the assistant may do in this format; null when there is none.
        public CodebaseAssistantRights? Assistant => format switch
        {
            CodebaseFormat.InheritedProject => new CodebaseAssistantRights(strongOnRequest: true, codeBlockLines: null),
            CodebaseFormat.CodeReading => new CodebaseAssistantRights(strongOnRequest: false, codeBlockLines: null),
            CodebaseFormat.Assessment => new CodebaseAssistantRights(strongOnRequest: false, codeBlockLines: 3),
            _ => null,
        };

        /// Whether this format runs `phase`: Assessment runs only fix and build, and an explain phase runs only in Code reading and
        /// On your own.
        public bool Runs(CodebasePhase phase) => phase.Kind switch
        {
            CodebasePhaseKind.Fix or CodebasePhaseKind.Build => true,
            CodebasePhaseKind.Scale or CodebasePhaseKind.SpeedUp => format != CodebaseFormat.Assessment,
            _ => format == CodebaseFormat.CodeReading || format == CodebaseFormat.OnYourOwn,
        };

        /// Assessment ends with Submit, which judges every hidden test, the scale or speed-up phase's included.
        public bool Submits => format == CodebaseFormat.Assessment;
    }
}

/// The assistant's rights in a format. It never edits files in any Codebase format.
public sealed record CodebaseAssistantRights
{
    /// The strong model may be picked; otherwise only the fast one runs.
    public bool StrongOnRequest { get; set; }
    /// A reply's code block longer than this is cut, whatever the model wrote; null for no limit.
    public int? CodeBlockLines { get; set; }
    /// The most lines one of the assistant's reads gives back, as a real tool's would.
    public int ReadLines { get; set; }

    public CodebaseAssistantRights(bool strongOnRequest, int? codeBlockLines, int readLines = 200)
    {
        StrongOnRequest = strongOnRequest; CodeBlockLines = codeBlockLines; ReadLines = readLines;
    }
}

[JsonConverter(typeof(RawEnum<CodebasePhaseKind>))]
public enum CodebasePhaseKind
{
    Fix,
    Build,
    Scale,
    [JsonStringEnumMemberName("speed-up")] SpeedUp,
    Explain,
}

public static class CodebasePhaseKindExtensions
{
    extension(CodebasePhaseKind kind)
    {
        /// An explain phase has no tests, only questions to answer.
        public bool HasTests => kind != CodebasePhaseKind.Explain;

        /// A scale or speed-up phase: its large tests run during the round, as the big data file does in a real one.
        public bool RunsLargeTests => kind == CodebasePhaseKind.Scale || kind == CodebasePhaseKind.SpeedUp;
    }

    extension(TestCase test)
    {
        /// A Codebase large test: one with its own time limit. The room shows it by its number, its verdict and its time.
        public bool IsLarge => test.TimeMs is not null;
    }
}

/// One phase, as the top row names it and the task panel shows its brief once it opens.
public sealed record CodebasePhase
{
    [JsonRequired] public string Id { get; set; } = null!;
    [JsonRequired] public string Title { get; set; }
    [JsonRequired] public CodebasePhaseKind Kind { get; set; }
    [JsonRequired] public string Brief { get; set; }
    /// Pacing only, keyed by the format word.
    public Dictionary<string, double>? Minutes { get; set; }
    /// The Java worker stack for this phase's tests, in MB; null is the harness's own.
    public int? StackMb { get; set; }
    /// An app task's: the ids of this phase's visible tests, which a run of the visible test files reports. Null for a project.
    public List<string>? Tests { get; set; }

    public CodebasePhase(
        string id, string title, CodebasePhaseKind kind, string brief, Dictionary<string, double>? minutes = null, int? stackMb = null,
        List<string>? tests = null)
    {
        Id = id; Title = title; Kind = kind; Brief = brief; Minutes = minutes; StackMb = stackMb;
        Tests = tests;
    }
}

/// The backend app an app task is a task on. One app serves many tasks.
public sealed record CodebaseApp
{
    [JsonRequired] public string Id { get; set; }
    [JsonRequired] public string Title { get; set; }
    [JsonRequired] public string Summary { get; set; }
    public CodebaseApp(string id, string title, string summary) { Id = id; Title = title; Summary = summary; }
}

/// A framework an app task comes in, as the start sheet lists it in place of a language.
public sealed record CodebaseFramework
{
    /// The framework's word: spring-boot, django or express.
    [JsonRequired] public string Id { get; set; }
    /// Its name on the start sheet.
    [JsonRequired] public string Title { get; set; }
    /// What the editor, the runner and the assistant treat its code as. Its project is `CodebaseQuestion.Start[Language]`.
    [JsonRequired] public CodeLanguage Language { get; set; }
    /// The visible test files: in the project, which the candidate reads and never changes.
    [JsonRequired] public List<string> ReadOnly { get; set; }
    public CodebaseFramework(string id, string title, CodeLanguage language, List<string> readOnly)
    {
        Id = id; Title = title; Language = language; ReadOnly = readOnly;
    }
}

/// An app task's hidden tests: each test's id and phase, and each framework's test files, which a run at Finish or Submit adds
/// to the project.
public sealed record CodebaseHiddenFiles
{
    public sealed record Test
    {
        [JsonRequired] public string Id { get; set; }
        [JsonRequired] public string Phase { get; set; }
        public Test(string id, string phase) { Id = id; Phase = phase; }
    }
    [JsonRequired] public List<Test> Tests { get; set; }
    /// Framework word -> relative path -> text.
    [JsonRequired] public Dictionary<string, Dictionary<string, string>> Files { get; set; }
    public CodebaseHiddenFiles(List<Test> tests, Dictionary<string, Dictionary<string, string>> files) { Tests = tests; Files = files; }
}

/// A question of an explain phase. Its key is held back (`CodebaseHeldBack.Explain`).
public sealed record CodebaseExplainQuestion
{
    [JsonRequired] public string Id { get; set; } = null!;
    [JsonRequired] public string Phase { get; set; } = null!;
    [JsonRequired] public string Question { get; set; }
    public CodebaseExplainQuestion(string id, string phase, string question) { Id = id; Phase = phase; Question = question; }
}

/// A Codebase question as the room and the assistant may read it: the page, never what it holds back. `Dossier` is what the
/// runner and the session records use. A large test's calls may still be packed (`PackedTests`); `Inflated()` unpacks them.
public sealed partial record CodebaseQuestion
{
    public string Id { get; set; } = null!;
    public string Title { get; set; }
    public string Summary { get; set; }
    public Difficulty Difficulty { get; set; }
    public string Track { get; set; }
    public string Topic { get; set; }
    /// The brief, shown before the room opens and at the top of its task panel.
    public string Statement { get; set; }
    public List<CodebaseFormat> Formats { get; set; }
    /// Every phase, in the order they open.
    public List<CodebasePhase> Phases { get; set; }
    /// The project the candidate gets, per language.
    public Dictionary<CodeLanguage, BuildProject> Start { get; set; }
    public List<CodebaseExplainQuestion> Explain { get; set; }
    /// Method name -> the phase it arrives in.
    public Dictionary<string, string> MethodPhases { get; set; }
    public ProblemDossier Dossier { get; set; }
    /// The hidden tests weren't given (not downloaded yet): a Run has only the examples, and nothing can count as finished.
    public bool TestsMissing { get; set; }
    /// Test id -> its calls and inputs as stored: base64 of raw DEFLATE of their JSON. Empty once inflated.
    public Dictionary<string, string> PackedTests { get; set; }
    /// What the texts' markers stand for in each language (`Rendered`); null for a question that has none.
    public CodebaseNames? Names { get; set; }
    /// An app task's app; null for a project.
    public CodebaseApp? App { get; set; }
    /// An app task's frameworks, in the order the start sheet lists them in place of languages; empty for a project.
    public List<CodebaseFramework> Frameworks { get; set; }
    /// An app task's hidden test files, once given (the served hidden-tests file); null until then, and for a project.
    public CodebaseHiddenFiles? HiddenFiles { get; set; }

    public CodebaseQuestion(
        string id, string title, string summary, Difficulty difficulty, string track, string topic, string statement,
        List<CodebaseFormat> formats, List<CodebasePhase> phases, Dictionary<CodeLanguage, BuildProject> start,
        List<CodebaseExplainQuestion> explain, Dictionary<string, string> methodPhases, ProblemDossier dossier, bool testsMissing,
        Dictionary<string, string>? packedTests = null, CodebaseNames? names = null, CodebaseApp? app = null,
        List<CodebaseFramework>? frameworks = null, CodebaseHiddenFiles? hiddenFiles = null)
    {
        Id = id; Title = title; Summary = summary; Difficulty = difficulty; Track = track; Topic = topic;
        Statement = statement; Formats = formats; Phases = phases; Start = start; Explain = explain;
        MethodPhases = methodPhases; Dossier = dossier; TestsMissing = testsMissing; PackedTests = packedTests ?? [];
        Names = names; App = app; Frameworks = frameworks ?? []; HiddenFiles = hiddenFiles;
    }

    /// The languages the project comes in, in the app's usual order.
    public List<CodeLanguage> Languages => CodeLanguage.Programming.Where(Start.ContainsKey).ToList();

    /// A task on a backend app, run in a framework, rather than a small project.
    public bool IsApp => App is not null;

    /// A framework's project: the app with the task's bugs and the visible test files (Swift's `start(for:)`).
    public BuildProject? StartFor(string framework) =>
        Frameworks.FirstOrDefault(f => f.Id == framework) is { } match ? Start.GetValueOrDefault(match.Language) : null;

    /// The files of a language's project the candidate can read but not change: an app task's visible test files.
    public HashSet<string> ReadOnly(CodeLanguage @in) => (Frameworks.FirstOrDefault(f => f.Language == @in)?.ReadOnly ?? []).ToHashSet();

    /// The phases `format` runs, in order (Swift's `phases(for:)`).
    public List<CodebasePhase> PhasesFor(CodebaseFormat format) => Phases.Where(p => format.Runs(p)).ToList();

    public CodebasePhase? Phase(string id) => Phases.FirstOrDefault(p => p.Id == id);

    /// The explain questions of a phase, in order.
    public List<CodebaseExplainQuestion> ExplainQuestions(string @in) => Explain.Where(q => q.Phase == @in).ToList();

    /// The tests of these phases, examples first, each group in phase order.
    public List<TestCase> Tests(HashSet<string> ofPhases, bool examples = true, bool hidden = true)
    {
        var order = Phases.Select(p => p.Id).Where(ofPhases.Contains).ToList();
        List<TestCase> Pick(bool visible) =>
            order.SelectMany(phase => Dossier.Tests.Where(t => t.Stage == phase && t.Visible == visible)).ToList();
        return [.. examples ? Pick(true) : [], .. hidden ? Pick(false) : []];
    }

    /// What a Run judges during the round: the examples of these phases, then the large tests of those that are scale or
    /// speed-up phases. A hidden edge test waits for Finish (or an assessment's Submit).
    public List<TestCase> RoundTests(HashSet<string> ofPhases)
    {
        var large = Phases.Where(p => ofPhases.Contains(p.Id) && p.Kind.RunsLargeTests).Select(p => p.Id).ToHashSet();
        return [.. Tests(ofPhases, hidden: false), .. Tests(large, examples: false).Where(t => t.IsLarge)];
    }

    /// The dossier a run of these phases' tests uses (Swift's `dossier(forPhases:tests:)`): the class with only the methods
    /// that have arrived by the latest of them, and these tests.
    public ProblemDossier DossierFor(HashSet<string> forPhases, List<TestCase> tests)
    {
        var narrowed = Dossier with { Tests = tests };
        var order = Phases.Select(p => p.Id).ToList();
        var last = order.FindLastIndex(forPhases.Contains);
        if (Dossier.Signature is not Signature.Design { Value: var design } || last < 0) return narrowed;
        var reached = order.Take(last + 1).ToHashSet();
        var methods = design.Methods.Where(m => !MethodPhases.TryGetValue(m.Name, out var phase) || reached.Contains(phase)).ToList();
        return narrowed with { Signature = new Signature.Design(design with { Methods = methods }) };
    }

    /// The same question with every packed large test unpacked into its calls and inputs.
    public CodebaseQuestion Inflated()
    {
        if (PackedTests.Count == 0) return this;
        var tests = Dossier.Tests.Select(test =>
            PackedTests.TryGetValue(test.Id, out var blob) ? test with { Args = Positional(Inflate(blob, test.Id), Dossier.Signature) } : test).ToList();
        return this with { Dossier = Dossier with { Tests = tests }, PackedTests = [] };
    }

    public sealed class InflateError(string test) : Exception($"The large test {test} couldn't be unpacked.")
    {
        public string Test => test;
    }

    /// Raw DEFLATE in base64 to the JSON it holds.
    public static JSONValue Inflate(string blob, string test)
    {
        try
        {
            var packed = Convert.FromBase64String(blob);
            using var input = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress);
            using var output = new MemoryStream();
            input.CopyTo(output);
            return JSONValue.Parse(output.ToArray());
        }
        catch (Exception error) when (error is FormatException or InvalidDataException or JsonException)
        {
            throw new InflateError(test);
        }
    }

    /// Arguments stored by name (`{calls, inputs}` for a class) in the order the harness takes them.
    public static List<JSONValue> Positional(JSONValue args, Signature signature) => signature switch
    {
        Signature.Design => [args["calls"] ?? new JSONValue.Array([]), args["inputs"] ?? new JSONValue.Array([])],
        Signature.Function { Value: var f } => f.Params.Select(p => args[p.Name] ?? JSONValue.NullValue).ToList(),
        _ => throw new ArgumentOutOfRangeException(nameof(signature)),
    };
}

/// What a Codebase room holds back (`t/<held_hash>`): loaded only by the code that needs it, never by the room's views before
/// Finish nor by the assistant.
public sealed partial record CodebaseHeldBack
{
    public sealed record Bug
    {
        [JsonRequired] public string Id { get; set; } = null!;
        /// How users describe it, when they do.
        public string? Reported { get; set; }
        [JsonRequired] public string What { get; set; } = null!;
        /// Every test it breaks, examples and hidden.
        [JsonRequired] public List<string> Tests { get; set; } = null!;
        /// The words the interviewer's voice keeps back until it is found.
        [JsonRequired] public List<string> NeverReveal { get; set; } = null!;
        [JsonRequired] public string Phase { get; set; } = null!;

        public Bug(string id, string? reported, string what, List<string> tests, List<string> neverReveal, string phase)
        {
            Id = id; Reported = reported; What = what; Tests = tests; NeverReveal = neverReveal; Phase = phase;
        }

        [JsonConstructor] internal Bug() { }
    }

    public sealed record ExplainKey
    {
        [JsonRequired] public string Id { get; set; } = null!;
        [JsonRequired] public string Phase { get; set; } = null!;
        [JsonRequired] public string Key { get; set; } = null!;

        internal ExplainKey(string id, string phase, string key) { Id = id; Phase = phase; Key = key; }

        [JsonConstructor] internal ExplainKey() { }
    }

    public sealed record ReferenceType
    {
        /// Language word -> the entry file's text.
        [JsonRequired] public Dictionary<string, string> Code { get; set; }
        /// Language word -> relative path -> text.
        [JsonRequired] public Dictionary<string, Dictionary<string, string>> Files { get; set; }

        public ReferenceType(Dictionary<string, string> code, Dictionary<string, Dictionary<string, string>> files) { Code = code; Files = files; }
    }

    /// A naive version in `wrong/`, without its code: what it does and the tests that catch it.
    [JsonConverter(typeof(Coding))]
    public sealed record WrongType
    {
        public string Id { get; set; } = null!;
        public string Idea { get; set; }
        /// Language word -> its tests; "" holds the list for every language.
        public Dictionary<string, List<string>> CaughtBy { get; set; }

        public WrongType(string id, string idea, Dictionary<string, List<string>> caughtBy) { Id = id; Idea = idea; CaughtBy = caughtBy; }

        /// The tests that catch it in `language`.
        public List<string> Tests(CodeLanguage @in) => CaughtBy.GetValueOrDefault("") ?? CaughtBy.GetValueOrDefault(RawEnum.Of(@in)) ?? [];

        public sealed class Coding : JsonConverter<WrongType>
        {
            public override WrongType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions o)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                var c = document.RootElement;
                if (c.ValueKind != JsonValueKind.Object) throw new JsonException("wrong: expected an object");
                var id = SwiftEnum.Get<string>(c, "id", o);
                var idea = SwiftEnum.Optional<string>(c, "idea", o) ?? "";
                Dictionary<string, List<string>> caughtBy;
                List<string>? all = null;
                try { all = SwiftEnum.Get<List<string>>(c, "caughtBy", o); } catch (JsonException) { }
                if (all is not null) caughtBy = new() { [""] = all };
                else caughtBy = SwiftEnum.Optional<Dictionary<string, List<string>>>(c, "caughtBy", o) ?? [];
                return new WrongType(id, idea, caughtBy);
            }

            public override void Write(Utf8JsonWriter w, WrongType value, JsonSerializerOptions o)
            {
                w.WriteStartObject();
                SwiftEnum.Field(w, "id", value.Id, o);
                SwiftEnum.Field(w, "idea", value.Idea, o);
                if (value.CaughtBy.Count == 1 && value.CaughtBy.TryGetValue("", out var all)) SwiftEnum.Field(w, "caughtBy", all, o);
                else SwiftEnum.Field(w, "caughtBy", value.CaughtBy, o);
                w.WriteEndObject();
            }
        }
    }

    [JsonRequired] public List<Bug> Bugs { get; set; }
    [JsonRequired] public List<ExplainKey> Explain { get; set; }
    [JsonRequired] public ReferenceType Reference { get; set; }
    /// Format word -> its parts in order: orient, one per phase the format runs, traps.
    public BuildChapter? Chapter { get; set; }
    /// For the interviewer (catalog/schema/codebase-dossier.schema.json); read through `InterviewDossier`.
    [JsonConverter(typeof(JSONValue.OptionalCoding))] public JSONValue? Dossier { get; set; }
    /// The naive versions; null in a file built before they were carried.
    public List<WrongType>? Wrong { get; set; }
    /// What the markers in these texts stand for (`Rendered`), as the page has it.
    public CodebaseNames? Names { get; set; }

    public CodebaseHeldBack(
        List<Bug> bugs, List<ExplainKey> explain, ReferenceType reference, BuildChapter? chapter = null, JSONValue? dossier = null,
        List<WrongType>? wrong = null, CodebaseNames? names = null)
    {
        Bugs = bugs; Explain = explain; Reference = reference; Chapter = chapter; Dossier = dossier; Wrong = wrong;
        Names = names;
    }

    public string? Key(string @for) => Explain.FirstOrDefault(e => e.Id == @for)?.Key;
}
