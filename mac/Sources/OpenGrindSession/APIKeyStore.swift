import Foundation
import Security
import Synchronization

/// The API keys OpenGrind knows about. Each is one Keychain generic password under
/// `APIKeyStore.service`, with the raw value as its account name.
public enum APIKeyAccount: String, CaseIterable, Sendable, Hashable, Codable {
    /// Claude, for any role set to Anthropic.
    case anthropic
    /// The Gemini API, a key from Google AI Studio.
    case gemini
    /// The OpenAI API.
    case openai
    case openrouter
    case groq
    /// An optional bearer key for the custom OpenAI-compatible server.
    case custom

    /// The environment variable that overrides the stored key (development and the CLI).
    public var environmentVariable: String {
        switch self {
        case .anthropic: "ANTHROPIC_API_KEY"
        case .gemini: "GEMINI_API_KEY"
        case .openai: "OPENAI_API_KEY"
        case .openrouter: "OPENROUTER_API_KEY"
        case .groq: "GROQ_API_KEY"
        case .custom: "OPENGRIND_CUSTOM_API_KEY"
        }
    }

    public var displayName: String {
        switch self {
        case .anthropic: "Claude API key"
        case .gemini: "Gemini API key"
        case .openai: "OpenAI API key"
        case .openrouter: "OpenRouter API key"
        case .groq: "Groq API key"
        case .custom: "Custom server key"
        }
    }

    /// The model provider this key is for.
    public var provider: ModelProvider {
        switch self {
        case .anthropic: .anthropic
        case .gemini: .gemini
        case .openai: .openai
        case .openrouter: .openrouter
        case .groq: .groq
        case .custom: .custom
        }
    }
}

/// Where a key came from, so the settings screen can say "set by ANTHROPIC_API_KEY".
public enum APIKeySource: String, Sendable, Hashable {
    case environment
    case keychain
}

/// Stores secrets. `KeychainSecretBackend` is the real one; tests and previews use
/// `InMemorySecretBackend` so they never touch the user's Keychain.
public protocol SecretBackend: Sendable {
    /// The secret, or nil if there is none.
    func read(service: String, account: String) throws -> String?
    /// Creates or replaces the secret.
    func write(_ secret: String, service: String, account: String) throws
    /// Removes the secret; removing a missing one is not an error.
    func delete(service: String, account: String) throws
    /// Whether a secret is stored and its masked form, without reading the secret itself:
    /// reading it is what shows the Keychain's password prompt, a presence check doesn't.
    /// The mask is nil for an item saved before masks were kept beside it.
    func presence(service: String, account: String) throws -> SecretPresence?
    /// The secret only if this process has already read it; never asks the Keychain.
    func alreadyRead(service: String, account: String) -> String?
}

/// A stored secret seen without its value.
public struct SecretPresence: Sendable, Hashable {
    public var masked: String?
    public init(masked: String?) { self.masked = masked }
}

extension SecretBackend {
    /// Backends with nothing to protect read the secret to answer.
    public func presence(service: String, account: String) throws -> SecretPresence? {
        try read(service: service, account: account).map { SecretPresence(masked: APIKeyStore.masked($0)) }
    }

    public func alreadyRead(service: String, account: String) -> String? {
        try? read(service: service, account: account)
    }
}

public enum APIKeyStoreError: Error, Sendable, Hashable, LocalizedError {
    /// A Keychain call failed. The message comes from `SecCopyErrorMessageString` and never
    /// contains the key.
    case keychain(operation: String, status: Int32, message: String)

    public var errorDescription: String? {
        switch self {
        case .keychain(let operation, let status, let message):
            "The Keychain couldn't \(operation) the key (\(message), \(status))."
        }
    }
}

/// API keys: the macOS Keychain, with environment variables taking precedence.
///
/// The environment override exists for development and for the `opengrind` CLI: a terminal
/// process reading a Keychain item created by the app makes macOS ask for permission (the
/// item's access list names the app), and `ANTHROPIC_API_KEY=… opengrind …` avoids that.
///
/// Keys are never logged, printed, or put into error messages; `masked(_:)` is the only form
/// meant for display.
public struct APIKeyStore: Sendable {
    /// The Keychain service name for every OpenGrind key.
    public static let service = "com.dev.opengrind"

    private let backend: any SecretBackend
    private let environment: [String: String]

    /// - Parameters:
    ///   - backend: the Keychain by default; inject `InMemorySecretBackend` in tests.
    ///   - environment: checked first; pass `[:]` to ignore the process environment.
    public init(backend: any SecretBackend = KeychainSecretBackend(), environment: [String: String] = ProcessInfo.processInfo.environment) {
        self.backend = backend
        self.environment = environment
    }

    /// The variable that keeps a command-line run off the Keychain: `OPENGRIND_NO_KEYCHAIN=1`.
    public static let noKeychainVariable = "OPENGRIND_NO_KEYCHAIN"

    /// The store a command-line run uses: the environment first, as always, and the Keychain behind it, unless
    /// `OPENGRIND_NO_KEYCHAIN=1` is set. Then nothing else is read, so an unattended run can never stop on a Keychain prompt.
    public static func forCommandLine(environment: [String: String] = ProcessInfo.processInfo.environment) -> APIKeyStore {
        environment[noKeychainVariable] == "1"
            ? APIKeyStore(backend: InMemorySecretBackend(), environment: environment)
            : APIKeyStore(environment: environment)
    }

    /// Whether this store reads and writes the macOS Keychain.
    public var usesKeychain: Bool { backend is KeychainSecretBackend }

    /// The key to use: the environment variable if set and non-blank, else the stored key.
    public func key(for account: APIKeyAccount) throws -> String? {
        try resolve(account)?.key
    }

    /// Like `key(for:)`, but says where the key came from.
    public func source(for account: APIKeyAccount) throws -> APIKeySource? {
        try resolve(account)?.source
    }

    /// True if a key is available from either source, without reading a stored one (no
    /// Keychain prompt). A Keychain failure counts as no key.
    public func hasKey(for account: APIKeyAccount) -> Bool {
        do {
            return try summary(for: account) != nil
        } catch {
            return false
        }
    }

    /// The key if it's set in the environment or this launch has already read it, else nil:
    /// for things that only matter once the key is in use (a cached model check), so showing
    /// them never prompts.
    public func keyIfAlreadyRead(for account: APIKeyAccount) -> String? {
        if let value = environment[account.environmentVariable].flatMap(Self.nonBlank) { return value }
        return backend.alreadyRead(service: Self.service, account: account.rawValue).flatMap(Self.nonBlank)
    }

    /// Where the key comes from and its masked form, without reading a stored key, so the
    /// settings screen shows what's saved with no Keychain prompt. `masked` is nil for a key
    /// saved before masks were kept beside it.
    public func summary(for account: APIKeyAccount) throws -> (masked: String?, source: APIKeySource)? {
        if let value = environment[account.environmentVariable].flatMap(Self.nonBlank) {
            return (Self.masked(value), .environment)
        }
        return try backend.presence(service: Self.service, account: account.rawValue).map { ($0.masked, .keychain) }
    }

    /// Stores `key` in the backend (trimmed; blank deletes). An environment variable still
    /// takes precedence while it is set.
    public func setKey(_ key: String, for account: APIKeyAccount) throws {
        let trimmed = key.trimmingCharacters(in: .whitespacesAndNewlines)
        if trimmed.isEmpty {
            try backend.delete(service: Self.service, account: account.rawValue)
        } else {
            try backend.write(trimmed, service: Self.service, account: account.rawValue)
        }
    }

    /// Removes the stored key. Doesn't affect the environment.
    public func deleteKey(for account: APIKeyAccount) throws {
        try backend.delete(service: Self.service, account: account.rawValue)
    }

    /// The stored key only, ignoring the environment (for the settings field).
    public func storedKey(for account: APIKeyAccount) throws -> String? {
        try backend.read(service: Self.service, account: account.rawValue).flatMap(Self.nonBlank)
    }

    /// A form safe to show: the first 7 and last 4 characters, e.g. `sk-ant-…9f2a`. Short
    /// strings are fully masked.
    public static func masked(_ key: String) -> String {
        let key = key.trimmingCharacters(in: .whitespacesAndNewlines)
        guard key.count >= 16 else { return String(repeating: "•", count: min(key.count, 8)) }
        return "\(key.prefix(7))…\(key.suffix(4))"
    }

    private func resolve(_ account: APIKeyAccount) throws -> (key: String, source: APIKeySource)? {
        if let value = environment[account.environmentVariable].flatMap(Self.nonBlank) {
            return (value, .environment)
        }
        if let stored = try storedKey(for: account) {
            return (stored, .keychain)
        }
        return nil
    }

    private static func nonBlank(_ value: String) -> String? {
        let trimmed = value.trimmingCharacters(in: .whitespacesAndNewlines)
        return trimmed.isEmpty ? nil : trimmed
    }
}

// MARK: - Backends

/// Generic passwords in the user's login Keychain.
///
/// Uses the file-based login keychain rather than the data-protection keychain
/// (`kSecUseDataProtectionKeychain`): the latter needs a `keychain-access-groups` entitlement,
/// which the ad-hoc-signed app and the unsigned CLI don't have (it fails with
/// `errSecMissingEntitlement`). The cost is that the item's access list trusts the binary
/// that created it, so a rebuilt app with a different signature, or the CLI, may get a
/// "wants to use your confidential information" prompt.
///
/// So the prompt comes at most once per key per launch: a secret read is kept in memory until
/// the app quits (`cache`, shared by every instance in the process), and presence checks ask
/// only for the item's attributes, which needs no access to the secret. The masked key is
/// kept in the item's comment for the settings screen. A key changed by another process (the
/// CLI) while the app runs isn't seen until the app restarts.
public struct KeychainSecretBackend: SecretBackend {
    public init() {}

    /// Secrets read or written in this process: a value, or nil for "known missing".
    private static let cache = Mutex<[String: String?]>([:])

    private static func cacheKey(_ service: String, _ account: String) -> String { "\(service)/\(account)" }

    /// Forgets what this process has read (tests).
    public static func clearCache() { cache.withLock { $0 = [:] } }

    public func read(service: String, account: String) throws -> String? {
        let key = Self.cacheKey(service, account)
        if let cached = Self.cache.withLock({ $0[key] }) { return cached }
        let value = try readFromKeychain(service: service, account: account)
        Self.cache.withLock { $0[key] = .some(value) }
        return value
    }

    public func alreadyRead(service: String, account: String) -> String? {
        Self.cache.withLock { $0[Self.cacheKey(service, account)] } ?? nil
    }

    public func presence(service: String, account: String) throws -> SecretPresence? {
        if let cached = Self.cache.withLock({ $0[Self.cacheKey(service, account)] }) {
            return cached.map { SecretPresence(masked: APIKeyStore.masked($0)) }
        }
        var query = baseQuery(service: service, account: account)
        query[kSecMatchLimit as String] = kSecMatchLimitOne
        query[kSecReturnAttributes as String] = true
        var item: CFTypeRef?
        let status = SecItemCopyMatching(query as CFDictionary, &item)
        switch status {
        case errSecSuccess:
            let attributes = item as? [String: Any]
            return SecretPresence(masked: attributes?[kSecAttrComment as String] as? String)
        case errSecItemNotFound:
            return nil
        default:
            throw Self.failure("check", status)
        }
    }

    private func readFromKeychain(service: String, account: String) throws -> String? {
        var query = baseQuery(service: service, account: account)
        query[kSecMatchLimit as String] = kSecMatchLimitOne
        query[kSecReturnData as String] = true
        var item: CFTypeRef?
        let status = SecItemCopyMatching(query as CFDictionary, &item)
        switch status {
        case errSecSuccess:
            guard let data = item as? Data else { return nil }
            return String(data: data, encoding: .utf8)
        case errSecItemNotFound:
            return nil
        default:
            throw Self.failure("read", status)
        }
    }

    public func write(_ secret: String, service: String, account: String) throws {
        let data = Data(secret.utf8)
        let masked = APIKeyStore.masked(secret)
        let query = baseQuery(service: service, account: account)
        let update = SecItemUpdate(query as CFDictionary, [
            kSecValueData as String: data, kSecAttrComment as String: masked,
        ] as CFDictionary)
        switch update {
        case errSecSuccess:
            break
        case errSecItemNotFound:
            var item = query
            item[kSecValueData as String] = data
            item[kSecAttrLabel as String] = "OpenGrind (\(account))"
            item[kSecAttrDescription as String] = "API key"
            item[kSecAttrComment as String] = masked
            let status = SecItemAdd(item as CFDictionary, nil)
            guard status == errSecSuccess else { throw Self.failure("save", status) }
        default:
            throw Self.failure("update", update)
        }
        Self.cache.withLock { $0[Self.cacheKey(service, account)] = .some(secret) }
    }

    public func delete(service: String, account: String) throws {
        let status = SecItemDelete(baseQuery(service: service, account: account) as CFDictionary)
        guard status == errSecSuccess || status == errSecItemNotFound else { throw Self.failure("delete", status) }
        Self.cache.withLock { $0[Self.cacheKey(service, account)] = .some(nil) }
    }

    private func baseQuery(service: String, account: String) -> [String: Any] {
        [
            kSecClass as String: kSecClassGenericPassword,
            kSecAttrService as String: service,
            kSecAttrAccount as String: account,
        ]
    }

    private static func failure(_ operation: String, _ status: OSStatus) -> APIKeyStoreError {
        let message = (SecCopyErrorMessageString(status, nil) as String?) ?? "unknown error"
        return .keychain(operation: operation, status: status, message: message)
    }
}

/// Secrets in memory, for tests, previews and dry runs.
public final class InMemorySecretBackend: SecretBackend {
    private let secrets = Mutex<[String: String]>([:])

    public init(_ initial: [APIKeyAccount: String] = [:]) {
        secrets.withLock { store in
            for (account, value) in initial { store["\(APIKeyStore.service)/\(account.rawValue)"] = value }
        }
    }

    public func read(service: String, account: String) throws -> String? {
        secrets.withLock { $0["\(service)/\(account)"] }
    }

    public func write(_ secret: String, service: String, account: String) throws {
        secrets.withLock { $0["\(service)/\(account)"] = secret }
    }

    public func delete(service: String, account: String) throws {
        _ = secrets.withLock { $0.removeValue(forKey: "\(service)/\(account)") }
    }
}
