import Foundation
import OpenGrindCore
import OpenGrindSession

/// The Practice room for a converted Build question: files, stages, drafts. The rules are `BuildProgress` and `BuildFiles`;
/// this keeps them in step with the editor page.
extension PracticeModel {
    // MARK: - Files

    /// Everything the page has, into the model: never the debounced feed, when the page can be asked.
    func syncFilesFromPage() async {
        guard let build, !closed, let texts = await projectSource() else { return }
        // Only what changed: an unchanged project stays the same value, so nothing watching it wakes.
        for (path, text) in texts where build.files.project.files[path] != text { build.files.setText(text, for: path) }
    }

    /// The project the tree and tabs show: a Build room's, or a Codebase room's.
    var projectFiles: BuildFiles? {
        get { build?.files ?? codebase?.files }
        set {
            guard let newValue else { return }
            if let build { build.files = newValue } else { codebase?.files = newValue }
        }
    }

    func showFile(_ path: String) {
        guard projectFiles != nil else { return }
        // Another file: a clicked error line's mark goes, as at an edit or a run.
        clearErrorLine()
        // The file itself, not its diff: a click on the file whose diff is open shows its source.
        if finder.diffPath != nil { closeDiff() }
        projectFiles?.open(path)
        codebase?.showsTests = false
        codebase?.session.open(file: path)
        editor.showFile(path)
        holdsTyping(in: path)
        editor.focus()
        noteBuildEdit()
    }

    /// The editor takes typing in the file on screen unless the room is finished or the file is one of an app task's visible test
    /// files, which the candidate reads and never changes.
    func holdsTyping(in path: String) {
        editor.setReadOnly(isFinished || codebase?.session.readOnly.contains(path) == true)
    }

    func closeTab(_ path: String) {
        guard let files = projectFiles, files.openFiles.count > 1 else { return }
        let wasActive = files.activeFile == path
        projectFiles?.close(path)
        if wasActive, let active = projectFiles?.activeFile {
            editor.showFile(active)
            holdsTyping(in: active)
            editor.focus()
        }
        noteBuildEdit()
    }

    /// New file from the tree. Returns what the rules refused, for the tree to say; nil when it was made.
    func createFile(name: String, in folder: String?) -> String? {
        guard var files = projectFiles else { return nil }
        do {
            let path = try files.createFile(name: name, in: folder)
            projectFiles = files
            let text = files.project.files[path] ?? ""
            codebase?.showsTests = false
            codebase?.session.edit(file: path, text: text)
            editor.addFile(path: path, code: text)
            editor.showFile(path)
            holdsTyping(in: path)
            editor.focus()
            noteBuildEdit()
            return nil
        } catch {
            return error.message
        }
    }

    func createFolder(name: String, in parent: String?) -> String? {
        guard var files = projectFiles else { return nil }
        do {
            try files.createFolder(name: name, in: parent)
            projectFiles = files
            noteBuildEdit()
            return nil
        } catch {
            return error.message
        }
    }

    func renameItem(_ path: String, to name: String) -> String? {
        guard var files = projectFiles else { return nil }
        do {
            let moves = try files.rename(path, to: name)
            projectFiles = files
            for move in moves {
                editor.renameFile(from: move.from, to: move.to)
                markdownPreviews.renamed(from: move.from, to: move.to)
                codebase?.session.rename(file: move.from, to: move.to)
                codebase?.context.moved(move.from, to: move.to)
                navigation.renamed(from: move.from, to: move.to)
            }
            noteBuildEdit()
            return nil
        } catch {
            return error.message
        }
    }

    func deleteItem(_ path: String) -> String? {
        guard var files = projectFiles else { return nil }
        do {
            let gone = try files.delete(path)
            projectFiles = files
            // The page refuses to drop the file it is showing, so it moves first.
            editor.showFile(files.activeFile)
            holdsTyping(in: files.activeFile)
            for file in gone {
                editor.removeFile(file)
                markdownPreviews.removed(file)
                codebase?.session.remove(file: file)
                codebase?.context.deleted(file)
                navigation.forget(path: file)
            }
            noteBuildEdit()
            return nil
        } catch {
            return error.message
        }
    }

    /// An error in the results strip was clicked: its file, at its line.
    func openLocation(_ location: BuildErrorLocation) {
        guard projectFiles != nil else { return }
        projectFiles?.open(location.path)
        codebase?.showsTests = false
        codebase?.session.open(file: location.path)
        panel.shown = .code
        showMarkdownSource(location.path)
        editor.revealLine(path: location.path, line: location.line)
        marksErrorLine = true
        holdsTyping(in: location.path)
    }

    // MARK: - Search and Go to file

    /// ⇧⌘F: the tree's column on Search, with the keyboard in its field. The code pane shows the column if it was hidden.
    func showProjectSearch() {
        guard projectFiles != nil else { return }
        panel.shown = .code
        finder.closeUsages()
        finder.showsSearch = true
        finder.focusRequest += 1
    }

    /// An assistant's search lookup was clicked: the Search view with its pattern as the query and regular expression on, the person's
    /// other toggles as they were. Its glob can't be said in the view, so every file is searched.
    func showAssistantSearch(_ pattern: String) {
        guard projectFiles != nil else { return }
        finder.query = pattern
        finder.options = finder.options.forAssistantPattern
        showProjectSearch()
    }

    /// Searches the files as they are now: the page's text first, never the debounced feed.
    func searchProject() async {
        guard !finder.query.isEmpty else { await finder.search([:]); return }
        if codebase != nil { await syncCodebaseFromPage() } else { await syncFilesFromPage() }
        guard let files = projectFiles else { return }
        await finder.search(files.project.files)
    }

    /// A Search view hit was clicked: its file, with the hit selected. A jump Back returns from.
    func openMatch(_ path: String, _ match: ProjectSearch.Match) {
        // A use Find usages listed is that name, which the editor finds again if edits have moved it.
        let to = CodePlace(path: path, line: match.line, column: match.column, name: finder.usagesOf)
        guard projectFiles?.project.files[path] != nil else { return }
        if let here = currentPlace { navigation.jumped(from: here, to: to) }
        openPlace(to, length: match.length)
    }

    // MARK: - Go to definition, Find usages, Back and Forward

    /// Where the cursor is in the file on screen, as the page last said.
    var currentPlace: CodePlace? {
        guard let path = projectFiles?.activeFile else { return nil }
        return CodePlace(path: path, line: cursor?.line ?? 1, column: max(0, (cursor?.column ?? 1) - 1))
    }

    /// Go to definition chose a declaration (F12, ⌘-click): its file with its name selected, and the jump kept for Back.
    func goToDefinition(_ to: CodePlace, length: Int, from: CodePlace) {
        guard projectFiles?.project.files[to.path] != nil else { return }
        navigation.jumped(from: from, to: to)
        openPlace(to, length: length)
    }

    /// Find usages (⇧F12, a count line): the Search view lists them under "Usages of name".
    func showUsages(of name: String, _ found: [ProjectSearch.Usage]) {
        guard projectFiles != nil else { return }
        finder.showUsages(of: name, ProjectSearch.usages(found))
        panel.shown = .code
        finder.showsSearch = true
    }

    /// ⌃-: back to where the last jump left from.
    func goBack() {
        guard let here = currentPlace, let place = navigation.goBack(from: here) else { return }
        openPlace(place, length: 0)
    }

    /// ⌃⇧-: forward again to where Back came from.
    func goForward() {
        guard let here = currentPlace, let place = navigation.goForward(from: here) else { return }
        openPlace(place, length: 0)
    }

    /// Opens a file at a place, as the candidate asked: the tree and tabs follow, and the work log sees the file opened.
    private func openPlace(_ place: CodePlace, length: Int) {
        guard projectFiles?.project.files[place.path] != nil else { return }
        projectFiles?.open(place.path)
        codebase?.showsTests = false
        codebase?.session.open(file: place.path)
        panel.shown = .code
        showMarkdownSource(place.path)
        editor.selectMatch(path: place.path, line: place.line, column: place.column, length: length, text: place.name)
        holdsTyping(in: place.path)
    }

    /// ⌘P: Go to file over the code.
    func showQuickOpen() {
        guard projectFiles != nil, !isFlagSheetOpen else { return }
        panel.shown = .code
        finder.quickQuery = ""
        finder.quickSelection = 0
        finder.quickOpenShown = true
    }

    func closeQuickOpen() {
        finder.quickOpenShown = false
        editor.focus()
    }

    /// The tab row's Find button: the editor's own find panel, as ⌘F in the editor opens it.
    func openFind() {
        codebase?.showsTests = false
        panel.shown = .code
        if let active = projectFiles?.activeFile { showMarkdownSource(active) }
        editor.openFind()
    }

    // MARK: - Changes

    /// The files as the room started: the format's starter in this language, or the Codebase question's start.
    var projectStart: [String: String]? { build?.starter.project.files ?? codebase?.start }

    /// Each file changed, added or deleted since the room started, the entry file first.
    var projectChanges: ProjectChanges? {
        guard let start = projectStart, let files = projectFiles else { return nil }
        return ProjectChanges(start: start, end: files.project.files, entry: files.entry)
    }

    /// The tree's column on Changes. The code pane shows the column if it was hidden.
    func showChanges() {
        guard projectFiles != nil else { return }
        panel.shown = .code
        finder.column = .changes
    }

    /// A changed file was clicked in the Changes list or chosen in the tree: its changes over the editor. A file still in the
    /// project opens under it, so closing the diff leaves it on screen.
    func openDiff(_ path: String) {
        guard let files = projectFiles, let start = projectStart else { return }
        let exists = files.project.files[path] != nil
        guard exists || start[path] != nil else { return }
        codebase?.showsTests = false
        panel.shown = .code
        if exists, files.activeFile != path {
            projectFiles?.open(path)
            codebase?.session.open(file: path)
            editor.showFile(path)
            holdsTyping(in: path)
        }
        finder.diffPath = path
        editor.showDiff(path: path, start: start[path], deleted: !exists)
    }

    /// The diff's close button, or a click elsewhere in the tree.
    func closeDiff() {
        guard finder.diffPath != nil else { return }
        finder.diffPath = nil
        editor.closeDiff()
        editor.focus()
    }

    /// The page closed a diff on its own account (Esc, another file shown).
    func diffClosed(_ path: String) {
        if finder.diffPath == path { finder.diffPath = nil }
    }

    /// Revert is on offer: the file differs from its start, isn't one of the task's read-only tests, and the room isn't finished. A
    /// new file reverts by going; the entry file never goes.
    func canRevert(_ path: String) -> Bool { revertPlan(path) != nil }

    private func revertPlan(_ path: String) -> ProjectRevert? {
        guard !isFinished, let start = projectStart, let files = projectFiles else { return nil }
        return ProjectRevert.plan(path: path, start: start, now: files.project.files, entry: files.entry, readOnly: codebase?.session.readOnly ?? [])
    }

    /// Revert was asked for: the room asks first.
    func askRevert(_ path: String) {
        guard canRevert(path) else { return }
        finder.revertAsked = path
    }

    /// The person said yes: the file as it started. A changed file takes its start as an edit (⌘Z in it brings the work back), a
    /// deleted one comes back, and a new one is deleted. Each goes through the room's own path, so the draft, Run and the work log
    /// see it as any edit.
    /// What the project's rules refused is kept in `finder.revertProblem`, for the room to say.
    func revertFile(_ path: String) {
        finder.revertAsked = nil
        guard let plan = revertPlan(path), var files = projectFiles else { return }
        if finder.diffPath == path { closeDiff() }
        let text: String
        switch plan {
        case .delete:
            finder.revertProblem = deleteItem(path)
            return
        case .setText(let start):
            text = start
            files.setText(text, for: path)
            projectFiles = files
            editor.setFileText(path: path, code: text)
            // A file read as formatted text shows what it now holds.
            renderMarkdownPreviewNow(path)
        case .restore(let start):
            text = start
            do {
                try files.restore(path, text: text)
            } catch {
                finder.revertProblem = error.message
                return
            }
            projectFiles = files
            editor.addFile(path: path, code: text)
            editor.showFile(path)
            holdsTyping(in: path)
        }
        codebase?.session.edit(file: path, text: text)
        noteBuildEdit()
    }

    /// Where the last run's error points, if it does.
    var buildErrorLocation: BuildErrorLocation? {
        guard let build, let result = lastResult?.result, result.status != .passed else { return nil }
        return BuildErrorLocation.find(in: result, project: build.files.project)
    }

    // MARK: - Running

    func startBuildRun(path: String?, code: String?) {
        guard !isRunningCode, !isFinished, !closed, !isSwitchingLanguage, build != nil else { return }
        isRunningCode = true
        clearErrorLine()
        codeTask = Task { await performBuildRun(path: path, code: code) }
    }

    private func performBuildRun(path: String?, code: String?) async {
        guard let build else { return }
        await syncFilesFromPage()
        // A ⌘↩ from the page carries the exact text of the file on screen.
        if let path, let code { build.files.setText(code, for: path) }
        if build.format == .classic, addClassIfMissing(build) {
            isRunningCode = false
            return
        }
        build.notice = nil
        editor.clearErrorHighlights()
        let narrowed = problem.forBuildStage(through: build.progress.scope)
        let result = await runner.run(project: build.files.project, dossier: narrowed, tests: narrowed.tests)
        applyBuildRun(result, dossier: narrowed)
        runRecords.append(TestRunRecord(at: attemptTime, code: BuildProjectText.text(build.files.project), result: result))
        isRunningCode = false
        saveDraftInBackground()
        Log.notice("Build run (\(build.format.rawValue)): \(result.summary)", Log.interview)
    }

    /// Takes in a finished run: results by stage, the gate, the tally History reads. Internal so tests can stand in for the runner.
    func applyBuildRun(_ result: RunResult, dossier: ProblemDossier) {
        guard let build else { return }
        let at = attemptTime
        build.runDossier = dossier
        lastResult = (result, at)
        runs += 1
        runLog.append(PracticeRunTally(result, at: at))
        build.lastChange = build.progress.record(result, dossier: dossier, at: at)
        build.lastRunPassed = result.status == .passed
        // Only a run of every main stage says anything about the whole attempt.
        lastRun = build.progress.latestFullRun
        noteSolve()
    }

    /// Classic has no class in its file until someone wants to run: the first Run adds it, and runs nothing yet.
    /// Returns whether it did.
    private func addClassIfMissing(_ build: BuildRoom) -> Bool {
        guard case .design(let design) = problem.signature else { return false }
        let entry = build.files.entry
        let text = build.files.project.files[entry] ?? ""
        guard text.range(of: "\\b\(design.className)\\b", options: .regularExpression) == nil else { return false }
        let isOnlyTheNote = text.trimmingCharacters(in: .whitespacesAndNewlines) == BuildRoom.classicNote(language).trimmingCharacters(in: .whitespacesAndNewlines)
        let code = build.classicClassCode(language: language)
        let combined = isOnlyTheNote ? code : text.trimmingCharacters(in: .newlines) + "\n\n" + code
        build.files.setText(combined, for: entry)
        editor.setFileText(path: entry, code: combined)
        build.files.open(entry)
        editor.showFile(entry)
        panel.shown = .code
        build.notice = "Added the class the tests call to \(entry). Fill it in, then run."
        return true
    }

    // MARK: - Stages

    /// "Skip this stage": the next one opens, and the attempt can no longer count as solved.
    func skipStage() {
        guard let build, build.progress.canSkip, !isFinished else { return }
        build.progress.skip()
        build.lastChange = .none
        saveDraftInBackground()
    }

    /// Classic: the next thing an interviewer would say, once asked.
    func revealNext() {
        guard let build, build.format == .classic, build.revealed < build.reveals.count, !isFinished else { return }
        build.revealed += 1
        saveDraftInBackground()
    }

    // MARK: - Drafts

    /// The editor changed. Saved when it has been still for 2 s, and within 10 s of the first unsaved change.
    func noteBuildEdit() {
        guard let build, build.store != nil else { return }
        let now = clock.now
        let first = build.firstUnsavedAt ?? now
        build.firstUnsavedAt = first
        build.saveTask?.cancel()
        let wait = min(2, max(0, first + 10 - now))
        build.saveTask = Task { [weak self] in
            try? await Task.sleep(for: .seconds(wait))
            guard !Task.isCancelled else { return }
            self?.saveDraftInBackground()
        }
    }

    /// Everything a draft keeps beside its files. The board goes only once something was drawn this sitting, so a board brought
    /// back and left alone keeps the file it came from.
    private func draftArguments(_ build: BuildRoom) -> DraftArguments {
        DraftArguments(
            stage: build.progress.stage, skipped: build.progress.skipped, elapsed: timerElapsed, revealed: build.format == .classic ? build.revealed : nil,
            hints: hintsShown.isEmpty ? nil : hintsShown.count, solutionShown: solutionStage == .shown ? true : nil,
            board: board.hasDrawn ? board.latestScene : nil)
    }

    struct DraftArguments: Sendable {
        var stage: String?
        var skipped: [String]
        var elapsed: TimeInterval
        var revealed: Int?
        var hints: Int?
        var solutionShown: Bool?
        var board: String?
    }

    func saveDraftInBackground() {
        guard let build, let store = build.store, !isFinished else { return }
        build.firstUnsavedAt = nil
        let files = build.files
        let generation = store.nextGeneration()
        let arguments = draftArguments(build)
        let (question, format) = (problem.id, build.format)
        // The person's own work: not at utility, which a Mac busy at the default priority can starve for minutes.
        Task.detached(priority: .userInitiated) {
            do {
                try store.save(files, question: question, format: format, stage: arguments.stage, skippedStages: arguments.skipped,
                               elapsed: arguments.elapsed, revealed: arguments.revealed, hints: arguments.hints,
                               solutionShown: arguments.solutionShown, board: arguments.board, generation: generation)
                await MainActor.run { [weak self] in self?.noteDraftSave(problem: nil) }
            } catch {
                Log.error("Build draft not saved: \(error.localizedDescription)", Log.interview)
                let reason = error.localizedDescription
                await MainActor.run { [weak self] in self?.noteDraftSave(problem: reason) }
            }
        }
    }

    /// Saves now, on this thread, from the model's copy: for when there is no time to ask the page (the app is quitting).
    /// `scene` is the board as just read from the page, newer than the one it last reported.
    /// False when the save failed; `saveProblem` then says why.
    @discardableResult
    func saveDraftNow(board scene: String? = nil) -> Bool {
        guard let build, let store = build.store, !isFinished else { return true }
        build.saveTask?.cancel()
        build.firstUnsavedAt = nil
        // Anything Back's question promises to keep: files, stages, reveals, runs, hints, the solution, the timer, a drawing.
        guard hasWork || build.hasProgress || store.exists(question: problem.id, format: build.format, language: language) else { return true }
        var arguments = draftArguments(build)
        if let scene { arguments.board = scene }
        do {
            try store.save(build.files, question: problem.id, format: build.format, stage: arguments.stage, skippedStages: arguments.skipped,
                           elapsed: arguments.elapsed, revealed: arguments.revealed, hints: arguments.hints,
                           solutionShown: arguments.solutionShown, board: arguments.board, generation: store.nextGeneration())
            noteDraftSave(problem: nil)
            return true
        } catch {
            Log.error("Build draft not saved: \(error.localizedDescription)", Log.interview)
            noteDraftSave(problem: error.localizedDescription)
            return false
        }
    }

    /// Reads the page, then saves: leaving the room, and quitting while there is still time.
    /// False when the draft couldn't be saved, so Back keeps the room open and says why.
    @discardableResult
    func flushBuildDraft() async -> Bool {
        guard build != nil else { return true }
        await syncFilesFromPage()
        // The board's last few strokes can be up to its debounce behind: ask it now.
        let scene = board.hasDrawn ? await boardSource() : nil
        return saveDraftNow(board: scene)
    }

    /// "Start over": this format and language back to the start. Other drafts stay.
    func startOverBuild() async {
        guard let build, !isFinished else { return }
        build.saveTask?.cancel()
        build.firstUnsavedAt = nil
        build.store?.clear(question: problem.id, format: build.format, language: language)
        build.progress = BuildProgress(blueprint: build.blueprint, format: build.format, testsMissing: build.progress.testsMissing)
        build.starter = BuildRoom.starterFiles(problem: problem, format: build.format, language: language, scope: build.progress.scope)
        build.files = build.starter
        build.revealed = 0
        build.runDossier = nil
        build.lastChange = .none
        build.notice = nil
        lastResult = nil
        lastRun = nil
        resetTimer()
        await openProjectInEditor(build)
    }

    /// Where the project's file on screen opens: where its code goes while it is the starter's own, else the end.
    static func buildCaret(_ build: BuildRoom) -> EditorCaret {
        let active = build.files.activeFile
        return EditorDrafts.projectCaret(code: build.files.project.files[active] ?? "", starter: build.starter.project.files[active])
    }

    func openProjectInEditor(_ build: BuildRoom) async {
        await editor.openProject(
            files: build.files.project.files, active: build.files.activeFile, starts: build.starter.project.files, caret: Self.buildCaret(build))
        startMarkdownPreviews()
        latestCode = build.files.project.files[build.files.entry] ?? ""
    }

    // MARK: - Language

    /// `drafts` decides about asking first by comparing code with a starter. A project is more than one text, so it is told
    /// the answer: the starter when nothing is the candidate's own, and anything else when something is.
    func buildCodeForSwitchDecision(_ build: BuildRoom) -> String {
        build.isProjectEdited ? "\u{1}edited" : drafts.starter(for: language)
    }

    func performBuildLanguageSwitch(to target: CodeLanguage) async {
        guard let build, canSwitchLanguage, target != drafts.language else { return }
        isSwitchingLanguage = true
        defer { isSwitchingLanguage = false }
        await syncFilesFromPage()
        saveDraftNow()
        let leaving = build.files.project.files[build.files.entry] ?? ""
        _ = drafts.switchTo(target, leaving: leaving, at: attemptTime)
        let entry = BuildProject.entryFile(for: target, signature: problem.signature)
        build.starter = BuildRoom.starterFiles(problem: problem, format: build.format, language: target, scope: build.progress.scope)
        // A draft in one language never fills another: no translating.
        build.files = build.store?.load(question: problem.id, format: build.format, language: target, entry: entry)?.files ?? build.starter
        build.runDossier = nil
        await openProjectInEditor(build)
        Log.notice("Build language switched to \(target.displayName)", Log.interview)
    }
}
