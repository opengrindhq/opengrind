// Ported whole. Under OG_PURE (OpenGrind.App.Tests) all but what is attached to a page (`SolutionRequests`) and the app model's shortcut
// rule is compiled.
#if !OG_PURE
using System.ComponentModel;
using Microsoft.UI.Xaml;
#endif
using OpenGrind.Session;

namespace OpenGrind.App;

/// Opens a question's solution from its page, across the whole window at the place the page kept. The Solution tile, Compare with the
/// solution and the tours all come through here. It can be asked for while the page is still reading the question: it opens once that is read.
public sealed class SolutionOpener(SolutionPlace place) : Observable
{
    /// Where the page's solution stands.
    public abstract record Source
    {
        /// The page is still reading the question.
        public sealed record Reading : Source;
        /// There is none to read.
        public sealed record None : Source;
        public sealed record Ready(PageSolution Solution) : Source;
        /// Held back with the room's answers, so loaded only once it is asked for (Codebase).
        public sealed record HeldBack(Func<Task<PageSolution>> Load) : Source;
        public sealed record Failed(string Message) : Source;
    }

    /// In a page's memo, asks for the solution as the page opens. Read once.
    public const string MemoKey = "opensSolution";

    public SolutionPlace Place { get; } = place;

    private bool isOpening;
    /// Asked for and not open yet.
    public bool IsOpening { get => isOpening; private set => Set(ref isOpening, value); }

    private string? failure;
    /// Why it couldn't be opened the last time it was asked for.
    public string? Failure { get => failure; private set => Set(ref failure, value); }

    /// Asked for on a question that didn't open: it opens once the question is read again.
    private bool waitsForQuestion;

    /// The load under way, by the ask it belongs to: one that was dropped finds another number, or none.
    private object? loading;

    public void Open(Source source, AppModel app)
    {
        // Its shortcut reaches the page under the reader, the search box or a sheet: nothing opens twice, or behind them.
        if (IsOpening || app.FullSolution is not null || app.IsPageCovered) return;
        Failure = null;
        // There already: the tile never turns its spinner.
        if (source is Source.Ready ready)
        {
            waitsForQuestion = false;
            app.FullSolution = ready.Solution;
            return;
        }
        IsOpening = true;
        Proceed(source, app);
    }

    /// The page has read more of the question: a solution already asked for opens now, if it is there.
    public void Proceed(Source source, AppModel app)
    {
        // It is there after all: what went wrong the last time is over.
        if (source is Source.Ready) Failure = null;
        if ((!IsOpening && !waitsForQuestion) || loading is not null) return;
        waitsForQuestion = false;
        switch (source)
        {
            case Source.Reading:
                Failure = null;
                IsOpening = true;
                break;
            case Source.None:
                IsOpening = false;
                break;
            case Source.Failed failed:
                waitsForQuestion = true;
                Failure = failed.Message;
                IsOpening = false;
                break;
            case Source.Ready ready:
                IsOpening = false;
                app.FullSolution = ready.Solution;
                break;
            case Source.HeldBack heldBack:
                _ = Load(heldBack.Load, app);
                break;
        }
    }

    private async Task Load(Func<Task<PageSolution>> load, AppModel app)
    {
        var asked = new object();
        loading = asked;
        PageSolution? solution = null;
        string? problem = null;
        try { solution = await load(); }
        catch (Exception error) { problem = error.Message; }
        // The page was left meanwhile: nothing opens over another one.
        if (loading != asked) return;
        loading = null;
        Failure = problem;
        IsOpening = false;
        if (solution is not null) app.FullSolution = solution;
    }

    /// The page is going, or something came over it: what was asked for is dropped.
    public void Cancel()
    {
        loading = null;
        waitsForQuestion = false;
        IsOpening = false;
    }
}

public static class CatalogEntrySolution
{
    extension(CatalogEntry entry)
    {
        /// Whether its page offers a solution, as far as the lists say, before the question is read. A Codebase question's chapter is held
        /// back, and is written together with its dossier, which its modes do say.
        public bool ListsSolution => entry.IsPlayable && (!entry.IsCodebase || entry.Supports(SessionKind.Interview));
    }
}

#if !OG_PURE
/// What asks a question's page for its solution from elsewhere: the window's Ctrl+R, the memo Compare with the solution leaves, and a
/// tour's request, whose step or Show all is put in the place first.
public static class SolutionRequests
{
    public static void Attach(FrameworkElement page, AppModel app, SolutionOpener opener, Action open)
    {
        void Asked()
        {
            var request = QuestionTabRequest.Shared;
            if (!request.OpensSolution) return;
            if (request.SolutionStep is { } step)
            {
                opener.Place.Step = step;
                opener.Place.ShowsAll = false;
            }
            if (request.ScrollsAllTo is not null) opener.Place.ShowsAll = true;
            open();
        }
        void Requested(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(QuestionTabRequest.OpensSolution)) Asked();
        }
        // A room hides the page without taking it away, and the search box or a sheet comes over it: a solution still loading must not open
        // with them up.
        void Changed(object? sender, PropertyChangedEventArgs e)
        {
            if (!app.CanStartSomethingNew || app.IsPageCovered) opener.Cancel();
        }
        page.Loaded += (_, _) =>
        {
            QuestionTabRequest.Shared.PropertyChanged += Requested;
            app.PropertyChanged += Changed;
            app.SolutionAsked += open;
            if (app.Memo(SolutionOpener.MemoKey) is not null)
            {
                app.SetMemo(SolutionOpener.MemoKey, null);
                open();
            }
            Asked();
        };
        page.Unloaded += (_, _) =>
        {
            QuestionTabRequest.Shared.PropertyChanged -= Requested;
            app.PropertyChanged -= Changed;
            app.SolutionAsked -= open;
            opener.Cancel();
        };
    }
}

public sealed partial class AppModel
{
    /// Ctrl+R on a question's page: the page on screen reads its solution.
    public event Action? SolutionAsked;
    public void AskForPageSolution() => SolutionAsked?.Invoke();

    /// The page on screen has a Solution tile, whose Ctrl+R comes before Random interview's.
    public bool PageReadsSolution => Path.LastOrDefault() switch
    {
        Route.Question question => Entry(question.Id)?.ListsSolution == true,
        Route.SystemDesignQuestion question => SystemDesign.Listing(question.Id)?.HasSolution == true,
        _ => false,
    };
}
#endif
