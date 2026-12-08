using System.Net;
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM.Tests;

/// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a machine with
/// every core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
internal static class Hang
{
    public static readonly TimeSpan Limit = TimeSpan.FromSeconds(240);
}

/// One scripted HTTP response.
internal sealed record MockReply
{
    public int Status { get; set; } = 200;
    public Dictionary<string, string> Headers { get; set; } = new() { ["content-type"] = "text/event-stream" };
    public List<byte[]> Chunks { get; set; } = [];
    /// Waited before each chunk.
    public TimeSpan ChunkDelay { get; set; } = TimeSpan.Zero;
    /// Keep the response open after the last chunk until the client cancels.
    public bool HoldOpen { get; set; }
    /// End with this network error instead of finishing normally.
    public Exception? Failure { get; set; }

    public MockReply(
        int status = 200, Dictionary<string, string>? headers = null, List<byte[]>? chunks = null, TimeSpan? chunkDelay = null,
        bool holdOpen = false, Exception? failure = null)
    {
        Status = status;
        if (headers is not null) Headers = headers;
        if (chunks is not null) Chunks = chunks;
        ChunkDelay = chunkDelay ?? TimeSpan.Zero;
        HoldOpen = holdOpen; Failure = failure;
    }

    public static MockReply Json(int status, string body, Dictionary<string, string>? headers = null)
    {
        var all = new Dictionary<string, string> { ["content-type"] = "application/json" };
        foreach (var (name, value) in headers ?? []) all[name] = value;
        return new MockReply(status, all, [Encoding.UTF8.GetBytes(body)]);
    }

    /// An SSE body cut into chunks of the given sizes (cycled), so events, lines, UTF-8
    /// sequences and CRLF pairs are split at awkward places.
    public static MockReply Sse(string text, int[]? chunkSizes = null, TimeSpan? delay = null) =>
        new(chunks: Split(Encoding.UTF8.GetBytes(text), chunkSizes ?? [int.MaxValue]), chunkDelay: delay);

    public static List<byte[]> Split(byte[] data, int[] sizes)
    {
        var chunks = new List<byte[]>();
        var offset = 0;
        var i = 0;
        while (offset < data.Length)
        {
            var size = Math.Min(sizes[i % sizes.Length], data.Length - offset);
            chunks.Add(data[offset..(offset + size)]);
            offset += size;
            i++;
        }
        return chunks;
    }
}

/// A request as the mock server saw it.
internal sealed record RecordedRequest(string Method, Uri Url, Dictionary<string, string> Headers, byte[] Body)
{
    public JSONValue Json
    {
        get
        {
            try
            {
                return JSONValue.Parse(Encoding.UTF8.GetString(Body));
            }
            catch (System.Text.Json.JsonException)
            {
                return JSONValue.NullValue;
            }
        }
    }

    public string? Header(string name) =>
        Headers.FirstOrDefault(pair => string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase)).Value;
}

/// A fake API server reachable only through its own `HTTPTransport`: a handler that answers from the script, so no socket is
/// opened (the Mac's mock is a `URLProtocol`). Each server has a unique host, so tests running in parallel never see each other's
/// traffic.
internal sealed class MockServer
{
    public string Host { get; } = $"mock-{Guid.NewGuid().ToString().ToLowerInvariant()}.test";
    public HTTPTransport Transport { get; }
    private readonly Func<RecordedRequest, int, MockReply> respond;
    private readonly Lock gate = new();
    private readonly List<RecordedRequest> requestList = [];
    private int cancellationCount;

    public Uri BaseURL => new($"https://{Host}");

    public MockServer(Func<RecordedRequest, int, MockReply> respond)
    {
        this.respond = respond;
        Transport = new HTTPTransport(new Handler(this));
    }

    /// Replies in order; the last one repeats.
    public MockServer(List<MockReply> replies) : this((_, index) => replies[Math.Min(index, replies.Count - 1)]) { }

    public List<RecordedRequest> Requests
    {
        get
        {
            lock (gate) return [.. requestList];
        }
    }

    public int Cancellations
    {
        get
        {
            lock (gate) return cancellationCount;
        }
    }

    private MockReply Handle(RecordedRequest request)
    {
        int index;
        lock (gate)
        {
            requestList.Add(request);
            index = requestList.Count - 1;
        }
        return respond(request, index);
    }

    private void NoteCancelled()
    {
        lock (gate) cancellationCount++;
    }

    /// Waits for `condition`; false only when the wait looks hung (`Hang.Limit`).
    public async Task<bool> WaitUntil(Func<MockServer, bool> condition)
    {
        var deadline = DateTime.UtcNow + Hang.Limit;
        while (DateTime.UtcNow < deadline)
        {
            if (condition(this)) return true;
            await Task.Delay(5);
        }
        return condition(this);
    }

    private sealed class Handler(MockServer server) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri!;
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in request.Headers) headers[header.Key] = string.Join(", ", header.Value);
            byte[] body = [];
            if (request.Content is not null)
            {
                foreach (var header in request.Content.Headers) headers[header.Key] = string.Join(", ", header.Value);
                body = await request.Content.ReadAsByteArrayAsync(cancellationToken);
            }
            var reply = server.Handle(new RecordedRequest(request.Method.Method, url, headers, body));
            var content = new StreamContent(new ReplyStream(reply, server));
            var response = new HttpResponseMessage((HttpStatusCode)reply.Status) { Content = content, RequestMessage = request };
            foreach (var (name, value) in reply.Headers)
            {
                if (!response.Headers.TryAddWithoutValidation(name, value)) content.Headers.TryAddWithoutValidation(name, value);
            }
            return response;
        }
    }

    /// The body of a reply: its chunks one read at a time, as the network hands them over.
    private sealed class ReplyStream(MockReply reply, MockServer server) : Stream
    {
        private int next;
        private byte[] rest = [];
        private bool finished;
        private bool disposed;

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (rest.Length == 0)
            {
                if (next < reply.Chunks.Count)
                {
                    if (reply.ChunkDelay > TimeSpan.Zero) await Task.Delay(reply.ChunkDelay, cancellationToken);
                    cancellationToken.ThrowIfCancellationRequested();
                    rest = reply.Chunks[next++];
                    // Once its last chunk is out, a reply that doesn't hold open is delivered: nothing is left to cancel.
                    if (next == reply.Chunks.Count && !reply.HoldOpen) finished = true;
                }
                else
                {
                    if (reply.HoldOpen)
                    {
                        await Task.Delay(Timeout.Infinite, cancellationToken);
                        return 0;
                    }
                    finished = true;
                    if (reply.Failure is { } failure) throw failure;
                    return 0;
                }
            }
            var count = Math.Min(buffer.Length, rest.Length);
            rest.AsMemory(0, count).CopyTo(buffer);
            rest = rest[count..];
            return count;
        }

        public override int Read(byte[] buffer, int offset, int count) =>
            ReadAsync(buffer.AsMemory(offset, count)).AsTask().GetAwaiter().GetResult();

        protected override void Dispose(bool disposing)
        {
            if (disposing && !disposed)
            {
                disposed = true;
                if (!finished) server.NoteCancelled();
            }
            base.Dispose(disposing);
        }

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
