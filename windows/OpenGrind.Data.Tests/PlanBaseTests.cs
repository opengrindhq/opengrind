using System.Text;
using System.Text.Json;

namespace OpenGrind.Data.Tests;

/// `planBase` in the signed pointer's payload: optional, https only, and never a reason to refuse a pointer.
public class PlanBaseTests
{
    private static PointerPayload Payload(string extra)
    {
        var json = """
            {"schema":1,"seq":3,"data":"2026-11-17T00:00:00Z","expires":"2026-12-01T00:00:00Z","apps":{"mac":{"min":"1.0.0","latest":"1.0.0"}},
             "apiBase":"https://api.example.invalid","shardBase":"https://files.example.invalid","shards":{}
            """ + extra + "}";
        return JsonSerializer.Deserialize(Encoding.UTF8.GetBytes(json), DataJson.Default.PointerPayload)!;
    }

    [Fact]
    public void WithoutOneThereIsNoPlan()
    {
        var payload = Payload("");
        Assert.Null(payload.PlanBase);
        Assert.Null(payload.PlanURL);
    }

    [Fact]
    public void AnHttpsAddressIsTheAppsPlan()
    {
        var payload = Payload(",\"planBase\":\"https://plan.example.invalid\"");
        Assert.Equal(new Uri("https://plan.example.invalid"), payload.PlanURL);
    }

    [Fact]
    public void AnythingElseIsNoPlanAndNotAnError()
    {
        foreach (var @base in new[] { "http://plan.example.invalid", "plan.example.invalid", "https://", "" })
        {
            var payload = Payload($",\"planBase\":\"{@base}\"");
            Assert.True(payload.PlanURL is null, @base);
            Assert.Equal("https://api.example.invalid", payload.ApiBase);
        }
    }
}
