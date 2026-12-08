import Foundation

/// The task column's two tabs while a question has explain questions: the brief, and the questions (after the explain step,
/// "Your answers").
public enum CodebaseTaskTab: String, Sendable, Hashable, CaseIterable {
    case brief, questions
}

/// Some lines of one file of the project, 1-based and inclusive: an answer's citation, the editor's selection, what a prompt to the
/// assistant is about.
public struct CodebaseLines: Sendable, Hashable {
    public var path: String
    public var first: Int
    public var last: Int

    public init(path: String, first: Int, last: Int) {
        self.path = path
        self.first = min(first, last)
        self.last = max(first, last)
    }

    /// The file's name as its tab shows it.
    public var name: String { path.split(separator: "/").last.map(String.init) ?? path }

    /// "zone.py 40–43", or "zone.py 21" for one line: how an answer cites them.
    public var reference: String { first == last ? "\(name) \(first)" : "\(name) \(first)\u{2013}\(last)" }

    /// "lines 40–43", or "line 21".
    public var span: String { first == last ? "line \(first)" : "lines \(first)\u{2013}\(last)" }
}

/// The explain step's words and rules: what the task column says while answers are due, how answers count, and citations, which
/// are text in an answer. Plain functions of the progress and the typed text, so each is tested without a room.
public enum CodebaseExplain {
    // MARK: - Answers

    /// The text on screen for each question: the draft where one is typed, else the saved answer.
    public static func texts(saved: [String: String], drafts: [String: String]) -> [String: String] {
        saved.merging(drafts) { _, draft in draft }
    }

    /// The questions, in order, whose text isn't blank.
    public static func answered(_ ids: [String], texts: [String: String]) -> [String] {
        ids.filter { !(texts[$0] ?? "").trimmingCharacters(in: .whitespacesAndNewlines).isEmpty }
    }

    /// Whether the explain step still waits for its answers: the newest open phase is an explain phase that isn't done. Submit
    /// saves them, which opens the next phase (or finishes the step, when it is the last).
    public static func isDue(_ progress: CodebaseProgress) -> Bool {
        guard let current = progress.current, current.kind == .explain else { return false }
        return !progress.isDone(current)
    }

    /// The card that is open: the one chosen while it is still asked; else, while answers are due, the first with no text, or the
    /// first. Once the answers are in, none is open until one is chosen.
    public static func openQuestion(chosen: String?, ids: [String], answered: Set<String>, due: Bool) -> String? {
        if let chosen, ids.contains(chosen) { return chosen }
        guard due else { return nil }
        return ids.first { !answered.contains($0) } ?? ids.first
    }

    /// The next question with no text after `id`, coming round to the start; nil when every other one has text.
    public static func nextUnanswered(after id: String, ids: [String], answered: Set<String>) -> String? {
        guard let index = ids.firstIndex(of: id) else { return ids.first { !answered.contains($0) } }
        let rest = Array(ids[(index + 1)...]) + Array(ids[..<index])
        return rest.first { !answered.contains($0) }
    }

    /// Next question: the next one with no text, else the one after this; nil on the last when every other one has text.
    public static func next(after id: String, ids: [String], answered: Set<String>) -> String? {
        if let open = nextUnanswered(after: id, ids: ids, answered: answered) { return open }
        guard let index = ids.firstIndex(of: id), index + 1 < ids.count else { return nil }
        return ids[index + 1]
    }

    // MARK: - The tabs

    /// The tab on screen: the one chosen, until a phase opens after it was chosen; then The brief, which the new phase's brief leads.
    public static func tab(chosen: CodebaseTaskTab, chosenAt: Int, openNow: Int) -> CodebaseTaskTab {
        chosenAt == openNow ? chosen : .brief
    }

    /// "The brief"; "Questions 1/3" while the answers are due, then "Your answers 3/3".
    public static func tabTitle(_ tab: CodebaseTaskTab, answered: Int, total: Int, due: Bool) -> String {
        switch tab {
        case .brief: "The brief"
        case .questions: "\(due ? "Questions" : "Your answers") \(answered)/\(total)"
        }
    }

    // MARK: - The step

    /// Where the explain step sits in the round, from the progress: its number, how many steps there are, the phase after it, and
    /// whether Run opens with that one.
    public struct Step: Sendable, Hashable {
        public var number: Int
        public var count: Int
        public var next: CodebasePhase?
        /// The next phase has tests and none is open yet: Submit opens Run too.
        public var opensRun: Bool
        /// "about 10 min": the step's pace in this format, when the question gives one.
        public var minutes: String?
    }

    /// The explain step being worked on; nil when the newest open phase isn't one.
    public static func step(_ progress: CodebaseProgress) -> Step? {
        guard let current = progress.current, current.kind == .explain,
              let index = progress.phases.firstIndex(where: { $0.id == current.id }) else { return nil }
        let next = index + 1 < progress.phases.count ? progress.phases[index + 1] : nil
        let opensRun = next?.kind.hasTests == true && progress.openTestPhases.isEmpty
        let minutes = current.minutes?[progress.format.rawValue].map { "about \(Self.minutes($0)) min" }
        return Step(number: index + 1, count: progress.phases.count, next: next, opensRun: opensRun, minutes: minutes)
    }

    static func minutes(_ value: Double) -> String {
        value == value.rounded() ? String(Int(value)) : String(format: "%.1f", value)
    }

    /// What Submit opens: "step 2 and Run", "step 2", or nil when the step is the round's last.
    static func opening(_ step: Step) -> String? {
        step.next == nil ? nil : "step \(step.number + 1)" + (step.opensRun ? " and Run" : "")
    }

    /// The banner over the questions while they are due: "Step 1 of 3: answer these to go on." and what Submit opens.
    public static func banner(_ step: Step, questions: Int) -> (lead: String, body: String) {
        let lead = "Step \(step.number) of \(step.count): answer \(questions == 1 ? "this" : "these") to go on."
        let submitting = switch questions {
        case 1: "Submitting your answer"
        case 2: "Submitting both"
        default: "Submitting all \(NumberWords.cardinal(questions) ?? String(questions))"
        }
        let opens = opening(step).map { "opens \($0)" } ?? "ends this step"
        return (lead, "Say what the code does now, in your own words. \(submitting) \(opens).")
    }

    /// The filled button under the questions: "Submit answers and open step 2".
    public static func submitTitle(_ step: Step?, questions: Int) -> String {
        let submit = questions == 1 ? "Submit answer" : "Submit answers"
        guard let step, step.next != nil else { return submit }
        return "\(submit) and open step \(step.number + 1)"
    }

    /// "1 of 3 answered".
    public static func progressLine(answered: Int, total: Int) -> String { "\(answered) of \(total) answered" }

    /// The line under Submit: how many are left while the answers are due, then that they are in.
    public static func footnote(left: Int, due: Bool) -> String {
        guard due else { return "Your answers are in. You can still change one and save it." }
        let change = "You can still change an answer after this."
        guard left > 0 else { return change }
        return "\((NumberWords.cardinal(left) ?? String(left)).capitalizingFirstLetter()) more to go. \(change)"
    }

    /// The card at the end of the brief while the answers are due: "Next: 3 questions about zone.py and registry.py", and what
    /// answering them opens.
    public static func nextCard(_ step: Step, questions: Int, files: [String]) -> (title: String, line: String) {
        let count = "\(questions) question\(questions == 1 ? "" : "s")"
        let title = files.isEmpty ? "Next: \(count)" : "Next: \(count) about \(listed(files))"
        let opens = opening(step).map { "open \($0)" } ?? "finish this step"
        return (title, "Answer \(questions == 1 ? "it" : "them") to \(opens). The brief stays one click away.")
    }

    /// "a", "a and b", "a, b and c".
    static func listed(_ names: [String]) -> String {
        guard names.count > 1 else { return names.first ?? "" }
        return names.dropLast().joined(separator: ", ") + " and " + names[names.count - 1]
    }

    /// The project's files a text names, by the name their tab shows, in the order the text first names them.
    public static func filesNamed(in text: String, files: [String]) -> [String] {
        let names = Set(files.map { CodebaseLines(path: $0, first: 1, last: 1).name })
        let range = NSRange(location: 0, length: (text as NSString).length)
        var found: [(at: Int, name: String)] = []
        for name in names {
            let pattern = "(?<![\\w./-])" + NSRegularExpression.escapedPattern(for: name) + "(?!\\w)"
            guard let regex = try? NSRegularExpression(pattern: pattern), let match = regex.firstMatch(in: text, range: range) else { continue }
            found.append((match.range.location, name))
        }
        return found.sorted { ($0.at, $0.name) < ($1.at, $1.name) }.map(\.name)
    }

    // MARK: - Citations

    /// A file's name or path, a space, and a line or a range with an en dash (a hyphen typed by hand counts too).
    private static let citation = try! NSRegularExpression(pattern: "(?<![\\w./-])([\\w./-]+\\.\\w+)[ \\t]+(\\d+)(?:[\\u2013-](\\d+))?(?!\\d)")

    /// The citations in an answer, in order and once each: `zone.py 40–43`, `zone.py 21`, or the file's path in place of its name.
    /// Only the project's files count; a name two files share is the first of them by path.
    public static func citations(in text: String, files: [String]) -> [CodebaseLines] {
        var byName: [String: String] = [:]
        for path in files.sorted() {
            let name = CodebaseLines(path: path, first: 1, last: 1).name
            if byName[name] == nil { byName[name] = path }
        }
        let paths = Set(files)
        let ns = text as NSString
        var out: [CodebaseLines] = []
        for match in citation.matches(in: text, range: NSRange(location: 0, length: ns.length)) {
            let file = ns.substring(with: match.range(at: 1))
            guard let path = paths.contains(file) ? file : byName[file],
                  let first = Int(ns.substring(with: match.range(at: 2))), first > 0 else { continue }
            let to = match.range(at: 3)
            guard let last = to.location == NSNotFound ? first : Int(ns.substring(with: to)), last > 0 else { continue }
            let lines = CodebaseLines(path: path, first: first, last: last)
            if !out.contains(lines) { out.append(lines) }
        }
        return out
    }

    /// The answer with a citation added at its end, after a space (none after a space or line break already there).
    public static func cite(_ lines: CodebaseLines, in answer: String) -> String {
        guard let last = answer.last else { return lines.reference }
        return answer + (last.isWhitespace ? "" : " ") + lines.reference
    }

    // MARK: - Selected lines

    /// The row under the code while lines are selected: "Lines 40–43 of zone.py selected".
    public static func selectionLine(_ lines: CodebaseLines) -> String {
        (lines.first == lines.last ? "Line \(lines.first)" : "Lines \(lines.first)\u{2013}\(lines.last)") + " of \(lines.name) selected"
    }

    /// A prompt with lines attached, as the assistant gets it: "About zones/zone.py lines 40–43: …". It reads them with its own lookup,
    /// as it reads anything, so the path is what it needs.
    public static func prompt(_ text: String, about lines: CodebaseLines?) -> String {
        guard let lines else { return text }
        return "About \(lines.path) \(lines.span): \(text)"
    }
}
