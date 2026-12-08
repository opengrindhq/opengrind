import Foundation
import Testing
@testable import OpenGrindSession

/// A room's Markdown files read as formatted text: which ones, and when they go back to source.
@Suite struct MarkdownPreviewsTests {
    @Test("The project's Markdown files open as reading text, and nothing else does")
    func opensMarkdownAsText() {
        let previews = MarkdownPreviews(paths: ["README.md", "docs/Notes.MARKDOWN", "src/App.java", "pom.xml", "notes.txt"])
        #expect(previews.shown == ["README.md", "docs/Notes.MARKDOWN"])
        #expect(previews.isShown("README.md"))
        #expect(!previews.isShown("src/App.java"))
    }

    @Test("Markdown is told by the file's own extension")
    func markdownByExtension() {
        #expect(MarkdownPreviews.isMarkdown("README.md"))
        #expect(MarkdownPreviews.isMarkdown("a/b/Guide.Md"))
        #expect(!MarkdownPreviews.isMarkdown("README"))
        #expect(!MarkdownPreviews.isMarkdown(".md"))
        #expect(!MarkdownPreviews.isMarkdown("v1.md/README"))
        #expect(!MarkdownPreviews.isMarkdown("app.mdx"))
    }

    @Test("The switch goes between reading text and source; a code file stays source")
    func togglesMarkdownOnly() {
        var previews = MarkdownPreviews(paths: ["README.md", "Main.java"])
        let off = previews.toggle("README.md")
        #expect(!off)
        #expect(!previews.isShown("README.md"))
        let on = previews.toggle("README.md")
        #expect(on)
        #expect(previews.isShown("README.md"))
        let code = previews.toggle("Main.java")
        #expect(!code)
        #expect(!previews.isShown("Main.java"))
    }

    @Test("A file made in the room starts as source")
    func newFileStartsAsSource() {
        var previews = MarkdownPreviews(paths: ["README.md"])
        #expect(!previews.isShown("notes.md"))
        previews.toggle("notes.md")
        #expect(previews.isShown("notes.md"))
    }

    @Test("A line asked for in a file shows its source, and says whether it was reading text")
    func showSourceForALine() {
        var previews = MarkdownPreviews(paths: ["README.md"])
        let wasText = previews.showSource("README.md")
        #expect(wasText)
        #expect(!previews.isShown("README.md"))
        let again = previews.showSource("README.md")
        #expect(!again)
    }

    @Test("A rename keeps the choice while the file is still Markdown; a deleted file drops it")
    func renameAndDelete() {
        var previews = MarkdownPreviews(paths: ["README.md", "GUIDE.md"])
        previews.renamed(from: "README.md", to: "docs/README.md")
        #expect(previews.shown == ["docs/README.md", "GUIDE.md"])
        previews.renamed(from: "docs/README.md", to: "docs/README.txt")
        #expect(previews.shown == ["GUIDE.md"])
        previews.removed("GUIDE.md")
        #expect(previews.shown.isEmpty)
    }
}
