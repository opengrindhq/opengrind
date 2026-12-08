import Foundation
import OpenGrindCore
import OpenGrindSession

/// Resume practice: a Codebase practice left unfinished (PracticeModel+Resume.swift) opened again from its question's start sheet
/// or from History, and Start fresh over it, which asks first and throws it away.
extension AppModel {
    /// The newest practice kept on a Codebase question, read from the sessions folder now (a Back a moment ago may not be in History
    /// as loaded yet); nil when there is none.
    func keptCodebase(for id: String) async -> CodebaseKept? {
        let store = store
        return await Task.detached { store.keptCodebasePractice(question: id) }.value
    }

    /// Resume practice: the kept practice's room as it was left, in its own format and language, its clock carrying on and its
    /// assistant keeping its chat. A With AI format's assistant is built again now, as Start builds one.
    func resumeCodebase(_ kept: CodebaseKept, sheet: CodebaseStartModel? = nil) {
        guard practiceOpening == nil, canStartSomethingNew else { return }
        let id = kept.attempt.question
        practiceOpening = id
        sheet?.isStarting = true
        sheet?.failure = nil
        Task { [self] in
            defer { practiceOpening = nil }
            do {
                let question = try await loadCodebaseQuestion(id: id)
                try await enterCodebase(question, format: kept.format, model: .fast, sheet: sheet, kept: kept)
            } catch {
                Log.error("Codebase practice on \(id) didn't resume: \(error.localizedDescription)", Log.interview)
                if let sheet, codebaseStart === sheet {
                    sheet.failure = error.localizedDescription
                    sheet.isStarting = false
                } else {
                    appProblem = "The practice couldn't be resumed: \(error.localizedDescription)"
                }
            }
        }
    }

    /// History's Resume: the start sheet isn't needed, the kept practice already says how it runs.
    func resumeCodebase(entry: SessionHistoryEntry) {
        guard let kept = SessionStore.kept(entry) else {
            appProblem = "This practice can't be resumed: its files are missing or damaged."
            return
        }
        resumeCodebase(kept)
    }

    /// Start fresh over a kept practice, once the sheet has asked: every practice kept on the question is thrown away (a language's
    /// Start over keeps one per language), then the sheet starts as Start does.
    func discardKeptCodebase(on sheet: CodebaseStartModel) async {
        guard let kept = sheet.kept else { return }
        let store = store
        let question = kept.attempt.question
        do {
            let all = await Task.detached { store.keptCodebasePractices(question: question) }.value
            for each in all { try store.delete(id: each.entry.id) }
            if FileManager.default.fileExists(atPath: kept.entry.directory.path) { try store.delete(id: kept.entry.id) }
        } catch {
            sheet.failure = "The unfinished practice couldn't be thrown away: \(error.localizedDescription)"
            return
        }
        Log.notice("Kept Codebase practice on \(kept.attempt.question) thrown away for a fresh start", Log.interview)
        sheet.kept = nil
        sheet.asksToDiscard = false
        await reloadHistory()
    }
}
