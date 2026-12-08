using static OpenGrind.Core.Tests.EngineGuardTests;
namespace OpenGrind.Core.Tests;

/// Swift's top-level `placementViolations`.
internal static class ConversationTests
{
    /// The placement rules, checked on any request message list.
    internal static List<string> PlacementViolations(List<ChatMessage> messages)
    {
        var v = new List<string>();
        if (messages.Count == 0) return ["empty"];
        if (messages[0].Role != ChatMessage.RoleType.User) v.Add($"first message is {Swift(messages[0].Role)}");
        for (var i = 0; i < messages.Count; i++)
        {
            var m = messages[i];
            ChatMessage.RoleType? prev = i > 0 ? messages[i - 1].Role : null;
            ChatMessage.RoleType? next = i + 1 < messages.Count ? messages[i + 1].Role : null;
            switch (m.Role)
            {
                case ChatMessage.RoleType.System:
                    if (prev != ChatMessage.RoleType.User) v.Add($"system at {i} doesn't follow a user message");
                    if (next is not null && next != ChatMessage.RoleType.Assistant) v.Add($"system at {i} is followed by {Swift(next.Value)}");
                    break;
                case ChatMessage.RoleType.User:
                    if (prev == ChatMessage.RoleType.User) v.Add($"consecutive user messages at {i}");
                    break;
                case ChatMessage.RoleType.Assistant:
                    if (prev == ChatMessage.RoleType.Assistant || prev == ChatMessage.RoleType.User) v.Add($"assistant at {i} doesn't follow a system message");
                    break;
            }
            if (m.TurnScoped && m.Role != ChatMessage.RoleType.System) v.Add($"turnScoped on a {Swift(m.Role)} message at {i}");
        }
        return v;
    }

    private static string Swift(ChatMessage.RoleType role) => role.ToString().ToLowerInvariant();
}

public class TalkerConversationTests
{
    private static void SameMessage(ChatMessage expected, ChatMessage actual) => Assert.Equivalent(expected, actual, strict: true);

    private static List<ContentBlock> Texts(params string[] texts) => texts.Select(t => (ContentBlock)new ContentBlock.Text(t)).ToList();

    [Fact]
    public void FirstTurnIsUserThenStateMessage()
    {
        var c = new TalkerConversation();
        c.Add("[the candidate joins the call]");
        var t = c.Prepare(state: "STATE");
        Assert.Equal(2, t.Messages.Count);
        Assert.True(t.Messages[0].Role == ChatMessage.RoleType.User && t.Messages[0].CacheBreakpoint);
        SameMessage(ChatMessage.System("STATE", turnScoped: true), t.Messages[1]);
        Assert.Empty(ConversationTests.PlacementViolations(t.Messages));
        Assert.Empty(c.Messages);  // prepare must not change history
    }

    [Fact]
    public void CommitAppendsStateAndHeardLine()
    {
        var c = new TalkerConversation();
        c.Add("[joins]");
        var t1 = c.Prepare(state: "S1");
        c.Commit(t1, interviewerSaid: "Hi there.");
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.System, ChatMessage.RoleType.Assistant], c.Messages.Select(m => m.Role));
        Assert.True(c.Messages[1].TurnScoped);
        Assert.Empty(c.Pending);

        var t2 = c.Prepare(state: "S2", extra: "Can it be empty?");
        Assert.Equal(
            [ChatMessage.RoleType.User, ChatMessage.RoleType.System, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User, ChatMessage.RoleType.System],
            t2.Messages.Select(m => m.Role));
        Assert.Equal("Can it be empty?", t2.Messages[3].Text);
        Assert.True(t2.Messages[3].CacheBreakpoint && !t2.Messages[0].CacheBreakpoint);
        Assert.Empty(ConversationTests.PlacementViolations(t2.Messages));
    }

    /// A shorter history form is what history keeps; the request still carries the whole state.
    [Fact]
    public void HistoryKeepsTheShortStateWhenGiven()
    {
        var c = new TalkerConversation();
        c.Add("[joins]");
        var t = c.Prepare(state: "WHOLE STATE", historyState: "SHORT");
        SameMessage(ChatMessage.System("WHOLE STATE", turnScoped: true), t.Messages[^1]);
        c.Commit(t, interviewerSaid: "Hi.");
        SameMessage(ChatMessage.System("SHORT", turnScoped: true), c.Messages[1]);
        var t2 = c.Prepare(state: "S2", extra: "Next?");
        Assert.Empty(ConversationTests.PlacementViolations(t2.Messages));
    }

    [Fact]
    public void WaitKeepsTheCandidateTextAndDropsTheStateMessage()
    {
        var c = new TalkerConversation();
        c.Add("[joins]");
        c.Commit(c.Prepare(state: "S1"), interviewerSaid: "Hi.");
        var t = c.Prepare(state: "S2", extra: "so I loop and");
        c.Commit(t, interviewerSaid: null);
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.System, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User],
            c.Messages.Select(m => m.Role));

        // The next turn merges into the same user message: no system message before a user one.
        var t3 = c.Prepare(state: "S3", extra: "then I return it. Does that work?");
        Assert.Equal(
            [ChatMessage.RoleType.User, ChatMessage.RoleType.System, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User, ChatMessage.RoleType.System],
            t3.Messages.Select(m => m.Role));
        Assert.Equal(Texts("so I loop and", "then I return it. Does that work?"), t3.Messages[3].Content);
        Assert.Empty(ConversationTests.PlacementViolations(t3.Messages));
    }

    [Fact]
    public void HistoryIsAppendOnly()
    {
        var c = new TalkerConversation();
        c.Add("[joins]");
        var previous = new List<ChatMessage>();
        (string? Extra, string? Said)[] script = [(null, "Hi."), ("q1", "a1"), ("thinking aloud", null), ("q2", "a2 —"), ("q3", "a3")];
        foreach (var (extra, said) in script)
        {
            var t = c.Prepare(state: "S", extra: extra);
            c.Commit(t, interviewerSaid: said);
            // Everything already in history is unchanged, except more blocks on a trailing user message.
            for (var i = 0; i < previous.Count; i++)
            {
                var old = previous[i] with { CacheBreakpoint = false };
                var @new = c.Messages[i] with { CacheBreakpoint = false };
                if (i == previous.Count - 1 && previous[i].Role == ChatMessage.RoleType.User)
                {
                    Assert.Equal(old.Content, @new.Content.Take(old.Content.Count));
                }
                else
                {
                    SameMessage(old, @new);
                }
            }
            previous = [.. c.Messages];
        }
        Assert.Empty(ConversationTests.PlacementViolations(c.Messages));
    }

    [Fact]
    public void EventsAddedMidTurnStayPendingForTheNextUserTurn()
    {
        var c = new TalkerConversation();
        c.Add("[joins]");
        var t = c.Prepare(state: "S1");
        c.Add("[cuts in]");
        c.Commit(t, interviewerSaid: "So the first thing —");
        Assert.Equal(["[cuts in]"], c.Pending);
        var t2 = c.Prepare(state: "S2", extra: "wait, negatives?");
        Assert.Equal(Texts("[cuts in]", "wait, negatives?"), t2.Messages[3].Content);
    }

    [Fact]
    public void RestorePutsTheCandidateTextBackInOrder()
    {
        var c = new TalkerConversation();
        c.Add("[joins]");
        c.Commit(c.Prepare(state: "S1"), interviewerSaid: "Hi.");
        var t = c.Prepare(state: "S2", extra: "first part");
        c.Add("[ran the tests: 1/2 passed]");
        c.Restore(t);
        Assert.Equal(["first part", "[ran the tests: 1/2 passed]"], c.Pending);
        var t2 = c.Prepare(state: "S3", extra: "second part");
        Assert.Equal(Texts("first part", "[ran the tests: 1/2 passed]", "second part"), t2.UserContent);
    }

    [Fact]
    public void EmptyTurnAfterAssistantGetsAPlaceholderUserBlock()
    {
        var c = new TalkerConversation();
        c.Add("[joins]");
        c.Commit(c.Prepare(state: "S1"), interviewerSaid: "Hi.");
        var t = c.Prepare(state: "S2");
        Assert.Equal(Texts(TalkerConversation.NoNewInput), t.UserContent);
        Assert.Empty(ConversationTests.PlacementViolations(t.Messages));
    }
}

/// What the thinker is sent: the cached interview log, then
/// this run's state with the latest notebook. No reply is ever replayed.
public class ThinkerSessionTests
{
    private readonly InterviewConfig config = new(Fixtures.Dossier);

    private static ThinkerUpdate Update(
        List<ThinkerUpdate.Reason>? reasons = null, double elapsed = 300, string? code = null,
        List<TranscriptEntry>? transcript = null, List<TestRunRecord>? testRuns = null) =>
        new(reasons ?? [ThinkerUpdate.Reason.CandidateTurn], elapsed, 2700, Phase.Approach, 60, 540, 0, transcript ?? [], code,
            CodeLanguage.Python, testRuns: testRuns, sinceCandidateSpoke: 5);

    private static List<TranscriptEntry> Line(string text, double start) => [new(Speaker.Candidate, text, start)];

    private static ChatCompletion Reply(Notebook n, bool thinking = true)
    {
        var text = Fixtures.NotebookJSON(n);
        List<JSONValue> raw = thinking
            ? [
                new JSONValue.Object(new() { ["type"] = "thinking", ["thinking"] = "", ["signature"] = "sig-" + n.Summary }),
                new JSONValue.Object(new() { ["type"] = "text", ["text"] = text }),
            ]
            : [];
        return new ChatCompletion(text, ChatCompletion.StopReasonType.EndTurn, new Usage(), 1, "m", raw);
    }

    private static Notebook MakeNotebook(string summary, List<Notebook.EvidenceNote>? evidence = null, List<Notebook.NewClarification>? clarifications = null)
    {
        var n = Fixtures.Notebook(evidence: evidence);
        n.Summary = summary;
        n.NewClarifications = clarifications ?? [];
        return n;
    }

    private static ChatRequest Ask(ThinkerSession s, ThinkerUpdate u) =>
        s.Request(u, model: "claude-sonnet-5-5", maxTokens: 8000, effort: Effort.Medium, thinking: ThinkingMode.Adaptive);

    /// The log's blocks, the state's text.
    private static (List<string> Log, string State) Parts(ChatRequest r)
    {
        var log = r.Messages[0].Content.OfType<ContentBlock.Text>().Select(t => t.Value).ToList();
        return (log, r.Messages.Count > 1 ? r.Messages[1].Text : "");
    }

    private static bool HasRaw(ChatRequest r) => r.Messages.SelectMany(m => m.Content).Any(c => c is ContentBlock.Raw);

    [Fact]
    public void RequestShape()
    {
        var s = new ThinkerSession(config);
        var r = Ask(s, Update(transcript: Line("Can k be negative?", 290)));
        Assert.True(r.Purpose == ChatRequest.PurposeType.Thinker && r.Thinking == ThinkingMode.Adaptive && r.Effort == Effort.Medium);
        Assert.Equal(Notebook.Schema(), r.JsonSchema);
        Assert.True(r.System.Count == 1 && r.System[0].Cache && r.System[0].Text == s.SystemPrompt);
        // The log, cached up to its last block; then this run's state, after the breakpoint.
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.System], r.Messages.Select(m => m.Role));
        Assert.True(r.Messages[0].CacheBreakpoint && !r.Messages[1].CacheBreakpoint && !r.Messages[1].TurnScoped);
        Assert.Empty(ConversationTests.PlacementViolations(r.Messages));
        Assert.Equal(["Log from 0:00 to 5:00:\n[4:50] Candidate: Can k be negative?"], Parts(r).Log);
        Assert.StartsWith("Update at 5:00 (40:00 left). Phase: approach, 1:00 of its 9:00 budget used.", Parts(r).State, StringComparison.Ordinal);
        Assert.Contains("This is your first notebook: the whole log is new.", Parts(r).State, StringComparison.Ordinal);
        Assert.EndsWith("Write the full updated notebook.", Parts(r).State, StringComparison.Ordinal);
    }

    /// Run after run, the request is the log so far plus one notebook: each request's log is the
    /// previous one's with new blocks after it (so the cache holds), no reply goes back as an
    /// assistant turn, no thinking block is ever sent, and only the latest notebook is shown.
    /// Before, every reply was replayed with its thinking, ~1,070 tokens a run.
    [Fact]
    public void TheLogIsAppendOnlyAndOnlyTheLatestNotebookIsSent()
    {
        var s = new ThinkerSession(config);
        var previous = new List<string>();
        for (var i = 0; i < 4; i++)
        {
            var r = Ask(s, Update(elapsed: 60 * (i + 1), transcript: Line($"Turn {i}.", 60 * i + 30)));
            var log = Parts(r).Log;
            Assert.True(log.Take(previous.Count).SequenceEqual(previous), $"run {i}: the earlier log is resent unchanged");
            Assert.True(log.Count == i + 1 && log[^1].Contains($"Turn {i}.", StringComparison.Ordinal));
            Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.System], r.Messages.Select(m => m.Role));
            Assert.False(HasRaw(r), "no thinking blocks");
            if (i > 0)
            {
                Assert.Contains($"\"summary\":\"Notes {i - 1}.\"", Parts(r).State, StringComparison.Ordinal);
                Assert.Contains($"New since your previous notebook (written at {i}:00): the log from {i}:00 on.", Parts(r).State, StringComparison.Ordinal);
            }
            for (var j = 0; j < Math.Max(0, i - 1); j++)
            {
                Assert.DoesNotContain($"Notes {j}.", string.Concat(r.Messages.Select(m => m.Text)), StringComparison.Ordinal);
            }
            previous = log;
            Assert.Equal($"Notes {i}.", s.Record(Reply(MakeNotebook($"Notes {i}."))).Summary);
        }
    }

    /// The prompt grows with what happened, not with how often the thinker ran: twenty runs
    /// with nothing new send the same request every time.
    [Fact]
    public void RunsWithNothingNewDontGrowThePrompt()
    {
        var s = new ThinkerSession(config);
        var sizes = new List<int>();
        Ask(s, Update(elapsed: 60, transcript: Line("I'll use a set.", 50)));
        s.Record(Reply(MakeNotebook("Notes.")));
        for (var i = 0; i < 20; i++)
        {
            var r = Ask(s, Update([ThinkerUpdate.Reason.Periodic], elapsed: 120 + i));
            sizes.Add(Characters.Count(string.Concat(r.Messages.Select(m => m.Text))));
            s.Record(Reply(MakeNotebook("Notes.")));
        }
        Assert.True(sizes.Distinct().Count() == 1, string.Join(", ", sizes));
        Assert.Single(s.Log);
    }

    /// The thinker's evidence and clarifications go into the log once, marked as its own, so a
    /// later run sees them as recorded rather than writing them again; the notebook it's shown
    /// carries neither list.
    [Fact]
    public void NotesJoinTheLogOnce()
    {
        var s = new ThinkerSession(config);
        Ask(s, Update(elapsed: 60, transcript: Line("Can k be zero?", 40)));
        var evidence = new Notebook.EvidenceNote(minute: 0.7, dimension: RubricDimension.Communication, polarity: Notebook.EvidenceNote.PolarityType.Positive,
                                                 observation: "Asked about k = 0 early.", quote: "Can k be zero?");
        s.Record(Reply(MakeNotebook("Notes.", evidence: [evidence], clarifications: [new Notebook.NewClarification("Can k be zero?", "Yes.")])));
        var second = Ask(s, Update(elapsed: 120));
        var added = Parts(second).Log[^1];
        Assert.Contains("[0:42] Evidence you recorded (communication, positive): Asked about k = 0 early. Quote: \"Can k be zero?\"", added, StringComparison.Ordinal);
        Assert.Contains("[1:00] Clarification you recorded: Can k be zero? Answer: Yes.", added, StringComparison.Ordinal);
        Assert.False(Parts(second).State.Contains("Asked about k = 0 early.", StringComparison.Ordinal)
            || Parts(second).State.Contains("newClarifications", StringComparison.Ordinal));

        s.Record(Reply(MakeNotebook("Notes.")));
        var third = Ask(s, Update(elapsed: 180, transcript: Line("Okay.", 170)));
        var all = string.Concat(Parts(third).Log);
        Assert.True(all.Split("Evidence you recorded").Length == 2, "recorded once");
    }

    /// The prompt tells the thinker that the notebook is all it keeps, and names its earlier
    /// notes the way the log labels them, so it can tell what it already recorded.
    [Fact]
    public void ThePromptMatchesWhatTheThinkerIsSent()
    {
        var p = new ThinkerSession(config).SystemPrompt;
        Assert.Contains("You keep nothing between runs except that notebook", p, StringComparison.Ordinal);
        Assert.Contains("not already in the log as evidence you recorded", p, StringComparison.Ordinal);
        Assert.Contains("the clarifications you recorded earlier (in the log)", p, StringComparison.Ordinal);
        var n = MakeNotebook("Notes.", evidence: [new Notebook.EvidenceNote(1, RubricDimension.Coding, Notebook.EvidenceNote.PolarityType.Neutral, "Typed.")],
                             clarifications: [new Notebook.NewClarification("Q?", "A.")]);
        var lines = ThinkerSession.NoteLines(n, writtenAt: 60);
        Assert.True(lines.Count == 2 && lines[0].Contains("Evidence you recorded", StringComparison.Ordinal)
            && lines[1].Contains("Clarification you recorded", StringComparison.Ordinal));
    }

    /// Only a reply that decodes becomes the thinker's memory. A refused, cut-off or unreadable
    /// one changes nothing: the next run is shown the previous notebook, told that the log
    /// since that one is new, and nothing of the bad reply is ever sent. (Replayed as an
    /// assistant turn, a refusal with no content was a 400 on every later run.)
    [Fact]
    public void ARefusedCutOffOrUnreadableReplyIsNeverSent()
    {
        List<JSONValue> partial =
        [
            new JSONValue.Object(new() { ["type"] = "thinking", ["thinking"] = "", ["signature"] = "sig" }),
            new JSONValue.Object(new() { ["type"] = "text", ["text"] = "{\"summary\": \"Half a notebo" }),
        ];
        var full = Fixtures.NotebookJSON(MakeNotebook("Good notes."));
        ChatCompletion Bad(string text, ChatCompletion.StopReasonType stop, int outputTokens = 0, List<JSONValue>? raw = null) =>
            new(text, stop, new Usage(outputTokens: outputTokens), 1, "m", raw);
        (ChatCompletion, StructuredReplyError)[] replies =
        [
            // Refused before any output: no blocks at all.
            (Bad("", ChatCompletion.StopReasonType.Refusal), new StructuredReplyError.Refused("Notebook")),
            // Refused mid-stream: signed thinking and partial JSON, to be discarded.
            (Bad("{\"summary\": \"Half a notebo", ChatCompletion.StopReasonType.Refusal, raw: partial), new StructuredReplyError.Refused("Notebook")),
            // A refusal is discarded even if what streamed before it happens to parse.
            (Bad(Fixtures.NotebookJSON(MakeNotebook("Refused notes.")), ChatCompletion.StopReasonType.Refusal), new StructuredReplyError.Refused("Notebook")),
            // Cut off at the token limit inside the JSON.
            (Bad("{\"summary\": \"Half a notebo", ChatCompletion.StopReasonType.MaxTokens, 8000, partial), new StructuredReplyError.CutOff("Notebook", 8000)),
            // Finished, but not a notebook.
            (Bad("Sorry, I can't.", ChatCompletion.StopReasonType.EndTurn), new StructuredReplyError.Undecodable("Notebook", "no JSON object in the reply")),
        ];
        foreach (var (bad, expected) in replies)
        {
            var s = new ThinkerSession(config);
            Ask(s, Update(elapsed: 60, transcript: Line("First.", 50)));
            s.Record(new ChatCompletion(full, ChatCompletion.StopReasonType.EndTurn, new Usage(), 1, "m"));
            Ask(s, Update(elapsed: 120, transcript: Line("Second.", 110)));
            var thrown = Assert.ThrowsAny<StructuredReplyError>(() => s.Record(bad));
            Assert.Equal(expected, thrown);
            Assert.Equal("Good notes.", s.Notebook?.Summary);  // not kept

            var next = Ask(s, Update([ThinkerUpdate.Reason.Periodic], elapsed: 180, transcript: Line("Third.", 170)));
            var text = string.Concat(next.Messages.Select(m => m.Text));
            Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.System], next.Messages.Select(m => m.Role));
            Assert.False(HasRaw(next));
            Assert.False(text.Contains("Half a notebo", StringComparison.Ordinal) || text.Contains("Refused notes.", StringComparison.Ordinal)
                || text.Contains("Sorry, I can't.", StringComparison.Ordinal));
            Assert.Contains("\"summary\":\"Good notes.\"", Parts(next).State, StringComparison.Ordinal);
            // Both runs since the good notebook count as new.
            Assert.Contains("New since your previous notebook (written at 1:00): the log from 1:00 on.", Parts(next).State, StringComparison.Ordinal);
            Assert.Equal(3, Parts(next).Log.Count);

            // A good reply is then kept, and moves the mark.
            s.Record(new ChatCompletion(Fixtures.NotebookJSON(MakeNotebook("Better notes.")), ChatCompletion.StopReasonType.EndTurn, new Usage(), 1, "m"));
            var after = Ask(s, Update([ThinkerUpdate.Reason.Periodic], elapsed: 240));
            Assert.Contains("\"summary\":\"Better notes.\"", Parts(after).State, StringComparison.Ordinal);
            Assert.Contains("Nothing new in the log since your previous notebook (written at 3:00).", Parts(after).State, StringComparison.Ordinal);
        }
    }

    /// The thinker keeps no code of its own, so every run shows the current code, with whether
    /// it changed since the previous notebook and since the latest test run.
    [Fact]
    public void EveryRunShowsTheCurrentCodeAndWhatChanged()
    {
        var s = new ThinkerSession(config);
        var first = Ask(s, Update(elapsed: 60));
        Assert.Contains("Code: the editor is empty.", Parts(first).State, StringComparison.Ordinal);
        s.Record(Reply(MakeNotebook("Notes.")));

        var v1 = "def has_pair_with_gap(nums, k):\n    return True";
        Ask(s, Update([ThinkerUpdate.Reason.CodeChanged], elapsed: 120, code: v1));
        s.Record(Reply(MakeNotebook("Notes.")));
        var unchanged = Parts(Ask(s, Update([ThinkerUpdate.Reason.Periodic], elapsed: 180)));
        Assert.Contains("Current code (Python 3; unchanged since your previous notebook):\n1| def has_pair_with_gap", unchanged.State, StringComparison.Ordinal);
        Assert.Contains("2|     return True", unchanged.State, StringComparison.Ordinal);
        s.Record(Reply(MakeNotebook("Notes.")));

        var run = new TestRunRecord(at: 200, code: v1, result: Fixtures.PassingRun);
        var tested = Parts(Ask(s, Update([ThinkerUpdate.Reason.TestRun], elapsed: 201, testRuns: [run])));
        Assert.Contains("(Python 3; unchanged since your previous notebook; the code the test run at 3:20 ran):", tested.State, StringComparison.Ordinal);
        Assert.Contains("[3:20] Test run: 1/2 tests passed; failing: zero-k", tested.Log[^1], StringComparison.Ordinal);
        Assert.Contains("zero-k (hidden): ([4, 4], 0) expected true, got false", tested.Log[^1], StringComparison.Ordinal);
        s.Record(Reply(MakeNotebook("Notes.")));

        var edited = Parts(Ask(s, Update([ThinkerUpdate.Reason.CodeChanged], elapsed: 260, code: v1 + " # fixed")));
        Assert.Contains("(Python 3; changed since your previous notebook; changed since the test run at 3:20):", edited.State, StringComparison.Ordinal);
    }

    [Fact]
    public void LogLinesSayWhoSpokeAndWhatFailed()
    {
        List<TranscriptEntry> entries =
        [
            new(Speaker.Candidate, "I'd check all pairs.", 250),
            new(Speaker.Interviewer, "Okay. Can you do better", 260, interrupted: true),
            new(Speaker.Event, "[ran the tests: 1/2 passed]", 290),
        ];
        var lines = Update(transcript: entries, testRuns: [new TestRunRecord(at: 290, code: "x", result: Fixtures.PassingRun)]).LogLines();
        Assert.Equal(
            [
                "[4:10] Candidate: I'd check all pairs.",
                "[4:20] Interviewer (cut off): Okay. Can you do better",
                "[4:50] Event: [ran the tests: 1/2 passed]",
                "[4:50] Test run: 1/2 tests passed; failing: zero-k (expected true got false)",
                "    zero-k (hidden): ([4, 4], 0) expected true, got false",
            ], lines);
    }

    /// A timed-out large hidden test carries ~20,000 values; written out in full, three of them
    /// made a 256K-token thinker prompt in a local simulation.
    [Fact]
    public void FailingLargeTestsAreAbbreviated()
    {
        var big = new JSONValue.Array(Enumerable.Range(0, 20_000).Select(i => (JSONValue)i).ToList());
        var run = new RunResult(RunResult.StatusType.Timeout, CodeLanguage.Python,
        [
            new CaseResult("large-1", passed: false, visible: false, args: [big], expected: 42, actual: null, error: "Timed out"),
        ], wallTimeMs: 2000);
        var text = string.Join("\n", Update([ThinkerUpdate.Reason.TestRun], testRuns: [new TestRunRecord(at: 290, code: "x", result: run)]).LogLines());
        Assert.True(Characters.Count(text) < 2_000);
        // With no signature at hand a value is plain: cut by characters, the cut named and the test to find it in.
        // A typed list says how many items it has; that is `CaseTextTests`.
        Assert.Contains("large-1 (hidden): ([0,1,2,3,4,5,6,7,8,9,10,", text, StringComparison.Ordinal);
        Assert.Contains("… (full input: test large-1)) expected 42, got Timed out", text, StringComparison.Ordinal);
    }

    /// A model without constrained decoding can close its JSON and keep going until the limit;
    /// the notebook it wrote is still good.
    [Fact]
    public void ACompleteNotebookCutOffAfterItsJSONIsKept()
    {
        var s = new ThinkerSession(config);
        Ask(s, Update());
        var text = Fixtures.NotebookJSON(Notebook.Blank) + "\n\nNotes: the candidate is doing well and well and well and";
        var completion = new ChatCompletion(text, ChatCompletion.StopReasonType.MaxTokens, new Usage(), 1, "m");
        Assert.Equivalent(Notebook.Blank, s.Record(completion), strict: true);
        Assert.Equivalent(Notebook.Blank, s.Notebook, strict: true);
    }

    /// Before anything is said the log can't be empty (a message needs content); the stand-in
    /// isn't kept, so the real log still starts at its first block.
    [Fact]
    public void AnEmptyLogHasAStandIn()
    {
        var s = new ThinkerSession(config);
        var r = Ask(s, Update([ThinkerUpdate.Reason.Stall], elapsed: 30));
        Assert.True(Parts(r).Log.SequenceEqual([ThinkerSession.EmptyLog]) && s.Log.Count == 0);
        Assert.Contains("The log is empty so far.", Parts(r).State, StringComparison.Ordinal);
        var next = Ask(s, Update(elapsed: 60, transcript: Line("Hello?", 50)));
        Assert.Equal(["Log from 0:00 to 1:00:\n[0:50] Candidate: Hello?"], Parts(next).Log);
    }
}
