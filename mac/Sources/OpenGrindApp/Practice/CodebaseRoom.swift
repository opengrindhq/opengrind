import Foundation
import Observation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession

/// What a Practice room holds for a Codebase question: the session, which keeps the project, the phases, the
/// assistant and the work log, and the room's own view state. `PracticeModel+Codebase.swift` keeps the session in step with the
/// editor page, so every open, edit, paste and copy reaches the work log.
///
/// The room shows only what `CodebaseSession` says it may: the open phases' example tests in full, and of a large test only its
/// number, whether it passed and how long it took. A run of the round judges no hidden edge test, so none reaches a view before
/// Finish; Finish's verdict is shown in History, as counts per phase.
@MainActor @Observable
final class CodebaseRoom {
    let session: CodebaseSession
    /// The project as the tree and the tabs show it. Its texts follow the session's; the session's are what runs.
    var files: BuildFiles
    /// The files as the round started, which the tree's change marks and the Changes list compare with.
    let start: [String: String]
    /// The read-only view of the open phases' example tests is on screen in place of the editor.
    var showsTests = false
    /// What is typed to the assistant and not sent yet.
    var prompt = ""
    /// Why the last prompt failed, said under the field.
    var askProblem: String?
    /// The typed answers to explain questions: drafts until Submit saves them all. After it, an edited one is saved on its own.
    var answerDrafts: [String: String] = [:]
    /// The task column's tab as chosen, and how many phases were open then: a phase that opens after it puts The brief back on
    /// screen (`CodebaseExplain.tab`). It opens on The brief.
    private var chosenTab = CodebaseTaskTab.brief
    private var tabChosenAt = 1
    /// The explain question whose card was opened; nil leaves it to `CodebaseExplain.openQuestion`.
    private var chosenQuestion: String?
    /// The editor's selection while it spans text: what ⌘L cites and ⌘K asks about.
    var selection: CodebaseLines?
    /// The chips in the assistant's field: the open file, ⌘K's lines, @ files and a failing test (`CodebasePromptContext`).
    var context = CodebasePromptContext()
    /// The lines the next prompt to the assistant is about (⌘K): a chip in its field until the prompt is sent or the chip removed.
    var promptLines: CodebaseLines? {
        get { context.lines }
        set { context.lines = newValue }
    }
    /// The row the @ picker has picked, from 0, moved with the arrow keys.
    var mentionPick = 0
    /// Keys shown so far, by question id (On your own only), and why one couldn't be shown.
    var keyProblem: String?
    /// The phase the last run opened, for the line that says so, until the next run.
    var justOpened: CodebasePhase?
    /// Copy was just pressed on this turn's block, for the button's tick.
    var copied: (turn: Int, block: Int)?
    /// Continue was pressed and the reply has not started again: set before the first await, so a second click finds it.
    var isContinuing = false
    /// Submit in an assessment is under way.
    var isSubmitting = false
    /// Why Submit couldn't judge.
    var submitProblem: String?
    /// Finish's judge is running every test of the open phases.
    var isJudging = false
    /// The question as help's teacher works from it: On your own Practice only, set once what the room holds back
    /// is loaded. Nil means no Ask Sam.
    var helpRound: ProblemDossier?
    /// What the right column's full panel has shown: a reply or an interviewer's line it hasn't is unread, for the hidden column's
    /// tile and the strip. In memory only: a room opened again starts with everything seen.
    private(set) var seen = CodebaseSeen()
    /// The strip's Ask, or a click on it, opened the column: the full panel puts the cursor in its field when it appears.
    var wantsPromptFocus = false
    /// The kickoff card (the plan) is on screen in the editor's place: set as a fresh room opens, and by the step bar's Plan. The
    /// editor stays loaded underneath, as it does under the tests view.
    var showsKickoff = false
    /// The person closed the kickoff card once: the round is under way, so Plan draws the card from their progress.
    var kickoffClosed = false
    /// The phase that just opened, for the "Step N is open" row, until it is closed, a Run starts or about 8 seconds pass.
    var openedStep: CodebasePhase?
    /// An app task's run output shows the whole run's console (what a terminal shows) in place of its list of tests.
    var showsConsole = false
    /// The tests, by id, whose printed output is open under them in an app task's run output.
    var openOutputs: Set<String> = []

    init(session: CodebaseSession) {
        self.session = session
        let project = session.project
        let first = Self.classFile(in: project, signature: session.question.dossier.signature) ?? project.entry
        files = BuildFiles(project: project, openFiles: [first], activeFile: first)
        // The round's own start, not the files now: a resumed practice's project is already changed.
        start = session.original.start[session.language]?.files ?? project.files
        tabChosenAt = session.progress.openCount
    }

    /// A kept practice's own state, as `resume.json` has it: its tabs and the file on screen (those still in the project), the
    /// answers typed and not submitted, and whether the plan's card was closed.
    func restore(_ resume: CodebaseResume) {
        let project = session.project
        let open = resume.openFiles.filter { project.files[$0] != nil }
        let active = project.files[resume.activeFile] != nil ? resume.activeFile : (open.last ?? files.activeFile)
        files = BuildFiles(project: project, openFiles: open.contains(active) ? open : open + [active], activeFile: active)
        let asked = Set(session.question.explain.map(\.id))
        answerDrafts = resume.answerDrafts.filter { asked.contains($0.key) }
        kickoffClosed = resume.kickoffClosed
        tabChosenAt = session.progress.openCount
    }

    /// The file that holds the class the tests call (`class Sheet` in `sheet/sheet.py`), which the room opens on: the entry file is
    /// often a two-line shim that only imports it.
    static func classFile(in project: BuildProject, signature: Signature) -> String? {
        guard case .design(let design) = signature,
              let pattern = try? NSRegularExpression(pattern: "\\bclass\\s+\(NSRegularExpression.escapedPattern(for: design.className))\\b")
        else { return nil }
        return project.files.keys.sorted().first { path in
            guard path != project.entry, let text = project.files[path] else { return false }
            return pattern.firstMatch(in: text, range: NSRange(text.startIndex..., in: text)) != nil
        }
    }

    var format: CodebaseFormat { session.format }
    var question: CodebaseQuestion { session.question }

    /// The open phases' examples, as the tests view shows them: inputs and expected values the room may show.
    var visibleExamples: [Example] {
        let open = Set(session.progress.open.map(\.id))
        return question.dossier.examples.filter { $0.stage.map(open.contains) ?? false }
    }

    /// Continue is on offer under this turn: it ended cut, it is the newest, and no reply is on its way.
    func offersContinue(_ turn: CodebaseChatTurn) -> Bool {
        turn.cut != nil && turn.state == .done && session.chat.last?.id == turn.id && !session.isAsking && !isContinuing
    }

    /// The model a strong pick is allowed: Inherited project only, and only once the assistant has a strong model.
    var offersStrong: Bool { session.rights?.strongOnRequest == true }

    /// Replies the assistant has finished, the failed ones included: one still being written isn't read yet.
    var finishedReplies: Int { session.chat.filter { $0.state != .streaming }.count }

    /// A finished reply, or one of the interviewer's `said` lines, that the full panel hasn't shown.
    func hasUnread(said: Int = 0) -> Bool { seen.hasUnread(replies: finishedReplies, said: said) }

    /// The full panel is on screen with the assistant open: every finished reply is seen.
    func repliesSeen() {
        let replies = finishedReplies
        if replies > seen.replies { seen.mark(replies: replies) }
    }

    /// The full panel is on screen with the interviewer open: their `said` lines so far are seen.
    func saidSeen(_ said: Int) {
        if said > seen.said { seen.mark(said: said) }
    }

    /// Something worth a History row: an edit, a paste, a copy, a prompt, a run, a Submit or an answer, typed or saved. Opening files
    /// isn't.
    var hasWork: Bool {
        let kinds: Set<String> = ["edit", "rename", "paste", "copy", "prompt", "run"]
        return session.log.lines.contains { kinds.contains($0.action.kind) } || session.submission != nil || !session.progress.answers.isEmpty
            || !answeredIDs.isEmpty
    }

    // MARK: - The explain step

    /// The tab on screen while the question has explain questions.
    var taskTab: CodebaseTaskTab { CodebaseExplain.tab(chosen: chosenTab, chosenAt: tabChosenAt, openNow: session.progress.openCount) }

    func chooseTab(_ tab: CodebaseTaskTab) {
        chosenTab = tab
        tabChosenAt = session.progress.openCount
    }

    /// A typed answer, kept as a draft. The card typed in stays open: the rule's own pick would move on once it has text.
    func setDraft(_ id: String, _ text: String) {
        if chosenQuestion == nil { chosenQuestion = id }
        answerDrafts[id] = text
    }

    /// Submit: every answer saved at once, in order, which opens the next phase. The drafts go, and no card is open.
    func submitAnswers() throws {
        let texts = answerTexts
        for id in questionIDs { try session.answer(id, texts[id] ?? "") }
        answerDrafts = [:]
        openCard(nil)
    }

    /// The open explain questions' ids, in order.
    var questionIDs: [String] { session.openQuestions.map(\.id) }
    /// What each answer reads now: its draft, else what was saved.
    var answerTexts: [String: String] { CodebaseExplain.texts(saved: session.progress.answers, drafts: answerDrafts) }
    /// The open explain questions with text, saved or drafted, in order.
    var answeredIDs: [String] { CodebaseExplain.answered(questionIDs, texts: answerTexts) }
    /// How many open explain questions have text, saved or drafted, of `questionCount`: the step bar's "1/3 answered".
    var answeredCount: Int { answeredIDs.count }
    var questionCount: Int { questionIDs.count }
    /// The explain step waits for Submit.
    var answersDue: Bool { CodebaseExplain.isDue(session.progress) }

    /// The round is under way: the card was closed once, or a step past the first is open, or an answer or a run was made. Plan then
    /// draws the card from the step bar's states, with a way back, rather than as the fresh plan.
    var hasStarted: Bool { kickoffClosed || session.progress.openCount > 1 || answeredCount > 0 || session.lastRun != nil }

    /// The question whose card is open.
    var openQuestion: String? {
        CodebaseExplain.openQuestion(chosen: chosenQuestion, ids: questionIDs, answered: Set(answeredIDs), due: answersDue)
    }

    /// Opens a question's card (closing the one open); nil leaves it to the rule.
    func openCard(_ id: String?) { chosenQuestion = id }

    /// The open question's number, for "Cite in question 3".
    var openQuestionNumber: Int? { openQuestion.flatMap { questionIDs.firstIndex(of: $0) }.map { $0 + 1 } }

    /// ⌘L has somewhere to go: lines are selected and a question's card is open.
    var canCite: Bool { selection != nil && openQuestion != nil }

    /// The file the open file's chip names: the editor's active tab while the code is on screen, none over the tests view.
    var activeFile: String? { showsTests ? nil : files.activeFile }

    /// The open file's chip, when it shows.
    var openFileChip: String? { context.openFile(active: activeFile, in: session.project) }

    /// The @ picker's rows while an @ ends the prompt; nil when it is closed.
    var mentionPicks: [String]? {
        guard let query = CodebasePromptContext.mention(in: prompt) else { return nil }
        // The open tabs first, as Go to file lists them.
        let all = session.project.files.keys.sorted()
        return context.picks(query, paths: files.openFiles.filter(all.contains) + all.filter { !files.openFiles.contains($0) })
    }

    /// An answer's citations, as its chips show them: only the project's files count.
    func citations(_ id: String) -> [CodebaseLines] {
        CodebaseExplain.citations(in: answerTexts[id] ?? "", files: Array(session.project.files.keys))
    }
}

/// How much of the right column the person has seen: finished replies and interviewer lines, as counts (both only grow).
struct CodebaseSeen: Equatable {
    private(set) var replies = 0
    private(set) var said = 0

    func hasUnread(replies: Int, said: Int) -> Bool { replies > self.replies || said > self.said }

    mutating func mark(replies: Int? = nil, said: Int? = nil) {
        if let replies { self.replies = max(self.replies, replies) }
        if let said { self.said = max(self.said, said) }
    }
}

/// One phase's line in the output: its tests in order, and for each only what the room may show.
struct CodebaseOutputRow: Equatable, Identifiable {
    struct Test: Equatable, Identifiable {
        enum Kind: Equatable { case example, hidden, large }
        /// An example's own id; a hidden or large test's place in its phase ("hidden-2"), never its real id, which names the edge it checks.
        var id: String
        var kind: Kind = .example
        /// What the output calls it: an example's id, or "Large test 2". A hidden test is never named, only counted.
        var name: String = ""
        var passed: Bool
        /// An example's input, expected and actual; nil for a hidden or large test, whose values stay held back.
        var example: Example? = nil
        var actual: String? = nil
        /// An example's expected and actual values, for the output to print the same way with what differs in bold.
        var expectedValue: JSONValue? = nil
        var actualValue: JSONValue? = nil
        var error: String? = nil
        /// A large test's time taken and its limit, in milliseconds.
        var timeMs: Double? = nil
        var limitMs: Int? = nil
        var timedOut = false
        /// Why it failed: a wrong answer is not a slow one. Nil for a test that passed.
        var failure: CodebaseTestFailure? = nil
        /// What its Copy puts on the pasteboard: the name, input, expected and actual output as labelled plain text, with a large
        /// test's input left out (it is held back) and said so.
        var copyText: String = ""
    }

    var id: String
    var title: String
    var tests: [Test]
    var passed: Int { tests.filter(\.passed).count }
}

extension CodebaseRoom {
    /// The run as the output shows it, phase by phase in the question's order. What a hidden test held is dropped here, so no
    /// view can show it: a hidden test is its id, its verdict and, when it is large, its time.
    static func rows(of run: CodebaseRun, question: CodebaseQuestion, language: CodeLanguage) -> [CodebaseOutputRow] {
        let tests = Dictionary(run.dossier.tests.map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        let examples = Dictionary(zip(question.dossier.tests.filter(\.visible).map(\.id), question.dossier.examples), uniquingKeysWith: { first, _ in first })
        return question.phases.compactMap { phase in
            let cases = run.result.testedCases.filter { tests[$0.testID]?.stage == phase.id }
            guard !cases.isEmpty else { return nil }
            var hidden = 0, large = 0
            let shown = cases.map { result -> CodebaseOutputRow.Test in
                let test = tests[result.testID]
                let timeOut = result.outcome == .timeout
                let failure = result.passed ? nil : CodebaseTestFailure(result.status)
                if let limit = test?.timeMs {
                    large += 1
                    var one = CodebaseOutputRow.Test(
                        id: "large-\(large)", kind: .large, name: "Large test \(large)", passed: result.passed, timeMs: result.timeMs,
                        limitMs: limit.milliseconds(for: language), timedOut: timeOut, failure: failure)
                    one.copyText = copyText(one)
                    return one
                }
                guard test?.visible == true else {
                    hidden += 1
                    return CodebaseOutputRow.Test(id: "hidden-\(hidden)", kind: .hidden, passed: result.passed, timedOut: timeOut, failure: failure)
                }
                var one = CodebaseOutputRow.Test(
                    id: result.testID, kind: .example, name: result.testID, passed: result.passed, example: examples[result.testID],
                    actual: result.actual.map(CodebaseRoom.render), expectedValue: test?.expected ?? result.expected, actualValue: result.actual,
                    error: result.error, timedOut: timeOut, failure: failure)
                one.copyText = copyText(one)
                return one
            }
            return CodebaseOutputRow(id: phase.id, title: phase.title, tests: shown)
        }
    }

    /// A failing test as its Ask attaches it: its name, and what Copy would give but the name, so the assistant reads the same
    /// labelled input, expected and actual output the person sees. A large test's input stays held back.
    static func failureNote(_ test: CodebaseOutputRow.Test) -> CodebaseFailureNote {
        CodebaseFailureNote(test: test.name, message: copyText(test).split(separator: "\n", omittingEmptySubsequences: false).dropFirst().joined(separator: "\n"))
    }

    /// One test as labelled plain text for Copy: the name, then the input, expected and actual output (an example's own values; a
    /// large test's input stays held back and the text says so), so a person pasting it elsewhere never pairs one test's input with
    /// another's output.
    static func copyText(_ test: CodebaseOutputRow.Test) -> String {
        var lines = ["Test: \(test.name)", "Result: " + (test.failure?.label ?? "passed")]
        switch test.kind {
        case .example:
            lines.append("Input: " + (test.example?.input ?? "(not shown)"))
            lines.append("Expected: " + (test.expectedValue.map(render) ?? test.example?.output ?? "(not shown)"))
            lines.append("Actual: " + (test.actual ?? "(nothing returned)"))
            if let error = test.error, !error.isEmpty { lines.append("Error: \(error)") }
        case .large:
            lines.append("Input: a large file the room keeps back; it is not shown")
            if let time = CodebaseOutput.time(test) { lines.append("Time: \(time)") }
        case .hidden:
            break
        }
        return lines.joined(separator: "\n")
    }

    /// The printed output of the example tests only: a hidden test's printing could carry its input.
    static func printed(of run: CodebaseRun) -> String {
        let visible = Set(run.dossier.tests.filter { $0.visible && $0.timeMs == nil }.map(\.id))
        return run.result.testedCases.filter { visible.contains($0.testID) && !$0.stdout.isEmpty }
            .map { "\($0.testID)\n\($0.stdout.trimmingCharacters(in: .newlines))" }.joined(separator: "\n\n")
    }

    /// A value as the question's examples print it (`[null, null, "2"]`): expected and got must read the same way, or a test that
    /// failed on one value looked as if it failed on the spacing (21 Nov).
    static func render(_ value: JSONValue) -> String { CatalogQuestion.render(value) }
}

/// Expected and got, each cut into the parts the output prints, with the parts that differ marked: for two lists, the items that
/// aren't the same at the same place (an item one list lacks counts); for two texts, the characters between what they share at the
/// start and at the end; for anything else, the whole value. Parts are compared as printed, so 2 and 2.0 differ as they read.
struct ValueComparison: Equatable {
    struct Part: Equatable {
        var text: String
        var differs = false
    }

    var expected: [Part]
    var got: [Part]

    static func compare(expected: JSONValue, got: JSONValue) -> ValueComparison {
        guard case .array(let wanted) = expected, case .array(let had) = got else {
            let e = CatalogQuestion.render(expected), g = CatalogQuestion.render(got)
            if e != g, case .string = expected, case .string = got { return characters(e, g) }
            return ValueComparison(expected: [Part(text: e, differs: e != g)], got: [Part(text: g, differs: e != g)])
        }
        let e = wanted.map(CatalogQuestion.render), g = had.map(CatalogQuestion.render)
        func parts(_ items: [String], against other: [String]) -> [Part] {
            var out = [Part(text: "[")]
            for (index, item) in items.enumerated() {
                if index > 0 { out.append(Part(text: ", ")) }
                out.append(Part(text: item, differs: index >= other.count || other[index] != item))
            }
            out.append(Part(text: "]"))
            return out
        }
        return ValueComparison(expected: parts(e, against: g), got: parts(g, against: e))
    }

    /// Two texts: what they share at the start and at the end plain, the middle marked.
    static func characters(_ expected: String, _ got: String) -> ValueComparison {
        let wanted = Array(expected), had = Array(got)
        var start = 0
        while start < wanted.count, start < had.count, wanted[start] == had[start] { start += 1 }
        var end = 0
        while end < wanted.count - start, end < had.count - start, wanted[wanted.count - 1 - end] == had[had.count - 1 - end] { end += 1 }
        func cut(_ text: [Character]) -> [Part] {
            [Part(text: String(text[..<start])), Part(text: String(text[start..<(text.count - end)]), differs: true),
             Part(text: String(text[(text.count - end)...]))].filter { !$0.text.isEmpty }
        }
        return ValueComparison(expected: cut(wanted), got: cut(had))
    }
}
