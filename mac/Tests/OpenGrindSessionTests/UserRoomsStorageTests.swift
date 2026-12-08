import Foundation
import OpenGrindCore
import OpenGrindData
import Testing
@testable import OpenGrindSession

/// Stories and card marks in user.db, through the data layer's own store: the tables come from formats/user.sql, nothing is kept
/// in a second connection, and a file that cannot be written is read but not changed.
@Suite("Rooms in user.db")
struct UserRoomsStorageTests {
    static let t0 = Date(timeIntervalSince1970: 1_800_000_000)

    static func open(_ temp: TemporaryDirectory) throws -> UserStore {
        UserStore.open(UserStoreConfig(directory: temp.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
    }

    @Test func storiesAndUsesSurviveReopeningTheFile() throws {
        let temp = TemporaryDirectory()
        let first = try Self.open(temp)
        let book = StoryBook(store: UserRoomsStorage(user: first), now: { Self.t0 })
        let story = try book.save(title: "The late migration", situation: "s", action: "a", result: "r", themes: ["deadline", "ownership"])
        try book.attach(story, to: "story-late-project")
        try book.attach(story, to: "story-tight-deadline")
        try book.attach(story, to: "story-late-project")  // twice is once

        let again = StoryBook(store: UserRoomsStorage(user: try Self.open(temp)))
        #expect(try again.stories().map(\.title) == ["The late migration"])
        #expect(try again.stories().first?.themes == ["deadline", "ownership"])
        #expect(try again.stories().first?.createdAt == Self.t0)
        #expect(try again.questions(using: story) == ["story-late-project", "story-tight-deadline"])
    }

    @Test func customTestsSurviveReopeningTheFileAndAnEmptyListForgetsThem() throws {
        let temp = TemporaryDirectory()
        let tests = [CustomTest(id: "custom-1", fields: ["[1, 2", "3"]), CustomTest(id: "custom-2", fields: ["[4]", "0"])]
        try UserRoomsStorage(user: try Self.open(temp)).saveCustomTests(tests, question: "q1", at: Self.t0)
        let again = UserRoomsStorage(user: try Self.open(temp))
        #expect(try again.customTests(question: "q1") == tests, "kept as typed, a field that doesn't read included")
        #expect(try again.customTests(question: "q2").isEmpty)
        try again.saveCustomTests([], question: "q1", at: Self.t0)
        #expect(try again.customTests(question: "q1").isEmpty)
    }

    @Test func storyDraftsSurviveReopeningTheFileAndAClearForgetsThem() throws {
        let temp = TemporaryDirectory()
        let draft = StoryDraft(title: "Late launch", situation: "We were behind.", action: "", result: "")
        let change = StoryDraft(title: "Better name", situation: "a", action: "b", result: "c")
        let first = UserRoomsStorage(user: try Self.open(temp))
        try first.saveStoryDraft(draft, kind: .new, target: "story-late-project", at: Self.t0)
        try first.saveStoryDraft(change, kind: .edit, target: "story-1", at: Self.t0)
        try first.saveStoryDraft(StoryDraft(title: "", situation: "later", action: "", result: ""), kind: .new, target: "story-late-project", at: Self.t0)
        let again = UserRoomsStorage(user: try Self.open(temp))
        #expect(try again.keptStoryDraft(.new, target: "story-late-project")?.situation == "later", "saving again replaces the draft")
        #expect(try again.keptStoryDraft(.edit, target: "story-1") == change, "a new story and a saved story's change are kept apart")
        #expect(try again.keptStoryDraft(.new, target: "story-1") == nil)
        #expect(try again.keptStoryDraft(.edit, target: "story-other") == nil)
        try again.clearStoryDraft(.new, target: "story-late-project")
        try again.clearStoryDraft(.new, target: "story-late-project")
        #expect(try again.keptStoryDraft(.new, target: "story-late-project") == nil)
        #expect(try again.keptStoryDraft(.edit, target: "story-1") == change)
    }

    @Test func deletingAStoryForgetsItsUnsavedChange() throws {
        let temp = TemporaryDirectory()
        let storage = UserRoomsStorage(user: try Self.open(temp))
        let book = StoryBook(store: storage, now: { Self.t0 })
        let made = try book.save(title: "Mine", situation: "a", action: "b", result: "c", themes: [])
        try storage.saveStoryDraft(StoryDraft(title: "Mine", situation: "changed"), kind: .edit, target: made.id, at: Self.t0)
        try storage.saveStoryDraft(StoryDraft(title: "", situation: "another"), kind: .new, target: made.id, at: Self.t0)
        try book.delete(made)
        #expect(try storage.keptStoryDraft(.edit, target: made.id) == nil)
        #expect(try storage.keptStoryDraft(.new, target: made.id) != nil, "a draft on a question is not the story's")
    }

    @Test func editingAndDeletingAStoryTouchesEveryUse() throws {
        let temp = TemporaryDirectory()
        let storage = UserRoomsStorage(user: try Self.open(temp))
        let book = StoryBook(store: storage, now: { Self.t0 })
        var story = try book.save(title: "First", situation: "s", action: "a", result: "r", themes: ["failure"])
        try book.attach(story, to: "q1")
        try book.attach(story, to: "q2")
        story.result = "A better result."
        story.themes = ["failure", "learning"]
        try StoryBook(store: storage, now: { Self.t0.addingTimeInterval(60) }).update(story)
        for q in ["q1", "q2"] {
            let found = try book.stories(answering: q)
            #expect(found.first?.result == "A better result.")
            #expect(found.first?.themes == ["failure", "learning"])
        }
        try book.delete(story)
        #expect(try storage.uses().isEmpty)
        #expect(try book.stories().isEmpty)
    }

    @Test func marksPersistAndCount() throws {
        let temp = TemporaryDirectory()
        let storage = UserRoomsStorage(user: try Self.open(temp))
        try storage.setMark(.partly, questionID: "card-a", at: Self.t0)
        try storage.setMark(.knew, questionID: "card-a", at: Self.t0.addingTimeInterval(60))
        try storage.setMark(.not, questionID: "card-b", at: Self.t0)

        let marks = try UserRoomsStorage(user: try Self.open(temp)).allMarks()
        #expect(marks["card-a"] == CardMarkRecord(questionID: "card-a", mark: .knew, seen: 2, at: Self.t0.addingTimeInterval(60)))
        #expect(marks["card-b"]?.mark == .not)
    }

    @Test func aFileANewerAppMadeIsReadButNotChanged() throws {
        let temp = TemporaryDirectory()
        let store = try Self.open(temp)
        let book = StoryBook(store: UserRoomsStorage(user: store), now: { Self.t0 })
        try book.save(title: "Kept", situation: "s", action: "a", result: "r")
        store.database?.close()
        let raw = try SQLiteDatabase(path: temp.url.appending(path: "user.db").path)
        try raw.setUserVersion(99)
        raw.close()

        let newer = try Self.open(temp)
        #expect(newer.canWrite == false)
        let storage = UserRoomsStorage(user: newer)
        #expect(try storage.allStories().map(\.title) == ["Kept"])  // reads work
        #expect(throws: UserProgressError.savingPaused) { try storage.setMark(.knew, questionID: "card-a", at: Self.t0) }
        #expect(throws: UserProgressError.savingPaused) { try storage.save(Story(title: "New")) }
        #expect(try storage.allMarks().isEmpty)
    }
}
