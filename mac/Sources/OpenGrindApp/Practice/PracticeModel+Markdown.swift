import Foundation
import OpenGrindSession

/// A project room's Markdown files read as formatted text in the editor's place (`MarkdownPreviews` keeps which). The text is
/// rendered here, by the statement page's renderer, and handed to the editor page, which shows it while the file is on screen.
extension PracticeModel {
    /// The project as it opened: its Markdown files as reading text. Called whenever the page is given the project afresh.
    func startMarkdownPreviews() {
        guard let files = projectFiles else { return }
        markdownPreviews = MarkdownPreviews(paths: files.project.files.keys)
        for path in markdownPreviews.shown.sorted() {
            editor.setPreview(path: path, html: MarkdownHTML.render(files.project.files[path] ?? ""))
        }
    }

    /// Whether the tab row offers the switch: a Markdown file on screen, not covered by the tests view.
    var offersMarkdownPreview: Bool {
        guard let files = projectFiles, codebase?.showsTests != true else { return false }
        return MarkdownPreviews.isMarkdown(files.activeFile)
    }

    /// The file on screen reads as formatted text.
    var showsMarkdownPreview: Bool {
        guard let files = projectFiles else { return false }
        return markdownPreviews.isShown(files.activeFile)
    }

    /// The tab row's Preview / Source switch, for the file on screen. Reading text is rendered from the file as the page has it now,
    /// so what was typed in the source shows.
    func toggleMarkdownPreview() {
        guard offersMarkdownPreview, let path = projectFiles?.activeFile else { return }
        if markdownPreviews.toggle(path) {
            Task {
                if codebase != nil { await syncCodebaseFromPage() } else { await syncFilesFromPage() }
                guard markdownPreviews.isShown(path), let text = projectFiles?.project.files[path] else { return }
                editor.setPreview(path: path, html: MarkdownHTML.render(text))
            }
        } else {
            editor.setPreview(path: path, html: nil)
            editor.focus()
        }
    }

    /// The file's text changed from the app's side (Revert): its reading text, if it shows as that, is rendered again.
    func renderMarkdownPreviewNow(_ path: String) {
        guard markdownPreviews.isShown(path), let text = projectFiles?.project.files[path] else { return }
        editor.setPreview(path: path, html: MarkdownHTML.render(text))
    }

    /// A line in the file is about to be shown or selected: its source. The page does the same on its side.
    func showMarkdownSource(_ path: String) {
        markdownPreviews.showSource(path)
    }
}
