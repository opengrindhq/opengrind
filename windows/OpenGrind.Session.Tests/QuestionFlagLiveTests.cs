namespace OpenGrind.Session.Tests;

/// The real client and outbox against a real server, to check what the app does with its answers. Skipped unless `OPENGRIND_E2E_API` names
/// the server and `OPENGRIND_E2E_SESSION` holds a session for it. `OPENGRIND_E2E_QUESTION` picks the question (`two-sum` otherwise), which
/// this account must have no open flag on; `OPENGRIND_E2E_TEST_ID` makes it a flag on that test; `OPENGRIND_E2E_NOTE` sets the note, and an
/// empty one means none.
public class QuestionFlagLiveTests
{
    /// Stored while the server can't be reached, then sent; the note goes; a repeat adds nothing; /me reports it
    [Fact]
    public async Task FlagThroughTheOutbox()
    {
        // Swift's `.enabled(if:)`: only with a real server named.
        Assert.SkipWhen(Environment.GetEnvironmentVariable("OPENGRIND_E2E_API") is null, "OPENGRIND_E2E_API names no server");
        var apiBase = Uri.TryCreate(Environment.GetEnvironmentVariable("OPENGRIND_E2E_API"), UriKind.Absolute, out var url) ? url : null;
        Assert.NotNull(apiBase);
        var session = Environment.GetEnvironmentVariable("OPENGRIND_E2E_SESSION");
        Assert.NotNull(session);
        var question = Environment.GetEnvironmentVariable("OPENGRIND_E2E_QUESTION") ?? "two-sum";
        var test = Environment.GetEnvironmentVariable("OPENGRIND_E2E_TEST_ID");
        var note = Environment.GetEnvironmentVariable("OPENGRIND_E2E_NOTE") ?? "The second example looks off by one.";

        var flags = new List<LocalQuestionFlag>();
        var id = flags.Save(question, test is null ? QuestionFlagKind.Statement : QuestionFlagKind.Test, note, test);
        Task<FlagOutcome?> Flush(CommunityClient client) => QuestionFlagOutbox.Flush(
            true, () => flags,
            flag => QuestionFlagOutbox.Send(flag, client, session),
            (flag, outcome) => flags.Apply(outcome, flag));

        // Nothing listens on port 1: the same failure as a server that is down.
        var down = new Uri("http://127.0.0.1:1");
        Assert.Null(await Flush(new CommunityClient("", down)));
        Assert.True(flags[0].IsUnsent);
        Assert.Equal(note.Length == 0 ? null : note, flags[0].Note); // kept, with its note

        var client = new CommunityClient("", apiBase);
        Assert.Null(await Flush(client));
        Assert.Equal(LocalQuestionFlag.Open, flags[0].Status); // the server has it
        Assert.Null(flags[0].Note); // and the note is gone from this PC

        // A lost reply: the same id again answers 200 and adds nothing.
        Assert.Equal<FlagOutcome>(new FlagOutcome.Sent(), await QuestionFlagOutbox.Send(new LocalQuestionFlag(id, question, "statement", note: note), client, session));

        var state = await client.Me(session);
        var listed = state.Flags;
        Assert.NotNull(listed);
        Assert.Single(listed, f => f.ClientID == id);
        flags.Merge(listed);
        Assert.Equal(LocalQuestionFlag.Open, flags.FirstOrDefault(f => f.ClientID == id)?.Status);
        Console.WriteLine($"question flag sent: {id}");
    }
}
