namespace OpenGrind.Core.Tests;

/// Back and Forward through a room's jumps.
public class CodeNavigationTests
{
    internal static readonly CodePlace A = new("A.java", 10, 4);
    internal static readonly CodePlace B = new("B.java", 3, 0);
    internal static readonly CodePlace C = new("C.java", 7, 2);

    [Fact]
    public void BackAndForwardStepThroughTheJumps()
    {
        var history = new NavigationHistory();
        Assert.True(!history.CanGoBack && !history.CanGoForward);
        history.Jumped(A, B);
        history.Jumped(B, C);
        Assert.Equal(B, history.GoBack(C));
        Assert.Equal(A, history.GoBack(B));
        Assert.Null(history.GoBack(A));
        Assert.Equal(B, history.GoForward(A));
        Assert.Equal(C, history.GoForward(B));
        Assert.Null(history.GoForward(C));
        Assert.True(history.CanGoBack && !history.CanGoForward);
    }

    [Fact]
    public void ANewJumpClearsForward()
    {
        var history = new NavigationHistory();
        history.Jumped(A, B);
        Assert.Equal(A, history.GoBack(B));
        Assert.True(history.CanGoForward);
        history.Jumped(A, C);
        Assert.False(history.CanGoForward);
        Assert.Equal([A], history.Back);
    }

    [Fact]
    public void AJumpToWhereItIsKeepsNothingAndTheSamePlaceIsKeptOnce()
    {
        var history = new NavigationHistory();
        history.Jumped(A, A);
        Assert.False(history.CanGoBack);
        history.Jumped(A, B);
        history.Jumped(A, C);
        Assert.Equal([A], history.Back);
    }

    [Fact]
    public void ItKeepsTheLatestFifty()
    {
        var history = new NavigationHistory();
        for (var line = 1; line <= 60; line++) history.Jumped(new CodePlace("A.java", line, 0), B);
        Assert.Equal(NavigationHistory.Limit, history.Back.Count);
        Assert.True(history.Back[0].Line == 11 && history.Back[^1].Line == 60);
    }

    [Fact]
    public void APlaceKeepsItsNameThroughBackAndForward()
    {
        var history = new NavigationHistory();
        var from = new CodePlace("A.java", 10, 4, "save");
        var to = new CodePlace("B.java", 3, 9, "save");
        history.Jumped(from, to);
        Assert.Equal(from, history.GoBack(to));
        Assert.Equal("save", history.GoForward(from)?.Name);
        history.Renamed("A.java", "Z.java");
        Assert.True(history.Back[0].Name == "save" && history.Back[0].Path == "Z.java");
    }

    [Fact]
    public void ADeletedFileIsForgottenAndARenamedOneFollowed()
    {
        var history = new NavigationHistory();
        history.Jumped(A, B);
        history.Jumped(B, C);
        history.Forget("A.java");
        history.Renamed("B.java", "Booking.java");
        Assert.Equal([new CodePlace("Booking.java", 3, 0)], history.Back);
    }
}
