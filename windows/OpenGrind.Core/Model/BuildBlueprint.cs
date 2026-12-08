using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// How a low-level design round runs. The raw values are the words used in page JSON, build.yaml,
/// attempt.format and c_stats.build_format.
[JsonConverter(typeof(RawEnum<BuildFormat>))]
public enum BuildFormat
{
    Classic,
    [JsonStringEnumMemberName("machine-coding")] MachineCoding,
    Implementation,
}

public static class BuildFormatExtensions
{
    extension(BuildFormat)
    {
        /// The formats set in `question.formats`; none for a question that isn't converted.
        public static List<BuildFormat> Formats(int? bits) =>
            bits is { } b ? Enum.GetValues<BuildFormat>().Where(f => (b & f.Bit) != 0).ToList() : [];
    }

    extension(BuildFormat format)
    {
        public string Id => RawEnum.Of(format);

        /// The bit of this format in `question.formats`.
        public int Bit => format switch
        {
            BuildFormat.Classic => 1,
            BuildFormat.MachineCoding => 2,
            BuildFormat.Implementation => 4,
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };

        public string Title => format switch
        {
            BuildFormat.Classic => "Classic LLD",
            BuildFormat.MachineCoding => "Machine coding",
            BuildFormat.Implementation => "Implementation",
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };

        public double Minutes => format == BuildFormat.MachineCoding ? 120 : 60;

        /// In Classic LLD the design and the talk decide, and passing tests is not part of the verdict.
        public bool TestsJudge => format != BuildFormat.Classic;
    }
}

public sealed record BuildScenario
{
    [JsonRequired] public string Opener { get; set; }
    [JsonRequired] public string Brief { get; set; }
    public BuildScenario(string opener, string brief) { Opener = opener; Brief = brief; }
}

public sealed record BuildRequirement
{
    [JsonRequired] public string Id { get; set; }
    [JsonRequired] public string Stage { get; set; }
    [JsonRequired] public string Text { get; set; }
    [JsonRequired] public string Ask { get; set; }
    [JsonRequired] public string Answer { get; set; }
    public bool? Volunteer { get; set; }

    public BuildRequirement(string id, string stage, string text, string ask, string answer, bool? volunteer = null)
    {
        Id = id; Stage = stage; Text = text; Ask = ask; Answer = answer; Volunteer = volunteer;
    }
}

public sealed record BuildStage
{
    [JsonRequired] public string Id { get; set; }
    [JsonRequired] public string Title { get; set; }
    [JsonRequired] public string Goal { get; set; }
    /// Pacing only, keyed by the format word.
    public Dictionary<string, double>? Minutes { get; set; }

    public BuildStage(string id, string title, string goal, Dictionary<string, double>? minutes = null)
    {
        Id = id; Title = title; Goal = goal; Minutes = minutes;
    }
}

public sealed record BuildTwist
{
    [JsonRequired] public string Id { get; set; }
    [JsonRequired] public string Say { get; set; }
    [JsonRequired] public List<string> ListenFor { get; set; }
    /// The stage that builds this twist, if any.
    public string? Stage { get; set; }

    public BuildTwist(string id, string say, List<string> listenFor, string? stage = null)
    {
        Id = id; Say = say; ListenFor = listenFor; Stage = stage;
    }
}

/// The reference design in one paragraph. The solution itself is the chapter; a field this version doesn't read
/// is ignored, so an older page still decodes.
public sealed record BuildDesign
{
    [JsonRequired] public string Overview { get; set; }
    public BuildDesign(string overview) { Overview = overview; }
}

/// A Build question's solution as a chapter to read: for each format the question offers, its parts in order,
/// each finished HTML from the build. In JSON it is the object of format word to format, with no wrapper.
[JsonConverter(typeof(Coding))]
public sealed record BuildChapter
{
    public sealed record Part
    {
        /// The part's word: checks, clarify, classes, diagram, flows, and so on.
        [JsonRequired, JsonPropertyName("part")] public string PartName { get; set; } = "";
        [JsonRequired] public string Title { get; set; } = "";
        [JsonRequired] public string Html { get; set; } = "";
        [JsonIgnore] public string Id => PartName;

        public Part(string part, string title, string html) { PartName = part; Title = title; Html = html; }

        [JsonConstructor] internal Part() { }
    }

    public sealed record FormatType
    {
        [JsonRequired] public List<Part> Parts { get; set; }
        public FormatType(List<Part> parts) { Parts = parts; }
    }

    /// Format word -> its parts. A format word this version doesn't know is kept here but never offered.
    public Dictionary<string, FormatType> Formats { get; set; }

    public BuildChapter(Dictionary<string, FormatType> formats) { Formats = formats; }

    public BuildChapter(Dictionary<BuildFormat, List<Part>> parts)
    {
        Formats = parts.ToDictionary(pair => RawEnum.Of(pair.Key), pair => new FormatType(pair.Value));
    }

    /// The parts this format shows, checks first as the build wrote them; empty when the chapter has none for it.
    public List<Part> Parts(BuildFormat format) => Formats.TryGetValue(RawEnum.Of(format), out var f) ? f.Parts : [];

    /// The formats with something to read, in the usual order.
    public List<BuildFormat> Offered => Enum.GetValues<BuildFormat>().Where(f => Parts(f).Count > 0).ToList();

    /// The format to show: the one wanted when the chapter has it, else the first it has.
    public BuildFormat? Format(BuildFormat? preferring)
    {
        var offered = Offered;
        if (preferring is { } wanted && offered.Contains(wanted)) return wanted;
        return offered.Count > 0 ? offered[0] : null;
    }

    /// The reference languages a chapter's code comes in (each `pre.code` names one).
    public static readonly List<string> CodeLanguages = ["java", "python"];

    /// The language whose code a reader sees: theirs when the reference has it, otherwise Python.
    public static string CodeLanguage(string reader) => CodeLanguages.Contains(reader) ? reader : "python";

    public sealed class Coding : JsonConverter<BuildChapter>
    {
        public override BuildChapter Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            new(JsonSerializer.Deserialize(ref reader, (System.Text.Json.Serialization.Metadata.JsonTypeInfo<Dictionary<string, FormatType>>)
                options.GetTypeInfo(typeof(Dictionary<string, FormatType>))) ?? throw new JsonException("chapter is null"));

        public override void Write(Utf8JsonWriter writer, BuildChapter value, JsonSerializerOptions options) =>
            SwiftEnum.Write(writer, value.Formats, options);
    }
}

/// One question's blueprint: every format presents this same material differently.
[JsonConverter(typeof(Coding))]
public sealed record BuildBlueprint
{
    public List<BuildFormat> Formats { get; set; }
    public BuildScenario Scenario { get; set; }
    public List<BuildRequirement> Requirements { get; set; }
    public List<BuildStage> Stages { get; set; }
    public List<BuildTwist> Twists { get; set; }
    public BuildDesign Design { get; set; }
    /// Method name -> the stage it arrives in, from the signature's methods.
    public Dictionary<string, string> MethodStages { get; set; }
    /// Method name -> the sentence the spec shows for it.
    public Dictionary<string, string> MethodNotes { get; set; }
    /// The reference design's code: language word -> relative path -> text.
    public Dictionary<string, Dictionary<string, string>> Reference { get; set; }
    /// The solution as a chapter; null for a question with no solution yet.
    public BuildChapter? Chapter { get; set; }
    /// What Interview and Learn read; null for a question that has neither.
    public BuildDossier? Dossier { get; set; }

    public BuildBlueprint(
        List<BuildFormat> formats, BuildScenario scenario, List<BuildRequirement> requirements, List<BuildStage> stages,
        List<BuildTwist> twists, BuildDesign design, Dictionary<string, string> methodStages, Dictionary<string, string>? methodNotes = null,
        Dictionary<string, Dictionary<string, string>>? reference = null, BuildChapter? chapter = null, BuildDossier? dossier = null)
    {
        Formats = formats; Scenario = scenario; Requirements = requirements; Stages = stages;
        Twists = twists; Design = design; MethodStages = methodStages;
        MethodNotes = methodNotes ?? []; Reference = reference ?? []; Chapter = chapter; Dossier = dossier;
    }

    /// The chapter's parts for a format, or none when this question has no chapter for it.
    public List<BuildChapter.Part> ChapterParts(BuildFormat format) => Chapter?.Parts(format) ?? [];

    /// Stages no twist names.
    public List<BuildStage> MainStages
    {
        get
        {
            var twisted = Twists.Select(t => t.Stage).OfType<string>().ToHashSet();
            return Stages.Where(s => !twisted.Contains(s.Id)).ToList();
        }
    }

    /// The stages a twist names, in stage order.
    public List<BuildStage> TwistStages
    {
        get
        {
            var twisted = Twists.Select(t => t.Stage).OfType<string>().ToHashSet();
            return Stages.Where(s => twisted.Contains(s.Id)).ToList();
        }
    }

    /// The live change of a machine coding round: the first twist that has a stage to build.
    public BuildTwist? LiveChange => Twists.FirstOrDefault(t => t.Stage is not null);

    /// The stage and every stage before it, in order. Empty for a stage that doesn't exist.
    public List<string> StageIDs(string through)
    {
        var last = Stages.FindIndex(s => s.Id == through);
        return last < 0 ? [] : Stages.Take(last + 1).Select(s => s.Id).ToList();
    }

    public sealed class Coding : JsonConverter<BuildBlueprint>
    {
        public override BuildBlueprint Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions o)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("blueprint: expected an object");
            // A format this version doesn't know is dropped, never fatal: a newer catalog must not lose the question.
            var formats = SwiftEnum.Get<List<string>>(c, "formats", o).Select(RawEnum.Parse<BuildFormat>).OfType<BuildFormat>().ToList();
            BuildDossier? dossier = null;
            try
            {
                // A dossier this version can't read only closes Interview and Learn; Practice still opens.
                dossier = SwiftEnum.Optional<BuildDossier>(c, "dossier", o);
            }
            catch (JsonException) { }
            return new BuildBlueprint(
                formats, SwiftEnum.Get<BuildScenario>(c, "scenario", o), SwiftEnum.Get<List<BuildRequirement>>(c, "requirements", o),
                SwiftEnum.Get<List<BuildStage>>(c, "stages", o), SwiftEnum.Get<List<BuildTwist>>(c, "twists", o),
                SwiftEnum.Get<BuildDesign>(c, "design", o),
                SwiftEnum.Optional<Dictionary<string, string>>(c, "methodStages", o) ?? [],
                SwiftEnum.Optional<Dictionary<string, string>>(c, "methodNotes", o),
                SwiftEnum.Optional<Dictionary<string, Dictionary<string, string>>>(c, "reference", o),
                SwiftEnum.Optional<BuildChapter>(c, "chapter", o), dossier);
        }

        public override void Write(Utf8JsonWriter w, BuildBlueprint value, JsonSerializerOptions o)
        {
            w.WriteStartObject();
            SwiftEnum.Field(w, "formats", value.Formats, o);
            SwiftEnum.Field(w, "scenario", value.Scenario, o);
            SwiftEnum.Field(w, "requirements", value.Requirements, o);
            SwiftEnum.Field(w, "stages", value.Stages, o);
            SwiftEnum.Field(w, "twists", value.Twists, o);
            SwiftEnum.Field(w, "design", value.Design, o);
            SwiftEnum.Field(w, "methodStages", value.MethodStages, o);
            SwiftEnum.Field(w, "methodNotes", value.MethodNotes, o);
            SwiftEnum.Field(w, "reference", value.Reference, o);
            SwiftEnum.Field(w, "chapter", value.Chapter, o);
            SwiftEnum.Field(w, "dossier", value.Dossier, o);
            w.WriteEndObject();
        }
    }
}

public static class BuildBlueprintExtensions
{
    extension(ProblemDossier dossier)
    {
        /// A copy whose signature has only the methods of stages up to and including `through`, and whose tests and examples are
        /// those stages' own. Null means every main stage. Every harness refuses to start when a method the signature names is
        /// missing, so a method the candidate hasn't reached must not be in the signature.
        public ProblemDossier ForBuildStage(string? through)
        {
            if (dossier.Build is not { } build || dossier.Signature is not Signature.Design { Value: var design }) return dossier;
            var allowed = (through is { } stage ? build.StageIDs(stage) : build.MainStages.Select(s => s.Id).ToList()).ToHashSet();
            var narrowedDesign = design with
            {
                Methods = design.Methods.Where(m => !build.MethodStages.TryGetValue(m.Name, out var s) || allowed.Contains(s)).ToList(),
            };
            var kept = dossier.Tests.Where(t => t.Stage is not { } s || allowed.Contains(s)).ToList();
            // Main stages first: a twist that never returns stops the run, and every test after it comes back as not run.
            var main = build.MainStages.Select(s => s.Id).ToHashSet();
            return dossier with
            {
                Signature = new Signature.Design(narrowedDesign),
                Tests = [.. kept.Where(t => t.Stage is not { } s || main.Contains(s)), .. kept.Where(t => t.Stage is { } s && !main.Contains(s))],
                Examples = dossier.Examples.Where(e => e.Stage is not { } s || allowed.Contains(s)).ToList(),
            };
        }
    }
}

public sealed record BuildStageTally
{
    [JsonRequired] public string Stage { get; set; }
    [JsonRequired] public int Passed { get; set; }
    [JsonRequired] public int Total { get; set; }
    public BuildStageTally(string stage, int passed, int total) { Stage = stage; Passed = passed; Total = total; }
}

public sealed partial record RunResult
{
    /// The run's cases grouped by stage, in blueprint order. Pass the dossier the run used.
    public List<BuildStageTally> StageTallies(ProblemDossier dossier)
    {
        var stageOfTest = new Dictionary<string, string>();
        foreach (var test in dossier.Tests) if (test.Stage is { } stage) stageOfTest.TryAdd(test.Id, stage);
        var tallies = new Dictionary<string, BuildStageTally>();
        foreach (var result in TestedCases)
        {
            if (!stageOfTest.TryGetValue(result.TestID, out var stage)) continue;
            var tally = tallies.TryGetValue(stage, out var t) ? t : new BuildStageTally(stage, 0, 0);
            tallies[stage] = tally with { Total = tally.Total + 1, Passed = tally.Passed + (result.Passed ? 1 : 0) };
        }
        var order = dossier.Build?.Stages.Select(s => s.Id).ToList() ?? [];
        return order.Where(tallies.ContainsKey).Select(id => tallies[id]).ToList();
    }
}
