// Ported in part: the key store's tests and the Claude key verifier's, from KeysAndModelsTests.swift. Missing: the
// chat model factory's tests and the half of `aFailingKeychainIsAnErrorNotAMissingKey` that builds models (`ChatModelFactory`, `OpenGrindSettings`).
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace OpenGrind.Session.Tests;

/// API key store
public class APIKeyStoreTests
{
    private static readonly Dictionary<string, string> NoEnvironment = [];

    /// An unattended command-line run (simulate, interview, bench) must never stop on a credential store prompt.
    [Fact]
    public void ACommandLineRunWithNoKeychainKeepsKeysInMemory()
    {
        var unattended = APIKeyStore.ForCommandLine(new Dictionary<string, string> { ["OPENGRIND_NO_KEYCHAIN"] = "1", ["ANTHROPIC_API_KEY"] = "sk-ant-test-env" });
        Assert.False(unattended.UsesKeychain);
        Assert.Equal("sk-ant-test-env", unattended.Key(APIKeyAccount.Anthropic));  // the environment still comes first
        Assert.Null(unattended.Key(APIKeyAccount.OpenAI));  // a missing key is missing, not read from the credential store
        unattended.SetKey("sk-test-memory", APIKeyAccount.OpenAI);
        Assert.Equal("sk-test-memory", unattended.Key(APIKeyAccount.OpenAI));
        // Only built here, never read: making the backend touches nothing. (The Mac builds its Keychain backend by default; here the app sets one.)
        var before = APIKeyStore.DefaultBackend;
        APIKeyStore.DefaultBackend = new KeyPromptTests.CountingBackend();
        try
        {
            Assert.True(APIKeyStore.ForCommandLine(NoEnvironment).UsesKeychain);
            Assert.True(APIKeyStore.ForCommandLine(new Dictionary<string, string> { ["OPENGRIND_NO_KEYCHAIN"] = "0" }).UsesKeychain);
        }
        finally { APIKeyStore.DefaultBackend = before; }
    }

    /// The app names no outside site: where to get a key is said in words.
    [Fact]
    public void WhereToGetAKeyNamesNoAddress()
    {
        var said = 0;
        foreach (var provider in Enum.GetValues<ModelProvider>())
        {
            if (provider.WhereToGetAKey is not { } hint) continue;
            said += 1;
            Assert.True(!hint.Contains("://") && !Regex.IsMatch(hint, @"[a-z0-9-]+\.(com|ai|io|org|dev)\b"), hint);
        }
        Assert.Equal(5, said);
    }

    [Fact]
    public void TheAccountNamesAreTheRawValues()
    {
        Assert.Equal(["anthropic", "gemini", "openai", "openrouter", "groq", "custom"], Enum.GetValues<APIKeyAccount>().Select(a => a.RawValue));
    }

    [Fact]
    public void StoresReadsAndDeletesThroughTheBackend()
    {
        var backend = new InMemorySecretBackend();
        var keys = new APIKeyStore(backend, NoEnvironment);
        Assert.Null(keys.Key(APIKeyAccount.Anthropic));
        Assert.False(keys.HasKey(APIKeyAccount.Anthropic));

        keys.SetKey("  sk-ant-test-0123456789abcdef \n", APIKeyAccount.Anthropic);
        Assert.Equal("sk-ant-test-0123456789abcdef", keys.Key(APIKeyAccount.Anthropic));  // trimmed
        Assert.Equal(APIKeySource.Keychain, keys.Source(APIKeyAccount.Anthropic));
        Assert.Equal("sk-ant-test-0123456789abcdef", backend.Read("com.dev.opengrind", "anthropic"));
        Assert.Null(keys.Key(APIKeyAccount.Groq));  // accounts are separate

        keys.DeleteKey(APIKeyAccount.Anthropic);
        Assert.Null(keys.Key(APIKeyAccount.Anthropic));
        keys.DeleteKey(APIKeyAccount.Anthropic);  // deleting a missing key is fine
    }

    [Fact]
    public void ABlankKeyDeletesTheStoredOne()
    {
        var keys = new APIKeyStore(new InMemorySecretBackend(new() { [APIKeyAccount.Groq] = "gsk-123" }), NoEnvironment);
        Assert.Equal("gsk-123", keys.Key(APIKeyAccount.Groq));
        keys.SetKey("   ", APIKeyAccount.Groq);
        Assert.Null(keys.Key(APIKeyAccount.Groq));
    }

    [Fact]
    public void TheEnvironmentOverridesTheKeychain()
    {
        var backend = new InMemorySecretBackend(new() { [APIKeyAccount.Anthropic] = "stored-key" });
        var keys = new APIKeyStore(backend, new Dictionary<string, string> { ["ANTHROPIC_API_KEY"] = "env-key" });
        Assert.Equal("env-key", keys.Key(APIKeyAccount.Anthropic));
        Assert.Equal(APIKeySource.Environment, keys.Source(APIKeyAccount.Anthropic));
        Assert.Equal("stored-key", keys.StoredKey(APIKeyAccount.Anthropic));

        var blankEnvironment = new APIKeyStore(backend, new Dictionary<string, string> { ["ANTHROPIC_API_KEY"] = "  " });
        Assert.Equal("stored-key", blankEnvironment.Key(APIKeyAccount.Anthropic));  // a blank variable doesn't count
    }

    private sealed class Locked : ISecretBackend
    {
        public string? Read(string service, string account) => throw new APIKeyStoreError.Keychain("read", -25308, "User interaction is not allowed.");
        public void Write(string secret, string service, string account) { }
        public void Delete(string service, string account) { }
    }

    [Fact]
    public void AFailingKeychainIsAnErrorNotAMissingKey()
    {
        var keys = new APIKeyStore(new Locked(), NoEnvironment);
        Assert.Throws<APIKeyStoreError.Keychain>(() => keys.Key(APIKeyAccount.Anthropic));
        Assert.False(keys.HasKey(APIKeyAccount.Anthropic));
    }

    [Fact]
    public void MaskedKeysShowOnlyTheEnds()
    {
        Assert.Equal("sk-ant-…9f2a", APIKeyStore.Masked("sk-ant-api03-abcdefghijklmnop9f2a"));
        Assert.Equal("•••••", APIKeyStore.Masked("short"));
        Assert.DoesNotContain("SECRET", APIKeyStore.Masked("sk-ant-api03-SECRETSECRETSECRET-9f2a"));
    }
}

/// Claude key verifier
public class ClaudeKeyVerifierTests
{
    /// A verifier over a handler that answers every request with one status and body, and keeps the last request.
    private static (ClaudeKeyVerifier Verifier, StubHandler Handler) Verifier(int status, string body)
    {
        var handler = new StubHandler(status, body);
        return (new ClaudeKeyVerifier(new Uri("https://verify.test"), session: new HttpClient(handler)), handler);
    }

    [Fact]
    public async Task AGoodKeyIsValid()
    {
        var (verifier, handler) = Verifier(200, """{"data": [], "has_more": false}""");
        Assert.Equal(new ClaudeKeyVerifier.Result.Valid(), await verifier.Verify("sk-ant-good"));
        var request = handler.Last!;
        Assert.Equal("/v1/models", request.RequestUri!.AbsolutePath);
        Assert.Equal("?limit=1", request.RequestUri.Query);
        Assert.Equal("sk-ant-good", request.Headers.GetValues("x-api-key").Single());
        Assert.Equal("2026-10-21", request.Headers.GetValues("anthropic-version").Single());
    }

    [Fact]
    public async Task ARejectedKeySaysWhyWithoutTheKey()
    {
        var (verifier, _) = Verifier(401, """{"type":"error","error":{"type":"authentication_error","message":"invalid x-api-key"}}""");
        var result = await verifier.Verify("sk-ant-bad-secret");
        Assert.Equal(new ClaudeKeyVerifier.Result.Rejected(401, "invalid x-api-key"), result);
        Assert.DoesNotContain("sk-ant-bad-secret", result.ToString());
    }

    [Fact]
    public async Task OtherAnswersAreInconclusive()
    {
        var (verifier, _) = Verifier(529, """{"type":"error","error":{"type":"overloaded_error","message":"Overloaded"}}""");
        var inconclusive = Assert.IsType<ClaudeKeyVerifier.Result.Inconclusive>(await verifier.Verify("sk-ant-x"));
        Assert.Contains("529", inconclusive.Message);
        Assert.Equal(new ClaudeKeyVerifier.Result.Rejected(0, "The key is empty."), await verifier.Verify("   "));
    }
}

/// Answers every request with a canned status and body, and remembers the last one.
public sealed class StubHandler(int status, string body) : HttpMessageHandler
{
    public HttpRequestMessage? Last { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Last = request;
        return Task.FromResult(new HttpResponseMessage((HttpStatusCode)status) { Content = new ByteArrayContent(Encoding.UTF8.GetBytes(body)), RequestMessage = request });
    }
}
