// The pure rules of History and Share, ported from mac/Tests/OpenGrindAppTests (FeedShareSettingsTests, FinalAuditTests, LastAuditTests, LearnAppTests).
// Missing: the tests that need the app model (a post put back in the form, starting over), which live in WinUI files. Share's steps are in
// ShareFlowTests.
using System.Runtime.CompilerServices;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

public class ReportShareTests
{
    private static string Where([CallerFilePath] string path = "") => path;

    [Fact]
    public void BlankDraftRoundIsInItsLists()
    {
        var round = new ShareDraft().Rounds[0];
        var categories = RoundWords.Categories.Select(c => c.Id).ToList();
        // The default category has a name on the round's tag.
        Assert.Contains(round.RoundCategory ?? "", categories);
        Assert.Contains(RoundWords.Stages, s => s.Id == round.RoundStage);
        // A round from before stage and category were two words reads as the taxonomy's own stage and category.
        foreach (var kind in Enum.GetValues<RoundKind>())
        {
            var older = new ShareDraft.DraftRound { Stage = null, Category = null, Kind = kind.Raw() };
            Assert.True(older.RoundCategory is null || categories.Contains(older.RoundCategory), kind.ToString());
            Assert.Contains(RoundWords.Stages, s => s.Id == older.RoundStage);
        }
    }

    [Fact]
    public void SignInForSharingSaysWhatAPostIsBeforeAnyoneSignsIn()
    {
        Assert.Equal("You can edit or delete your post later. It's anonymous unless you choose to show a name.", ShareFlow.SignInWords);
        var sheet = File.ReadAllText(Path.Combine(Path.GetDirectoryName(Where())!, "..", "OpenGrind.App", "Account", "SignInSheet.cs"));
        Assert.Contains("ShareFlow.SignInWords", sheet);
    }

    [Fact]
    public void EachStepChecksOnlyItsOwnFields()
    {
        var draft = new ShareDraft();
        Assert.Equal("Choose the company first.", ShareFlow.Problem(ShareStep.Interview, draft));
        draft.Company = "acme";
        // Step 1 doesn't ask for questions yet.
        Assert.Null(ShareFlow.Problem(ShareStep.Interview, draft));
        Assert.Equal("Add a question they asked.", ShareFlow.Problem(ShareStep.Asked, draft));
        // Share checks it all again.
        Assert.Equal("Add a question they asked.", ShareFlow.Problem(ShareStep.Review, draft));
    }

    [Fact]
    public void ARoundHasContentOnceAQuestionOrNotesAreIn()
    {
        var round = new ShareDraft.DraftRound();
        Assert.False(round.HasContent);
        round.Notes = "  \n";
        Assert.False(round.HasContent);
        round.Notes = "Follow-ups on caching";
        Assert.True(round.HasContent);
        round.Notes = "";
        round.Questions = [new Experience.QuestionRef(Title: "Two Sum")];
        Assert.True(round.HasContent);
    }

    [Fact]
    public void AnythingTypedOrAddedCountsAsADraft()
    {
        Assert.True(new ShareDraft().IsEmpty);
        Assert.False(new ShareDraft { Location = "Remote" }.IsEmpty);
        Assert.False(new ShareDraft { Outcome = "offer" }.IsEmpty);
        var rounds = new ShareDraft();
        rounds.Rounds.Add(new ShareDraft.DraftRound());
        // A round added by mistake is one to get rid of.
        Assert.False(rounds.IsEmpty);
    }

    [Fact]
    public void ACopyOfADraftIsChangedAlone()
    {
        var draft = new ShareDraft { Company = "acme" };
        draft.Rounds[0].Questions.Add(new Experience.QuestionRef(Id: "two-sum"));
        var copy = draft.Copy();
        copy.Company = "other";
        copy.Rounds[0].Questions.Clear();
        copy.Rounds.Add(new ShareDraft.DraftRound());
        Assert.Equal("acme", draft.Company);
        Assert.Single(draft.Rounds);
        Assert.Single(draft.Rounds[0].Questions);
    }

    [Fact]
    public void ThePostBeingPutBackInTheFormKeepsItsWords()
    {
        var asked = new Experience.QuestionRef(Id: "two-sum");
        List<Experience.Round> rounds =
        [
            new(2, "system-design", 60, questions: [], stage: "loop", category: "system-design"),
            new(1, "coding", 45, "Went fine", [asked], "phone", "dsa"),
        ];
        var post = new Experience(7, "amazon", DateTimeOffset.FromUnixTimeSeconds(1_800_000_000), "day", DateTimeOffset.UtcNow, rounds, "SDE", "II", "Seattle", "offer", "Be ready")
        {
            Family = "swe", Band = "mid",
        };
        var draft = new ShareDraft(post, "me");
        Assert.True(draft.Company == "amazon" && draft.Role == "SDE" && draft.Level == "II" && draft.Location == "Seattle");
        Assert.True(draft.Date == post.Date && draft.Precision == "day" && draft.Outcome == "offer" && draft.Notes == "Be ready");
        Assert.True(draft.Family == "swe" && draft.Band == "mid" && draft.Reopened == 7);
        // It went out anonymously, so it stays that way.
        Assert.True(draft.Anonymous);
        // In the order they happened.
        Assert.Equal(["phone", "loop"], draft.Rounds.Select(r => r.RoundStage));
        Assert.True(draft.Rounds[0].Notes == "Went fine" && draft.Rounds[0].Questions.SequenceEqual([asked]) && draft.Rounds[0].Minutes == 45);
        post.Name = "pat";
        Assert.True(new ShareDraft(post, "me").ShownName == "pat" && !new ShareDraft(post, "me").Anonymous);
    }

    [Fact]
    public void ChangingTheCompanyDropsWordsPickedFromTheOldLadderAndKeepsTypedOnes()
    {
        var picked = new ShareDraft { Role = "Software engineer", Level = "SDE II", Family = "swe", Band = "mid" };
        picked.LeaveLadder();
        Assert.True(picked.Role == "" && picked.Level == "" && picked.Family is null && picked.Band is null);
        var typed = new ShareDraft { Role = "Builder", Level = "L9" };
        typed.LeaveLadder();
        Assert.True(typed.Role == "Builder" && typed.Level == "L9");
    }

    [Fact]
    public void HistoryFiltersByKindInTheKindsOrder()
    {
        Assert.Equal(["All", "Learn", "Practice", "Interview"], HistoryFilter.AllCases.Select(f => f.Title));
        Assert.Equal([null, SessionKind.Learn, SessionKind.Practice, SessionKind.Interview], HistoryFilter.AllCases.Select(f => f.Kind));
        Assert.All(HistoryFilter.AllCases, f => Assert.Equal(f, HistoryFilter.FromRaw(f.Raw)));
        Assert.Null(HistoryFilter.FromRaw("help"));
    }
}
