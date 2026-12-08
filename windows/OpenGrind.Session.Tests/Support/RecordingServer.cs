using System.Collections.Concurrent;
using System.Text;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// One request as a recording server saw it.
public sealed record SeenRequest(string Method, Uri Url, Dictionary<string, string> Headers, byte[] Body)
{
    public string? Header(string name) => Headers.FirstOrDefault(h => string.Equals(h.Key, name, StringComparison.OrdinalIgnoreCase)).Value;
    public string Path => Url.AbsolutePath;
    public string BodyText => Encoding.UTF8.GetString(Body);

    /// The body as a JSON object, or an empty one.
    public JSONValue Json
    {
        get
        {
            try { return JSONValue.Parse(Body) is JSONValue.Object @object ? @object : new JSONValue.Object([]); }
            catch (System.Text.Json.JsonException) { return new JSONValue.Object([]); }
        }
    }

    /// A form body as name → value.
    public Dictionary<string, string> Form
    {
        get
        {
            var parts = new Dictionary<string, string>();
            foreach (var pair in BodyText.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var equals = pair.IndexOf('=');
                if (equals < 0) continue;
                parts[pair[..equals]] = Uri.UnescapeDataString(pair[(equals + 1)..].Replace('+', ' '));
            }
            return parts;
        }
    }
}

public sealed record SeenReply(int Status = 200, Dictionary<string, string>? Headers = null, string Body = "")
{
    public Dictionary<string, string> Headers { get; init; } = Headers ?? new() { ["content-type"] = "application/json" };
    public static SeenReply Json(int status, string body) => new(status, null, body);
    public static SeenReply Sse(string body) => new(200, new() { ["content-type"] = "text/event-stream" }, body);
}

/// A fake server for tests that need the real wire: requests, headers and bodies are recorded, and answered by a function. Register under any host
/// name; the `HttpClient` or `HTTPTransport` made by `Session()` / `Transport()` reaches only these.
public sealed class RecordingServer
{
    /// Held strongly and never cleaned up: a test server lives as long as the process, which is nothing for a test run.
    private static readonly ConcurrentDictionary<string, RecordingServer> Servers = new();

    public string Host { get; }
    private readonly Func<SeenRequest, int, SeenReply> handler;
    private readonly Lock gate = new();
    private readonly List<SeenRequest> seen = [];

    public RecordingServer(Func<SeenRequest, int, SeenReply> handler, string? host = null)
    {
        Host = host ?? $"rec-{Guid.NewGuid().ToString().ToLowerInvariant()}.test";
        this.handler = handler;
        Servers[Host] = this;
    }

    public RecordingServer(SeenReply reply, string? host = null) : this((_, _) => reply, host) { }

    public Uri BaseURL => new($"https://{Host}");
    public List<SeenRequest> Requests { get { lock (gate) return [.. seen]; } }

    public HttpClient Session() => new(new Handler());

    public HTTPTransport Transport() => new(new Handler());

    private SeenReply Answer(SeenRequest request)
    {
        int index;
        lock (gate)
        {
            seen.Add(request);
            index = seen.Count - 1;
        }
        return handler(request, index);
    }

    private sealed class Handler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri is not { } url || !Servers.TryGetValue(url.Host, out var server))
                throw new HttpRequestException("Couldn't find the host.");
            var headers = new Dictionary<string, string>();
            foreach (var header in request.Headers) headers[header.Key] = string.Join(", ", header.Value);
            byte[] body = [];
            if (request.Content is { } content)
            {
                foreach (var header in content.Headers) headers[header.Key] = string.Join(", ", header.Value);
                body = await content.ReadAsByteArrayAsync(cancellationToken);
            }
            var reply = server.Answer(new SeenRequest(request.Method.Method, url, headers, body));
            var response = new HttpResponseMessage((System.Net.HttpStatusCode)reply.Status) { RequestMessage = request };
            var content2 = new ByteArrayContent(Encoding.UTF8.GetBytes(reply.Body));
            foreach (var header in reply.Headers)
            {
                if (!response.Headers.TryAddWithoutValidation(header.Key, header.Value)) content2.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
            response.Content = content2;
            return response;
        }
    }
}
