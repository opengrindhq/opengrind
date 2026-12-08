import Foundation
import OpenGrindCore

/// Stories, their uses and card marks kept in memory. It stands in for user.db until the data layer's `UserStore` implements
/// `StoryStoring` and `CardMarkStoring` on its own handle (user.db has one owner); the tests use it for the same reason.
/// Nothing here survives a restart.
public final class RoomsMemoryStore: StoryStoring, CardMarkStoring, CustomTestStoring, StoryDraftStoring, @unchecked Sendable {
    private let lock = NSLock()
    private var stories: [String: Story] = [:]
    private var used: [(storyID: String, questionID: String)] = []
    private var usedAt: [String: Date] = [:]
    private var marks: [String: CardMarkRecord] = [:]
    private var custom: [String: [CustomTest]] = [:]
    private var storyDrafts: [String: StoryDraft] = [:]

    public init() {}

    public func allStories() throws -> [Story] {
        lock.lock(); defer { lock.unlock() }
        return Array(stories.values)
    }

    public func save(_ story: Story) throws {
        lock.lock(); defer { lock.unlock() }
        stories[story.id] = story
    }

    public func delete(storyID: String) throws {
        lock.lock(); defer { lock.unlock() }
        stories[storyID] = nil
        storyDrafts["edit:\(storyID)"] = nil
        used.removeAll { $0.storyID == storyID }
    }

    public func attach(storyID: String, questionID: String, at: Date) throws {
        lock.lock(); defer { lock.unlock() }
        guard stories[storyID] != nil, !used.contains(where: { $0.storyID == storyID && $0.questionID == questionID }) else { return }
        used.append((storyID, questionID))
        usedAt[questionID] = max(usedAt[questionID] ?? at, at)
    }

    public func storyDates() throws -> [String: Date] {
        lock.lock(); defer { lock.unlock() }
        return usedAt.filter { question, _ in used.contains { $0.questionID == question } }
    }

    public func detach(storyID: String, questionID: String) throws {
        lock.lock(); defer { lock.unlock() }
        used.removeAll { $0.storyID == storyID && $0.questionID == questionID }
    }

    public func uses() throws -> [(storyID: String, questionID: String)] {
        lock.lock(); defer { lock.unlock() }
        return used.sorted { ($0.storyID, $0.questionID) < ($1.storyID, $1.questionID) }
    }

    public func allMarks() throws -> [String: CardMarkRecord] {
        lock.lock(); defer { lock.unlock() }
        return marks
    }

    public func setMark(_ mark: CardMark, questionID: String, at: Date) throws {
        lock.lock(); defer { lock.unlock() }
        marks[questionID] = CardMarkRecord(questionID: questionID, mark: mark, seen: (marks[questionID]?.seen ?? 0) + 1, at: at)
    }

    public func customTests(question: String) throws -> [CustomTest] {
        lock.lock(); defer { lock.unlock() }
        return custom[question] ?? []
    }

    public func saveCustomTests(_ tests: [CustomTest], question: String, at: Date) throws {
        lock.lock(); defer { lock.unlock() }
        custom[question] = tests.isEmpty ? nil : tests
    }

    // MARK: Story drafts

    public func keptStoryDraft(_ kind: StoryDraftKind, target: String) throws -> StoryDraft? {
        lock.lock(); defer { lock.unlock() }
        return storyDrafts["\(kind.rawValue):\(target)"]
    }

    public func saveStoryDraft(_ draft: StoryDraft, kind: StoryDraftKind, target: String, at: Date) throws {
        lock.lock(); defer { lock.unlock() }
        storyDrafts["\(kind.rawValue):\(target)"] = draft
    }

    public func clearStoryDraft(_ kind: StoryDraftKind, target: String) throws {
        lock.lock(); defer { lock.unlock() }
        storyDrafts["\(kind.rawValue):\(target)"] = nil
    }
}
