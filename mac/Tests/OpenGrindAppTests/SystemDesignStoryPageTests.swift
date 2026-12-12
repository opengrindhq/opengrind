import Foundation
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
    func page() throws {
        let question = try JSONDecoder().decode(SystemDesignQuestion.self, from: Data("""
            {"id": "hld-views", "title": "View Counter", "track": "hld", "category": "counting", "difficulty": "medium", "statement": "Count views."}
            """.utf8))
        let step = SystemDesignStoryPage.page(Self.story, question: question, at: 4, thinking: true, still: false)
        #expect(step.contains("<body class=\"story wide thinking\">"))
        #expect(step.contains("data-id=\"shards\" data-number=\"3\" data-stage=\"1\" data-owns=\"1\""))
        #expect(step.contains("<p class=\"eyebrow\">Step 3 of 3</p><h2>Split the counter</h2>"))
        let first = SystemDesignStoryPage.page(Self.story, question: question, at: 2, thinking: false, still: true)
        #expect(first.contains("<body class=\"story wide still\">") && first.contains("<p class=\"k\">Before you go on</p><p>Why one row?</p>"))
        let recap = SystemDesignStoryPage.page(Self.story, question: question, at: 6, thinking: false, still: false)
        #expect(recap.contains("<li data-step=\"shards\">Why split? <span class=\"to\">Step 3</span></li>"))
        let all = SystemDesignStoryPage.page(Self.story, question: question, at: nil, thinking: false, still: false)
        #expect(all.components(separatedBy: "<section class=\"page\"").count - 1 == 7)
        #expect(SystemDesignStoryPage.page(Self.story, question: question, at: 0, thinking: false, still: false).contains("<p>Count views.</p>"))
    }
}
