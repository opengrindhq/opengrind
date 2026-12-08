namespace OpenGrind.LLM.Tests;

public class ThinkTagFilterTests
{
    private static string Run(List<string> chunks, bool startsInside = false)
    {
        var filter = new ThinkTagFilter(startsInside);
        return string.Concat(chunks.Select(filter.Feed)) + filter.Finish();
    }

    private const string Text = "Hello <think>is the array sorted? </think>\n\nGo ahead and code it.";

    [Fact]
    public void StripsThinkSpansWherverTheChunksSplit()
    {
        const string expected = "Hello Go ahead and code it.";
        Assert.Equal(expected, Run([Text]));
        Assert.Equal(expected, Run(Text.Select(c => c.ToString()).ToList()));
        for (var cut = 1; cut < Text.Length; cut++)
        {
            Assert.True(Run([Text[..cut], Text[cut..]]) == expected, $"split at {cut}");
        }
    }

    [Fact]
    public void NeverEmitsThinkingText()
    {
        var filter = new ThinkTagFilter();
        var emitted = new List<string>();
        foreach (var c in Text) emitted.Add(filter.Feed(c.ToString()));
        Assert.DoesNotContain("sorted", string.Concat(emitted));
        Assert.DoesNotContain("<", string.Concat(emitted));
    }

    [Fact]
    public void OutputThatStartsMidThought()
    {
        Assert.Equal("Any duplicates?", Run(["plan: ask about", " dupes</th", "ink>\nAny duplicates?"], startsInside: true));
    }

    [Fact]
    public void UnclosedThinkSwallowsTheRest()
    {
        Assert.Equal("Okay. ", Run(["Okay. <think>never", " closed"]));
    }

    [Fact]
    public void LookalikesPassThrough()
    {
        Assert.Equal("a < b, <thinking> and <b>", Run(["a < b, <thin", "king> and <b>"]));
        Assert.Equal("ends with <", Run(["ends with <"]));
    }

    [Fact]
    public void SeveralSpans()
    {
        Assert.Equal("One. Two.", Run(["<think>a</think>One. <think>b</think> Two."]));
    }
}
