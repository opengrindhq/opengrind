import Foundation

/// How well you knew a card.
public enum CardMark: String, Codable, Sendable, Hashable, CaseIterable {
    case knew, partly, not

    public var title: String {
        switch self {
        case .knew: "Knew it"
        case .partly: "Partly"
        case .not: "Didn't know"
        }
    }
}

public struct CardMarkRecord: Codable, Sendable, Hashable {
    public var questionID: String
    public var mark: CardMark
    /// How many times you have marked this card.
    public var seen: Int
    public var at: Date

    public init(questionID: String, mark: CardMark, seen: Int = 1, at: Date) {
        self.questionID = questionID; self.mark = mark; self.seen = seen; self.at = at
    }
}

/// Where card marks live. The data layer's `UserStore` keeps them in user.db (until it does, `RoomsMemoryStore` holds them).
public protocol CardMarkStoring: Sendable {
    func allMarks() throws -> [String: CardMarkRecord]
    /// Sets the latest mark for the card and counts one more time seen.
    func setMark(_ mark: CardMark, questionID: String, at: Date) throws
}
