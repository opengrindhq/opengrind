namespace OpenGrind.App.Tests;

/// A view listens to the model only while on screen. A question page's Asked at tab that listened from its constructor was made for a page
/// replaced before it showed, never unloaded, and rebuilt off screen when a kept practice saved a session: the app crashed.
public class WhileShownTests
{
    private sealed class Model : Observable
    {
        public void Change(string name) => Changed(name);
    }

    [Fact]
    public void AViewNeverShownHearsNothing()
    {
        var model = new Model();
        var heard = new List<string?>();
        var listening = new WhileShown(model, (_, e) => heard.Add(e.PropertyName));
        model.Change("Progress");
        Assert.Empty(heard);
        Assert.False(listening.IsListening);
    }

    [Fact]
    public void HearsEachChangeOnceWhileShownAndNothingAfter()
    {
        var model = new Model();
        var heard = new List<string?>();
        var listening = new WhileShown(model, (_, e) => heard.Add(e.PropertyName));
        // Loaded can come twice (a view moved in the tree): it still hears each change once.
        listening.Shown();
        listening.Shown();
        model.Change("Progress");
        Assert.Equal(["Progress"], heard);
        listening.Hidden();
        listening.Hidden();
        model.Change("History");
        Assert.Equal(["Progress"], heard);
        Assert.False(listening.IsListening);
        listening.Shown();
        model.Change("History");
        Assert.Equal(["Progress", "History"], heard);
    }
}
