import Foundation

/// The post-interview write-up, produced by Claude Opus 5.5
/// with structured output and shown in the app.
///
/// The report is the product's output, so decoding is lenient (`LenientReader`): a bad
/// dimension or timeline entry is dropped, near-miss values are mapped, missing text is
/// left empty, and an unreadable `overall` is derived from the dimension signals. A reply is
/// rejected only when there is no verdict (no readable `overall` and no dimension to derive it
/// from) or nothing behind it (no readable dimension and no headline). What was repaired is in
/// `decodingRepairs`.
public struct Report: Codable, Sendable, Hashable {
    public var overall: HireSignal
    /// One or two sentences a hiring committee would read first.
    public var headline: String
    /// At most one per rubric dimension, in the order the model wrote them.
    public var dimensions: [DimensionAssessment]
    /// What they did well, strongest first.
    public var strengths: [Insight]
    /// Where the next hour of practice pays most, most important first.
    public var focusAreas: [Insight]
    public var timeline: [TimelineEntry]
    public var optimalSolution: OptimalSolution
    /// What lenient decoding changed to read the model's reply. Empty for a reply that matched
    /// the schema; saved in `report.json` only when not empty.
    public var decodingRepairs: [DecodingRepair]
    /// What resolving the evidence's citations found (`citing`); nil on a report from before
    /// quotes were checked, which shows its quotes as it always did.
    public var quoteCheck: QuoteCheck?

    public init(
        overall: HireSignal, headline: String, dimensions: [DimensionAssessment], strengths: [Insight],
        focusAreas: [Insight], timeline: [TimelineEntry], optimalSolution: OptimalSolution,
        decodingRepairs: [DecodingRepair] = [], quoteCheck: QuoteCheck? = nil
    ) {
        self.quoteCheck = quoteCheck
        self.overall = overall; self.headline = headline; self.dimensions = dimensions; self.strengths = strengths
        self.focusAreas = focusAreas; self.timeline = timeline; self.optimalSolution = optimalSolution
        self.decodingRepairs = decodingRepairs
    }

    /// One line per strength, for plain text and the CLI.
    public var wentWell: [String] { strengths.map(\.plainText) }
    /// One line per focus area, for plain text and the CLI.
    public var toWorkOn: [String] { focusAreas.map(\.plainText) }

    /// The dimensions on a fixed order, so a person's radar keeps its shape from one session to
    /// the next whatever order the model wrote them in.
    public func dimensionsInRubricOrder(for format: SessionFormat, round: DesignRound = .hld) -> [DimensionAssessment] {
        let order = RubricDimension.dimensions(for: format, round: round)
        return order.compactMap { d in dimensions.first { $0.dimension == d } }
            + dimensions.filter { !order.contains($0.dimension) }
    }

    /// The highest-scoring dimension; the first in rubric order on a tie. Nil when every score
    /// is the same: nothing stands out, and saying otherwise would be made up.
    public func strongest(for format: SessionFormat, round: DesignRound = .hld) -> DimensionAssessment? {
        standout(for: format, round: round, highest: true)
    }
    public func weakest(for format: SessionFormat, round: DesignRound = .hld) -> DimensionAssessment? {
        standout(for: format, round: round, highest: false)
    }

    private func standout(for format: SessionFormat, round: DesignRound, highest: Bool) -> DimensionAssessment? {
        let rows = dimensionsInRubricOrder(for: format, round: round)
        guard let low = rows.map(\.score).min(), let high = rows.map(\.score).max(), low != high else { return nil }
        return rows.first { $0.score == (highest ? high : low) }
    }

    public enum HireSignal: String, Codable, Sendable, Hashable, CaseIterable {
        case strongNoHire, noHire, leanNoHire, leanHire, hire, strongHire

        /// Where a signal sits on the 1 to 5 scale, for a reply with no score.
        public var scoreOutOfFive: Int {
            switch self {
            case .strongNoHire, .noHire: 1
            case .leanNoHire: 2
            case .leanHire: 3
            case .hire: 4
            case .strongHire: 5
            }
        }

        public var displayName: String {
            switch self {
            case .strongNoHire: "Strong no hire"
            case .noHire: "No hire"
            case .leanNoHire: "Lean no hire"
            case .leanHire: "Lean hire"
            case .hire: "Hire"
            case .strongHire: "Strong hire"
            }
        }
    }

    public struct DimensionAssessment: Codable, Sendable, Hashable {
        public var dimension: RubricDimension
        public var signal: HireSignal
        /// 1 to 5 (`scoreMeanings`): what the radar and the skill rows draw.
        public var score: Int
        public var summary: String
        public var evidence: [EvidenceQuote]
        public init(dimension: RubricDimension, signal: HireSignal, score: Int? = nil, summary: String, evidence: [EvidenceQuote]) {
            self.dimension = dimension; self.signal = signal; self.score = Report.clampedScore(score ?? signal.scoreOutOfFive)
            self.summary = summary; self.evidence = evidence
        }
    }

    /// A strength or something to work on, specific enough to act on.
    public struct Insight: Codable, Sendable, Hashable {
        /// Two to six words: "Sized the cache from the read rate".
        public var title: String
        /// One or two sentences on what happened, and why it matters.
        public var detail: String
        public var dimension: RubricDimension?
        /// Minutes since the start, when it was one moment.
        public var minute: Double?
        /// For a focus area: the one thing to do next time.
        public var nextTime: String?

        public init(title: String, detail: String = "", dimension: RubricDimension? = nil, minute: Double? = nil, nextTime: String? = nil) {
            self.title = title; self.detail = detail; self.dimension = dimension; self.minute = minute; self.nextTime = nextTime
        }

        var plainText: String {
            [title, detail, nextTime.map { "Next time: \($0)" }].compactMap { $0?.trimmed }.filter { !$0.isEmpty }.joined(separator: ". ")
                .replacingOccurrences(of: "..", with: ".")
        }
    }

    static func clampedScore(_ score: Int) -> Int { min(max(score, 1), 5) }

    public struct EvidenceQuote: Codable, Sendable, Hashable {
        /// Minutes since the start, if the moment is known: set from what the citation names.
        public var minute: Double?
        /// The words, copied by the app from what `cite` names (`SessionIndex`). A report from
        /// before citations has the model's own quote here and no `cite`.
        public var quote: String
        /// Why it matters for this dimension.
        public var comment: String
        /// The id the report model cited: a transcript line ("T14"), a short run of one speaker's
        /// lines ("T14-T16") or a few code lines ("C2:14-18"). Kept so it can be checked again.
        public var cite: String?
        public init(minute: Double?, quote: String, comment: String, cite: String? = nil) {
            self.minute = minute; self.quote = quote; self.comment = comment; self.cite = cite
        }
    }

    public struct TimelineEntry: Codable, Sendable, Hashable {
        public var minute: Double
        public var phase: Phase
        public var event: String
        public init(minute: Double, phase: Phase, event: String) { self.minute = minute; self.phase = phase; self.event = event }
    }

    public struct OptimalSolution: Codable, Sendable, Hashable {
        public var name: String
        public var idea: String
        public var timeComplexity: String
        public var spaceComplexity: String
        /// Step-by-step explanation a candidate can learn from.
        public var explanation: String
        /// Reference code in the candidate's interview language.
        public var code: String
        /// How the candidate's final solution compares.
        public var comparedToCandidate: String
        public init(
            name: String, idea: String, timeComplexity: String, spaceComplexity: String, explanation: String,
            code: String, comparedToCandidate: String
        ) {
            self.name = name; self.idea = idea; self.timeComplexity = timeComplexity
            self.spaceComplexity = spaceComplexity; self.explanation = explanation; self.code = code
            self.comparedToCandidate = comparedToCandidate
        }

        static let empty = OptimalSolution(
            name: "", idea: "", timeComplexity: "", spaceComplexity: "", explanation: "", code: "", comparedToCandidate: "")
    }

    /// The schema for a coding interview's report.
    public static let schema: JSONValue = schema(for: .coding)

    /// The report's schema: the same shape for every format, with that format's dimensions.
    public static func schema(for format: SessionFormat, round: DesignRound = .hld) -> JSONValue {
        let signals = HireSignal.allCases.map(\.rawValue)
        let phases = Phase.allCases.filter { $0 != .notStarted && $0 != .ended }.map(\.rawValue)
        let dimensions = RubricDimension.dimensions(for: format, round: round).map(\.rawValue)
        let title = Schema.string("Two to six words, specific to this session.")
        let detail = Schema.string("One or two sentences: what happened and why it matters.")
        let dimension = Schema.enumeration(dimensions)
        let minute = Schema.nullable(Schema.number("Minutes since the start, when it was one moment."))
        let strength = Schema.object(["title": title, "detail": detail, "dimension": dimension, "minute": minute])
        let focus = Schema.object([
            "title": title, "detail": detail, "dimension": dimension, "minute": minute,
            "nextTime": Schema.string("The one concrete thing to do differently next time."),
        ])
        return Schema.object([
            "overall": Schema.enumeration(signals),
            "headline": Schema.string("One or two sentences a hiring committee reads first."),
            "dimensions": Schema.array(Schema.object([
                "dimension": Schema.enumeration(dimensions),
                "signal": Schema.enumeration(signals),
                "score": Schema.integer("1 to 5, as the prompt defines the scale."),
                "summary": Schema.string(),
                "evidence": Schema.array(Schema.object([
                    "cite": Schema.string(
                        "One id as the session prints it, in a form its \"How to cite\" section gives: one of the candidate's lines, a short run of them, or a few code lines."),
                    "comment": Schema.string(),
                ])),
            ]), "One entry per rubric dimension, in rubric order."),
            "strengths": Schema.array(strength, "Strongest first."),
            "focusAreas": Schema.array(focus, "Most important first."),
            "timeline": Schema.array(Schema.object([
                "minute": Schema.number(),
                "phase": Schema.enumeration(phases),
                "event": Schema.string(),
            ])),
            "optimalSolution": Schema.object([
                "name": Schema.string(),
                "idea": Schema.string(),
                "timeComplexity": Schema.string(),
                "spaceComplexity": Schema.string(),
                "explanation": Schema.string(),
                "code": Schema.string(format == .coding
                    ? "Complete solution in the interview language, using the given signature."
                    : format == .build ? "The classes that carry the design's main decision, in the interview language: short, not the whole project."
                    : "Empty: there is no code."),
                "comparedToCandidate": Schema.string(),
            ]),
        ])
    }
}

// MARK: - Lenient decoding

extension Report {
    private enum CodingKeys: String, CodingKey {
        case overall, headline, dimensions, strengths, focusAreas, timeline, optimalSolution, decodingRepairs, quoteCheck
    }

    /// Reads the report model's reply or a saved `report.json`.
    public init(from decoder: any Decoder) throws {
        let log = RepairLog()
        let r = try LenientReader(root: JSONValue(from: decoder), log: log)

        let entries = r.objects("dimensions") { d -> DimensionEntry in
            let dimension: (value: RubricDimension, exact: Bool) = try d.requiredEnumerationMatch("dimension")
            let assessment = DimensionAssessment(
                dimension: dimension.value, signal: try d.requiredEnumeration("signal"),
                score: d.double("score").map { Int($0.rounded()) }, summary: d.string("summary"),
                evidence: d.objects("evidence") { e in
                    // A fresh reply cites and has no quote yet (`citing` fills it); a saved report has
                    // both; one from before citations has only its quote.
                    let quote = e.optionalString("quote") ?? ""
                    let cite = e.optionalString("cite")
                    guard !quote.trimmed.isEmpty || !(cite ?? "").trimmed.isEmpty else {
                        throw SchemaMismatch(path: e.at("cite"), problem: "missing")
                    }
                    return EvidenceQuote(minute: e.double("minute"), quote: quote, comment: e.string("comment"), cite: cite)
                })
            return DimensionEntry(assessment: assessment, exact: dimension.exact, path: d.path)
        }
        let dimensions = Self.onePerDimension(entries, log: log)

        let overall: HireSignal
        do {
            overall = try r.requiredEnumeration("overall")
        } catch let failure as SchemaMismatch {
            // Nothing at all to judge the interview by: this isn't a report.
            guard let derived = Self.overall(from: dimensions.map(\.signal)) else {
                throw SchemaMismatch(path: failure.path, problem: "\(failure.problem), and no readable dimension to derive it from")
            }
            log.add(.defaulted, "overall", "\(failure.problem); read as \(derived.rawValue), the median of the dimension signals")
            overall = derived
        }

        // A verdict with nothing behind it is not a report: kept, it would stand for good in
        // place of one that could be written again (the app offers that only without a report).
        // A model that never saw the schema guesses the field names ("summary", "assessments")
        // and gets exactly this; either a dimension or a headline is enough to keep it.
        let headline = r.string("headline")
        guard !dimensions.isEmpty || !headline.trimmed.isEmpty else {
            throw SchemaMismatch(
                path: "", problem: "no readable dimension and no headline (the answer's fields: "
                    + r.fields.keys.sorted().joined(separator: ", ") + ")")
        }

        self.init(
            overall: overall, headline: headline, dimensions: dimensions,
            strengths: Self.insights(r, key: "strengths", older: "wentWell"),
            focusAreas: Self.insights(r, key: "focusAreas", older: "toWorkOn"),
            timeline: r.objects("timeline") { t in
                guard let minute = t.double("minute") else { throw SchemaMismatch(path: t.at("minute"), problem: "missing") }
                return TimelineEntry(minute: minute, phase: try t.requiredEnumeration("phase"), event: try t.requiredString("event"))
            },
            optimalSolution: r.object("optimalSolution", default: .empty) { o in
                OptimalSolution(
                    name: o.string("name"), idea: o.string("idea"), timeComplexity: o.string("timeComplexity"),
                    spaceComplexity: o.string("spaceComplexity"), explanation: o.string("explanation"), code: o.string("code"),
                    comparedToCandidate: o.string("comparedToCandidate"))
            })
        decodingRepairs = r.savedRepairs() + log.repairs
        // The app's own record, never the model's: read only when it is there.
        if r.fields["quoteCheck"] != nil {
            quoteCheck = r.object("quoteCheck", default: nil) { o in
                QuoteCheck(
                    checked: o.int("checked", default: 0), dropped: o.int("dropped", default: 0),
                    dimensionsWithoutQuote: o.strings("dimensionsWithoutQuote").compactMap(RubricDimension.init(rawValue:)))
            }
        }
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(overall, forKey: .overall)
        try c.encode(headline, forKey: .headline)
        try c.encode(dimensions, forKey: .dimensions)
        try c.encode(strengths, forKey: .strengths)
        try c.encode(focusAreas, forKey: .focusAreas)
        try c.encode(timeline, forKey: .timeline)
        try c.encode(optimalSolution, forKey: .optimalSolution)
        if !decodingRepairs.isEmpty { try c.encode(decodingRepairs, forKey: .decodingRepairs) }
        try c.encodeIfPresent(quoteCheck, forKey: .quoteCheck)
    }

    /// The new list, or, for a report written before it existed, the older list of plain lines.
    private static func insights(_ r: LenientReader, key: String, older: String) -> [Insight] {
        guard r.fields[key] != nil else { return r.strings(older).map { Insight(title: $0) } }
        return r.objects(key) { o in
            Insight(
                title: try o.requiredString("title"), detail: o.string("detail"), dimension: o.optionalEnumeration("dimension"),
                minute: o.double("minute"), nextTime: o.optionalString("nextTime"))
        }
    }

    /// One dimension entry as read, before duplicates are resolved.
    private struct DimensionEntry {
        var assessment: DimensionAssessment
        /// The model wrote the dimension's own name, not a near miss mapped onto it.
        var exact: Bool
        var path: String
    }

    /// At most one entry per dimension, in the model's order: the report shows one row each.
    /// When a near miss maps onto a dimension the model also wrote by its own name ("edge
    /// cases" beside "testing"), the exact entry is the one the model meant for that row, so it
    /// is kept wherever it comes; otherwise the first one is.
    private static func onePerDimension(_ entries: [DimensionEntry], log: RepairLog) -> [DimensionAssessment] {
        var kept: [RubricDimension: Int] = [:]
        for (index, entry) in entries.enumerated() {
            let dimension = entry.assessment.dimension
            if let current = kept[dimension] {
                if entry.exact && !entries[current].exact { kept[dimension] = index }
            } else {
                kept[dimension] = index
            }
        }
        for (index, entry) in entries.enumerated() {
            let dimension = entry.assessment.dimension
            guard let keeper = kept[dimension], keeper != index else { continue }
            log.add(.dropped, entry.path, "a second entry for \(dimension.rawValue); \(entries[keeper].path) was kept")
        }
        return entries.indices.filter { kept[entries[$0].assessment.dimension] == $0 }.map { entries[$0].assessment }
    }

    /// The median signal, the lower of the two middle ones for an even count: a cautious
    /// summary of the model's own per-dimension judgments. Nil without any.
    static func overall(from signals: [HireSignal]) -> HireSignal? {
        guard !signals.isEmpty else { return nil }
        let rank = Dictionary(uniqueKeysWithValues: HireSignal.allCases.enumerated().map { ($1, $0) })
        let sorted = signals.sorted { rank[$0]! < rank[$1]! }
        return sorted[(sorted.count - 1) / 2]
    }
}
