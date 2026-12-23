using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Links that open the app (`opengrind://q/two-sum`, `https://opengrind.dev/q/two-sum`): the page each names, and Copy link. A link only
/// navigates: it never starts a session, runs code, signs in, posts or changes a setting. During a session it asks first, on Back's own
/// sheet ("Open Two Sum?"), and "Open when I finish" keeps it until the room has gone. An id the catalog doesn't have opens the nearest
/// page there is, with a note.
public sealed partial class AppModel
{
    public bool HasLinkOverRoom => linkOverRoom is not null;

    /// An address the system handed the app. Not the app's (another host, the landing page): nothing happens.
    public void OpenLink(string address)
    {
        if (AppLink.Parse(address) is not { } link)
        {
            Log.Notice($"Link not for the app: {address[..Math.Min(address.Length, 200)]}");
            return;
        }
        Log.Notice($"Link: {link.Page.AppAddress}{(link.IsExact ? "" : " (nearest)")}");
        if (Options.IsTour || IsRecovery) return;
        // At launch, before the catalog has opened, there is nothing to look an id up in: the link waits for it (`OpenWaitingLink`).
        if (IsCatalogOpening)
        {
            waitingLink = link;
            return;
        }
        if (LeavableRoom is not { } room) { OpenLinkedPage(link); return; }
        AskToOpen(link, room);
    }

    /// The link that came while the catalog was opening, or that waits for the room on screen to go.
    public void OpenWaitingLink()
    {
        if (waitingLink is not { } link || IsCatalogOpening || LeavableRoom is not null || AttemptUnderHelp is not null) return;
        waitingLink = null;
        OpenLinkedPage(link);
    }

    /// A room came or went: once none is left, the link kept with "Open when I finish" opens, after the room's own last move (its report).
    private void RoomsChanged()
    {
        if (waitingLink is null || LeavableRoom is not null) return;
        Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread()?.TryEnqueue(OpenWaitingLink);
    }

    /// The question before a link takes the window from a room. A finished interview showing its report has nothing left to end.
    private async void AskToOpen(AppLink link, ILeavableRoom room)
    {
        if (Interview is { } interview && interview.Result is not null && !interview.IsHelp)
        {
            LeaveRoomQuietly();
            OpenLinkedPage(link);
            return;
        }
        if (!CanGoBackFromRoom)
        {
            // The room is busy (a report being written, a run going): the link waits for it to go.
            waitingLink = link;
            return;
        }
        // Help over a practice: what ends is the practice under it, so its words are the ones that count.
        var asked = (Interview?.IsHelp == true ? AttemptUnderHelp as ILeavableRoom : null) ?? room;
        IsLeavingRoom = true;
        var request = await asked.LeaveRequest();
        IsLeavingRoom = false;
        if (!ReferenceEquals(LeavableRoom, room)) return;
        linkOverRoom = (link, request is not RoomLeaveRequest.Now);
        Interview?.RoomCoverChanged(RoomCover.Leave, open: true);
        RoomLeave = RoomLeaveWords.ForLink(LinkName(link.Page), RoomNoun, request);
    }

    /// What a link's sheet calls the session it would end.
    private string RoomNoun
    {
        get
        {
            if (Interview is { IsHelp: false } interview) return interview.IsLearn ? "session" : "interview";
            if ((Practice ?? PracticeUnderHelp) is { Assessment: not null }) return "online assessment";
            return "practice";
        }
    }

    /// End and open: the room ends as Back's Leave ends it (help over a practice, both), then the page opens.
    public async Task LeaveRoomForLink()
    {
        if (linkOverRoom is not { } pending) return;
        linkOverRoom = null;
        IsLeavingRoom = true;
        try
        {
            for (var i = 0; i < 2; i++)
            {
                if (LeavableRoom is not { } room) break;
                if (!await room.Leave(this, pending.Asked))
                {
                    Interview?.RoomCoverChanged(RoomCover.Leave, open: false);
                    return;
                }
            }
            if (LeavableRoom is not null) return;
            RoomStartedFrom = null;
            OpenLinkedPage(pending.Link);
        }
        finally { IsLeavingRoom = false; }
    }

    /// Open when I finish.
    public void KeepLinkForLater()
    {
        if (linkOverRoom is not { } pending) return;
        linkOverRoom = null;
        waitingLink = pending.Link;
    }

    /// The page's name on the link's sheet: "Open Two Sum?".
    public string LinkName(AppLink.PageType page) => page switch
    {
        AppLink.PageType.Question q => Entry(Repo?.CanonicalID(q.Id) ?? q.Id)?.Title ?? "this question",
        AppLink.PageType.Company c => Repo?.Company(c.Id) is not null ? CompanyName(c.Id) : "this company",
        AppLink.PageType.List l => List(l.Id) is { } view ? ShortName(view) : "this list",
        AppLink.PageType.Experience => "this interview post",
        AppLink.PageType.Share => "Share your interview",
        AppLink.PageType.Companies => "Companies",
        AppLink.PageType.Lists => "Lists",
        AppLink.PageType.Experiences => "the interview feed",
        _ => "Explore",
    };

    // Where a link goes

    /// Puts the page a link names on screen, or the nearest one there is, and says so when it isn't the one asked for.
    private void OpenLinkedPage(AppLink link)
    {
        FullSolution = null;
        // Someone who came by a link came for its page. The first screen is asked again at the next launch.
        IsOnboardingPresented = false;
        var found = ShowLinkedPage(link.Page);
        LinkNote = link.IsExact && found ? null : "That link didn't match a page here, so this is the nearest one.";
    }

    /// The page, and whether it was there. A miss opens the page above it.
    private bool ShowLinkedPage(AppLink.PageType page)
    {
        switch (page)
        {
            case AppLink.PageType.Home:
                return true;
            case AppLink.PageType.Question q:
            {
                var id = Repo?.CanonicalID(q.Id) ?? q.Id;
                if (Entry(id) is null)
                {
                    var explore = ExploreScreenModel();
                    explore.Show(explore.Category);
                    explore.Search = q.Id.Replace('-', ' ');
                    Show(Section.Explore);
                    return false;
                }
                OpenQuestion(id);
                return true;
            }
            case AppLink.PageType.Questions q:
            {
                if (q.Category is not { } category)
                {
                    Show(Section.Explore);
                    return true;
                }
                var known = Repo?.Categories().Any(c => c.Id == category && c.Count > 0) == true;
                if (known) ExploreScreenModel().Show(category);
                Show(Section.Explore);
                return known;
            }
            case AppLink.PageType.Track t:
                return ShowExplore(t.Id, null);
            case AppLink.PageType.Topic t:
                return ShowExplore(t.TrackID, t.TopicID);
            case AppLink.PageType.Companies:
                Show(Section.Companies);
                return true;
            case AppLink.PageType.Company c:
            {
                if (Repo?.Company(c.Id) is null)
                {
                    Show(Section.Companies);
                    return false;
                }
                var ladder = Repo?.Ladder(c.Id) ?? [];
                var rungs = ladder.Where(l => l.Family.Id == c.Family).Select(l => l.Rungs).FirstOrDefault();
                var knownFamily = c.Family is null || rungs is not null;
                var knownBand = c.Band is null || rungs?.Any(r => r.Band == c.Band) == true;
                OpenCompany(c.Id, family: knownFamily ? c.Family : null, band: knownFamily && knownBand ? c.Band : null, section: Section.Companies);
                return knownFamily && knownBand;
            }
            case AppLink.PageType.Lists:
                Show(Section.Lists);
                return true;
            case AppLink.PageType.List l:
                if (List(l.Id) is null)
                {
                    Show(Section.Lists);
                    return false;
                }
                Open(new Route.List(l.Id), Section.Lists);
                return true;
            case AppLink.PageType.Experiences:
                Show(Section.Feed);
                return true;
            case AppLink.PageType.Experience e:
                if (ExperienceById(e.Id) is null)
                {
                    Show(Section.Feed);
                    return false;
                }
                Open(new Route.Experience(e.Id), Section.Feed);
                return true;
            case AppLink.PageType.Share:
                Show(Section.Share);
                return true;
            default:
                return false;
        }
    }

    /// Explore on a track, or on one of its topics: the category it belongs to, narrowed to it. A topic the track doesn't have opens the
    /// track; a track the catalog doesn't have, Explore as it was.
    private bool ShowExplore(string track, string? topic)
    {
        var explore = ExploreScreenModel();
        if (Repo?.Tracks().FirstOrDefault(t => t.Id == track) is not { } known)
        {
            Show(Section.Explore);
            return false;
        }
        explore.Show(known.CategoryID);
        var topicID = topic is null ? null : $"{track}/{topic}";
        var topicKnown = topicID is null || Repo?.TopicName(topicID) is not null;
        explore.Track = topicKnown ? topicID ?? track : track;
        Show(Section.Explore);
        return topicKnown;
    }

    // Copy link

    /// The page on screen as a link, for Copy link: null where the page has no address of its own.
    public AppLink.PageType? PageLink => Path.LastOrDefault() switch
    {
        Route.Question q => new AppLink.PageType.Question(q.Id),
        Route.SystemDesignQuestion q => new AppLink.PageType.Question(q.Id),
        Route.Story q => new AppLink.PageType.Question(q.Id),
        Route.List l => Repo?.List(l.Id) is not null ? new AppLink.PageType.List(l.Id) : null,
        Route.Company c => Memo("family") is { } family ? new AppLink.PageType.Company(c.Id, family, Memo("band")) : new AppLink.PageType.Company(c.Id, null, null),
        Route.Experience e => Repo?.PostById(e.Id) is not null ? new AppLink.PageType.Experience(e.Id) : null,
        _ => null,
    };
}

public sealed partial record RoomLeaveWords
{
    /// A link that came during a session: what opening it now ends, and what that keeps, in the words Back would use.
    public static RoomLeaveWords ForLink(string name, string noun, RoomLeaveRequest request)
    {
        var kept = "";
        if (request is RoomLeaveRequest.Ask ask)
        {
            // Back's sheet begins "The interview ends."; this sheet has just said so.
            var said = $"The {noun} ends. ";
            kept = " " + (ask.Words.Message.StartsWith(said, StringComparison.Ordinal) ? ask.Words.Message[said.Length..] : ask.Words.Message);
        }
        return new RoomLeaveWords($"Open {name}?", $"Opening it now ends the {noun}.{kept}", "Open when I finish", "End and open");
    }
}
