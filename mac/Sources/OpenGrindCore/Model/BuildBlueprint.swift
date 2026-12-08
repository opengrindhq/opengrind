import Foundation

/// How a low-level design round runs. The raw values are the words used in page JSON, build.yaml,
/// attempt.format and c_stats.build_format.
public enum BuildFormat: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case classic, machineCoding = "machine-coding", implementation

    public var id: String { rawValue }

    /// The bit of this format in `question.formats`.
    public var bit: Int {
        switch self {
        case .classic: 1
        case .machineCoding: 2
        case .implementation: 4
        }
    }

    /// The formats set in `question.formats`; none for a question that isn't converted.
    public static func formats(bits: Int?) -> [BuildFormat] {
        guard let bits else { return [] }
        return allCases.filter { bits & $0.bit != 0 }
    }

    public var title: String {
        switch self {
        case .classic: "Classic LLD"
        case .machineCoding: "Machine coding"
        case .implementation: "Implementation"
        }
    }

    public var minutes: Double {
        switch self {
        case .classic, .implementation: 60
        case .machineCoding: 120
        }
    }

    /// In Classic LLD the design and the talk decide, and passing tests is not part of the verdict.
    public var testsJudge: Bool { self != .classic }
}

public struct BuildScenario: Codable, Sendable, Hashable {
    public var opener: String
    public var brief: String
    public init(opener: String, brief: String) { self.opener = opener; self.brief = brief }
}

public struct BuildRequirement: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var stage: String
    public var text: String
    public var ask: String
    public var answer: String
    public var volunteer: Bool?
    public init(id: String, stage: String, text: String, ask: String, answer: String, volunteer: Bool? = nil) {
        self.id = id; self.stage = stage; self.text = text; self.ask = ask; self.answer = answer; self.volunteer = volunteer
    }
}

public struct BuildStage: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var goal: String
    /// Pacing only, keyed by the format word.
    public var minutes: [String: Double]?
    public init(id: String, title: String, goal: String, minutes: [String: Double]? = nil) {
        self.id = id; self.title = title; self.goal = goal; self.minutes = minutes
    }
}

public struct BuildTwist: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var say: String
    public var listenFor: [String]
    /// The stage that builds this twist, if any.
    public var stage: String?
    public init(id: String, say: String, listenFor: [String], stage: String? = nil) {
        self.id = id; self.say = say; self.listenFor = listenFor; self.stage = stage
    }
}

/// The reference design in one paragraph. The solution itself is the chapter; the old classes, flows and
/// choices are gone, and a field this version doesn't read is ignored, so an older page still decodes.
public struct BuildDesign: Codable, Sendable, Hashable {
    public var overview: String
    public init(overview: String) { self.overview = overview }
}

/// A Build question's solution as a chapter to read: for each format the question offers, its parts in
/// order, each finished HTML from the build. The client adds only the stylesheet and which code language to show.
public struct BuildChapter: Codable, Sendable, Hashable {
    public struct Part: Codable, Sendable, Hashable, Identifiable {
        /// The part's word: checks, clarify, classes, diagram, flows, and so on.
        public var part: String
        public var title: String
        public var html: String
        public var id: String { part }
        public init(part: String, title: String, html: String) { self.part = part; self.title = title; self.html = html }
    }

    public struct Format: Codable, Sendable, Hashable {
        public var parts: [Part]
        public init(parts: [Part]) { self.parts = parts }
    }

    /// Format word -> its parts. A format word this version doesn't know is kept here but never offered.
    public var formats: [String: Format]

    public init(formats: [String: Format]) { self.formats = formats }

    public init(_ parts: [BuildFormat: [Part]]) {
        formats = Dictionary(uniqueKeysWithValues: parts.map { ($0.key.rawValue, Format(parts: $0.value)) })
    }

    public init(from decoder: any Decoder) throws {
        formats = try decoder.singleValueContainer().decode([String: Format].self)
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.singleValueContainer()
        try c.encode(formats)
    }

    /// The parts this format shows, checks first as the build wrote them; empty when the chapter has none for it.
    public func parts(for format: BuildFormat) -> [Part] { formats[format.rawValue]?.parts ?? [] }

    /// The formats with something to read, in the usual order.
    public var offered: [BuildFormat] { BuildFormat.allCases.filter { !parts(for: $0).isEmpty } }

    /// The format to show: the one wanted when the chapter has it, else the first it has.
    public func format(preferring wanted: BuildFormat?) -> BuildFormat? {
        if let wanted, offered.contains(wanted) { return wanted }
        return offered.first
    }

    /// The reference languages a chapter's code comes in (each `pre.code` names one).
    public static let codeLanguages = ["java", "python"]

    /// The language whose code a reader sees: theirs when the reference has it, otherwise Python.
    public static func codeLanguage(for reader: String) -> String {
        codeLanguages.contains(reader) ? reader : "python"
    }
}

/// One question's blueprint: every format presents this same material differently.
public struct BuildBlueprint: Codable, Sendable, Hashable {
    public var formats: [BuildFormat]
    public var scenario: BuildScenario
    public var requirements: [BuildRequirement]
    public var stages: [BuildStage]
    public var twists: [BuildTwist]
    public var design: BuildDesign
    /// Method name -> the stage it arrives in, from the signature's methods.
    public var methodStages: [String: String]
    /// Method name -> the sentence the spec shows for it.
    public var methodNotes: [String: String]
    /// The reference design's code: language word -> relative path -> text.
    public var reference: [String: [String: String]]
    /// The solution as a chapter; nil for a question with no solution yet.
    public var chapter: BuildChapter?
    /// What Interview and Learn read; nil for a question that has neither.
    public var dossier: BuildDossier?

    public init(
        formats: [BuildFormat], scenario: BuildScenario, requirements: [BuildRequirement], stages: [BuildStage],
        twists: [BuildTwist], design: BuildDesign, methodStages: [String: String], methodNotes: [String: String] = [:],
        reference: [String: [String: String]] = [:], chapter: BuildChapter? = nil, dossier: BuildDossier? = nil
    ) {
        self.formats = formats; self.scenario = scenario; self.requirements = requirements; self.stages = stages
        self.twists = twists; self.design = design; self.methodStages = methodStages
        self.methodNotes = methodNotes; self.reference = reference; self.chapter = chapter; self.dossier = dossier
    }

    private enum CodingKeys: String, CodingKey {
        case formats, scenario, requirements, stages, twists, design, methodStages, methodNotes, reference, chapter, dossier
    }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        // A format this version doesn't know is dropped, never fatal: a newer catalog must not lose the question.
        formats = try c.decode([String].self, forKey: .formats).compactMap(BuildFormat.init(rawValue:))
        scenario = try c.decode(BuildScenario.self, forKey: .scenario)
        requirements = try c.decode([BuildRequirement].self, forKey: .requirements)
        stages = try c.decode([BuildStage].self, forKey: .stages)
        twists = try c.decode([BuildTwist].self, forKey: .twists)
        design = try c.decode(BuildDesign.self, forKey: .design)
        methodStages = try c.decodeIfPresent([String: String].self, forKey: .methodStages) ?? [:]
        methodNotes = try c.decodeIfPresent([String: String].self, forKey: .methodNotes) ?? [:]
        reference = try c.decodeIfPresent([String: [String: String]].self, forKey: .reference) ?? [:]
        chapter = try c.decodeIfPresent(BuildChapter.self, forKey: .chapter)
        // A dossier this version can't read only closes Interview and Learn; Practice still opens.
        dossier = (try? c.decodeIfPresent(BuildDossier.self, forKey: .dossier)) ?? nil
    }

    /// The chapter's parts for a format, or none when this question has no chapter for it.
    public func chapterParts(for format: BuildFormat) -> [BuildChapter.Part] { chapter?.parts(for: format) ?? [] }

    /// Stages no twist names.
    public var mainStages: [BuildStage] {
        let twisted = Set(twists.compactMap(\.stage))
        return stages.filter { !twisted.contains($0.id) }
    }

    /// The stages a twist names, in stage order.
    public var twistStages: [BuildStage] {
        let twisted = Set(twists.compactMap(\.stage))
        return stages.filter { twisted.contains($0.id) }
    }

    /// The live change of a machine coding round: the first twist that has a stage to build.
    public var liveChange: BuildTwist? { twists.first { $0.stage != nil } }

    /// The stage and every stage before it, in order. Empty for a stage that doesn't exist.
    public func stageIDs(through stage: String) -> [String] {
        guard let last = stages.firstIndex(where: { $0.id == stage }) else { return [] }
        return stages[...last].map(\.id)
    }
}

extension ProblemDossier {
    /// A copy whose signature has only the methods of stages up to and including `stage`, and whose tests and
    /// examples are those stages' own. Nil means every main stage.
    ///
    /// Every harness refuses to start when a method the signature names is missing (C++ can't even compile the
    /// method table), so a method the candidate hasn't reached must not be in the signature.
    public func forBuildStage(through stage: String?) -> ProblemDossier {
        guard let build, case .design(var design) = signature else { return self }
        let allowed = Set(stage.map(build.stageIDs(through:)) ?? build.mainStages.map(\.id))
        design.methods = design.methods.filter { method in build.methodStages[method.name].map(allowed.contains) ?? true }
        var narrowed = self
        narrowed.signature = .design(design)
        let kept = tests.filter { test in test.stage.map(allowed.contains) ?? true }
        // Main stages first: a twist that never returns stops the run, and every test after it comes back as not run.
        let main = Set(build.mainStages.map(\.id))
        narrowed.tests = kept.filter { test in test.stage.map(main.contains) ?? true } + kept.filter { test in test.stage.map { !main.contains($0) } ?? false }
        narrowed.examples = examples.filter { example in example.stage.map(allowed.contains) ?? true }
        return narrowed
    }
}

public struct BuildStageTally: Codable, Sendable, Hashable {
    public var stage: String
    public var passed: Int
    public var total: Int
    public init(stage: String, passed: Int, total: Int) { self.stage = stage; self.passed = passed; self.total = total }
}

extension RunResult {
    /// The run's cases grouped by stage, in blueprint order. Pass the dossier the run used.
    public func stageTallies(in dossier: ProblemDossier) -> [BuildStageTally] {
        let stageOfTest = Dictionary(dossier.tests.compactMap { test in test.stage.map { (test.id, $0) } }, uniquingKeysWith: { first, _ in first })
        var tallies: [String: BuildStageTally] = [:]
        for result in testedCases {
            guard let stage = stageOfTest[result.testID] else { continue }
            var tally = tallies[stage] ?? BuildStageTally(stage: stage, passed: 0, total: 0)
            tally.total += 1
            if result.passed { tally.passed += 1 }
            tallies[stage] = tally
        }
        let order = dossier.build?.stages.map(\.id) ?? []
        return order.compactMap { tallies[$0] }
    }
}
