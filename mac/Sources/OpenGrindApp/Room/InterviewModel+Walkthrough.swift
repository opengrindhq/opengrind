import Foundation
import OpenGrindCore
import OpenGrindSession

/// A DSA, SQL or Build walkthrough's code step and Your turn (docs/mac/ui.md § Learn). As the reply that opens the code
/// step starts to play, the solution goes into the editor, read only, and Run is off: it is the teacher's code, so it never
/// reaches their code, their drafts, their project or the code the session reads at the end. A Build lesson's is the reference
/// project, every file in a tab. Code they had typed before the code step is kept when the solution goes up (it counts as work
/// for Back). Your turn, the button or the teacher's tag, brings back what they had kept, else the starter code (a Build
/// lesson's starter files), editable, with Run on. Before the code step it only hands the lesson over: their editor is left as it is.
extension InterviewModel {
    /// Your turn is offered from the code step on, until it is taken.
    var offersYourTurn: Bool {
        guard isLive, !handedOver, let lesson, !lesson.yourTurn, let step = lesson.codeStep, let current = lesson.current
        else { return false }
        return current >= step
    }

    /// Run is on: not while the solution is on screen.
    var canRunCode: Bool { isLive && !isRunningCode && solutionShown == nil }

    /// While a Build lesson's reference project is on screen in another language than theirs: "No C++ version; shown in
    /// Python", the reading pages' words. Nil otherwise, and from Your turn on.
    var codeStepNote: String? { Self.codeStepNote(reader: solutionShown, shown: buildFiles?.project.language) }

    static func codeStepNote(reader: CodeLanguage?, shown: CodeLanguage?) -> String? {
        guard let reader, let shown else { return nil }
        return BuildSolution.lacksNote(reader: reader.rawValue, shown: shown.rawValue)
    }

    /// The lesson as the snapshot has it: the code step's reply has started to play, or the lesson was handed over.
    func follow(_ lesson: LessonProgress) {
        guard joined == nil else { return }
        if lesson.yourTurn {
            handOver()
            return
        }
        guard isLive, !handedOver, solutionShown == nil, let step = lesson.codeStep, let current = lesson.current, current >= step
        else { return }
        // Set now, so no edit or run slips through while the editor is being filled.
        solutionShown = drafts.language
        inOrder { [weak self] in await self?.putSolution(in: self?.drafts.language ?? .python) }
    }

    /// A language switch while the solution is on screen: the solution in the new language, at once.
    func showSolution(in language: CodeLanguage) async {
        inOrder { [weak self] in await self?.putSolution(in: language) }
        await solutionWork?.value
    }

    /// The teacher's `[CODE …]` tag reached its word: while the code step's code is on screen, the file it names comes forward
    /// in the editor with the lines in view and marked, in place of the last lines marked. The pane on screen stays as the
    /// learner left it. Elsewhere, and for a file the project hasn't, nothing happens. Your turn takes the mark away with the
    /// code.
    func pointAtCode(_ lines: CodeLines) {
        guard solutionShown != nil, !handedOver else { return }
        inOrder { [weak self] in
            guard let self, solutionShown != nil, !handedOver else { return }
            var path: String?
            if var files = buildFiles {
                guard let file = lines.path == nil ? files.activeFile : lines.file(among: Array(files.project.files.keys)) else {
                    Log.notice("The teacher pointed at \(lines.text), a file the project hasn't", Log.interview)
                    return
                }
                files.open(file)
                buildFiles = files
                path = file
            }
            editor.pointAt(path: path, first: lines.first, last: lines.last)
        }
    }

    /// The Your turn button.
    func takeYourTurn() {
        guard offersYourTurn else { return }
        // A paused lesson resumes first: Your turn is a move on, not a pause.
        if isPausedByLearner { roomCoverChanged(.pause, open: false) }
        editorQueue.yield(.yourTurn)
        handOver()
    }

    /// Their own code back (else the starter code), the editor editable and Run on. Once. Before the code step there is nothing to
    /// take back: the editor and the drafts are theirs and stay as they are.
    func handOver() {
        guard !handedOver else { return }
        handedOver = true
        inOrder { [weak self] in
            guard let self else { return }
            guard solutionPut else {
                solutionShown = nil
                editor.setReadOnly(false)
                if !panel.boardOnly { showPane(.code) }
                Log.notice("Your turn before the code step: their code stays as it is", Log.interview)
                return
            }
            if buildFiles != nil { return await handOverProject() }
            await handOverCode()
        }
    }

    /// Your turn after the solution was shown: the code they had kept, in the language they had it in, else the current
    /// language's draft or starter. The session is told the code now in the editor.
    private func handOverCode() async {
        let kept = keptCode.first
        keptCode = [:]
        let language = kept?.key ?? drafts.language
        let moved = language != drafts.language
        if moved {
            drafts.showSolution(in: language, at: snapshot.elapsed)
            editor.setLanguage(language)
        }
        let code = kept?.value ?? drafts.code(for: language)
        await editor.setCode(code, caret: drafts.caret(for: language, code: code))
        editor.setReadOnly(false)
        solutionShown = nil
        lastEditedCode = code
        // After the engine's own Your turn: the code it takes from here on is theirs.
        if moved { queueLanguageSwitch(to: language, code: code, leaving: nil) } else { editorQueue.yield(.change(code)) }
        if !panel.boardOnly { showPane(.code) }
        Log.notice(kept == nil ? "Your turn: the starter code is back" : "Your turn: their code is back", Log.interview)
    }

    /// The code on screen, if it is theirs and not the starter, kept before the solution replaces it.
    private func keepTypedCode() async {
        let code = await codeSource() ?? lastEditedCode ?? drafts.starter(for: drafts.language)
        if drafts.isEdited(code) { keptCode[drafts.language] = code }
    }

    /// A Build lesson's project, if it differs from the starter files, kept before the reference replaces it.
    private func keepTypedProject() async {
        _ = await buildProjectOnScreen()
        if let files = buildFiles, files.project.files != starterFiles().project.files { keptProject = files }
    }

    /// The starter files the room opened with, every stage's methods in them.
    private func starterFiles() -> BuildFiles {
        BuildFiles(project: BuildProjectText.project(
            from: state.problem.starterCode, language: setup.language, signature: setup.problem.signature))
    }

    private func putSolution(in language: CodeLanguage) async {
        guard isLive, !handedOver else { return }
        if buildFiles != nil { return await putReference(language: language) }
        if !solutionPut {
            solutionPut = true
            await keepTypedCode()
        }
        let first = solutionShown == language && language == drafts.language
        if language != drafts.language {
            drafts.showSolution(in: language, at: snapshot.elapsed)
            editor.setLanguage(language)
        }
        solutionShown = language
        editor.setReadOnly(true)
        await editor.setCode(LessonOutline.solution(setup.problem, in: language) ?? drafts.starter(for: language))
        if first {
            editorQueue.yield(.showSolution(language))
            // The teacher talks about the code on screen: the code pane comes forward, without taking the keyboard.
            if !panel.boardOnly { panel.shown = .code }
            Log.notice("The code step: the solution is on screen in \(language.displayName), read only", Log.interview)
        } else {
            // Their code in the new language is its starter until Your turn; the engine knows the solution moved.
            queueLanguageSwitch(to: language, code: drafts.starter(for: language), leaving: nil)
        }
    }

    /// A Build lesson's code step: the reference project in their editor, read only, every file in a tab. The project on screen
    /// is the teacher's until Your turn, which replaces it with the starter files; nothing of it reaches the session as theirs.
    private func putReference(language: CodeLanguage) async {
        guard let project = LessonOutline.solutionProject(setup.problem, in: language) else { return }
        if !solutionPut {
            solutionPut = true
            await keepTypedProject()
        }
        solutionShown = language
        buildFiles = BuildFiles(project: project)
        editor.setReadOnly(true)
        await editor.openProject(files: project.files, active: project.entry)
        editorQueue.yield(.showSolution(language))
        if !panel.boardOnly { panel.shown = .code }
        Log.notice("The code step: the reference project is on screen in \(project.language.displayName), read only", Log.interview)
    }

    /// Your turn in a Build lesson: the project they had kept, else the starter files the room opened with, every stage's methods in
    /// them (the session's starter, `ProblemCatalog.buildRoundStarter` through the last stage), editable.
    private func handOverProject() async {
        let kept = keptProject
        keptProject = nil
        let starter = starterFiles()
        let files = kept ?? starter
        buildFiles = files
        await editor.openProject(
            files: files.project.files, active: files.activeFile,
            caret: EditorDrafts.projectCaret(code: files.project.files[files.activeFile] ?? "", starter: starter.project.files[files.activeFile]))
        editor.setReadOnly(false)
        solutionShown = nil
        let bundle = BuildProjectText.text(files.project)
        lastEditedCode = bundle
        // After the engine's own Your turn: the project it takes from here on is theirs.
        editorQueue.yield(.change(bundle))
        if !panel.boardOnly { showPane(.code) }
        Log.notice(kept == nil ? "Your turn: the starter files are back" : "Your turn: their files are back", Log.interview)
    }

    private func inOrder(_ work: @escaping @MainActor () async -> Void) {
        let previous = solutionWork
        solutionWork = Task { @MainActor in
            await previous?.value
            await work()
        }
    }
}
