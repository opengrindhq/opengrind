import Foundation

/// The prompt templates shipped as resources in `Resources/Prompts`.
public enum PromptName: String, Sendable, CaseIterable {
    case talker, thinker, report, candidate
    /// Learn: the teacher's talker and thinker, the summary
    /// that replaces the report, and the learner `opengrind simulate --learn` plays.
    case learn
    case learnThinker = "learn-thinker"
    case learnSummary = "learn-summary"
    case learner
    /// System design: the same roles, on a board with no code.
    case designTalker = "design-talker"
    case designThinker = "design-thinker"
    case designReport = "design-report"
    case designLearn = "design-learn"
    case designLearnThinker = "design-learn-thinker"
    case designLearnSummary = "design-learn-summary"
    /// A system design walkthrough: the teacher explains the lesson step by step and the learner interrupts with doubts; its
    /// summary. No thinker watches a walkthrough.
    case designLearnWalk = "design-learn-walk"
    case designLearnWalkSummary = "design-learn-walk-summary"
    /// A DSA or SQL walkthrough: the same, with the code step and Your turn, after which the lesson is a Socratic one's coding
    /// stage and the thinker watches; its summary.
    case learnWalk = "learn-walk"
    case learnWalkSummary = "learn-walk-summary"
    /// A Build walkthrough: the design step by step, then the reference project on screen and Your turn, after which the lesson is
    /// a Socratic Build lesson's build stage and the thinker watches; its summary.
    case buildLearnWalk = "build-learn-walk"
    case buildLearnWalkSummary = "build-learn-walk-summary"
    /// A Socratic lesson on the same outline (`steps(_:)`): the walkthrough's steps, each framed, then one deciding question,
    /// then the rest explained; the code step is the learner's own. One per kind, as the walkthrough's are, with their
    /// summaries.
    case designLearnSteps = "design-learn-steps"
    case designLearnStepsSummary = "design-learn-steps-summary"
    case learnSteps = "learn-steps"
    case learnStepsSummary = "learn-steps-summary"
    case buildLearnSteps = "build-learn-steps"
    case buildLearnStepsSummary = "build-learn-steps-summary"
    case designCandidate = "design-candidate"
    case designLearner = "design-learner"
    /// The listener `opengrind simulate --learn --style walkthrough` plays: a learner who is walked through a design.
    case walkthroughLearner = "walkthrough-learner"
    /// Build: classes designed and built, stage by stage or talked through.
    case buildTalker = "build-talker"
    case buildThinker = "build-thinker"
    case buildReport = "build-report"
    case buildLearn = "build-learn"
    case buildLearnThinker = "build-learn-thinker"
    case buildLearnSummary = "build-learn-summary"
    case buildCandidate = "build-candidate"
    case buildLearner = "build-learner"
    /// Help on a card or a story question: talk only, with the kind's part in its slot.
    case talkHelp = "talk-help"
    case talkHelpThinker = "talk-help-thinker"
    /// The Codebase room's assistant: its format's rights, the brief and the files, no question.
    case codebaseAssistant = "codebase-assistant"
    /// A Codebase Interview: the interviewer who shows them around and mostly watches, and its second.
    case codebaseTalker = "codebase-talker"
    case codebaseThinker = "codebase-thinker"
    /// Its report, and the With AI practice's review after Finish.
    case codebaseReport = "codebase-report"
    case codebaseReview = "codebase-review"
    /// Help in an On your own Codebase room: the teacher and its second.
    case codebaseHelp = "codebase-help"
    case codebaseHelpThinker = "codebase-help-thinker"

    /// Whether a session is a walkthrough on a question kind that has a walkthrough's prompts: a system design lesson, or a DSA,
    /// SQL or Build one whose outline can be built (`LessonOutline`). Any other walkthrough setup is taught as Socratic.
    public static func walks(_ config: InterviewConfig) -> Bool {
        guard config.teachesAlone, !config.dossier.isTalk, !config.dossier.isCodebaseRound else { return false }
        return config.dossier.isDesign || LessonOutline(dossier: config.dossier, board: config.board) != nil
    }

    /// Whether a session is a Socratic lesson on a question that has a lesson outline (`LessonOutline`): a system design, DSA, SQL
    /// or Build lesson that `walks(_:)` would walk in the other style. It takes the outline's steps and asks one deciding
    /// question a step. Help never does, and a question without an outline keeps the Socratic lesson without steps.
    public static func steps(_ config: InterviewConfig) -> Bool {
        guard config.purpose == .learn, config.teachingStyle != .walkthrough, !config.dossier.isTalk, !config.dossier.isCodebaseRound
        else { return false }
        return LessonOutline(dossier: config.dossier, board: config.board) != nil
    }

    /// The prompt that speaks in a session like this one.
    static func speaker(_ config: InterviewConfig) -> PromptName {
        if walks(config) { return config.dossier.isDesign ? .designLearnWalk : config.dossier.isBuildRound ? .buildLearnWalk : .learnWalk }
        if steps(config) { return config.dossier.isDesign ? .designLearnSteps : config.dossier.isBuildRound ? .buildLearnSteps : .learnSteps }
        if config.dossier.isTalk { return .talkHelp }
        if config.dossier.isCodebaseRound { return config.isHelp ? .codebaseHelp : .codebaseTalker }
        if config.dossier.isBuildRound { return config.isLearning ? .buildLearn : .buildTalker }
        return switch (config.dossier.isDesign, config.isLearning) {
        case (false, false): .talker
        case (false, true): .learn
        case (true, false): .designTalker
        case (true, true): .designLearn
        }
    }

    /// The prompt that watches in a session like this one.
    static func watcher(_ config: InterviewConfig) -> PromptName {
        if config.dossier.isTalk { return .talkHelpThinker }
        if config.dossier.isCodebaseRound { return config.isHelp ? .codebaseHelpThinker : .codebaseThinker }
        if config.dossier.isBuildRound { return config.isLearning ? .buildLearnThinker : .buildThinker }
        return switch (config.dossier.isDesign, config.isLearning) {
        case (false, false): .thinker
        case (false, true): .learnThinker
        case (true, false): .designThinker
        case (true, true): .designLearnThinker
        }
    }
}

public enum PromptLibraryError: Error, Equatable, CustomStringConvertible {
    case missing(name: String, searched: String)
    case unreadable(name: String, reason: String)
    case unreplacedPlaceholders(name: String, placeholders: [String])

    public var description: String {
        switch self {
        case .missing(let name, let searched):
            "Prompt '\(name).md' is missing from the OpenGrindCore bundle (looked in \(searched)). "
                + "Check that Package.swift copies Resources/Prompts."
        case .unreadable(let name, let reason): "Prompt '\(name).md' could not be read: \(reason)"
        case .unreplacedPlaceholders(let name, let placeholders):
            "Prompt '\(name)' still has placeholders after rendering: \(placeholders.joined(separator: ", "))"
        }
    }
}

/// Loads prompt templates from the module bundle and fills `{{PLACEHOLDER}}` slots.
///
/// Templates are plain Markdown so they can be read and edited without touching Swift.
/// Rendering is strict: a placeholder left unfilled is an error, because a literal
/// `{{DOSSIER}}` reaching the model would silently remove the problem from its context.
public enum PromptLibrary {
    public static func template(_ name: PromptName) throws -> String {
        try template(named: name.rawValue)
    }

    /// A template by its file name, for the parts of a prompt that differ by kind of round (`DesignRound`).
    public static func template(named name: String) throws -> String {
        guard let url = Bundle.module.url(forResource: name, withExtension: "md", subdirectory: "Prompts") else {
            let searched = Bundle.module.resourceURL?.appendingPathComponent("Prompts").path ?? Bundle.module.bundlePath
            throw PromptLibraryError.missing(name: name, searched: searched)
        }
        do {
            return try String(contentsOf: url, encoding: .utf8)
        } catch {
            throw PromptLibraryError.unreadable(name: name, reason: error.localizedDescription)
        }
    }

    /// A part of a prompt kept in its own file (`board-teaching.md`, `mode-voice.md`): read, its
    /// closing line breaks dropped (the template it goes into keeps its own around the slot), then
    /// rendered as strictly as a whole prompt. So no prompt wording lives in Swift: code supplies
    /// only values, such as a drawing's limits or the person's role.
    public static func part(_ name: String, values: [String: String] = [:]) throws -> String {
        var text = try template(named: name)
        while text.hasSuffix("\n") { text.removeLast() }
        return try render(text, name: name, values: values)
    }

    /// Replaces each `{{KEY}}` in the template with its value, in one pass, so text inside a
    /// value (a dossier with `{{` in its code) is never treated as a placeholder. Throws if
    /// the template has a placeholder with no value.
    public static func render(_ template: String, name: String, values: [String: String]) throws -> String {
        let missing = placeholders(in: template).filter { values[$0] == nil }
        if !missing.isEmpty { throw PromptLibraryError.unreplacedPlaceholders(name: name, placeholders: missing) }
        var out = ""
        var rest = template[...]
        while let (range, key) = nextPlaceholder(in: rest) {
            out += rest[..<range.lowerBound]
            out += values[key]!
            rest = rest[range.upperBound...]
        }
        out += rest
        return out
    }

    /// The `{{UPPER_CASE}}` placeholders in a text, in order of appearance, without duplicates.
    public static func placeholders(in text: String) -> [String] {
        var found: [String] = []
        var rest = text[...]
        while let (range, key) = nextPlaceholder(in: rest) {
            if !found.contains(key) { found.append(key) }
            rest = rest[range.upperBound...]
        }
        return found
    }

    /// The next `{{KEY}}` where KEY starts with a capital and has only capitals, digits and `_`.
    private static func nextPlaceholder(in text: Substring) -> (Range<Substring.Index>, String)? {
        var rest = text
        while let open = rest.range(of: "{{") {
            guard let close = rest[open.upperBound...].range(of: "}}") else { return nil }
            let key = String(rest[open.upperBound..<close.lowerBound])
            if let first = key.first, first.isUppercase,
               key.allSatisfy({ ($0.isUppercase && $0.isASCII) || $0 == "_" || $0.isNumber }) {
                return (open.lowerBound..<close.upperBound, key)
            }
            rest = rest[open.upperBound...]
        }
        return nil
    }
}
