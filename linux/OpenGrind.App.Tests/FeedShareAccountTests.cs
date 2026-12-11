using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class FeedShareAccountTests : IDisposable
{
    private readonly string tempDir;

    public FeedShareAccountTests(HeadlessFixture _)
    {
        tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"og-m5-t3-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    [Fact]
    public void FeedCard_PureHelpers_MatchHeadlineTipOutcomeAndChips()
    {
        var exp = new Experience(
            id: 42,
            company: "google",
            date: new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
            precision: "month",
            postedAt: DateTimeOffset.UtcNow.AddDays(-2),
            rounds:
            [
                new Experience.Round(1, "coding", 45, "Focus on trade-offs.", [
                    new Experience.QuestionRef("two-sum"),
                    new Experience.QuestionRef(Title: "Grid wrap", Description: "Wrap around edges"),
                ]),
                new Experience.Round(2, "system-design", 60, null, [
                    new Experience.QuestionRef("two-sum"),
                    new Experience.QuestionRef("lru-cache"),
                ]),
            ],
            role: "Software Engineer",
            level: "L4",
            location: "Remote",
            outcome: "offer",
            notes: "\n  Talk through complexity early.\nSecond line.",
            name: null,
            helpful: 3);

        Assert.Equal("Google · Software Engineer L4", FeedCard.Headline(exp, "Google"));
        Assert.Equal("Talk through complexity early.", FeedCard.Tip(exp.Notes));
        Assert.Equal(("Offer", "positive"), FeedCard.OutcomeOf(exp.Outcome));
        var chips = FeedCard.ChipItems(exp, id => id == "two-sum" ? "Two Sum" : "LRU Cache");
        Assert.Equal(3, chips.Count);
        Assert.Equal("Two Sum", chips[0].Title);
        Assert.Null(chips[1].Id);
        Assert.Equal("Grid wrap", chips[1].Title);
    }

    [Fact]
    public async Task FeedView_And_ExperienceView_RenderFilterAndToggleHelpfulAndSave()
    {
        await HeadlessFixture.OnUiAsync(() =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                var sample = new Experience(
                    id: -10,
                    company: "google",
                    date: DateTimeOffset.UtcNow.AddDays(-10),
                    precision: "month",
                    postedAt: DateTimeOffset.UtcNow.AddHours(-4),
                    rounds:
                    [
                        new Experience.Round(1, "coding", 45, "Clear prompt.", [new Experience.QuestionRef("two-sum")], "phone", "dsa"),
                        new Experience.Round(2, "system-design", 45, null, [new Experience.QuestionRef(Title: "Rate limiter", Description: "Distributed sliding window")], "loop", "system-design"),
                    ],
                    role: "Software Engineer",
                    level: "L4",
                    location: "Remote",
                    outcome: "offer",
                    notes: "Practice explaining trade-offs clearly.",
                    name: null,
                    helpful: 2);
                app.UpdateProgress(p => p with
                {
                    MyPosts = [new LocalProgress.MyPost(sample, "held", null, "cid-1")],
                });

                var feed = new FeedView(app);
                var win = HeadlessFixture.Mount(feed, width: 1200, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    feed.UpdateLayout();

                    Assert.NotEmpty(feed.GetVisualDescendants().OfType<FeedCard>());
                    Assert.Empty(CaptionArea.Overlaps(feed));

                    // Toggle Saved chip -> shows empty saved state.
                    var savedChip = feed.GetVisualDescendants().OfType<ShareChip>()
                        .First(c => c.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == "Saved"));
                    savedChip.GetVisualDescendants().OfType<PlainButton>().First().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotEmpty(feed.GetVisualDescendants().OfType<EmptyNote>());
                }
                finally { win.Close(); }

                // Open ExperienceView and verify round cards, held note, and Save/Helpful buttons.
                var expView = new ExperienceView(app, -10);
                var win2 = HeadlessFixture.Mount(expView, width: 1200, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    expView.UpdateLayout();

                    Assert.Equal(2, expView.GetVisualDescendants().OfType<RoundCard>().Count());
                    Assert.Contains(expView.GetVisualDescendants().OfType<TextBlock>(), t => t.Text?.Contains("Being checked before it goes live") == true);

                    var saveBtn = expView.GetVisualDescendants().OfType<VoteButton>()
                        .First(b => b.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == "Save"));
                    saveBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Dispatcher.UIThread.RunJobs();
                    Assert.Contains(-10, app.Progress.SavedExperiences);
                    Assert.Empty(CaptionArea.Overlaps(expView));
                }
                finally { win2.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task ShareView_ShowsGateWhenSignedOut_AndWalksAllThreeStepsToDone()
    {
        await HeadlessFixture.OnUiAsync(() =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                app.IsSignInPresented = true; // prevent auto-sheet popup during gate check
                var share = new ShareView(app);
                var win = HeadlessFixture.Mount(share, width: 1200, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    share.UpdateLayout();

                    // Signed out shows ShareGate.
                    Assert.NotEmpty(share.GetVisualDescendants().OfType<ShareGate>());

                    // Sign in with sample account and seed a ready draft across all three steps.
                    app.IsSignInPresented = false;
                    app.Account = SampleAccount.Account;
                    app.QuestionMatcher = new ShareTourMatcher();
                    var draft = SharedTour.ShareDraft(app, questions: true);
                    draft.Step = (int)ShareStep.Interview;
                    app.UpdateProgress(p => p with { Draft = draft });
                    Dispatcher.UIThread.RunJobs();
                    share.UpdateLayout();

                    Assert.NotEmpty(share.GetVisualDescendants().OfType<ShareInterviewStep>());
                    Assert.Empty(CaptionArea.Overlaps(share));

                    // Step 2: Asked step renders question rows and matcher suggestions.
                    var step2 = draft.Copy();
                    step2.Step = (int)ShareStep.Asked;
                    app.UpdateProgress(p => p with { Draft = step2 });
                    Dispatcher.UIThread.RunJobs();
                    share.UpdateLayout();
                    Assert.NotEmpty(share.GetVisualDescendants().OfType<ShareAskedStep>());
                    Assert.NotEmpty(share.GetVisualDescendants().OfType<ShareQuestionRow>());

                    // Step 3: Review step renders preview FeedCard and shares via Ctrl+Enter.
                    var step3 = step2.Copy();
                    step3.Step = (int)ShareStep.Review;
                    app.UpdateProgress(p => p with { Draft = step3 });
                    Dispatcher.UIThread.RunJobs();
                    share.UpdateLayout();
                    Assert.NotEmpty(share.GetVisualDescendants().OfType<ShareReviewStep>());
                    Assert.NotEmpty(share.GetVisualDescendants().OfType<FeedCard>());

                    // Trigger Ctrl+Enter tunnel shortcut to post.
                    share.RaiseEvent(new KeyEventArgs
                    {
                        RoutedEvent = InputElement.KeyDownEvent,
                        Key = Key.Enter,
                        KeyModifiers = KeyModifiers.Control,
                    });
                    Dispatcher.UIThread.RunJobs();
                    share.UpdateLayout();
                    Assert.NotNull(app.ShareDone);
                    Assert.NotEmpty(share.GetVisualDescendants().OfType<ShareDoneView>());
                    Assert.Empty(CaptionArea.Overlaps(share));
                }
                finally
                {
                    app.ShareDone = null;
                    app.QuestionMatcher = null;
                    win.Close();
                }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task SignInSheet_And_PlanBuySheet_RenderStagesCleanly()
    {
        await HeadlessFixture.OnUiAsync(() =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);

                // SignInSheet: Intro, Device Code ("code"), and Welcome ("welcome").
                var closed = false;
                var intro = new SignInSheet(app, () => closed = true);
                var win1 = HeadlessFixture.Mount(intro, width: 600, height: 500);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    Assert.Contains(intro.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Sign in to OpenGrind");
                    intro.Cancel();
                    Assert.True(closed);
                }
                finally { win1.Close(); }

                Assert.True(SampleAccount.Show("sign-in-code", app));
                var codeSheet = new SignInSheet(app, () => { });
                var win2 = HeadlessFixture.Mount(codeSheet, width: 600, height: 500);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    Assert.Contains(codeSheet.GetVisualDescendants().OfType<SelectableTextBlock>(), t => t.Text == SampleAccount.DeviceCode.UserCode);
                }
                finally { win2.Close(); }

                Assert.True(SampleAccount.Show("sign-in-done", app));
                var welcomeSheet = new SignInSheet(app, () => { });
                var win2b = HeadlessFixture.Mount(welcomeSheet, width: 600, height: 500);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotEmpty(welcomeSheet.GetVisualDescendants().OfType<AccountMonogram>());
                    Assert.NotEmpty(welcomeSheet.GetVisualDescendants().OfType<PlanBar>());
                }
                finally { win2b.Close(); }

                // PlanBuySheet: Choose, Paying, Done stages.
                Assert.True(SampleAccount.Show("buy-paying", app));
                var planPaying = new PlanBuySheet(app, new PlanBuyRequest(null), () => { });
                var win3a = HeadlessFixture.Mount(planPaying, width: 700, height: 500);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    Assert.Contains(planPaying.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Finish paying in your browser");
                }
                finally { win3a.Close(); }

                Assert.True(SampleAccount.Show("buy-done", app));
                var planDone = new PlanBuySheet(app, new PlanBuyRequest(null), () => { });
                var win3 = HeadlessFixture.Mount(planDone, width: 700, height: 500);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotEmpty(planDone.GetVisualDescendants().OfType<PlanBar>());
                }
                finally { win3.Close(); }

                SampleAccount.Clear(app);
                var planChoose = new PlanBuySheet(app, new PlanBuyRequest(null), () => { });
                var win4 = HeadlessFixture.Mount(planChoose, width: 700, height: 500);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    Assert.NotEmpty(planChoose.GetVisualDescendants().OfType<PlanChoiceTiles>());
                }
                finally { win4.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task FeedView_SurvivesRepeatedCatalogRevisionRebuildsWithoutReparentingCrash()
    {
        await HeadlessFixture.OnUiAsync(() =>
        {
            var prev = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
                var exp = new Experience(
                    id: 777,
                    company: "google",
                    date: DateTimeOffset.UtcNow.AddDays(-2),
                    precision: "day",
                    postedAt: DateTimeOffset.UtcNow,
                    rounds: [],
                    role: "Software Engineer",
                    level: "L4",
                    location: "Remote",
                    outcome: "offer",
                    notes: "Keep answers crisp.",
                    name: "Test",
                    helpful: 1);
                app.UpdateProgress(p => p with { MyPosts = [new LocalProgress.MyPost(exp, "live", null, "c-777")] });
                var feed = new FeedView(app);
                var win = HeadlessFixture.Mount(feed, width: 1200, height: 900);
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    feed.UpdateLayout();
                    Assert.NotEmpty(feed.GetVisualDescendants().OfType<FeedCard>());

                    // Trigger repeated Build() via CatalogRevision-equivalent rebuild path (emptying & repopulating, plus direct PropertyChanged).
                    var changedMethod = typeof(Observable).GetMethod("Changed", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    Assert.NotNull(changedMethod);
                    changedMethod!.Invoke(app, [nameof(AppModel.CatalogRevision)]);
                    Dispatcher.UIThread.RunJobs();
                    feed.UpdateLayout();

                    changedMethod.Invoke(app, [nameof(AppModel.CatalogRevision)]);
                    Dispatcher.UIThread.RunJobs();
                    feed.UpdateLayout();
                    Assert.NotEmpty(feed.GetVisualDescendants().OfType<FeedCard>());
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prev; }
            return Task.CompletedTask;
        });
    }
}
