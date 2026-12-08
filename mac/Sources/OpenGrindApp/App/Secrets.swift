import OpenGrindSession

/// The one place the app makes what holds its secrets: the API keys and the signed-in account. A launch that
/// `LaunchOptions.usesKeychain` refuses gets memory instead, and nothing else in the app may make a Keychain store
/// (`KeychainUseTests` checks it).
enum Secrets {
    static func keys(for options: LaunchOptions) -> APIKeyStore {
        options.usesKeychain
            ? APIKeyStore(backend: KeychainSecretBackend())
            : APIKeyStore(backend: InMemorySecretBackend(), environment: [:])
    }

    static func account(for options: LaunchOptions) -> any AccountStoring {
        options.usesKeychain ? AccountKeychain() : InMemoryAccountStore()
    }
}
