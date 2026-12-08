using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// A model a server you run says it serves.
public sealed record ServedModel
{
    /// The name to send as `model`.
    public string Id { get; set; }
    /// "8.0B · Q4_K_M · 4.9 GB" from Ollama's tags; null from a plain `/v1/models`.
    public string? Detail { get; set; }

    public ServedModel(string id, string? detail = null)
    {
        Id = id; Detail = detail;
    }
}

/// What a server answered when asked for its models. Read it with a `switch` on the case.
public abstract record ServedModels
{
    private ServedModels() { }

    public sealed record Models(List<ServedModel> Value) : ServedModels
    {
        public bool Equals(Models? other) => other is not null && Value.SequenceEqual(other.Value);
        public override int GetHashCode() => Value.Count;
    }

    /// Nothing answered at the address: the server isn't running, or the address is wrong.
    public sealed record Unreachable(string Detail) : ServedModels;

    /// Something answered, but not with a model list (an error status, another service).
    public sealed record Failed(string Detail) : ServedModels;
}

/// Lists the models of Ollama, LM Studio or a custom OpenAI-compatible server, for the Models
/// pane's model list. Only reads (`GET`), only when the list is opened or refreshed, and never
/// starts a server.
///
/// Ollama is asked at `/api/tags` first (it names sizes and quantisations), then at the
/// OpenAI-compatible `/v1/models` every server here has.
public sealed record ServerModelLister
{
    private readonly HttpClient session;

    public ServerModelLister(HttpClient? session = null)
    {
        this.session = session ?? SessionHttp.Shared;
    }

    /// `baseURL`: the API root as configured, with `/v1`. `key`: the custom server's optional key.
    public async Task<ServedModels> List(ModelProvider provider, Uri baseURL, string? key = null)
    {
        var timeout = TimeSpan.FromSeconds(IsLoopback(baseURL) ? 4 : 10);
        if (provider == ModelProvider.Ollama && OllamaTagsURL(baseURL) is { } tags)
        {
            var (tagData, tagError) = await Fetch(tags, null, timeout).ConfigureAwait(false);
            if (tagData is not null)
            {
                if (ParseOllamaTags(tagData) is { } found) return new ServedModels.Models(found);
            }
            else if (tagError is FetchError.Unreachable u)
            {
                return new ServedModels.Unreachable(u.Detail);
            }
            // An older Ollama, or a proxy that only passes /v1: try the OpenAI listing.
        }
        var (data, error) = await Fetch(SessionHttp.Appending(baseURL, "models"), key, timeout).ConfigureAwait(false);
        if (data is not null)
        {
            return ParseOpenAIModels(data) is { } models
                ? new ServedModels.Models(models)
                : new ServedModels.Failed($"{HostAndPort(baseURL)} answered, but not with a model list.");
        }
        return error switch
        {
            FetchError.Unreachable u => new ServedModels.Unreachable(u.Detail),
            FetchError.Status s => new ServedModels.Failed($"The server answered {s.Code}{(s.Message is null ? "." : ": " + s.Message)}"),
            _ => new ServedModels.Failed("No answer."),
        };
    }

    // MARK: - Requests

    private abstract record FetchError
    {
        public sealed record Unreachable(string Detail) : FetchError;
        public sealed record Status(int Code, string? Message) : FetchError;
    }

    /// The body of a 2xx answer, or why there is none (Swift's `Result<Data, FetchError>`).
    private async Task<(byte[]? Data, FetchError? Error)> Fetch(Uri url, string? key, TimeSpan timeout)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (!string.IsNullOrEmpty(key)) request.Headers.TryAddWithoutValidation("authorization", $"Bearer {key}");
        try
        {
            var reply = await SessionHttp.Send(session, request, timeout).ConfigureAwait(false);
            if (reply.Status is < 200 or >= 300) return (null, new FetchError.Status(reply.Status, APIKeyVerifier.ErrorMessage(reply.Body)));
            return (reply.Body, null);
        }
        catch (Exception error) when (IsUnreachable(error))
        {
            return (null, new FetchError.Unreachable($"Nothing answered at {HostAndPort(url)}."));
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            return (null, new FetchError.Unreachable(error.Message));
        }
    }

    /// `URLError`'s cannot-connect, cannot-find-host, timed-out, connection-lost, not-connected, DNS and TLS codes.
    private static bool IsUnreachable(Exception error) => error switch
    {
        OperationCanceledException => true,
        HttpRequestException { HttpRequestError: HttpRequestError.ConnectionError or HttpRequestError.NameResolutionError or HttpRequestError.SecureConnectionError } => true,
        _ => false,
    };

    // MARK: - Parsing

    /// `{"data": [{"id": "qwen3-4b", …}, …]}`, the OpenAI shape every server here speaks.
    internal static List<ServedModel>? ParseOpenAIModels(byte[] data)
    {
        if (Parse(data)?["data"]?.ArrayValue is not { } entries) return null;
        return entries.Select(e => e["id"]?.StringValue).OfType<string>().Where(id => id.Length > 0).Select(id => new ServedModel(id)).ToList();
    }

    /// Ollama's `{"models": [{"name": "qwen3:4b", "size": …, "details": {"parameter_size": "4.0B",
    /// "quantization_level": "Q4_K_M"}}]}`.
    internal static List<ServedModel>? ParseOllamaTags(byte[] data)
    {
        if (Parse(data)?["models"]?.ArrayValue is not { } entries) return null;
        var models = new List<ServedModel>();
        foreach (var entry in entries)
        {
            if ((entry["model"] ?? entry["name"])?.StringValue is not { Length: > 0 } name) continue;
            var parts = new List<string>();
            if (entry["details"]?["parameter_size"]?.StringValue is { Length: > 0 } size) parts.Add(size);
            if (entry["details"]?["quantization_level"]?.StringValue is { Length: > 0 } quant) parts.Add(quant);
            if (entry["size"]?.DoubleValue is { } bytes && bytes > 0) parts.Add(FileSize((long)bytes));
            models.Add(new ServedModel(name, parts.Count == 0 ? null : string.Join(" · ", parts)));
        }
        return models;
    }

    private static JSONValue? Parse(byte[] data)
    {
        try { return JSONValue.Parse(data); }
        catch (JsonException) { return null; }
    }

    /// `ByteCountFormatter.string(fromByteCount:countStyle: .file)` in English: powers of 1000, KB whole, MB to one place, GB and
    /// up to two, trailing zeros dropped.
    internal static string FileSize(long bytes)
    {
        if (bytes == 0) return "Zero KB";
        if (bytes < 1000) return bytes == 1 ? "1 byte" : $"{bytes} bytes";
        string[] units = ["KB", "MB", "GB", "TB", "PB", "EB"];
        var value = bytes / 1000.0;
        var unit = 0;
        while (true)
        {
            var places = Math.Min(unit, 2);
            var rounded = Math.Round(value, places, MidpointRounding.AwayFromZero);
            if (rounded >= 1000 && unit < units.Length - 1)
            {
                value /= 1000;
                unit++;
                continue;
            }
            return rounded.ToString("0." + new string('#', places), CultureInfo.InvariantCulture) + " " + units[unit];
        }
    }

    // MARK: - Addresses

    /// Ollama's native API sits at the root, beside `/v1`.
    internal static Uri? OllamaTagsURL(Uri baseURL)
    {
        var builder = new UriBuilder(baseURL);
        var path = builder.Path.TrimEnd('/');
        if (path.EndsWith("/v1", StringComparison.Ordinal)) path = path[..^3];
        builder.Path = path + "/api/tags";
        return builder.Uri;
    }

    /// "127.0.0.1:11434": an address as the user reads it.
    public static string HostAndPort(Uri url)
    {
        if (string.IsNullOrEmpty(url.Host)) return url.AbsoluteUri;
        var host = url.Host.Trim('[', ']');
        return url.IsDefaultPort ? host : $"{host}:{url.Port}";
    }

    internal static bool IsLoopback(Uri url) =>
        new[] { "127.0.0.1", "localhost", "::1", "[::1]" }.Contains(url.Host.ToLowerInvariant());
}
