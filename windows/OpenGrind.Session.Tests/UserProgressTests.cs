// Ported in part: the save, load, day and flag tests, with a sample progress that holds only what is ported (marks, lists, pins, goal).
// Left out: aPostWithNoClientIDKeepsTheSameOneEveryTimeItIsSaved, aPostKeepsTheNameTheCompanyWasTypedAs (posts),
// anUnreadableProgressFileIsKeptAndTheRestStillImports, oneBadPartCostsThatPartAndNotTheRestOfTheImport, theFirstLaunchBringsTheOldFilesIn,
// aDamagedStartingFileMissingEverythingStillOpens (LegacyImport, History). In
// everythingInLocalProgressComesBackFromUserDB the checks of posts, taps, the draft and saved posts are left out with their parts.
using OpenGrind.Data;
using OpenGrind.Dossier;

namespace OpenGrind.Session.Tests;

public class UserProgressTests
{
    internal static readonly DateTimeOffset When = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

    internal static UserStore Store(string directory, Action<SQLiteDatabase>? seed = null) =>
        UserStore.Open(new UserStoreConfig(directory, UserSchema.Bundled(), null, _ => long.MaxValue), seed);

    /// The start of a day in this PC's own time zone.
    internal static DateTimeOffset StartOfDay(DateTimeOffset date)
    {
        var local = TimeZoneInfo.ConvertTime(date, TimeZoneInfo.Local).Date;
        return new DateTimeOffset(local, TimeZoneInfo.Local.GetUtcOffset(local));
    }

    internal static LocalProgress SampleProgress()
    {
        return new LocalProgress
        {
            Marks = new Dictionary<string, LocalProgress.Mark>
            {
                ["two-sum"] = new LocalProgress.Mark(QuestionStatus.Solved, When),
                ["lru-cache"] = new LocalProgress.Mark(QuestionStatus.Attempted, When.AddSeconds(60)),
            },
            MyLists =
            [
                new CatalogLists.List(
                    "mine-a", "Warm-ups", CatalogLists.Kind.Mine, "Easy first",
                    [
                        new CatalogLists.Group("Arrays", [new CatalogLists.Item("two-sum")], [new CatalogLists.Group("Hash maps", [new CatalogLists.Item("group-anagrams")])]),
                        new CatalogLists.Group("Trees", [new CatalogLists.Item("invert-tree")]),
                    ]),
                new CatalogLists.List("mine-b", "Flat", CatalogLists.Kind.Mine, "", Items: [new CatalogLists.Item("lru-cache"), new CatalogLists.Item("two-sum")]),
            ],
            PinnedLists = ["blind-75", "mine-a"],
            PinnedCompanies = ["acme", "globex"],
            Goal = new LocalProgress.GoalType("Onsite", StartOfDay(DateTimeOffset.FromUnixTimeSeconds(1_799_971_200)), "acme", "software", "mid", "mine-a"),
        };
    }

    [Fact]
    public void EverythingInLocalProgressComesBackFromUserDB()
    {
        using var scratch = new Scratch();
        var user = Store(scratch.Url);
        var progress = new UserProgressStore(user);
        var saved = SampleProgress();
        progress.Save(saved, new LocalProgress());
        user.Close();
        var again = new UserProgressStore(Store(scratch.Url)).Load();
        Assert.True(ProgressSame.Marks(saved.Marks, again.Marks));
        Assert.True(ProgressSame.Lists(saved.MyLists, again.MyLists));
        Assert.Equal(saved.PinnedLists, again.PinnedLists);
        Assert.Equal(saved.PinnedCompanies.ToHashSet(), again.PinnedCompanies.ToHashSet());
        Assert.Equal(saved.Goal, again.Goal);
        Assert.Equal(saved.LastList, again.LastList);
    }

    [Fact]
    public void ASaveWritesOnlyWhatChangedAndDeletesWhatWasRemoved()
    {
        using var scratch = new Scratch();
        var user = Store(scratch.Url);
        var store = new UserProgressStore(user);
        var old = SampleProgress();
        store.Save(old, new LocalProgress());
        var progress = old with { Marks = old.Marks.Where(m => m.Key != "two-sum").ToDictionary(m => m.Key, m => m.Value), PinnedCompanies = [] };
        store.Save(progress, old);
        Assert.Equal(["lru-cache"], store.Load().Marks.Keys.Order(StringComparer.Ordinal).ToArray());
        Assert.Empty(store.Load().PinnedCompanies);
        Assert.True(ProgressSame.Lists(old.MyLists, store.Load().MyLists), "an untouched table is left alone");
    }

    [Fact]
    public void SavingWaitsWhenTheFileIsNewerThanTheApp()
    {
        using var scratch = new Scratch();
        var user = Store(scratch.Url);
        user.Database!.SetUserVersion(99);
        user.Close();
        var newer = Store(scratch.Url);
        Assert.Equal(UserMode.ReadOnly, newer.Mode);
        var store = new UserProgressStore(newer);
        Assert.False(store.CanSave);
        Assert.False(store.Save(SampleProgress(), new LocalProgress()));
        Assert.Empty(store.Load().Marks);
    }

    // Flags

    [Fact]
    public void AFlagKeepsItsNoteInTheOutboxUntilItIsSent()
    {
        using var scratch = new Scratch();
        var user = Store(scratch.Url);
        var store = new UserFlagStore(user);
        var flag = new LocalQuestionFlag("bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb", "lru-cache", "statement", note: "the second example is off", at: When);
        store.Save([flag]);
        Assert.Equal(1, user.Database?.ScalarInt("SELECT count(*) FROM outbox WHERE kind = 'flagQuestion'"));
        Assert.Equal("the second example is off", store.Load().FirstOrDefault()?.Note);
        Assert.True(store.Load().FirstOrDefault()?.IsUnsent);
        // Sent: the server has it, the words go.
        flag = flag with { Status = LocalQuestionFlag.Open, Note = null };
        store.Save([flag]);
        Assert.Equal(0, user.Database?.ScalarInt("SELECT count(*) FROM outbox"));
        Assert.Null(store.Load().FirstOrDefault()?.Note);
        Assert.Equal("open", store.Load().FirstOrDefault()?.Status);
        // Discarded.
        store.Save([]);
        Assert.Empty(store.Load());
    }

    [Fact]
    public void SavingAFlagKeepsTheOutboxRowsRetryState()
    {
        using var scratch = new Scratch();
        var user = Store(scratch.Url);
        var store = new UserFlagStore(user);
        var flag = new LocalQuestionFlag("bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb", "lru-cache", "other", note: "x", at: When);
        store.Save([flag]);
        user.Database?.Execute("UPDATE outbox SET tries = 3, next_at = '2026-11-08T10:00:00Z'");
        var edited = flag with { Note = "x, and more" };
        store.Save([edited]);
        Assert.Equal(3, user.Database?.ScalarInt("SELECT tries FROM outbox"));
        Assert.Equal("x, and more", store.Load().FirstOrDefault()?.Note);
    }

    [Fact]
    public void AFlagWrittenWhileSavingIsPausedSaysSoInsteadOfPretendingToSave()
    {
        using var scratch = new Scratch();
        var user = Store(scratch.Url);
        user.Database!.SetUserVersion(99);
        user.Close();
        var newer = Store(scratch.Url);
        Assert.Throws<UserProgressError.SavingPaused>(() =>
            new UserFlagStore(newer).Save([new LocalQuestionFlag(null, "q", "other", note: "words", at: When)]));
    }

    [Fact]
    public void AFailedImportMakesNoFileAndTheNextLaunchTriesAgain()
    {
        using var scratch = new Scratch();
        var failed = Store(scratch.Url, _ => throw new InvalidOperationException("boom"));
        Assert.Equal(UserMode.Unavailable, failed.Mode);
        Assert.False(File.Exists(scratch.File("user.db")));
        var retry = Store(scratch.Url, db => db.Execute("INSERT INTO follow VALUES ('acme')"));
        Assert.Equal(UserMode.ReadWrite, retry.Mode);
        Assert.Equal(1, retry.Database?.ScalarInt("SELECT count(*) FROM follow"));
    }

    [Theory]
    [InlineData("America/Los_Angeles")]
    [InlineData("Asia/Kolkata")]
    [InlineData("Pacific/Auckland")]
    [InlineData("UTC")]
    public void AGoalDayIsTheLocalCalendarDayAtAnyTimeOfDay(string zoneName)
    {
        var zone = TestEnvironment.Zone(zoneName);
        // 10:30 on 29 Nov, local: the UTC day can be the 28th or the 29th, and the local day must come back.
        var local = new DateTime(2026, 11, 29, 10, 30, 0, DateTimeKind.Unspecified);
        var picked = new DateTimeOffset(local, zone.GetUtcOffset(local));
        var text = UserProgressStore.DayString(picked, zone);
        Assert.Equal("2026-11-29", text);
        var back = UserProgressStore.Day(text, zone)!.Value;
        var inZone = TimeZoneInfo.ConvertTime(back, zone);
        Assert.Equal((2026, 11, 29), (inZone.Year, inZone.Month, inZone.Day));
        Assert.Equal(TimeSpan.Zero, inZone.TimeOfDay);
    }

    [Fact]
    public void AnUnreadableFlagsFileIsKeptAndReported()
    {
        // The Mac's LegacyImport brings its old flags.json into user.db; Windows never had that file, so it has no import.
        Assert.Skip("LegacyImport reads the Mac's old files; Windows never wrote flags.json");
    }

    [Fact]
    public void AStatusStoredForAQuestionComesBackAndIsReplacedByTheNext()
    {
        using var scratch = new Scratch();
        var user = Store(scratch.Url);
        var store = new UserProgressStore(user);
        store.SetStatus(QuestionStatus.Attempted, null, "two-sum");
        store.SetStatus(QuestionStatus.Solved, When, "lru-cache");
        Assert.Equal(QuestionStatus.Attempted, store.Statuses()["two-sum"]);
        store.SetStatus(QuestionStatus.SolvedWithHelp, When, "two-sum");
        var statuses = store.Statuses();
        Assert.Equal(QuestionStatus.SolvedWithHelp, statuses["two-sum"]);
        Assert.Equal(QuestionStatus.Solved, statuses["lru-cache"]);
        Assert.Equal(UserTime.String(When), user.Database!.ScalarText("SELECT last_solved FROM question_status WHERE question_id = 'two-sum'"));
    }

    [Fact]
    public void ACalendarDayThatIsNotADayReadsAsNone()
    {
        Assert.Null(UserProgressStore.Day("soon"));
        Assert.Null(UserProgressStore.Day("2026-13-40"));
    }
}
