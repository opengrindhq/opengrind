import Foundation

/// A Codebase question's `dossier.yaml` (catalog/schema/codebase-dossier.schema.json), carried in the held-back file: what the
/// interviewer shows first, where it pushes in each phase, the traps it watches for and what it closes on.
public struct CodebaseDossier: Codable, Sendable, Hashable {
    public struct Probe: Codable, Sendable, Hashable {
        /// The question as the interviewer asks it.
        public var ask: String
        /// What a good answer says: for the second interviewer and the report, never the voice.
        public var listen: String
        /// A bug's id: the voice gets this only once a run passes that bug's tests.
        public var after: String?
        /// A work log signal: the voice gets this only once it has shown in this phase.
        public var when: String?
        public init(ask: String, listen: String, after: String? = nil, when: String? = nil) {
            self.ask = ask; self.listen = listen; self.after = after; self.when = when
        }
    }

    public struct Watch: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var phase: String
        public var trap: String
        /// The work log signals that show it (`CodebaseSignal`), as the file writes them.
        public var signals: [String]?
        /// Versions in `wrong/` that show it; their tests failing in a run is the trap hit.
        public var wrong: [String]?
        public var probe: String
        public var after: String?
        public var when: String?
        public init(id: String, phase: String, trap: String, signals: [String]? = nil, wrong: [String]? = nil, probe: String,
                    after: String? = nil, when: String? = nil) {
            self.id = id; self.phase = phase; self.trap = trap; self.signals = signals; self.wrong = wrong; self.probe = probe
            self.after = after; self.when = when
        }
    }

    public var schema: Int
    public var orientation: String
    /// Format word -> intro, wrap-up and each phase id -> minutes of a 60-minute round.
    public var minutes: [String: [String: Double]]
    /// Phase id -> its probes.
    public var probes: [String: [Probe]]
    public var watch: [Watch]
    public var wrapUp: String
    /// Held back beyond the bugs' own words.
    public var neverReveal: [String]?

    public init(
        schema: Int = 1, orientation: String, minutes: [String: [String: Double]], probes: [String: [Probe]], watch: [Watch],
        wrapUp: String, neverReveal: [String]? = nil
    ) {
        self.schema = schema; self.orientation = orientation; self.minutes = minutes; self.probes = probes; self.watch = watch
        self.wrapUp = wrapUp; self.neverReveal = neverReveal
    }
}

/// What the work log shows that a watch item can name (catalog/schema/codebase-dossier.schema.json). Code finds each one; no model
/// decides it.
public enum CodebaseSignal: String, Codable, Sendable, Hashable, CaseIterable {
    /// A paste of the assistant's code of `CodebaseMeasures.bigPasteLines` lines or more.
    case bigPaste = "big-paste"
    /// A paste of the assistant's code with no run before the next prompt or paste.
    case pasteNotRun = "paste-not-run"
    /// A prompt before any file was opened.
    case noReading = "no-reading"
    /// Three runs in a row that each failed.
    case failingRuns = "failing-runs"
    /// A paste of the assistant's code still in the project exactly as pasted.
    case pastedUnchanged = "pasted-unchanged"
}

extension CodebaseHeldBack {
    /// The dossier as its schema has it; nil for a question without one, or one this app can't read.
    public var interviewDossier: CodebaseDossier? {
        guard let dossier, let data = try? JSONEncoder().encode(dossier) else { return nil }
        return try? JSONDecoder().decode(CodebaseDossier.self, from: data)
    }
}

/// A Codebase Interview's dossier part: the format, the phases it runs, the dossier and what the room holds back.
/// Nil on every other dossier. The voice reads only what `DossierRenderer` and the live state give it for the talker; the bugs, the
/// keys, the reference and the chapter reach the second interviewer and the report alone.
public struct CodebaseRoundNotes: Codable, Sendable, Hashable {
    public var format: CodebaseFormat
    /// The phases this format runs, in order.
    public var phases: [CodebasePhase]
    /// The explain questions of those phases.
    public var explain: [CodebaseExplainQuestion]
    public var dossier: CodebaseDossier
    public var bugs: [CodebaseHeldBack.Bug]
    public var explainKeys: [CodebaseHeldBack.ExplainKey]
    /// The reference in the interview language, as one project text: the report's.
    public var reference: String
    /// The chapter of this format as plain text: the second interviewer's and the report's.
    public var chapter: String
    /// The wrong versions' tests, by version id, from the question's tests: which tests failing show a watch item.
    public var wrongTests: [String: [String]]
    /// The project they start from, in the interview language, as one text: the editor's starter, whose lines are never their own words.
    public var start: String = ""

    public init(
        format: CodebaseFormat, phases: [CodebasePhase], explain: [CodebaseExplainQuestion], dossier: CodebaseDossier,
        bugs: [CodebaseHeldBack.Bug], explainKeys: [CodebaseHeldBack.ExplainKey], reference: String, chapter: String,
        wrongTests: [String: [String]] = [:]
    ) {
        self.format = format; self.phases = phases; self.explain = explain; self.dossier = dossier; self.bugs = bugs
        self.explainKeys = explainKeys; self.reference = reference; self.chapter = chapter; self.wrongTests = wrongTests
    }

    public var withAI: Bool { format.withAI }

    /// The formats an interviewer runs. Assessment is a round alone by design.
    public static let interviewFormats: [CodebaseFormat] = [.inheritedProject, .codeReading, .onYourOwn]

    /// An HTML part as plain text for a prompt: tags dropped, the common entities read, blank runs closed up.
    public static func plainText(html: String) -> String {
        var text = html.replacingOccurrences(of: "<br\\s*/?>|</p>|</li>|</h[1-6]>|</pre>|</tr>", with: "\n", options: .regularExpression)
        text = text.replacingOccurrences(of: "<[^>]+>", with: "", options: .regularExpression)
        for (entity, char) in [("&lt;", "<"), ("&gt;", ">"), ("&quot;", "\""), ("&#39;", "'"), ("&nbsp;", " "), ("&amp;", "&")] {
            text = text.replacingOccurrences(of: entity, with: char)
        }
        return text.replacingOccurrences(of: "\n{3,}", with: "\n\n", options: .regularExpression).trimmingCharacters(in: .whitespacesAndNewlines)
    }

    /// Every word the voice holds back: each bug's words and the dossier's own.
    public var heldBackWords: [String] { bugs.flatMap(\.neverReveal) + (dossier.neverReveal ?? []) }

    /// A bug counts as found once a run passes every one of its tests that the run judged.
    public func foundBugs(in result: RunResult, already found: Set<String>) -> [CodebaseHeldBack.Bug] {
        let passed = Set(result.cases.filter(\.passed).map(\.testID))
        let judged = Set(result.cases.map(\.testID))
        return bugs.filter { bug in
            guard !found.contains(bug.id) else { return false }
            let mine = bug.tests.filter(judged.contains)
            return !mine.isEmpty && mine.allSatisfy(passed.contains)
        }
    }

    /// The minutes of a 60-minute round in this format: intro, wrap-up and each phase.
    public var minutes: [String: Double] { dossier.minutes[format.rawValue] ?? [:] }

    /// The engine's seven steps, from the dossier's minutes: the intro shows them around (intro, then the rest of the intro as
    /// orientation questions), the work is every phase, the close is the wrap-up less the last two minutes, which say goodbye.
    public var timePlan: TimePlan {
        let m = minutes
        let intro = max(m["intro"] ?? 5, 2)
        let wrap = max(m["wrap-up"] ?? 5, 3)
        let work = phases.map { m[$0.id] ?? 10 }.reduce(0, +)
        return TimePlan(intro: 1, clarify: intro - 1, approach: 0, coding: work, testing: 0, followUps: wrap - 2, wrapUp: 2)
    }
}

extension ProblemDossier {
    /// Whether this is a Codebase Interview's dossier.
    public var isCodebaseRound: Bool { codebaseRound != nil }
}

extension CodebaseQuestion {
    /// The dossier an Interview in `format` runs on; nil when the format has no interviewer, the question offers it
    /// not, or what the room holds back has no dossier. The statement is the brief; the tests stay the question's, each with its
    /// phase; the words held back are the bugs' and the dossier's.
    public func interviewDossier(format: CodebaseFormat, heldBack: CodebaseHeldBack, language: CodeLanguage) -> ProblemDossier? {
        let me = rendered(in: language)
        return me.filledInterviewDossier(format: format, heldBack: heldBack.rendered(in: language, names: names), language: language)
    }

    private func filledInterviewDossier(format: CodebaseFormat, heldBack: CodebaseHeldBack, language: CodeLanguage) -> ProblemDossier? {
        guard CodebaseRoundNotes.interviewFormats.contains(format), formats.contains(format), let notes = heldBack.interviewDossier else { return nil }
        let runs = phases(for: format)
        let ids = Set(runs.map(\.id))
        var out = dossier
        out.statement = statement
        // A bug's inputs are held back as its words are (20 Nov): the model has no other way to know a hidden test.
        let bugs = heldBack.bugs.map { bug -> CodebaseHeldBack.Bug in
            var held = bug
            held.neverReveal = Array(Set(bug.neverReveal).union(inputWords(of: bug))).sorted()
            return held
        }
        out.neverReveal = Array(Set(bugs.flatMap(\.neverReveal) + (notes.neverReveal ?? []))).sorted()
        out.hints = []
        out.interviewerNotes = ""
        let reference: String = {
            guard let files = heldBack.reference.files[language.rawValue], let entry = start[language]?.entry else { return "" }
            return BuildProjectText.text(BuildProject(language: language, files: files, entry: entry))
        }()
        let chapter = heldBack.chapter?.formats[format.rawValue].map { f in
            f.parts.map { "\($0.title)\n\(CodebaseRoundNotes.plainText(html: $0.html))" }.joined(separator: "\n\n")
        } ?? ""
        let wrongTests = Dictionary((heldBack.wrong ?? []).map { ($0.id, $0.tests(in: language)) }, uniquingKeysWith: { first, _ in first })
        let round = CodebaseRoundNotes(
            format: format, phases: runs, explain: explain.filter { ids.contains($0.phase) }, dossier: notes,
            bugs: bugs.filter { ids.contains($0.phase) }, explainKeys: heldBack.explain.filter { ids.contains($0.phase) },
            reference: reference, chapter: chapter, wrongTests: wrongTests)
        var made = round
        made.start = self.start[language].map(BuildProjectText.text) ?? ""
        out.timePlan = made.timePlan
        out.codebaseRound = made
        return out
    }

    /// The capital letter runs of two or more (cell names like AZ) in the string inputs of a bug's tests, less what the brief says:
    /// what only a test holds. The simulator's leak check reads the same list.
    public func inputWords(of bug: CodebaseHeldBack.Bug) -> Set<String> {
        let brief = (statement + " " + phases.map { $0.title + " " + $0.brief }.joined(separator: " ")).uppercased()
        var words: Set<String> = []
        for test in dossier.tests where bug.tests.contains(test.id) {
            let text = JSONValue.array(test.args).compactText
            guard let rx = try? NSRegularExpression(pattern: "[A-Z]{2,}") else { continue }
            for m in rx.matches(in: text, range: NSRange(text.startIndex..., in: text)) {
                guard let r = Range(m.range, in: text), !brief.contains(String(text[r])) else { continue }
                words.insert(String(text[r]))
            }
        }
        return words
    }
}
