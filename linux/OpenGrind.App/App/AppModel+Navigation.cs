using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static class SectionWords
{
    public static string Title(this AppModel.Section section) => section switch
    {
        AppModel.Section.Home => "Home",
        AppModel.Section.Explore => "Explore",
        AppModel.Section.Lists => "Lists",
        AppModel.Section.Companies => "Companies",
        AppModel.Section.Feed => "Interview feed",
        AppModel.Section.History => "History",
        AppModel.Section.Settings => "Settings",
        _ => "Share your interview",
    };

    public static string SystemImage(this AppModel.Section section) => section switch
    {
        AppModel.Section.Home => "house",
        AppModel.Section.Explore => "list.bullet.rectangle",
        AppModel.Section.Lists => "square.stack.3d.up",
        AppModel.Section.Companies => "building.2",
        AppModel.Section.Feed => "waveform.path.ecg",
        AppModel.Section.History => "clock.arrow.circlepath",
        AppModel.Section.Settings => "gearshape",
        _ => "plus",
    };

    public static readonly AppModel.Section[] Navigation =
        [AppModel.Section.Home, AppModel.Section.Explore, AppModel.Section.Lists, AppModel.Section.Companies, AppModel.Section.Feed, AppModel.Section.History];
}

public sealed partial class AppModel
{
    private readonly NavigationTrail trail = new();
    private ExploreChoices? exploreAsLeft;

    public bool IsNavigationHeld => !CanStartSomethingNew || Setup?.IsBusy == true;
    public Section? SidebarLit => LitGoal || LitPinnedList is not null ? null : CurrentSection;
    public bool ShowsGoalPage(string listID) => Progress.Goal?.List == listID;
    public bool LitGoal => Path.Count > 0 && Path[^1] is Route.List list && ShowsGoalPage(list.Id);
    public string? LitPinnedList => Path.Count > 0 && Path[^1] is Route.List list && !ShowsGoalPage(list.Id) && SidebarPinnedLists.Any(l => l.Id == list.Id) ? list.Id : null;
    public bool ShowsHome => Progress.Goal is null;
    public Section[] SidebarSections => ShowsHome ? SectionWords.Navigation : [.. SectionWords.Navigation.Where(s => s != Section.Home)];

    public LibraryPlace Place => new(CurrentSection, Path, HistoryPath, settingsPane, pageMemo, CurrentSection == Section.Explore ? ExploreModel?.Choices : exploreAsLeft);

    public bool CanGoBack => trail.Previous is not null || Path.Count > 0 || (CurrentSection == Section.History && HistoryPath.Count > 0);
    public bool CanGoForward => trail.Next is not null;

    public void Go(Section to)
    {
        var there = WithoutHome(new LibraryPlace(to, settingsPane: settingsPane));
        if (there.Section == CurrentSection)
        {
            Navigate(there);
        }
        else
        {
            trail.Clear();
            Arrive(there);
        }
    }

    public void GoPinned(Route route, Section section)
    {
        route = AnsweredPage(route);
        if (Path.LastOrDefault() == route) return;
        var there = new LibraryPlace(section, [route]);
        trail.Clear();
        trail.Move(new LibraryPlace(section), there);
        Arrive(there);
    }

    private LibraryPlace WithoutHome(LibraryPlace place)
    {
        if (place.Section != Section.Home || ShowsHome) return place;
        if (place.Path.Count > 0) return place with { Section = place.Path[0].Home };
        if (Progress.Goal?.List is { } id && !GoalNeedsAList) return new LibraryPlace(Section.Lists, [new Route.List(id)]);
        return new LibraryPlace(Section.Lists);
    }

    public void GoToGoal()
    {
        if (Progress.Goal is null) return;
        if (Progress.Goal.List is { } id && !GoalNeedsAList) GoPinned(new Route.List(id), Section.Lists); else AskForGoalList();
    }

    public void AskForGoalList() => ListSheet = new ListSheet.SetGoal(Progress.Goal?.List);

    public void ShowGoalPage(string? movedFrom)
    {
        if (Progress.Goal?.List is not { } id) return;
        if (movedFrom is not null && movedFrom != id && Path.Count > 0 && Path[^1] is Route.List old && old.Id == movedFrom)
        {
            var there = Place;
            there.Path[^1] = new Route.List(id);
            Arrive(there with { Memo = [] });
        }
        else if (!(Path.Count > 0 && Path[^1] is Route.List here && here.Id == id))
            Open(new Route.List(id));
        SettleHome();
    }

    public void SettleHome()
    {
        if (ShowsHome) return;
        var here = WithoutHome(Place);
        trail.Rewrite(here, WithoutHome);
        if (CurrentSection == Section.Home) Arrive(here);
    }

    public void Show(Section to) => Navigate(new LibraryPlace(to, settingsPane: settingsPane));

    private SettingsPane settingsPane = SettingsPane.Keys;
    public SettingsPane SettingsPane => settingsPane;
    public void ShowSettings(SettingsPane pane) => Navigate(new LibraryPlace(Section.Settings, settingsPane: pane));

    public void Open(Route route, Dictionary<string, string>? memo = null)
    {
        if (route is Route.Question card && IsCard(card.Id)) { OpenCardInExplore(card.Id); return; }
        route = AnsweredPage(route);
        if (Path.LastOrDefault() == route) return;
        if (CurrentSection is Section.Settings or Section.History or Section.Share) Navigate(new LibraryPlace(route.Home, [route], memo: memo));
        else Navigate(new LibraryPlace(CurrentSection, [.. Path, route], memo: memo));
    }

    public void Open(Route route, Section section, Dictionary<string, string>? memo = null)
    {
        if (route is Route.Question card && IsCard(card.Id)) { OpenCardInExplore(card.Id); return; }
        Navigate(new LibraryPlace(section, [AnsweredPage(route)], memo: memo));
    }

    public void OpenCompany(string id, string tab = "What to expect", string? family = null, string? band = null, Section? section = null)
    {
        var isShowing = Path.LastOrDefault() is Route.Company shown && shown.Id == id;
        var memo = new Dictionary<string, string> { ["tab"] = tab };
        if (family is not null) memo["family"] = family;
        if (band is not null) memo["band"] = band;
        if (section is { } other) Open(new Route.Company(id), other, memo); else Open(new Route.Company(id), memo);
        SetMemo("tab", tab);
        SetMemo("family", family);
        SetMemo("band", band);
        SetMemo("kind", null);
        if (isShowing) CompanyLandings += 1;
    }

    public void OpenQuestion(string id, IReadOnlyList<string>? deck = null, string? deckTitle = null, bool showsBar = true, Dictionary<string, int>? places = null)
    {
        if (PageRoute(id) is not { } route) { OpenCardInExplore(id); return; }
        Dictionary<string, string>? memo = null;
        if (deck is not null && deck.Contains(id))
            memo = new Dictionary<string, string> { [QuestionDeck.MemoKey] = KeepDeck(new QuestionDeck(deck.Where(d => !IsCard(d)), id, deckTitle, showsBar, places)) };
        Open(route, memo);
    }

    public void OpenQuestion(string id, string fromList)
    {
        if (Progress.Goal is null && Path.Count > 0 && Path[^1] is Route.List worked && Progress.LastList != worked.Id)
            UpdateProgress(p => p with { LastList = worked.Id });
        if (Progress.Goal?.List == fromList || List(fromList) is not { } view) { OpenQuestion(id); return; }
        OpenQuestion(id, DeckIDs(view), ShortName(view), showsBar: false);
    }

    public List<string> DeckIDs(ListView view)
    {
        var sections = new List<List<string>>();
        var inSection = new Dictionary<string, List<string>>();
        static string KeyOf(List<string> groups) => string.Join('\u0001', groups);
        foreach (var placement in Placements(view))
        {
            var key = KeyOf(placement.Groups);
            if (!inSection.ContainsKey(key)) { sections.Add(placement.Groups); inSection[key] = []; }
            inSection[key].Add(placement.Item.Id);
        }
        return [.. sections.OrderBy(g => g.Count == 0 ? 0 : 1).SelectMany(g => inSection[KeyOf(g)])];
    }

    public Route? PageRoute(string id) => Entry(id)?.Domain switch
    {
        "behavioural" => new Route.Story(id),
        "fundamentals" => null,
        "system-design" => new Route.SystemDesignQuestion(id),
        _ => new Route.Question(id),
    };

    private Route AnsweredPage(Route route) => route is Route.Question q ? PageRoute(q.Id) ?? route : route;

    private readonly List<(string Token, QuestionDeck Deck)> decks = [];

    public QuestionDeck Deck(string id) => Deck(id, Memo(QuestionDeck.MemoKey));

    public QuestionDeck Deck(string id, string? token)
    {
        if (decks.FirstOrDefault(d => d.Token == token).Deck is not { } kept) return new QuestionDeck([], id);
        return new QuestionDeck(kept.Ids, id, kept.Title, kept.ShowsBar, kept.Places, kept.PlaceCount);
    }

    public void StepDeck(string id)
    {
        if (PageRoute(id) is not { } route || Path.LastOrDefault() is not { } top || !top.IsAnsweredPage || top == route) return;
        var there = Place;
        there.Path[^1] = route;
        var kept = there.Memo.Where(m => m.Key == QuestionDeck.MemoKey).ToDictionary(m => m.Key, m => m.Value);
        Arrive(there with { Memo = kept });
    }

    public string KeepDeck(QuestionDeck deck)
    {
        if (decks.FirstOrDefault(d => deck.Equals(d.Deck)).Token is { } same) return same;
        var token = ((decks.Count > 0 && int.TryParse(decks[^1].Token, out var last) ? last : 0) + 1).ToString();
        decks.Add((token, deck));
        if (decks.Count > 32) decks.RemoveRange(0, decks.Count - 32);
        return token;
    }

    public Dictionary<string, string> DeckMemo => pageMemo.Where(m => m.Key == QuestionDeck.MemoKey).ToDictionary(m => m.Key, m => m.Value);

    public void OpenCompanyQuestion(string id, IReadOnlyList<string> among, string title, bool inRound = false)
    {
        if (IsStory(id)) OpenQuestion(id, among.Where(IsStory).ToList(), title);
        else if (inRound) OpenQuestion(id, among, title, showsBar: false);
        else OpenQuestion(id);
    }

    public void Back()
    {
        var here = Place;
        if (trail.StepBack(here) is { } target)
        {
            Arrive(target);
            SettleTrail();
        }
        else if (Path.Count > 0)
        {
            Arrive(here with { Path = [.. here.Path.Take(here.Path.Count - 1)], Memo = [] });
        }
        else if (CurrentSection == Section.History && HistoryPath.Count > 0)
        {
            HistoryPath = [.. HistoryPath.Take(HistoryPath.Count - 1)];
            Changed(nameof(CanGoBack));
        }
    }

    public void Forward()
    {
        if (trail.StepForward(Place) is not { } target) return;
        Arrive(target);
        SettleTrail();
    }

    public void SettleTrail() => trail.Rewrite(Place, place => place);

    internal void Navigate(LibraryPlace there, LibraryPlace? here = null)
    {
        there = WithoutHome(there);
        here ??= Place;
        if (here.IsSame(there)) return;
        RoomStartedFrom = null;
        trail.Move(here, there);
        Arrive(there);
    }

    private void Arrive(LibraryPlace there)
    {
        there = WithoutHome(there);
        SearchBox = null;
        section = there.Section;
        Path = [.. there.Path];
        NoteRecentPlace(there.Top);
        if (there.Section != Section.Explore || there.Path.Count > 0) SearchFocusPending = false;
        if (there.Section == Section.History) HistoryPath = [.. there.Reports];
        if (there.SettingsPane is { } pane) settingsPane = pane;
        pageMemo = new Dictionary<string, string>(there.Memo);
        if (there.Section == Section.Companies && there.Path.Count == 0) CompaniesArrivals += 1;
        exploreAsLeft = there.Section == Section.Explore ? null : there.Explore;
        AfterMemo();
        if (there.Explore is { } saved) ExploreModel?.Restore(saved);
        if (there.Top is Route.Question or Route.SystemDesignQuestion)
            PreloadSpeech(Settings.Interview.Kind, Settings.Interview.Mode.OfferedOrNearest, Settings.Voice);
        Changed(nameof(CurrentSection));
        Changed(nameof(SidebarLit));
        Changed(nameof(Path));
        Changed(nameof(Place));
        Changed(nameof(CanGoBack));
    }

    public string BackTitle
    {
        get
        {
            if (trail.Previous is { } previous) return Title(previous);
            var under = Place;
            if (under.Path.Count > 0) under = under with { Path = [.. under.Path.Take(under.Path.Count - 1)] };
            else under = under with { Reports = [] };
            return Title(under);
        }
    }

    public string? ForwardTitle => trail.Next is { } next ? Title(next) : null;

    public void OpenHistoryPage(HistoryPage page)
    {
        var reports = CurrentSection == Section.History ? [.. HistoryPath] : new List<string>();
        if (reports.LastOrDefault() != page.Token) reports.Add(page.Token);
        Navigate(new LibraryPlace(Section.History, reports: reports));
    }

    public string Title(LibraryPlace place)
    {
        if (place.Top is { } route) return Title(route);
        if (place.Section == Section.History && place.Reports.LastOrDefault() is { } id)
        {
            if (HistoryPage.FromToken(id) is { } page) return page.Title;
            return History.FirstOrDefault(e => e.Id == id) is { } shown ? $"{shown.Problem.Title} {(shown.IsPractice ? "attempt" : shown.IsLearn ? "summary" : "report")}" : "Report";
        }
        if (place.Section == Section.Settings && CurrentSection == Section.Settings && place.SettingsPane is { } pane) return pane.Title;
        if (place.Section == Section.Explore && CurrentSection == Section.Explore && Path.Count == 0 && place.Explore is { } choices) return ExploreListTitle(choices);
        return place.Section.Title();
    }

    public string ExploreListTitle(ExploreChoices choices)
    {
        var search = choices.Search.Trim(' ');
        if (search.Length > 0) return $"\u201c{search}\u201d";
        if (ExploreModel is { } explore)
        {
            if (choices.Track == ExploreModel.ReviewTrack) return "Review";
            if (choices.Category == explore.Category && explore.Tracks.FirstOrDefault(t => t.Id == choices.Track) is { } track) return track.Name;
            if (explore.Categories.FirstOrDefault(c => c.Id == choices.Category) is { } category) return category.Name;
        }
        return Section.Explore.Title();
    }

    private string Title(Route route) => route switch
    {
        Route.Question q => Entry(q.Id)?.Title ?? "Question",
        Route.List l => Progress.Goal is { } goal && goal.List == l.Id ? GoalName(goal) : List(l.Id) is { } view ? ShortName(view) : "List",
        Route.Company c => CompanyName(c.Id),
        Route.Experience e => ExperienceById(e.Id) is { } post ? $"{CompanyName(post.Company)} interview" : "Interview post",
        Route.SystemDesignQuestion s => SystemDesign.Listing(s.Id)?.Title ?? "Question",
        Route.Story s => Entry(s.Id)?.Title ?? "Question",
        _ => "Back",
    };

    public void Forget(Route route) => trail.Remove(route, Place);

    private Dictionary<string, string> pageMemo = [];
    public string? Memo(string key) => pageMemo.GetValueOrDefault(key);

    public void SetMemo(string key, string? value)
    {
        if (value is null) { if (!pageMemo.Remove(key)) return; }
        else pageMemo[key] = value;
        AfterMemo();
    }

    private CompanyBrowse.Choices companiesChoices = new();
    public CompanyBrowse.Choices CompaniesChoices => companiesChoices;
    public int CompaniesArrivals { get; private set; }
    private int companyLandings;
    public int CompanyLandings { get => companyLandings; private set => Set(ref companyLandings, value); }

    private void AfterMemo()
    {
        var card = pageMemo.GetValueOrDefault(OpenCardKey) is { } cardID ? new OpenCard(cardID, pageMemo.GetValueOrDefault(QuestionDeck.MemoKey)) : null;
        if (card != openCard)
        {
            openCard = card;
            Changed(nameof(OpenCardID));
        }
        var choices = CompanyBrowse.Choices.FromMemo(pageMemo.ToDictionary(m => m.Key, string? (m) => m.Value));
        if (choices != companiesChoices)
        {
            companiesChoices = choices;
            Changed(nameof(CompaniesChoices));
        }
    }

    public void ChooseCompanies(Func<CompanyBrowse.Choices, CompanyBrowse.Choices> change)
    {
        var choices = change(companiesChoices);
        foreach (var (key, value) in choices.Memo)
            if (value is null) pageMemo.Remove(key); else pageMemo[key] = value;
        AfterMemo();
    }
}

public static class RouteExtensions
{
    extension(AppModel.Route route)
    {
        public bool IsAnsweredPage => route is AppModel.Route.Question or AppModel.Route.SystemDesignQuestion or AppModel.Route.Story;

        public AppModel.Section Home => route switch
        {
            AppModel.Route.Question or AppModel.Route.SystemDesignQuestion or AppModel.Route.Story => AppModel.Section.Explore,
            AppModel.Route.List => AppModel.Section.Lists,
            AppModel.Route.Company => AppModel.Section.Companies,
            _ => AppModel.Section.Feed,
        };
    }
}
