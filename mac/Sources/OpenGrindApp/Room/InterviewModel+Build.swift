import Foundation
import OpenGrindCore
import OpenGrindSession

/// A Build Interview or Learn session's project. The editor holds one document per file, as in a Build practice
/// room; the session, the engine and the voices read the whole project as one text, each file under its `=== path ===` line.
extension InterviewModel {
    func openBuildProject(starter: String) {
        let project = BuildProjectText.project(from: starter, language: setup.language, signature: setup.problem.signature)
        let files = BuildFiles(project: project)
        buildFiles = files
        // The round's first files are its starter: the caret goes where the code does.
        Task { [editor] in await editor.openProject(files: project.files, active: project.entry, caret: .start) }
        codeSource = { [weak self] in await self?.buildProjectOnScreen() }
    }

    /// The project as the page has it now, as one text; nil before the page is ready.
    func buildProjectOnScreen() async -> String? {
        guard var files = buildFiles, let onPage = await editor.currentFiles() else { return buildFiles.map { BuildProjectText.text($0.project) } }
        for (path, text) in onPage { files.setText(text, for: path) }
        buildFiles = files
        return BuildProjectText.text(files.project)
    }

    /// One file changed on the page. Returns the whole project as one text, or nil when the file isn't in the project.
    func buildFileChanged(path: String, code: String) -> String? {
        guard var files = buildFiles, files.project.files[path] != nil else { return nil }
        files.setText(code, for: path)
        buildFiles = files
        return BuildProjectText.text(files.project)
    }

    func showBuildFile(_ path: String) {
        guard var files = buildFiles else { return }
        // Another file: a clicked error line's mark goes, as at an edit or a run.
        clearErrorLine()
        files.open(path)
        buildFiles = files
        editor.showFile(path)
        editor.focus()
    }

    /// A new file from the tab row. Returns what the rules refused, for the row to say; nil when it was made.
    func createBuildFile(name: String) -> String? {
        // The reference project of a walkthrough's code step is read only.
        guard var files = buildFiles, solutionShown == nil else { return nil }
        do {
            let path = try files.createFile(name: name)
            buildFiles = files
            editor.addFile(path: path, code: files.project.files[path] ?? "")
            editor.showFile(path)
            editor.focus()
            projectChanged()
            return nil
        } catch {
            return error.message
        }
    }

    /// A file renamed from its tab's menu. Returns what the rules refused (the entry file keeps its name), for the row to say; nil when it
    /// was renamed.
    func renameBuildFile(_ path: String, to name: String) -> String? {
        guard var files = buildFiles, solutionShown == nil else { return nil }
        do {
            let moves = try files.rename(path, to: name)
            buildFiles = files
            for move in moves { editor.renameFile(from: move.from, to: move.to) }
            if !moves.isEmpty { projectChanged() }
            return nil
        } catch {
            return error.message
        }
    }

    func deleteBuildFile(_ path: String) -> String? {
        guard var files = buildFiles, solutionShown == nil else { return nil }
        do {
            let gone = try files.delete(path)
            buildFiles = files
            editor.showFile(files.activeFile)
            for file in gone { editor.removeFile(file) }
            projectChanged()
            return nil
        } catch {
            return error.message
        }
    }

    /// A file came or went: the session hears about it as it hears about typing.
    private func projectChanged() {
        guard let files = buildFiles else { return }
        let bundle = BuildProjectText.text(files.project)
        lastEditAt = now()
        lastEditedCode = bundle
        editorQueue.yield(.change(bundle))
    }
}
