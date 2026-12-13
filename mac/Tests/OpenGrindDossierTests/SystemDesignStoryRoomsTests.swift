import Foundation
import Testing
@testable import OpenGrindCore
@testable import OpenGrindDossier

/// What Learn, Interview and Practice read from a story question: its written lesson, interview, practice and words, made into the
/// dossier the engine takes.
@Suite("System design: a story question's rooms")
struct SystemDesignStoryRoomsTests {
    static let page = #"""
{"id": "hld-views", "title": "View Counter", "track": "hld", "category": "counting", "difficulty": "medium",
 "statement": "Count views.",
 "story": {"format": 1, "wayIn": "grow-by-pressure",
   "sections": [
     {"id": "question", "kind": "question", "title": "The question", "html": "<p>Count views.</p>", "figures": []},
     {"id": "one-table", "kind": "step", "title": "Step 1: Count every view", "number": 1, "map": "one-table", "idea": "One row per page.",
      "think": "What's simplest?", "exit": "Why does it work?", "html": "<p>One row.</p><figure><svg><text>x</text></svg><figcaption>The map</figcaption></figure>", "figures": []},
     {"id": "batch", "kind": "step", "title": "Step 2: Add up views in memory", "number": 2, "map": "batch",
      "think": "How do we write less?", "exit": "Why fewer writes?", "html": "<p>Add up.</p>", "figures": []},
     {"id": "read-cache", "kind": "step", "title": "Step 3: Serve from a cache", "number": 3, "map": "batch",
      "think": "Every load?", "html": "<table><tr><td>a</td><td>b</td></tr></table>", "figures": []}],
   "map": {"figure": "diagram", "stages": ["one-table", "batch"]},
   "levels": {"mid": "Counts.", "senior": "Batches.", "staff": "Restarts."},
   "checkYourself": [],
   "numbers": [{"id": "peak", "label": "Views at peak", "kind": "assumption", "value": 200000, "text": "200K views/s", "said": "200 thousand views a second", "unit": "views/s"},
               {"id": "writes", "label": "Writes a second", "kind": "formula", "value": 200, "text": "200 writes/s", "unit": "writes/s", "worked": "200K / 1,000"},
               {"id": "extra", "label": "An aside", "kind": "formula", "value": 1, "text": "1", "unit": "", "aside": true}],
   "terms": [{"id": "counter-row", "name": "counter row", "plain": "a row that holds one running count", "step": "one-table"},
             {"id": "batching", "name": "batching", "plain": "adding up before one write", "step": "batch", "also": ["batched writes"], "held_back": true, "say_instead": "writing less often"}],
   "lesson": {"steps": [
       {"step": "one-table", "frame": "Start simple.", "ask": "Simplest way?", "answers": {"right": ["One row per page"]}, "hint": "One row.",
        "beats": [{"say": "Each view adds one.", "board": "map@one-table", "note": "view → +1"}], "term": "counter-row"},
       {"step": "batch", "frame": "Too many writes.", "ask": "Write less?", "answers": {"right": ["Add up"], "wrong": [{"says": "A bigger database", "breaks": "none takes it", "shows": "load"}]},
        "hint": "Wait a second?", "beats": [{"say": "Add up a second.", "board": "map@batch"}, {"say": "Timeline.", "board": "late@two-clocks"}], "term": "batching"},
       {"step": "read-cache", "frame": "Pages are slow.", "ask": "Every load?", "answers": {"right": ["A cache"]}, "hint": "Totals change slowly.",
        "beats": [{"say": "Read a cache.", "board": "map@read-cache"}]}],
     "recap": [{"say": "Added up, then written.", "board": "map@final"}]},
   "interview": {"opening": "Design a view counter.",
     "clarifications": [{"ask": "How fresh?", "answer": "A minute.", "shows": "load"}],
     "path": [{"phase": "Scope", "minutes": 5, "steps": []}, {"phase": "The design", "minutes": 20, "steps": ["one-table", "batch"]}],
     "probes": [{"step": "batch", "first": "What happens at peak?", "push": ["And a crash?", "And a restart?"], "good": "Adds up in memory."}],
     "wrong_roads": [{"says": "One write per view", "exposes": "The database can't keep up.", "shows": "map@batch"}],
     "rubric": [{"dimension": "architecture", "strong": "Adds up.", "weak": "A write per view.", "level": {"senior": "Without a push."}},
                {"dimension": "nonsense", "strong": "x", "weak": "y"}],
     "notes": "Let them size it."},
   "practice": {"brief": "Design a view counter.", "plan": [{"part": "Design", "minutes": 25}],
     "checkpoints": [{"id": "peak", "case": "At peak, 200K views/s arrive.", "passes": "It writes far less.", "steps": ["batch"], "hints": ["Look at the writes.", "Could a server wait?", "Add up, then write."]}],
     "self_check": {"mid": ["I counted."], "senior": [], "staff": []}}}}
"""#

    static func question() throws -> SystemDesignQuestion { try JSONDecoder().decode(SystemDesignQuestion.self, from: Data(page.utf8)) }

    @Test("A picture reference names the board's figure, and the map at a step without a stage of its own is the stage before")
    func pictures() throws {
        let story = try #require(try Self.question().story)
        #expect(story.hasRooms)
        #expect(story.figureName("map@one-table") == "diagram:one-table" && story.figureName("map@read-cache") == "diagram:batch")
        #expect(story.figureName("map@final") == "diagram:batch", "no final stage: the last one")
        #expect(story.figureName("late@two-clocks") == "late:two-clocks" && story.figureName("load") == "load")
        #expect(story.figureName("map@question") == nil, "before the map has a stage")
    }

    @Test("The written lesson becomes the teacher's notes, each step with its map stage last")
    func lesson() throws {
        let teaching = try #require(try Self.question().interviewDossier()?.teaching)
        #expect(teaching.isStory && teaching.lesson.count == 3)
        let first = try #require(teaching.lesson[0].story)
        #expect(first.title == "Count every view" && first.frame == "Start simple." && first.exit == "Why does it work?")
        #expect(first.term?.name == "counter row" && first.map == "diagram:one-table")
        #expect(teaching.lesson[0].goal == "They can answer: Why does it work?")
        #expect(teaching.lesson[1].figures == ["late:two-clocks", "load", "diagram:batch"])
        #expect(teaching.lesson[1].story?.wrong == [StoryWrongAnswer(says: "A bigger database", breaks: "none takes it", shows: "load")])
        #expect(teaching.lesson[2].figures == ["diagram:batch"] && teaching.lesson[2].story?.exit == nil && teaching.lesson[2].goal == "A cache")
        #expect(teaching.recap == [StoryBeat(say: "Added up, then written.", board: "diagram:batch")])
        #expect(teaching.terms?.map(\.name) == ["counter row", "batching"])
    }

    @Test("The interview, the checkpoints' hints and the words make the interviewer's dossier")
    func interview() throws {
        let d = try #require(try Self.question().interviewDossier(trackName: "High-level design"))
        #expect(d.clarifications == [Clarification(question: "How fresh?", answer: "A minute.", figures: ["load"])])
        #expect(d.solutionLadder.map(\.name) == ["Count every view", "Add up views in memory", "Serve from a cache"])
        #expect(d.solutionLadder.map(\.idea) == ["One row per page.", "Too many writes.", "Pages are slow."])
        #expect(d.solutionLadder.map(\.optimal) == [false, false, true])
        #expect(d.wrongApproaches.first?.idea == "One write per view" && d.wrongApproaches.first?.figures == ["diagram:batch"])
        #expect(d.hints.map(\.level) == [1, 2, 3] && d.hints.first?.when == "At peak, 200K views/s arrive.")
        #expect(d.neverReveal == ["batching"] && d.safeWords == [SafeWord(phrase: "batching", say: "writing less often")])
        #expect(d.vocabulary == ["counter row", "batching", "batched writes"])
        #expect(d.rubric == [RubricItem(dimension: .architecture, strong: "Adds up. Senior: Without a push.", weak: "A write per view.")])
        #expect(d.design?.scale == ["Views at peak: 200 thousand views a second"])
        #expect(d.design?.deepDives == [FollowUp(question: "What happens at peak?", goodAnswer: "Adds up in memory.", push: "And a crash? Then: And a restart?")])
        #expect(d.design?.track == "High-level design")
        let notes = d.interviewerNotes
        #expect(notes.hasPrefix("Let them size it.\n\nOpen with: Design a view counter.\n\nGive no answer of theirs away"))
        #expect(notes.contains("- Scope, about 5 min\n- The design, about 20 min: Count every view; Add up views in memory"))
        #expect(notes.contains("What each level reaches:\n- Mid: Counts.\n- Senior: Batches.\n- Staff: Restarts."))
        let reference = try #require(d.design?.referenceDesign)
        #expect(reference.contains("## Step 1: Count every view\nOne row.\nThe map") && !reference.contains("<svg") && !reference.contains("x\n"))
        #expect(reference.contains("a | b |"))
    }

    @Test("A story without its lesson and interview has no rooms")
    func noRooms() throws {
        var q = try Self.question()
        q.story?.interview = nil
        #expect(q.story?.hasRooms == false && q.interviewDossier() == nil)
    }
}
