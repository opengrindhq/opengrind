using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;

namespace OpenGrind.App.Tests;

/// A stub API, as the Mac's `FlagStub` behind `URLProtocol`: replies in order, the last one repeating, and a record of each request.
public sealed class FlagStub
{
    public sealed record Reply(int Status, string Body, Dictionary<string, string>? Headers = null, Gate? Hold = null);

    public sealed record Seen(string Method, string Path, string? Authorization, string? Note, string? ClientID);

    private readonly List<Reply> replies;
    private readonly Lock gate = new();
    private readonly List<Seen> seen = [];

    public FlagStub(params Reply[] replies) => this.replies = [.. replies];

    public Uri Base { get; } = new($"https://flag-stub-{Guid.NewGuid():N}.test");

    public List<Seen> Posts
    {
        get { lock (gate) return [.. seen.Where(s => s.Method == "POST")]; }
    }

    /// What each POST said, in order.
    public List<string> Notes => [.. Posts.Select(p => p.Note).OfType<string>()];
    public List<string> ClientIDs => [.. Posts.Select(p => p.ClientID).OfType<string>()];

    public HttpClient Session() => new(new Handler(this));

    private sealed class Handler(FlagStub stub) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string? note = null, clientID = null;
            if (request.Content is { } content)
            {
                try
                {
                    using var json = JsonDocument.Parse(await content.ReadAsByteArrayAsync(cancellationToken));
                    if (json.RootElement.TryGetProperty("note", out var n) && n.ValueKind == JsonValueKind.String) note = n.GetString();
                    if (json.RootElement.TryGetProperty("client_id", out var c) && c.ValueKind == JsonValueKind.String) clientID = c.GetString();
                }
                catch (JsonException) { }
            }
            var auth = request.Headers.TryGetValues("Authorization", out var values) ? values.FirstOrDefault() : null;
            Reply reply;
            lock (stub.gate)
            {
                stub.seen.Add(new Seen(request.Method.Method, request.RequestUri?.AbsolutePath ?? "", auth, note, clientID));
                reply = stub.replies[Math.Min(stub.seen.Count - 1, stub.replies.Count - 1)];
            }
            if (reply.Hold is { } hold) await hold.Wait(cancellationToken);
            var response = new HttpResponseMessage((System.Net.HttpStatusCode)reply.Status)
            {
                RequestMessage = request,
                Content = new ByteArrayContent(Encoding.UTF8.GetBytes(reply.Body)),
            };
            foreach (var (name, value) in reply.Headers ?? []) response.Headers.TryAddWithoutValidation(name, value);
            return response;
        }
    }
}

/// A thread with a synchronization context, as the window's: what the model does after an `await` comes back to it, one thing at a time, as on
/// the Mac's main actor.
public sealed class WindowThread : SynchronizationContext, IDisposable
{
    private readonly BlockingCollection<(SendOrPostCallback Work, object? State)> queue = [];

    public WindowThread()
    {
        new Thread(() =>
        {
            SetSynchronizationContext(this);
            foreach (var (work, state) in queue.GetConsumingEnumerable()) work(state);
        }) { IsBackground = true }.Start();
    }

    public override void Post(SendOrPostCallback d, object? state)
    {
        try { queue.Add((d, state)); } catch (InvalidOperationException) { }
    }

    public void Dispose() => queue.CompleteAdding();

    /// Runs `body` on this thread, and everything it awaits comes back here.
    public Task Run(Func<Task> body)
    {
        var done = new TaskCompletionSource();
        Post(async _ =>
        {
            try { await body(); done.SetResult(); }
            catch (Exception error) { done.SetException(error); }
        }, null);
        return done.Task;
    }
}
