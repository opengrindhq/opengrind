import Foundation
import OpenGrindCore
import OpenGrindDossier
import Testing
@testable import OpenGrindSession

/// The two reading rooms' engines: stories saved once and used on other questions, and card marks that persist. The card panel's
/// own rule (a mark only after Reveal) is in the panel.
@Suite("Rooms")
struct RoomsTests {
    static let t0 = Date(timeIntervalSince1970: 1_800_000_000)

    static func store() -> RoomsMemoryStore { RoomsMemoryStore() }

    // MARK: Stories

    @Test func aStorySavedOnceAnswersManyQuestions() throws {
        let book = StoryBook(store: Self.store(), now: { Self.t0 })
        let story = try book.save(title: "The late migration", situation: "A migration slipped.", action: "I cut scope.", result: "We shipped on time.", themes: ["deadline", "ownership"])
        try book.attach(story, to: "story-late-project")
        try book.attach(story, to: "story-tight-deadline")
        try book.attach(story, to: "story-late-project")  // twice is once

        #expect(try book.stories().count == 1)
        #expect(try book.stories(answering: "story-late-project").map(\.id) == [story.id])
        #expect(try book.stories(answering: "story-tight-deadline").map(\.id) == [story.id])
        #expect(try book.stories(answering: "story-unrelated").isEmpty)
        #expect(try book.questions(using: story) == ["story-late-project", "story-tight-deadline"])
    }

    @Test func editingAStoryChangesItEverywhere() throws {
        var clock = Self.t0
        let store = Self.store()
        let book = StoryBook(store: store, now: { clock })
        var story = try book.save(title: "First", situation: "s", action: "a", result: "r", themes: ["failure"])
        try book.attach(story, to: "q1")
        try book.attach(story, to: "q2")
        clock = Self.t0.addingTimeInterval(3600)
        story.result = "A better result."
        story.themes = ["failure", "learning", "learning"]
        let updated = try StoryBook(store: store, now: { clock }).update(story)

        #expect(updated.updatedAt == clock)
        #expect(updated.createdAt == Self.t0)
        for q in ["q1", "q2"] {
            let found = try book.stories(answering: q)
            #expect(found.count == 1)
            #expect(found.first?.result == "A better result.")
            #expect(found.first?.themes == ["failure", "learning"])
        }
    }

    @Test func aSecondBookOverTheSameStoreSeesTheStories() throws {
        let store = Self.store()
        let first = StoryBook(store: store, now: { Self.t0 })
        let story = try first.save(title: "Kept", situation: "s", action: "a", result: "r", themes: ["conflict"])
        try first.attach(story, to: "q1")

        let second = StoryBook(store: store)
        #expect(try second.stories().map(\.title) == ["Kept"])
        #expect(try second.stories(answering: "q1").first?.themes == ["conflict"])
    }

    @Test func suggestionsShareThemesAndSkipWhatIsAttached() throws {
        var clock = Self.t0
        let book = StoryBook(store: Self.store(), now: { clock })
        let both = try book.save(title: "both", situation: "s", action: "a", result: "r", themes: ["conflict", "feedback"])
        clock = clock.addingTimeInterval(10)
        let one = try book.save(title: "one", situation: "s", action: "a", result: "r", themes: ["conflict"])
        clock = clock.addingTimeInterval(10)
        let other = try book.save(title: "other", situation: "s", action: "a", result: "r", themes: ["deadline"])

        var found = try book.suggestions(forThemes: ["conflict", "feedback"], questionID: "q")
        #expect(found.map(\.title) == ["both", "one"])  // two shared themes first
        #expect(!found.contains(other))

        try book.attach(both, to: "q")
        found = try book.suggestions(forThemes: ["conflict", "feedback"], questionID: "q")
        #expect(found.map(\.title) == ["one"])  // already attached: not suggested again
        #expect(try book.suggestions(forThemes: [], questionID: "q").isEmpty)

        // Of two stories that fit equally, the one used on fewer questions comes first.
        try book.attach(one, to: "other-question-1")
        try book.attach(one, to: "other-question-2")
        let spare = try book.save(title: "spare", situation: "s", action: "a", result: "r", themes: ["conflict"])
        #expect(try book.suggestions(forThemes: ["conflict"], questionID: "fresh").first?.id == spare.id)
        _ = other
    }

    @Test func deletingAStoryRemovesItsUses() throws {
        let store = Self.store()
        let book = StoryBook(store: store)
        let story = try book.save(title: "gone", situation: "s", action: "a", result: "r", themes: ["failure"])
        try book.attach(story, to: "q1")
        try book.delete(story)
        #expect(try book.stories().isEmpty)
        #expect(try store.uses().isEmpty)
        #expect(try book.stories(answering: "q1").isEmpty)
    }

    @Test func detachingKeepsTheStory() throws {
        let book = StoryBook(store: Self.store())
        let story = try book.save(title: "kept", situation: "s", action: "a", result: "r")
        try book.attach(story, to: "q1")
        try book.attach(story, to: "q2")
        try book.detach(story, from: "q1")
        #expect(try book.stories(answering: "q1").isEmpty)
        #expect(try book.stories(answering: "q2").count == 1)
        #expect(try book.stories().count == 1)
    }

    // MARK: Cards

    @Test func aMarkIsKeptAndCountsEachTimeItIsSet() throws {
        let store = Self.store()
        try store.setMark(.partly, questionID: "a", at: Self.t0)
        try store.setMark(.knew, questionID: "a", at: Self.t0.addingTimeInterval(60))
        try store.setMark(.not, questionID: "b", at: Self.t0)
        let marks = try store.allMarks()
        #expect(marks["a"] == CardMarkRecord(questionID: "a", mark: .knew, seen: 2, at: Self.t0.addingTimeInterval(60)))
        #expect(marks["b"]?.seen == 1)
    }

    @Test func reviewBringsBackWhatYouDidNotKnowThenPartlyThenTheOldestKnown() {
        func record(_ id: String, _ mark: CardMark, _ age: Double) -> CardMarkRecord { .init(questionID: id, mark: mark, at: Date(timeIntervalSince1970: 1_000_000 - age)) }
        let all = [record("new-knew", .knew, 1), record("old-knew", .knew, 90), record("partly", .partly, 5),
                   record("new-not", .not, 2), record("old-not", .not, 9), record("removed", .not, 500)]
        let marks = Dictionary(uniqueKeysWithValues: all.map { ($0.questionID, $0) })
        let shelves = CardReview.shelves(marks: marks, among: Set(all.map(\.questionID)).subtracting(["removed"]))
        #expect(shelves.map(\.mark) == [.not, .partly, .knew])
        #expect(shelves.flatMap(\.ids) == ["old-not", "new-not", "partly", "old-knew", "new-knew"])
        #expect(CardReview.shelves(marks: [:], among: ["a"]).isEmpty)
    }

    @Test func aCardPageReadsFromTheCatalogDirectory() throws {
        let temp = TemporaryDirectory()
        let directory = temp.file("catalog")
        try FileManager.default.createDirectory(at: directory.appending(path: "q"), withIntermediateDirectories: true)
        let library = ProblemLibrary(catalogDirectories: [directory])
        try """
        {"id": "card-process-vs-thread", "title": "Process versus thread", "statement": "What is the difference between a process and a thread?",
         "answer": "A process owns an address space; threads share it.", "points": ["own memory", "shared memory"], "theme": "os", "difficulty": "easy", "domain": "fundamentals"}
        """.write(to: directory.appending(path: "q/card-process-vs-thread.json"), atomically: true, encoding: .utf8)

        let catalog = RoomsCatalog(library: library)
        let card = try catalog.card(id: "card-process-vs-thread")
        #expect(card.points.count == 2)
        #expect(throws: (any Error).self) { try catalog.card(id: "card-missing") }
    }
}
