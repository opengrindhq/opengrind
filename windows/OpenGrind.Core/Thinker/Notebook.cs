using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using S = OpenGrind.Core.Schema;

namespace OpenGrind.Core;

/// The thinker's view of the interview, rewritten in full on every run. The engine
/// reads its flags for cut-ins and hints; the talker reads a rendered summary and the playbook; the report reads the accumulated
/// evidence.
///
/// `Evidence` and `NewClarifications` hold only what the thinker hasn't recorded before (it sees its earlier ones in the
/// interview log), so it doesn't re-emit a growing list every run; the engine accumulates them.
///
/// Decoding is lenient (`LenientReader`): a reply from a model without constrained decoding loses only the parts it got wrong,
/// never the whole notebook. Only a reply without a `summary` string is rejected. What was repaired is in `DecodingRepairs`.
[JsonConverter(typeof(Coding))]
public sealed record Notebook
{
    /// One or two sentences on what is going on right now.
    public string Summary { get; set; }
    public UnderstandingType Understanding { get; set; }
    public ApproachAssessment Approach { get; set; }
    public CodeReviewType CodeReview { get; set; }
    public FlagsType Flags { get; set; }
    public CutInAdvice CutIn { get; set; }
    public HintAdvice Hint { get; set; }
    public List<PlaybookLine> Playbook { get; set; }
    public PhaseAdviceType PhaseAdvice { get; set; }
    public List<NewClarification> NewClarifications { get; set; }
    public List<EvidenceNote> Evidence { get; set; }
    /// Help in a Codebase room: how far up each planted bug's hint ladder the mentor may go now. Empty in every
    /// other session, whose schema doesn't have it.
    public List<LadderStep> Ladder { get; set; } = [];
    /// What lenient decoding changed to read the thinker's reply: values mapped, fields defaulted, list items dropped. Empty for a
    /// reply that matched the schema. Saved with the notebook only when not empty.
    public List<DecodingRepair> DecodingRepairs { get; set; }

    public Notebook(
        string summary, UnderstandingType understanding, ApproachAssessment approach, CodeReviewType codeReview, FlagsType flags,
        CutInAdvice cutIn, HintAdvice hint, List<PlaybookLine> playbook, PhaseAdviceType phaseAdvice,
        List<NewClarification> newClarifications, List<EvidenceNote> evidence, List<DecodingRepair>? decodingRepairs = null)
    {
        Summary = summary; Understanding = understanding; Approach = approach; CodeReview = codeReview; Flags = flags; CutIn = cutIn;
        Hint = hint; Playbook = playbook; PhaseAdvice = phaseAdvice; NewClarifications = newClarifications; Evidence = evidence;
        DecodingRepairs = decodingRepairs ?? [];
    }

    public sealed record UnderstandingType
    {
        [JsonConverter(typeof(RawEnum<LevelType>))]
        public enum LevelType { Unknown, Understood, Partial, Misunderstood }

        [JsonRequired] public LevelType Level { get; set; }
        [JsonRequired] public string Evidence { get; set; } = "";

        public UnderstandingType(LevelType level, string evidence)
        {
            Level = level; Evidence = evidence;
        }

        [JsonConstructor] internal UnderstandingType() { }
    }

    public sealed record ApproachAssessment
    {
        [JsonConverter(typeof(RawEnum<CorrectnessType>))]
        public enum CorrectnessType { None, Correct, Incorrect, Unclear }

        /// A dossier solution id, a wrong-approach id, "novel", or "none".
        [JsonRequired] public string Current { get; set; } = "";
        /// The approach in the candidate's own words.
        [JsonRequired] public string Description { get; set; } = "";
        [JsonRequired] public CorrectnessType Correctness { get; set; }
        public string? TimeComplexity { get; set; }
        public string? SpaceComplexity { get; set; }
        [JsonRequired] public List<string> Concerns { get; set; } = [];

        public ApproachAssessment(
            string current, string description, CorrectnessType correctness, string? timeComplexity = null,
            string? spaceComplexity = null, List<string>? concerns = null)
        {
            Current = current; Description = description; Correctness = correctness;
            TimeComplexity = timeComplexity; SpaceComplexity = spaceComplexity; Concerns = concerns ?? [];
        }

        [JsonConstructor] internal ApproachAssessment() { }
    }

    public sealed record CodeReviewType
    {
        [JsonConverter(typeof(RawEnum<StatusType>))]
        public enum StatusType { NotStarted, InProgress, BelievedComplete }

        [JsonRequired] public StatusType Status { get; set; }
        [JsonRequired] public List<Bug> Bugs { get; set; } = [];
        [JsonRequired] public List<string> MissingEdgeCases { get; set; } = [];

        public CodeReviewType(StatusType status, List<Bug>? bugs = null, List<string>? missingEdgeCases = null)
        {
            Status = status; Bugs = bugs ?? []; MissingEdgeCases = missingEdgeCases ?? [];
        }

        [JsonConstructor] internal CodeReviewType() { }
    }

    public sealed record Bug
    {
        [JsonConverter(typeof(RawEnum<SeverityType>))]
        public enum SeverityType { Minor, Major, Critical }

        [JsonRequired] public SeverityType Severity { get; set; }
        public int? Line { get; set; }
        [JsonRequired] public string Description { get; set; } = "";
        /// An input that would expose it, phrased so it can be said aloud.
        public string? ExposedBy { get; set; }

        public Bug(SeverityType severity, int? line, string description, string? exposedBy)
        {
            Severity = severity; Line = line; Description = description; ExposedBy = exposedBy;
        }

        [JsonConstructor] internal Bug() { }
    }

    /// Confidence 0...1 for each situation the engine may act on.
    public sealed record FlagsType
    {
        [JsonRequired] public double Misunderstanding { get; set; }
        [JsonRequired] public double WrongApproach { get; set; }
        [JsonRequired] public double Stuck { get; set; }
        [JsonRequired] public double Rambling { get; set; }
        [JsonRequired] public double OffTrack { get; set; }

        [JsonConstructor]
        public FlagsType(double misunderstanding = 0, double wrongApproach = 0, double stuck = 0, double rambling = 0, double offTrack = 0)
        {
            Misunderstanding = misunderstanding; WrongApproach = wrongApproach; Stuck = stuck; Rambling = rambling; OffTrack = offTrack;
        }
    }

    public sealed record CutInAdvice
    {
        [JsonRequired] public bool Should { get; set; }
        [JsonRequired] public CutInReason Reason { get; set; }
        [JsonRequired] public double Confidence { get; set; }
        /// The question to ask after "Sorry, let me stop you there."
        public string? Line { get; set; }

        public CutInAdvice(bool should, CutInReason reason, double confidence, string? line)
        {
            Should = should; Reason = reason; Confidence = confidence; Line = line;
        }

        [JsonConstructor] internal CutInAdvice() { }

        /// No cut-in. A new value each time: a record is a reference, and Swift's `static let` a value.
        public static CutInAdvice None => new(false, CutInReason.None, 0, null);
    }

    public sealed record HintAdvice
    {
        /// The highest hint level the interviewer has given so far, as far as the thinker can tell.
        [JsonRequired] public int LevelGiven { get; set; }
        [JsonRequired] public bool Due { get; set; }
        public int? NextLevel { get; set; }
        /// The hint worded for this candidate, in their terms.
        public string? Wording { get; set; }

        public HintAdvice(int levelGiven, bool due, int? nextLevel, string? wording)
        {
            LevelGiven = levelGiven; Due = due; NextLevel = nextLevel; Wording = wording;
        }

        [JsonConstructor] internal HintAdvice() { }
    }

    /// One bug's place on help's hint ladder in a Codebase room: step 1 points at the evidence, 2 at the part of the code, 3 says
    /// what goes wrong there. The engine takes a step only one at a time (`InterviewEngine.TakeLadder`).
    public sealed record LadderStep
    {
        [JsonRequired] public string Bug { get; set; } = "";
        [JsonRequired] public int Step { get; set; }

        public LadderStep(string bug, int step)
        {
            Bug = bug; Step = step;
        }

        [JsonConstructor] internal LadderStep() { }
    }

    /// "If the candidate does X, say Y."
    public sealed record PlaybookLine
    {
        [JsonRequired, JsonPropertyName("if")] public string Condition { get; set; } = "";
        [JsonRequired] public string Say { get; set; } = "";

        public PlaybookLine(string condition, string say)
        {
            Condition = condition; Say = say;
        }

        [JsonConstructor] internal PlaybookLine() { }
    }

    public sealed record PhaseAdviceType
    {
        public Phase? MoveTo { get; set; }
        [JsonRequired] public string Reason { get; set; } = "";

        public PhaseAdviceType(Phase? moveTo, string reason)
        {
            MoveTo = moveTo; Reason = reason;
        }

        [JsonConstructor] internal PhaseAdviceType() { }
    }

    public sealed record NewClarification
    {
        [JsonRequired] public string Question { get; set; } = "";
        [JsonRequired] public string Answer { get; set; } = "";

        public NewClarification(string question, string answer)
        {
            Question = question; Answer = answer;
        }

        [JsonConstructor] internal NewClarification() { }
    }

    /// One observation for the report, tied to a rubric dimension and a moment.
    public sealed record EvidenceNote
    {
        [JsonConverter(typeof(RawEnum<PolarityType>))]
        public enum PolarityType { Positive, Negative, Neutral }

        /// Minutes since the interview started.
        [JsonRequired] public double Minute { get; set; }
        [JsonRequired] public RubricDimension Dimension { get; set; }
        [JsonRequired] public PolarityType Polarity { get; set; }
        [JsonRequired] public string Observation { get; set; } = "";
        /// The candidate's words, verbatim, when there is a quotable moment.
        public string? Quote { get; set; }

        public EvidenceNote(double minute, RubricDimension dimension, PolarityType polarity, string observation, string? quote = null)
        {
            Minute = minute; Dimension = dimension; Polarity = polarity; Observation = observation; Quote = quote;
        }

        [JsonConstructor] internal EvidenceNote() { }
    }

    /// A notebook before the thinker has run. A new value each time.
    public static Notebook Blank => new(
        summary: "", understanding: new UnderstandingType(UnderstandingType.LevelType.Unknown, ""),
        approach: new ApproachAssessment(current: "none", description: "", correctness: ApproachAssessment.CorrectnessType.None),
        codeReview: new CodeReviewType(CodeReviewType.StatusType.NotStarted), flags: new FlagsType(), cutIn: CutInAdvice.None,
        hint: new HintAdvice(levelGiven: 0, due: false, nextLevel: null, wording: null), playbook: [],
        phaseAdvice: new PhaseAdviceType(moveTo: null, reason: ""), newClarifications: [], evidence: []);

    // MARK: - Lenient decoding

    /// Reads a thinker reply or a saved notebook. Every default is the value that makes the engine do nothing: flags at 0, no
    /// cut-in, hint level 0 (the engine keeps the highest level it has seen), no phase advice.
    internal static Notebook Read(JSONValue root)
    {
        var log = new RepairLog();
        var r = new LenientReader(root, log);
        var blank = Blank;
        var notebook = new Notebook(
            summary: r.RequiredString("summary"),
            understanding: r.Object("understanding", () => blank.Understanding, u =>
                new UnderstandingType(u.Enumeration("level", UnderstandingType.LevelType.Unknown), u.String("evidence"))),
            approach: r.Object("approach", () => blank.Approach, a =>
                new ApproachAssessment(
                    current: a.String("current", "none"), description: a.String("description"),
                    correctness: a.Enumeration("correctness", ApproachAssessment.CorrectnessType.Unclear),
                    timeComplexity: a.OptionalString("timeComplexity"), spaceComplexity: a.OptionalString("spaceComplexity"),
                    concerns: a.Strings("concerns"))),
            codeReview: r.Object("codeReview", () => blank.CodeReview, c =>
                new CodeReviewType(
                    status: c.Enumeration("status", CodeReviewType.StatusType.NotStarted),
                    bugs: c.Objects("bugs", b =>
                        new Bug(severity: b.Enumeration("severity", Bug.SeverityType.Major), line: b.Int("line"),
                            description: b.RequiredString("description"), exposedBy: b.OptionalString("exposedBy"))),
                    missingEdgeCases: c.Strings("missingEdgeCases"))),
            flags: r.Object("flags", () => new FlagsType(), f =>
                new FlagsType(misunderstanding: f.Confidence("misunderstanding"), wrongApproach: f.Confidence("wrongApproach"),
                    stuck: f.Confidence("stuck"), rambling: f.Confidence("rambling"), offTrack: f.Confidence("offTrack"))),
            cutIn: r.Object("cutIn", () => CutInAdvice.None, c =>
                new CutInAdvice(should: c.Bool("should", false), reason: c.Enumeration("reason", CutInReason.None),
                    confidence: c.Confidence("confidence"), line: c.OptionalString("line"))),
            hint: r.Object("hint", () => blank.Hint, h =>
                new HintAdvice(levelGiven: Math.Max(0, h.Int("levelGiven", 0)), due: h.Bool("due", false),
                    nextLevel: h.Int("nextLevel"), wording: h.OptionalString("wording"))),
            playbook: r.Objects("playbook", p =>
            {
                // "condition" is the Swift name; a model that has seen it may use it instead of "if".
                var condition = p.Has("condition") && !p.Has("if") ? "condition" : "if";
                return new PlaybookLine(condition: p.RequiredString(condition), say: p.RequiredString("say"));
            }),
            phaseAdvice: r.Object("phaseAdvice", () => blank.PhaseAdvice, p =>
                new PhaseAdviceType(moveTo: p.OptionalEnumeration("moveTo", AdvisablePhases), reason: p.String("reason"))),
            newClarifications: r.Objects("newClarifications", c =>
                new NewClarification(question: c.RequiredString("question"), answer: c.RequiredString("answer"))),
            evidence: r.Objects("evidence", e =>
            {
                // A note without its moment or dimension would mislead the report; drop it.
                if (e.Double("minute") is not { } minute) throw new SchemaMismatch(e.At("minute"), "missing");
                return new EvidenceNote(
                    minute: minute, dimension: e.RequiredEnumeration<RubricDimension>("dimension"),
                    polarity: e.Enumeration("polarity", EvidenceNote.PolarityType.Neutral), observation: e.RequiredString("observation"),
                    quote: e.OptionalString("quote"));
            }));
        // Only help in a Codebase room asks for it, so its absence is no repair.
        if (r.Has("ladder"))
        {
            notebook.Ladder = r.Objects("ladder", l =>
            {
                if (l.Int("step") is not { } step) throw new SchemaMismatch(l.At("step"), "missing");
                return new LadderStep(bug: l.RequiredString("bug"), step: step);
            });
        }
        notebook.DecodingRepairs = [.. r.SavedRepairs(), .. log.Repairs];
        return notebook;
    }

    /// Reads a notebook through `Read` and writes it in Swift's field order, with `ladder` and `decodingRepairs` only when not empty.
    public sealed class Coding : JsonConverter<Notebook>
    {
        public override Notebook Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            Notebook.Read(new JSONValue.Coding().Read(ref reader, typeof(JSONValue), options));

        public override void Write(Utf8JsonWriter writer, Notebook value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            Field(writer, "summary", value.Summary, options);
            Field(writer, "understanding", value.Understanding, options);
            Field(writer, "approach", value.Approach, options);
            Field(writer, "codeReview", value.CodeReview, options);
            Field(writer, "flags", value.Flags, options);
            Field(writer, "cutIn", value.CutIn, options);
            Field(writer, "hint", value.Hint, options);
            Field(writer, "playbook", value.Playbook, options);
            Field(writer, "phaseAdvice", value.PhaseAdvice, options);
            Field(writer, "newClarifications", value.NewClarifications, options);
            Field(writer, "evidence", value.Evidence, options);
            if (value.Ladder.Count > 0) Field(writer, "ladder", value.Ladder, options);
            if (value.DecodingRepairs.Count > 0) Field(writer, "decodingRepairs", value.DecodingRepairs, options);
            writer.WriteEndObject();
        }

        internal static void Field<T>(Utf8JsonWriter writer, string key, T value, JsonSerializerOptions options)
        {
            writer.WritePropertyName(key);
            JsonSerializer.Serialize(writer, value, (JsonTypeInfo<T>)options.GetTypeInfo(typeof(T)));
        }
    }

    /// The phases `PhaseAdvice.MoveTo` may name (the schema's enum).
    internal static readonly Phase[] AdvisablePhases = [Phase.Clarify, Phase.Approach, Phase.Coding, Phase.Testing, Phase.FollowUps, Phase.WrapUp];

    /// The structured-output schema for the thinker's reply; a coding session's when called with no arguments. A system design
    /// session, a card and a story have no code to review, and their evidence is tied to their own dimensions. (Swift has
    /// `schema`, a coding session's, beside `schema(for:)`; C# can't name a property and a method alike.)
    public static JSONValue Schema(SessionFormat format = SessionFormat.Coding, DesignRound round = DesignRound.Hld, bool ladder = false)
    {
        var full = FullSchema();
        if (full is not JSONValue.Object { Value: var source }) return full;
        var fields = new Dictionary<string, JSONValue>(source);
        // Help in a Codebase room: the hint ladder of each planted bug.
        if (ladder && fields.GetValueOrDefault("properties") is JSONValue.Object { Value: var ladderProps })
        {
            var properties = new Dictionary<string, JSONValue>(ladderProps)
            {
                ["ladder"] = S.Array(S.Object([
                    ("bug", S.String("A planted bug's id.")),
                    ("step", S.Integer("1, 2 or 3: the highest step the mentor may give now.")),
                ]), "Every bug the mentor has started up the ladder for."),
            };
            fields["properties"] = new JSONValue.Object(properties);
            if (fields.GetValueOrDefault("required") is JSONValue.Array { Value: var required })
                fields["required"] = new JSONValue.Array([.. required, "ladder"]);
        }
        if (format == SessionFormat.Coding || fields.GetValueOrDefault("properties") is not JSONValue.Object { Value: var props }) return full;
        var p = new Dictionary<string, JSONValue>(props);
        // A Build round has code to review; only its evidence's dimensions differ.
        var noCode = format == SessionFormat.SystemDesign || format.IsTalk;
        if (noCode) p.Remove("codeReview");
        if (p.GetValueOrDefault("evidence") is JSONValue.Object { Value: var evidence }
            && evidence.GetValueOrDefault("items") is JSONValue.Object { Value: var item }
            && item.GetValueOrDefault("properties") is JSONValue.Object { Value: var inner })
        {
            var innerCopy = new Dictionary<string, JSONValue>(inner)
            {
                ["dimension"] = S.Enumeration(RubricDimension.Dimensions(format, round).Select(RawEnum.Of)),
            };
            var itemCopy = new Dictionary<string, JSONValue>(item) { ["properties"] = new JSONValue.Object(innerCopy) };
            var evidenceCopy = new Dictionary<string, JSONValue>(evidence) { ["items"] = new JSONValue.Object(itemCopy) };
            p["evidence"] = new JSONValue.Object(evidenceCopy);
        }
        fields["properties"] = new JSONValue.Object(p);
        if (noCode && fields.GetValueOrDefault("required") is JSONValue.Array { Value: var req })
            fields["required"] = new JSONValue.Array(req.Where(v => !v.Equals((JSONValue)"codeReview")).ToList());
        return new JSONValue.Object(fields);
    }

    private static JSONValue FullSchema()
    {
        var phases = AdvisablePhases.Select(RawEnum.Of).ToList();
        var confidence = S.Number("Confidence from 0 to 1.");
        return S.Object([
            ("summary", S.String("One or two sentences: what is happening right now and what matters next.")),
            ("understanding", S.Object([
                ("level", S.Enumeration(RawEnum.AllCases<UnderstandingType.LevelType>().Select(RawEnum.Of))),
                ("evidence", S.String("What the candidate said or did that shows it.")),
            ])),
            ("approach", S.Object([
                ("current", S.String("A solutionLadder id, a wrongApproaches id, \"novel\", or \"none\".")),
                ("description", S.String("The approach in the candidate's own words.")),
                ("correctness", S.Enumeration(RawEnum.AllCases<ApproachAssessment.CorrectnessType>().Select(RawEnum.Of))),
                ("timeComplexity", S.Nullable(S.String())),
                ("spaceComplexity", S.Nullable(S.String())),
                ("concerns", S.Array(S.String())),
            ])),
            ("codeReview", S.Object([
                ("status", S.Enumeration(RawEnum.AllCases<CodeReviewType.StatusType>().Select(RawEnum.Of))),
                ("bugs", S.Array(S.Object([
                    ("severity", S.Enumeration(RawEnum.AllCases<Bug.SeverityType>().Select(RawEnum.Of))),
                    ("line", S.Nullable(S.Integer("1-based line in the current code."))),
                    ("description", S.String()),
                    ("exposedBy", S.Nullable(S.String("An input that exposes it, sayable aloud."))),
                ]))),
                ("missingEdgeCases", S.Array(S.String())),
            ])),
            ("flags", S.Object([
                ("misunderstanding", confidence), ("wrongApproach", confidence), ("stuck", confidence),
                ("rambling", confidence), ("offTrack", confidence),
            ])),
            ("cutIn", S.Object([
                ("should", S.Boolean()),
                ("reason", S.Enumeration(RawEnum.AllCases<CutInReason>().Select(RawEnum.Of))),
                ("confidence", confidence),
                ("line", S.Nullable(S.String("The question to ask after the interviewer stops them."))),
            ])),
            ("hint", S.Object([
                ("levelGiven", S.Integer("Highest hint level given so far; 0 if none.")),
                ("due", S.Boolean()),
                ("nextLevel", S.Nullable(S.Integer())),
                ("wording", S.Nullable(S.String("The next hint in the candidate's terms, as a question if possible."))),
            ])),
            ("playbook", S.Array(S.Object([
                ("if", S.String("A likely next move by the candidate.")),
                ("say", S.String("The exact short spoken reply.")),
            ]), "Three to five lines.")),
            ("phaseAdvice", S.Object([
                ("moveTo", S.Nullable(S.Enumeration(phases))),
                ("reason", S.String()),
            ])),
            ("newClarifications", S.Array(S.Object([
                ("question", S.String()), ("answer", S.String()),
            ]), "Only answers the interviewer gave that neither the problem notes nor the clarifications you recorded earlier cover.")),
            ("evidence", S.Array(S.Object([
                ("minute", S.Number("Minutes since the start.")),
                ("dimension", S.Enumeration(RubricDimension.Dimensions(SessionFormat.Coding).Select(RawEnum.Of))),
                ("polarity", S.Enumeration(RawEnum.AllCases<EvidenceNote.PolarityType>().Select(RawEnum.Of))),
                ("observation", S.String()),
                ("quote", S.Nullable(S.String("The candidate's exact words, if quotable."))),
            ]), "Only observations not already in the log as evidence you recorded.")),
        ]);
    }
}

/// Why the engine may interrupt the candidate.
[JsonConverter(typeof(RawEnum<CutInReason>))]
public enum CutInReason { None, Misunderstanding, WrongApproach, Rambling, TimeLimit }
