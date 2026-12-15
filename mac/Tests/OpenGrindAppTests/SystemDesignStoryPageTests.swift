import Foundation
import OpenGrindCore
import OpenGrindDossier
import Testing
@testable import OpenGrindApp

/// A design question written as a story, as the solution reader lists and shows it.
@Suite("System design: the story's pages")
struct SystemDesignStoryPageTests {
    static let story = SystemDesignStory(wayIn: "grow-by-pressure", sections: [
        .init(id: "question", kind: .question, title: "The question", html: "<p>Count views.</p>"),
        .init(id: "scope", kind: .scope, title: "What we build", html: "<p>Views.</p>"),
        .init(id: "one-table", kind: .step, title: "Step 1: Count every view", number: 1, html: "<p>One row.</p>", exit: "Why one row?", map: "one-table"),
        .init(id: "batch", kind: .step, title: "Step 2: Batch the writes", number: 2, html: "<p>Batch.</p>", map: "one-table"),
        .init(id: "shards", kind: .step, title: "Step 3: Split the counter", number: 3, html: "<p>Shards.</p>", map: "shards"),
        .init(id: "final", kind: .final, title: "The final design", html: ""),
        .init(id: "recap", kind: .recap, title: "Recap", html: "<ol class=\"check-yourself\"><li data-step=\"shards\">Why split?</li></ol>"),
        .init(id: "go-deeper", kind: .goDeeper, title: "Go deeper", html: ""),
        .init(id: "restart", kind: .deeper, title: "A server restarts", html: "<p>Lost a second.</p>"),
    ], map: .init(figure: "diagram", stages: ["one-table", "shards", "final"]))

    @Test("The reader lists the question, then a page per section; steps keep their number, the rest a dot, and the deep dives a heading")
    func steps() {
        let steps = SystemDesignStoryPage.steps(Self.story)
        #expect(steps.map(\.title) == ["The question", "What we build", "Count every view", "Batch the writes", "Split the counter",
                                       "The final design", "Recap", "A server restarts"])
        #expect(steps.map(\.mark) == ["Q", "", "1", "2", "3", "", "", ""])
        #expect(steps.map(\.heading) == [nil, nil, nil, nil, nil, nil, nil, "Go deeper"])
        #expect(steps[2].help == "Step 1 of 3 · Count every view")
        #expect(SystemDesignStoryPage.pageNumbers(Self.story)["shards"] == 4)
    }

    @Test("A step shows its own stage of the map or the latest before it; the final design and after, the whole map")
    func stages() {
        let at = Dictionary(uniqueKeysWithValues: Self.story.sections.map { section in
            let stage = SystemDesignStoryPage.stage(of: section, in: Self.story)
            return (section.id, "\(stage.index)\(stage.owns ? "+" : "")")
        })
        #expect(at == ["question": "-1", "scope": "-1", "one-table": "0+", "batch": "0", "shards": "1+", "final": "2", "recap": "2",
                       "go-deeper": "-1", "restart": "2"])
    }

    @Test("A page carries its stage, holds answers back under Think first, and the recap names each question's step")
    func page() {
        let step = SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: 4, thinking: true, still: false)
        #expect(step.contains("<body class=\"story wide thinking\">"))
        #expect(step.contains("data-id=\"shards\" data-number=\"3\" data-stage=\"1\" data-owns=\"1\""))
        #expect(step.contains("<p class=\"eyebrow\">Step 3 of 3</p><h2>Split the counter</h2>"))
        let first = SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: 2, thinking: false, still: true)
        #expect(first.contains("<body class=\"story wide still\">") && first.contains("<p class=\"k\">Before you go on</p><p>Why one row?</p>"))
        let recap = SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: 6, thinking: false, still: false)
        #expect(recap.contains("<li data-step=\"shards\">Why split? <span class=\"to\">Step 3</span></li>"))
        let all = SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: nil, thinking: false, still: false)
        #expect(all.components(separatedBy: "<section class=\"page\"").count - 1 == 7)
        #expect(SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: 0, thinking: false, still: false).contains("<p>Count views.</p>"))
    }
    /// A Build question's story: a deep dive one format keeps to itself, code in two languages, and the reference project.
    static let buildStory = SystemDesignStory(wayIn: "grow-by-requirement", sections: [
        .init(id: "question", kind: .question, title: "The question", html: "<p>Hang coats.</p>"),
        .init(id: "rack", kind: .step, title: "Step 1: One rack owns the hooks", number: 1,
              html: "<pre class=\"code\" data-lang=\"java\"><code>int hang() {}</code></pre><pre class=\"code\" data-lang=\"python\"><code>def hang():</code></pre>",
              map: "rack"),
        .init(id: "go-deeper", kind: .goDeeper, title: "Go deeper", html: ""),
        .init(id: "plan", kind: .deeper, title: "A two-hour round", html: "<p>The rack first.</p>", formats: ["machine-coding"]),
    ], map: .init(figure: "classes-map", stages: ["rack"]))

    @Test("A Build question's story shows a format its own pages, its code in the reader's language, and the reference project last")
    func buildStoryPages() {
        let code = SystemDesignStoryPage.Code(language: "java", reference: ["Rack.java": "class Rack {}", "CoatCheck.java": "class CoatCheck {}"],
                                              entry: "CoatCheck.java")
        let classic = Self.buildStory.shown(in: "classic")
        #expect(SystemDesignStoryPage.steps(classic, code: code).map(\.title) == ["The question", "One rack owns the hooks", "Reference code"])
        #expect(SystemDesignStoryPage.steps(Self.buildStory.shown(in: "machine-coding"), code: code).map(\.title)
                    == ["The question", "One rack owns the hooks", "A two-hour round", "Reference code"])
        #expect(SystemDesignStoryPage.cardSteps(SystemDesignStoryPage.steps(classic, code: code)).map(\.title) == ["The question", "One rack owns the hooks"])
        #expect(SystemDesignStoryPage.followed(classic, code: code).map(\.index) == [0, 1])
        func page(_ at: Int?) -> String {
            SystemDesignStoryPage.page(classic, title: "Coat check", statement: "", at: at, thinking: false, still: false, code: code)
        }
        #expect(page(1).contains("<body class=\"story wide\" data-lang=\"java\">"))
        #expect(page(1).contains("data-lang=\"python\"><code><span class=\"ln\""), "a line of code wraps in the column")
        #expect(!page(1).contains("data-kind=\"reference\""))
        let last = page(2)
        #expect(last.contains("data-kind=\"reference\"") && last.contains("data-stage=\"0\" data-owns=\"0\""), "beside the whole design")
        #expect(last.range(of: "<code>CoatCheck.java</code>")!.lowerBound < last.range(of: "<code>Rack.java</code>")!.lowerBound, "the entry file first")
        #expect(page(nil).components(separatedBy: "<section class=\"page\"").count - 1 == 2)
    }

    @MainActor @Test("The solution reader reads a Build question's story in the round's format and the reader's language")
    func buildStoryBook() {
        let solution = PageSolution.solution(parts: [], reference: ["python": ["solution.py": "x"]], code: ["python": "x"], language: "cpp")
        let book = PageSolution.book(Self.buildStory, title: "Coat check", statement: "", format: .classic, solution: solution, reader: "cpp",
                                     languages: ["python"], pages: SolutionPageCache(), thinking: true, still: true)
        #expect(book.format == BuildFormat.classic.title && book.language == "python" && book.thinksFirst && book.question == 0)
        #expect(book.lacks == BuildSolution.lacksNote(reader: "cpp", shown: "python"))
        #expect(book.steps.last?.title == "Reference code" && book.pageOfSection == ["rack": 1])
        #expect(book.page(2).contains("<code>solution.py</code>"))
    }
}
