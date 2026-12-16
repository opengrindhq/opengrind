using System.Globalization;
using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// One question as the catalog publishes it (`q/<id>.json`, schema 2; docs/catalog-format.md), and its conversion into the dossier
/// the rooms run on.
///
/// The rooms were built on the dossier format (schema 1). Rather than teach every room the new format, a question is converted once
/// when it's loaded: arguments stored by name become positional, class tests become the op-list form, the examples' text is
/// rendered from their arguments, and the teaching notes come from `learn.md`.
public sealed partial record CatalogQuestion
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Title { get; set; } = "";
    [JsonRequired] public string Summary { get; set; } = "";
    public List<string>? KnownAs { get; set; }
    [JsonRequired] public Difficulty Difficulty { get; set; }
    [JsonRequired] public TopicsType Topics { get; set; } = null!;
    public string? Status { get; set; }
    public CatalogSignature? Signature { get; set; }
    public CompareType? Compare { get; set; }
    public List<Hint>? Hints { get; set; }
    public List<string>? NeverReveal { get; set; }
    public List<RelatedType>? Related { get; set; }
    public ProvenanceType? Provenance { get; set; }
    public string? Statement { get; set; }
    public List<Figure>? Figures { get; set; }
    public string? Learn { get; set; }
    public InterviewType? Interview { get; set; }
    public SolutionsType? Solutions { get; set; }
    public string? Editorial { get; set; }
    /// The solution's text with its figure lines, and every picture the build drew, the statement's too. Apart from Editorial
    /// and Figures, which an app released before them reads, so that app never shows the tags or the pictures (docs/catalog-format.md).
    public string? EditorialPlaced { get; set; }
    public List<Figure>? PlacedFigures { get; set; }
    public TestsType? Tests { get; set; }
    public bool? Stub { get; set; }
    /// A SQL question: the tables the candidate sees and how a result is judged. Such a question has no signature;
    /// its tests carry the dataset's INSERT statements as `args` (a string) and the expected table.
    public SQLPart? Sql { get; set; }
    /// "build" for a low-level design question converted to a blueprint.
    public string? Domain { get; set; }
    public List<string>? Formats { get; set; }
    public BuildPart? Build { get; set; }
    /// A Build question's solution as a chapter, for each format it offers.
    public BuildChapter? Chapter { get; set; }
    /// A Build question's dossier, which opens Interview and Learn. The page's key is `dossier`; `Decode` reads it.
    public BuildDossier? BuildDossier { get; set; }
    /// A Build question's solution written as a story. The page's key is `story`; `Decode` reads it.
    public SystemDesignStory? BuildStory { get; set; }

    /// What a blueprint adds to a page. The formats and the signature's stages are on the page itself.
    public sealed record BuildPart
    {
        [JsonRequired] public BuildScenario Scenario { get; set; } = null!;
        [JsonRequired] public List<BuildRequirement> Requirements { get; set; } = [];
        [JsonRequired] public List<BuildStage> Stages { get; set; } = [];
        [JsonRequired] public List<BuildTwist> Twists { get; set; } = [];
        [JsonRequired] public BuildDesign Design { get; set; } = null!;
    }

    public sealed record SQLPart
    {
        [JsonRequired] public string Schema { get; set; } = "";
        [JsonRequired] public List<string> Columns { get; set; } = [];
        [JsonRequired] public bool Ordered { get; set; }
        public double? Tolerance { get; set; }
        public List<SQLSchemaTable>? Tables { get; set; }
    }

    // `SQLTable` in Swift is a typealias of `SQLRows`, used as it is.

    /// `Topics` in Swift; the name clashes with the property.
    public sealed record TopicsType
    {
        [JsonRequired] public string Primary { get; set; } = "";
        public List<string>? Also { get; set; }
        [JsonIgnore] public List<string> All => [Primary, .. Also ?? []];
    }

    /// `Compare` in Swift.
    public sealed record CompareType
    {
        [JsonRequired] public string Mode { get; set; } = "";
        public double? Tolerance { get; set; }
        public string? CheckerCode { get; set; }
    }

    /// `Related` in Swift.
    public sealed record RelatedType
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Relation { get; set; } = "";
    }

    /// `Provenance` in Swift.
    public sealed record ProvenanceType
    {
        [JsonRequired] public string By { get; set; } = "";
        public string? Model { get; set; }
        public string? Author { get; set; }
        [JsonRequired] public string At { get; set; } = "";
        public string? Reviewer { get; set; }
    }

    public sealed record Figure
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Kind { get; set; } = "";
        [JsonRequired] public string Caption { get; set; } = "";
        [JsonRequired] public string Alt { get; set; } = "";
        public string? Svg { get; set; }
        /// Data kinds: the example test they draw and which of its parameters.
        public string? Test { get; set; }
        public string? Height { get; set; }
        public string? Value { get; set; }
        public bool? Directed { get; set; }
        public List<Mark>? Marks { get; set; }
        /// A figure the build drew (kind `drawn`): which text places it, `statement` or `solution`, how many steps it has when it
        /// steps, and where it opens (`start` for a run).
        public string? At { get; set; }
        public int? Steps { get; set; }
        public string? Opens { get; set; }

        public sealed record Mark
        {
            [JsonRequired] public string Type { get; set; } = "";
            public int? From { get; set; }
            public int? To { get; set; }
            public List<int>? At { get; set; }
            public string? Label { get; set; }

            public Mark(string type, int? from = null, int? to = null, List<int>? at = null, string? label = null)
            {
                Type = type; From = from; To = to; At = at; Label = label;
            }

            [JsonConstructor] internal Mark() { }
        }
    }

    /// The figures shown with the statement: all but those the solution's text places.
    public List<Figure> StatementFigures => [.. (Figures ?? []).Concat(PlacedFigures ?? []).Where(f => f.At != "solution")];

    /// The solution's text as its pages read it: with the lines that place its figures, when it has any.
    public string? SolutionText => EditorialPlaced ?? Editorial;

    /// The figures the solution's text places, drawn by the build, as its pages show them.
    public List<StatementFigure> SolutionFigures =>
        [.. (Figures ?? []).Concat(PlacedFigures ?? []).Where(f => f.At == "solution" && f.Kind == "drawn" && f.Svg is not null)
            .Select(f => new StatementFigure(f.Id, f.Svg!, f.Caption, f.Alt, drawn: true, steps: f.Steps, opens: f.Opens))];

    /// `Interview` in Swift.
    public sealed record InterviewType
    {
        public List<Clarification>? Clarifications { get; set; }
        public List<FollowUp>? FollowUps { get; set; }
        public TimePlan? TimePlan { get; set; }
        public List<RubricItem>? Rubric { get; set; }
        public string? InterviewerNotes { get; set; }
        public List<string>? Vocabulary { get; set; }
    }

    /// `Solutions` in Swift.
    public sealed record SolutionsType
    {
        [JsonRequired] public List<Approach> Approaches { get; set; } = [];
        public List<Wrong>? WrongApproaches { get; set; }
    }

    public sealed record Approach
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public string Idea { get; set; } = "";
        /// Missing for a SQL approach: a query has no complexity to state.
        public string? Time { get; set; }
        public string? Space { get; set; }
        [JsonRequired] public bool Optimal { get; set; }
        public string? KeyInsight { get; set; }
        public List<string>? CommonBugs { get; set; }
        /// Language (`python`, `cpp`, `java`, `javascript`) to source.
        [JsonRequired] public Dictionary<string, string> Code { get; set; } = [];
        /// A Build reference, in several files: language to relative path to source.
        public Dictionary<string, Dictionary<string, string>>? Files { get; set; }
        public List<string>? TooSlowFor { get; set; }
    }

    public sealed record Wrong
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Idea { get; set; } = "";
        [JsonRequired] public string WhyWrong { get; set; } = "";
        [JsonRequired] public string Counterexample { get; set; } = "";
        [JsonRequired] public string Say { get; set; } = "";
        [JsonRequired] public string Probe { get; set; } = "";
        /// The wrong approach's code, as the build reads it from `wrong/`: Python for a DSA question.
        public string? Code { get; set; }
    }

    /// `Tests` in Swift.
    public sealed record TestsType
    {
        [JsonRequired] public List<Test> Examples { get; set; } = [];
        [JsonRequired] public List<Test> Hidden { get; set; } = [];
    }

    public sealed record Test
    {
        [JsonRequired] public string Id { get; set; } = "";
        /// By parameter name, or `{calls, inputs}` for a class.
        [JsonRequired] public JSONValue Args { get; set; } = JSONValue.NullValue;
        [JsonRequired] public JSONValue Expected { get; set; } = JSONValue.NullValue;
        public string? Explain { get; set; }
        public List<string>? Covers { get; set; }
        public string? Note { get; set; }
        /// A SQL example's tables with their rows.
        public List<SQLRows>? Tables { get; set; }
        /// A Build question's test: the stage it belongs to.
        public string? Stage { get; set; }
    }

    /// Whether there is enough to practise it: a Reported question has only its identity.
    [JsonIgnore]
    public bool IsPlayable => Stub != true && (Signature is not null || Sql is not null) && Tests is not null && Solutions is not null && Statement is not null;

    /// The question in `data`. With `hiddenTests: false` its hidden tests are left out before anything is parsed: they are
    /// nearly all of a question's bytes, and a check that reads the rest (the statement, the phrases, the figures) needn't pay for them.
    public static CatalogQuestion Decode(byte[] data, bool hiddenTests = true)
    {
        if (!hiddenTests) data = WithoutHiddenTests(data);
        var question = DossierJson.Read<CatalogQuestion>(data);
        if (question.Domain == "build")
        {
            // A dossier this version can't read only closes Interview and Learn; Practice still opens.
            try { question.BuildDossier = DossierJson.Read<BuildDossierProbe>(data).Dossier; } catch (JsonException) { question.BuildDossier = null; }
            // A story it can't read leaves the chapter, which says the same.
            try { question.BuildStory = DossierJson.Read<BuildStoryProbe>(data).Story; } catch (JsonException) { question.BuildStory = null; }
        }
        return question;
    }

    /// `data` with its `tests.hidden` emptied, or `data` itself when it has none. A reader finds the array's bytes and builds nothing.
    internal static byte[] WithoutHiddenTests(byte[] data)
    {
        if (ValueRange(["tests", "hidden"], data) is not { } found) return data;
        return [.. data.AsSpan(..found.Start), .. "[]"u8, .. data.AsSpan(found.End..)];
    }

    /// Where the value under `keys` (one per level of objects from the root) lies in `data`, as byte offsets, a string's quotes
    /// included; null when there is none, or the document isn't the shape a scan reads. Everything else is skipped, not parsed.
    internal static Range? ValueRange(string[] keys, byte[] data)
    {
        try
        {
            var reader = new Utf8JsonReader(data);
            if (!reader.Read()) return null;
            foreach (var key in keys)
            {
                if (reader.TokenType != JsonTokenType.StartObject) return null;
                var found = false;
                while (!found && reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
                {
                    found = reader.ValueTextEquals(key);
                    if (!reader.Read()) return null;
                    if (!found) reader.Skip();
                }
                if (!found) return null;
            }
            var start = (int)reader.TokenStartIndex;
            reader.Skip();
            return new Range(start, (int)reader.BytesConsumed);
        }
        catch (JsonException)
        {
            // Not a document the reader reads: whatever parses it says why.
            return null;
        }
    }

    /// `Probe` in Swift's `decode`.
    internal sealed record BuildDossierProbe
    {
        public BuildDossier? Dossier { get; set; }
    }

    /// `StoryProbe` in Swift's `decode`.
    internal sealed record BuildStoryProbe
    {
        public SystemDesignStory? Story { get; set; }
    }
}

/// A function, or a class with a constructor and methods. Types are the catalog's (`grid<int>`, `tree<int>`, `linked<int>` …), mapped
/// to the runner's grammar on conversion.
public sealed record CatalogSignature
{
    [JsonRequired] public string Kind { get; set; } = "";
    [JsonRequired] public string Name { get; set; } = "";
    public List<CatalogParam>? Params { get; set; }
    public string? Returns { get; set; }
    public List<CatalogParam>? Constructor { get; set; }
    public List<CatalogMethod>? Methods { get; set; }
    public bool? ReturnsNode { get; set; }
    public bool? ReturnsCopy { get; set; }
}

public sealed record CatalogParam
{
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public string Type { get; set; } = "";
    public bool? Mutated { get; set; }
    public bool? Passed { get; set; }
    public int? MaxCalls { get; set; }
}

public sealed record CatalogMethod
{
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public List<CatalogParam> Params { get; set; } = [];
    [JsonRequired] public string Returns { get; set; } = "";
    /// A Build method: the stage it arrives in and one sentence for the spec.
    public string? Stage { get; set; }
    public string? About { get; set; }
    /// A Codebase method: the phase it arrives in.
    public string? Phase { get; set; }
}

public abstract class CatalogConversionError(string message) : Exception(message)
{
    public sealed class NotPlayable(string id) : CatalogConversionError($"\"{id}\" is reported but has no content yet, so it can't be practiced.")
    {
        public string Id { get; } = id;
    }

    public sealed class BadType(string type) : CatalogConversionError($"The catalog uses a type the runner doesn't know: {type}.")
    {
        public string Type { get; } = type;
    }

    public sealed class MissingArgument(string test, string parameter) : CatalogConversionError($"Test {test} has no value for {parameter}.")
    {
        public string Test { get; } = test;
        public string Parameter { get; } = parameter;
    }

    public sealed class BadExpected(string blob) : CatalogConversionError($"A test's stored answer couldn't be read ({blob}).")
    {
        public string Blob { get; } = blob;
    }
}

public sealed partial record CatalogQuestion
{
    /// The dossier the rooms run on.
    public ProblemDossier Dossier()
    {
        if (Sql is { } sql) return SqlDossier(sql);
        if (!IsPlayable || Signature is not { } signature || Tests is not { } tests || Solutions is not { } solutions || Statement is not { } statement)
            throw new CatalogConversionError.NotPlayable(Id);
        var runnerSignature = RunnerSignature(signature);
        var (body, constraints) = Split(statement);
        var order = signature.Kind == "class" ? [] : (signature.Params ?? []).Select(p => p.Name).ToList();

        List<JSONValue> Positional(Test test)
        {
            if (signature.Kind == "class") return [test.Args["calls"] ?? new JSONValue.Array([]), test.Args["inputs"] ?? new JSONValue.Array([])];
            return order.Select(name => test.Args[name] ?? throw new CatalogConversionError.MissingArgument(test.Id, name)).ToList();
        }

        var runnerTests = new List<TestCase>();
        foreach (var test in tests.Examples)
        {
            runnerTests.Add(new TestCase(test.Id, Positional(test), test.Expected, TestCase.CategoryType.Basic, visible: true, note: test.Explain, stage: test.Stage));
        }
        foreach (var test in tests.Hidden)
        {
            runnerTests.Add(new TestCase(
                test.Id, Positional(test), Unpacked(test.Expected), Category(test), visible: false, note: test.Note, stage: test.Stage));
        }

        var examples = tests.Examples.Select(test => new Example(
            ExampleInput(test, signature),
            signature.ReturnsNode == true ? RenderNode(test.Expected) : ExampleOutput(test.Expected),
            explanation: test.Explain, stage: test.Stage)).ToList();

        var ladder = solutions.Approaches.Select(approach => new SolutionStep(
            approach.Id, approach.Name, approach.Idea, approach.Time ?? "", approach.Space ?? "", approach.Optimal, approach.KeyInsight ?? "",
            referencePython: approach.Code.GetValueOrDefault("python"), commonBugs: approach.CommonBugs ?? [])
        {
            ReferenceCode = ReferenceCode(approach),
        }).ToList();
        // The interviewer says a counterexample out loud, so the spoken form is what it gets.
        var wrong = (solutions.WrongApproaches ?? []).Select(w =>
            new WrongApproach(w.Id, w.Idea, w.WhyWrong, w.Say, w.Probe, referencePython: w.Code, test: w.Counterexample)).ToList();

        var dossier = new ProblemDossier(
            Id, Title, Difficulty, Topics.All.Select(TopicWords).ToList(),
            body, examples, constraints, runnerSignature,
            Interview?.Clarifications ?? [], ladder,
            wrong, Hints ?? [], runnerTests, Interview?.FollowUps ?? [],
            Interview?.TimePlan ?? TimePlan.Standard45, Interview?.Rubric ?? [], NeverReveal ?? [],
            Interview?.Vocabulary ?? [], Interview?.InterviewerNotes ?? "",
            ProvenanceLine(Provenance), schemaVersion: 2, compare: CompareMode(Compare));
        dossier.Figures = StatementFigures.Select(figure =>
        {
            if (figure.Kind == "drawn") return figure.Svg is null ? null : new StatementFigure(figure.Id, figure.Svg, figure.Caption, figure.Alt, drawn: true);
            var svg = figure.Svg;
            if (svg is null && Drawn(figure, signature, tests.Examples) is { } drawn)
            {
                // A drawing the sanitiser would have to change is left out rather than shown wrong.
                var check = FigureSanitizer.Sanitize(drawn);
                svg = check.Problems.Count == 0 && check.StyleProblems.Count == 0 ? drawn : null;
            }
            return svg is null ? null : new StatementFigure(figure.Id, svg, figure.Caption, figure.Alt);
        }).OfType<StatementFigure>().ToList();
        // A question with no figures.yaml gets one figure drawn from its signature and Example 1, unless that would
        // say more than the data: a technique word in it, a phrase the interviewer's filter holds back, or an SVG the sanitiser has to
        // change.
        if (Build is { } build)
        {
            var methods = signature.Methods ?? [];
            dossier.Build = new BuildBlueprint(
                (Formats ?? []).Select(RawEnum.Parse<BuildFormat>).OfType<BuildFormat>().ToList(), build.Scenario, build.Requirements,
                build.Stages, build.Twists, build.Design,
                FirstByName(methods.Where(m => m.Stage is not null).Select(m => (m.Name, m.Stage!))),
                FirstByName(methods.Where(m => m.About is not null).Select(m => (m.Name, m.About!))),
                solutions.Approaches.FirstOrDefault()?.Files ?? [], Chapter, BuildDossier);
        }
        else if (StatementFigures.Count == 0 && FigureDrawing.DefaultFigure(signature, tests.Examples) is { } drawn)
        {
            var clean = FigureSanitizer.Sanitize(drawn.Figure.Svg);
            var issues = DossierInvariants.Figure(drawn.Figure, 1, dossier).Where(i => i.Severity == VerificationReport.Severity.Error).ToList();
            // The interviewer reads the alt text aloud, so it has to pass the filter that guards what it may say.
            var filter = new OutputFilter(dossier);
            var said = new List<string> { drawn.Figure.Caption, drawn.Figure.Alt };
            said.AddRange(clean.Text);
            var leaks = said.Any(s => filter.Leaks(s, new OutputFilter.Context(Phase.Approach)));
            if (clean.Problems.Count == 0 && clean.StyleProblems.Count == 0 && issues.Count == 0 && !leaks) dossier.Figures = [drawn.Figure];
        }
        dossier.Editorial = EditorialText(Editorial);
        if (Learn is { } learn && learn.Trim().Length > 0)
        {
            dossier.Teaching = Teaching(learn);
        }
        return dossier;
    }

    /// `Dictionary(_:uniquingKeysWith: { first, _ in first })`.
    private static Dictionary<string, string> FirstByName(IEnumerable<(string Name, string Value)> pairs)
    {
        var map = new Dictionary<string, string>();
        foreach (var (name, value) in pairs) map.TryAdd(name, value);
        return map;
    }

    // Pieces of the conversion

    /// A data figure drawn as SVG in the figure classes the statement themes: `columns` here, the other kinds in `FigureDrawing`.
    internal static string? Drawn(Figure figure, CatalogSignature? signature, List<Test> examples)
    {
        if (figure.Kind != "columns") return FigureDrawing.Svg(figure, signature, examples);
        if (figure.Height is not { } name || examples.FirstOrDefault(t => t.Id == figure.Test) is not { } test
            || test.Args[name]?.ArrayValue?.Select(v => v.DoubleValue).OfType<double>().ToList() is not { Count: > 0 } values)
            return null;
        var n = values.Count;
        var width = Math.Min(32.0, 288.0 / n);
        var left = 200.0 - width * n / 2;
        const double top = 46.0, ground = 166.0;
        var peak = Math.Max(values.Max(), 1);
        double Y(double v) => ground - (ground - top) * v / peak;
        double X(int i) => left + width * i;
        static string F(double v) => SwiftFormat.Fixed1(v);
        string water = "", label = "";
        foreach (var mark in (figure.Marks ?? []).Where(m => m.Type == "span"))
        {
            if (mark.From is not { } a || mark.To is not { } b || a >= n || b >= n || a >= b) continue;
            var level = Math.Min(values[a], values[b]);
            water += $"<rect x=\"{F(X(a) + width)}\" y=\"{F(Y(level))}\" width=\"{F(X(b) - X(a) - width)}\" height=\"{F(ground - Y(level))}\"/>";
            if (mark.Label is { } text)
            {
                label = $"<text class=\"small strong label\" x=\"{F((X(a) + X(b) + width) / 2)}\" y=\"{F(Y(level) - 8)}\" text-anchor=\"middle\">{Escaped(text)}</text>";
            }
        }
        var bars = string.Concat(values.Select((v, i) =>
            $"<rect x=\"{F(X(i) + 2)}\" y=\"{F(Y(v))}\" width=\"{F(width - 4)}\" height=\"{F(ground - Y(v))}\"/>"));
        var numbers = string.Concat(values.Select((v, i) =>
            $"<text x=\"{F(X(i) + width / 2)}\" y=\"187\" text-anchor=\"middle\">{(Math.Round(v, MidpointRounding.AwayFromZero) == v ? ((long)v).ToString(CultureInfo.InvariantCulture) : SwiftDouble.Description(v))}</text>"));
        return $"""
            <svg viewBox="0 0 400 196">
            <g class="water">{water}</g>
            <g class="bar">{bars}</g>
            <line class="ground" x1="{F(left - 14)}" y1="166" x2="{F(X(n) + 14)}" y2="166"/>
            <g class="mono small label3">{numbers}</g>
            {label}
            </svg>
            """;
    }

    internal static string Escaped(string text) => text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    /// `grid<int>` → `list<list<int>>`, `tree<int>` → `TreeNode`, `linked<int>` → `ListNode`. A large test's long answer that can't be
    /// hashed (decimals compared with a tolerance) is stored compressed: `{"deflate": base64 of raw DEFLATE of its JSON, "bytes": n}`
    /// (jobs/verify/runner.py). Anything else, a fingerprint included, is returned as it is.
    internal static JSONValue Unpacked(JSONValue value)
    {
        if (value is not JSONValue.Object { Value: var fields } || fields.Count != 2 || fields.GetValueOrDefault("deflate") is not JSONValue.String { Value: var blob }
            || !fields.ContainsKey("bytes"))
            return value;
        byte[] json;
        try
        {
            var packed = Convert.FromBase64String(blob);
            using var input = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress);
            using var output = new MemoryStream();
            input.CopyTo(output);
            json = output.ToArray();
        }
        catch (Exception e) when (e is FormatException or InvalidDataException)
        {
            throw new CatalogConversionError.BadExpected(Characters.Prefix(blob, 24) + "…");
        }
        return JSONValue.Parse(json);
    }

    internal static Core.ValueType RunnerType(string type)
    {
        var t = TrimSpaces(type);
        if (t.StartsWith("tree<", StringComparison.Ordinal)) return new Core.ValueType.TreeNode();
        if (t.StartsWith("linked<", StringComparison.Ordinal)) return new Core.ValueType.ListNode();
        if (t.StartsWith("grid<", StringComparison.Ordinal) && t.EndsWith('>')) return new Core.ValueType.List(new Core.ValueType.List(RunnerType(t[5..^1])));
        if (t.StartsWith("list<", StringComparison.Ordinal) && t.EndsWith('>')) return new Core.ValueType.List(RunnerType(t[5..^1]));
        try { return Core.ValueType.Parse(t); } catch (ValueTypeError) { throw new CatalogConversionError.BadType(type); }
    }

    internal static Signature RunnerSignature(CatalogSignature s)
    {
        static List<Param> Params(List<CatalogParam>? list) =>
            (list ?? []).Select(p => new Param(p.Name, RunnerType(p.Type), p.Passed, p.MaxCalls)).ToList();
        if (s.Kind == "class")
        {
            var methods = (s.Methods ?? []).Select(m => new DesignSignature.Method(m.Name, Params(m.Params), RunnerType(m.Returns))).ToList();
            return new Signature.Design(new DesignSignature(s.Name, Params(s.Constructor), methods));
        }
        var mutated = (s.Params ?? []).FindIndex(p => p.Mutated == true);
        return new Signature.Function(new FunctionSignature(
            s.Name, Params(s.Params), RunnerType(s.Returns ?? "void"), mutated < 0 ? null : mutated,
            s.ReturnsNode, s.ReturnsCopy));
    }

    internal static Core.CompareMode CompareMode(CompareType? compare) => compare?.Mode switch
    {
        "unordered" => new Core.CompareMode.UnorderedList(),
        "unordered-nested" => new Core.CompareMode.UnorderedNested(),
        "float" => new Core.CompareMode.Float(compare.Tolerance ?? 1e-6),
        "checker" => compare.CheckerCode is { } code ? new Core.CompareMode.Custom(code) : new Core.CompareMode.Exact(),
        _ => new Core.CompareMode.Exact(),
    };

    internal static TestCase.CategoryType Category(Test test)
    {
        var covers = (test.Covers ?? []).ToHashSet();
        if (covers.Contains("max-size") || test.Id.StartsWith("large", StringComparison.Ordinal)) return TestCase.CategoryType.Large;
        if (covers.IsSubsetOf(["typical", "random"])) return TestCase.CategoryType.Basic;
        return TestCase.CategoryType.Edge;
    }

    /// The statement without its `## Constraints` section, and that section's bullets.
    internal static (string Body, List<string> Constraints) Split(string statement)
    {
        var at = statement.IndexOf("## Constraints", StringComparison.Ordinal);
        if (at < 0) return (statement.Trim(), []);
        var body = statement[..at].Trim();
        var rest = statement[(at + "## Constraints".Length)..];
        var next = rest.IndexOf("\n## ", StringComparison.Ordinal);
        if (next >= 0) rest = rest[..next];
        var bullets = rest.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(TrimSpaces)
            .Where(line => line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal))
            .Select(line =>
            {
                var text = TrimSpaces(line[2..]);
                if (text.StartsWith('`') && text.EndsWith('`') && Characters.Count(text) > 1 && !text[1..^1].Contains('`'))
                {
                    text = text[1..^1];
                }
                return text;
            })
            .ToList();
        return (body, bullets);
    }

    /// Swift's `trimmingCharacters(in: .whitespaces)`: spaces and tabs, not line breaks.
    internal static string TrimSpaces(string text)
    {
        static bool IsSpace(char c) => char.IsWhiteSpace(c) && c is not ('\n' or '\r' or '\u000B' or '\u000C' or '\u0085' or (char)0x2028 or (char)0x2029);
        int start = 0, end = text.Length;
        while (start < end && IsSpace(text[start])) start++;
        while (end > start && IsSpace(text[end - 1])) end--;
        return text[start..end];
    }

    /// "coins = [2, 5, 10], amount = 27", or the calls and inputs on two lines for a class.
    internal static string ExampleInput(Test test, CatalogSignature signature)
    {
        if (signature.Kind == "class")
        {
            return $"{Render(test.Args["calls"] ?? new JSONValue.Array([]))}\n{Render(test.Args["inputs"] ?? new JSONValue.Array([]))}";
        }
        // A table (a list of lists) gets a row to a line; then every argument goes on its own line.
        var args = (signature.Params ?? []).Select(param =>
        {
            var value = test.Args[param.Name] ?? JSONValue.NullValue;
            return (param.Name, Text: RenderNode(value), Table: ExampleTable.TableOf(value));
        }).ToList();
        if (args.Any(a => a.Table is not null))
        {
            return string.Join("\n", args.Select(a => ExampleTable.Labelled(a.Name, a.Text, a.Table)));
        }
        return string.Join(", ", args.Select(a => $"{a.Name} = {a.Text}"));
    }

    /// An expected output, as a table when it is one.
    internal static string ExampleOutput(JSONValue value) => ExampleTable.TableOf(value) is { } table ? ExampleTable.Unlabelled(table) : Render(value);

    /// A value that may name a node: `"root[1]"` shows bare as root[1], and a list whose last node links back into a list as
    /// `[3, 2, 0, -4] → head[1]`. Anything else as `Render` shows it.
    internal static string RenderNode(JSONValue value)
    {
        if (DossierInvariants.IsNodeReference(value) && value.StringValue is { } text) return text;
        if (value is JSONValue.Object { Value: var fields } && fields.Count == 2 && fields.GetValueOrDefault("values") is { } values
            && fields.GetValueOrDefault("tailTo") is { } tail && DossierInvariants.IsNodeReference(tail) && tail.StringValue is { } target)
        {
            return $"{Render(values)} → {target}";
        }
        return Render(value);
    }

    /// JSON as people write it in an example: `[1, 2, 3]`, `"abc"`, `null`.
    public static string Render(JSONValue value) => value switch
    {
        JSONValue.Null => "null",
        JSONValue.Bool b => b.Value ? "true" : "false",
        JSONValue.Int i => i.Value.ToString(CultureInfo.InvariantCulture),
        JSONValue.Double d => Math.Round(d.Value, MidpointRounding.AwayFromZero) == d.Value && Math.Abs(d.Value) < 1e15
            ? d.Value.ToString("F1", CultureInfo.InvariantCulture)
            : SwiftDouble.Description(d.Value),
        JSONValue.String s => new JSONValue.String(s.Value).CompactText,
        JSONValue.Array a => "[" + string.Join(", ", a.Value.Select(Render)) + "]",
        JSONValue.Object o => "{" + string.Join(", ", o.Value.Keys.Order(StringComparer.Ordinal)
            .Select(k => $"{new JSONValue.String(k).CompactText}: {Render(o.Value[k])}")) + "}",
        _ => throw new InvalidOperationException(),
    };

    /// "dynamic-programming/unbounded-knapsack" → "unbounded knapsack". The old dossiers' topics were plain words; reports and the
    /// mentor read them that way.
    internal static string TopicWords(string topic)
    {
        var parts = topic.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var leaf = parts.Length > 0 ? parts[^1] : topic;
        return leaf.Replace("-", " ");
    }

    internal static string ProvenanceLine(ProvenanceType? p)
    {
        if (p is null) return "catalog";
        var who = p.Model ?? p.Author ?? p.By;
        return $"{p.By}:{who} {p.At}" + (p.Reviewer is { } reviewer ? $" reviewed by {reviewer}" : "");
    }

    /// An approach's code by language, for the dossier's `ReferenceCode`; null when it has none.
    internal static Dictionary<string, string>? ReferenceCode(Approach approach)
    {
        var code = approach.Code.Where(kv => kv.Value.Trim().Length > 0).ToDictionary(kv => kv.Key, kv => kv.Value);
        return code.Count == 0 ? null : code;
    }

    /// The page's editorial, for the dossier; null when it has none.
    internal static string? EditorialText(string? editorial) =>
        editorial?.Trim() is { Length: > 0 } text ? text : null;

    /// `learn.md`'s sections, as the mentor's notes: the key insight and the questions that lead there become the intuition, the
    /// prerequisites stay a list.
    internal static TeachingNotes Teaching(string learn)
    {
        var sections = new Dictionary<string, string>();
        string? current = null;
        var lines = new List<string>();
        void Flush()
        {
            if (current is not null) sections[current] = string.Join("\n", lines).Trim();
            lines = [];
        }
        foreach (var line in learn.Split('\n'))
        {
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                Flush();
                current = TrimSpaces(line[3..]);
            }
            else
            {
                lines.Add(line);
            }
        }
        Flush();
        var intuition = string.Join("\n\n", new[] { "Pattern", "Key insight", "Questions that lead there", "Traps" }
            .Select(name => sections.TryGetValue(name, out var text) && text.Length > 0 ? $"{name}: {text}" : null).OfType<string>());
        var prerequisites = sections.GetValueOrDefault("Prerequisites", "").Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(TrimSpaces)
            .Where(l => l.StartsWith("- ", StringComparison.Ordinal))
            .Select(l => l[2..])
            .ToList();
        return new TeachingNotes(intuition, prerequisites);
    }
}
