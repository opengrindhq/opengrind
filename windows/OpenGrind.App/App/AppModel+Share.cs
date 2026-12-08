using OpenGrind.Session;

namespace OpenGrind.App;

/// Share your interview from outside its page: the ways in that fill in what's known, the matcher behind step 2's box, the notices after a post,
/// and practising what a post asked.
public sealed partial class AppModel
{
    /// The sign-in sheet's reason when Share asks for it: the sheet then says why in the share's own words.
    public const string ShareSignInReason = "to share your interview";

    /// Share, with the company and, when known, the role, level and date filled in: from the goal company's page or the goal's notice. A draft
    /// already started for another company stays as it is.
    public void ShareInterview(string company, string? family = null, string? band = null, DateTimeOffset? date = null)
    {
        ShareDone = null;
        var draft = progress.Draft?.Copy() ?? new ShareDraft();
        if (draft.IsEmpty) draft = new ShareDraft { ShownName = Account?.GithubName ?? "" };
        if (draft.Company.Length == 0 || draft.Company == company)
        {
            draft.Company = company;
            var ladder = Repo?.Ladder(company) ?? [];
            if (draft.Family is null && draft.Band is null && family is not null && ladder.FirstOrDefault(l => l.Family.Id == family) is { Family: not null } entry)
            {
                draft.Family = family;
                draft.Role = entry.Family.Name;
                if (band is not null && entry.Rungs.FirstOrDefault(r => r.Band == band) is { } rung)
                {
                    draft.Band = band;
                    draft.Level = rung.Label;
                }
            }
            if (date is { } day && day <= DateTimeOffset.UtcNow) draft.Date = day;
        }
        UpdateProgress(p => p with { Draft = draft });
        Show(Section.Share);
    }

    /// The matcher for step 2's box: the fake a test or tour put in, else the API, asked with this account's session. Null signed out.
    public Func<CommunityClient.MatchRequest, Task<CommunityClient.MatchResult>>? MatcherCall
    {
        get
        {
            if (Account?.Session is not { } session) return null;
            IQuestionMatching matcher = QuestionMatcher ?? Community;
            return request => matcher.Match(request, session);
        }
    }

    /// Opens a post's catalog questions one after another, as a round's are: "Practise these" and "Practise what you were asked".
    public void Practise(Experience post)
    {
        var ids = new List<string>();
        foreach (var id in post.QuestionIDs) if (!ids.Contains(id) && Entry(id) is not null) ids.Add(id);
        if (ids.Count == 0) return;
        OpenQuestion(ids[0], deck: ids, deckTitle: $"{CompanyName(post.Company)} interview");
    }

    // Notices

    private const string GoalAskedKey = "share.goalAsked";
    private const string HelpfulToldKey = "share.helpfulTold";

    /// Adds notices not already showing.
    public void NoteShare(List<ShareNotice> notices)
    {
        var shown = new List<ShareNotice>(ShareNotices);
        // The newest on top of the stack.
        foreach (var notice in notices) if (!shown.Any(n => n.Id == notice.Id)) shown.Insert(0, notice);
        if (shown.Count != ShareNotices.Count) ShareNotices = shown;
    }

    /// The notices that wait on time or on the feed: the goal's interview two days past, and helpful counts. Each is said once, ever.
    public void CheckShareNotices(DateTimeOffset? now = null)
    {
        if (Options.IsTour || LaunchOptions.IsTestProcess) return;
        var asked = Words(Defaults.Get(GoalAskedKey));
        if (ShareNoticeRules.GoalAsk(progress.Goal, now ?? DateTimeOffset.Now, asked, progress.MyPosts) is { } notice && progress.Goal is { } goal && ShareNoticeRules.GoalKey(goal) is { } key)
        {
            asked.Add(key);
            Defaults.Set(GoalAskedKey, string.Join("\n", asked));
            Defaults.Save();
            NoteShare([notice]);
        }
        var told = Words(Defaults.Get(HelpfulToldKey)).Select(w => int.TryParse(w, out var n) ? (int?)n : null).OfType<int>().ToHashSet();
        var repo = Repo;
        var helpful = ShareNoticeRules.Helpful(progress.MyPosts, id => repo?.PostById(id)?.Helpful, told);
        if (helpful.Count > 0)
        {
            told.UnionWith(helpful.Select(n => n.Post).OfType<int>());
            Defaults.Set(HelpfulToldKey, string.Join("\n", told));
            Defaults.Save();
            NoteShare(helpful);
        }

        static HashSet<string> Words(string? saved) => [.. (saved ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries)];
    }

    public void CloseShareNotice(ShareNotice notice) => ShareNotices = [.. ShareNotices.Where(n => n.Id != notice.Id)];

    public void ShareFromGoalNotice(ShareNotice notice)
    {
        CloseShareNotice(notice);
        var goal = progress.Goal?.Company == notice.Company ? progress.Goal : null;
        DateTimeOffset? date = notice.Kind is ShareNotice.KindType.Goal day ? day.Date : null;
        ShareInterview(notice.Company, goal?.Family, goal?.Band, date);
    }

    /// A refused post back in Share to change and send again; a draft already started is kept, and the post opens instead.
    public void EditRefusedPost(ShareNotice notice)
    {
        CloseShareNotice(notice);
        if (notice.Post is not { } id || progress.MyPosts.FirstOrDefault(m => m.Experience.Id == id) is not { } post) return;
        if (progress.Draft is { IsEmpty: false })
        {
            Go(Section.Feed);
            Open(new Route.Experience(id));
        }
        else ReopenAsDraft(post.Experience);
    }
}
