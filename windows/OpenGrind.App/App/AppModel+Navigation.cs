// Ported in part: going to a section, opening a page, Back and Forward over the trail of places, what a page keeps (its memo), what the sidebar
// lights and its rows, Home under a goal, the Goal page and pinned lists, and the decks a page steps through. Missing: pinned companies, the
// room's way out and the rest of AppModel+Navigation.swift.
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

    /// The sidebar's navigation rows, in order (Settings sits at the bottom).
    public static readonly AppModel.Section[] Navigation =
        [AppModel.Section.Home, AppModel.Section.Explore, AppModel.Section.Lists, AppModel.Section.Companies, AppModel.Section.Feed, AppModel.Section.History];
}

public sealed partial class AppModel
{
    /// Where Back and Forward go.
    private readonly NavigationTrail trail = new();
    /// Explore's list as the place left Explore; a place not in Explore carries it, so Back to Explore finds the list as it was.
    private ExploreChoices? exploreAsLeft;

    /// A room or a System Design board covers the library, or the start sheet is connecting: Back and Forward wait.
    public bool IsNavigationHeld => !CanStartSomethingNew || Setup?.IsBusy == true;

    /// What the sidebar shows as where you are: the section, or nothing when the goal's tile or a pinned list is lit instead.
    public Section? SidebarLit => LitGoal || LitPinnedList is not null ? null : CurrentSection;

    /// Whether the Goal page is on screen: a list's route draws it whenever the list is the goal's, even once the list itself is gone.
    public bool ShowsGoalPage(string listID) => Progress.Goal?.List == listID;

    /// The Goal page is the page on screen.
    public bool LitGoal => Path.Count > 0 && Path[^1] is Route.List list && ShowsGoalPage(list.Id);

    /// The pinned list on screen, which the sidebar lights; null when the page isn't one the sidebar lists.
    public string? LitPinnedList => Path.Count > 0 && Path[^1] is Route.List list && !ShowsGoalPage(list.Id) && SidebarPinnedLists.Any(l => l.Id == list.Id) ? list.Id : null;

    /// Home is for someone with no goal yet. With one, the goal's tile takes Home's place at the top of the sidebar and the Goal
    /// page is where the app starts.
    public bool ShowsHome => Progress.Goal is null;

    /// The sidebar's place rows: Home only while there is no goal.
    public Section[] SidebarSections => ShowsHome ? SectionWords.Navigation : [.. SectionWords.Navigation.Where(s => s != Section.Home)];

    /// The place on screen, with what its page has chosen so far.
    public LibraryPlace Place => new(CurrentSection, Path, HistoryPath, settingsPane, pageMemo, CurrentSection == Section.Explore ? ExploreModel?.Choices : exploreAsLeft);

    public bool CanGoBack => trail.Previous is not null || Path.Count > 0 || (CurrentSection == Section.History && HistoryPath.Count > 0);
    public bool CanGoForward => trail.Next is not null;

    /// The sidebar. Another section is a fresh start: its first page, and a new trail. The section on screen goes back to its first page like
    /// any other move, so Back still returns to the page you just left.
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

    /// A row of the sidebar that opens something pinned there. It starts a new trail, as the sidebar's other rows do, whose one step is the
    /// section the page lives in: Back says that section, wherever you clicked it from, and Forward undoes the Back. The row is lit whenever its
    /// page is on screen, in whatever section, and clicking a lit row keeps the page, its choices and its trail as they are.
    public void GoPinned(Route route, Section section)
    {
        route = AnsweredPage(route);
        if (Path.LastOrDefault() == route) return;
        var there = new LibraryPlace(section, [route]);
        trail.Clear();
        trail.Move(new LibraryPlace(section), there);
        Arrive(there);
    }

    /// Where a place on Home goes while there is a goal: Home's first page is the Goal page, or Lists for a goal that has no page, and a page
    /// pushed on Home moves to the section it belongs to. Any other place is itself.
    private LibraryPlace WithoutHome(LibraryPlace place)
    {
        if (place.Section != Section.Home || ShowsHome) return place;
        if (place.Path.Count > 0) return place with { Section = place.Path[0].Home };
        if (Progress.Goal?.List is { } id && !GoalNeedsAList) return new LibraryPlace(Section.Lists, [new Route.List(id)]);
        return new LibraryPlace(Section.Lists);
    }

    /// The sidebar's goal tile: the Goal page, a fresh trail as the sidebar's rows start. A goal with no list, or whose list is gone, asks for one,
    /// as Home's banner does: its page would only ask the same.
    public void GoToGoal()
    {
        if (Progress.Goal is null) return;
        if (Progress.Goal.List is { } id && !GoalNeedsAList) GoPinned(new Route.List(id), Section.Lists); else AskForGoalList();
    }

    /// The goal sheet for a goal with no list, or whose list is gone. It opens on the goal, so its name and date are kept when a list is chosen.
    public void AskForGoalList() => ListSheet = new ListSheet.SetGoal(Progress.Goal?.List);

    /// After a goal is set: its page. A goal moved off the list on screen takes that page's place, so Back still goes where it went and never
    /// back to a list that has stopped being the goal. A goal with no list has no page.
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

    /// After a goal appears, however it came (set here, at launch): nothing on screen or on the trail is Home any more.
    public void SettleHome()
    {
        if (ShowsHome) return;
        var here = WithoutHome(Place);
        trail.Rewrite(here, WithoutHome);
        if (CurrentSection == Section.Home) Arrive(here);
    }

    /// A link to a section's first page (Share your interview, Open the feed, a category on Home), recording where the person was.
    public void Show(Section to) => Navigate(new LibraryPlace(to, settingsPane: settingsPane));

    // Settings

    /// The pane Settings is on, or was last on: the sidebar's Settings goes back to it. It is part of the place, so Back and Forward step over
    /// the panes.
    private SettingsPane settingsPane = SettingsPane.Keys;

    /// The Settings pane on screen.
    public SettingsPane SettingsPane => settingsPane;

    /// A Settings pane from elsewhere (the setup's "Open Settings", a pane's own list).
    public void ShowSettings(SettingsPane pane) => Navigate(new LibraryPlace(Section.Settings, settingsPane: pane));

    /// A page on top of the one on screen. In Settings, History and Share, which hold no pages of their own, the page opens in the section it
    /// belongs to. A question asked for as a question opens on its category's own page.
    public void Open(Route route)
    {
        if (route is Route.Question card && IsCard(card.Id)) { OpenCardInExplore(card.Id); return; }
        route = AnsweredPage(route);
        if (Path.LastOrDefault() == route) return;
        if (CurrentSection is Section.Settings or Section.History or Section.Share) Navigate(new LibraryPlace(route.Home, [route]));
        else Navigate(new LibraryPlace(CurrentSection, [.. Path, route]));
    }

    /// A page opened on its own in another section: a company from Home, a search result.
    public void Open(Route route, Section section)
    {
        if (route is Route.Question card && IsCard(card.Id)) { OpenCardInExplore(card.Id); return; }
        Navigate(new LibraryPlace(section, [AnsweredPage(route)]));
    }

    /// A company's page at a tab, role and level. `section` is for a page opened on its own in another section.
    public void OpenCompany(string id, string tab = "What to expect", string? family = null, string? band = null, Section? section = null)
    {
        if (section is { } other) Open(new Route.Company(id), other); else Open(new Route.Company(id));
        SetMemo("tab", tab);
        SetMemo("family", family);
        SetMemo("band", band);
        SetMemo("kind", null);
        // The page is made as soon as the place changes, before the lines above set its memo (the Mac's view is made after this returns), so
        // a page just opened reads its tab, role and level again too, as one already showing does.
        CompanyLandings += 1;
    }

    // Questions

    /// The one way to open a question, wherever it is listed: it lands on its category's own page (`PageRoute`), and a card, which has none, in
    /// Explore's panel. `deck` is what the page then steps through: a round's questions, with `deckTitle` naming the round. A card can't be
    /// stepped to from a page, so it isn't in one. With `showsBar` false the page itself looks as usual, and only a finished practice steps on
    /// through the deck. `places` are the numbers a list with no sections shows on its rows.
    public void OpenQuestion(string id, IReadOnlyList<string>? deck = null, string? deckTitle = null, bool showsBar = true, Dictionary<string, int>? places = null)
    {
        if (PageRoute(id) is not { } route) { OpenCardInExplore(id); return; }
        Open(route);
        if (deck is not null && deck.Contains(id) && Path.LastOrDefault() == route)
            SetMemo(QuestionDeck.MemoKey, KeepDeck(new QuestionDeck(deck.Where(d => !IsCard(d)), id, deckTitle, showsBar, places)));
        RowClick.Note();
    }

    /// A question opened from a list's row. A goal's list has no order, so nothing steps on from it. The list is the one you are
    /// working in, so it is what Continue walks when there is no goal.
    public void OpenQuestion(string id, string fromList)
    {
        if (Progress.Goal is null && Path.Count > 0 && Path[^1] is Route.List worked && Progress.LastList != worked.Id)
            UpdateProgress(p => p with { LastList = worked.Id });
        if (Progress.Goal?.List == fromList || List(fromList) is not { } view) { OpenQuestion(id); return; }
        OpenQuestion(id, DeckIDs(view), ShortName(view), showsBar: false);
    }

    /// A list's questions in the order its page shows them: those outside any section, then section by section.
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

    /// The page a question is answered on: a story's, a System Design question's, or a question's. Null for a card, which has no page and
    /// opens in a panel. The catalog decides, so every list that shows a question agrees.
    public Route? PageRoute(string id) => Entry(id)?.Domain switch
    {
        "behavioural" => new Route.Story(id),
        "fundamentals" => null,
        "system-design" => new Route.SystemDesignQuestion(id),
        _ => new Route.Question(id),
    };

    /// A question page asked for by id: its category's own page.
    private Route AnsweredPage(Route route) => route is Route.Question q ? PageRoute(q.Id) ?? route : route;

    // A question picked at random

    /// Home's Random question: any of the round's you haven't done. Its page offers another beside Back.
    public void OpenRandomQuestion(HomeFile.Round round)
    {
        if (RandomQuestion(round) is not { } id) return;
        // A card opens in Explore's panel, which has no row for another.
        if (PageRoute(id) is not { } route) { OpenCardInExplore(id); return; }
        // The page reads its memo as it is made, so the round goes with the place.
        Navigate(new LibraryPlace(CurrentSection, [.. Path, route], memo: new() { [RandomMemoKey] = round.Id }));
    }

    public const string RandomMemoKey = "random";

    /// The round the question on screen was picked from at random; null for one opened any other way.
    public HomeFile.Round? RandomRound => Path.LastOrDefault()?.IsAnsweredPage == true && Memo(RandomMemoKey) is { } id ? HomeFile.Shared.RoundOf(id) : null;

    /// Another random question: it takes this one's place, so Back still goes to the tab the first was picked on.
    public void OpenAnotherRandomQuestion()
    {
        if (RandomRound is not { } round || RandomQuestion(round) is not { } id || PageRoute(id) is not { } route || route == Path.LastOrDefault()) return;
        var there = Place;
        there.Path[^1] = route;
        Arrive(there with { Memo = new() { [RandomMemoKey] = round.Id } });
    }

    private string? RandomQuestion(HomeFile.Round round) =>
        Repo is { } repo ? HomeFile.Random(repo.RandomPool(round), IsDone, Path.LastOrDefault()?.AnsweredQuestion) : null;

    /// Everything of a round, in Explore: Home's See all and its last line.
    public void Explore(HomeFile.Round round)
    {
        ExploreScreenModel().Show(round);
        Show(Section.Explore);
    }

    // Decks

    /// The decks kept for pages' memos, by token.
    private readonly List<(string Token, QuestionDeck Deck)> decks = [];

    /// The questions the page on screen steps through; the question alone when none was given or its list is gone.
    public QuestionDeck Deck(string id) => Deck(id, Memo(QuestionDeck.MemoKey));

    public QuestionDeck Deck(string id, string? token)
    {
        if (decks.FirstOrDefault(d => d.Token == token).Deck is not { } kept) return new QuestionDeck([], id);
        return new QuestionDeck(kept.Ids, id, kept.Title, kept.ShowsBar, kept.Places, kept.PlaceCount);
    }

    /// Previous and Next: the question on top changes in place, so Back still returns to where the deck was opened. The new question starts on
    /// its first tab, solutions hidden.
    public void StepDeck(string id)
    {
        if (PageRoute(id) is not { } route || Path.LastOrDefault() is not { } top || !top.IsAnsweredPage || top == route) return;
        var there = Place;
        there.Path[^1] = route;
        var kept = there.Memo.Where(m => m.Key == QuestionDeck.MemoKey).ToDictionary(m => m.Key, m => m.Value);
        Arrive(there with { Memo = kept });
    }

    /// Keeps a deck and returns its token. The last few dozen are kept: enough for every page on the trail; an older one shows its question alone.
    public string KeepDeck(QuestionDeck deck)
    {
        if (decks.FirstOrDefault(d => deck.Equals(d.Deck)).Token is { } same) return same;
        var token = ((decks.Count > 0 && int.TryParse(decks[^1].Token, out var last) ? last : 0) + 1).ToString();
        decks.Add((token, deck));
        if (decks.Count > 32) decks.RemoveRange(0, decks.Count - 32);
        return token;
    }

    /// What a page on top of a question keeps of it: the deck, so a setup, a room and its report come back to the question with Previous and
    /// Next still there.
    public Dictionary<string, string> DeckMemo => pageMemo.Where(m => m.Key == QuestionDeck.MemoKey).ToDictionary(m => m.Key, m => m.Value);

    /// A question opened from a round of a company's page, which the page then steps on from. A story steps through the stories listed with it,
    /// as from any list. Any other question in a round keeps the round for a finished practice, and shows no bar.
    public void OpenCompanyQuestion(string id, IReadOnlyList<string> among, string title, bool inRound = false)
    {
        if (IsStory(id)) OpenQuestion(id, among.Where(IsStory).ToList(), title);
        else if (inRound) OpenQuestion(id, among, title, showsBar: false);
        else OpenQuestion(id);
    }

    /// Back (Ctrl+[): to the place recorded last, or, with no trail (a tour that set the path), to the page under the one on screen.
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

    /// Forward (Ctrl+]): undoes a Back.
    public void Forward()
    {
        if (trail.StepForward(Place) is not { } target) return;
        Arrive(target);
        SettleTrail();
    }

    /// A place can arrive as less than it was; then a step either way could land on the page now on screen, and is dropped.
    public void SettleTrail() => trail.Rewrite(Place, place => place);

    /// Records where the person is and goes to `there` with nothing chosen on it yet (or what `there` carries). `here` is for a move that has
    /// already changed what `Place` would say.
    internal void Navigate(LibraryPlace there, LibraryPlace? here = null)
    {
        there = WithoutHome(there);
        here ??= Place;
        if (here.IsSame(there)) return;
        // A link that opens the app with a goal set comes before Home has given way to the goal's page: Back goes there, and says so.
        if (WithoutHome(here) is var left && !left.IsSame(there)) here = left;
        // A move of the person's own: a room started from now on was started from where they are.
        RoomStartedFrom = null;
        trail.Move(here, there);
        Arrive(there);
    }

    /// Puts a place on screen: the section, the pages on it and what they chose.
    private void Arrive(LibraryPlace there)
    {
        there = WithoutHome(there);
        // The start sheet is for the page under it: any move away gives it up, so its room can't open over the page you chose.
        if (Setup is not null) ReplaceSetup(null);
        SearchBox = null;
        // A link's note is about the page it opened; a link that opens another sets its own after this.
        LinkNote = null;
        section = there.Section;
        Path = [.. there.Path];
        NoteRecentPlace(there.Top);
        // Ctrl+F's request is for Explore's list; any other page drops it.
        if (there.Section != Section.Explore || there.Path.Count > 0) SearchFocusPending = false;
        if (there.Section == Section.History) HistoryPath = [.. there.Reports];
        if (there.SettingsPane is { } pane) settingsPane = pane;
        pageMemo = new Dictionary<string, string>(there.Memo);
        if (there.Section == Section.Companies && there.Path.Count == 0) CompaniesArrivals += 1;
        exploreAsLeft = there.Section == Section.Explore ? null : there.Explore;
        AfterMemo();
        // After the memo: putting the list back settles the card this place has open.
        if (there.Explore is { } saved) ExploreModel?.Restore(saved);
        // A voice session started from this page finds the speech models loaded, as a start sheet would.
        if (there.Top is Route.Question or Route.SystemDesignQuestion)
            PreloadSpeech(Settings.Interview.Kind, Settings.Interview.Mode.OfferedOrNearest, Settings.Voice);
        Changed(nameof(CurrentSection));
        Changed(nameof(SidebarLit));
        Changed(nameof(Path));
        Changed(nameof(Place));
        Changed(nameof(CanGoBack));
    }

    /// The name of the place Back goes to, for the back button.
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

    /// A History page that isn't one session's (Your progress, an online assessment's), on top of where History stands.
    public void OpenHistoryPage(HistoryPage page)
    {
        var reports = CurrentSection == Section.History ? [.. HistoryPath] : new List<string>();
        if (reports.LastOrDefault() != page.Token) reports.Add(page.Token);
        Navigate(new LibraryPlace(Section.History, reports: reports));
    }

    /// What a place is called: its page on top, the report open in History, or the section.
    public string Title(LibraryPlace place)
    {
        if (place.Top is { } route) return Title(route);
        if (place.Section == Section.History && place.Reports.LastOrDefault() is { } id)
        {
            if (HistoryPage.FromToken(id) is { } page) return page.Title;
            // A Learn session's write-up is a summary and a practice's an attempt, as History's own buttons call them.
            return History.FirstOrDefault(e => e.Id == id) is { } shown ? $"{shown.Problem.Title} {(shown.IsPractice ? "attempt" : shown.IsLearn ? "summary" : "report")}" : "Report";
        }
        // Already in Settings, "Settings" names nothing: say the pane.
        if (place.Section == Section.Settings && CurrentSection == Section.Settings && place.SettingsPane is { } pane) return pane.Title;
        // On Explore's first page, Back to another of its lists would read "Explore" while Explore is on screen: say the list.
        if (place.Section == Section.Explore && CurrentSection == Section.Explore && Path.Count == 0 && place.Explore is { } choices) return ExploreListTitle(choices);
        return place.Section.Title();
    }

    /// What one of Explore's lists is called on its Back: the search typed, else the subject or category it showed.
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

    /// What the page on screen is called.
    public string PageTitle => Path.Count > 0 ? Title(Path[^1]) : CurrentSection.Title();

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

    // Pages that went away

    /// A list or post that was deleted: no recorded place shows it any more.
    public void Forget(Route route) => trail.Remove(route, Place);

    // What a page keeps

    private Dictionary<string, string> pageMemo = [];

    /// A choice the page on screen made (its tab, its level), kept with its place so Back and Forward find it as it was.
    public string? Memo(string key) => pageMemo.GetValueOrDefault(key);

    public void SetMemo(string key, string? value)
    {
        if (value is null) { if (!pageMemo.Remove(key)) return; }
        else pageMemo[key] = value;
        AfterMemo();
    }

    private CompanyBrowse.Choices companiesChoices = new();

    /// What Companies shows, out of the memo where its page sees it change. The page draws only from this, and its controls
    /// write only the memo (`ChooseCompanies`), so what Back brings back is what was on screen.
    public CompanyBrowse.Choices CompaniesChoices => companiesChoices;

    /// Counts arrivals at Companies, which then takes who is pinned afresh.
    public int CompaniesArrivals { get; private set; }

    /// Counts `OpenCompany` landing on the company page already on screen, which then reads its new tab, role and level.
    public int CompanyLandings
    {
        get => companyLandings;
        private set => Set(ref companyLandings, value);
    }

    private int companyLandings;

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

    /// A choice on Companies, the way its controls make it: straight into the memo, which `CompaniesChoices` and the page follow.
    public void ChooseCompanies(Func<CompanyBrowse.Choices, CompanyBrowse.Choices> change)
    {
        var choices = change(companiesChoices);
        foreach (var (key, value) in choices.Memo)
        {
            if (value is null) pageMemo.Remove(key); else pageMemo[key] = value;
        }
        AfterMemo();
    }
}

public static class RouteExtensions
{
    extension(AppModel.Route route)
    {
        /// A page a question is answered on: what a deck steps between.
        public bool IsAnsweredPage => route is AppModel.Route.Question or AppModel.Route.SystemDesignQuestion or AppModel.Route.Story;

        /// The question an answered page is for.
        public string? AnsweredQuestion => route switch
        {
            AppModel.Route.Question q => q.Id,
            AppModel.Route.SystemDesignQuestion s => s.Id,
            AppModel.Route.Story s => s.Id,
            _ => null,
        };

        /// The section a page belongs to when it opens from one that holds no pages.
        public AppModel.Section Home => route switch
        {
            AppModel.Route.Question or AppModel.Route.SystemDesignQuestion or AppModel.Route.Story => AppModel.Section.Explore,
            AppModel.Route.List => AppModel.Section.Lists,
            AppModel.Route.Company => AppModel.Section.Companies,
            _ => AppModel.Section.Feed,
        };
    }
}
