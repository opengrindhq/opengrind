// Ported in part: the default `apiVersion`. Missing: `AnthropicClient.defaultAPIVersion`, which OpenGrind.LLM doesn't have yet, so its value is copied
// below; use `AnthropicClient.DefaultAPIVersion` when that is ported.
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Checks a Claude API key with one free request, for the first-run and Settings screens ("paste → stored in the credential store → verified with a
/// tiny request", docs/mac/ui.md).
///
/// The request is `GET /v1/models?limit=1`: it needs a valid key, costs no tokens and needs no model choice. `AnthropicClient.warmUp()` sends the same
/// request but ignores the answer (it only wants the connection open), so it can't tell a bad key from a good one.
public sealed record ClaudeKeyVerifier
{
    public abstract record Result
    {
        /// The API accepted the key.
        public sealed record Valid : Result;
        /// 401 or 403: the key is wrong, revoked, or not allowed to use the API.
        public sealed record Rejected(int Status, string Message) : Result;
        /// Anything else (offline, an outage, a proxy page): the key may still be fine.
        public sealed record Inconclusive(string Message) : Result;
    }

    // `AnthropicClient.defaultAPIVersion`.
    internal const string DefaultAPIVersion = "2026-10-21";

    public Uri BaseURL { get; set; }
    public string ApiVersion { get; set; }
    private readonly HttpClient session;

    /// - session: the shared client normally; tests pass one over a stub handler.
    public ClaudeKeyVerifier(Uri? baseURL = null, string? apiVersion = null, HttpClient? session = null)
    {
        BaseURL = baseURL ?? new Uri("https://api.anthropic.com");
        ApiVersion = apiVersion ?? DefaultAPIVersion;
        this.session = session ?? SessionHttp.Shared;
    }

    /// Asks the API whether `key` works. Never throws; the key never appears in the result.
    public async Task<Result> Verify(string key)
    {
        key = key.Trim();
        if (key.Length == 0) return new Result.Rejected(0, "The key is empty.");
        var url = new Uri(SessionHttp.Appending(BaseURL, "v1/models").GetLeftPart(UriPartial.Path) + "?limit=1");
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("x-api-key", key);
        request.Headers.TryAddWithoutValidation("anthropic-version", ApiVersion);
        try
        {
            var reply = await SessionHttp.Send(session, request, TimeSpan.FromSeconds(15)).ConfigureAwait(false);
            switch (reply.Status)
            {
                case >= 200 and < 300:
                    return new Result.Valid();
                case 401 or 403:
                    return new Result.Rejected(reply.Status, ErrorMessage(reply.Body) ?? "The API rejected the key.");
                default:
                    return new Result.Inconclusive($"The API answered {reply.Status}{(ErrorMessage(reply.Body) is { } message ? ": " + message : ".")}");
            }
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            return new Result.Inconclusive(error.Message);
        }
    }

    /// `error.message` from a Messages API error body.
    internal static string? ErrorMessage(byte[] data)
    {
        JSONValue json;
        try { json = JSONValue.Parse(data); } catch (System.Text.Json.JsonException) { return null; }
        return json["error"]?["message"]?.StringValue is { Length: > 0 } message ? message : null;
    }
}
