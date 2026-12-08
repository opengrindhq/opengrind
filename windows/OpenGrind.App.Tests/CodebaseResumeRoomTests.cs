using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

// Twin of mac/Tests/OpenGrindAppTests/CodebaseResumeRoomTests.swift, for what doesn't need the room's `PracticeModel` or the app's model, which
// this project can't compile: the Mac's tests press Back, Resume and Finish through them; here the same steps drive the store, the session and
// the room as `PracticeModel+Resume.cs` and `AppModel+Resume.cs` do, and the model's own parts are checked in the VM's tour.

/// A Codebase practice kept to resume, in the app: Back keeps it unfinished, Resume opens the room as it was left, Finish on it reads the whole
/// practice, starting fresh asks before it is thrown away, and an Interview is never kept. Every model is a stand-in.
public class CodebaseResumeRoomTests
{
    /// Works in the room and keeps it, as Back's Leave does: what `PracticeModel.KeepCodebaseNow` writes.
    private static SessionHistoryEntry WorkAndLeave(SessionStore store, CodebaseRoom room, CodebaseSession session)
    {
        session.Edit("pkg/a.py", "x = 3\n");
        var files = room.Files with { };
        files.SetText("x = 3\n", "pkg/a.py");
        files.Open("pkg/a.py");
        files.Open("solution.py");
        files.Open("pkg/a.py");
        room.Files = files;
        room.KickoffClosed = true;
        room.SetDraft("none", "a draft of no question is dropped");
        Assert.True(room.HasWork);
        Assert.True(CodebaseResume.Keeps(interview: false, assessment: false));
        var resume = new CodebaseResume(
            session.Progress.OpenCount, session.Phases.Count, 42, [.. session.Progress.Passed], [.. room.Files.OpenFiles], room.Files.ActiveFile,
            new Dictionary<string, string>(room.AnswerDrafts), kickoffClosed: room.KickoffClosed || room.HasStarted);
        store.KeepCodebasePractice(session.Attempt(), resume, room.Question, DateTimeOffset.FromUnixTimeSeconds(1_800_000_000), null, new OpenGrindSettings());
        return Assert.Single(store.History());
    }

    /// What Resume does once the question is read: a new session brought back, and the room over it restored.
    private static (CodebaseRoom Room, CodebaseSession Session) Resumed(CodebaseKept kept)
    {
        var (_, session) = Codebase.Room(kept.Format);
        session.Resume(kept.Attempt, kept.Resume.GatePassed, kept.Resume.RevealedKeys);
        var room = new CodebaseRoom(session);
        room.Restore(kept.Resume);
        return (room, session);
    }

    [Fact]
    public void BackKeepsThePracticeAndResumeRestoresEachPart()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var (room, before) = Codebase.Room(CodebaseFormat.OnYourOwn);
        var entry = WorkAndLeave(store, room, before);
        var kept = entry.Kept!;
        Assert.False(entry.IsComplete); // unfinished: it counts for nothing yet
        Assert.Equal(["pkg/sheet.py", "pkg/a.py", "solution.py"], kept.OpenFiles);
        Assert.Equal("pkg/a.py", kept.ActiveFile);
        Assert.True(kept.KickoffClosed);
        Assert.Equal((1, 3), (kept.Step, kept.Steps));
        var (resumed, session) = Resumed(SessionStore.Kept(entry)!);
        Assert.Equal("x = 3\n", session.Project.Files["pkg/a.py"]); // the files as edited
        Assert.Equal(kept.OpenFiles, resumed.Files.OpenFiles); // the tabs and the file on screen
        Assert.Equal("pkg/a.py", resumed.Files.ActiveFile);
        Assert.Equal(before.Log.Lines, session.Log.Lines); // the work log
        Assert.Empty(resumed.AnswerDrafts); // only the question's own drafts come back
        Assert.Equal(CodebaseFormat.OnYourOwn, resumed.Format);
        Assert.Equal("x = 1\n", resumed.Start["pkg/a.py"]); // the changes are against the round's own start
        Assert.Equal(SessionStore.Kept(entry)!.Attempt.Seconds, session.Attempt().Seconds, 3); // the session's clock carries on from where it was kept
    }

    [Fact]
    public async Task FinishOnAResumedPracticeReadsTheWholePractice()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var (room, before) = Codebase.Room(CodebaseFormat.OnYourOwn);
        var entry = WorkAndLeave(store, room, before);
        var (_, session) = Resumed(SessionStore.Kept(entry)!);
        session.Edit("solution.py", "import pkg\nprint(pkg)\n");
        await session.Finish();
        var id = store.SaveCodebasePractice(session.Attempt(), session.Question, entry.Record.StartedAt, null, null, new OpenGrindSettings(),
            kept: new SessionDirectory(entry.Directory)).Id;
        Assert.Equal(entry.Id, id); // finished where it was kept
        var only = Assert.Single(store.History());
        Assert.True(only.IsComplete);
        Assert.Null(only.Kept);
        var saved = new SessionDirectory(entry.Directory).ReadCodebase()!;
        Assert.Contains(saved.Log, l => l.Action is CodebaseAction.Edit { File: "pkg/a.py" });
        Assert.Contains(saved.Log, l => l.Action is CodebaseAction.Edit { File: "solution.py" }); // the work log has both sittings
    }

    [Fact]
    public void StartingFreshAsksBeforeDiscardingTheKeptPractice()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var (room, session) = Codebase.Room(CodebaseFormat.OnYourOwn);
        var entry = WorkAndLeave(store, room, session);
        // Another kept on the same question (a language's Start over keeps one per language).
        var other = SessionStore.Kept(entry)!;
        store.KeepCodebasePractice(other.Attempt, other.Resume, Codebase.Question(), DateTimeOffset.UtcNow, null, new OpenGrindSettings());
        Assert.NotNull(store.KeptCodebasePractice("cb-fixture"));
        Assert.True(SetupModel.AsksBeforeStartingFresh(SessionKind.Practice, hasKept: true)); // Start asks first
        Assert.False(SetupModel.AsksBeforeStartingFresh(SessionKind.Practice, hasKept: false));
        Assert.False(SetupModel.AsksBeforeStartingFresh(SessionKind.Interview, hasKept: true));
        Assert.All(store.History(), e => Assert.NotNull(e.Kept)); // nothing is thrown away until asked
        // What Throw away and start does: every kept practice on the question goes.
        foreach (var each in store.KeptCodebasePractices("cb-fixture")) store.Delete(each.Entry.Id);
        Assert.Empty(store.History());
    }

    [Fact]
    public void AnInterviewIsNotKeptToResume()
    {
        Assert.False(CodebaseResume.Keeps(interview: true, assessment: false)); // an Interview ends when it is left
        Assert.False(CodebaseResume.Keeps(interview: false, assessment: true)); // as does the online assessment
        Assert.True(CodebaseResume.Keeps(interview: false, assessment: false));
    }

    [Fact]
    public void TheKeptLineSaysHowFarAndWhen()
    {
        var resume = new CodebaseResume(2, 3, 14 * 60, ["fix"], [], "a.py", updatedAt: DateTimeOffset.FromUnixTimeSeconds(0));
        Assert.Equal("On your own · step 2 of 3 · 14 min in · kept 2 hours ago",
            Format.KeptLine(CodebaseFormat.OnYourOwn, resume, DateTimeOffset.FromUnixTimeSeconds(2 * 3600 + 5)));
        Assert.Equal("just now", Format.KeptAgo(DateTimeOffset.FromUnixTimeSeconds(0), DateTimeOffset.FromUnixTimeSeconds(30)));
        Assert.Equal("3 days ago", Format.KeptAgo(DateTimeOffset.FromUnixTimeSeconds(0), DateTimeOffset.FromUnixTimeSeconds(86_400 * 3)));
    }
}
