import Foundation
import Synchronization
import Testing
@testable import OpenGrindSession

/// Reading a stored key is what shows the Keychain's password prompt (on every launch of a
/// rebuilt, ad-hoc-signed app). Presence checks and the settings screen must never read one.
@Suite("Keys without prompts")
struct KeyPromptTests {
    /// A Keychain stand-in that counts secret reads, and answers presence from attributes
    /// (the masked comment) the way the real one does.
    final class CountingBackend: SecretBackend {
        let secrets = Mutex<[String: String]>([:])
        let reads = Mutex(0)

        func read(service: String, account: String) throws -> String? {
            reads.withLock { $0 += 1 }
            return secrets.withLock { $0[account] }
        }
        func write(_ secret: String, service: String, account: String) throws { secrets.withLock { $0[account] = secret } }
        func delete(service: String, account: String) throws { _ = secrets.withLock { $0.removeValue(forKey: account) } }
        func presence(service: String, account: String) throws -> SecretPresence? {
            secrets.withLock { $0[account] }.map { SecretPresence(masked: APIKeyStore.masked($0)) }
        }
        func alreadyRead(service: String, account: String) -> String? { nil }
    }

    @Test func presenceAndTheSettingsSummaryNeverReadTheSecret() throws {
        let backend = CountingBackend()
        let keys = APIKeyStore(backend: backend, environment: [:])
        try keys.setKey("sk-ant-test-0123456789abcdef", for: .anthropic)
        #expect(keys.hasKey(for: .anthropic))
        #expect(!keys.hasKey(for: .gemini))
        let summary = try #require(try keys.summary(for: .anthropic))
        #expect(summary.masked == "sk-ant-…cdef" && summary.source == .keychain)
        #expect(keys.keyIfAlreadyRead(for: .anthropic) == nil, "nothing read yet, so nothing to give")
        #expect(backend.reads.withLock { $0 } == 0)
        #expect(try keys.key(for: .anthropic) == "sk-ant-test-0123456789abcdef")
        #expect(backend.reads.withLock { $0 } == 1)
    }

    @Test func theEnvironmentNeedsNoKeychainAtAll() throws {
        let backend = CountingBackend()
        let keys = APIKeyStore(backend: backend, environment: ["ANTHROPIC_API_KEY": "sk-ant-env-0123456789abcdef"])
        #expect(keys.hasKey(for: .anthropic))
        #expect(try keys.summary(for: .anthropic)?.source == .environment)
        #expect(keys.keyIfAlreadyRead(for: .anthropic) == "sk-ant-env-0123456789abcdef")
        #expect(backend.reads.withLock { $0 } == 0)
    }

    @Test func aKeySavedBeforeMasksShowsNoMask() throws {
        struct Legacy: SecretBackend {
            func read(service: String, account: String) throws -> String? { "sk-ant-old-0123456789abcdef" }
            func write(_ secret: String, service: String, account: String) throws {}
            func delete(service: String, account: String) throws {}
            func presence(service: String, account: String) throws -> SecretPresence? { SecretPresence(masked: nil) }
            func alreadyRead(service: String, account: String) -> String? { nil }
        }
        let keys = APIKeyStore(backend: Legacy(), environment: [:])
        #expect(keys.hasKey(for: .anthropic))
        #expect(try keys.summary(for: .anthropic)?.masked == nil)
    }
}
