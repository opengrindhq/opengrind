import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// The Practice room for a Codebase question. The rules are `CodebaseSession`'s; this keeps it in step with the
/// editor page, so the work log has every open, edit, paste and copy, and the files it runs are the ones on screen.
extension PracticeModel {
    // MARK: - Files

    /// Every file the page has, into the session and the tree: never the debounced feed, when the page can be asked. A file
    /// that changed since the last edit line becomes one.
    func syncCodebaseFromPage() async {
        guard let codebase, !closed, let texts = await projectSource() else { return }
        for (path, text) in texts where codebase.session.project.files[path] != text { codebaseEdited(path, text) }
    }

    /// The page reported a file's text.
    func codebaseEdited(_ path: String, _ text: String) {
        guard let codebase, !isFinished else { return }
        codebase.files.setText(text, for: path)
        codebase.session.edit(file: path, text: text)
        scheduleCodebaseKeep()
    }

    /// The page reported a paste: the session decides whether it was the assistant's.
    func codebasePasted(_ pasted: String, into path: String, code: String) {
        guard let codebase, !isFinished else { return }
        codebase.files.setText(code, for: path)
        codebase.session.paste(pasted, into: path, text: code)
        scheduleCodebaseKeep()
    }

    /// The tests view in place of the editor, or the file it covered.
    func showCodebaseTests(_ shown: Bool) {
        // An app task's tests are files in the tree: there is no tests view to show.
        guard let codebase, !(shown && codebase.session.question.isApp) else { return }
        codebase.showsTests = shown
        if !shown { editor.focus() }
    }

    // MARK: - Run and Submit

    /// Run: the open phases' tests. A ⌘↩ from the page carries the exact text of the file on screen.
    func startCodebaseRun(path: String?, code: String?) {
        guard let codebase, !isRunningCode, !isFinished, !closed else { return }
        isRunningCode = true
        codeTask = Task {
            await syncCodebaseFromPage()
            if let path, let code { codebaseEdited(path, code) }
            editor.clearErrorHighlights()
            codebase.justOpened = nil
            let run = await codebase.session.run()
            if let run { codebaseInterview?.ran(run) }
            if let run { codebaseHelp?.ran(run) }
            if let run {
                lastResult = (run.result, attemptTime)
                // Kept as the room showed it, for a help session's seed: a hidden or large test only as its phase.
                runRecords.append(TestRunRecord(
                    at: attemptTime, code: BuildProjectText.text(codebase.session.project),
                    result: InterviewEngine.codebaseAnonymous(run.result, in: run.dossier)))
                runs += 1
                codebase.justOpened = run.opened.flatMap(codebase.question.phase)
                Log.notice("Codebase run (\(codebase.format.rawValue)): \(run.result.summary)", Log.interview)
            }
            isRunningCode = false
            scheduleCodebaseKeep()
        }
    }

    /// Assessment's Submit: every hidden test. Shown as a count, with no test's values.
    func submitCodebase() {
        guard let codebase, codebase.format.submits, !codebase.isSubmitting, !isRunningCode, !isFinished else { return }
        codebase.isSubmitting = true
        isRunningCode = true
        codeTask = Task {
            await syncCodebaseFromPage()
            codebase.submitProblem = nil
            do {
                let run = try await codebase.session.submit()
                Log.notice("Codebase submit: \(run.result.summary)", Log.interview)
            } catch {
                codebase.submitProblem = error.localizedDescription
            }
            codebase.isSubmitting = false
            isRunningCode = false
        }
    }

    /// Where the last run's error points, in a Codebase project.
    var codebaseErrorLocation: BuildErrorLocation? {
        guard let codebase, let run = codebase.session.lastRun, run.result.status != .passed else { return nil }
        // Only the compiler's or the loader's own message: a hidden test's error could say what it held.
        guard let message = run.result.message else { return nil }
        return BuildErrorLocation.find(in: message, project: codebase.session.project)
    }

    // MARK: - The assistant

    /// Sends what is typed with what its chips attach: ⌘K's lines (the prompt says which) or the open file, @ files and a failing
    /// test. The files go as they are on the page now.
    func askAssistant() {
        guard let codebase, !codebase.session.isAsking, !isFinished else { return }
        let text = codebase.prompt.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !text.isEmpty else { return }
        let sent = CodebaseExplain.prompt(text, about: codebase.promptLines)
        let around = codebase.activeFile == nil ? nil : cursor?.line
        let attaching = codebase.context.attachments(active: codebase.activeFile, cursor: around, in: codebase.session.project)
        codebase.prompt = ""
        codebase.context.sent()
        codebase.askProblem = nil
        Task {
            await syncCodebaseFromPage()
            do {
                try await codebase.session.ask(sent, attaching: attaching)
            } catch {
                codebase.askProblem = error.localizedDescription
                Log.error("Codebase assistant: \(error.localizedDescription)", Log.interview)
            }
            scheduleCodebaseKeep()
        }
    }

    /// Continue, under a reply that was cut short: the assistant carries on from where it stopped, into the same reply.
    func continueAssistant() {
        guard let codebase, !codebase.session.isAsking, !codebase.isContinuing, !isFinished else { return }
        codebase.askProblem = nil
        codebase.isContinuing = true
        Task {
            defer { codebase.isContinuing = false }
            await syncCodebaseFromPage()
            do {
                try await codebase.session.continueReply()
            } catch {
                codebase.askProblem = error.localizedDescription
                Log.error("Codebase assistant, continuing: \(error.localizedDescription)", Log.interview)
            }
            scheduleCodebaseKeep()
        }
    }

    /// Copy on a reply's code block: onto the pasteboard, and into the work log.
    func copyFromAssistant(turn: Int, block: Int) {
        guard let codebase, let text = codebase.session.copy(turn: turn, block: block) else { return }
        NSPasteboard.general.clearContents()
        NSPasteboard.general.setString(text, forType: .string)
        codebase.copied = (turn, block)
        scheduleCodebaseKeep()
    }

    func chooseAssistantModel(_ model: CodebaseAssistantModel) {
        guard let codebase else { return }
        do { try codebase.session.choose(model) } catch { codebase.askProblem = error.localizedDescription }
        scheduleCodebaseKeep()
    }

    // MARK: - Help

    /// Help's teacher joined: it sits at the right while help is on, and hears every work log line and run from now.
    func joinCodebaseHelp(_ link: CodebaseInterviewLink) {
        if firstHelpAt == nil { firstHelpAt = attemptTime }
        codebaseHelp = link
        isHelpOn = true
    }

    /// Turn off help, and Finish and Back with help on: the teacher leaves, the help session is saved as kind help, and the
    /// attempt lists it. The project, the work log and the phases were the room's all along, so nothing comes back.
    /// The ending is a task kept on the room (`codebaseHelpEnding`) until the session is saved and listed: a Finish, Back or quit
    /// while it runs waits for it, so the attempt never saves without its help session.
    func endCodebaseHelp() async {
        if let ending = codebaseHelpEnding {
            _ = await ending.value
            return
        }
        guard let link = codebaseHelp else { return }
        let problemID = problem.id
        let task = Task { @MainActor [weak self] () -> String? in
            let saved = await link.endHelp()
            self?.helpSessionSaved(saved)
            self?.codebaseHelpEnding = nil
            if saved == nil { Log.error("The help session wasn't saved on \(problemID)", Log.interview) }
            return saved
        }
        codebaseHelpEnding = task
        codebaseHelp = nil
        isHelpOn = false
        _ = await task.value
        editor.focus()
    }

    /// Help is on, or still ending: either way the attempt is with help.
    var codebaseHelpLive: Bool { codebaseHelp != nil || codebaseHelpEnding != nil }

    /// ⌘K with lines selected (With AI): the assistant opens, unfolded and wide enough to type in, with its field ready and the
    /// lines as a chip in it. The prompt says which lines, and the lines go with it, in place of the open file.
    func askAboutSelection() {
        guard let codebase, codebase.format.withAI, !isFinished, let lines = codebase.selection else { return }
        // Their text now: lines typed above them before the prompt goes don't move what is sent.
        codebase.context.pick(lines, in: codebase.session.project)
        openAssistantForPrompt()
    }

    /// A failing test's Ask (With AI): the failure as a chip in the assistant's field and a short question in it, for the person
    /// to change before sending. The assistant sees no run by itself; this is how one reaches it.
    func askAboutFailure(_ note: CodebaseFailureNote) {
        guard let codebase, codebase.format.withAI, !isFinished else { return }
        codebase.context.failure = note
        // A half-typed prompt stays; the question goes in only an empty field.
        codebase.prompt = CodebasePromptContext.askPrompt(draft: codebase.prompt, note: note)
        openAssistantForPrompt()
    }

    /// A file picked in the @ picker: a chip in the field, and the @ and its letters out of the words.
    func attachMention(_ path: String) {
        guard let codebase else { return }
        codebase.context.add(path)
        codebase.prompt = CodebasePromptContext.droppingMention(codebase.prompt)
        codebase.mentionPick = 0
        codebase.wantsPromptFocus = true
    }

    /// The assistant opens, unfolded and wide enough to type in, with its field ready.
    private func openAssistantForPrompt() {
        guard let codebase else { return }
        let defaults = UserDefaults.standard
        defaults.set(true, forKey: RoomDefaults.showAssistantKey)
        let full = Double(RoomColumnLayout.interviewerFullMin)
        if let width = defaults.object(forKey: RoomDefaults.assistantWidthKey) as? Double, width < full {
            let open = defaults.object(forKey: RoomDefaults.openWidthKey(for: RoomDefaults.assistantWidthKey)) as? Double
            defaults.set(max(open ?? Double(RoomColumnLayout.interviewerDefault), full), forKey: RoomDefaults.assistantWidthKey)
        }
        codebase.wantsPromptFocus = true
    }

    // MARK: - Explain

    /// Submit under the questions: every answer saved at once, in order (each as `saveExplainAnswer` saves one), which opens the
    /// next phase. Off until each question has text.
    func submitExplainAnswers() {
        guard let codebase, !isFinished, codebase.answersDue, codebase.answeredCount == codebase.questionCount else { return }
        codebase.keyProblem = nil
        do { try codebase.submitAnswers() } catch { codebase.keyProblem = error.localizedDescription }
        scheduleCodebaseKeep()
    }

    /// Saves a typed answer, after Submit. On your own may then show the key.
    func saveExplainAnswer(_ id: String) {
        guard let codebase, !isFinished else { return }
        let text = codebase.answerDrafts[id] ?? codebase.session.progress.answers[id] ?? ""
        do { try codebase.session.answer(id, text) } catch { codebase.keyProblem = error.localizedDescription }
        scheduleCodebaseKeep()
    }

    /// ⌘↩ in an answer: while the answers are due, on to the next question with no text, or Submit once each has one; after Submit,
    /// it saves this answer.
    func explainCommandReturn(_ id: String) {
        guard let codebase, !isFinished else { return }
        guard codebase.answersDue else { return saveExplainAnswer(id) }
        if codebase.answeredCount == codebase.questionCount { return submitExplainAnswers() }
        if let next = CodebaseExplain.nextUnanswered(after: id, ids: codebase.questionIDs, answered: Set(codebase.answeredIDs)) {
            codebase.openCard(next)
        }
    }

    /// Typed answers a Finish would lose: each one with text that isn't saved as it reads, saved, so the attempt keeps it.
    func keepExplainDrafts() {
        guard let codebase else { return }
        for id in codebase.answeredIDs where codebase.answerDrafts[id] != nil && codebase.answerDrafts[id] != codebase.session.progress.answers[id] {
            try? codebase.session.answer(id, codebase.answerDrafts[id] ?? "")
        }
    }

    /// ⌘L: the selected lines cited at the end of the open answer (`zone.py 40–43`), with the questions on screen.
    func citeSelection() {
        guard let codebase, !isFinished, let lines = codebase.selection, let id = codebase.openQuestion else { return }
        codebase.setDraft(id, CodebaseExplain.cite(lines, in: codebase.answerTexts[id] ?? ""))
        codebase.openCard(id)
        codebase.chooseTab(.questions)
    }

    /// A citation's chip: its file, with the cited lines selected.
    func openCitation(_ lines: CodebaseLines) {
        guard let codebase, codebase.session.project.files[lines.path] != nil else { return }
        projectFiles?.open(lines.path)
        codebase.showsTests = false
        codebase.session.open(file: lines.path)
        panel.shown = .code
        showMarkdownSource(lines.path)
        editor.selectLines(path: lines.path, first: lines.first, last: lines.last)
        holdsTyping(in: lines.path)
    }

    /// A citation in an assistant reply, or a lookup's line: its file, with the cited lines in view and tinted.
    func openAssistantCitation(_ citation: CodebaseCitation) {
        guard let codebase, codebase.session.project.files[citation.path] != nil else { return }
        projectFiles?.open(citation.path)
        codebase.showsTests = false
        codebase.session.open(file: citation.path)
        panel.shown = .code
        showMarkdownSource(citation.path)
        editor.revealRange(path: citation.path, first: citation.first, last: citation.last)
        holdsTyping(in: citation.path)
    }

    /// Reveal, after an answer (On your own only): the key from what the room holds back, loaded now.
    func revealExplainKey(_ id: String) {
        guard let codebase else { return }
        codebase.keyProblem = nil
        Task {
            do {
                if try await codebase.session.revealKey(for: id) == nil { codebase.keyProblem = "This question has no key to show." }
            } catch {
                codebase.keyProblem = "The key couldn't be loaded: \(error.localizedDescription)"
            }
            scheduleCodebaseKeep()
        }
    }
}
