import Foundation
import Testing
@testable import OpenGrindDossier

/// A question written as a story, as `q/<id>.json` carries it (`formats/story.schema.json`).
@Suite("System design: a story question")
struct SystemDesignStoryTests {
    static let page = """
        {"id": "hld-views", "title": "View Counter", "track": "hld", "category": "counting", "difficulty": "medium",
         "statement": "Count views.",
         "story": {"format": 1, "wayIn": "grow-by-pressure",
           "sections": [
             {"id": "question", "kind": "question", "title": "The question", "html": "<p>Count views.</p>", "figures": []},
             {"id": "one-table", "kind": "step", "title": "Step 1: Count every view", "number": 1, "map": "one-table",
              "think": "What's simplest?", "exit": "Why does it work?",
              "html": "<p class=\\"think\\"><b>Think first.</b> What's simplest?</p><div class=\\"after-think\\"><p>One row.</p></div>",
              "figures": [{"id": "diagram", "group": "one-table", "n": 1}]},
             {"id": "final", "kind": "final", "title": "The final design", "map": null, "html": "", "figures": []},
             {"id": "go-deeper", "kind": "go-deeper", "title": "Go deeper", "html": "", "figures": []},
             {"id": "restart", "kind": "deeper", "title": "A server restarts", "html": "<p>Lost a second.</p>", "figures": []}],
           "map": {"figure": "diagram", "stages": ["one-table"]},
           "levels": {"mid": "Counts.", "senior": "Batches.", "staff": "Restarts."},
           "checkYourself": [{"step": "one-table", "question": "Why does it work?"}],
           "numbers": [], "terms": [], "lesson": {"steps": []}}}
        """

    @Test("The story decodes beside the question, and what the reader doesn't read is left alone")
    func decodes() throws {
        let q = try JSONDecoder().decode(SystemDesignQuestion.self, from: Data(Self.page.utf8))
        let story = try #require(q.story)
        #expect(q.chapter == nil)
        #expect(story.sections.map(\.kind) == [.question, .step, .final, .goDeeper, .deeper])
        #expect(story.steps.map(\.id) == ["one-table"])
        #expect(story.steps.first?.number == 1 && story.steps.first?.map == "one-table")
        #expect(story.sections[2].map == nil)
        #expect(story.steps.first?.figures == [.init(id: "diagram", group: "one-table", n: 1)])
        #expect(story.map == .init(figure: "diagram", stages: ["one-table"]))
        #expect(story.levels?.senior == "Batches.")
        #expect(story.checkYourself == [.init(step: "one-table", question: "Why does it work?")])
    }
}
