namespace OpenGrind.Session.Tests;

/// Reading a stored key is what shows the credential store's password prompt (on the Mac, on every launch of a rebuilt, ad-hoc-signed app). Presence
/// checks and the settings screen must never read one.
public class KeyPromptTests
{
    /// A credential store stand-in that counts secret reads, and answers presence from attributes (the masked comment) the way the real one does.
    public sealed class CountingBackend : ISecretBackend
    {
        private readonly Lock gate = new();
        private readonly Dictionary<string, string> secrets = [];
        private int reads;

        public int Reads { get { lock (gate) return reads; } }

        public string? Read(string service, string account)
        {
            lock (gate)
            {
                reads++;
                return secrets.GetValueOrDefault(account);
            }
        }

        public void Write(string secret, string service, string account) { lock (gate) secrets[account] = secret; }
        public void Delete(string service, string account) { lock (gate) secrets.Remove(account); }

        public SecretPresence? Presence(string service, string account)
        {
            lock (gate) return secrets.TryGetValue(account, out var secret) ? new SecretPresence(APIKeyStore.Masked(secret)) : null;
        }

        public string? AlreadyRead(string service, string account) => null;
    }

    [Fact]
    public void PresenceAndTheSettingsSummaryNeverReadTheSecret()
    {
        var backend = new CountingBackend();
        var keys = new APIKeyStore(backend, new Dictionary<string, string>());
        keys.SetKey("sk-ant-test-0123456789abcdef", APIKeyAccount.Anthropic);
        Assert.True(keys.HasKey(APIKeyAccount.Anthropic));
        Assert.False(keys.HasKey(APIKeyAccount.Gemini));
        var summary = keys.Summary(APIKeyAccount.Anthropic)!.Value;
        Assert.True(summary.Masked == "sk-ant-…cdef" && summary.Source == APIKeySource.Keychain);
        Assert.Null(keys.KeyIfAlreadyRead(APIKeyAccount.Anthropic));  // nothing read yet, so nothing to give
        Assert.Equal(0, backend.Reads);
        Assert.Equal("sk-ant-test-0123456789abcdef", keys.Key(APIKeyAccount.Anthropic));
        Assert.Equal(1, backend.Reads);
    }

    [Fact]
    public void TheEnvironmentNeedsNoKeychainAtAll()
    {
        var backend = new CountingBackend();
        var keys = new APIKeyStore(backend, new Dictionary<string, string> { ["ANTHROPIC_API_KEY"] = "sk-ant-env-0123456789abcdef" });
        Assert.True(keys.HasKey(APIKeyAccount.Anthropic));
        Assert.Equal(APIKeySource.Environment, keys.Summary(APIKeyAccount.Anthropic)?.Source);
        Assert.Equal("sk-ant-env-0123456789abcdef", keys.KeyIfAlreadyRead(APIKeyAccount.Anthropic));
        Assert.Equal(0, backend.Reads);
    }

    private sealed class Legacy : ISecretBackend
    {
        public string? Read(string service, string account) => "sk-ant-old-0123456789abcdef";
        public void Write(string secret, string service, string account) { }
        public void Delete(string service, string account) { }
        public SecretPresence? Presence(string service, string account) => new SecretPresence(null);
        public string? AlreadyRead(string service, string account) => null;
    }

    [Fact]
    public void AKeySavedBeforeMasksShowsNoMask()
    {
        var keys = new APIKeyStore(new Legacy(), new Dictionary<string, string>());
        Assert.True(keys.HasKey(APIKeyAccount.Anthropic));
        Assert.Null(keys.Summary(APIKeyAccount.Anthropic)?.Masked);
    }
}
