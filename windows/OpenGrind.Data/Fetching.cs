using System.Net;

namespace OpenGrind.Data;

public sealed record FetchResult(int Status, byte[] Body, string? Etag = null)
{
    public int Status { get; set; } = Status;
    public byte[] Body { get; set; } = Body;
    public string? Etag { get; set; } = Etag;
}

/// Where bytes come from. The app uses HttpClient; tests use a stub, so the sync client never meets a network.
public interface IFetching
{
    Task<FetchResult> Get(Uri url, string? ifNoneMatch);
}

/// The twin of the Mac's `URLSessionFetcher`.
public sealed class URLSessionFetcher(HttpClient session, string client) : IFetching
{
    public HttpClient Session { get; set; } = session;
    /// `OpenGrind-Client`: platform and version, sent on every call (formats/api.yaml).
    public string Client { get; set; } = client;

    public URLSessionFetcher(string client) : this(Shared, client) { }

    private static readonly HttpClient Shared = new() { Timeout = TimeSpan.FromSeconds(30) };

    public async Task<FetchResult> Get(Uri url, string? ifNoneMatch)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue { NoCache = true };
        request.Headers.TryAddWithoutValidation("OpenGrind-Client", Client);
        if (ifNoneMatch is not null) request.Headers.TryAddWithoutValidation("If-None-Match", ifNoneMatch);
        using var response = await Session.SendAsync(request).ConfigureAwait(false);
        var body = response.StatusCode == HttpStatusCode.NotModified ? [] : await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
        return new FetchResult((int)response.StatusCode, body, response.Headers.ETag?.ToString());
    }
}
