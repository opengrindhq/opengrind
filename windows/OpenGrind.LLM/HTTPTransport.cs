using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

namespace OpenGrind.LLM;

/// The HTTP layer shared by the model clients: one `HttpClient`, so every request to the
/// same host rides the same connection once it is open (see `AnthropicClient.WarmUp()`).
///
/// Responses are delivered as a stream of chunks exactly as the network hands them over,
/// which is what the SSE parsers need. Cancelling the consumer cancels the request
/// immediately (the response is disposed with the enumerator), so a barge-in stops the
/// download and frees the connection right away.
///
/// Tests pass a handler that answers without a network (`MockServer`), where the Mac's pass a
/// configuration whose `protocolClasses` hold a mock `URLProtocol`.
public sealed class HTTPTransport : IDisposable
{
    /// The process-wide transport. Talker, thinker and report clients built with the
    /// default share it, and with it the warm connection.
    public static readonly HTTPTransport Shared = new();

    internal readonly HttpClient Client;

    /// The longest silence allowed between bytes of a response, as seconds: `URLRequest.timeoutInterval`.
    private static readonly HttpRequestOptionsKey<double> IdleTimeoutKey = new("OpenGrind.IdleTimeout");

    /// - Parameter handler: Tests pass one that answers from a script. The default is `DefaultHandler()`.
    public HTTPTransport(HttpMessageHandler? handler = null)
    {
        Client = new HttpClient(handler ?? DefaultHandler(), disposeHandler: true)
        {
            // Swift's `timeoutIntervalForResource`: a report on Opus can legitimately stream for minutes.
            Timeout = TimeSpan.FromSeconds(900),
        };
    }

    public void Dispose() => Client.Dispose();

    /// The handler `Shared` uses: no cookies, no cache, no proxy surprises beyond the system's. The per-request idle timeout is
    /// set on each request by the client (`Request`).
    public static HttpMessageHandler DefaultHandler() => new SocketsHttpHandler
    {
        UseCookies = false,
        AutomaticDecompression = System.Net.DecompressionMethods.All,
    };

    /// A request with the idle timeout the clients pass (`URLRequest(url:timeoutInterval:)`).
    internal static HttpRequestMessage Request(HttpMethod method, Uri url, double timeoutInterval)
    {
        var request = new HttpRequestMessage(method, url);
        request.Options.Set(IdleTimeoutKey, timeoutInterval);
        return request;
    }

    /// `request.setValue(_:forHTTPHeaderField:)`. A body's `content-type` goes on the content, as .NET wants it.
    internal static void SetValue(HttpRequestMessage request, string name, string value)
    {
        if (name.Equals("content-type", StringComparison.OrdinalIgnoreCase))
        {
            if (request.Content is not null) request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(value);
            else PendingContentType.Set(request, value);
            return;
        }
        request.Headers.Remove(name);
        request.Headers.TryAddWithoutValidation(name, value);
    }

    /// `request.value(forHTTPHeaderField:)`.
    internal static string? Value(HttpRequestMessage request, string name)
    {
        if (request.Headers.TryGetValues(name, out var values)) return string.Join(", ", values);
        if (request.Content is not null && request.Content.Headers.TryGetValues(name, out var contentValues)) return string.Join(", ", contentValues);
        if (name.Equals("content-type", StringComparison.OrdinalIgnoreCase)) return PendingContentType.Get(request);
        return null;
    }

    /// `request.httpBody = data`, keeping a `content-type` set before it.
    internal static void SetBody(HttpRequestMessage request, byte[] body)
    {
        var contentType = PendingContentType.Get(request);
        request.Content = new ByteArrayContent(body);
        if (contentType is not null) request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
    }

    /// Swift sets a header before the body; here the content that carries `content-type` doesn't exist yet.
    private static class PendingContentType
    {
        private static readonly HttpRequestOptionsKey<string> Key = new("OpenGrind.ContentType");

        public static void Set(HttpRequestMessage request, string value) => request.Options.Set(Key, value);

        public static string? Get(HttpRequestMessage request) => request.Options.TryGetValue(Key, out var value) ? value : null;
    }

    internal abstract record Chunk
    {
        private Chunk() { }

        public sealed record Response(HttpResponseMessage Value) : Chunk;
        public sealed record Data(byte[] Value) : Chunk;
    }

    /// Starts `request` and streams the response head followed by body chunks.
    ///
    /// A silence longer than the request's idle timeout ends the stream with an `HttpRequestException` (Swift's
    /// `URLError.timedOut`).
    internal async IAsyncEnumerable<Chunk> Stream(HttpRequestMessage request, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var idle = request.Options.TryGetValue(IdleTimeoutKey, out var seconds) && seconds > 0 ? TimeSpan.FromSeconds(seconds) : Timeout.InfiniteTimeSpan;
        HttpResponseMessage response;
        using (var waiting = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
        {
            waiting.CancelAfter(idle);
            try
            {
                response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, waiting.Token);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new HttpRequestException("The request timed out.");
            }
        }
        using (response)
        {
            yield return new Chunk.Response(response);
            await using var body = await response.Content.ReadAsStreamAsync(cancellationToken);
            var buffer = new byte[16 * 1024];
            while (true)
            {
                int count;
                using (var waiting = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
                {
                    waiting.CancelAfter(idle);
                    try
                    {
                        count = await body.ReadAsync(buffer, waiting.Token);
                    }
                    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                    {
                        throw new HttpRequestException("The request timed out.");
                    }
                }
                if (count == 0) break;
                yield return new Chunk.Data(buffer.AsSpan(0, count).ToArray());
            }
        }
    }

    /// Runs `request` to completion and returns the whole body. Used for the non-streaming
    /// calls (cache priming, warm-up) so that they share the session and its connection.
    internal async Task<(HttpResponseMessage Response, byte[] Body)> Send(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        HttpResponseMessage? response = null;
        using var body = new MemoryStream();
        await foreach (var chunk in Stream(request, cancellationToken))
        {
            switch (chunk)
            {
                case Chunk.Response r: response = r.Value; break;
                case Chunk.Data d: body.Write(d.Value); break;
            }
        }
        // A cancelled caller ends the stream early; don't hand back a truncated body as if it were complete.
        cancellationToken.ThrowIfCancellationRequested();
        return response is null ? throw new HttpRequestException("The server's answer was not an HTTP response.") : (response, body.ToArray());
    }
}
