using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// The Solution tile's one way to the reader: at once, once the question is read, or once a Codebase chapter is loaded.
public sealed class SolutionOpenerTests
{
    private static PageSolution Solution(SolutionPlace place) => new("Two Sum", place);

    [Fact]
    public void ASolutionThatIsThereOpensAtOnce()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var opener = new SolutionOpener(new SolutionPlace());
        var changes = 0;
        opener.PropertyChanged += (_, _) => changes++;
        opener.Open(new SolutionOpener.Source.Ready(Solution(opener.Place)), app);
        Assert.Same(opener.Place, app.FullSolution?.Place);
        Assert.False(opener.IsOpening);
        // The tile isn't drawn again under the press, so it keeps the keyboard.
        Assert.Equal(0, changes);
        // Its shortcut reaches the page under the reader too: nothing opens twice.
        var open = app.FullSolution;
        opener.Open(new SolutionOpener.Source.Ready(Solution(opener.Place)), app);
        Assert.Same(open, app.FullSolution);
    }

    [Fact]
    public void AskedForBeforeTheQuestionIsReadItOpensOnceItIs()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var opener = new SolutionOpener(new SolutionPlace());
        var ready = new SolutionOpener.Source.Ready(Solution(opener.Place));
        opener.Proceed(ready, app);
        Assert.Null(app.FullSolution);
        opener.Open(new SolutionOpener.Source.Reading(), app);
        Assert.True(opener.IsOpening);
        Assert.Null(app.FullSolution);
        opener.Proceed(ready, app);
        Assert.NotNull(app.FullSolution);
        Assert.False(opener.IsOpening);
    }

    [Fact]
    public void AQuestionWithNoneOpensNothing()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var opener = new SolutionOpener(new SolutionPlace());
        opener.Open(new SolutionOpener.Source.None(), app);
        Assert.Null(app.FullSolution);
        Assert.False(opener.IsOpening);
        Assert.Null(opener.Failure);
    }

    [Fact]
    public async Task AHeldBackSolutionIsLoadedOnceWhenItIsAskedFor()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var opener = new SolutionOpener(new SolutionPlace());
        var gate = new Gate();
        var loads = new Count();
        var source = new SolutionOpener.Source.HeldBack(async () =>
        {
            loads.Add();
            await gate.Wait();
            return Solution(opener.Place);
        });
        opener.Open(source, app);
        opener.Open(source, app);
        opener.Proceed(source, app);
        Assert.True(opener.IsOpening);
        Assert.Null(app.FullSolution);
        gate.Open();
        await Wait.Eventually(() => app.FullSolution is not null, "the chapter opens");
        Assert.False(opener.IsOpening);
        Assert.Equal(1, loads.Value);
    }

    [Fact]
    public async Task OneThatCannotBeLoadedSaysWhyAndCanBeAskedForAgain()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var opener = new SolutionOpener(new SolutionPlace());
        opener.Open(new SolutionOpener.Source.HeldBack(() => Task.FromException<PageSolution>(new InvalidOperationException("You're offline."))), app);
        await Wait.Eventually(() => opener is { Failure: not null, IsOpening: false }, "the load failed");
        Assert.Equal("You're offline.", opener.Failure);
        Assert.Null(app.FullSolution);
        opener.Open(new SolutionOpener.Source.Ready(Solution(opener.Place)), app);
        Assert.Null(opener.Failure);
        Assert.NotNull(app.FullSolution);
    }

    [Fact]
    public void AFailureGoesOnceTheQuestionIsRead()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var opener = new SolutionOpener(new SolutionPlace());
        opener.Open(new SolutionOpener.Source.Failed("It couldn't be read."), app);
        Assert.Equal("It couldn't be read.", opener.Failure);
        Assert.False(opener.IsOpening);
        // Nothing is asked for any more: the question being there is enough.
        opener.Cancel();
        opener.Proceed(new SolutionOpener.Source.Ready(Solution(opener.Place)), app);
        Assert.Null(opener.Failure);
        Assert.Null(app.FullSolution);
    }

    [Fact]
    public void ASolutionAskedForOnAQuestionThatFailedOpensOnceItIsReadAgain()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var opener = new SolutionOpener(new SolutionPlace());
        opener.Open(new SolutionOpener.Source.Reading(), app);
        opener.Proceed(new SolutionOpener.Source.Failed("You're offline."), app);
        Assert.Equal("You're offline.", opener.Failure);
        Assert.False(opener.IsOpening);
        // Try again turns the tile's spinner.
        opener.Proceed(new SolutionOpener.Source.Reading(), app);
        Assert.Null(opener.Failure);
        Assert.True(opener.IsOpening);
        opener.Proceed(new SolutionOpener.Source.Ready(Solution(opener.Place)), app);
        Assert.NotNull(app.FullSolution);
        Assert.False(opener.IsOpening);
    }

    [Fact]
    public void NothingOpensBehindTheSearchBoxOrASheet()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path) { IsPageCovered = true };
        var opener = new SolutionOpener(new SolutionPlace());
        var ready = new SolutionOpener.Source.Ready(Solution(opener.Place));
        opener.Open(ready, app);
        Assert.Null(app.FullSolution);
        Assert.False(opener.IsOpening);
        app.IsPageCovered = false;
        opener.Open(ready, app);
        Assert.NotNull(app.FullSolution);
    }

    [Fact]
    public async Task LeavingThePageDropsWhatWasAskedFor()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var opener = new SolutionOpener(new SolutionPlace());
        var asked = new TaskCompletionSource<PageSolution>();
        opener.Open(new SolutionOpener.Source.HeldBack(() => asked.Task), app);
        opener.Cancel();
        // What waits on the load runs before this returns.
        asked.SetResult(Solution(opener.Place));
        await asked.Task;
        Assert.Null(app.FullSolution);
        Assert.False(opener.IsOpening);
    }

    [Fact]
    public void ThePlaceSaysWhereToContinue()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        List<ChapterStep> steps = [new(0, "The question", ""), new(1, "Hints", ""), new(2, "Lookup", "", Badge: "4"), new(3, "Numbers", "", Badge: "")];
        string? Resumes(int? step, bool all = false)
        {
            var place = new SolutionPlace { Step = step, ShowsAll = all };
            place.Keep(app, steps);
            return place.ResumesAt;
        }
        Assert.Null(Resumes(null));
        Assert.Null(Resumes(0));
        Assert.Equal("1", Resumes(1));
        Assert.Equal("4", Resumes(2));
        Assert.Equal("", Resumes(3));
        Assert.Null(Resumes(2, all: true));
        Assert.Null(Resumes(9));

        // The page's own place is kept, so coming Back to it still offers to continue.
        var kept = new SolutionPlace(app) { Step = 2 };
        kept.Keep(app, steps);
        Assert.Equal("4", new SolutionPlace(app).ResumesAt);
        Assert.Equal(2, new SolutionPlace(app).Step);
    }

    [Fact]
    public void AStepReadInOneFormatIsNotOfferedInAnother()
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var place = new SolutionPlace(app) { Step = 2 };
        place.Keep(app, [new(0, "", ""), new(1, "", ""), new(2, "", "")], "machine-coding");
        Assert.Equal("2", place.Resumes("machine-coding"));

        // Practice was started in another format: the page offers nothing, and the solution opens at its first step.
        var again = new SolutionPlace(app);
        Assert.Null(again.Resumes("implementation"));
        // Back in the format it was read in, it is offered again.
        Assert.Equal("2", again.Resumes("machine-coding"));
        again.StartAgain("machine-coding");
        Assert.Equal(2, again.Step);
        again.StartAgain("implementation");
        Assert.Null(again.Step);
    }

    [Fact]
    public void WhichQuestionsOfferOneBeforeTheyAreRead()
    {
        CatalogEntry Entry(HashSet<SessionKind> modes, string domain = "dsa", string status = "verified") =>
            new("pair", "Pair", Difficulty.Easy, [], status: status, modes: modes, domain: domain);
        Assert.True(Entry([SessionKind.Practice]).ListsSolution);
        Assert.True(Entry([SessionKind.Practice, SessionKind.Interview], "codebase").ListsSolution);
        Assert.False(Entry([SessionKind.Practice], "codebase").ListsSolution);
        Assert.False(Entry([SessionKind.Practice], status: "reported").ListsSolution);
    }
}
