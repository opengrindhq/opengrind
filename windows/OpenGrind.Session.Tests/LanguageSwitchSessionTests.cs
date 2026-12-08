using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// A language switch through the session: what the engine runs, and what is saved.
public class LanguageSwitchSessionTests
{
    internal const string Python = "def has_pair_with_gap(nums, k):\n    seen = set()\n    return False\n";
    internal const string Java = "class Solution {\n    public boolean hasPairWithGap(int[] nums, int k) {\n        return false;\n    }\n}\n";

    internal static InterviewSession Session(string root, FakeCodeRunner runner)
    {
        var (models, _) = InterviewSessionTests.ScriptedModels();
        return new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models), runner: runner, store: new SessionStore(root)));
    }

    [Fact]
    public async Task RunsFollowTheLanguageAndEverythingIsSaved()
    {
        using var temp = new TemporaryDirectory();
        var runner = new FakeCodeRunner(languages: [.. CodeLanguage.Programming]);
        var session = Session(temp.Url, runner);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);

        await session.CodeChanged(Python);
        await session.RunTests(Python);
        var javaStarter = ProblemCatalog.StarterCode(Fixtures.Dossier(), CodeLanguage.Java);
        await session.SwitchLanguage(CodeLanguage.Java, javaStarter, Python);
        await session.RunTests(Java);
        Assert.Equal([CodeLanguage.Python, CodeLanguage.Java], runner.RunLanguages);
        await FixtureWaiting.Eventually("the event line", () =>
            session.LatestSnapshot?.Transcript.Any(e => e.Text == "[the candidate switched the editor to Java]") ?? false);

        session.SetCodeSource(() => Task.FromResult<string?>(Java));
        var result = await session.End(generateReport: false);
        Assert.Equal(Java, result.FinalCode); // the final code is the language in use at the end
        Assert.Equal(CodeLanguage.Java, result.Outcome.FinalLanguage);

        var store = new SessionStore(temp.Url);
        var saved = store.Load(result.Directory!.Id);
        Assert.Equal(CodeLanguage.Python, saved.Entry.Record.Language); // config.json keeps the starting language
        Assert.True(saved.Entry.Language == CodeLanguage.Java && saved.Entry.SwitchedLanguage);
        var files = Directory.GetFiles(saved.Directory.CodeDirectory).Select(Path.GetFileName).ToList();
        Assert.True(files.Any(f => f!.EndsWith(".py")) && files.Any(f => f!.EndsWith(".java")));
        Assert.Equal(CodeLanguage.Java, saved.CodeSnapshots[^1].Language);
        Assert.Contains(saved.CodeSnapshots, s => s.Code == Python && s.Language is null);
        Assert.Equal([new CodeDraft(CodeLanguage.Python, Python)], saved.Directory.ReadDrafts()); // the Python draft is kept beside the final code
        var input = saved.ReportInput!;
        Assert.True(input.FinalLanguage == CodeLanguage.Java && input.LanguageSwitches?.Count == 1);

        var events = saved.Events();
        Assert.Contains(events, e => e.Kind is SessionEvent.KindType.LanguageChanged { From: CodeLanguage.Python, To: CodeLanguage.Java });
    }

    [Fact]
    public async Task AnInterviewThatNeverSwitchesSavesNothingNew()
    {
        using var temp = new TemporaryDirectory();
        var session = Session(temp.Url, new FakeCodeRunner());
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        session.SetCodeSource(() => Task.FromResult<string?>(Python));
        var result = await session.End(generateReport: false);
        Assert.Null(result.Outcome.FinalLanguage);
        var saved = new SessionStore(temp.Url).Load(result.Directory!.Id);
        Assert.False(Directory.Exists(saved.Directory.DraftsDirectory));
        Assert.True(saved.Entry.Language == CodeLanguage.Python && !saved.Entry.SwitchedLanguage);
        Assert.Null(saved.ReportInput?.LanguageSwitches);
    }

    [Fact]
    public void CodeFilesTakeEachSnapshotsLanguage()
    {
        using var temp = new TemporaryDirectory();
        var directory = new SessionDirectory(temp.Url);
        directory.WriteCode([new CodeSnapshot(10, "a = 1"), new CodeSnapshot(20, "int a;", CodeLanguage.Cpp)], CodeLanguage.Python);
        var names = Directory.GetFiles(directory.CodeDirectory).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(["0010.py", "0020.cpp"], names);
        Assert.Equal([null, CodeLanguage.Cpp], directory.ReadCode(CodeLanguage.Python).Select(s => s.Language));
    }

    [Fact]
    public void TheEndReplacesOnlyAStaleSnapshotOfTheSameLanguage()
    {
        var pythonLeft = new CodeSnapshot(300, "py");
        Assert.Equal([pythonLeft, new CodeSnapshot(300, "java", CodeLanguage.Java)],
            InterviewSession.Timeline([pythonLeft], "java", 300, CodeLanguage.Java)); // the draft left behind stays
        var staleJava = new CodeSnapshot(300, "jav", CodeLanguage.Java);
        Assert.Equal([pythonLeft, new CodeSnapshot(300, "java", CodeLanguage.Java)],
            InterviewSession.Timeline([pythonLeft, staleJava], "java", 300, CodeLanguage.Java));
    }

    [Fact]
    public void APracticeAttemptRecordsTheFinalLanguageAndKeepsItsDrafts()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var outcome = PracticeStoreTests.Outcome();
        outcome.FinalLanguage = CodeLanguage.JavaScript;
        outcome.LanguageSwitches = [new LanguageSwitch(120, CodeLanguage.Python, CodeLanguage.JavaScript)];
        var directory = store.SavePractice(PracticeStoreTests.Record(), outcome, drafts: [new CodeDraft(CodeLanguage.Python, Python)]);
        var entry = store.History().First();
        Assert.Equal(CodeLanguage.JavaScript, entry.Practice?.FinalLanguage);
        Assert.True(entry.Language == CodeLanguage.JavaScript && entry.SwitchedLanguage);
        Assert.Equal(CodeLanguage.Python, entry.Record.Language);
        Assert.Equal([new CodeDraft(CodeLanguage.Python, Python)], directory.ReadDrafts());
        Assert.True(File.Exists(Path.Combine(directory.DraftsDirectory, "solution.py")));
    }

    [Fact]
    public void OlderOutcomesAndAttemptsReadAsTheStartingLanguage()
    {
        var practice = SessionJSON.Decode<PracticeOutcome>(SessionJSON.Encode(PracticeStoreTests.Outcome(), SessionJson.Default.PracticeOutcome));
        Assert.True(practice.FinalLanguage is null && practice.LanguageSwitches is null);
        var outcome = SessionJSON.Decode<SessionOutcome>(Encoding.UTF8.GetBytes(OlderFilesTests.PreSamplingOutcome));
        Assert.Null(outcome.FinalLanguage);
    }
}
