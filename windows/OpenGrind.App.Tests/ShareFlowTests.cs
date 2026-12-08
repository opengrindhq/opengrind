// Ported from mac/Tests/OpenGrindAppTests/ShareFlowTests.swift: Share your interview's steps, rounds, the matcher, notices and the feed's weeks.
using OpenGrind.Core;
using OpenGrind.Session;
using Candidate = OpenGrind.Session.CatalogRepository.MatchCandidate;

namespace OpenGrind.App.Tests;

public class ShareFlowTests
{
    private static ShareDraft Draft(string company = "acme", List<string>? parts = null) => new() { Company = company, Parts = parts ?? [] };

    private static Experience.QuestionRef Id(string id) => new(id);
    private static Experience.QuestionRef New(string title) => new(Title: title, Description: "");

    // Steps

    [Fact]
    public void ADraftOpensAtTheStepItWasLeftOn()
    {
        var draft = Draft();
        // A draft from before steps opens at step 1.
        Assert.Equal(ShareStep.Interview, ShareStep.Of(draft));
        draft.Step = (int)ShareStep.Review;
        Assert.Equal(ShareStep.Review, ShareStep.Of(draft));
        // A step this app doesn't have is step 1.
        draft.Step = 9;
        Assert.Equal(ShareStep.Interview, ShareStep.Of(draft));
    }

    [Fact]
    public void APostHasThreeNewQuestionsAtMost()
    {
        var draft = Draft();
        for (var n = 1; n <= 3; n++) ShareFlow.Add(New($"New one {n}"), "dsa", draft);
        Assert.Null(ShareFlow.Problem(ShareStep.Asked, draft));
        ShareFlow.Add(New("New one 4"), "dsa", draft);
        Assert.StartsWith("A post can have 3 new questions at most.", ShareFlow.Problem(ShareStep.Asked, draft));
        ShareFlow.Add(Id("two-sum"), "dsa", draft);
        // A catalog question doesn't count.
        Assert.Equal(4, ShareFlow.NewCount(draft));
    }

    // Stages from the parts

    [Fact]
    public void TheStagesFollowThePartsTicked()
    {
        // No part ticked leaves the rounds as they are.
        Assert.Null(ShareFlow.Stages(3, []));
        Assert.Equal(["phone"], ShareFlow.Stages(1, ["loop", "phone"]));
        // In the order an interview goes.
        Assert.Equal(["phone", "loop", "loop"], ShareFlow.Stages(3, ["loop", "phone"]));
        Assert.Equal(["oa", "phone", "loop", "loop"], ShareFlow.Stages(4, ["oa", "phone", "loop"]));
        // The last round is the latest part.
        Assert.Equal(["oa", "loop"], ShareFlow.Stages(2, ["oa", "phone", "loop"]));
    }

    [Fact]
    public void AStagePickedOnItsTagStaysWhenThePartsChange()
    {
        var draft = Draft(parts: ["phone", "loop"]);
        ShareFlow.Add(Id("a"), "dsa", draft);
        ShareFlow.Add(Id("b"), "system-design", draft);
        Assert.Equal(["phone", "loop"], draft.Rounds.Select(r => r.RoundStage));
        ShareFlow.SetStage("oa", draft.Rounds[1].Id, draft);
        draft.Parts = ["loop"];
        ShareFlow.ApplyStages(draft);
        Assert.Equal(["loop", "oa"], draft.Rounds.Select(r => r.RoundStage));
        // A stage never changes the category.
        Assert.Equal(["dsa", "system-design"], draft.Rounds.Select(r => r.RoundCategory));
    }

    // The list

    private static List<List<string>> Names(ShareDraft draft) => [.. draft.Rounds.Select(r => r.Questions.Select(q => q.Id ?? q.Title ?? "").ToList())];

    [Fact]
    public void QuestionsGoInRoundsAndMoveBetweenThem()
    {
        var draft = Draft();
        ShareFlow.Add(Id("a"), "dsa", draft);
        // The blank round takes the first question.
        Assert.Single(draft.Rounds);
        ShareFlow.Add(Id("b"), "dsa", draft);
        ShareFlow.Add(Id("a"), "dsa", draft);
        // A catalog question is in a post once.
        Assert.Equal(["a", "b"], ShareFlow.Rows(draft).Select(r => r.Question.Id));
        ShareFlow.Add(New("Something new"), null, draft);
        // A new question takes the last round's category.
        Assert.Equal("dsa", draft.Rounds[^1].RoundCategory);
        // No length is asked.
        Assert.All(draft.Rounds.Skip(1), r => Assert.Null(r.Minutes));

        var rows = ShareFlow.Rows(draft);
        ShareFlow.Move(rows[1].Id, rows[0].Id, draft);
        // Dropped on a row, it joins that round.
        Assert.Equal([["a", "b"], ["Something new"]], Names(draft));
        rows = ShareFlow.Rows(draft);
        ShareFlow.Move(rows[0].Id, null, draft);
        // Dropped at the end, a round of its own.
        Assert.Equal([["b"], ["Something new"], ["a"]], Names(draft));
        rows = ShareFlow.Rows(draft);
        ShareFlow.Remove(rows[0].Id, draft);
        // An emptied round goes.
        Assert.Equal(2, draft.Rounds.Count);
        Assert.Equal("2 questions · 2 rounds", ShareFlow.Tally(draft));
    }

    // What's sent

    [Fact]
    public void APostSendsNoLengthAndOnlyWhatWasGiven()
    {
        var draft = Draft(parts: ["loop"]);
        draft.Outcome = "unsaid";
        ShareFlow.Add(Id("a"), "dsa", draft);
        draft.Rounds[0].Minutes = 45;
        var post = ShareFlow.ExperienceFrom(draft, -1);
        Assert.Equal([null], post.Rounds.Select(r => r.Minutes));
        // Rather not say sends nothing.
        Assert.Null(post.Outcome);
        // The fold wasn't opened.
        Assert.True(post.Location is null && post.Precision == "month");
        draft.Location = "Remote";
        draft.Precision = "day";
        var detailed = ShareFlow.ExperienceFrom(draft, -1);
        Assert.True(detailed.Location == "Remote" && detailed.Precision == "day");
        // Anonymous by default.
        Assert.Null(post.Name);
    }

    // The matcher

    private static Candidate Candidate(string id, string title) => new(id, title, "", "dsa", Difficulty.Medium);

    [Fact]
    public void TheMatcherIsAskedOnlyWhenItMayHelp()
    {
        // Two words.
        Assert.False(ShareMatcher.ShouldAsk("lru cache", nameIsClear: false, canAsk: true));
        Assert.True(ShareMatcher.ShouldAsk("evict the least used", nameIsClear: false, canAsk: true));
        // The name search knows.
        Assert.False(ShareMatcher.ShouldAsk("evict the least used", nameIsClear: true, canAsk: true));
        // Signed out.
        Assert.False(ShareMatcher.ShouldAsk("evict the least used", nameIsClear: false, canAsk: false));
        var lru = Candidate("lru-cache", "LRU Cache");
        Assert.True(ShareMatcher.IsClear(lru, ["lru", "cache"]));
        // Only the start of a word.
        Assert.False(ShareMatcher.IsClear(lru, ["lr"]));
        Assert.Equal(["lru-cache"], ShareMatcher.NameHits([Candidate("x", "Design a Cache Layer"), lru], ["lru", "cache"]).Select(c => c.Id));
    }

    [Fact]
    public async Task AFailedMatcherLeavesTheNameSearchsAnswer()
    {
        var hit = Candidate("cache-design", "Design a Cache Layer");
        var matcher = new ShareMatcher(_ => [hit], _ => [hit, Candidate("lru-cache", "LRU Cache")],
            _ => throw new InvalidOperationException("too many"), TimeSpan.FromSeconds(60), new ShareMatcher.BackoffState());
        matcher.Type("the cache with least recently used");
        // No name holds every word.
        Assert.Equal(ShareMatcher.SourceType.None, matcher.Source);
        Assert.True(await matcher.Submit());
        Assert.True(matcher.Asks == 1 && matcher.Settled && !matcher.IsAsking);
        // Nothing more, and Add it as a new question stays.
        Assert.True(matcher.Suggestions.Count == 0 && matcher.Source == ShareMatcher.SourceType.None);
    }

    [Fact]
    public async Task TheMatchersPicksComeFromTheShortlist()
    {
        List<Candidate> list = [Candidate("a", "Alpha"), Candidate("lru-cache", "LRU Cache")];
        CommunityClient.MatchRequest? sent = null;
        var matcher = new ShareMatcher(_ => [], _ => list, request =>
        {
            sent = request;
            return Task.FromResult(new CommunityClient.MatchResult([new("lru-cache", "high"), new("not-on-the-list", "low")]));
        }, TimeSpan.FromSeconds(60), new ShareMatcher.BackoffState());
        matcher.Type("evict the least recently used");
        await matcher.Submit();
        Assert.Equal(["a", "lru-cache"], sent?.Shortlist.Select(c => c.Id));
        Assert.True(matcher.Suggestions.Select(c => c.Id).SequenceEqual(["lru-cache"]) && matcher.Source == ShareMatcher.SourceType.Matcher);
        // The same words aren't asked twice.
        Assert.False(await matcher.Submit());
        Assert.Equal(1, matcher.Asks);
    }

    [Fact]
    public async Task AClearNameNeverAsks()
    {
        var lru = Candidate("lru-cache", "Design an LRU Cache");
        var matcher = new ShareMatcher(_ => [lru], _ => [lru], _ => Task.FromResult(new CommunityClient.MatchResult([])), TimeSpan.FromSeconds(60), new ShareMatcher.BackoffState());
        matcher.Type("lru cache design");
        // Shown at once.
        Assert.True(matcher.Suggestions.Select(c => c.Id).SequenceEqual(["lru-cache"]) && matcher.Source == ShareMatcher.SourceType.Name);
        Assert.False(await matcher.Submit());
        Assert.Equal(0, matcher.Asks);
    }

    [Fact]
    public void AMatchRequestIsCutToTheAPIsLimits()
    {
        var longText = new string('a', 400);
        var shortlist = Enumerable.Range(0, 40).Select(n => new CommunityClient.MatchRequest.Candidate($"q{n}", "Q", longText)).ToList();
        var request = new CommunityClient.MatchRequest(longText, shortlist);
        Assert.True(request.Text.Length == 300 && request.Shortlist.Count == 30);
        Assert.All(request.Shortlist, c => Assert.True((c.Summary ?? "").Length <= 200));
    }

    [Fact]
    public void TheCutsCountUTF16AsTheServerDoes()
    {
        // Two UTF-16 units each.
        var faces = string.Concat(Enumerable.Repeat("😀", 200));
        var request = new CommunityClient.MatchRequest(faces, [new("q", "Q", faces)]);
        Assert.True(request.Text.Length == 300 && new System.Globalization.StringInfo(request.Text).LengthInTextElements == 150);
        Assert.Equal(200, request.Shortlist[0].Summary?.Length);
        // A character is never split.
        Assert.Equal("a", CommunityClient.MatchRequest.PrefixUTF16("a😀", 2));
    }

    [Fact]
    public void RetryAfterIsReadInSecondsOrAsADate()
    {
        var now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
        Assert.Equal(TimeSpan.FromSeconds(120), CommunityClient.MatchBusy.Seconds("120", now));
        Assert.Null(CommunityClient.MatchBusy.Seconds(null, now));
        Assert.Equal(TimeSpan.FromSeconds(60), CommunityClient.MatchBusy.Seconds(now.AddSeconds(60).ToString("r", System.Globalization.CultureInfo.InvariantCulture), now));
    }

    [Fact]
    public async Task ABusyMatcherIsNotAskedAgainUntilItSaysSo()
    {
        List<Candidate> list = [Candidate("lru-cache", "LRU Cache")];
        var status = 429;
        TimeSpan? retry = TimeSpan.FromSeconds(30);
        var clock = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);
        var matcher = new ShareMatcher(_ => [], _ => list, _ => throw new CommunityClient.MatchBusy(status, retry), TimeSpan.FromSeconds(60),
            new ShareMatcher.BackoffState()) { Now = () => clock };
        matcher.Type("evict the least recently used");
        Assert.True(await matcher.Submit());
        matcher.Type("the cache that forgets old keys");
        // Waits out Retry-After.
        Assert.False(await matcher.Submit());
        Assert.Equal(1, matcher.Asks);
        clock = clock.AddSeconds(31);
        status = 503;
        retry = null;
        Assert.True(await matcher.Submit());
        Assert.Equal(2, matcher.Asks);
        clock = clock.AddSeconds(86_400);
        matcher.Type("a cache with get and put");
        // No Retry-After: not for the rest of the session.
        Assert.False(await matcher.Submit());
    }

    [Fact]
    public async Task ALowPickIsNeverTheHeadline()
    {
        List<Candidate> list = [Candidate("a", "Alpha"), Candidate("b", "Beta"), Candidate("c", "Gamma")];
        List<CommunityClient.MatchResult.Pick> picks = [new("a", "medium"), new("b", "low")];
        var matcher = new ShareMatcher(_ => [], _ => list, _ => Task.FromResult(new CommunityClient.MatchResult(picks)), TimeSpan.FromSeconds(60),
            new ShareMatcher.BackoffState());
        matcher.Type("evict the least recently used");
        await matcher.Submit();
        // A low pick beside a sure one is dropped.
        Assert.True(matcher.Suggestions.Select(c => c.Id).SequenceEqual(["a"]) && matcher.Unsure.Count == 0);
        picks = [new("c", "low")];
        matcher.Type("a cache that forgets old keys");
        await matcher.Submit();
        // Only low: a plain row, no headline.
        Assert.True(matcher.Suggestions.Count == 0 && matcher.Unsure.Select(c => c.Id).SequenceEqual(["c"]));
    }

    [Fact]
    public void AnOlderDraftKeepsTheStagesItsFormChose()
    {
        var draft = new ShareDraft { Company = "acme" };
        draft.Rounds = [new ShareDraft.DraftRound { Stage = "phone" }, new ShareDraft.DraftRound()];
        ShareFlow.Migrate(draft);
        Assert.Equal([true, false], draft.Rounds.Select(r => r.StageChosen));
        Assert.Equal((int)ShareStep.Interview, draft.Step);
        draft.Parts = ["oa", "loop"];
        ShareFlow.ApplyStages(draft);
        // Ticking parts leaves the old form's choice.
        Assert.Equal(["phone", "loop"], draft.Rounds.Select(r => r.RoundStage));
    }

    // Notices

    private static LocalProgress.MyPost Mine(int id, string status) =>
        new(new Experience(id, "acme", DateTimeOffset.UtcNow, "month", DateTimeOffset.UtcNow, []), status);

    [Fact]
    public void ANoticeComesOnlyWhenAStatusChanges()
    {
        List<LocalProgress.MyPost> posts = [Mine(1, "held"), Mine(2, "held"), Mine(3, "live")];
        List<CommunityClient.PostState> changed = [new(1, "live"), new(2, "hidden", "It names a person."), new(3, "live"), new(9, "live")];
        var notices = ShareNoticeRules.FromStatusChanges(posts, changed);
        Assert.Equal<ShareNotice.KindType>([new ShareNotice.KindType.Live(), new ShareNotice.KindType.Refused("It names a person.")], notices.Select(n => n.Kind));
        Assert.Equal([1, 2], notices.Select(n => n.Post));
    }

    [Fact]
    public void HelpfulIsSaidOnce()
    {
        List<LocalProgress.MyPost> posts = [Mine(1, "live"), Mine(2, "live"), Mine(3, "held")];
        var counts = new Dictionary<int, int> { [1] = 7, [2] = 2, [3] = 9 };
        int? Count(int id) => counts.TryGetValue(id, out var n) ? n : null;
        // Under the threshold, or not live, says nothing.
        Assert.Equal([1], ShareNoticeRules.Helpful(posts, Count, []).Select(n => n.Post));
        Assert.Empty(ShareNoticeRules.Helpful(posts, Count, [1]));
    }

    [Fact]
    public void TheGoalAsksTwoDaysAfterItsDateAndNeverAgain()
    {
        var utc = TimeZoneInfo.Utc;
        var interview = new DateTimeOffset(2026, 12, 2, 15, 0, 0, TimeSpan.Zero);
        var goal = new LocalProgress.GoalType("Prep", interview, "acme");
        DateTimeOffset Day(int n) => new DateTimeOffset(2026, 12, 2, 0, 0, 0, TimeSpan.Zero).AddDays(n);
        Assert.Null(ShareNoticeRules.GoalAsk(goal, Day(1), [], [], utc));
        Assert.Equal("acme", ShareNoticeRules.GoalAsk(goal, Day(2), [], [], utc)?.Company);
        var key = ShareNoticeRules.GoalKey(goal);
        Assert.NotNull(key);
        // Once for that goal.
        Assert.Null(ShareNoticeRules.GoalAsk(goal, Day(30), [key], [], utc));
        Assert.Null(ShareNoticeRules.GoalAsk(new LocalProgress.GoalType("Prep", interview, null), Day(3), [], [], utc));
        // A stale goal never asks.
        Assert.Null(ShareNoticeRules.GoalAsk(goal, Day(31), [], [], utc));
    }

    [Fact]
    public void TheGoalDoesNotAskWhenThatInterviewIsShared()
    {
        var utc = TimeZoneInfo.Utc;
        var interview = new DateTimeOffset(2026, 12, 2, 15, 0, 0, TimeSpan.Zero);
        var goal = new LocalProgress.GoalType("Prep", interview, "acme");
        var now = new DateTimeOffset(2026, 12, 6, 0, 0, 0, TimeSpan.Zero);
        LocalProgress.MyPost Post(string company, int y, int m, int d, string precision) =>
            new(new Experience(1, company, new DateTimeOffset(y, m, d, 0, 0, 0, TimeSpan.Zero), precision, now, []), "held");
        bool Asks(List<LocalProgress.MyPost> posts) => ShareNoticeRules.GoalAsk(goal, now, [], posts, utc) is not null;
        // Shared on the day.
        Assert.False(Asks([Post("acme", 2026, 12, 2, "day")]));
        // Shared as December.
        Assert.False(Asks([Post("acme", 2026, 12, 1, "month")]));
        // An earlier interview there.
        Assert.True(Asks([Post("acme", 2026, 11, 20, "day")]));
        // Another company.
        Assert.True(Asks([Post("other", 2026, 12, 3, "day")]));
    }

    [Fact]
    public void ALivePostHiddenLaterSaysNothing()
    {
        List<LocalProgress.MyPost> posts = [Mine(1, "live"), Mine(2, "unsent")];
        List<CommunityClient.PostState> changed = [new(1, "hidden", "Flagged"), new(2, "hidden", "Fix it")];
        Assert.Equal([2], ShareNoticeRules.FromStatusChanges(posts, changed).Select(n => n.Post));
    }

    [Fact]
    public void TheGoalsNoticeStandsInForTheCompanysCard()
    {
        Assert.True(new ShareNotice(new ShareNotice.KindType.Goal(DateTimeOffset.UtcNow), "acme", null).IsGoalAsk("acme"));
        Assert.False(new ShareNotice(new ShareNotice.KindType.Goal(DateTimeOffset.UtcNow), "acme", null).IsGoalAsk("other"));
        Assert.False(new ShareNotice(new ShareNotice.KindType.Live(), "acme", 1).IsGoalAsk("acme"));
    }

    [Fact]
    public void ACardSaysTheRoleOnce()
    {
        var post = new Experience(1, "acme", DateTimeOffset.UtcNow, "month", DateTimeOffset.UtcNow, [], role: "Software engineer", level: "Software Engineer III");
        Assert.Equal("Acme · Software Engineer III", FeedCard.Headline(post, "Acme"));
        post.Level = "L4";
        Assert.Equal("Acme · Software engineer L4", FeedCard.Headline(post, "Acme"));
    }

    // The feed's weeks

    [Fact]
    public void TheFeedIsGroupedByWeekThenMonth()
    {
        // A Thursday.
        var now = new DateTimeOffset(2026, 12, 10, 0, 0, 0, TimeSpan.Zero);
        static Experience Post(int id, int y, int m, int d)
        {
            var at = new DateTimeOffset(y, m, d, 0, 0, 0, TimeSpan.Zero);
            return new Experience(id, "acme", at, "month", at, []);
        }
        List<Experience> posts = [Post(1, 2026, 12, 3), Post(2, 2026, 12, 9), Post(3, 2026, 11, 2), Post(4, 2025, 12, 20), Post(5, 2026, 12, 7), Post(6, 2026, 11, 30)];
        var groups = FeedFilter.Groups(posts, now, TimeZoneInfo.Utc, DayOfWeek.Monday);
        Assert.Equal(["This week", "Last week", "November", "December 2025"], groups.Select(g => g.Title));
        Assert.Equal([[2, 5], [1, 6], [3], [4]], groups.Select(g => g.Posts.Select(p => p.Id).ToList()));
    }
}
