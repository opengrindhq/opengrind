import Foundation
import OpenGrindDossier
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// What a story's page and a card's panel share: a card reads with its answer, a mark outlives the model, a draft waits for its
/// question, a deck steps through its list, a story saved on one question is offered on the next, and a deleted one goes from all of them.
@MainActor
@Suite("Stories and cards")
struct RoomsModelTests {
    let directory: URL
    let catalog: URL

    init() throws {
        directory = FileManager.default.temporaryDirectory.appending(path: "opengrind-rooms-\(UUID().uuidString)", directoryHint: .isDirectory)
        catalog = directory.appending(path: "catalog", directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: catalog.appending(path: "q"), withIntermediateDirectories: true)
    }

    func model(store: any StoryStoring & CardMarkStoring = RoomsMemoryStore()) -> RoomsModel {
        let source = RoomsCatalog(library: ProblemLibrary(catalogDirectories: [catalog]))
        return RoomsModel(source: { source }, store: store)
    }

    func publish(_ entries: [String], pages: [String: String]) throws {
        try "{\"questions\": [\(entries.joined(separator: ","))]}".write(to: catalog.appending(path: "rooms.json"), atomically: true, encoding: .utf8)
        for (id, page) in pages { try page.write(to: catalog.appending(path: "q/\(id).json"), atomically: true, encoding: .utf8) }
    }

    func card(_ id: String, answer: String) -> (entry: String, page: String) {
        ("""
        {"id": "\(id)", "title": "\(id)", "summary": "A card to learn.", "domain": "fundamentals", "difficulty": "easy", "topics": {"primary": "os/memory"}, "knownAs": null, "themes": ["os"]}
        """, """
        {"id": "\(id)", "title": "\(id)", "statement": "What is \(id)?", "answer": "\(answer)", "points": ["a", "b"], "theme": "os", "difficulty": "easy"}
        """)
    }

    func story(_ id: String, themes: [String]) -> (entry: String, page: String) {
        let list = themes.map { "\"\($0)\"" }.joined(separator: ",")
        return ("""
        {"id": "\(id)", "title": "\(id)", "summary": "A story question.", "domain": "behavioural", "difficulty": "medium", "topics": {"primary": "past-work/conflict"}, "knownAs": null, "themes": [\(list)]}
        """, """
        {"id": "\(id)", "title": "\(id)", "statement": "Tell me about \(id).", "themes": [\(list)], "difficulty": "medium",
         "followUps": [{"ask": "What did you do?", "listenFor": "Your own part."}], "rubric": [{"skill": "Ownership", "strong": "I did.", "weak": "We did."}]}
        """)
    }

    @Test func aCardReadsWithItsAnswerAndAMarkOutlivesTheModel() throws {
        let one = card("card-one", answer: "Secret one."), two = card("card-two", answer: "Secret two.")
        try publish([one.entry, two.entry], pages: ["card-one": one.page, "card-two": two.page])
        let store = RoomsMemoryStore()
        let model = model(store: store)
        var changes = 0
        model.changed = { changes += 1 }
        model.reload()
        #expect(model.card("card-one")?.answer == "Secret one.")
        #expect(model.card("no-such-card") == nil)
        #expect(model.mark(.partly, card: "card-one"))
        #expect(model.mark(.knew, card: "card-one"))
        #expect(model.marks["card-one"]?.mark == .knew && model.marks["card-one"]?.seen == 2)
        #expect(changes == 2, "each mark tells Explore its status column changed")

        let again = self.model(store: store)
        again.reload()
        #expect(again.marks["card-one"]?.mark == .knew)
        #expect(again.marks["card-two"] == nil)
    }

    @Test func aQuestionTheCatalogLacksIsSaidSo() async throws {
        let a = story("story-a", themes: ["conflict"])
        try publish([a.entry], pages: ["story-a": a.page])
        let model = model()
        await model.openStory("story-gone")
        #expect(model.story == nil && model.missingStory == "story-gone")
        #expect(model.problem == nil, "a missing question is not a problem with your saved data")
        await model.openStory("story-a")
        #expect(model.story?.id == "story-a" && model.missingStory == nil)
    }

    @Test func aDraftWaitsForItsQuestionUntilSaved() async throws {
        let a = story("story-a", themes: ["conflict"])
        try publish([a.entry], pages: ["story-a": a.page])
        let model = model()
        var changes = 0
        model.changed = { changes += 1 }
        await model.openStory("story-a")
        model.drafts["story-a"] = StoryDraft(title: "", situation: "We shipped late.", action: "", result: "")
        await model.openStory("story-a")
        #expect(model.drafts["story-a"]?.situation == "We shipped late.", "coming back finds what was typed")
        model.saveNewStory(title: "", situation: "We shipped late.", action: "I cut scope.", result: "On time next.")
        #expect(model.drafts["story-a"] == nil)
        #expect(model.attached.first?.title == "story-a", "an untitled story takes the question's title")
        #expect(changes == 1)
    }

    @Test func aDraftIsKeptOnDiskAndComesBackAfterAQuit() async throws {
        let a = story("story-a", themes: ["conflict"])
        try publish([a.entry], pages: ["story-a": a.page])
        let store = RoomsMemoryStore()
        let first = model(store: store)
        await first.openStory("story-a")
        first.drafts["story-a"] = StoryDraft(title: "Late", situation: "We shipped late.", action: "", result: "")
        #expect(try store.keptStoryDraft(.new, target: "story-a") == nil, "nothing is written until typing pauses")
        first.keepDraftsNow()
        #expect(try store.keptStoryDraft(.new, target: "story-a")?.situation == "We shipped late.")

        // A new run of the app: the question's page finds what was typed.
        let second = model(store: store)
        await second.openStory("story-a")
        #expect(second.drafts["story-a"] == StoryDraft(title: "Late", situation: "We shipped late.", action: "", result: ""))
        second.saveNewStory(title: "Late", situation: "We shipped late.", action: "I cut scope.", result: "On time next.")
        #expect(try store.keptStoryDraft(.new, target: "story-a") == nil, "saved, the draft is gone from disk too")
        let third = model(store: store)
        await third.openStory("story-a")
        #expect(third.drafts["story-a"] == nil)
    }

    @Test func aDraftEmptiedOrDroppedIsForgotten() async throws {
        let a = story("story-a", themes: ["conflict"])
        try publish([a.entry], pages: ["story-a": a.page])
        let store = RoomsMemoryStore()
        let model = model(store: store)
        await model.openStory("story-a")
        model.drafts["story-a"] = StoryDraft(title: "", situation: "x", action: "", result: "")
        model.keepDraftsNow()
        model.drafts["story-a"] = nil
        model.keepDraftsNow()
        #expect(try store.keptStoryDraft(.new, target: "story-a") == nil)
    }

    @Test func aDraftIsKeptAfterAPauseInTyping() async throws {
        let a = story("story-a", themes: ["conflict"])
        try publish([a.entry], pages: ["story-a": a.page])
        let store = RoomsMemoryStore()
        let model = model(store: store)
        await model.openStory("story-a")
        model.drafts["story-a"] = StoryDraft(title: "", situation: "a", action: "", result: "")
        model.keepDraftsSoon()
        model.drafts["story-a"] = StoryDraft(title: "", situation: "ab", action: "", result: "")
        model.keepDraftsSoon()
        try await eventually("the draft written") { (try? store.keptStoryDraft(.new, target: "story-a")) != nil }
        #expect(try store.keptStoryDraft(.new, target: "story-a")?.situation == "ab", "the last words, written once typing stopped")
    }

    @Test func aChangeToASavedStoryIsKeptUntilSavedOrChangedBack() async throws {
        let a = story("story-a", themes: ["conflict"])
        try publish([a.entry], pages: ["story-a": a.page])
        let store = RoomsMemoryStore()
        let first = model(store: store)
        await first.openStory("story-a")
        first.saveNewStory(title: "Mine", situation: "s", action: "a", result: "r")
        var saved = try #require(first.attached.first)
        var changed = saved
        changed.situation = "s, and more"
        first.edits[saved.id] = changed
        first.keepDraftsNow()
        #expect(try store.keptStoryDraft(.edit, target: saved.id)?.situation == "s, and more")

        let second = model(store: store)
        await second.openStory("story-a")
        #expect(second.edits[saved.id]?.situation == "s, and more", "the story as saved, with what was typed in place")
        #expect(second.edits[saved.id]?.title == "Mine")
        second.edits[saved.id] = nil
        second.keepDraftsNow()
        #expect(try store.keptStoryDraft(.edit, target: saved.id) == nil, "changed back to what is saved, nothing is kept")

        second.edits[saved.id] = changed
        second.keepDraftsNow()
        saved = try #require(second.attached.first)
        #expect(second.update(changed))
        #expect(try store.keptStoryDraft(.edit, target: saved.id) == nil, "saved, it is gone from disk")
        let third = model(store: store)
        await third.openStory("story-a")
        #expect(third.edits[saved.id] == nil)
        #expect(third.attached.first?.situation == "s, and more")
    }

    @Test func onlyAQuestionsFirstStoryPutsUpTheCard() async throws {
        let a = story("story-a", themes: ["conflict"]), b = story("story-b", themes: ["conflict"])
        try publish([a.entry, b.entry], pages: ["story-a": a.page, "story-b": b.page])
        let model = model()
        await model.openStory("story-a")
        model.saveNewStory(title: "The launch", situation: "We shipped late again.", action: "I cut scope.", result: "")
        let written = try #require(model.written)
        #expect(written.questionID == "story-a" && written.title == "The launch")
        #expect(written.parts == [.init(name: "What was happening", words: 4), .init(name: "What you did", words: 3)], "a part left empty isn't ticked")
        #expect(written.stories == 1 && written.uses == 1)
        #expect(written.storiesLine == "1 story written" && written.usesLine == "Used on 1 question")

        // Save changes is no first save.
        model.dismissWritten()
        var changed = try #require(model.attached.first)
        changed.result = "On time next."
        #expect(model.update(changed))
        #expect(model.written == nil, "Save changes puts up no card")

        // A second story on a question that has one is no first save either.
        model.saveNewStory(title: "Another", situation: "s", action: "a", result: "r")
        #expect(model.written == nil)

        // Another question's first story is, and counts every story written.
        await model.openStory("story-b")
        model.saveNewStory(title: "", situation: "s", action: "a", result: "r")
        #expect(model.written?.questionID == "story-b" && model.written?.stories == 3 && model.written?.title == "story-b")
        await model.openStory("story-a")
        #expect(model.written == nil, "another question's page dismisses it")
    }

    @Test func aQuestionKnowsWhetherAStoryIsWrittenForIt() async throws {
        let one = story("s1", themes: ["teamwork"])
        try publish([one.entry], pages: ["s1": one.page])
        let model = model()
        await model.openStory("s1")
        #expect(!model.questionsWithStory.contains("s1"))
        model.saveNewStory(title: "The launch", situation: "s", action: "a", result: "r")
        #expect(model.questionsWithStory.contains("s1"))
        model.detach(try #require(model.attached.first))
        #expect(!model.questionsWithStory.contains("s1"), "taken off the question, the row says so at once")
    }

    @Test func aDeckStepsThroughItsListOnceEach() {
        let deck = QuestionDeck(["a", "b", "a", "c"], current: "b")
        #expect(deck.ids == ["a", "b", "c"])
        #expect(deck.before("a") == nil && deck.after("a") == "b")
        #expect(deck.before("c") == "b" && deck.after("c") == nil)
        #expect(deck.position(of: "c") == 2)
        #expect(QuestionDeck(["a", "b"], current: "z").ids == ["z"], "a list that lost the card shows it alone")
        #expect(QuestionDeck([], current: "z").ids == ["z"])
    }

    @Test func deletingAStoryTakesItOffEveryQuestion() async throws {
        let a = story("story-a", themes: ["conflict"]), b = story("story-b", themes: ["conflict"])
        try publish([a.entry, b.entry], pages: ["story-a": a.page, "story-b": b.page])
        let model = model()
        model.reload()
        await model.openStory("story-a")
        model.saveNewStory(title: "The launch", situation: "s", action: "a", result: "r")
        let saved = try #require(model.attached.first)
        await model.openStory("story-b")
        model.attach(saved)
        #expect(model.uses(of: saved) == 2)
        #expect(model.questionsWithStory == ["story-a", "story-b"])
        var changes = 0
        model.changed = { changes += 1 }
        model.delete(saved)
        #expect(model.attached.isEmpty && model.myStories.isEmpty)
        #expect(model.questionsWithStory.isEmpty, "the question not on screen says so at once too")
        #expect(changes == 1, "Explore's Written column reads it again")
    }

    @Test func aStoryThatCouldNotBeDeletedStays() async throws {
        let a = story("story-a", themes: ["conflict"])
        try publish([a.entry], pages: ["story-a": a.page])
        let store = UndeletableStories()
        let model = model(store: store)
        await model.openStory("story-a")
        model.saveNewStory(title: "The launch", situation: "s", action: "a", result: "r")
        let saved = try #require(model.attached.first)
        model.delete(saved)
        #expect(model.attached.map(\.id) == [saved.id])
        #expect(model.questionsWithStory == ["story-a"])
        #expect(model.problem != nil)
    }

    @Test func theDeleteQuestionSaysHowManyLoseTheStory() {
        #expect(StoryDeleteWords.message(uses: 1) == "This can't be undone.")
        #expect(StoryDeleteWords.message(uses: 3) == "It's used on 3 questions and goes from all of them. This can't be undone.")
    }

    @Test func aStorySavedOnOneQuestionIsOfferedOnTheNext() async throws {
        let a = story("story-a", themes: ["conflict"]), b = story("story-b", themes: ["conflict", "feedback"]), c = story("story-c", themes: ["deadline"])
        try publish([a.entry, b.entry, c.entry], pages: ["story-a": a.page, "story-b": b.page, "story-c": c.page])
        let model = model()
        model.reload()
        await model.openStory("story-a")
        #expect(model.story?.title == "story-a")
        model.saveNewStory(title: "The review fight", situation: "s", action: "a", result: "r")
        #expect(model.attached.map(\.title) == ["The review fight"])

        await model.openStory("story-b")
        #expect(model.attached.isEmpty)
        #expect(model.suggestions.map(\.title) == ["The review fight"])
        model.attach(model.suggestions[0])
        #expect(model.attached.count == 1)
        #expect(model.suggestions.isEmpty)

        await model.openStory("story-c")  // no theme in common
        #expect(model.suggestions.isEmpty)
        model.update({ var s = model.myStories[0]; s.result = "Better."; return s }())
        await model.openStory("story-a")
        #expect(model.attached.first?.result == "Better.")
    }
}

/// A store whose delete fails, as a full or read-only disk would.
private final class UndeletableStories: StoryStoring, CardMarkStoring, @unchecked Sendable {
    private let store = RoomsMemoryStore()

    func storyDates() throws -> [String: Date] { try store.storyDates() }
    func allStories() throws -> [Story] { try store.allStories() }
    func save(_ story: Story) throws { try store.save(story) }
    func delete(storyID: String) throws { throw CocoaError(.fileWriteNoPermission) }
    func attach(storyID: String, questionID: String, at: Date) throws { try store.attach(storyID: storyID, questionID: questionID, at: at) }
    func detach(storyID: String, questionID: String) throws { try store.detach(storyID: storyID, questionID: questionID) }
    func uses() throws -> [(storyID: String, questionID: String)] { try store.uses() }
    func allMarks() throws -> [String: CardMarkRecord] { try store.allMarks() }
    func setMark(_ mark: CardMark, questionID: String, at: Date) throws { try store.setMark(mark, questionID: questionID, at: at) }
}
