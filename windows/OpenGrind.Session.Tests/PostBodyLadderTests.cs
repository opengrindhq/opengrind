using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// A role and level picked from the company's ladder go to the API as a family and a band, so the post joins its What to expect
/// page as it is; typed ones go as words for the review to map.
public class PostBodyLadderTests
{
    public static JSONValue Post(string? family, string? band)
    {
        var experience = new Experience(
            -1, "amazon", DateTimeOffset.FromUnixTimeSeconds(1_790_000_000), "month", DateTimeOffset.UtcNow,
            [new Experience.Round(1, "coding", minutes: 60, notes: null, questions: [])], role: "Software engineer", level: "SDE II")
        {
            Family = family,
            Band = band,
        };
        var body = PostBody.Body(experience, "00000000-0000-4000-8000-000000000000") ?? throw new InvalidOperationException("no body");
        return JSONValue.Parse(body) is JSONValue.Object post ? post : throw new InvalidOperationException("not an object");
    }

    [Fact]
    public void PickedFromTheLadderSendsTheFamilyAndBand()
    {
        var post = Post("swe", "mid");
        Assert.True(post["family"]?.StringValue == "swe" && post["band"]?.StringValue == "mid");
        Assert.True(post["role_text"] is null && post["level_text"] is null);
    }

    [Fact]
    public void TypedSendsTheWords()
    {
        var post = Post(null, null);
        Assert.True(post["role_text"]?.StringValue == "Software engineer" && post["level_text"]?.StringValue == "SDE II");
        Assert.True(post["family"] is null && post["band"] is null);
    }
}
