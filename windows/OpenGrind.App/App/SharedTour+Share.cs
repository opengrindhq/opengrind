using OpenGrind.Session;

namespace OpenGrind.App;

/// The shared tour's stops for Share your interview: each step with a sample draft, the done screen, the goal company's prompt and
/// the notices. The account is the tours' sample one, held in memory; the matcher is a stand-in that picks the shortlist's first
/// questions, so nothing is sent.
public static partial class SharedTour
{
    /// The company a share stop is about: one with a ladder, so step 1 shows its levels.
    public const string ShareCompany = "google";

    /// A draft as someone would leave it, with the catalog's own questions; never anyone's real post.
    public static ShareDraft ShareDraft(AppModel app, bool questions)
    {
        var draft = new ShareDraft { Company = ShareCompany };
        var ladder = app.Repo?.Ladder(ShareCompany) ?? [];
        if (ladder.Count > 0)
        {
            var entry = ladder[0];
            draft.Family = entry.Family.Id;
            draft.Role = entry.Family.Name;
            var rung = entry.Rungs.FirstOrDefault(r => r.Band == "mid") ?? entry.Rungs.FirstOrDefault();
            draft.Band = rung?.Band;
            draft.Level = rung?.Label ?? "";
        }
        draft.Parts = ["phone", "loop"];
        draft.Outcome = "waiting";
        draft.ShownName = SampleAccount.Account.GithubName ?? "";
        if (!questions) return draft;
        draft.Rounds = [];
        foreach (var id in new[] { "lru-cache", "merge-intervals", "hld-url-shortener" })
            if (app.Entry(id) is { } entry) ShareFlow.Add(new Experience.QuestionRef(id), entry.Category, draft);
        // Merge Intervals was in the first round too.
        var rows = ShareFlow.Rows(draft);
        if (rows.Count >= 2) ShareFlow.Move(rows[1].Id, rows[0].Id, draft);
        ShareFlow.Add(new Experience.QuestionRef(Title: "Count islands on a grid that wraps around", Description: ""), "dsa", draft);
        if (app.Entry("story-disagreeing-with-your-manager") is not null)
            ShareFlow.Add(new Experience.QuestionRef("story-disagreeing-with-your-manager"), "behavioural", draft);
        draft.Notes = "They cared more about talking through trade-offs than finishing the code.";
        return draft;
    }

    /// `share-step:<interview|asked|list|review>` and `share-done`: Share signed in with the sample account, on that step.
    private static async Task<bool> OpenShare(string screen, AppModel app)
    {
        app.Account = SampleAccount.Account;
        app.PlanIsSample = true;
        app.QuestionMatcher = new ShareTourMatcher();
        app.ShareDone = null;
        var draft = ShareDraft(app, questions: screen != "asked");
        switch (screen)
        {
            case "interview": draft.Step = (int)ShareStep.Interview; break;
            case "asked":
                draft.Step = (int)ShareStep.Asked;
                ShareSearchRequest.Shared.Text = "the cache one, evict the least recently used, get and put in O(1)";
                break;
            case "list":
                draft.Step = (int)ShareStep.Asked;
                ShareSearchRequest.Shared.Text = "";
                break;
            case "review": draft.Step = (int)ShareStep.Review; break;
            case "done": app.ShareDone = ShareFlow.ExperienceFrom(draft, -1); break;
            default: return false;
        }
        app.UpdateProgress(p => p with { Draft = draft });
        app.Go(AppModel.Section.Share);
        // The pause before the matcher, and its answer.
        await Task.Delay(screen == "asked" ? 2000 : 600);
        return true;
    }

    /// `share-prompt`: the goal company's page with its card, and the goal's notice two days after the interview.
    private static async Task<bool> OpenSharePrompt(AppModel app)
    {
        var ladder = app.Repo?.Ladder(ShareCompany) ?? [];
        var date = DateTimeOffset.Now.AddDays(-3);
        var list = app.Progress.Goal?.List ?? "dsa-essential-150";
        var family = ladder.Count > 0 ? ladder[0].Family.Id : null;
        var band = ladder.Count > 0 ? ladder[0].Rungs.FirstOrDefault(r => r.Band == "mid")?.Band : null;
        app.UpdateProgress(p => p with { Goal = new LocalProgress.GoalType("Interview prep", date, ShareCompany, family, band, list) });
        app.Go(AppModel.Section.Companies);
        app.OpenCompany(ShareCompany);
        app.ShareNotices = [];
        if (ShareNoticeRules.GoalAsk(app.Progress.Goal, DateTimeOffset.Now, [], []) is { } notice) app.NoteShare([notice]);
        await Task.Delay(400);
        return true;
    }

    /// `share-notices`: the feed with a post's two notices, live and one change asked.
    private static async Task<bool> OpenShareNotices(AppModel app)
    {
        app.Go(AppModel.Section.Feed);
        app.ShareNotices = [];
        app.NoteShare([
            new ShareNotice(new ShareNotice.KindType.Live(), ShareCompany, -101),
            new ShareNotice(new ShareNotice.KindType.Refused("Take out the interviewer's name, then share it again."), ShareCompany, -102),
        ]);
        await Task.Delay(400);
        return true;
    }

    /// After a share stop: the stand-ins gone, so the next stop is as a new person sees it.
    private static void LeaveShare(AppModel app)
    {
        ShareSearchRequest.Shared.Text = null;
        app.QuestionMatcher = null;
        app.ShareNotices = [];
        app.ShareDone = null;
    }
}

/// The matcher a share stop uses in place of the API: the shortlist's best two, as the local search ranked them.
public sealed class ShareTourMatcher : IQuestionMatching
{
    public Task<CommunityClient.MatchResult> Match(CommunityClient.MatchRequest request, string session) =>
        Task.FromResult(new CommunityClient.MatchResult(
            [.. request.Shortlist.Take(2).Select((c, i) => new CommunityClient.MatchResult.Pick(c.Id, i == 0 ? "high" : "low"))], false));
}
