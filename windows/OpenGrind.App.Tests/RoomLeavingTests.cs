using static OpenGrind.App.AppModel;

namespace OpenGrind.App.Tests;

/// Where Back in a room goes, which its link names. The Mac's tests drive the app model; here it is WinUI's, so these test the rule it asks.
public class RoomLeavingTests
{
    private static readonly LibraryPlace Explore = new(Section.Explore);
    private static readonly LibraryPlace List = new(Section.Lists, [new Route.List("hld-core")]);
    private static readonly LibraryPlace TwoSum = new(Section.Explore, [new Route.Question("two-sum")]);
    private static readonly LibraryPlace Design = new(Section.Explore, [new Route.Question("two-sum"), new Route.SystemDesignQuestion("batch-inference")]);

    /// The board's Back said "Two Sum", the page before the question, and went to the question.
    [Fact]
    public void ABoardOpenedOnItsQuestionsPageGoesBackToThatPageNotTheOneBefore()
    {
        var trail = new NavigationTrail();
        trail.Move(Explore, TwoSum);
        trail.Move(TwoSum, Design);
        Assert.Null(trail.RoomOrigin(null, Design));
        Assert.Same(Design, trail.UnderRoom(null, Design));
    }

    [Fact]
    public void ARoomStartedFromAListGoesBackToTheListNotTheQuestionsPage()
    {
        var question = List with { Path = [.. List.Path, new Route.Question("two-sum")] };
        var trail = new NavigationTrail();
        trail.Move(Explore, List);
        trail.Move(List, question);
        Assert.Same(List, trail.UnderRoom(List, question));
    }

    /// A list row's menu opens the question's page first and the room on it, so Back goes to the page.
    [Fact]
    public void ARoomStartedOnAPageOpenedFromAListGoesBackToThePage()
    {
        var question = List with { Path = [.. List.Path, new Route.Question("two-sum")] };
        var trail = new NavigationTrail();
        trail.Move(List, question);
        Assert.Same(question, trail.UnderRoom(null, question));
    }

    [Fact]
    public void APlaceThatIsNoLongerBacksStepIsNotWhereTheRoomCameFrom()
    {
        var trail = new NavigationTrail();
        trail.Move(Explore, TwoSum);
        Assert.Null(trail.RoomOrigin(List, TwoSum));
        // A random question's room opens over the page it was started from, with no question's page under it.
        Assert.Same(Explore, trail.UnderRoom(null, Explore));
        Assert.Null(trail.RoomOrigin(Explore, Explore));
    }
}
