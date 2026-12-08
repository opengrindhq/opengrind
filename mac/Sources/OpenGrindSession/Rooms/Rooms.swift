import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier

/// A story question as published: the prompt, follow-ups and rubric.
public struct StoryQuestion: Codable, Sendable, Hashable, Identifiable {
    public struct FollowUp: Codable, Sendable, Hashable {
        public var ask: String; public var listenFor: String
        public init(ask: String, listenFor: String) { self.ask = ask; self.listenFor = listenFor }
    }
    public struct RubricRow: Codable, Sendable, Hashable {
        public var skill: String; public var strong: String; public var weak: String
        public init(skill: String, strong: String, weak: String) { self.skill = skill; self.strong = strong; self.weak = weak }
    }

    public var id: String
    public var title: String
    public var statement: String
    public var themes: [String]
    public var followUps: [FollowUp]
    public var rubric: [RubricRow]
    public var difficulty: Difficulty

    public init(id: String, title: String, statement: String, themes: [String], followUps: [FollowUp], rubric: [RubricRow], difficulty: Difficulty) {
        self.id = id; self.title = title; self.statement = statement; self.themes = themes; self.followUps = followUps
        self.rubric = rubric; self.difficulty = difficulty
    }
}

/// A card as published. The card's panel shows the answer only after Reveal.
public struct Card: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    /// The question.
    public var statement: String
    public var answer: String
    public var points: [String]
    public var theme: String
    public var difficulty: Difficulty

    public init(id: String, title: String, statement: String, answer: String, points: [String], theme: String, difficulty: Difficulty) {
        self.id = id; self.title = title; self.statement = statement; self.answer = answer
        self.points = points; self.theme = theme; self.difficulty = difficulty
    }
}

extension ProblemDossier {
    /// A card as help's engine takes it: its question, with the model answer and key points for the mentors.
    public static func card(_ card: Card, topics: [String] = []) -> ProblemDossier {
        .talk(id: card.id, title: card.title, difficulty: card.difficulty, topics: topics, statement: card.statement,
              notes: .card(answer: card.answer, points: card.points))
    }

    /// A story question as help's engine takes it: its prompt, with the follow-ups and what a strong answer shows.
    public static func story(_ question: StoryQuestion, topics: [String] = []) -> ProblemDossier {
        .talk(id: question.id, title: question.title, difficulty: question.difficulty, topics: topics, statement: question.statement,
              notes: .story(followUps: question.followUps.map { .init(ask: $0.ask, listenFor: $0.listenFor) },
                            rubric: question.rubric.map { .init(skill: $0.skill, strong: $0.strong, weak: $0.weak) }))
    }
}

/// Reads the rooms' question files from the catalog directories, for tests.
public struct RoomsCatalog: Sendable {
    public let library: ProblemLibrary

    public init(library: ProblemLibrary) { self.library = library }

    private func page(id: String) throws -> Data {
        guard id.range(of: "^[a-z0-9]+(-[a-z0-9]+)*$", options: .regularExpression) != nil, let file = library.catalogFile(id: id) else { throw ProblemLibraryError.notFound(id: id) }
        return try Data(contentsOf: file)
    }

    public func story(id: String) throws -> StoryQuestion { try JSONDecoder().decode(StoryQuestion.self, from: page(id: id)) }
    public func card(id: String) throws -> Card { try JSONDecoder().decode(Card.self, from: page(id: id)) }
}

/// Where the rooms read their questions: the catalog database in the app, a folder of files in tests.
public protocol RoomsSource: Sendable {
    func story(id: String) throws -> StoryQuestion
    func card(id: String) throws -> Card
}

extension RoomsCatalog: RoomsSource {}

extension CatalogRepository: RoomsSource {
    public func story(id: String) throws -> StoryQuestion {
        guard let page = page(id: id) else { throw ProblemLibraryError.notFound(id: id) }
        return try JSONDecoder().decode(StoryQuestion.self, from: page)
    }

    public func card(id: String) throws -> Card {
        guard let page = page(id: id) else { throw ProblemLibraryError.notFound(id: id) }
        return try JSONDecoder().decode(Card.self, from: page)
    }
}
