using System.Text;

namespace OpenGrind.Session.Tests;

/// Swift's `StubURLProtocol` (KeysAndModelsTests.swift): canned answers per host, or per host and path, and a record of the paths asked.
/// A host with no stub fails as a host that can't be found.
public static class StubURLProtocol
{
    private sealed class Stub(int status, string body)
    {
        public int Status { get; } = status;
        public string Body { get; } = body;
        public HttpRequestMessage? LastRequest { get; set; }
    }

    private static readonly Lock Gate = new();
    private static readonly Dictionary<string, Stub> Stubs = [];
    private static readonly Dictionary<string, List<string>> Paths = [];

    public static void Register(string host, int status, string body, string? path = null)
    {
        lock (Gate) Stubs[path is null ? host : host + path] = new Stub(status, body);
    }

    public static HttpRequestMessage? LastRequest(string host)
    {
        lock (Gate) return Stubs.GetValueOrDefault(host)?.LastRequest;
    }

    /// The paths requested from `host`, in order.
    public static List<string> RequestedPaths(string host)
    {
        lock (Gate) return Paths.TryGetValue(host, out var paths) ? [.. paths] : [];
    }

    /// A client whose every request goes to the stubs.
    public static HttpClient Session() => new(new Handler());

    private sealed class Handler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var host = request.RequestUri?.Host ?? "";
            var path = request.RequestUri?.AbsolutePath ?? "";
            Stub? stub;
            lock (Gate)
            {
                if (!Paths.TryGetValue(host, out var paths)) Paths[host] = paths = [];
                paths.Add(path);
                var key = Stubs.ContainsKey(host + path) ? host + path : host;
                if (Stubs.TryGetValue(key, out stub)) stub.LastRequest = request;
                if (Stubs.TryGetValue(host, out var hostStub)) hostStub.LastRequest = request;
            }
            if (stub is null) throw new HttpRequestException(HttpRequestError.NameResolutionError, "A server with the specified hostname could not be found.");
            return Task.FromResult(new HttpResponseMessage((System.Net.HttpStatusCode)stub.Status)
            {
                RequestMessage = request,
                Content = new ByteArrayContent(Encoding.UTF8.GetBytes(stub.Body)),
            });
        }
    }
}
