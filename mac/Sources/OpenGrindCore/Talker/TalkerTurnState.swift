import Foundation

/// The live facts the talker gets on each turn, rendered into the turn-scoped system
/// message. Everything here changes from turn to turn, which is why it is not in
/// the cached system prompt.
public struct TalkerTurnState: Sendable {
    public var elapsed: TimeInterval
    public var totalDuration: TimeInterval
    public var phase: Phase
    public var phaseElapsed: TimeInterval
    public var phaseBudget: TimeInterval
    public var language: CodeLanguage
    public var code: String
    public var codeEditedAgo: TimeInterval?
    public var lastRun: RunResult?
    public var lastRunAgo: TimeInterval?
    public var hintLevelGiven: Int
    public var hintLevels: Int
    public var notebook: Notebook?
    public var notebookAge: TimeInterval?
    /// Answers given on the fly that the dossier doesn't cover, to keep later answers consistent.
    public var clarifications: [Notebook.NewClarification]
    /// What the engine wants from this turn ("Deliver the 10-minute warning.").
    public var directives: [String]
    /// Whether `[NEED_THINKER]` may be used on this turn.
    public var stallAvailable: Bool
    /// Lines of the candidate's own code, beyond the starter's scaffolding; nil counts every
    /// non-blank line.
    public var linesWritten: Int?
    /// Interview time of the last test run.
    public var lastRunAt: TimeInterval?
    /// The notes were written from the latest code and test run. When they weren't, their
    /// ready lines are left out and the notes are marked as older than the work.
    public var notebookCurrent = true
    /// Whether the notes' "A hint is due" line is shown. The engine sets it only when it directs
    /// that hint on this turn: when it holds a hint back (a demanding interviewer before the
    /// time warning, notes older than the latest run, a level already given), the output filter
    /// blocks it, so the notes mustn't invite it.
    public var showsDueHint = true
    /// A phase move the engine would refuse right now, and why (`PhaseGuards.note`).
    public var moveNote: String?
    /// The language the interview started in, set once the candidate has switched the editor:
    /// the system prompt still names it, and this turn's state says which language is current.
    public var startedIn: CodeLanguage?
    /// The candidate is drawing on the whiteboard and its picture hasn't settled: seconds since
    /// the last stroke. Nil when they aren't.
    public var drawingAgo: TimeInterval?
    /// Learn: no clock and no budgets, so the state says how long it has run and nothing more.
    public var untimed = false
    /// The page's report of what is on the board (`InterviewEngine.cueBoardLine`), to mark rather than redraw.
    public var boardDrawings: String?
    /// Drawings of theirs that didn't reach the board, with why, for a teacher to fix.
    public var drawingProblems: [String] = []
    /// Marks of theirs the board took off to make room for a newer one, with which and why: told as a refusal is.
    /// What the board did with the voice's tags beyond what they asked.
    public var boardNews: [String] = []
    /// System design has no code and no tests: what they have is the board.
    public var format = SessionFormat.coding
    /// The kind of system design round, for its phase names.
    public var round = DesignRound.hld
    /// System design: seconds since they last drew; nil when they haven't.
    public var drewAgo: TimeInterval?
    /// A Build round: which stage is open and what a run covers.
    public var buildStageLine: String?
    /// A Codebase Interview: the open phases, their probes and traps, what they fixed and the work log in brief.
    public var codebaseLines: [String] = []
    /// Drops a line of the background notes that would give a held-back word away (a Codebase Interview's bugs).
    public var dropsNoteLine: (@Sendable (String) -> Bool)?
    /// The line about the learner's own run of the last test run (`formats/sheet.json` yours): what their code
    /// returned or stopped at against what the test expects, or why no run came. Nil when nothing is recorded.
    public var yours: String?
    /// Help: whether the learner has opened the solution, which frees the teacher to walk through it.
    public var solutionLine: String?
    /// A walkthrough: where the lesson is, its step's material, and the step that comes next (`InterviewEngine.lessonLine`).
    public var lessonLine: String?
    /// A Socratic lesson or help: what they asked of the teacher for the rest of the session ("just teach me", "do the math"),
    /// one line each (`InterviewEngine.lostStanding`).
    public var standing: [String] = []

    public init(
        elapsed: TimeInterval, totalDuration: TimeInterval, phase: Phase, phaseElapsed: TimeInterval,
        phaseBudget: TimeInterval, language: CodeLanguage, code: String = "", codeEditedAgo: TimeInterval? = nil,
        lastRun: RunResult? = nil, lastRunAgo: TimeInterval? = nil, hintLevelGiven: Int = 0, hintLevels: Int = 0,
        notebook: Notebook? = nil, notebookAge: TimeInterval? = nil, clarifications: [Notebook.NewClarification] = [],
        directives: [String] = [], stallAvailable: Bool = true
    ) {
        self.elapsed = elapsed; self.totalDuration = totalDuration; self.phase = phase; self.phaseElapsed = phaseElapsed
        self.phaseBudget = phaseBudget; self.language = language; self.code = code; self.codeEditedAgo = codeEditedAgo
        self.lastRun = lastRun; self.lastRunAgo = lastRunAgo; self.hintLevelGiven = hintLevelGiven
        self.hintLevels = hintLevels; self.notebook = notebook; self.notebookAge = notebookAge
        self.clarifications = clarifications; self.directives = directives; self.stallAvailable = stallAvailable
    }

    public func render(maxCodeLines: Int = 120, maxCodeChars: Int = 6000) -> String {
        let clock = DossierRenderer.clock
        var lines: [String] = ["Live state for this turn only (the candidate can't see it)."]
        let remaining = totalDuration - elapsed
        if untimed {
            lines.append("Clock: \(clock(elapsed)) into the session. There is no time limit.")
        } else {
            lines.append("Clock: \(clock(elapsed)) elapsed, \(clock(max(0, remaining))) left of \(clock(totalDuration)).")
        }
        var phaseLine = (untimed ? "Stage: " : "Phase: ") + phase.name(for: format, round: round).lowercased()
        if untimed {
            phaseLine += ", \(clock(phaseElapsed)) in."
        } else if phaseBudget > 0 {
            phaseLine += phaseElapsed > phaseBudget
                ? ", over its \(clock(phaseBudget)) budget by \(clock(phaseElapsed - phaseBudget))."
                : ", \(clock(phaseElapsed)) into a \(clock(phaseBudget)) budget."
        } else {
            phaseLine += "."
        }
        lines.append(phaseLine)
        if let lessonLine { lines.append(lessonLine) }
        lines += standing
        lines.append(workSoFar)
        if let buildStageLine { lines.append(buildStageLine) }
        lines += codebaseLines
        if let moveNote { lines.append(moveNote) }

        if let startedIn, startedIn != language {
            lines.append("Language: \(language.displayName) now. They switched the editor from \(startedIn.displayName), "
                + "the language named at the top; each language keeps its own draft.")
        }
        if format == .systemDesign || format == .card {
            // Nothing about code: "Work so far" has already said what the board holds, or that a card is talk only.
        } else if format == .story {
            if !code.trimmed.isEmpty { lines.append("Their story as it stands, field by field:\n" + code.trimmed) }
        } else if code.trimmed.isEmpty {
            lines.append("Code: the editor is empty.")
        } else {
            let count = code.split(separator: "\n", omittingEmptySubsequences: false).count
            let edited = codeEditedAgo.map { ", last edited \(clock($0)) ago" } ?? ""
            if format.isProject {
                // A project: each file under its === path === line, numbered as its own editor tab numbers it.
                lines.append("Their project (\(language.displayName)\(edited)), each file under its === path === line:")
                lines.append(Self.numberedExcerpt(code, maxLines: maxCodeLines * 2, maxChars: maxCodeChars * 2))
            } else {
                lines.append("Code (\(language.displayName), \(count) lines\(edited)):")
                lines.append(Self.numberedExcerpt(code, maxLines: maxCodeLines, maxChars: maxCodeChars))
            }
        }
        if let drawingAgo {
            lines.append("Whiteboard: they're drawing right now (last stroke \(clock(drawingAgo)) ago). Say nothing about "
                + "the drawing until its picture arrives.")
        }
        if let boardDrawings { lines.append(boardDrawings) }
        if !drawingProblems.isEmpty, lessonLine != nil {
            // A walkthrough: the teacher talks most of the time, and a spoken repair cost a whole stretch that said the last
            // one again (round one of the walkthrough simulations: up to six a lesson).
            lines.append("These drawings of yours did NOT reach the board:")
            lines += drawingProblems.map { "- \($0)" }
            lines.append("If one still helps, draw it again, fixed, inside your next stretch as it goes on with the lesson. Never "
                + "say a drawing failed, didn't land or didn't show unless they ask where it is, never explain the tag, and never repeat "
                + "what they already heard.")
        } else if !drawingProblems.isEmpty {
            lines.append("These drawings of yours did NOT reach the board, so they can't see them:")
            lines += drawingProblems.map { "- \($0)" }
            // Not "don't mention the mistake" (20 Nov, the built app): a teacher told that, who had said "I'm sketching it now",
            // was asked where the sketch was and moved on without saying it never came.
            lines.append("If you still need one, draw it again, fixed, in this reply. If you said it was up or on its way, or they ask "
                + "about it, first say in a few words that it didn't come. Never talk as if it were there, and never explain the tag.")
        }
        if !boardNews.isEmpty {
            lines.append("What the board did with your drawings beyond what you asked:")
            lines += boardNews.map { "- \($0)" }
            lines.append("Talk about the board as it is now, and draw again only what you still need.")
        }
        // The failing cases; a clean run is already said in full by "Work so far".
        if let run = lastRun, !run.passedEveryTest {
            let ago = lastRunAgo.map { " (\(clock($0)) ago)" } ?? ""
            lines.append("Last test run\(ago): \(run.summary)")
        }
        if let run = lastRun { lines += run.debugPrintLines(maxCases: 2, maxCharactersPerCase: 300) }
        if let yours { lines.append(yours) }
        if hintLevels > 0 {
            lines.append(hintLevelGiven > 0 ? "Hints given: up to level \(hintLevelGiven) of \(hintLevels)." : "Hints given: none yet.")
        }
        if let solutionLine { lines.append(solutionLine) }
        if let notebook {
            let age = notebookAge.map { ", \(clock($0)) old" } ?? ""
            lines.append(notebookCurrent
                ? "Background notes (your own analysis\(age); may be a turn behind):"
                : "Background notes (your own analysis\(age), from before their latest edit or test run: where they "
                    + "disagree with \"Work so far\", trust \"Work so far\"):")
            lines += Self.notebookLines(notebook, phase: phase, readyLines: notebookCurrent, dueHint: showsDueHint)
                .filter { line in dropsNoteLine.map { !$0(line) } ?? true }
                .map { "  " + $0 }
        }
        if !clarifications.isEmpty {
            lines.append("Answers you already gave beyond the problem notes (stay consistent):")
            lines += clarifications.map { "  - \($0.question) -> \($0.answer)" }
        }
        lines.append(stallAvailable ? "[NEED_THINKER] is available if you truly need a moment."
                                    : "[NEED_THINKER] is not available on this turn.")
        if !directives.isEmpty {
            lines.append("Directives (do these now):")
            lines += directives.map { "- \($0)" }
        }
        return lines.joined(separator: "\n")
    }

    /// What history keeps of this state once the turn is said: the clock, the phase, "Work so far", the open Codebase phases'
    /// titles and the directives. The
    /// project, the phases' probes, the notes and the rest are only ever true for their own turn, and a Codebase round's state
    /// kept whole added about 2,400 tokens to every later prompt (20 Nov).
    public func renderForHistory() -> String {
        let full = render().components(separatedBy: "\n")
        var lines = ["Live state of that turn, kept short (the newest live state is whole)."]
        lines += full.dropFirst().prefix(3)
        // A Codebase round's open phases, by title: never a brief, a probe, a trap or a bug.
        if let open = codebaseLines.first, open.hasPrefix("Open on their screen: ") { lines.append(open) }
        // The directives come last in the state.
        if !directives.isEmpty, let i = full.lastIndex(of: "Directives (do these now):") {
            lines.append("Directives of that turn:")
            lines += full[(i + 1)...]
        }
        return lines.joined(separator: "\n")
    }

    /// One plain sentence about the editor and the last run, placed right under the clock so it
    /// can't be missed: a small talker once said "go ahead and write the code" with passing code
    /// on screen, the run result buried under the code listing.
    var workSoFar: String {
        let clock = DossierRenderer.clock
        if format == .card { return "Work so far: a card is answered aloud; there is nothing to write." }
        if format == .story {
            guard !code.trimmed.isEmpty else { return "Work so far: their story's fields are empty." }
            return "Work so far: their story as written is below" + (codeEditedAgo.map { " (last edit \(clock($0)) ago)." } ?? ".")
        }
        if format == .systemDesign {
            guard let drewAgo else { return "Work so far: nothing is on the whiteboard yet." }
            return "Work so far: they have drawn on the whiteboard (last stroke \(clock(drewAgo)) ago); the newest picture shows it."
        }
        var s = "Work so far: "
        let written = linesWritten ?? code.split(separator: "\n").filter { !String($0).trimmed.isEmpty }.count
        if code.trimmed.isEmpty {
            s += "the editor is empty"
        } else if written == 0 {
            s += "nothing written yet beyond the starter code"
        } else {
            s += "they have written \(written) line\(written == 1 ? "" : "s") of code"
            if let ago = codeEditedAgo { s += " (last edit \(clock(ago)) ago)" }
        }
        guard let run = lastRun else { return s + "; no test run yet." }
        s += "; the last run"
        if let at = lastRunAt { s += ", at \(clock(at))," }
        s += " " + Self.outcome(run)
        if let edited = codeEditedAgo, let ran = lastRunAgo, edited < ran {
            s += ", and they have edited the code since."
        } else {
            s += "."
        }
        return s
    }

    static func outcome(_ run: RunResult) -> String {
        let counts = "\(run.passedCount) of \(run.cases.count)"
        switch run.status {
        case .passed, .failed: return "passed \(counts) tests" + (run.passedEveryTest ? " (all of them)" : "")
        case .compileError: return RunWording(run).verb
        case .runtimeError: return "hit a runtime error (\(counts) tests passed)"
        case .timeout: return "timed out (\(counts) tests passed before that)"
        case .memoryLimit: return "ran out of memory"
        case .unavailable, .internalError: return "couldn't run (a problem with the runner, not their code)"
        }
    }

    static func notebookLines(_ n: Notebook, phase: Phase, readyLines: Bool = true, dueHint: Bool = true) -> [String] {
        var out: [String] = []
        if !n.summary.trimmed.isEmpty { out.append("Summary: \(n.summary.trimmed)") }
        if n.understanding.level != .unknown {
            out.append("Understanding: \(n.understanding.level.rawValue). \(n.understanding.evidence.trimmed)".trimmed)
        }
        if n.approach.correctness != .none || !n.approach.description.isEmpty {
            var s = "Approach: \(n.approach.description.trimmed) [\(n.approach.current)] - \(n.approach.correctness.rawValue)"
            if let t = n.approach.timeComplexity { s += "; time \(t)" }
            if let sp = n.approach.spaceComplexity { s += ", space \(sp)" }
            if !n.approach.concerns.isEmpty { s += ". Concerns: " + n.approach.concerns.joined(separator: "; ") }
            out.append(s)
        }
        if !n.codeReview.bugs.isEmpty {
            let caveat = phase == .coding ? " (don't raise these while they're coding)" : ""
            out.append("Code issues\(caveat):")
            out += n.codeReview.bugs.map { b in
                let line = b.line.map { "line \($0), " } ?? ""
                let exposed = b.exposedBy.map { " Exposed by: \($0)" } ?? ""
                return "  - \(line)\(b.severity.rawValue): \(b.description)\(exposed)"
            }
        }
        if !n.codeReview.missingEdgeCases.isEmpty {
            out.append("Edge cases not handled yet: " + n.codeReview.missingEdgeCases.joined(separator: "; "))
        }
        if dueHint, n.hint.due, let level = n.hint.nextLevel {
            out.append("A hint is due (level \(level))" + (n.hint.wording.map { ": \($0)" } ?? "."))
        }
        if let move = n.phaseAdvice.moveTo {
            out.append("Suggested next: \(move.displayName.lowercased()). \(n.phaseAdvice.reason.trimmed)".trimmed)
        }
        if readyLines && !n.playbook.isEmpty {
            out.append("Ready lines (use or adapt one when it fits; don't force them):")
            out += n.playbook.map { "  - If \($0.condition.trimmed): \"\($0.say.trimmed)\"" }
        }
        return out
    }

    /// Code with line numbers. Over the limits, keeps the top third and bottom two thirds
    /// (where the candidate is usually working) and marks what was skipped.
    public static func numberedExcerpt(_ code: String, maxLines: Int, maxChars: Int) -> String {
        numberedLines(code, maxLines: maxLines, maxChars: maxChars).map(\.rendered).joined(separator: "\n")
    }

    /// The excerpt line by line, each with what it shows: what the report's citations are
    /// resolved against, so a cited line is always one the report model was shown.
    public static func numberedLines(_ code: String, maxLines: Int, maxChars: Int) -> [ListingLine] {
        if BuildProjectText.isProject(code) { return BuildProjectText.numberedLines(code, maxLines: maxLines, maxChars: maxChars) }
        let all = code.split(separator: "\n", omittingEmptySubsequences: false).map(String.init)
        let width = String(all.count).count
        func numbered(_ i: Int) -> ListingLine {
            let n = String(i + 1)
            return ListingLine(number: i + 1, path: nil, text: all[i], rendered: String(repeating: " ", count: width - n.count) + n + "| " + all[i])
        }
        var keep = Array(all.indices)
        if all.count > maxLines {
            let head = maxLines / 3
            keep = Array(0..<head) + Array((all.count - (maxLines - head))..<all.count)
        }
        while keep.count > 4 && keep.map({ all[$0].count + width + 3 }).reduce(0, +) > maxChars {
            keep.remove(at: keep.count / 3)
        }
        var out: [ListingLine] = []
        var previous: Int?
        for i in keep {
            if let p = previous, i > p + 1 { out.append(ListingLine(marker: "   ... (\(i - p - 1) lines omitted) ...")) }
            out.append(numbered(i))
            previous = i
        }
        return out
    }
}

/// One line of a numbered code listing as it is printed: a line of code with its number (and its
/// file, in a project), or a header or marker with neither.
public struct ListingLine: Sendable, Hashable {
    public var number: Int?
    public var path: String?
    /// The code itself, without the number in front; empty for a header or marker.
    public var text: String
    public var rendered: String

    init(number: Int, path: String?, text: String, rendered: String) {
        self.number = number; self.path = path; self.text = text; self.rendered = rendered
    }

    init(marker: String) { number = nil; path = nil; text = ""; rendered = marker }
}
