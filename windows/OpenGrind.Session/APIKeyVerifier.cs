using System.Text.Json;
using OpenGrind.Core;
using Result = OpenGrind.Session.ClaudeKeyVerifier.Result;

namespace OpenGrind.Session;

/// Checks a provider key, or a server's address, with one free request the user asks for (Settings → Keys "Verify", Advanced "Test connection",
/// `opengrind keys check`). Never called on its own: no key is used without the user pressing a button or running a command.
///
/// Each check is a model listing (or OpenRouter's key endpoint): it needs a valid key, costs no tokens and needs no model choice.
/// Its answer is `ClaudeKeyVerifier.Result` (the Mac's `APIKeyVerifier.Result` is a typealias for it).
public sealed record APIKeyVerifier
{
    /// Overrides of the providers' fixed addresses; tests point them at a stub.
    public Dictionary<ModelProvider, Uri> BaseURLs { get; set; }
    private readonly HttpClient session;
    /// How long one request may take, which the start check's shorter limit is checked against.
    private readonly double requestTimeout;

    public APIKeyVerifier(Dictionary<ModelProvider, Uri>? baseURLs = null, HttpClient? session = null, double requestTimeout = 15)
    {
        BaseURLs = baseURLs ?? [];
        this.requestTimeout = requestTimeout;
        this.session = session ?? SessionHttp.Shared;
    }

    /// Whether `account`'s keys can be checked: every model provider's but a custom server's, which is checked at its own address.
    public static bool CanVerify(APIKeyAccount account) => account.Provider != ModelProvider.Custom;

    /// Asks the provider whether `key` works. Never throws; the key never appears in the result.
    public async Task<Result> Verify(string key, APIKeyAccount account)
    {
        key = key.Trim();
        if (key.Length == 0) return new Result.Rejected(0, "The key is empty.");
        var provider = account.Provider;
        if ((BaseURLs.GetValueOrDefault(provider) ?? provider.FixedBaseURL) is not { } baseURL) return new Result.Inconclusive("This key can't be checked.");
        var timeout = TimeSpan.FromSeconds(requestTimeout);
        switch (provider)
        {
            case ModelProvider.Anthropic:
                return await new ClaudeKeyVerifier(baseURL, session: session).Verify(key).ConfigureAwait(false);
            case ModelProvider.Gemini:
            {
                var request = new HttpRequestMessage(HttpMethod.Get, new Uri(SessionHttp.Appending(baseURL, "v1beta/models") + "?pageSize=1"));
                request.Headers.TryAddWithoutValidation("x-goog-api-key", key);
                // An invalid Gemini key is a 400 ("API key not valid", reason API_KEY_INVALID), not a 401.
                return await Check(request, provider, timeout,
                    (status, message) => status is 401 or 403 || (status == 400 && message.Contains("api key", StringComparison.OrdinalIgnoreCase))).ConfigureAwait(false);
            }
            case ModelProvider.OpenRouter:
            {
                // Its model list is public, so only the key endpoint proves anything.
                var request = new HttpRequestMessage(HttpMethod.Get, SessionHttp.Appending(baseURL, "key"));
                request.Headers.TryAddWithoutValidation("authorization", $"Bearer {key}");
                return await Check(request, provider, timeout).ConfigureAwait(false);
            }
            case ModelProvider.OpenAI or ModelProvider.Groq:
            {
                var request = new HttpRequestMessage(HttpMethod.Get, SessionHttp.Appending(baseURL, "models"));
                request.Headers.TryAddWithoutValidation("authorization", $"Bearer {key}");
                return await Check(request, provider, timeout).ConfigureAwait(false);
            }
            default:
                return new Result.Inconclusive("Use Test connection in Settings, under Advanced.");
        }
    }

    /// Whether an OpenAI-compatible server answers `GET {base}/models` (with the key, if any).
    public async Task<Result> CheckServer(Uri baseURL, string? key)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, SessionHttp.Appending(baseURL, "models"));
        if (!string.IsNullOrEmpty(key)) request.Headers.TryAddWithoutValidation("authorization", $"Bearer {key}");
        return await Check(request, ModelProvider.Custom, TimeSpan.FromSeconds(10)).ConfigureAwait(false);
    }

    private async Task<Result> Check(HttpRequestMessage request, ModelProvider provider, TimeSpan timeout, Func<int, string, bool>? rejects = null)
    {
        rejects ??= (status, _) => status is 401 or 403;
        using (request)
        {
            try
            {
                var reply = await SessionHttp.Send(session, request, timeout).ConfigureAwait(false);
                var message = ErrorMessage(reply.Body);
                if (reply.Status is >= 200 and < 300) return new Result.Valid();
                if (rejects(reply.Status, message ?? "")) return new Result.Rejected(reply.Status, message ?? "The key was rejected.");
                return new Result.Inconclusive(Plain(reply.Status, message, provider));
            }
            catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
            {
                return new Result.Inconclusive(provider.UsesConfiguredServer
                    ? $"Nothing answered: {error.Message} Is the server running?"
                    : $"Couldn't reach {provider.DisplayName}: {error.Message}");
            }
        }
    }

    /// A check's answer that is neither yes nor no, in words, sorted like a model call's failure: the key may be fine and the account out of credit, or
    /// the provider busy.
    internal static string Plain(int status, string? message, ModelProvider provider)
    {
        var error = new ChatModelError.Http(status, null, message ?? "");
        var detail = $" (HTTP {status}{(message is null ? "" : ": " + message)})";
        var name = provider.DisplayName;
        return ModelFailureKind.Classify(error, ProviderFamily.Of(provider.Id)) switch
        {
            ModelFailureKind.OutOfCredit => $"The key works, but {name} says the account is out of credit or over its quota." + detail,
            ModelFailureKind.Temporary => $"{name} is busy or out of reach right now; try again in a moment." + detail,
            ModelFailureKind.KeyRejected => $"{name} rejected the key." + detail,
            ModelFailureKind.LocalServerDown => "The server answered but has no model loaded." + detail,
            _ => $"{name} answered something OpenGrind doesn't recognise; the key may still be fine." + detail,
        };
    }

    /// `error.message`, `error` as a string, or `message`: the shapes the providers use.
    internal static string? ErrorMessage(byte[] data)
    {
        JSONValue json;
        try { json = JSONValue.Parse(data); } catch (JsonException) { return null; }
        var target = json.ArrayValue?.FirstOrDefault() ?? json;
        var message = target["error"]?["message"]?.StringValue ?? target["error"]?.StringValue ?? target["message"]?.StringValue;
        return message is { Length: > 0 } ? message : null;
    }
}
