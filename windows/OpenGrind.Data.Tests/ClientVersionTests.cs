namespace OpenGrind.Data.Tests;

/// The servers accept only `<platform>/X.Y.Z`; an untagged build's commit hash must never reach them (the sign-in failure of 21 Nov).
public class ClientVersionTests
{
    [Fact]
    public void ACommitHashGivesTheFallback()
    {
        Assert.Equal("0.1.0", ClientVersion.Clean("79d178a56"));
    }

    [Fact]
    public void AVersionOfThreeNumbersIsKept()
    {
        Assert.Equal("0.3.1", ClientVersion.Clean("0.3.1"));
        Assert.Equal("12.0.104", ClientVersion.Clean("12.0.104"));
    }

    [Fact]
    public void EmptyAndMissingGiveTheFallback()
    {
        Assert.Equal("0.1.0", ClientVersion.Clean(""));
        Assert.Equal("0.1.0", ClientVersion.Clean(null));
    }

    [Fact]
    public void OtherShapesGiveTheFallback()
    {
        Assert.Equal("0.1.0", ClientVersion.Clean("1.2"));
        Assert.Equal("0.1.0", ClientVersion.Clean("1.2.3.4"));
        Assert.Equal("0.1.0", ClientVersion.Clean("1.2.x"));
        Assert.Equal("0.1.0", ClientVersion.Clean("1..3"));
        Assert.Equal("0.1.0", ClientVersion.Clean("0.3.1-5-g79d178a"));
    }
}
