import Foundation

/// Shards and test files are xz. macOS decodes xz through its Compression framework, so no library is added.
public enum Xz {
    public enum XzError: Error, LocalizedError, Sendable {
        case notXz
        case undecodable(String)
        public var errorDescription: String? {
            switch self {
            case .notXz: "A downloaded file isn't compressed the way it should be."
            case .undecodable(let why): "A downloaded file couldn't be unpacked: \(why)"
            }
        }
    }

    static let magic: [UInt8] = [0xFD, 0x37, 0x7A, 0x58, 0x5A, 0x00]

    public static func decompress(_ data: Data) throws -> Data {
        guard data.count > 12, Array(data.prefix(6)) == magic else { throw XzError.notXz }
        do {
            return try (data as NSData).decompressed(using: .lzma) as Data
        } catch {
            throw XzError.undecodable(error.localizedDescription)
        }
    }

    /// Used by tests to make shards, and by nothing else: the Publisher compresses the real ones.
    public static func compress(_ data: Data) throws -> Data {
        try (data as NSData).compressed(using: .lzma) as Data
    }
}
