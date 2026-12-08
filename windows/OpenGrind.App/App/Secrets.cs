using OpenGrind.Session;

namespace OpenGrind.App;

/// The one place the app makes what holds its secrets: the API keys and the signed-in account. A launch that `LaunchOptions.UsesKeychain` refuses
/// gets memory instead, and nothing else in the app may make a credential store.
public static class Secrets
{
    public static APIKeyStore Keys(LaunchOptions options) =>
        options.UsesKeychain
            ? new APIKeyStore(new CredentialManagerSecretBackend())
            : new APIKeyStore(new InMemorySecretBackend(), new Dictionary<string, string>());

    public static IAccountStoring Account(LaunchOptions options) =>
        options.UsesKeychain ? new CredentialManagerAccountStore() : new InMemoryAccountStore();
}
