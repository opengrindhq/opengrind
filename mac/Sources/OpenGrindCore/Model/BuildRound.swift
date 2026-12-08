import Foundation

/// A Build question's `dossier.yaml`, as the build publishes it: what Interview and Learn need beyond the
/// blueprint and the chapter. `referenceDesign` is the chapter as plain text for each format; only the second interviewer
/// and the report read it.
public struct BuildDossier: Codable, Sendable, Hashable {
    public struct Entity: Codable, Sendable, Hashable {
        /// A class of the reference.
        public var className: String
        public var responsibility: String
        /// A good design may fold it into another class.
        public var optional: Bool?
        private enum CodingKeys: String, CodingKey { case className = "class", responsibility, optional }
        public init(className: String, responsibility: String, optional: Bool? = nil) {
            self.className = className; self.responsibility = responsibility; self.optional = optional
        }
    }

    public struct Approach: Codable, Sendable, Hashable {
        public var id: String
        public var name: String
        public var idea: String
        public var keyInsight: String
        public var strong: Bool?
        public var commonMistakes: [String]?
        public init(id: String, name: String, idea: String, keyInsight: String, strong: Bool? = nil, commonMistakes: [String]? = nil) {
            self.id = id; self.name = name; self.idea = idea; self.keyInsight = keyInsight; self.strong = strong; self.commonMistakes = commonMistakes
        }
    }

    public var clarifications: [Clarification]
    public var entities: [Entity]
    public var approaches: [Approach]
    public var wrongApproaches: [WrongApproach]
    public var hints: [Hint]
    public var deepDives: [BuildQuestion]
    public var followUps: [BuildQuestion]
    public var rubric: [RubricItem]
    public var neverReveal: [String]
    public var interviewerNotes: String
    public var teaching: TeachingNotes?
    /// Words for held-back phrases.
    public var safeWords: [SafeWord]? = nil
    /// Format word -> the chapter of that format as plain text.
    public var referenceDesign: [String: String]?

    public init(
        clarifications: [Clarification], entities: [Entity], approaches: [Approach], wrongApproaches: [WrongApproach], hints: [Hint],
        deepDives: [BuildQuestion], followUps: [BuildQuestion], rubric: [RubricItem], neverReveal: [String], interviewerNotes: String,
        teaching: TeachingNotes? = nil, referenceDesign: [String: String]? = nil
    ) {
        self.clarifications = clarifications; self.entities = entities; self.approaches = approaches; self.wrongApproaches = wrongApproaches
        self.hints = hints; self.deepDives = deepDives; self.followUps = followUps; self.rubric = rubric; self.neverReveal = neverReveal
        self.interviewerNotes = interviewerNotes; self.teaching = teaching; self.referenceDesign = referenceDesign
    }
}

/// A question to push on, tied to the blueprint: a stage (ask once that stage's code exists) or a twist (ask it as that twist).
public struct BuildQuestion: Codable, Sendable, Hashable {
    public var question: String
    public var goodAnswer: String
    public var stage: String?
    public var twist: String?
    /// The figures that go up with it, by id or id:group, as their groups' roles allow.
    public var figures: [String]? = nil
    /// A deep dive's second push.
    public var push: String? = nil
    public init(question: String, goodAnswer: String, stage: String? = nil, twist: String? = nil, figures: [String]? = nil, push: String? = nil) {
        self.question = question; self.goodAnswer = goodAnswer; self.stage = stage; self.twist = twist; self.figures = figures; self.push = push
    }
}

/// What a Build Interview or Learn session has that Practice doesn't: the round's format, the classes to find,
/// where to push, and the chapter for the second interviewer and the report. Nil on every other dossier.
public struct BuildRoundNotes: Codable, Sendable, Hashable {
    /// How the round runs: classic (talk and sketch; tests don't count) or implementation (stage by stage, tests judge).
    /// Learn runs stage by stage too, as implementation.
    public var format: BuildFormat
    public var entities: [BuildDossier.Entity]
    public var deepDives: [BuildQuestion]
    public var followUps: [BuildQuestion]
    /// The chapter of this format as plain text. The voices never see it: a design in their context gets read out.
    public var referenceDesign: String

    public init(format: BuildFormat, entities: [BuildDossier.Entity] = [], deepDives: [BuildQuestion] = [], followUps: [BuildQuestion] = [],
                referenceDesign: String = "") {
        self.format = format; self.entities = entities; self.deepDives = deepDives; self.followUps = followUps
        self.referenceDesign = referenceDesign
    }

    /// Whether stages open one at a time, each with its own tests.
    public var staged: Bool { format != .classic }

    /// The minutes of a 60-minute round (`BuildFormat.minutes`). Classic spends its time on the model and the twists; implementation
    /// on building, stage by stage, with a short model first and the twists talked through at the end.
    public static func timePlan(for format: BuildFormat) -> TimePlan {
        switch format {
        case .classic: TimePlan(intro: 2, clarify: 7, approach: 15, coding: 16, testing: 6, followUps: 12, wrapUp: 2)
        case .implementation, .machineCoding: TimePlan(intro: 2, clarify: 5, approach: 6, coding: 31, testing: 4, followUps: 10, wrapUp: 2)
        }
    }

    /// The formats an interviewer can run. Machine coding is a round alone with the spec, so it stays in Practice.
    public static let interviewFormats: [BuildFormat] = [.implementation, .classic]
}

extension ProblemDossier {
    /// A Build dossier ready for Interview or Learn in `format`; nil for a question with no `dossier.yaml`. The blueprint's
    /// requirements stay on `build` and reach the prompts stage by stage; the dossier's clarifications are what no requirement says.
    public func buildRound(format wanted: BuildFormat) -> ProblemDossier? {
        guard let build, let notes = build.dossier else { return nil }
        let format = BuildRoundNotes.interviewFormats.contains(wanted) ? wanted : .implementation
        var out = self
        out.clarifications = notes.clarifications
        out.solutionLadder = notes.approaches.map { a in
            SolutionStep(id: a.id, name: a.name, idea: a.idea, timeComplexity: "", spaceComplexity: "", optimal: a.strong == true,
                         keyInsight: a.keyInsight, commonBugs: a.commonMistakes ?? [])
        }
        out.wrongApproaches = notes.wrongApproaches
        out.hints = notes.hints
        out.followUps = notes.followUps.map { FollowUp(question: $0.question, goodAnswer: $0.goodAnswer, figures: $0.figures, push: $0.push) }
        out.rubric = notes.rubric
        out.neverReveal = notes.neverReveal
        out.interviewerNotes = notes.interviewerNotes
        out.teaching = notes.teaching
        out.safeWords = notes.safeWords
        out.timePlan = BuildRoundNotes.timePlan(for: format)
        out.vocabulary = Array(Set(vocabulary + notes.entities.map(\.className))).sorted()
        out.buildRound = BuildRoundNotes(
            format: format, entities: notes.entities, deepDives: notes.deepDives, followUps: notes.followUps,
            referenceDesign: notes.referenceDesign?[format.rawValue] ?? notes.referenceDesign?.values.sorted().first ?? "")
        return out
    }

    /// Whether this is a Build Interview or Learn session's dossier.
    public var isBuildRound: Bool { buildRound != nil }
}

/// A Build project as one text, for everything that reads code as a string: the engine, the voices' live state, the report and
/// the simulated candidate. Each file starts with a line `=== path ===`; the entry file comes first, then the rest by path.
public enum BuildProjectText {
    public static func text(_ project: BuildProject) -> String {
        let order = [project.entry] + project.files.keys.filter { $0 != project.entry }.sorted()
        return order.compactMap { path in
            project.files[path].map { "\(header(path))\n\($0.hasSuffix("\n") || $0.isEmpty ? $0 : $0 + "\n")" }
        }.joined()
    }

    static func header(_ path: String) -> String { "=== \(path) ===" }

    /// The path a line names, if it is a header.
    static func path(inHeader line: Substring) -> String? {
        let t = line.trimmingCharacters(in: .whitespaces)
        guard t.hasPrefix("=== "), t.hasSuffix(" ==="), t.count > 8 else { return nil }
        let path = t.dropFirst(4).dropLast(4).trimmingCharacters(in: .whitespaces)
        return path.isEmpty || path.contains(" ") ? nil : path
    }

    /// The files a text holds. Text before the first header belongs to the entry file.
    public static func files(in text: String, entry: String) -> [String: String] {
        var files: [String: String] = [:]
        var current = entry
        var lines: [Substring] = []
        func flush() {
            let body = lines.joined(separator: "\n")
            if !(current == entry && files[entry] != nil && body.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty) {
                files[current, default: ""] += body.isEmpty ? "" : body + "\n"
            }
            lines = []
        }
        for line in text.split(separator: "\n", omittingEmptySubsequences: false) {
            if let path = path(inHeader: line) {
                flush()
                current = path
                files[current] = files[current] ?? ""
            } else {
                lines.append(line)
            }
        }
        flush()
        if files[entry] == nil { files[entry] = "" }
        return files.mapValues { $0.replacingOccurrences(of: "\n+$", with: "\n", options: .regularExpression) }
    }

    public static func project(from text: String, language: CodeLanguage, signature: Signature) -> BuildProject {
        let entry = BuildProject.entryFile(for: language, signature: signature)
        return BuildProject(language: language, files: files(in: text, entry: entry), entry: entry)
    }

    /// Whether a text holds more than one file's worth of headers.
    public static func isProject(_ text: String) -> Bool {
        text.split(separator: "\n").contains { path(inHeader: $0) != nil }
    }

    /// The text with each file's lines numbered from 1, the way an editor shows that file: "garage.py line 12" means something.
    public static func numbered(_ text: String, maxLines: Int, maxChars: Int) -> String {
        numberedLines(text, maxLines: maxLines, maxChars: maxChars).map(\.rendered).joined(separator: "\n")
    }

    /// The same listing line by line, each code line with its file and number.
    public static func numberedLines(_ text: String, maxLines: Int, maxChars: Int) -> [ListingLine] {
        var out: [ListingLine] = []
        var n = 0
        var used = 0
        var shown = 0
        var file: String?
        for line in text.split(separator: "\n", omittingEmptySubsequences: false) {
            let listed: ListingLine
            if let header = path(inHeader: line) {
                n = 0
                file = header
                listed = ListingLine(marker: String(line))
            } else {
                n += 1
                listed = ListingLine(number: n, path: file, text: String(line), rendered: String(format: "%3d| ", n) + line)
            }
            if shown >= maxLines || used + listed.rendered.count > maxChars {
                out.append(ListingLine(marker: "… (the rest is cut here)"))
                break
            }
            out.append(listed)
            used += listed.rendered.count + 1
            shown += 1
        }
        return out
    }
}
