import CryptoKit
import Foundation

/// What the app is built to trust and where it looks: a copy of `formats/server.json`, without the parts only the sign-in needs.
public struct ServerConfig: Sendable, Equatable {
    public var host: String
    public var fallback: String?
    /// Public Ed25519 keys by id, in base64. The app trusts all of them, so one can be retired by an update.
    public var pointerKeys: [String: String]
    /// The key that can lower a seq floor. Never used to publish.
    public var rescueKey: String?

    public init(host: String, fallback: String?, pointerKeys: [String: String], rescueKey: String?) {
        self.host = host; self.fallback = fallback; self.pointerKeys = pointerKeys; self.rescueKey = rescueKey
    }

    private struct File: Decodable {
        var host: String
        var fallback: String?
        var pointerKeys: [String: String]
        var rescueKey: String?
    }

    public static func decode(_ data: Data) -> ServerConfig? {
        guard let file = try? JSONDecoder().decode(File.self, from: data), !file.host.isEmpty else { return nil }
        return ServerConfig(host: file.host, fallback: file.fallback, pointerKeys: file.pointerKeys, rescueKey: file.rescueKey)
    }

    public func pointerURL(schema: Int, fallback useFallback: Bool = false) -> URL? {
        if useFallback { return fallback.flatMap { URL(string: "\($0)/v\(schema)/latest.json") } }
        return URL(string: "https://\(host)/v\(schema)/latest.json")
    }
}

/// `payload.shards.<name>`.
public struct ShardEntry: Decodable, Sendable, Equatable {
    public var h: String
    public var bytes: Int
    /// On `evidence-delta`: the hash of the full evidence shard it applies to.
    public var base: String?
}

/// The signed pointer's payload (`formats/latest.schema.json`). Fields and shard names this build doesn't know are ignored.
public struct PointerPayload: Decodable, Sendable, Equatable {
    public struct App: Decodable, Sendable, Equatable {
        public var min: String
        public var latest: String
        public var update: String?
        public var notes: String?
    }

    public var schema: Int
    public var seq: Int
    public var data: String
    public var expires: String
    public var commit: String?
    public var apps: [String: App]
    public var apiBase: String
    /// Where the paid plan's server answers. Left out until it exists.
    public var planBase: String?
    public var shardBase: String
    public var shards: [String: ShardEntry]

    public var mac: App? { apps["mac"] }

    /// `planBase` as an address the app may use: https only. Anything else, or nothing, is no plan; it never makes the pointer
    /// unusable, since the catalog doesn't depend on it.
    public var planURL: URL? {
        guard let planBase, planBase.hasPrefix("https://"), let url = URL(string: planBase), url.host() != nil else { return nil }
        return url
    }

    public var expiresAt: Date? { UserTime.date(expires) }
}

/// A pointer whose signature has been checked.
public struct VerifiedPointer: Sendable, Equatable {
    public var payload: PointerPayload
    /// The envelope as served (`{payload, key, sig}`), kept to read again without the network.
    public var envelope: Data
    public var key: String
    public var isRescue: Bool
}

public enum PointerError: Error, LocalizedError, Sendable, Equatable {
    case malformed
    case unknownKey(String)
    case badSignature
    case wrongSchema(Int)

    public var errorDescription: String? {
        switch self {
        case .malformed: "The update pointer couldn't be read."
        case .unknownKey: "The update pointer was signed with a key this app doesn't trust."
        case .badSignature: "The update pointer's signature is wrong."
        case .wrongSchema(let n): "The update pointer is for another data format (\(n))."
        }
    }
}

/// Checks `{payload, key, sig}`: the signature is Ed25519 over `opengrind-latest-v1\n` and the payload string exactly as served.
public struct PointerVerifier: Sendable {
    public var config: ServerConfig
    public var schema: Int

    public init(config: ServerConfig, schema: Int) {
        self.config = config
        self.schema = schema
    }

    private struct Envelope: Decodable {
        var payload: String
        var key: String
        var sig: String
    }

    public func verify(_ data: Data) throws -> VerifiedPointer {
        guard let envelope = try? JSONDecoder().decode(Envelope.self, from: data) else { throw PointerError.malformed }
        guard let trusted = config.pointerKeys[envelope.key], let raw = Data(base64Encoded: trusted),
              let key = try? Curve25519.Signing.PublicKey(rawRepresentation: raw)
        else { throw PointerError.unknownKey(envelope.key) }
        guard let signature = Data(base64Encoded: envelope.sig),
              key.isValidSignature(signature, for: Data("opengrind-latest-v1\n".utf8) + Data(envelope.payload.utf8))
        else { throw PointerError.badSignature }
        guard let payload = try? JSONDecoder().decode(PointerPayload.self, from: Data(envelope.payload.utf8)) else { throw PointerError.malformed }
        guard payload.schema == schema else { throw PointerError.wrongSchema(payload.schema) }
        // A hash goes into a file name and a URL: 32 lowercase hex characters, or the pointer is refused. So is a base that isn't https.
        func isHash(_ h: String) -> Bool { h.utf8.count == 32 && h.utf8.allSatisfy { ($0 >= 48 && $0 <= 57) || ($0 >= 97 && $0 <= 102) } }
        guard payload.shards.values.allSatisfy({ isHash($0.h) && ($0.base.map(isHash) ?? true) }),
              payload.shardBase.hasPrefix("https://"), payload.apiBase.hasPrefix("https://") else { throw PointerError.malformed }
        return VerifiedPointer(payload: payload, envelope: data, key: envelope.key, isRescue: envelope.key == config.rescueKey)
    }
}

/// The file hash: the first 32 hex characters of the SHA-256 of the bytes as served.
public func fileHash(_ data: Data) -> String {
    SHA256.hash(data: data).prefix(16).map { String(format: "%02x", $0) }.joined()
}
