using System.Text;

namespace OpenGrind.LLM.Tests;

public class SSEParserTests
{
    private static List<SSEParser.Event> Parse(List<byte[]> chunks)
    {
        var parser = new SSEParser();
        var events = chunks.SelectMany(chunk => parser.Feed(chunk)).ToList();
        events.AddRange(parser.Finish());
        return events;
    }

    private const string Stream = "event: a\ndata: {\"t\":\"café ✓\"}\n\n: comment\n\ndata: line1\ndata: line2\n\nevent: b\ndata:no-space\n\n";
    private static readonly List<SSEParser.Event> Expected =
    [
        new("a", "{\"t\":\"café ✓\"}"),
        new(null, "line1\nline2"),
        new("b", "no-space"),
    ];

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    [InlineData("\r")]
    public void EverySplitPointGivesTheSameEvents(string newline)
    {
        var bytes = Encoding.UTF8.GetBytes(Stream.Replace("\n", newline));
        Assert.Equal(Expected, Parse([bytes]));
        Assert.Equal(Expected, Parse(bytes.Select(b => new[] { b }).ToList()));
        for (var cut = 1; cut < bytes.Length; cut++)
        {
            Assert.True(Expected.SequenceEqual(Parse([bytes[..cut], bytes[cut..]])), $"split at {cut}");
        }
    }

    [Fact]
    public void CrAndLfInSeparateChunksAreOneLineEnding()
    {
        var events = Parse([Encoding.UTF8.GetBytes("data: x\r"), Encoding.UTF8.GetBytes("\n\r"), Encoding.UTF8.GetBytes("\ndata: y\r\n\r\n")]);
        Assert.Equal([new SSEParser.Event(null, "x"), new SSEParser.Event(null, "y")], events);
    }

    [Fact]
    public void EventNameResetsAfterDispatchAndEmptyDataIsSkipped()
    {
        var events = Parse([Encoding.UTF8.GetBytes("event: ping\n\nevent: x\ndata: 1\n\ndata: 2\n\n")]);
        Assert.Equal([new SSEParser.Event("x", "1"), new SSEParser.Event(null, "2")], events);
    }

    [Fact]
    public void LeadingByteOrderMarkIsIgnored()
    {
        var events = Parse([[0xEF, 0xBB], [0xBF, .. Encoding.UTF8.GetBytes("data: ok\n\n")]]);
        Assert.Equal([new SSEParser.Event(null, "ok")], events);
    }

    [Fact]
    public void UnterminatedLastEventIsStillDelivered()
    {
        Assert.Equal([new SSEParser.Event(null, "[DONE]")], Parse([Encoding.UTF8.GetBytes("data: [DONE]")]));
    }
}
