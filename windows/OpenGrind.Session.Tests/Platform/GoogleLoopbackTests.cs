using System.Net.Sockets;
using System.Text;

namespace OpenGrind.Session.Tests;

/// The Windows way back from Google's sign-in page: a Desktop-type client, a loopback address, and the real sockets of this PC.
public class GoogleLoopbackTests
{
    private const string DesktopID = "123456789012-desktopclient00.apps.googleusercontent.com";

    private static async Task<string> Get(int port, string target)
    {
        using var client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", port, TestContext.Current.CancellationToken);
        var stream = client.GetStream();
        await stream.WriteAsync(Encoding.ASCII.GetBytes($"GET {target} HTTP/1.1\r\nHost: 127.0.0.1:{port}\r\nConnection: close\r\n\r\n"));
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync();
    }

    [Fact]
    public async Task TheBrowsersAnswerIsHandedBackAndTheTabIsToldToClose()
    {
        using var loopback = LoopbackRedirect.Start();
        Assert.Equal($"http://127.0.0.1:{loopback.Port}/", loopback.RedirectURI);
        var waiting = loopback.Wait(CancellationToken.None);
        var page = await Get(loopback.Port, "/?state=s1&code=4%2Fabc&scope=openid");
        Assert.StartsWith("HTTP/1.1 200", page);
        Assert.Contains("return to the app", page);
        var answer = await waiting;
        Assert.Equal("127.0.0.1", answer.Host);
        Assert.Equal(loopback.Port, answer.Port);
        Assert.Equal("?state=s1&code=4%2Fabc&scope=openid", answer.Query);
    }

    [Fact]
    public async Task ARequestThatIsNotAnAnswerIsRefusedAndTheWaitGoesOn()
    {
        using var loopback = LoopbackRedirect.Start();
        var waiting = loopback.Wait(CancellationToken.None);
        Assert.StartsWith("HTTP/1.1 404", await Get(loopback.Port, "/favicon.ico"));
        Assert.StartsWith("HTTP/1.1 404", await Get(loopback.Port, "/"));
        Assert.StartsWith("HTTP/1.1 404", await Get(loopback.Port, "/?code=x"));                 // no state
        Assert.StartsWith("HTTP/1.1 404", await Get(loopback.Port, "/other?state=a&code=b"));     // not the root
        Assert.False(waiting.IsCompleted);
        Assert.StartsWith("HTTP/1.1 200", await Get(loopback.Port, "/?state=a&error=access_denied"));
        Assert.Equal("?state=a&error=access_denied", (await waiting).Query);
    }

    [Fact]
    public async Task AClientThatSendsNothingDoesNotHoldTheWaitUp()
    {
        using var loopback = LoopbackRedirect.Start();
        var waiting = loopback.Wait(CancellationToken.None);
        using var silent = new TcpClient();
        await silent.ConnectAsync("127.0.0.1", loopback.Port, TestContext.Current.CancellationToken);
        Assert.StartsWith("HTTP/1.1 200", await Get(loopback.Port, "/?state=a&code=b"));
        Assert.Equal("?state=a&code=b", (await waiting).Query);
    }

    [Fact]
    public async Task CancellingStopsTheWait()
    {
        using var loopback = LoopbackRedirect.Start();
        using var cancel = new CancellationTokenSource();
        var waiting = loopback.Wait(cancel.Token);
        cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting);
    }

    [Fact]
    public async Task DisposingClosesThePort()
    {
        var loopback = LoopbackRedirect.Start();
        var port = loopback.Port;
        loopback.Dispose();
        using var client = new TcpClient();
        await Assert.ThrowsAnyAsync<SocketException>(async () => await client.ConnectAsync("127.0.0.1", port, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("GET /?state=a&code=b HTTP/1.1", true)]
    [InlineData("GET /?code=b&state=a HTTP/1.0", true)]
    [InlineData("GET /?state=a&error=access_denied HTTP/1.1", true)]
    [InlineData("POST /?state=a&code=b HTTP/1.1", false)]
    [InlineData("GET /x?state=a&code=b HTTP/1.1", false)]
    [InlineData("GET http://evil.example/?state=a&code=b HTTP/1.1", false)]
    [InlineData("GET /?state=a HTTP/1.1", false)]
    [InlineData("GET /?code=b HTTP/1.1", false)]
    [InlineData("GET /?state=a&code=b", false)]
    [InlineData("", false)]
    public void OnlyAGetOfTheRootWithAStateAndACodeOrErrorIsAnAnswer(string line, bool answer) =>
        Assert.Equal(answer, LoopbackRedirect.Answer(line, 5000) is not null);

    [Fact]
    public void ADesktopClientSignsInAtTheLoopbackAddressAndOnlyTakesAnswersFromIt()
    {
        var google = GoogleSignIn.Desktop(DesktopID, null)!;
        Assert.True(google.UsesLoopback);
        google = google.WithLoopback("http://127.0.0.1:50321/");
        var attempt = google.Attempt();
        Assert.Contains("redirect_uri=http%3A%2F%2F127.0.0.1%3A50321%2F", attempt.Url.Query);
        Assert.Equal("http://127.0.0.1:50321/", google.RedirectURI);

        Assert.Equal("4/abc", google.Code(new Uri($"http://127.0.0.1:50321/?code=4%2Fabc&state={attempt.State}"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri($"http://127.0.0.1:50322/?code=x&state={attempt.State}"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri($"http://evil.example:50321/?code=x&state={attempt.State}"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri($"com.googleusercontent.apps.123456789012-desktopclient00:/oauthredirect?code=x&state={attempt.State}"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.BadCallback>(() => google.Code(new Uri("http://127.0.0.1:50321/?code=x&state=other"), attempt));
        Assert.Throws<GoogleSignIn.SignInError.Denied>(() => google.Code(new Uri($"http://127.0.0.1:50321/?error=access_denied&state={attempt.State}"), attempt));
    }

    [Fact]
    public async Task TheDesktopClientsSecretGoesToTheTokenAddressOnlyWhenThereIsOne()
    {
        foreach (var secret in new string?[] { "GOCSPX-not-a-real-one", null, "  " })
        {
            var token = new RecordingServer(SeenReply.Json(200, """{"id_token":"the.id.token"}"""), host: "oauth2.googleapis.com");
            var google = GoogleSignIn.Desktop(DesktopID, secret, token.Session())!.WithLoopback("http://127.0.0.1:50321/");
            Assert.Equal("the.id.token", await google.IdToken("4/abc", google.Attempt()));
            var form = Assert.Single(token.Requests).Form;
            Assert.Equal("http://127.0.0.1:50321/", form["redirect_uri"]);
            Assert.Equal(DesktopID, form["client_id"]);
            if (string.IsNullOrWhiteSpace(secret)) Assert.False(form.ContainsKey("client_secret"));
            else Assert.Equal(secret, form["client_secret"]);
        }
    }

    [Fact]
    public void TheMacsClientStillUsesItsSchemeAndHasNoLoopback()
    {
        var google = GoogleSignIn.Of("123456789012-abcdefg1234567.apps.googleusercontent.com")!;
        Assert.False(google.UsesLoopback);
        Assert.Equal("com.googleusercontent.apps.123456789012-abcdefg1234567:/oauthredirect", google.RedirectURI);
    }

    [Fact]
    public void TheDesktopClientIsReadFromTheFileAndTheEnvironmentWinsForDevelopment()
    {
        static byte[]? File(string json) => Encoding.UTF8.GetBytes(json);
        Assert.Null(GoogleDesktopClient.Choose(null, null, null));
        Assert.Null(GoogleDesktopClient.Choose(File("""{"host":"h"}"""), null, null));
        Assert.Null(GoogleDesktopClient.Choose(File("""{"googleDesktopClientId":null,"googleDesktopClientSecret":null}"""), null, null));
        Assert.Null(GoogleDesktopClient.Choose(File("""{"googleDesktopClientId":"  "}"""), "", null));
        Assert.Null(GoogleDesktopClient.Choose(File("not json"), null, null));
        Assert.Equal(new GoogleDesktopClient(DesktopID, null), GoogleDesktopClient.Choose(File($$"""{"googleDesktopClientId":"{{DesktopID}}"}"""), null, null));
        Assert.Equal(new GoogleDesktopClient(DesktopID, "s"), GoogleDesktopClient.Choose(File($$"""{"googleDesktopClientId":"{{DesktopID}}","googleDesktopClientSecret":"s"}"""), null, null));
        Assert.Equal(new GoogleDesktopClient("env-id", "env-s"), GoogleDesktopClient.Choose(File($$"""{"googleDesktopClientId":"{{DesktopID}}","googleDesktopClientSecret":"s"}"""), "env-id", "env-s"));
        Assert.Equal(new GoogleDesktopClient(DesktopID, "env-s"), GoogleDesktopClient.Choose(File($$"""{"googleDesktopClientId":"{{DesktopID}}"}"""), null, "env-s"));
    }
}
