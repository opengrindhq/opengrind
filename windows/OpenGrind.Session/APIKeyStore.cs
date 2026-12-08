// Ported in part: everything but `KeychainSecretBackend`, which is the Mac's Keychain. The Windows twin is a platform file, an `ISecretBackend` over the
// Credential Manager in OpenGrind.App/Platform, and set as `APIKeyStore.DefaultBackend` at launch.
using System.Collections;
using System.Globalization;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// The API keys OpenGrind knows about. Each is one stored credential under `APIKeyStore.Service`, with the raw value as its account name.
[JsonConverter(typeof(RawEnum<APIKeyAccount>))]
public enum APIKeyAccount
{
    /// Claude, for any role set to Anthropic.
    Anthropic,
    /// The Gemini API, a key from Google AI Studio.
    Gemini,
    /// The OpenAI API.
    [JsonStringEnumMemberName("openai")] OpenAI,
    [JsonStringEnumMemberName("openrouter")] OpenRouter,
    Groq,
    /// An optional bearer key for the custom OpenAI-compatible server.
    Custom,
}

public static class APIKeyAccountExtensions
{
    extension(APIKeyAccount account)
    {
        public string RawValue => RawEnum.Of(account);

        /// The environment variable that overrides the stored key (development and the CLI).
        public string EnvironmentVariable => account switch
        {
            APIKeyAccount.Anthropic => "ANTHROPIC_API_KEY",
            APIKeyAccount.Gemini => "GEMINI_API_KEY",
            APIKeyAccount.OpenAI => "OPENAI_API_KEY",
            APIKeyAccount.OpenRouter => "OPENROUTER_API_KEY",
            APIKeyAccount.Groq => "GROQ_API_KEY",
            APIKeyAccount.Custom => "OPENGRIND_CUSTOM_API_KEY",
            _ => throw new ArgumentOutOfRangeException(nameof(account)),
        };

        public string DisplayName => account switch
        {
            APIKeyAccount.Anthropic => "Claude API key",
            APIKeyAccount.Gemini => "Gemini API key",
            APIKeyAccount.OpenAI => "OpenAI API key",
            APIKeyAccount.OpenRouter => "OpenRouter API key",
            APIKeyAccount.Groq => "Groq API key",
            APIKeyAccount.Custom => "Custom server key",
            _ => throw new ArgumentOutOfRangeException(nameof(account)),
        };

        /// The model provider this key is for.
        public ModelProvider Provider => account switch
        {
            APIKeyAccount.Anthropic => ModelProvider.Anthropic,
            APIKeyAccount.Gemini => ModelProvider.Gemini,
            APIKeyAccount.OpenAI => ModelProvider.OpenAI,
            APIKeyAccount.OpenRouter => ModelProvider.OpenRouter,
            APIKeyAccount.Groq => ModelProvider.Groq,
            APIKeyAccount.Custom => ModelProvider.Custom,
            _ => throw new ArgumentOutOfRangeException(nameof(account)),
        };
    }
}

/// Where a key came from, so the settings screen can say "set by ANTHROPIC_API_KEY".
public enum APIKeySource
{
    Environment,
    /// The system's credential store: the Keychain on the Mac, the Credential Manager on Windows.
    Keychain,
}

/// Stores secrets. The credential store's backend (a platform file) is the real one; tests and previews use `InMemorySecretBackend` so they never
/// touch the user's credential store.
public interface ISecretBackend
{
    /// The secret, or null if there is none.
    string? Read(string service, string account);
    /// Creates or replaces the secret.
    void Write(string secret, string service, string account);
    /// Removes the secret; removing a missing one is not an error.
    void Delete(string service, string account);
    /// Whether a secret is stored and its masked form, without reading the secret itself: reading it is what shows the credential store's
    /// password prompt, a presence check doesn't. The mask is null for an item saved before masks were kept beside it.
    /// Backends with nothing to protect read the secret to answer.
    SecretPresence? Presence(string service, string account) =>
        Read(service, account) is { } secret ? new SecretPresence(APIKeyStore.Masked(secret)) : null;
    /// The secret only if this process has already read it; never asks the credential store.
    string? AlreadyRead(string service, string account)
    {
        try { return Read(service, account); } catch { return null; }
    }
}

/// A stored secret seen without its value.
public sealed record SecretPresence(string? Masked);

public abstract class APIKeyStoreError : Exception
{
    private APIKeyStoreError(string message) : base(message) { }

    /// A credential store call failed. The message comes from the system and never contains the key.
    public sealed class Keychain(string operation, int status, string errorMessage)
        : APIKeyStoreError($"The credential store couldn't {operation} the key ({errorMessage}, {status}).")
    {
        public string Operation { get; } = operation;
        public int Status { get; } = status;
        public string ErrorMessage { get; } = errorMessage;
        public override bool Equals(object? obj) => obj is Keychain o && o.Operation == Operation && o.Status == Status && o.ErrorMessage == ErrorMessage;
        public override int GetHashCode() => HashCode.Combine(Operation, Status, ErrorMessage);
    }
}

/// API keys: the system's credential store, with environment variables taking precedence.
///
/// The environment override exists for development and for the `opengrind` CLI: a terminal process reading an item created by the app may be asked
/// for permission, and `ANTHROPIC_API_KEY=… opengrind …` avoids that.
///
/// Keys are never logged, printed, or put into error messages; `Masked` is the only form meant for display.
public sealed class APIKeyStore
{
    /// The service name for every OpenGrind key.
    public const string Service = "com.dev.opengrind";

    /// The backend of a store made with no backend: the credential store, which the app sets once at launch (the Mac's is
    /// `KeychainSecretBackend()` as the default argument).
    public static ISecretBackend? DefaultBackend { get; set; }

    private readonly ISecretBackend backend;
    private readonly IReadOnlyDictionary<string, string> environment;

    /// - backend: the credential store by default (`DefaultBackend`); inject `InMemorySecretBackend` in tests.
    /// - environment: checked first; pass an empty one to ignore the process environment.
    public APIKeyStore(ISecretBackend? backend = null, IReadOnlyDictionary<string, string>? environment = null)
    {
        this.backend = backend ?? DefaultBackend ?? throw new InvalidOperationException("APIKeyStore.DefaultBackend isn't set.");
        this.environment = environment ?? ProcessEnvironment();
    }

    /// The process's environment, as `ProcessInfo.processInfo.environment`: names are compared as Windows does, ignoring case.
    public static IReadOnlyDictionary<string, string> ProcessEnvironment()
    {
        var result = new Dictionary<string, string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        foreach (DictionaryEntry entry in Environment.GetEnvironmentVariables())
        {
            if (entry.Key is string name && entry.Value is string value) result[name] = value;
        }
        return result;
    }

    /// The variable that keeps a command-line run off the credential store: `OPENGRIND_NO_KEYCHAIN=1`.
    public const string NoKeychainVariable = "OPENGRIND_NO_KEYCHAIN";

    /// The store a command-line run uses: the environment first, as always, and the credential store behind it, unless `OPENGRIND_NO_KEYCHAIN=1` is
    /// set. Then nothing else is read, so an unattended run can never stop on a prompt.
    public static APIKeyStore ForCommandLine(IReadOnlyDictionary<string, string>? environment = null)
    {
        environment ??= ProcessEnvironment();
        return environment.TryGetValue(NoKeychainVariable, out var value) && value == "1"
            ? new APIKeyStore(new InMemorySecretBackend(), environment)
            : new APIKeyStore(environment: environment);
    }

    /// Whether this store reads and writes the system's credential store: any backend but the in-memory one.
    public bool UsesKeychain => backend is not InMemorySecretBackend;

    /// The key to use: the environment variable if set and non-blank, else the stored key.
    public string? Key(APIKeyAccount account) => Resolve(account)?.Key;

    /// Like `Key`, but says where the key came from.
    public APIKeySource? Source(APIKeyAccount account) => Resolve(account)?.Source;

    /// True if a key is available from either source, without reading a stored one (no prompt). A credential store failure counts as no key.
    public bool HasKey(APIKeyAccount account)
    {
        try { return Summary(account) is not null; }
        catch { return false; }
    }

    /// The key if it's set in the environment or this launch has already read it, else null: for things that only matter once the key is in use (a
    /// cached model check), so showing them never prompts.
    public string? KeyIfAlreadyRead(APIKeyAccount account)
    {
        if (environment.TryGetValue(account.EnvironmentVariable, out var value) && NonBlank(value) is { } fromEnvironment) return fromEnvironment;
        return backend.AlreadyRead(Service, account.RawValue) is { } stored ? NonBlank(stored) : null;
    }

    /// Where the key comes from and its masked form, without reading a stored key, so the settings screen shows what's saved with no prompt.
    /// `Masked` is null for a key saved before masks were kept beside it.
    public (string? Masked, APIKeySource Source)? Summary(APIKeyAccount account)
    {
        if (environment.TryGetValue(account.EnvironmentVariable, out var value) && NonBlank(value) is { } fromEnvironment)
            return (Masked(fromEnvironment), APIKeySource.Environment);
        return backend.Presence(Service, account.RawValue) is { } presence ? (presence.Masked, APIKeySource.Keychain) : null;
    }

    /// Stores `key` in the backend (trimmed; blank deletes). An environment variable still takes precedence while it is set.
    public void SetKey(string key, APIKeyAccount account)
    {
        var trimmed = key.Trim();
        if (trimmed.Length == 0) backend.Delete(Service, account.RawValue);
        else backend.Write(trimmed, Service, account.RawValue);
    }

    /// Removes the stored key. Doesn't affect the environment.
    public void DeleteKey(APIKeyAccount account) => backend.Delete(Service, account.RawValue);

    /// The stored key only, ignoring the environment (for the settings field).
    public string? StoredKey(APIKeyAccount account) => backend.Read(Service, account.RawValue) is { } stored ? NonBlank(stored) : null;

    /// A form safe to show: the first 7 and last 4 characters, e.g. `sk-ant-…9f2a`. Short strings are fully masked.
    public static string Masked(string key)
    {
        key = key.Trim();
        var info = new StringInfo(key);
        var count = info.LengthInTextElements;
        if (count < 16) return new string('•', Math.Min(count, 8));
        return info.SubstringByTextElements(0, 7) + "…" + info.SubstringByTextElements(count - 4, 4);
    }

    private (string Key, APIKeySource Source)? Resolve(APIKeyAccount account)
    {
        if (environment.TryGetValue(account.EnvironmentVariable, out var value) && NonBlank(value) is { } fromEnvironment)
            return (fromEnvironment, APIKeySource.Environment);
        if (StoredKey(account) is { } stored) return (stored, APIKeySource.Keychain);
        return null;
    }

    private static string? NonBlank(string value)
    {
        var trimmed = value.Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }
}

// MARK: - Backends

/// Secrets in memory, for tests, previews and dry runs.
public sealed class InMemorySecretBackend : ISecretBackend
{
    private readonly Lock gate = new();
    private readonly Dictionary<string, string> secrets = [];

    public InMemorySecretBackend(Dictionary<APIKeyAccount, string>? initial = null)
    {
        lock (gate)
        {
            foreach (var (account, value) in initial ?? []) secrets[$"{APIKeyStore.Service}/{account.RawValue}"] = value;
        }
    }

    public string? Read(string service, string account)
    {
        lock (gate) return secrets.GetValueOrDefault($"{service}/{account}");
    }

    public void Write(string secret, string service, string account)
    {
        lock (gate) secrets[$"{service}/{account}"] = secret;
    }

    public void Delete(string service, string account)
    {
        lock (gate) secrets.Remove($"{service}/{account}");
    }
}
