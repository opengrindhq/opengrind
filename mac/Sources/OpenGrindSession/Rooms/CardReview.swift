import Foundation

/// Review in Explore's Fundamentals: the cards you have marked, in the order they come back. Didn't know first, then Partly, then the
/// ones you knew. Each group starts with the card marked longest ago.
public enum CardReview {
    public struct Shelf: Equatable, Sendable {
        public var mark: CardMark
        public var ids: [String]
    }

    /// `ids` are the cards the catalog has: a mark left from a card that was removed doesn't come back. A group with nothing in it isn't there.
    public static func shelves(marks: [String: CardMarkRecord], among ids: Set<String>) -> [Shelf] {
        [CardMark.not, .partly, .knew].compactMap { mark in
            let found = marks.values
                .filter { $0.mark == mark && ids.contains($0.questionID) }
                .sorted { ($0.at, $0.questionID) < ($1.at, $1.questionID) }
                .map(\.questionID)
            return found.isEmpty ? nil : Shelf(mark: mark, ids: found)
        }
    }
}
