using System.Net;
using System.Text;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.Session.Tests;

public class RecoveryReportPlatformTests
{
    private sealed class CaptureHandler : HttpMessageHandler
    {
        public string? ClientHeader { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            ClientHeader = request.Headers.TryGetValues("OpenGrind-Client", out var values) ? string.Join(",", values) : null;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"ok":true}""", Encoding.UTF8, "application/json"),
            });
        }
    }

    [Fact]
    public async Task RecoveryReportSendsCurrentPlatformHeader()
    {
        using var handler = new CaptureHandler();
        using var http = new HttpClient(handler);
        var report = new RecoveryReport(new Uri("https://api.example.invalid"), "1.2.3", http);
        await report.Send("user-db");
        var expected = OperatingSystem.IsLinux() ? "linux/1.2.3" : "windows/1.2.3";
        Assert.Equal(expected, handler.ClientHeader);
    }
}
