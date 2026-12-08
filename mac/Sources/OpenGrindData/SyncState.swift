import Foundation

/// What sync remembers between launches, in a file of its own: `catalog.db` is disposable and rebuilt at will, and none of this may
/// go with it. The highest seq ever accepted is the floor that stops an old signed pointer being replayed.
public struct SyncState: Codable, Sendable, Equatable {
    /// The highest seq accepted.
    public var floor: Int = 0
    public var etag: String?
    /// The last accepted pointer, as served, so the app knows its `apiBase` and shard names with no network.
    public var pointer: Data?
    /// Applies that failed one after another; three rebuild `catalog.db`.
    public var failedApplies: Int = 0
    public var checkedAt: Date?
    public var updatedAt: Date?

    public init() {}

    public static func load(_ file: URL) -> SyncState {
        guard let data = try? Data(contentsOf: file), let state = try? JSONDecoder.iso.decode(SyncState.self, from: data) else { return SyncState() }
        return state
    }

    public func save(_ file: URL) {
        try? FileManager.default.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
        if let data = try? JSONEncoder.iso.encode(self) { try? data.write(to: file, options: .atomic) }
    }
}

extension JSONEncoder {
    static var iso: JSONEncoder {
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        return encoder
    }
}

extension JSONDecoder {
    static var iso: JSONDecoder {
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        return decoder
    }
}
