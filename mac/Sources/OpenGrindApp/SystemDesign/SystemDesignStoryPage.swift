import Foundation
import OpenGrindDossier

/// A design question written as a story, as the solution reader shows it: the question, then a page for every section after it
/// (what we build, the numbers, each step, the final design, the interview, the recap, the deep dives), in one column; each step
/// ends with the growing map at its stage. The page is the chapter's inert page; `story.js` (shared/web/story) is ours, run by the
/// reader in the app's own script world: it draws each step's map, holds a step's answer back under Think first, and steps staged
/// pictures.
enum SystemDesignStoryPage {
    /// A Build question's code: the language its blocks are read in, and the reference project, the last page.
    struct Code {
        /// One of `BuildChapter.codeLanguages`.
        var language: String
        var reference: [String: String]
        /// The reference's entry file, set first.
        var entry: String?
    }

    /// The sections read as pages after the question, in order. The deep dives' own heading is a heading in the list, not a page.
    static func sections(_ story: SystemDesignStory) -> [SystemDesignStory.Section] {
        story.sections.filter { $0.kind != .question && $0.kind != .goDeeper }
    }

    /// A step's title without its "Step N:", which the reader shows apart.
    static func shortTitle(_ section: SystemDesignStory.Section) -> String {
        guard section.kind == .step, let range = section.title.range(of: #"^Step\s+\d+\s*:\s*"#, options: .regularExpression) else {
            return section.title
        }
        return String(section.title[range.upperBound...])
    }

    /// What a page says it is, over its title: "Step 3 of 10", "Before the design".
    static func eyebrow(_ section: SystemDesignStory.Section, steps: Int) -> String {
        switch section.kind {
        case .question: "The question"
        case .step: "Step \(section.number ?? 0) of \(steps)"
        case .scope, .numbers: "Before the design"
        case .final: "The design, whole"
        case .interview, .recap: "After the design"
        case .deeper, .goDeeper: "Go deeper · optional"
        }
    }

    /// The reader's steps: the question (0), then a page per section, numbered on. A step's badge is its own number; any other
    /// section's is a dot. The first deep dive starts "Go deeper".
    static func steps(_ story: SystemDesignStory, code: Code? = nil) -> [ChapterStep] {
        let pages = sections(story)
        let count = story.steps.count
        let firstDeeper = pages.firstIndex { $0.kind == .deeper }
        return [ChapterStep(number: 0, title: "The question", help: "The question")] + pages.enumerated().map { index, section in
            let title = shortTitle(section)
            return ChapterStep(number: index + 1, title: title, help: "\(eyebrow(section, steps: count)) · \(title)",
                               badge: section.kind == .step ? "\(section.number ?? 0)" : "", heading: index == firstDeeper ? "Go deeper" : nil)
        } + (hasReference(code) ? [ChapterStep(number: pages.count + 1, title: "Reference code", help: "Reference code", badge: "")] : [])
    }

    private static func hasReference(_ code: Code?) -> Bool { code?.reference.isEmpty == false }

    /// The page of each section, by its id: where the reader opens to show one (a practice checkpoint's step).
    static func pageNumbers(_ story: SystemDesignStory) -> [String: Int] {
        Dictionary(sections(story).enumerated().map { ($1.id, $0 + 1) }, uniquingKeysWith: { first, _ in first })
    }

    /// The map's stage drawn at a section's end, as an index into its stages (-1: none), and
    /// whether the section adds that stage. A step shows its own stage or the latest before it; the final design and everything after
    /// it, the whole map.
    static func stage(of section: SystemDesignStory.Section, in story: SystemDesignStory) -> (index: Int, owns: Bool) {
        let stages = story.map?.stages ?? []
        switch section.kind {
        case .question, .scope, .numbers, .goDeeper:
            return (-1, false)
        case .step:
            let index = section.map.flatMap { stages.firstIndex(of: $0) } ?? -1
            return (index, index >= 0 && section.map == section.id)
        case .final:
            return (section.map.flatMap { stages.firstIndex(of: $0) } ?? stages.count - 1, false)
        case .interview, .recap, .deeper:
            return (stages.count - 1, false)
        }
    }

    /// One page (nil: every page after the question, one under another). `thinking` holds each step's answer
    /// back until it is asked for; `still` moves nothing. `code` is a Build question's.
    static func page(_ story: SystemDesignStory, title: String, statement: String, at page: Int?, thinking: Bool, still: Bool,
                     code: Code? = nil) -> String {
        let pages = sections(story)
        let count = story.steps.count
        var body = ""
        if page == 0 {
            let own = story.sections.first { $0.kind == .question }
            body = "<section class=\"page\" data-kind=\"question\" data-stage=\"-1\"><p class=\"eyebrow\">The question</p>"
                + "<h2>\(MarkdownHTML.escape(title))</h2>"
                + (own?.html ?? "<div class=\"statement\">\(MarkdownHTML.render(statement))</div>") + "</section>"
        } else {
            let numbers = pageNumbers(story)
            let shown = page.map { at in pages.indices.contains(at - 1) ? [pages[at - 1]] : [] } ?? pages
            body = shown.map { section(story, $0, steps: count, numbers: numbers) }.joined()
            if let code, hasReference(code), page == nil || page == pages.count + 1 { body += referencePage(story, code) }
        }
        if let code { body = BuildChapterPage.wrapCode(BuildChapterPage.colourCode(body, language: code.language)) }
        let classes = ["story", "wide"] + (thinking ? ["thinking"] : []) + (still ? ["still"] : [])
        return """
            <!doctype html>
            <html lang="en"><head><meta charset="utf-8">
            <meta http-equiv="Content-Security-Policy" content="\(StatementHTML.contentSecurityPolicy)">
            <meta name="color-scheme" content="light dark">
            <style>\(SystemDesignChapter.css)\n\(css)</style>\(PageTheme.slot)
            </head><body class="\(classes.joined(separator: " "))"\(code.map { " data-lang=\"\($0.language)\"" } ?? "")><main id="doc"><div class="story-grid"><article>\(body)</article>\(map(story))</div></main></body></html>
            """
    }

    /// A Build question's last page: the reference project, file by file, beside the whole design.
    private static func referencePage(_ story: SystemDesignStory, _ code: Code) -> String {
        "<section class=\"page\" data-kind=\"reference\" data-id=\"reference\" data-number=\"\" data-stage=\"\((story.map?.stages.count ?? 0) - 1)\" data-owns=\"0\">"
            + "<p class=\"eyebrow\">The whole project</p><h2>Reference code</h2>"
            + BuildChapterPage.referenceFiles(code.reference, entry: code.entry) + "</section>"
    }

    private static func section(_ story: SystemDesignStory, _ section: SystemDesignStory.Section, steps: Int,
                                numbers: [String: Int]) -> String {
        let (index, owns) = stage(of: section, in: story)
        var html = section.html
        if section.kind == .recap {
            // Each question says which step answers it.
            let number = Dictionary(story.steps.map { ($0.id, $0.number ?? 0) }, uniquingKeysWith: { first, _ in first })
            html = html.replacing(#/<li data-step="([^"]+)">(.*?)</li>/#.dotMatchesNewlines()) { match in
                let id = String(match.output.1)
                let to = number[id].map { " <span class=\"to\">Step \($0)</span>" } ?? ""
                return "<li data-step=\"\(id)\">\(match.output.2)\(to)</li>"
            }
        }
        let exit = section.kind == .step ? section.exit.map { "<aside class=\"exit\"><p class=\"k\">Before you go on</p><p>\(MarkdownHTML.escape($0))</p></aside>" } ?? "" : ""
        return "<section class=\"page\" data-kind=\"\(section.kind.rawValue)\" data-id=\"\(MarkdownHTML.escape(section.id, attribute: true))\""
            + " data-number=\"\(section.number.map(String.init) ?? "")\" data-stage=\"\(index)\" data-owns=\"\(owns ? 1 : 0)\">"
            + "<p class=\"eyebrow\">\(MarkdownHTML.escape(eyebrow(section, steps: steps)))</p><h2>\(MarkdownHTML.escape(shortTitle(section)))</h2>"
            + html + designSoFar(story, section, index: index, owns: owns) + wayThrough(story, section) + exit + "</section>"
    }

    /// The end of a step: the design as it stands after it, drawn by story.js from the map at that stage, its new parts marked.
    static func designSoFar(_ story: SystemDesignStory, _ section: SystemDesignStory.Section, index: Int, owns: Bool) -> String {
        guard section.kind == .step, index >= 0, story.map?.html?.isEmpty == false else { return "" }
        let number = section.number ?? 0
        let first = story.steps.first?.id == section.id
        let title = first ? "The design so far" : "The design after step \(number)"
        let sub = owns && index > 0 ? "<i></i>The parts in purple are new in this step."
            : first ? "The first version that works." : "This step adds no new parts."
        return "<section class=\"sofar\" data-stage=\"\(index)\" data-owns=\"\(owns && index > 0 ? 1 : 0)\"><h4>\(title)</h4><p class=\"sub\">\(sub)</p>"
            + "<div class=\"sofar-fig\"></div></section>"
    }

    /// The end of "What we're building": the steps, one line each.
    static func wayThrough(_ story: SystemDesignStory, _ section: SystemDesignStory.Section) -> String {
        guard section.kind == .scope, !story.steps.isEmpty else { return "" }
        let count = story.steps.count
        let rows = story.steps.map { "<li><span>\($0.number ?? 0)</span>\(MarkdownHTML.escape(shortTitle($0)))</li>" }.joined()
        return "<section class=\"sofar way\"><h4>The way through</h4><p class=\"sub\">\(count) \(count == 1 ? "step" : "steps"), each adding one thing to the design.</p>"
            + "<ol>\(rows)</ol></section>"
    }

    /// The map, drawn once with every stage and kept out of sight: story.js copies it into each step's end at that step's stage.
    private static func map(_ story: SystemDesignStory) -> String {
        let drawn = story.map?.html ?? ""
        return drawn.isEmpty ? "" : "<div class=\"story-map\" hidden>\(drawn)</div>"
    }

    /// Where each page starts on the page of them all, for the reader to follow its scroll.
    static func followed(_ story: SystemDesignStory, code: Code? = nil) -> [PageSection] {
        (0 ..< sections(story).count + (hasReference(code) ? 1 : 0)).map { PageSection(selector: "section.page", index: $0) }
    }

    /// The page's stylesheet and script, one copy for both apps (shared/web/story).
    static let css = resource("story", "css")
    static let script = resource("story", "js")
    /// Expand's page: the drawing in a view that zooms and pans (shared/web/story/zoom.js).
    static let zoomScript = resource("zoom", "js")

    private static func resource(_ name: String, _ ext: String) -> String {
        guard let url = Bundle.module.url(forResource: name, withExtension: ext, subdirectory: "Story"),
              let text = try? String(contentsOf: url, encoding: .utf8) else { return "" }
        return text
    }
}

extension SystemDesignQuestion {
    /// What the solution reader reads: the story, where the question is written as one, else its chapter. Nil with neither.
    var solutionKind: PageSolution.Kind? {
        if let story, !story.sections.isEmpty { return .story(story, question: self) }
        if let chapter { return .systemDesign(chapter, question: self) }
        return nil
    }
}
