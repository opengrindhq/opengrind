import AppKit
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession

/// `--codebase-tour` with `OPENGRIND_TOUR_FIXES=1` (27 Nov): the room states a second round of practice found wrong, drawn
/// so each can be looked at. A Code reading room on its Explain phase (the answers with the column, the brief folded, why Run is off,
/// what the assistant can't see), an answer typed over several lines, a long assistant reply that stops at the output limit with
/// Continue and then the rest, and a run whose failing tests say why each failed, with a Copy on each. Always on the demo's stand-in
/// assistant, which reaches no provider.
extension CodebaseRoomTour {
    static func fixes(_ app: AppModel, entry: CatalogEntry, snap: (String, Double) async -> Void, note: (String) -> Void) async {
        guard entry.codebaseFormats.contains(.codeReading) else { note("fixes: \(question) has no Code reading format"); return }
        app.codebaseFormatChoice[question] = .codeReading
        app.startSession(on: question, kind: .practice)
        guard let sheet = app.codebaseStart else { note("fixes: no start sheet"); return }
        app.startCodebaseFromSheet(sheet)
        guard await until(timeout: 20, { app.practice?.codebase != nil }), let model = app.practice, let codebase = model.codebase,
              await until(timeout: 20, { model.editor.isReady }) else { note("fixes: no room"); return }
        note("fixes: \(codebase.format.rawValue) in \(model.language.displayName); Run says: \(codebase.session.progress.runLockedReason ?? "nothing")")
        await snap("fixes-explain-open", 3)

        // An answer typed over lines, and the brief opened.
        if let first = codebase.session.openQuestions.first {
            codebase.answerDrafts[first.id] = "The smaller zone wins.\nA tie goes to the one that was drawn first,\nnot the one with the shorter name."
        }
        await snap("fixes-explain-typed", 1.5)

        // A long reply that stops at the output limit, then Continue.
        codebase.prompt = "ok " + CodebaseDemoAssistant.longAnswerPrompt
        model.askAssistant()
        _ = await until(timeout: 20) { codebase.session.chat.last?.state == .done }
        note("fixes: reply cut \(codebase.session.chat.last?.cut != nil)")
        await snap("fixes-reply-cut", 2)
        model.continueAssistant()
        _ = await until(timeout: 20) { codebase.session.chat.last?.cut == nil && codebase.session.chat.last?.state == .done }
        note("fixes: after Continue, one turn \(codebase.session.chat.count == 1), cut \(codebase.session.chat.last?.cut != nil), "
            + "reply line \(codebase.session.log.lines.filter { $0.action.kind == "reply" }.count)")
        await snap("fixes-reply-continued", 2)

        // Every answer saved: the next phase opens, and a run shows why its failing tests failed.
        for question in codebase.session.openQuestions {
            codebase.answerDrafts[question.id] = codebase.answerDrafts[question.id] ?? "It checks whether the point is inside the zone."
            model.saveExplainAnswer(question.id)
        }
        note("fixes: after the answers, Run says: \(codebase.session.progress.runLockedReason ?? "nothing"); open \(codebase.session.progress.open.map(\.id))")
        model.run()
        _ = await until(timeout: 120) { !model.isRunningCode && codebase.session.lastRun != nil }
        await snap("fixes-run-failed", 3)
        if let run = codebase.session.lastRun {
            let rows = CodebaseRoom.rows(of: run, question: codebase.question, language: model.language)
            for test in rows.flatMap(\.tests) where !test.passed {
                note("fixes: \(test.name) failed as \(test.failure?.label ?? "unknown")\n" + test.copyText.split(separator: "\n").map { "    " + $0 }.joined(separator: "\n"))
            }
            note("fixes: work log run line \(String(describing: codebase.session.log.lines.last(where: { $0.action.kind == "run" })?.failed?.text))")
        }
        app.practice?.close()
        app.clearPractice()
        await largeTests(app, snap: snap, note: note)
    }

    /// A room on a stand-in runner that passes every example and ends the large tests four different ways, so how each is drawn can be
    /// looked at: the real runner would need code that fails them just so.
    private static func largeTests(_ app: AppModel, snap: (String, Double) async -> Void, note: (String) -> Void) async {
        guard let folder = app.options.catalogDirectory, let page = try? Data(contentsOf: folder.appending(path: "q/\(question).json")),
              let q = try? CodebasePage.question(page: page), let session = try? CodebaseSession(
                  question: q, format: .onYourOwn, language: .python, runner: LargeTestStandIn(), clock: SystemClock()) else {
            return note("fixes: no question for the large tests")
        }
        for explain in session.openQuestions { try? session.answer(explain.id, "A few sentences.") }
        let model = PracticeModel(
            problem: q.dossier, language: .python, isRandom: false, settings: app.settings, runner: app.runner, store: nil,
            clock: SystemClock(), appIsDark: false, codebase: session)
        app.showPractice(model)
        guard await until(timeout: 20, { model.editor.isReady }) else { return note("fixes: the stand-in room's editor never loaded") }
        for _ in 0..<2 {
            model.run()
            _ = await until(timeout: 20) { !model.isRunningCode }
        }
        _ = await until(timeout: 5) { session.progress.openTestPhases.count == 2 }
        model.run()
        _ = await until(timeout: 20) { !model.isRunningCode && session.lastRun != nil }
        await snap("fixes-large-tests", 2)
        if let run = session.lastRun {
            for test in CodebaseRoom.rows(of: run, question: q, language: .python).flatMap(\.tests) where test.kind == .large {
                note("fixes: \(CodebaseOutput.largeLine(test))")
            }
        }
        let lastRunLine = session.log.lines.last { $0.action.kind == "run" }
        let why: String = lastRunLine?.failed?.text ?? "none"
        note("fixes: work log run line failed: " + why)
        model.close()
        app.clearPractice()
    }

    private static func until(timeout: Double = 15, _ done: () -> Bool) async -> Bool {
        let deadline = Date().addingTimeInterval(timeout)
        while !done() {
            if Date() >= deadline { return false }
            try? await Task.sleep(for: .milliseconds(120))
        }
        return true
    }
}

/// Passes every example and ends the large tests in turn as a wrong answer, too slow, a crash and out of memory; any more pass.
final class LargeTestStandIn: CodeRunner {
    func availableLanguages() async -> [CodeLanguage] { [.python] }

    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        var large = 0
        let ends: [CaseResult.Outcome] = [.wrong, .timeout, .error, .memoryLimit]
        let cases = tests.map { test -> CaseResult in
            guard test.timeMs != nil else {
                return CaseResult(testID: test.id, passed: true, visible: test.visible, args: test.args, expected: test.expected,
                                  actual: test.expected, timeMs: 3, outcome: .passed)
            }
            defer { large += 1 }
            let outcome = large < ends.count ? ends[large] : .passed
            return CaseResult(testID: test.id, passed: outcome == .passed, visible: test.visible, args: [], expected: .null, actual: nil,
                              timeMs: outcome == .timeout ? 4000 : 850, outcome: outcome)
        }
        return RunResult(status: cases.allSatisfy(\.passed) ? .passed : .failed, language: language, cases: cases, wallTimeMs: 900)
    }
}
