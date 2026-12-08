import Foundation

/// A story you tell: what was happening, what you did, what came of it. Written once, used on any question it fits.
public struct Story: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var situation: String
    public var action: String
    public var result: String
    /// Theme ids from the catalog. A story is suggested on questions that share one.
    public var themes: [String]
    public var createdAt: Date
    public var updatedAt: Date

    public init(
        id: String = UUID().uuidString, title: String, situation: String = "", action: String = "", result: String = "",
        themes: [String] = [], createdAt: Date = Date(), updatedAt: Date? = nil
    ) {
        self.id = id; self.title = title; self.situation = situation; self.action = action; self.result = result
        self.themes = themes; self.createdAt = createdAt; self.updatedAt = updatedAt ?? createdAt
    }

    /// Nothing written yet in the three parts.
    public var isBlank: Bool { [situation, action, result].allSatisfy { $0.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty } }
}

extension StoryStoring {
    public func storyDates() throws -> [String: Date] { [:] }
}

/// Where stories live. The data layer's `UserStore` keeps them in user.db (until it does, `RoomsMemoryStore` holds them).
public protocol StoryStoring: Sendable {
    /// When a story was last put on each question that has one.
    func storyDates() throws -> [String: Date]
    func allStories() throws -> [Story]
    /// Inserts a story or replaces the one with the same id, with its themes.
    func save(_ story: Story) throws
    /// Removes a story, its themes and its uses.
    func delete(storyID: String) throws
    func attach(storyID: String, questionID: String, at: Date) throws
    func detach(storyID: String, questionID: String) throws
    /// `(story id, question id)` for every use.
    func uses() throws -> [(storyID: String, questionID: String)]
}

/// Your stories and where they are used. A story is saved once and attached to as many questions as it fits; changing it
/// changes it everywhere, since a question points at the story and holds no copy.
public struct StoryBook: Sendable {
    public let store: any StoryStoring
    private let now: @Sendable () -> Date

    public init(store: any StoryStoring, now: @escaping @Sendable () -> Date = { Date() }) {
        self.store = store; self.now = now
    }

    /// Newest change first.
    public func stories() throws -> [Story] {
        try store.allStories().sorted { ($0.updatedAt, $0.id) > ($1.updatedAt, $1.id) }
    }

    @discardableResult
    public func save(title: String, situation: String, action: String, result: String, themes: [String] = []) throws -> Story {
        let story = Story(
            title: title.trimmingCharacters(in: .whitespacesAndNewlines), situation: situation, action: action, result: result,
            themes: themes.uniqued(), createdAt: now())
        try store.save(story)
        return story
    }

    /// Replaces a story's text; its id, its uses and its creation date stay.
    @discardableResult
    public func update(_ story: Story) throws -> Story {
        var story = story
        story.themes = story.themes.uniqued()
        story.updatedAt = now()
        try store.save(story)
        return story
    }

    public func delete(_ story: Story) throws { try store.delete(storyID: story.id) }

    public func attach(_ story: Story, to questionID: String) throws { try store.attach(storyID: story.id, questionID: questionID, at: now()) }
    public func detach(_ story: Story, from questionID: String) throws { try store.detach(storyID: story.id, questionID: questionID) }

    /// The stories you have attached to this question.
    public func stories(answering questionID: String) throws -> [Story] {
        let ids = Set(try store.uses().filter { $0.questionID == questionID }.map(\.storyID))
        return try stories().filter { ids.contains($0.id) }
    }

    /// The questions this story answers.
    public func questions(using story: Story) throws -> [String] {
        try store.uses().filter { $0.storyID == story.id }.map(\.questionID).sorted()
    }

    /// Stories that could answer a question with these themes and are not attached yet: most shared themes first, then the
    /// story used on fewest questions (so a rarely used one is offered before the one you always reach for), then newest.
    public func suggestions(forThemes themes: [String], questionID: String) throws -> [Story] {
        let wanted = Set(themes)
        let uses = try store.uses()
        let attached = Set(uses.filter { $0.questionID == questionID }.map(\.storyID))
        let useCount = Dictionary(grouping: uses, by: \.storyID).mapValues(\.count)
        return try stories().compactMap { story -> (Story, Int)? in
            guard !attached.contains(story.id) else { return nil }
            let shared = wanted.intersection(story.themes).count
            return shared > 0 ? (story, shared) : nil
        }
        .sorted { a, b in
            if a.1 != b.1 { return a.1 > b.1 }
            let (ua, ub) = (useCount[a.0.id] ?? 0, useCount[b.0.id] ?? 0)
            if ua != ub { return ua < ub }
            return (a.0.updatedAt, a.0.id) > (b.0.updatedAt, b.0.id)
        }
        .map(\.0)
    }
}

extension Array where Element: Hashable {
    fileprivate func uniqued() -> [Element] {
        var seen = Set<Element>()
        return filter { seen.insert($0).inserted }
    }
}
