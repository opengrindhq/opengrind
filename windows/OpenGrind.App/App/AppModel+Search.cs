// Ported in part: the box's opening and closing, what its rows open, and the recent places. Missing: the sheets and rooms that keep it
// from opening (none are on Windows yet).
namespace OpenGrind.App;

/// The search box (Ctrl+K) and what its rows do.
public sealed partial class AppModel
{
    private SearchBoxModel? searchBox;
    /// The box over the library, or none.
    public SearchBoxModel? SearchBox
    {
        get => searchBox;
        private set => Set(ref searchBox, value);
    }

    private bool searchFocusPending;
    /// Ctrl+F asked for Explore's search, and no field has the keyboard yet.
    public bool SearchFocusPending
    {
        get => searchFocusPending;
        set => Set(ref searchFocusPending, value);
    }

    /// Over a library page only: never over a room, a System Design board, a setup that is connecting or a sheet.
    public bool CanOpenSearch => Repo is not null && !ShowsRequiredUpdate;

    /// The search box or a sheet is over the page: nothing may open on it.
    public bool IsPageCovered => SearchBox is not null || IsSheetUp;

    /// Whether a menu command may change the page or start something: not under a room or a setup that is connecting, and not under a sheet.
    public bool IsWindowFree => !IsNavigationHeld && !IsSheetUp;

    /// A menu command that changes page.
    public void WhenNoSheetIsUp(Action move)
    {
        if (!IsWindowFree) return;
        move();
    }

    /// Companies is on screen, so Ctrl+F searches its companies rather than Explore's questions.
    public bool SearchesCompanies => CurrentSection == Section.Companies && Path.Count == 0;

    public void OpenSearch()
    {
        if (SearchBox is not null || !CanOpenSearch) return;
        SearchBox = new SearchBoxModel(this);
    }

    public void CloseSearch() => SearchBox = null;

    public void ToggleSearch()
    {
        if (SearchBox is not null) CloseSearch(); else OpenSearch();
    }

    /// Ctrl+F: Explore, with its search field taking the keyboard.
    public void FocusSearch()
    {
        CloseSearch();
        if (CurrentSection != Section.Explore || Path.Count > 0) Go(Section.Explore);
        SearchFocusPending = true;
    }

    /// Return, or a click: the row's page.
    public void Open(SearchHit hit)
    {
        if (hit.Target is SearchHit.TargetType.More more)
        {
            SearchBox?.Expand(more.Group);
            return;
        }
        CloseSearch();
        switch (hit.Target)
        {
            case SearchHit.TargetType.Question q: OpenQuestion(q.Id); break;
            case SearchHit.TargetType.List l: Open(new Route.List(l.Id), Section.Lists); break;
            case SearchHit.TargetType.Company c: OpenCompany(c.Id, section: Section.Companies); break;
        }
    }

    /// Ctrl+Enter: Practice on the question; on a list, on the first question not done yet, with the list to step through. A row with no
    /// Practice opens instead. (`practice(_:)` in Swift: the name is the room's on Windows.)
    public void PracticeHit(SearchHit hit)
    {
        if (!hit.CanPractice) { Open(hit); return; }
        CloseSearch();
        switch (hit.Target)
        {
            case SearchHit.TargetType.Question q: StartSession(q.Id, OpenGrind.Session.SessionKind.Practice); break;
            case SearchHit.TargetType.List l:
                if (List(l.Id) is { } view) StartPractice(DeckIDs(view), ShortName(view), new Route.List(l.Id), Section.Lists);
                break;
            default: Open(hit); break;
        }
    }

    private void StartPractice(List<string> deck, string name, Route route, Section section)
    {
        Open(route, section);
        if (deck.FirstOrDefault(id => IsOpenWork(id) && !IsCard(id)) is not { } first) return;
        OpenQuestion(first, deck, name, showsBar: false);
        StartSession(first, OpenGrind.Session.SessionKind.Practice);
    }

    /// Not done yet, and something can be done with it.
    private bool IsOpenWork(string id) => !IsDone(id) && Entry(id)?.IsPlayable == true;

    // Recent places

    private RecentPlaces recentPlaces = new();

    private void LoadRecentPlaces() => recentPlaces = new RecentPlaces(Defaults.RecentPlaces);

    public void NoteRecentPlace(Route? route)
    {
        if (Options.IsTour || route is null || SearchTarget(route) is not { } target) return;
        recentPlaces.Note(target);
        Defaults.RecentPlaces = recentPlaces.Stored;
        Defaults.Save();
    }

    /// The places that can still be opened, the page on screen left out.
    public List<SearchHit> RecentHits()
    {
        var here = Path.Count > 0 ? SearchTarget(Path[^1]) : null;
        return [.. recentPlaces.Targets.Where(t => t != here).Select(RecentHit).OfType<SearchHit>().Take(6)];
    }

    private SearchHit? RecentHit(SearchHit.TargetType target)
    {
        switch (target)
        {
            case SearchHit.TargetType.Question q:
                if (Entry(q.Id) is not { } entry) return null;
                var opensAPage = entry.Domain is "behavioural" or "fundamentals";
                return new SearchHit($"recent-q-{q.Id}", SearchHit.KindType.Question, target, entry.Title, Difficulty: opensAPage ? null : entry.Difficulty,
                    CanPractice: !opensAPage && entry.IsPlayable && entry.Supports(OpenGrind.Session.SessionKind.Practice));
            case SearchHit.TargetType.List l:
                if (List(l.Id) is not { } view) return null;
                return new SearchHit($"recent-l-{l.Id}", SearchHit.KindType.List, target, view.Name, Detail: Format.Count(QuestionCount(view), "question"),
                    CanPractice: Progress.Goal?.List != l.Id && view.Items.Count > 0);
            case SearchHit.TargetType.Company c:
                var name = CompanyName(c.Id);
                return name.Length == 0 ? null : new SearchHit($"recent-c-{c.Id}", SearchHit.KindType.Company, target, name);
            default:
                return null;
        }
    }
}
