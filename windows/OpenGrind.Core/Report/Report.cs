using System.Text.Json;
using System.Text.Json.Serialization;
using S = OpenGrind.Core.Schema;

namespace OpenGrind.Core;

/// The post-interview write-up, produced by Claude Opus 5.5 with structured output and shown in
/// the app.
///
/// The report is the product's output, so decoding is lenient (`LenientReader`): a bad dimension or timeline entry is dropped,
/// near-miss values are mapped, missing text is left empty, and an unreadable `overall` is derived from the dimension signals. A
/// reply is rejected only when there is no verdict (no readable `overall` and no dimension to derive it from) or nothing behind
/// it (no readable dimension and no headline). What was repaired is in `DecodingRepairs`.
[JsonConverter(typeof(Coding))]
public sealed partial record Report
{
    public HireSignal Overall { get; set; }
    /// One or two sentences a hiring committee would read first.
    public string Headline { get; set; }
    /// At most one per rubric dimension, in the order the model wrote them.
    public List<DimensionAssessment> Dimensions { get; set; }
    /// What they did well, strongest first.
    public List<Insight> Strengths { get; set; }
    /// Where the next hour of practice pays most, most important first.
    public List<Insight> FocusAreas { get; set; }
    public List<TimelineEntry> Timeline { get; set; }
    public OptimalSolutionType OptimalSolution { get; set; }
    /// What lenient decoding changed to read the model's reply. Empty for a reply that matched the schema; saved in
    /// `report.json` only when not empty.
    public List<DecodingRepair> DecodingRepairs { get; set; }
    /// What resolving the evidence's citations found (`Citing`); null on a report from before quotes were checked, which shows
    /// its quotes as it always did.
    public QuoteCheckType? QuoteCheck { get; set; }

    public Report(
        HireSignal overall, string headline, List<DimensionAssessment> dimensions, List<Insight> strengths,
        List<Insight> focusAreas, List<TimelineEntry> timeline, OptimalSolutionType optimalSolution,
        List<DecodingRepair>? decodingRepairs = null, QuoteCheckType? quoteCheck = null)
    {
        QuoteCheck = quoteCheck;
        Overall = overall; Headline = headline; Dimensions = dimensions; Strengths = strengths;
        FocusAreas = focusAreas; Timeline = timeline; OptimalSolution = optimalSolution;
        DecodingRepairs = decodingRepairs ?? [];
    }

    /// One line per strength, for plain text and the CLI.
    public List<string> WentWell => Strengths.Select(s => s.PlainText).ToList();
    /// One line per focus area, for plain text and the CLI.
    public List<string> ToWorkOn => FocusAreas.Select(s => s.PlainText).ToList();

    /// The dimensions on a fixed order, so a person's radar keeps its shape from one session to the next whatever order the model
    /// wrote them in.
    public List<DimensionAssessment> DimensionsInRubricOrder(SessionFormat format, DesignRound round = DesignRound.Hld)
    {
        var order = RubricDimension.Dimensions(format, round);
        return order.Select(d => Dimensions.FirstOrDefault(x => x.Dimension == d)).OfType<DimensionAssessment>()
            .Concat(Dimensions.Where(x => !order.Contains(x.Dimension))).ToList();
    }

    /// The highest-scoring dimension; the first in rubric order on a tie. Null when every score is the same: nothing stands out,
    /// and saying otherwise would be made up.
    public DimensionAssessment? Strongest(SessionFormat format, DesignRound round = DesignRound.Hld) => Standout(format, round, highest: true);
    public DimensionAssessment? Weakest(SessionFormat format, DesignRound round = DesignRound.Hld) => Standout(format, round, highest: false);

    private DimensionAssessment? Standout(SessionFormat format, DesignRound round, bool highest)
    {
        var rows = DimensionsInRubricOrder(format, round);
        if (rows.Count == 0) return null;
        var low = rows.Min(r => r.Score);
        var high = rows.Max(r => r.Score);
        if (low == high) return null;
        return rows.First(r => r.Score == (highest ? high : low));
    }

    [JsonConverter(typeof(RawEnum<HireSignal>))]
    public enum HireSignal { StrongNoHire, NoHire, LeanNoHire, LeanHire, Hire, StrongHire }

    public sealed partial record DimensionAssessment
    {
        [JsonRequired] public RubricDimension Dimension { get; set; }
        [JsonRequired] public HireSignal Signal { get; set; }
        /// 1 to 5 (`scoreMeanings`): what the radar and the skill rows draw.
        [JsonRequired] public int Score { get; set; }
        [JsonRequired] public string Summary { get; set; } = "";
        [JsonRequired] public List<EvidenceQuote> Evidence { get; set; } = [];

        public DimensionAssessment(RubricDimension dimension, HireSignal signal, string summary, List<EvidenceQuote> evidence, int? score = null)
        {
            Dimension = dimension; Signal = signal; Score = ClampedScore(score ?? signal.ScoreOutOfFive);
            Summary = summary; Evidence = evidence;
        }

        [JsonConstructor] internal DimensionAssessment() { }
    }

    /// A strength or something to work on, specific enough to act on.
    public sealed record Insight
    {
        /// Two to six words: "Sized the cache from the read rate".
        [JsonRequired] public string Title { get; set; } = "";
        /// One or two sentences on what happened, and why it matters.
        [JsonRequired] public string Detail { get; set; } = "";
        public RubricDimension? Dimension { get; set; }
        /// Minutes since the start, when it was one moment.
        public double? Minute { get; set; }
        /// For a focus area: the one thing to do next time.
        public string? NextTime { get; set; }

        public Insight(string title, string detail = "", RubricDimension? dimension = null, double? minute = null, string? nextTime = null)
        {
            Title = title; Detail = detail; Dimension = dimension; Minute = minute; NextTime = nextTime;
        }

        [JsonConstructor] internal Insight() { }

        internal string PlainText =>
            string.Join(". ", new[] { Title, Detail, NextTime is null ? null : $"Next time: {NextTime}" }
                    .OfType<string>().Select(s => s.Trim()).Where(s => s.Length > 0))
                .Replace("..", ".");
    }

    internal static int ClampedScore(int score) => Math.Min(Math.Max(score, 1), 5);

    public sealed partial record EvidenceQuote
    {
        /// Minutes since the start, if the moment is known: set from what the citation names.
        public double? Minute { get; set; }
        /// The words, copied by the app from what `Cite` names (`SessionIndex`). A report from before citations has the model's
        /// own quote here and no `Cite`.
        [JsonRequired] public string Quote { get; set; } = "";
        /// Why it matters for this dimension.
        [JsonRequired] public string Comment { get; set; } = "";
        /// The id the report model cited: a transcript line ("T14"), a short run of one speaker's lines ("T14-T16") or a few code
        /// lines ("C2:14-18"). Kept so it can be checked again.
        public string? Cite { get; set; }

        public EvidenceQuote(double? minute, string quote, string comment, string? cite = null)
        {
            Minute = minute; Quote = quote; Comment = comment; Cite = cite;
        }

        [JsonConstructor] internal EvidenceQuote() { }
    }

    public sealed record TimelineEntry
    {
        [JsonRequired] public double Minute { get; set; }
        [JsonRequired] public Phase Phase { get; set; }
        [JsonRequired] public string Event { get; set; } = "";

        public TimelineEntry(double minute, Phase phase, string @event)
        {
            Minute = minute; Phase = phase; Event = @event;
        }

        [JsonConstructor] internal TimelineEntry() { }
    }

    public sealed record OptimalSolutionType
    {
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public string Idea { get; set; } = "";
        [JsonRequired] public string TimeComplexity { get; set; } = "";
        [JsonRequired] public string SpaceComplexity { get; set; } = "";
        /// Step-by-step explanation a candidate can learn from.
        [JsonRequired] public string Explanation { get; set; } = "";
        /// Reference code in the candidate's interview language.
        [JsonRequired] public string Code { get; set; } = "";
        /// How the candidate's final solution compares.
        [JsonRequired] public string ComparedToCandidate { get; set; } = "";

        public OptimalSolutionType(
            string name, string idea, string timeComplexity, string spaceComplexity, string explanation, string code,
            string comparedToCandidate)
        {
            Name = name; Idea = idea; TimeComplexity = timeComplexity; SpaceComplexity = spaceComplexity;
            Explanation = explanation; Code = code; ComparedToCandidate = comparedToCandidate;
        }

        [JsonConstructor] internal OptimalSolutionType() { }

        /// A new value each time.
        internal static OptimalSolutionType Empty => new("", "", "", "", "", "", "");
    }

    /// The report's schema: the same shape for every format, with that format's dimensions; a coding interview's when called
    /// with no arguments. (Swift has `schema` beside `schema(for:)`; C# can't name a property and a method alike.)
    public static JSONValue Schema(SessionFormat format = SessionFormat.Coding, DesignRound round = DesignRound.Hld)
    {
        var signals = RawEnum.AllCases<HireSignal>().Select(RawEnum.Of).ToList();
        var phases = RawEnum.AllCases<Phase>().Where(p => p != Phase.NotStarted && p != Phase.Ended).Select(RawEnum.Of).ToList();
        var dimensions = RubricDimension.Dimensions(format, round).Select(RawEnum.Of).ToList();
        var title = S.String("Two to six words, specific to this session.");
        var detail = S.String("One or two sentences: what happened and why it matters.");
        var dimension = S.Enumeration(dimensions);
        var minute = S.Nullable(S.Number("Minutes since the start, when it was one moment."));
        var strength = S.Object([("title", title), ("detail", detail), ("dimension", dimension), ("minute", minute)]);
        var focus = S.Object([
            ("title", title), ("detail", detail), ("dimension", dimension), ("minute", minute),
            ("nextTime", S.String("The one concrete thing to do differently next time.")),
        ]);
        return S.Object([
            ("overall", S.Enumeration(signals)),
            ("headline", S.String("One or two sentences a hiring committee reads first.")),
            ("dimensions", S.Array(S.Object([
                ("dimension", S.Enumeration(dimensions)),
                ("signal", S.Enumeration(signals)),
                ("score", S.Integer("1 to 5, as the prompt defines the scale.")),
                ("summary", S.String()),
                ("evidence", S.Array(S.Object([
                    ("cite", S.String(
                        "One id as the session prints it, in a form its \"How to cite\" section gives: one of the candidate's lines, a short run of them, or a few code lines.")),
                    ("comment", S.String()),
                ]))),
            ]), "One entry per rubric dimension, in rubric order.")),
            ("strengths", S.Array(strength, "Strongest first.")),
            ("focusAreas", S.Array(focus, "Most important first.")),
            ("timeline", S.Array(S.Object([
                ("minute", S.Number()),
                ("phase", S.Enumeration(phases)),
                ("event", S.String()),
            ]))),
            ("optimalSolution", S.Object([
                ("name", S.String()),
                ("idea", S.String()),
                ("timeComplexity", S.String()),
                ("spaceComplexity", S.String()),
                ("explanation", S.String()),
                ("code", S.String(format == SessionFormat.Coding
                    ? "Complete solution in the interview language, using the given signature."
                    : format == SessionFormat.Build
                        ? "The classes that carry the design's main decision, in the interview language: short, not the whole project."
                        : "Empty: there is no code.")),
                ("comparedToCandidate", S.String()),
            ])),
        ]);
    }

    // MARK: - Lenient decoding

    /// Reads the report model's reply or a saved `report.json`.
    internal static Report Read(JSONValue root)
    {
        var log = new RepairLog();
        var r = new LenientReader(root, log);

        var entries = r.Objects("dimensions", d =>
        {
            var dimension = d.RequiredEnumerationMatch<RubricDimension>("dimension");
            var assessment = new DimensionAssessment(
                dimension: dimension.Value, signal: d.RequiredEnumeration<HireSignal>("signal"),
                score: d.Double("score") is { } score ? (int)Math.Round(score, MidpointRounding.AwayFromZero) : null,
                summary: d.String("summary"),
                evidence: d.Objects("evidence", e =>
                {
                    // A fresh reply cites and has no quote yet (`Citing` fills it); a saved report has both; one from before
                    // citations has only its quote.
                    var quote = e.OptionalString("quote") ?? "";
                    var cite = e.OptionalString("cite");
                    if (quote.Trim().Length == 0 && (cite ?? "").Trim().Length == 0) throw new SchemaMismatch(e.At("cite"), "missing");
                    return new EvidenceQuote(minute: e.Double("minute"), quote: quote, comment: e.String("comment"), cite: cite);
                }));
            return new DimensionEntry(assessment, dimension.Exact, d.Path);
        });
        var dimensions = OnePerDimension(entries, log);

        HireSignal overall;
        try
        {
            overall = r.RequiredEnumeration<HireSignal>("overall");
        }
        catch (SchemaMismatch failure)
        {
            // Nothing at all to judge the interview by: this isn't a report.
            if (OverallOf(dimensions.Select(d => d.Signal).ToList()) is not { } derived)
                throw new SchemaMismatch(failure.Path, $"{failure.Problem}, and no readable dimension to derive it from");
            log.Add(DecodingRepair.KindType.Defaulted, "overall",
                $"{failure.Problem}; read as {RawEnum.Of(derived)}, the median of the dimension signals");
            overall = derived;
        }

        // A verdict with nothing behind it is not a report: kept, it would stand for good in place of one that could be written
        // again (the app offers that only without a report). A model that never saw the schema guesses the field names
        // ("summary", "assessments") and gets exactly this; either a dimension or a headline is enough to keep it.
        var headline = r.String("headline");
        if (dimensions.Count == 0 && headline.Trim().Length == 0)
        {
            throw new SchemaMismatch("", "no readable dimension and no headline (the answer's fields: "
                + string.Join(", ", r.Fields.Keys.Order(StringComparer.Ordinal)) + ")");
        }

        var report = new Report(
            overall: overall, headline: headline, dimensions: dimensions,
            strengths: Insights(r, key: "strengths", older: "wentWell"),
            focusAreas: Insights(r, key: "focusAreas", older: "toWorkOn"),
            timeline: r.Objects("timeline", t =>
            {
                if (t.Double("minute") is not { } minute) throw new SchemaMismatch(t.At("minute"), "missing");
                return new TimelineEntry(minute, t.RequiredEnumeration<Phase>("phase"), t.RequiredString("event"));
            }),
            optimalSolution: r.Object("optimalSolution", () => OptimalSolutionType.Empty, o =>
                new OptimalSolutionType(
                    name: o.String("name"), idea: o.String("idea"), timeComplexity: o.String("timeComplexity"),
                    spaceComplexity: o.String("spaceComplexity"), explanation: o.String("explanation"), code: o.String("code"),
                    comparedToCandidate: o.String("comparedToCandidate"))));
        report.DecodingRepairs = [.. r.SavedRepairs(), .. log.Repairs];
        // The app's own record, never the model's: read only when it is there.
        if (r.Fields.ContainsKey("quoteCheck"))
        {
            report.QuoteCheck = r.Object<QuoteCheckType?>("quoteCheck", () => null, o =>
                new QuoteCheckType(
                    @checked: o.Int("checked", 0), dropped: o.Int("dropped", 0),
                    dimensionsWithoutQuote: o.Strings("dimensionsWithoutQuote").Select(RawEnum.Parse<RubricDimension>)
                        .OfType<RubricDimension>().ToList()));
        }
        return report;
    }

    /// Reads a report through `Read` and writes it in Swift's field order, `decodingRepairs` only when not empty.
    public sealed class Coding : JsonConverter<Report>
    {
        public override Report Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            Report.Read(new JSONValue.Coding().Read(ref reader, typeof(JSONValue), options));

        public override void Write(Utf8JsonWriter writer, Report value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            Notebook.Coding.Field(writer, "overall", value.Overall, options);
            Notebook.Coding.Field(writer, "headline", value.Headline, options);
            Notebook.Coding.Field(writer, "dimensions", value.Dimensions, options);
            Notebook.Coding.Field(writer, "strengths", value.Strengths, options);
            Notebook.Coding.Field(writer, "focusAreas", value.FocusAreas, options);
            Notebook.Coding.Field(writer, "timeline", value.Timeline, options);
            Notebook.Coding.Field(writer, "optimalSolution", value.OptimalSolution, options);
            if (value.DecodingRepairs.Count > 0) Notebook.Coding.Field(writer, "decodingRepairs", value.DecodingRepairs, options);
            if (value.QuoteCheck is { } check) Notebook.Coding.Field(writer, "quoteCheck", check, options);
            writer.WriteEndObject();
        }
    }

    /// The new list, or, for a report written before it existed, the older list of plain lines.
    private static List<Insight> Insights(LenientReader r, string key, string older)
    {
        if (!r.Fields.ContainsKey(key)) return r.Strings(older).Select(s => new Insight(title: s)).ToList();
        return r.Objects(key, o =>
            new Insight(
                title: o.RequiredString("title"), detail: o.String("detail"), dimension: o.OptionalEnumeration<RubricDimension>("dimension"),
                minute: o.Double("minute"), nextTime: o.OptionalString("nextTime")));
    }

    /// One dimension entry as read, before duplicates are resolved. `Exact`: the model wrote the dimension's own name, not a near
    /// miss mapped onto it.
    private sealed record DimensionEntry(DimensionAssessment Assessment, bool Exact, string Path);

    /// At most one entry per dimension, in the model's order: the report shows one row each. When a near miss maps onto a
    /// dimension the model also wrote by its own name ("edge cases" beside "testing"), the exact entry is the one the model meant
    /// for that row, so it is kept wherever it comes; otherwise the first one is.
    private static List<DimensionAssessment> OnePerDimension(List<DimensionEntry> entries, RepairLog log)
    {
        var kept = new Dictionary<RubricDimension, int>();
        for (var index = 0; index < entries.Count; index++)
        {
            var dimension = entries[index].Assessment.Dimension;
            if (kept.TryGetValue(dimension, out var current))
            {
                if (entries[index].Exact && !entries[current].Exact) kept[dimension] = index;
            }
            else
            {
                kept[dimension] = index;
            }
        }
        for (var index = 0; index < entries.Count; index++)
        {
            var dimension = entries[index].Assessment.Dimension;
            if (!kept.TryGetValue(dimension, out var keeper) || keeper == index) continue;
            log.Add(DecodingRepair.KindType.Dropped, entries[index].Path,
                $"a second entry for {RawEnum.Of(dimension)}; {entries[keeper].Path} was kept");
        }
        return Enumerable.Range(0, entries.Count).Where(i => kept[entries[i].Assessment.Dimension] == i)
            .Select(i => entries[i].Assessment).ToList();
    }

    /// The median signal, the lower of the two middle ones for an even count: a cautious summary of the model's own per-dimension
    /// judgments. Null without any. (Swift's `overall(from:)`; C# can't name it like the property.)
    internal static HireSignal? OverallOf(List<HireSignal> signals)
    {
        if (signals.Count == 0) return null;
        var sorted = signals.OrderBy(s => (int)s).ToList();
        return sorted[(sorted.Count - 1) / 2];
    }
}

public static class ReportExtensions
{
    extension(Report.HireSignal signal)
    {
        /// Where a signal sits on the 1 to 5 scale, for a reply with no score.
        public int ScoreOutOfFive => signal switch
        {
            Report.HireSignal.StrongNoHire or Report.HireSignal.NoHire => 1,
            Report.HireSignal.LeanNoHire => 2,
            Report.HireSignal.LeanHire => 3,
            Report.HireSignal.Hire => 4,
            Report.HireSignal.StrongHire => 5,
            _ => throw new ArgumentOutOfRangeException(nameof(signal)),
        };

        public string DisplayName => signal switch
        {
            Report.HireSignal.StrongNoHire => "Strong no hire",
            Report.HireSignal.NoHire => "No hire",
            Report.HireSignal.LeanNoHire => "Lean no hire",
            Report.HireSignal.LeanHire => "Lean hire",
            Report.HireSignal.Hire => "Hire",
            Report.HireSignal.StrongHire => "Strong hire",
            _ => throw new ArgumentOutOfRangeException(nameof(signal)),
        };
    }
}
