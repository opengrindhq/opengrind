import Foundation
import OpenGrindCore

/// Changing the editor's language mid-interview (docs/mac/ui.md § Changing language).
extension InterviewModel: LanguageSwitching {
    var language: CodeLanguage { drafts.language }

    /// A Build round's project is in one language, as a Build practice room's is.
    var canSwitchLanguage: Bool { isLive && !isRunningCode && !isSwitchingLanguage && buildFiles == nil }

    /// The code on screen decides: the starter switches at once, the candidate's own code asks
    /// first (`EditorDrafts.request`).
    func requestLanguage(_ target: CodeLanguage) {
        guard canSwitchLanguage, target != drafts.language else { return }
        // The solution on screen moves to the new language at once: nothing of theirs is on screen to ask about.
        if solutionShown != nil {
            Task { await showSolution(in: target) }
            return
        }
        Task {
            let code = await codeSource() ?? drafts.code(for: drafts.language)
            if case .switchNow(let target) = drafts.request(target, codeOnScreen: code) {
                await performLanguageSwitch(to: target, leaving: code)
            }
        }
    }

    func confirmLanguageSwitch() {
        guard let target = drafts.pending, canSwitchLanguage else { return }
        Task {
            // Read again: the candidate may have typed while the strip was up.
            guard let code = await codeSource() else { return }
            await performLanguageSwitch(to: target, leaving: code)
        }
    }

    func cancelLanguageSwitch() {
        drafts.cancel()
    }

    /// One file of code to put back: not a Build round's project, a Codebase round's or the teacher's code on screen.
    var offersResetToStarter: Bool {
        let problem = setup.problem
        return canSwitchLanguage && solutionShown == nil && !problem.isDesign && !problem.isTalk && problem.codebaseRound == nil
    }

    func resetToStarter() {
        guard offersResetToStarter else { return }
        editor.replaceCode(drafts.starter(for: drafts.language), caret: .start)
        editor.focus()
        Log.notice("Reset to the starter code", Log.interview)
    }

    /// Keeps `leaving` as the old language's draft, shows the new language's code with its
    /// highlighting, and tells the session through the editor queue, after any edit queued
    /// before it. `setCode` raises the editor's version floor, so a change of the old document
    /// still in flight is dropped rather than reaching the engine as the new language's code.
    private func performLanguageSwitch(to target: CodeLanguage, leaving: String) async {
        guard canSwitchLanguage, target != drafts.language else { return }
        isSwitchingLanguage = true
        defer { isSwitchingLanguage = false }
        // Help's switches are on the attempt's clock, as practice's are.
        let code = drafts.switchTo(target, leaving: leaving, caret: editor.caret, at: helpHandover?.clock?() ?? snapshot.elapsed)
        editor.setLanguage(target)
        await editor.setCode(code, caret: drafts.caret(for: target, code: code))
        lastEditedCode = code
        queueLanguageSwitch(to: target, code: code, leaving: leaving)
        Log.notice("Language switched to \(target.displayName)", Log.interview)
    }
}
