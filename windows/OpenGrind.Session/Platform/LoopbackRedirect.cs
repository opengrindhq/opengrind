using System.Net;
using System.Net.Sockets;
using System.Text;

namespace OpenGrind.Session;

/// Where a browser sends Google's sign-in answer when the app can't own a scheme: a web server on this PC's loopback address only, on a port Windows picks,
/// that lives for one sign-in (the loopback redirect for desktop apps, RFC 8252 section 7.3). The Mac catches its answer inside the sign-in sheet and has no
/// twin of this. The packaged app can't declare Google's scheme (a manifest scheme name is at most 39 characters, the reversed client id is 85), so Windows
/// uses this with a Desktop-type client.
///
/// Anyone on the PC can connect to the port, so a request counts only if it is a GET for the root with a `state` and a `code` or an `error`; the caller
/// then checks that `state` is its attempt's. A request that isn't that gets a 404 and the wait goes on. Nothing is read beyond the request line and
/// headers, and each connection gets a few seconds, so a stray one can't hold the wait.
public sealed class LoopbackRedirect : IDisposable
{
    private readonly TcpListener listener;
    private readonly CancellationTokenSource stopped = new();
    private readonly TaskCompletionSource<Uri> answer = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private LoopbackRedirect(TcpListener listener)
    {
        this.listener = listener;
        Port = ((IPEndPoint)listener.LocalEndpoint).Port;
        _ = Accept();
    }

    /// Starts listening on `127.0.0.1` at a port Windows picks. Listening before the page opens means a quick answer is never lost.
    public static LoopbackRedirect Start()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start(8);
        return new LoopbackRedirect(listener);
    }

    public int Port { get; }

    /// The address to give Google as `redirect_uri`. An IP address, never `localhost`: another program can make that name mean something else.
    public string RedirectURI => $"http://127.0.0.1:{Port}/";

    /// The address of Google's answer as the browser asked for it, or throws `OperationCanceledException`.
    public async Task<Uri> Wait(CancellationToken cancellationToken)
    {
        using var registration = cancellationToken.Register(() => answer.TrySetCanceled(cancellationToken));
        return await answer.Task.ConfigureAwait(false);
    }

    private async Task Accept()
    {
        try
        {
            while (!stopped.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(stopped.Token).ConfigureAwait(false);
                _ = Serve(client);
            }
        }
        catch (Exception e) when (e is OperationCanceledException or ObjectDisposedException or SocketException) { }
    }

    private async Task Serve(TcpClient client)
    {
        using var _ = client;
        try
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(stopped.Token);
            limit.CancelAfter(TimeSpan.FromSeconds(5));
            var stream = client.GetStream();
            var line = await ReadRequestLine(stream, limit.Token).ConfigureAwait(false);
            var target = Answer(line, Port);
            await Reply(stream, target is null ? 404 : 200, target is null ? "Not found." : Page, limit.Token).ConfigureAwait(false);
            if (target is not null) answer.TrySetResult(target);
        }
        catch (Exception e) when (e is OperationCanceledException or IOException or SocketException or ObjectDisposedException) { }
    }

    /// The request's first line, once the headers have ended (or 16 KB have come, whichever is first).
    private static async Task<string> ReadRequestLine(NetworkStream stream, CancellationToken cancellationToken)
    {
        var buffer = new byte[16 * 1024];
        var length = 0;
        while (length < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(length), cancellationToken).ConfigureAwait(false);
            if (read == 0) break;
            length += read;
            if (Encoding.ASCII.GetString(buffer, 0, length).Contains("\r\n\r\n", StringComparison.Ordinal)) break;
        }
        var text = Encoding.ASCII.GetString(buffer, 0, length);
        var end = text.IndexOf("\r\n", StringComparison.Ordinal);
        return end < 0 ? text : text[..end];
    }

    /// The address a request line asks for, when it is Google's answer: `GET /?state=...&code=... HTTP/1.1`. Null for anything else.
    internal static Uri? Answer(string requestLine, int port)
    {
        var parts = requestLine.Split(' ');
        if (parts.Length != 3 || parts[0] != "GET" || !parts[2].StartsWith("HTTP/1.", StringComparison.Ordinal)) return null;
        var target = parts[1];
        if (!target.StartsWith("/?", StringComparison.Ordinal) || !Uri.TryCreate($"http://127.0.0.1:{port}{target}", UriKind.Absolute, out var uri)) return null;
        var names = uri.Query.TrimStart('?').Split('&').Select(pair => Uri.UnescapeDataString(pair.Split('=')[0])).ToHashSet(StringComparer.Ordinal);
        return names.Contains("state") && (names.Contains("code") || names.Contains("error")) ? uri : null;
    }

    private const string Page =
        "<!doctype html><html><head><meta charset=\"utf-8\"><title>OpenGrind</title>"
        + "<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"></head>"
        + "<body style=\"font-family:system-ui,sans-serif;margin:15vh auto;max-width:28em;padding:0 1.5em;color:#222\">"
        + "<h1 style=\"font-size:1.3em\">Back to OpenGrind</h1><p>You can close this tab and return to the app.</p></body></html>";

    private static async Task Reply(NetworkStream stream, int status, string body, CancellationToken cancellationToken)
    {
        var content = Encoding.UTF8.GetBytes(body);
        var head = $"HTTP/1.1 {status} {(status == 200 ? "OK" : "Not Found")}\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: {content.Length}\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nConnection: close\r\n\r\n";
        await stream.WriteAsync(Encoding.ASCII.GetBytes(head), cancellationToken).ConfigureAwait(false);
        await stream.WriteAsync(content, cancellationToken).ConfigureAwait(false);
        await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    public void Dispose()
    {
        stopped.Cancel();
        listener.Stop();
        answer.TrySetCanceled();
    }
}
