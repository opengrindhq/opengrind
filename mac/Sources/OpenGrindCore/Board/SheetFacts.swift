import Foundation

/// One question's facts, as `formats/board.schema.json` facts gives them, for the session sheet. jobs/build works
/// them out once per question; the sheet reads them and nothing else about the question. Kept as the JSON came, so a field the
/// sheet does not read travels unchanged.
public struct SheetFacts: Codable, Sendable, Hashable {
    public var json: JSONValue

    public init(json: JSONValue) {
        self.json = json
    }

    public init(from decoder: any Decoder) throws {
        json = try JSONValue(from: decoder)
    }

    public func encode(to encoder: any Encoder) throws {
        try json.encode(to: encoder)
    }

    /// What the question has (facts.has): the second input of the rights, with the room.
    public var has: BoardHas {
        let has = json["has"]
        return BoardHas(
            tests: has?["tests"]?.boolValue ?? false, estimates: has?["estimates"]?.boolValue ?? false,
            figures: has?["figures"]?.boolValue ?? false, stages: has?["stages"]?.boolValue ?? false)
    }
}
