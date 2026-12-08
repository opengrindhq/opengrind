import Foundation
import OpenGrindCore
import OpenGrindSession

/// A Codebase practice kept to resume. Back, quitting and a crash leave it unfinished rather than ending it: the session directory
/// holds the attempt as it stands (`SessionStore.keepCodebasePractice`), kept again a moment after each change, and Resume practice
/// opens the room on it again. Finish saves into the same directory, so the report, the review and the work log read the whole
/// practice.
extension PracticeModel {
    /// Leaving keeps this room to resume rather than ending it: a Codebase practice only (`CodebaseResume.keeps` says why).
    var keepsToResume: Bool { codebase != nil && CodebaseResume.keeps(interview: codebaseInterview != nil, assessment: assessment != nil) }

    /// What `resume.json` keeps now.
    func codebaseResume() -> CodebaseResume? {
        guard let codebase else { return nil }
        let session = codebase.session
        return CodebaseResume(
            step: session.progress.openCount, steps: session.phases.count, seconds: attemptTime, gatePassed: session.progress.passed,
            openFiles: codebase.files.openFiles, activeFile: codebase.files.activeFile, answerDrafts: codebase.answerDrafts,
            revealedKeys: session.revealedKeys, reading: markdownPreviews.shown.sorted(), helpSessions: helpSessions,
            kickoffClosed: codebase.kickoffClosed || codebase.hasStarted)
    }

    /// Keeps the practice as it is now, when it keeps at all and has anything in it. False when the keep failed (`saveProblem` says
    /// why); true otherwise, a keep with nothing to keep included.
    @discardableResult
    func keepCodebaseNow() -> Bool {
        keepTask?.cancel()
        keepTask = nil
        guard keepsToResume, let codebase, let store, !isFinished, !closed, hasWork, let resume = codebaseResume() else { return true }
        do {
            keptDirectory = try store.keepCodebasePractice(
                codebase.session.attempt(), resume: resume, question: codebase.question, startedAt: startedAt,
                candidateName: settings.interview.candidateName, settings: settings, into: keptDirectory)
            noteDraftSave(problem: nil)
            return true
        } catch {
            Log.error("Codebase practice not kept: \(error.localizedDescription)", Log.interview)
            noteDraftSave(problem: error.localizedDescription)
            return false
        }
    }

    /// Keeps the practice again once the work pauses: after an edit, a run, an answer or a reply.
    func scheduleCodebaseKeep() {
        guard keepsToResume, store != nil, !isFinished, !closed, let pause = keepPause else { return }
        keepTask?.cancel()
        keepTask = Task { [weak self] in
            try? await Task.sleep(for: pause)
            guard !Task.isCancelled else { return }
            self?.keepCodebaseNow()
        }
    }

    /// Reads the page, then keeps: Back and quitting. Help on is ended first and saved as its own session, so the kept practice
    /// lists it. False when the keep failed.
    @discardableResult
    func flushCodebaseKeep() async -> Bool {
        guard keepsToResume, !isFinished else { return true }
        await syncCodebaseFromPage()
        await endCodebaseHelp()
        return keepCodebaseNow()
    }

    /// The Markdown files a kept practice read as text, read as text again; the rest show their source.
    func restoreReading(_ reading: [String]) {
        guard let files = projectFiles else { return }
        let wanted = Set(reading.filter { files.project.files[$0] != nil })
        for path in markdownPreviews.shown where !wanted.contains(path) {
            markdownPreviews.showSource(path)
            editor.setPreview(path: path, html: nil)
        }
        for path in wanted.sorted() where !markdownPreviews.isShown(path) && markdownPreviews.toggle(path) {
            editor.setPreview(path: path, html: MarkdownHTML.render(files.project.files[path] ?? ""))
        }
    }
}
