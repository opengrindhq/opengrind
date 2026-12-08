using System.Text.Json;

namespace OpenGrind.Session.Tests;

/// Account state
public class CommunityStateTests
{
    [Fact]
    public void ReadsTheReviewOfYourPosts()
    {
        var json = """{"since":"2016-09-13","canPost":true,"reason":null,"posts":[{"id":2,"status":"hidden","reason":"Take out the name."},{"id":1,"status":"live","reason":null}]}""";
        var state = JsonSerializer.Deserialize(json, SessionJson.Default.AccountState)!;
        Assert.Equal(["hidden", "live"], state.Posts!.Select(p => p.Status));
        Assert.Equal("Take out the name.", state.Posts!.First().Reason);
    }

    [Fact]
    public void AnOlderServerWithoutPostsStillReads()
    {
        var json = """{"since":"2016-09-13","canPost":false,"trust":0,"reason":"Too new."}""";
        var state = JsonSerializer.Deserialize(json, SessionJson.Default.AccountState)!;
        Assert.Null(state.Posts);
        Assert.Equal("Too new.", state.Reason);
    }
}
