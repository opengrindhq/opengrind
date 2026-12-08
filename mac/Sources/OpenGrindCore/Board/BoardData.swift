import Foundation

/// The optional `board` key of a question's page (`formats/board.schema.json` boardData): the facts the
/// session sheet is rendered from, the question's figures converted to format 1, the values the estimate evaluator worked out and
/// the stored runs a lesson walks. Swift never reads a figure or a trace; it passes these to the page as JSON. They never ride on
/// `ProblemDossier`.
public struct BoardData: Codable, Sendable, Hashable {
    public var facts: JSONValue
    public var figures: [JSONValue]
    /// `{"estimates": {id: number or text}, "estimateTexts": {id: text}}`, or empty: numbers for charts, texts for words.
    public var values: JSONValue
    /// The stored runs (`formats/board.schema.json` run), as the page's `board.runs` holds them: recorded when the catalog is
    /// built, passed to the page at `open` in a lesson and left out of an interview's.
    public var runs: [JSONValue]

    public init(facts: JSONValue, figures: [JSONValue] = [], values: JSONValue = .object([:]), runs: [JSONValue] = []) {
        self.facts = facts; self.figures = figures; self.values = values; self.runs = runs
    }

    /// The format of the board data this build reads.
    public static let format = 1

    enum CodingKeys: String, CodingKey {
        case format, facts, figures, values, runs
    }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        let format = try c.decode(Int.self, forKey: .format)
        guard format <= Self.format else {
            throw DecodingError.dataCorruptedError(forKey: .format, in: c, debugDescription: "board data of format \(format) is newer than this app")
        }
        facts = try c.decode(JSONValue.self, forKey: .facts)
        figures = try c.decodeIfPresent([JSONValue].self, forKey: .figures) ?? []
        values = try c.decodeIfPresent(JSONValue.self, forKey: .values) ?? .object([:])
        runs = try c.decodeIfPresent([JSONValue].self, forKey: .runs) ?? []
    }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(Self.format, forKey: .format)
        try c.encode(facts, forKey: .facts)
        if !figures.isEmpty { try c.encode(figures, forKey: .figures) }
        if values != .object([:]) { try c.encode(values, forKey: .values) }
        if !runs.isEmpty { try c.encode(runs, forKey: .runs) }
    }
}
