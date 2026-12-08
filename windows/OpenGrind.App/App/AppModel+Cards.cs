// Ported in part: the card panel's place in the page's memo, opening, stepping, marking and closing a card, what a row of a list on screen opens,
// Random on a list of cards or stories, where card marks are kept, and a mark given in the card's help room. (A card's Ask Sam and
// `TakeCardRevealedInHelp` are in Rooms/TalkHelp.cs.)
using OpenGrind.Session;

namespace OpenGrind.App;

/// Fundamentals cards open in a panel beside the list on screen. The open card is part of the page's memo, not the path: Back
/// never walks through cards, and Back and Forward find the panel open on that card with its answer hidden.
public sealed partial class AppModel
{
    public const string OpenCardKey = "openCard";

    /// A page's open card and the token of the order it steps through, as its memo holds them.
    public sealed record OpenCard(string Id, string? Deck);

    private OpenCard? openCard;

    /// The card open in the panel on this page.
    public string? OpenCardID => openCard?.Id;

    /// The order the open card steps through.
    public QuestionDeck? OpenCardDeck => openCard is { } card ? Deck(card.Id, card.Deck) : null;

    /// Cards and their marks, kept in user.db: the panel marks one, and every list that shows cards reads them.
    public RoomsModel Rooms { get; private set; } = null!;

    /// Every card's latest mark.
    public Dictionary<string, CardMarkRecord> Marks => Rooms.Marks;

    private readonly RoomsMemoryStore memoryRooms = new();

    private void MakeRooms()
    {
        Rooms = new RoomsModel(() => Repo, () => UserStore is { } user ? new UserRoomsStorage(user) : memoryRooms)
        {
            Updated = () => StatusRevision += 1,
        };
        Rooms.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(RoomsModel.StoryDates))
            {
                // A story saved, put on a question or taken off it: the rows that say "Written" read it at once.
                storyDates = Rooms.StoryDates;
                roomsRevision += 1;
                return;
            }
            if (e.PropertyName != nameof(RoomsModel.Marks)) return;
            cardMarks = Rooms.Marks;
            roomsRevision += 1;
            Changed(nameof(Marks));
        };
    }

    private int statusRevision;

    /// Rises when what a status or a mark says may have changed, so a list reads its rows again.
    public int StatusRevision
    {
        get => statusRevision;
        private set => Set(ref statusRevision, value);
    }

    public bool IsCard(string id) => Entry(id)?.Domain == "fundamentals";
    public bool IsStory(string id) => Entry(id)?.Domain == "behavioural";

    /// What a page keeps for a card open among `shown`, whose order the panel steps through. Only cards are stepped to. `places` are the numbers a
    /// list with no sections shows on its rows, which the panel's counter then says.
    private Dictionary<string, string> CardMemo(string id, IEnumerable<string> shown, string? title, Dictionary<string, int>? places = null) => new()
    {
        [OpenCardKey] = id,
        [QuestionDeck.MemoKey] = KeepDeck(new QuestionDeck(shown.Where(IsCard), id, title, showsBar: false, places)),
    };

    /// Opens a card in this page's panel, `shown` being the rows on screen in their order.
    public void ShowCard(string id, List<string> among, string? title, Dictionary<string, int>? places = null)
    {
        foreach (var (key, value) in CardMemo(id, among, title, places)) SetMemo(key, value);
        NoteRecentPlace(new Route.Question(id));
        // A card goes through no `Arrive`, which is where a question opened from a list makes it the list worked in.
        if (Progress.Goal is null && Path.LastOrDefault() is Route.List worked && Progress.LastList != worked.Id)
            UpdateProgress(p => p with { LastList = worked.Id });
    }

    public void CloseCard()
    {
        SetMemo(OpenCardKey, null);
        SetMemo(QuestionDeck.MemoKey, null);
    }

    /// A mark given in the card's help room: saved as the panel saves it, the list steps on as a mark there does, and help ends, so the panel
    /// comes back on the next card with its answer hidden. A mark that couldn't be saved leaves help on.
    public async Task MarkCardInHelp(CardMark mark, string id)
    {
        if (!Rooms.Mark(mark, id)) return;
        if (OpenCardID == id)
        {
            if (Deck(id, openCard?.Deck).After(id) is { } next) SetMemo(OpenCardKey, next); else CloseCard();
        }
        await TurnOffHelp();
        CardRevealedInHelp = null;
    }

    /// The card before or after the open one, in the order it was opened among. The ends stop it.
    public void StepCard(int step)
    {
        if (OpenCardID is not { } id) return;
        var deck = Deck(id, openCard?.Deck);
        if ((step < 0 ? deck.Before(id) : deck.After(id)) is { } target) SetMemo(OpenCardKey, target);
    }

    /// Saves the mark, then the next card opens with its answer hidden, under the set's count for a moment after Knew it. After the last the panel
    /// stays on the set's end: its card when every card is known, else the plain count. A mark that couldn't be saved leaves the card open. The
    /// second click of a double-click marks nothing: Reveal sits under the marks, and they under the next card's Reveal. `set` names the set and
    /// the one after it.
    public void MarkCard(CardMark mark, CardPanelModel panel, CardSetNaming? set = null, bool pointer = false)
    {
        if (pointer && RowClick.IsSecond()) return;
        if (OpenCardID is not { } id || !panel.Mark(mark, id, Rooms)) return;
        var deck = Deck(id, openCard?.Deck);
        var marks = Rooms.Marks.ToDictionary(p => p.Key, p => p.Value.Mark);
        if (deck.After(id) is { } next)
        {
            panel.NoteStep(mark, CardSetCount.Of(deck.Ids, marks));
            SetMemo(OpenCardKey, next);
        }
        else
        {
            panel.End(SolveMoment.CardSetEndOf(deck.Ids, marks, panel.Pass, set?.Name ?? deck.Title, set?.Next?.Name));
        }
    }

    /// The rows on screen changed under an open card: it closes if its row has gone, and otherwise steps through the new order. Every page that
    /// lists cards tells this to the panel the same way.
    public void SettleOpenCard(List<string> among, string? title, Dictionary<string, int>? places = null)
    {
        if (OpenCardID is not { } id) return;
        if (among.Contains(id)) SetMemo(QuestionDeck.MemoKey, CardMemo(id, among, title, places)[QuestionDeck.MemoKey]);
        else CloseCard();
    }

    /// A row of the list on screen: a card opens beside it, a story steps through the list's stories, and anything else opens its page. A click
    /// on the open card's row closes it (`toggles`); a menu's Open only ever opens.
    public void OpenRow(string id, List<string> among, string? title, bool toggles = true, Dictionary<string, int>? places = null)
    {
        if (IsCard(id))
        {
            if (id != OpenCardID) ShowCard(id, among, title, places);
            else if (toggles) CloseCard();
        }
        else if (IsStory(id)) OpenQuestion(id, among.Where(IsStory).ToList(), title, places: places);
        else OpenQuestion(id);
    }

    /// Random on a list of cards or stories: one you haven't done, if there is one.
    public string? OpenRandomListed(List<string> ids, string? title, Func<List<string>, string?>? pick = null)
    {
        pick ??= list => list.Count == 0 ? null : list[Random.Shared.Next(list.Count)];
        var notDone = ids.Where(id => !IsDone(id)).ToList();
        if (pick(notDone.Count == 0 ? ids : notDone) is not { } id) return null;
        OpenRow(id, ids, title, toggles: false);
        return id;
    }

    /// A row of a list's page. A question that isn't a card or a story keeps the list's order for a finished practice. `places` are the numbers a
    /// list with no sections shows on its rows.
    public void OpenListRow(string id, string listID, List<string> among, string? title, bool toggles = true, Dictionary<string, int>? places = null)
    {
        if (IsCard(id) || IsStory(id)) OpenRow(id, among, title, toggles, places);
        else OpenQuestion(id, listID);
    }

    /// A card opened from somewhere that isn't a list on screen (search, recents, a related link, a company): it opens in Explore's Fundamentals,
    /// on its own track. A card already listed on screen just opens; anything else changes the list, so it is a move.
    public void OpenCardInExplore(string id)
    {
        var explore = ExploreScreenModel();
        if (CurrentSection == Section.Explore && Path.Count == 0 && explore.Kind == ExploreLayout.KindType.Cards && explore.ListedIDs().Contains(id))
        {
            ShowCard(id, explore.ListedIDs(), explore.CategoryName);
            return;
        }
        // Here is taken before the list changes: the place a card opens from has the list as it was, so Back finds it, and a move to a place that
        // differs only in its memo (which isn't part of which place it is) is still a move.
        var here = Place with { Explore = explore.Choices };
        explore.ShowCard(id);
        var memo = CardMemo(id, explore.ListedIDs(), explore.CategoryName);
        Navigate(new LibraryPlace(Section.Explore, memo: memo, explore: explore.Choices), here);
        NoteRecentPlace(new Route.Question(id));
    }
}
