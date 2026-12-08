using System.Net.Http.Headers;

namespace OpenGrind.Session;

/// An answer as `URLSession.data(for:)` gives it: the status and the body, for any status. Only a transport failure throws.
internal sealed record HttpReply(int Status, byte[] Body, HttpResponseHeaders Headers)
{
    /// `HTTPURLResponse.value(forHTTPHeaderField:)`.
    public string? Header(string name) => Headers.TryGetValues(name, out var values) ? string.Join(", ", values) : null;
}

/// What `URLSession` gives the Swift: a shared client, and a timeout for one request.
internal static class SessionHttp
{
    /// `URLSession.shared`.
    public static readonly HttpClient Shared = new();

    /// Sends `request` and reads its whole answer, giving up after `timeout` (`URLRequest.timeoutInterval`).
    public static async Task<HttpReply> Send(HttpClient client, HttpRequestMessage request, TimeSpan timeout)
    {
        using var timer = new CancellationTokenSource(timeout);
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timer.Token).ConfigureAwait(false);
        var body = await response.Content.ReadAsByteArrayAsync(timer.Token).ConfigureAwait(false);
        return new HttpReply((int)response.StatusCode, body, response.Headers);
    }

    /// `URL.appending(path:)` for a base with or without a trailing slash and a path with none.
    public static Uri Appending(Uri baseURL, string path) =>
        new(baseURL.GetLeftPart(UriPartial.Path).TrimEnd('/') + "/" + path.TrimStart('/') + baseURL.Query, UriKind.Absolute);
}
