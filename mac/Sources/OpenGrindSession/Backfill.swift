import Foundation
import OpenGrindCore

/// A type saved to disk that a later build may extend: reading it fills the keys an older
/// file lacks from `backfill`, at any depth, so a field added later never strands old files.
///
/// Synthesized decoding throws `keyNotFound` for a non-optional field a file doesn't have, and
/// the readers skip what doesn't decode. Two fields added to the provider settings without this
/// made every earlier session vanish from History, because `config.json` embeds the settings.
/// So a non-optional field added to one of these types needs a value in `backfill` (automatic
/// where `backfill` is the encoded default value), or it must be optional.
protocol Backfilled: Codable {
    /// JSON for the keys an older file may lack, with the values to read in their place.
    /// Objects are filled recursively; list items are not, so a field added to a list item's
    /// type must be optional.
    static var backfill: JSONValue { get }
    /// Rewrites JSON in an older format before the backfill (`SettingsMigration`). The file as
    /// it is by default.
    static func upgrade(_ json: JSONValue) -> JSONValue
}

extension Backfilled {
    static func upgrade(_ json: JSONValue) -> JSONValue { json }
}

enum Backfill {
    /// `stored` with every key it lacks filled in from `defaults`, recursively through objects.
    /// A key present in `stored` keeps its value, an explicit `null` included.
    static func overlay(_ stored: JSONValue, on defaults: JSONValue) -> JSONValue {
        guard case .object(let storedObject) = stored, case .object(var result) = defaults else { return stored }
        for (key, value) in storedObject {
            result[key] = result[key].map { overlay(value, on: $0) } ?? value
        }
        return .object(result)
    }

    /// Decodes `T` from a file's JSON after filling in what it lacks from `T.backfill`. Keys
    /// the type doesn't know are ignored; a value of the wrong type is still an error.
    static func decode<T: Backfilled>(_ type: T.Type, from json: JSONValue, decoder: JSONDecoder = JSONDecoder()) throws -> T {
        try decoder.decode(T.self, from: JSONEncoder().encode(overlay(T.upgrade(json), on: T.backfill)))
    }

    static func decode<T: Backfilled>(_ type: T.Type, from data: Data, decoder: JSONDecoder = JSONDecoder()) throws -> T {
        try decode(T.self, from: JSONDecoder().decode(JSONValue.self, from: data), decoder: decoder)
    }

    /// The JSON `value` encodes to, for a backfill made of a type's default value. These are
    /// plain values with nothing that can fail to encode (no dates, no non-finite numbers).
    static func json<T: Encodable>(_ value: T) -> JSONValue {
        do {
            return try JSONDecoder().decode(JSONValue.self, from: JSONEncoder().encode(value))
        } catch {
            preconditionFailure("A backfill default didn't encode: \(error)")
        }
    }
}

// MARK: - The saved types

extension OpenGrindSettings: Backfilled {
    /// Every setting has a default, so a key added in any release is covered by the encoded
    /// defaults with no further work.
    static let backfill = Backfill.json(OpenGrindSettings())

    static func upgrade(_ json: JSONValue) -> JSONValue { SettingsMigration.upgrade(json) }
}

extension SessionRecord: Backfilled {
    /// The settings in force, which gain keys with almost every release, and the fields that
    /// have a natural default. The rest (the problem, the session id, the date) are what the
    /// record is; a file without them is damaged, not old.
    static let backfill: JSONValue = [
        "format": .int(Int64(SessionRecord.currentFormat)),
        "kind": "interview",
        "isRandom": false,
        "settings": OpenGrindSettings.backfill,
    ]

    /// The settings it was recorded with may be in an older format.
    static func upgrade(_ json: JSONValue) -> JSONValue {
        guard case .object(var record) = json, let settings = record["settings"] else { return json }
        record["settings"] = SettingsMigration.upgrade(settings)
        return .object(record)
    }
}

extension SessionOutcome: Backfilled {
    /// The summaries' empty values: a key added to either is filled from them.
    static let backfill: JSONValue = [
        "cost": Backfill.json(CostSummary.empty),
        "latency": Backfill.json(LatencySummary.empty),
    ]
}
