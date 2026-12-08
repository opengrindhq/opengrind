import Foundation
import OpenGrindCore
import OpenGrindSession

/// Changing the editor's language in practice: the room's picker and drafts, with no session
/// behind them (docs/mac/ui.md § Changing language).
extension PracticeModel: LanguageSwitching {
    var language: CodeLanguage { drafts.language }

    /// A Codebase room's session is in one language, so another is a new attempt (`restartCodebase`). The menu is off while help is
    /// on, whose session is tied to this attempt, and for a whole Interview, whose interviewer has the project in its language.
    var canSwitchLanguage: Bool {
        guard !isFinished, !isRunningCode, !isSwitchingLanguage else { return false }
        guard let codebase else { return true }
        return codebaseInterview == nil && !codebaseHelpLive && !isHelpOn && !codebase.isSubmitting && !codebase.isJudging
            && !codebase.session.isAsking && !codebase.session.isRunning && restartCodebase != nil
    }

    /// The languages a Codebase project comes in; every other room offers what its starters do.
    var offeredLanguages: [CodeLanguage] { codebase?.question.languages ?? drafts.available }

    /// After work, another language starts the attempt over, so the menu and the bar say so.
    var languageStartsOver: Bool { codebase != nil && hasWork }

    /// An app task's languages are its frameworks: the room is in Spring Boot, not in Java.
    func languageTitle(_ language: CodeLanguage) -> String {
        codebase?.question.frameworks.first { $0.language == language }?.title ?? language.displayName
    }

    /// A Build room has its files in the row below, so the tab says what it is rather than repeat one of them.
    var codeTabFile: String? { build == nil && codebase == nil ? nil : "Code" }

    func requestLanguage(_ target: CodeLanguage) {
        guard canSwitchLanguage, target != drafts.language else { return }
        if codebase != nil {
            requestCodebaseLanguage(target)
            return
        }
        Task {
            if let build {
                await syncFilesFromPage()
                if case .switchNow(let target) = drafts.request(target, codeOnScreen: buildCodeForSwitchDecision(build)) {
                    await performBuildLanguageSwitch(to: target)
                }
                return
            }
            let code = await currentCode()
            if case .switchNow(let target) = drafts.request(target, codeOnScreen: code) {
                await performLanguageSwitch(to: target, leaving: code)
            }
        }
    }

    func confirmLanguageSwitch() {
        guard let target = drafts.pending, canSwitchLanguage else { return }
        if codebase != nil {
            Task { await startCodebaseOver(in: target) }
            return
        }
        Task {
            if build != nil {
                await performBuildLanguageSwitch(to: target)
                return
            }
            let code = await currentCode()
            await performLanguageSwitch(to: target, leaving: code)
        }
    }

    func cancelLanguageSwitch() {
        drafts.cancel()
    }

    /// One file of code to put back: not a Build or Codebase room's project.
    var offersResetToStarter: Bool { build == nil && codebase == nil && !problem.isDesign && !problem.isTalk && canSwitchLanguage }

    func resetToStarter() {
        guard offersResetToStarter else { return }
        editor.replaceCode(drafts.starter(for: drafts.language), caret: .start)
        editor.focus()
        Log.notice("Practice code reset to the starter", Log.interview)
    }

    /// A Codebase room's menu: before any work the new language opens at once; after work the bar asks first, since this practice
    /// is kept unfinished, to resume, and a new one begins.
    private func requestCodebaseLanguage(_ target: CodeLanguage) {
        guard let codebase, codebase.question.languages.contains(target) else { return }
        Task {
            // An edit the page hasn't reported yet is work too.
            await syncCodebaseFromPage()
            if hasWork {
                drafts.askToStartOver(in: target)
            } else {
                await startCodebaseOver(in: target)
            }
        }
    }

    private func startCodebaseOver(in target: CodeLanguage) async {
        guard canSwitchLanguage else { return }
        isSwitchingLanguage = true
        defer { isSwitchingLanguage = false }
        let opened = await restartCodebase?(target) ?? false
        // The room stays open (its attempt couldn't be saved): the bar goes, and the reason is the app's problem banner.
        if !opened { drafts.cancel() }
    }

    private func performLanguageSwitch(to target: CodeLanguage, leaving: String) async {
        guard canSwitchLanguage, target != drafts.language else { return }
        isSwitchingLanguage = true
        defer { isSwitchingLanguage = false }
        let code = drafts.switchTo(target, leaving: leaving, caret: editor.caret, at: attemptTime)
        editor.setLanguage(target)
        await editor.setCode(code, caret: drafts.caret(for: target, code: code))
        noteCodeOnScreen(code)
        Log.notice("Practice language switched to \(target.displayName)", Log.interview)
    }
}

extension PracticeOutcome {
    /// The outcome with the attempt's final language and its switches, when there were any.
    func withLanguage(_ drafts: EditorDrafts) -> PracticeOutcome {
        guard !drafts.switches.isEmpty else { return self }
        var outcome = self
        outcome.finalLanguage = drafts.language
        outcome.languageSwitches = drafts.switches
        return outcome
    }
}
