using static OpenGrind.Core.Tests.EngineGuardTests;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OpenGrind.Core.Tests;

/// A tag of cues on the reply path: it is read with the session's rights and policy, travels the
/// same queue as any drawing, is published on the word it sits before, and the models' board line follows the page's report.
/// The tags come from the worked lines of the conformance sheets, so no question is named here.

/// An engine like `Harness`'s, with board data in its config.
internal sealed class CueHarness
{
    public readonly ManualClock Clock = new();
    public readonly ScriptedChatModel Talker;
    public readonly ScriptedChatModel Thinker;
    public readonly FakeSpeechInput? Input;
    public readonly FakeSpeechOutput? Output;
    public readonly RecordingEventSink Sink = new();
    public readonly InterviewEngine Engine;
    public readonly bool Manual;
    public readonly double TickInterval;

    public CueHarness(
        JSONValue? facts, SessionPurpose purpose, Strictness strictness = Strictness.Standard, IOMode mode = IOMode.TextInVoiceOut,
        FakeSpeechOutput.Mode outputMode = FakeSpeechOutput.Mode.Manual, IRunRecorder? recorder = null,
        FakeCodeRunner? runner = null, ProblemDossier? dossier = null, HelpSeed? help = null, ScriptedChatModel? drawer = null,
        Action<EngineSettings>? configure = null)
    {
        var settings = new EngineSettings();
        // Off unless a test asks (`Harness`).
        settings.Lost = settings.Lost with { Enabled = false };
        configure?.Invoke(settings);
        settings.ThinkerSchedule = settings.ThinkerSchedule with { Enabled = false };
        settings.QuietChecks = settings.QuietChecks with { Enabled = false };
        if (purpose != SessionPurpose.Interview) settings.AdaptForLearning();
        Manual = outputMode == FakeSpeechOutput.Mode.Manual;
        TickInterval = settings.TickInterval;
        Talker = new ScriptedChatModel();
        var json = Fixtures.NotebookJSON(Fixtures.Notebook());
        Thinker = new ScriptedChatModel(fallback: _ => ScriptedChatModel.Reply.Text(json));
        Input = mode == IOMode.Voice ? new FakeSpeechInput() : null;
        Output = mode == IOMode.Text ? null : new FakeSpeechOutput(mode: outputMode);
        var config = new InterviewConfig(
            dossier ?? Fixtures.Dossier, mode: mode, strictness: strictness, purpose: purpose, board: facts is { } f ? new BoardData(f) : null);
        if (recorder is not null) config.RecordsRuns = true;
        config.Help = help;
        Engine = new InterviewEngine(config, new EngineDependencies(
            talker: Talker, thinker: Thinker, speechInput: Input, speechOutput: Output, codeRunner: runner ?? new FakeCodeRunner(Fixtures.PassingRun),
            clock: Clock, eventSink: Sink, runRecorder: recorder, drawer: drawer), starterCode: "", settings: settings);
    }

    public async Task StartThroughIntro()
    {
        Talker.Enqueue(Harness.Intro);
        await Engine.Start();
        if (Output is { } output && Manual)
        {
            await Fakes.Eventually("intro line", () => output.Lines is [{ FeedFinished: true }]);
            output.Complete(output.Lines[0].Id);
        }
        await Fakes.Eventually("phase clarify", async () => await Engine.Read(e => e.Phase) == Phase.Clarify);
    }

    /// A typed turn and its reply, played to the end.
    public async Task Typed(string text, string replies)
    {
        Talker.Enqueue(replies);
        var before = Talker.RequestCount;
        var linesBefore = Output?.Lines.Count ?? 0;
        await Engine.CandidateTyped(text);
        if (Output is { } output && Manual)
        {
            await Fakes.Eventually($"line for \"{text}\"", () =>
            {
                var lines = output.Lines;
                return lines.Count > linesBefore && lines[^1].FeedFinished;
            });
            if (output.Lines.LastOrDefault() is { } line) output.Complete(line.Id);
        }
        await Fakes.Eventually($"replies to \"{text}\"", async () =>
        {
            var (run, line) = await Engine.Read(e => (e.Run, e.Utterance));
            return Talker.RequestCount > before && run is null && line is null;
        });
    }

    /// Advances the clock in steps, waiting for each tick it crosses (as `Harness.Advance`).
    public async Task Advance(double by, double step = 0.25)
    {
        var left = by;
        while (left > 1e-9)
        {
            var d = Math.Min(step, left);
            left -= d;
            var before = Clock.Now;
            Clock.Advance(d);
            var after = Clock.Now;
            if (Math.Floor(after / TickInterval + 1e-9) > Math.Floor(before / TickInterval + 1e-9))
            {
                await Fakes.Eventually($"tick at {after}", async () =>
                {
                    var (ticked, ended) = await Engine.Read(e => (e.LastTickClock, e.Ended));
                    return ticked >= after - 1e-9 || ended;
                });
            }
            await Task.Yield();
        }
    }

    /// One candidate utterance as the ears report it (as `Harness.Say`).
    public async Task Say(string text, double score)
    {
        if (Input is not { } input) return;
        var start = Clock.Now;
        input.Send(new SpeechInputEvent.SpeechStarted(start));
        input.Send(new SpeechInputEvent.Partial(text.ToLowerInvariant(), start));
        await Fakes.Eventually("speech started", async () => await Engine.Read(e => e.Turn) is not null);
        await Advance(1);
        var pause = Clock.Now;
        input.Send(new SpeechInputEvent.Paused(pause));
        input.Send(new SpeechInputEvent.TurnScore(score, pause));
        input.Send(new SpeechInputEvent.Transcript(text, start, pause));
        await Fakes.Eventually("pause seen", async () => await Engine.Read(e =>
        {
            var turn = e.Turn;
            var meant = e.RewriteHeard(text);
            return turn is null || turn.Decoded == meant;
        }));
    }

    /// Reads state off the engine, on its scheduler (`await h.engine.turn` in Swift).
    public Task<T> Read<T>(Func<InterviewEngine, T> read) => Engine.Read(read);

    public async Task<List<BoardDrawing>> Drawn() => (await Engine.CurrentSnapshot()).BoardDrawings.Select(d => d.Drawing).ToList();
    public async Task<List<string>> DrawnTags() => (await Drawn()).Select(d => d.Tag).ToList();
    /// The live state the talker's request `i` carried (its last message).
    public string State(int i) => TalkerRequests[i].Messages.LastOrDefault()?.Text ?? "";
    public List<ChatRequest> TalkerRequests => Talker.Requests.Where(r => r.Purpose == ChatRequest.PurposeType.Talker).ToList();
    public List<string> GuardNotes() =>
        Sink.Events.Select(e => e.Kind is SessionEvent.KindType.Notice n && n.Value.Message.Contains("dropped a cue", StringComparison.Ordinal) ? n.Value.Message : null)
            .OfType<string>().ToList();

    /// The cues of every tag of cues drawn so far, in order (the tests' own `cues(h)`).
    public async Task<List<string>> Cues() =>
        (await Drawn()).SelectMany(d => d is BoardDrawing.CuesCase tag ? tag.Tag.Cues.Select(c => c.Text) : []).ToList();
}

public class CueTimingTests
{
    /// Worked lines of the conformance sheets that the reader keeps whole, in a room, with nothing said: a question's facts and
    /// at least `count` of its lines, from the first sheet that has them.
    internal static (JSONValue Facts, List<string> Lines) WorkedLines(BoardRoom room, Func<BoardHas, bool>? needs = null, int count = 2)
    {
        needs ??= _ => true;
        var client = ClientInfo.Current.Verbs;
        foreach (var file in CueConformanceTests.Files("sheets"))
        {
            var sheet = CueConformanceTests.Json(file);
            var facts = sheet["facts"]!;
            var has = CueRights.Has(facts);
            if (!needs(has)) continue;
            var sets = sheet["sets"]?.ObjectValue ?? [];
            var cases = sheet["cases"]?.ArrayValue ?? [];
            foreach (var c in cases)
            {
                // A case whose text equals an earlier one's points at it with as.
                var whole = c;
                while (whole["text"] is null && whole["as"]?.IntValue is { } at && at >= 0 && at < cases.Count) whole = cases[(int)at];
                if (c["room"]?.StringValue != RawEnum.Of(room) || c["set"]?.StringValue is not { } set
                    || !(sets.GetValueOrDefault(set)?.ArrayValue?.Select(v => v.StringValue).SequenceEqual(client) ?? false)
                    || c["when"]?.StringValue != "always" || whole["text"]?.StringValue is not { } text) continue;
                var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Where(line =>
                {
                    if (!line.StartsWith("[BOARD ", StringComparison.Ordinal) || !line.EndsWith(']')) return false;
                    var read = CueReader.Read(line[1..^1], new CueNow(room, has, client));
                    // A draw goes up with its sketching card and through the drawer, never as written, so a timing test that
                    // compares drawn tags with the lines takes none.
                    return read.Drops.Count == 0 && read.Tag?.Cues.Count == 1 && read.Tag.Cues.First().Verb != "draw";
                }).ToList();
                if (lines.Count >= count) return (facts, lines.Take(count).ToList());
            }
        }
        Assert.Fail($"no conformance sheet has {count} worked lines for a {room}");
        throw new InvalidOperationException();
    }

    /// The first pinned case with cues: a tag opening a reply goes up as the line starts, one inside a sentence as the word
    /// before it is heard, and the talker remembers each where it sat.
    [Fact]
    public async Task ACueIsPublishedOnTheWordItSitsBefore()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson);
        var h = new CueHarness(facts, SessionPurpose.Learn);
        await h.StartThroughIntro();
        var output = h.Output!;
        var reply = $"{lines[0]} Here are three values. Look at {lines[1]} the middle one.";
        h.Talker.Enqueue(reply);
        await h.Engine.CandidateTyped("Show me.");
        await Fakes.Eventually(() => output.Lines is [_, { FeedFinished: true }]);
        var line = output.Lines[1];
        Assert.Equal("Here are three values. Look at the middle one.", line.Text);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance?.AudibleAt) is not null);
        await Fakes.Eventually(async () => (await h.DrawnTags()).SequenceEqual([lines[0]]));
        output.Progress(line.Id, "Here are three values. Look");
        await Fakes.Settle(50);  // quiet: "at" isn't heard yet
        Assert.Equal([lines[0]], await h.DrawnTags());
        output.Progress(line.Id, "Here are three values. Look at");
        await Fakes.Eventually(async () => (await h.DrawnTags()).SequenceEqual(lines));
        var last = Assert.IsType<BoardDrawing.CuesCase>((await h.Drawn()).Last());
        Assert.Equal(lines[1], last.Tag.Text);

        output.Complete(line.Id);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        h.Talker.Enqueue("Mm-hm.");
        await h.Engine.CandidateTyped("The one.");
        await Fakes.Eventually(() => h.TalkerRequests.Count >= 3);
        Assert.Equal(reply, h.TalkerRequests[2].Messages.Where(m => m.Role == ChatMessage.RoleType.Assistant).Last().Text);
    }

    /// A barge-in before a cue's word means it is never published, and the talker's history ends where it was cut.
    [Fact]
    public async Task ABargeInBeforeTheWordMeansTheCueIsNeverPublished()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson);
        var h = new CueHarness(facts, SessionPurpose.Learn);
        await h.StartThroughIntro();
        var output = h.Output!;
        h.Talker.Enqueue($"{lines[0]} Here are three values. Look at {lines[1]} the middle one.");
        await h.Engine.CandidateTyped("Show me.");
        await Fakes.Eventually(() => output.Lines is [_, { FeedFinished: true }]);
        await Fakes.Eventually(async () => (await h.DrawnTags()).SequenceEqual([lines[0]]));
        output.Progress(output.Lines[1].Id, "Here are three values. Look");
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance is { HeardSpoken.Length: > 0 }));
        h.Talker.Enqueue("Sure.");
        await h.Engine.CandidateTyped("Wait, which one?");
        await Fakes.Eventually(() => h.TalkerRequests.Count >= 3);
        await Fakes.Settle(50);  // quiet: nothing more happens
        Assert.Equal([lines[0]], await h.DrawnTags());
        await Fakes.Eventually("the cut line is history", async () =>
            await h.Read(e => e.Conversation.Messages.Any(m => m.Role == ChatMessage.RoleType.Assistant && m.Text.Contains(lines[0], StringComparison.Ordinal))));
        var said = await h.Read(e => e.Conversation.Messages
            .Where(m => m.Role == ChatMessage.RoleType.Assistant && m.Text.Contains(lines[0], StringComparison.Ordinal)).Select(m => m.Text).ToList());
        Assert.True(said.Count == 1 && !said[0].Contains(lines[1], StringComparison.Ordinal), string.Join("|", said));
    }

    /// The second pinned case: a sentence the repetition guard holds keeps its own tags, and a repeat that isn't said takes
    /// its tags with it.
    [Fact]
    public async Task HeldAndRepeatedSentencesTakeTheirTagsWithThem()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 3);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Hmm.", $"{lines[0]} Take your time. What are you thinking?");
        await h.Typed("Still.", $"Take your time. Look at {lines[1]} the middle one.");
        await h.Typed("Okay.", $"Take your time. {lines[2]} What are you thinking?");
        await h.Typed("Hm.", "Go on.");
        var said = h.TalkerRequests.LastOrDefault()?.Messages.Where(m => m.Role == ChatMessage.RoleType.Assistant).Select(m => m.Text).ToList() ?? [];
        Assert.True(said.Contains($"Take your time. Look at {lines[1]} the middle one."), string.Join("|", said));
        // A draw among the worked lines goes up with its placeholder card, which comes off when no sketch comes.
        var drawn = (await h.DrawnTags()).Where(t => !t.StartsWith("[BOARD clear sketch", StringComparison.Ordinal))
            .Select(t => Regex.Replace(t, "note \"[^\"]*\" \"[^\"]*\" named sketch; ", "")).ToList();
        Assert.True(drawn.SequenceEqual([lines[0], lines[1]]), $"the repeat's tag isn't drawn: {string.Join("|", drawn)}");
    }

    /// A tag after a reply's last sentence goes up with that sentence.
    [Fact]
    public async Task ATagAfterTheLastSentenceComesWithIt()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Example?", $"Let's dry run it. {lines[0]}");
        Assert.Equal([lines[0]], await h.DrawnTags());
        Assert.Equal("Let's dry run it.", (await h.Engine.CurrentSnapshot()).Transcript.Last().Text);
    }

    /// Tags after a long reply's last sentence go with the third sentence from its end: the words before it are about what came
    /// before.
    [Fact]
    public async Task ATagAfterALongReplyComesThreeSentencesBeforeTheEnd()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn);
        await h.StartThroughIntro();
        var output = h.Output!;
        h.Talker.Enqueue("Right, that one works fine for now. You handled the empty case as well. Now here is another case for you. "
            + $"It has just two values in it. What happens when you run it? {lines[0]}");
        await h.Engine.CandidateTyped("An example?");
        await Fakes.Eventually(() => output.Lines is [_, { FeedFinished: true }]);
        var line = output.Lines[1];
        output.Progress(line.Id, "Right, that one works fine for now. You handled the empty case as well.");
        await Fakes.Settle(50);  // quiet: these are about what came before
        Assert.True((await h.Drawn()).Count == 0, "these are about what came before");
        output.Progress(line.Id, "Right, that one works fine for now. You handled the empty case as well. Now");
        await Fakes.Eventually(async () => (await h.Drawn()).Count == 1);
    }

    /// A tag after the last sentence never goes up before a tag written earlier in the reply.
    [Fact]
    public async Task ATagAfterTheLastSentenceStaysBehindEarlierTags()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 2);
        var h = new CueHarness(facts, SessionPurpose.Learn);
        await h.StartThroughIntro();
        var output = h.Output!;
        h.Talker.Enqueue($"Right, that one works fine for now. You handled the empty case as well. {lines[0]} It has just two values in it. {lines[1]}");
        await h.Engine.CandidateTyped("An example?");
        await Fakes.Eventually(() => output.Lines is [_, { FeedFinished: true }]);
        output.Progress(output.Lines[1].Id, "Right, that one works fine for now. You handled the empty case as well. It");
        await Fakes.Eventually(async () => (await h.Drawn()).Count == 2);
        var drawn = await h.DrawnTags();
        Assert.True(drawn.SequenceEqual([lines[0], lines[1]]), $"drawn: {string.Join("|", drawn)}");
    }

    /// A sentence cut by the length cap drops the tag that went with it, and in a lesson the teacher is told.
    [Fact]
    public async Task ASentenceCutForLengthDropsItsTag()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson);
        var h = new CueHarness(facts, SessionPurpose.Learn);
        await h.StartThroughIntro();
        var output = h.Output!;
        var eight = string.Join(" ", Enumerable.Range(1, 8).Select(i => $"Point {i} is short."));
        h.Talker.Enqueue($"{lines[0]} {eight} {lines[1]} This one is cut.");
        await h.Engine.CandidateTyped("Explain it all.");
        await Fakes.Eventually(() => output.Lines is [_, { FeedFinished: true }]);
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        Assert.Equal([lines[0]], await h.DrawnTags());
        Assert.Contains(await h.Read(e => e.DrawingProblems), p => p.Contains(lines[1], StringComparison.Ordinal));
    }

    /// In a lesson, a tag after a last sentence the cap cut goes with it: a cut opening's last note went up alone (13 Dec).
    [Fact]
    public async Task ATagAfterALastSentenceCutForLengthGoesWithItInALesson()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson);
        var h = new CueHarness(facts, SessionPurpose.Learn);
        await h.StartThroughIntro();
        var output = h.Output!;
        var eight = string.Join(" ", Enumerable.Range(1, 8).Select(i => $"Point {i} is short."));
        h.Talker.Enqueue($"{lines[0]} {eight} This one is cut. {lines[1]}");
        await h.Engine.CandidateTyped("Explain it all.");
        await Fakes.Eventually(() => output.Lines is [_, { FeedFinished: true }]);
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);
        Assert.Equal([lines[0]], await h.DrawnTags());
        Assert.Contains(await h.Read(e => e.DrawingProblems), p => p.Contains(lines[1], StringComparison.Ordinal));
    }

    /// A speculative reply's tags are read only when it is committed; one that is cancelled draws nothing.
    [Fact]
    public async Task ASpeculativeRunCommitsItsTagsOnlyAtCommit()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Interview, needs: has => has.Tests);
        var h = new CueHarness(facts, SessionPurpose.Interview, strictness: Strictness.Supportive, mode: IOMode.Voice, outputMode: FakeSpeechOutput.Mode.AutoComplete);
        await h.StartThroughIntro();
        var input = h.Input!;
        // Streamed in full before the turn ends: nothing is read until the reply is committed.
        h.Talker.Enqueue($"{lines[0]} Okay, look at this.");
        await h.Say("So I think we sort it", 0.7);
        await Fakes.Eventually("speculative request", () => h.TalkerRequests.Count == 2);
        await Fakes.Settle(50);  // quiet: nothing is read before the turn ends
        Assert.True((await h.Drawn()).Count == 0, "nothing is read before the turn ends");
        Assert.True(await h.Read(e => (e.Run?.Drawings.Count ?? 0) == 0));
        var waited = 0.0;
        while ((await h.Drawn()).Count == 0 && waited < 4)
        {
            await h.Advance(0.25);
            waited += 0.25;
        }
        Assert.Equal([lines[0]], await h.DrawnTags());
        await Fakes.Eventually(async () => await h.Read(e => e.Utterance) is null);

        // Cancelled when the candidate resumes: its tags are never read.
        var gate = new Gate();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text($"{lines[1]} This should never be heard.", gate: gate));
        h.Talker.Enqueue("Mm-hm.");
        await h.Say("So I think we scan it", 0.7);
        await Fakes.Eventually("speculative request", () => h.TalkerRequests.Count == 3);
        input.Send(new SpeechInputEvent.Resumed(h.Clock.Now));
        await Fakes.Eventually("cancelled", () => h.Talker.CancelledCount == 1);
        gate.Open();
        input.Send(new SpeechInputEvent.Partial("so i think we scan it from both ends", h.Clock.Now));
        var pause = h.Clock.Now;
        input.Send(new SpeechInputEvent.Paused(pause));
        input.Send(new SpeechInputEvent.TurnScore(0.9, pause));
        input.Send(new SpeechInputEvent.Transcript("So I think we scan it from both ends.", 0, pause));
        await h.Advance(2);
        await Fakes.Eventually(() => h.TalkerRequests.Count >= 4);
        await Fakes.Settle(50);  // quiet: nothing more happens
        Assert.Equal([lines[0]], await h.DrawnTags());
        Assert.DoesNotContain(h.Output!.Lines, l => l.Text.Contains("never be heard", StringComparison.Ordinal));
    }

    /// A cue the reader dropped is told on the next turn, in a lesson and (round three, R3) in an interview too.
    [Fact]
    public async Task DropsAreToldNextTurnInALessonAndInAnInterview()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 1);
        var bad = "[BOARD array a 3 2 4]";
        var lesson = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await lesson.StartThroughIntro();
        await lesson.Typed("Show me.", $"{bad} {lines[0]} Here it is.");
        Assert.Equal([lines[0]], await lesson.DrawnTags());
        Assert.Contains(await lesson.Read(e => e.DrawingProblems), p => p.Contains("bad-format", StringComparison.Ordinal));
        await lesson.Typed("Okay.", "Go on.");
        Assert.True(lesson.State(2).Contains("bad-format"), "the next request says why");
        Assert.NotEmpty(lesson.GuardNotes());

        var (iFacts, iLines) = WorkedLines(BoardRoom.Interview, needs: has => has.Tests, count: 1);
        var interview = new CueHarness(iFacts, SessionPurpose.Interview, strictness: Strictness.Supportive, mode: IOMode.Text);
        await interview.StartThroughIntro();
        await interview.Typed("Show me.", $"{bad} {iLines[0]} Here it is.");
        Assert.Equal([iLines[0]], await interview.DrawnTags());
        Assert.Contains(await interview.Read(e => e.DrawingProblems), p => p.Contains("bad-format", StringComparison.Ordinal));
        await interview.Typed("Okay.", "Go on.");
        Assert.True(interview.State(2).Contains("bad-format"), "the interviewer's next request says why");
        Assert.NotEmpty(interview.GuardNotes());
    }

    /// R16: supportive draws, standard holds every verb but clear until asked, demanding draws nothing.
    [Fact]
    public async Task EveryStrictnessMayShowWhatTheModelJudgesAsked()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Interview, needs: has => has.Tests, count: 1);
        var clear = "[BOARD clear]";
        async Task<List<string>> Drawn(Strictness strictness, string turn)
        {
            var h = new CueHarness(facts, SessionPurpose.Interview, strictness: strictness, mode: IOMode.Text);
            await h.StartThroughIntro();
            await h.Typed(turn, $"{lines[0]} Here. {clear} Done.");
            return await h.DrawnTags();
        }
        // No phrase list decides: a request in any words, or none, reaches the reader alike.
        foreach (var strictness in Enum.GetValues<Strictness>())
            Assert.True((await Drawn(strictness, "Could you give me an example?")).SequenceEqual([lines[0], clear]), strictness.ToString());
        Assert.Equal([lines[0], clear], await Drawn(Strictness.Standard, "Okay."));
    }

    /// Round four: the interview thinker writes the board tag into a ready line, and nothing between that line and the board drops
    /// it: the line reaches the talker's state with its tag, and the talker saying it, the tag in its third sentence and mid-way
    /// through it, puts the input up. The board line reaches the thinker's state once the page has reported.
    [Fact]
    public async Task ATagTheThinkerWroteReachesTheBoardThroughTheTalker()
    {
        (JSONValue Facts, string Tag)? found = null;
        foreach (var file in CueConformanceTests.Files("sheets"))
        {
            var sheet = CueConformanceTests.Json(file);
            var facts = sheet["facts"]!;
            if (!CueRights.Has(facts).Tests) continue;
            var cases = sheet["cases"]?.ArrayValue ?? [];
            var text = cases.FirstOrDefault(c => c["room"]?.StringValue == "interview" && c["text"] is not null)?["text"]?.StringValue ?? "";
            if (text.Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(l => l.StartsWith("[BOARD put ", StringComparison.Ordinal)) is { } line)
            {
                found = (facts, line);
                break;
            }
        }
        Assert.NotNull(found);
        var (factsFound, tag) = found.Value;
        var cue = tag["[BOARD ".Length..^1];
        foreach (var reply in new[] { $"Sure. Take {tag} this one. What should come back?", $"Hmm. Fair enough. Take {tag} this one, and tell me what comes back." })
        {
            var h = new CueHarness(factsFound, SessionPurpose.Interview, mode: IOMode.Text);
            await h.StartThroughIntro();
            var n = Fixtures.Notebook();
            n.Playbook = [new Notebook.PlaybookLine(condition: "they ask for an example", say: $"Sure. Take {tag} this one. What should come back?")];
            await h.Engine.Actor.Run(() => h.Engine.HandleNotebook(n));
            await h.Typed("Could you give me a small one to try?", reply);
            Assert.True(h.State(1).Contains($"\"Sure. Take {tag} this one. What should come back?\""), $"the ready line keeps its tag: {h.State(1)}");
            Assert.True((await h.Cues()).SequenceEqual([cue]), reply);
            Assert.True(h.GuardNotes().Count == 0, string.Join("|", h.GuardNotes()));
        }
    }

    /// Round four: in an interview, a tag between the last sentence heard and the first sentence the length cap cuts goes up with
    /// the reply (it showed an input, and only the closing question was cut); a tag inside a cut sentence is still dropped and told.
    [Fact]
    public async Task ATagBeforeTheFirstSentenceCutForLengthStillGoesUpInAnInterview()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Interview, needs: has => has.Tests, count: 2);
        var h = new CueHarness(facts, SessionPurpose.Interview, mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Another one?", $"Good. That one is right. Now try another. {lines[0]} What comes back? And {lines[1]} this?");
        Assert.Equal([lines[0]], await h.DrawnTags());
        var problems = await h.Read(e => e.DrawingProblems);
        Assert.True(problems.Any(p => p.Contains(lines[1], StringComparison.Ordinal)), string.Join("|", problems));
    }

    /// An interview on a question with figures and no tests (a system design one) gets show, add, note and clear, and never
    /// draw or pointer. What show may put up is held by the board, not by the rights: only a figure's example
    /// groups, and a figure with none is refused with no-right (the interview cases of conformance resolve/rooms.json).
    [Fact]
    public void ADesignInterviewMayShowAndTheBoardHoldsItToExampleGroups()
    {
        var facts = JSONValue.Parse("""
            {"has": {"tests": false, "estimates": true, "figures": true, "stages": false},
             "figures": [{"id": "diagram", "parts": ["a"], "groups": []}]}
            """);
        var config = new InterviewConfig(Fixtures.Dossier, purpose: SessionPurpose.Interview, board: new BoardData(facts));
        var verbs = CueRights.Verbs(BoardRoom.Interview, CueRights.Has(facts), config.DrawingPolicy);
        Assert.True(verbs.SequenceEqual(["show", "add", "clear", "note"]), string.Join(", ", verbs));
    }

    /// With no board data a session starts and draws nothing: every tag is dropped with one plain log line, and nobody is told.
    [Fact]
    public async Task WithNoBoardDataNothingIsDrawn()
    {
        var (_, lines) = WorkedLines(BoardRoom.Lesson, count: 1);
        foreach (var purpose in Enum.GetValues<SessionPurpose>())
        {
            var h = new CueHarness(null, purpose, mode: IOMode.Text);
            await h.StartThroughIntro();
            await h.Typed("Show me.", $"[BOARD array 3 1 2] {lines[0]} Here.");
            await h.Typed("Okay.", "Go on.");
            Assert.True((await h.Drawn()).Count == 0);
            var notes = h.Sink.Events.Select(e => e.Kind is SessionEvent.KindType.Notice n && n.Value.Message.Contains("dropped a board tag", StringComparison.Ordinal) ? n.Value.Message : null)
                .OfType<string>().ToList();
            Assert.True(notes.Count == 2 && notes.All(n => n.Contains("the question has no board data", StringComparison.Ordinal)), string.Join("|", notes));
            Assert.True((await h.Read(e => e.DrawingProblems)).Count == 0, "nothing is told to the model");
            Assert.True(h.TalkerRequests.FirstOrDefault()?.System.Select(s => s.Text).Aggregate("", (a, b) => a + b).Contains(PromptLibrary.Part("board-off"), StringComparison.Ordinal) == true);
        }
    }

    /// Marks age out at a reply (figure.json marks.ageing): the engine counts the teacher's replies heard for the room to tell the
    /// page, the call says so, and a report whose text changed with no new cue (the marks it took off) reaches the talker.
    [Fact]
    public async Task RepliesHeardAreCountedAndAnAgedReportIsTold()
    {
        var (facts, _) = WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        var before = (await h.Engine.CurrentSnapshot()).TeacherReplies;
        await h.Typed("One.", "Okay.");
        Assert.Equal(before + 1, (await h.Engine.CurrentSnapshot()).TeacherReplies);
        var request = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("r", new BoardRequest.OpType.Reply(3)), CoreJson.Default.BoardRequest));
        Assert.True(request["op"]?.StringValue == "reply" && request["reply"]?.IntValue == 3);
        await h.Engine.BoardReport(new BoardReport(through: 1, text: "On the board: a highlight."));
        await h.Typed("Two.", "Okay.");
        var aged = "Taken off, untouched for 3 replies: good on f.";
        await h.Engine.BoardReport(new BoardReport(through: 1, text: aged, aged: [new BoardReport.AgedType(figure: "f", id: "good")]));
        await h.Typed("Three.", "Okay.");
        Assert.True(h.State(3).Contains(aged), h.State(3));
    }

    /// The addresses of a reply's cues dropped after they were read (typed-number, too-long, not-shown, again, echo) are told to the
    /// page with that reply, so a mark they reach is kept (figure.json marks.ageing); a cue that was no cue, a cue the page got and
    /// the next reply's own drops are not mixed in. The call carries them as `aimed`, and leaves the field out when none.
    [Fact]
    public async Task TheAddressesOfDroppedCuesAreToldWithTheirReply()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        var before = (await h.Engine.CurrentSnapshot()).TeacherReplies;
        var aimedBad = "[BOARD pointer grid:0/0 \"9999 items\"; arrow grid:1/1 to grid:2/2 \"8888 cells\"; highlight grid:3/3 grid:4/4 as nonsense tone x]";
        await h.Typed("Show me.", $"{aimedBad} {lines[0]} Here.");
        var snapshot = await h.Engine.CurrentSnapshot();
        Assert.Equal(before + 1, snapshot.TeacherReplies);
        Assert.True(snapshot.Aimed(before).SequenceEqual(["grid:0/0", "grid:1/1", "grid:2/2"]), string.Join("|", snapshot.Aimed(before)));
        Assert.Empty(snapshot.Aimed(before + 1));
        await h.Typed("Again.", "[BOARD pointer grid:5/5 \"7777 more\"] Look.");
        snapshot = await h.Engine.CurrentSnapshot();
        Assert.True(snapshot.Aimed(before).SequenceEqual(["grid:0/0", "grid:1/1", "grid:2/2", "grid:5/5"]), "a reply the page was not told of is carried");
        Assert.Equal(["grid:5/5"], snapshot.Aimed(before + 1));

        static JSONValue Body(BoardRequest request) => JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(request, CoreJson.Default.BoardRequest));
        var told = Body(new BoardRequest("r", new BoardRequest.OpType.Reply(4, ["grid:0/0"])));
        Assert.True(told["op"]?.StringValue == "reply" && told["reply"]?.IntValue == 4);
        Assert.Equal(JSONValue.Parse("""["grid:0/0"]"""), told["aimed"]);
        Assert.Null(Body(new BoardRequest("r", new BoardRequest.OpType.Reply(4)))["aimed"]);  // left out when none
    }

    /// Which drops were read to their addresses (the reader's `aimedAfterReading`), and which addresses a cue's text names.
    [Fact]
    public void DropsAimedAfterReadingAndTheAddressesOfACue()
    {
        var aimed = new HashSet<Drop.CodeType>
        {
            Drop.CodeType.TypedNumber, Drop.CodeType.TooLong, Drop.CodeType.Echo, Drop.CodeType.NotShown, Drop.CodeType.Again,
            Drop.CodeType.TooMany, Drop.CodeType.NotRun,
        };
        foreach (var code in Enum.GetValues<Drop.CodeType>())
            Assert.True(new Drop("point a:0", code, "").AimedAfterReading == aimed.Contains(code), code.ToString());
        Assert.Equal(["a:0", "b:1/2", "all"], CueReader.Addresses("point a:0 b:1/2 all"));
        Assert.Equal(["a:0"], CueReader.Addresses("pointer a:0 \"words\" named p"));
        Assert.Equal(["a:0", "a:1"], CueReader.Addresses("highlight a:0 a:1 as good"));
        Assert.Equal(["a:0", "b:1"], CueReader.Addresses("arrow a:0 to b:1 \"x\""));
        Assert.True(CueReader.Addresses("note \"words\"").Count == 0 && CueReader.Addresses("show a:g").Count == 0);
    }

    /// 3.8 and R20: the report's text when its through changed since the talker last got it, else the unchanged line; the cues
    /// accepted but not drawn after it.
    [Fact]
    public async Task TheBoardLineFollowsTheReport()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        var first = "On the board: first report.";
        await h.Engine.BoardReport(new BoardReport(through: 0, text: first));
        await h.Typed("One.", "Okay.");
        Assert.Contains(first, h.State(1), StringComparison.Ordinal);
        await h.Typed("Two.", "Okay.");
        Assert.True(h.State(2).Contains(InterviewEngine.ReportUnchanged) && !h.State(2).Contains(first));
        await h.Typed("Three.", $"{lines[0]} Here.");
        var cue = lines[0]["[BOARD ".Length..^1];
        await h.Typed("Four.", "Okay.");
        Assert.True(h.State(4).Contains(cue), "a published cue the page hasn't reported yet");
        var second = "On the board: second report.";
        await h.Engine.BoardReport(new BoardReport(through: 1, text: second));
        await h.Typed("Five.", "Okay.");
        Assert.True(h.State(5).Contains(second) && !h.State(5).Contains(cue));
    }

    /// A tag the page never performed (its call failed, or the page was not open) is told as refused drawings in a lesson, and is
    /// not listed as still to come.
    [Fact]
    public async Task ATagThePageNeverPerformedIsToldAndNotWaiting()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Show me.", $"{lines[0]} Here.");
        var cue = lines[0]["[BOARD ".Length..^1];
        Assert.Equal([cue], await h.Read(e => e.CuesNotDrawn()));
        var seq = (await h.Engine.CurrentSnapshot()).BoardDrawings.Last().Id;
        await h.Engine.BoardCuesFailed(seq, [cue], "not-open: no session");
        Assert.Empty(await h.Read(e => e.CuesNotDrawn()));
        await h.Typed("Okay.", "Go on.");
        var waitingLine = new string(InterviewEngine.ReportWaiting.TakeWhile(c => c != '{').ToArray());
        Assert.True(h.State(2).Contains("not-open") && !h.State(2).Contains(waitingLine));
    }

    /// Every tag the reader reads is in the session log with what it kept and dropped, and the cue log follows each cue from
    /// the reader to its word and the page: the sentence it opens, the learner's message before it, and the page's verdict.
    [Fact]
    public async Task TheCueLogFollowsEachCueFromReaderToPage()
    {
        var (facts, lines) = WorkedLines(BoardRoom.Lesson, count: 1);
        var bad = "[BOARD array a 3 2 4]";
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Typed("Show me the first one.", $"Sure. {bad} Not that. {lines[0]} Here it is. What next?");
        var reads = h.Sink.Events.Select(e => e.Kind as SessionEvent.KindType.CuesRead).OfType<SessionEvent.KindType.CuesRead>().ToList();
        var cue = lines[0]["[BOARD ".Length..^1];
        Assert.Equal([bad, lines[0]], reads.Select(r => r.Tag).ToList());
        Assert.True(reads[0].Kept.Count == 0 && reads[0].Drops.Select(d => d.Code).SequenceEqual([Drop.CodeType.BadFormat]));
        Assert.True(reads[1].Kept.SequenceEqual([cue]) && reads[1].Drops.Count == 0);

        var drawings = (await h.Engine.CurrentSnapshot()).BoardDrawings;
        var seq = drawings.Last().Id;
        var entries = CueLog.Entries(
            h.Sink.Events, drawings,
            new Dictionary<int, CuePageOutcome> { [seq] = new CuePageOutcome.Performed([new BoardResult(cue, ok: false, code: "bad-target", hint: "no such part")]) });
        Assert.Equal([1, 2], entries.Select(e => e.Order).ToList());
        Assert.True(entries[0].Reader == CueLogEntry.VerdictType.Refused && entries[0].Code == "bad-format" && entries[0].Seq is null);
        Assert.Equal("Not that.", entries[0].Sentence);
        Assert.True(entries[1].Reader == CueLogEntry.VerdictType.Accepted && entries[1].Cue == cue && entries[1].Seq == seq && entries[1].DrawnAt is not null);
        Assert.Equal("Here it is.", entries[1].Sentence);
        Assert.Equal("Show me the first one.", entries[1].Learner);
        Assert.Equal(new CueLogEntry.PageType(ok: false, code: "bad-target", hint: "no such part"), entries[1].Page);
        Assert.True(entries[1].Line?.Contains("Here it is.", StringComparison.Ordinal) == true);
    }

    /// The board line costs little over a session: a full report only when it changed, the short line otherwise.
    [Fact]
    public async Task TheBoardLineStaysSmallOverTenTurns()
    {
        var (facts, _) = WorkedLines(BoardRoom.Lesson, count: 1);
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        var most = 400;
        var @long = new string('x', most);
        var total = 0;
        for (var turn = 1; turn <= 10; turn++)
        {
            if (turn == 1 || turn == 6) await h.Engine.BoardReport(new BoardReport(through: turn, text: @long));
            await h.Typed($"Turn {turn}.", "Okay.");
            var state = h.State(turn);
            total += state.Contains(@long) ? most : state.Contains(InterviewEngine.ReportUnchanged) ? InterviewEngine.ReportUnchanged.Length : 0;
            Assert.True(state.Contains(@long) == (turn == 1 || turn == 6), $"turn {turn}");
        }
        Assert.Equal(2 * most + 8 * InterviewEngine.ReportUnchanged.Length, total);
    }
}

/// What the host does around the reader (wave-1 findings C1, C3, C5): a mark waits within a reply for the show of its figure, a
/// mark on a figure the reply cleared or never showed is dropped and told, a refusal after a refused show is told as such, a
/// cue's words may hold the numbers the question states or its sentence says, and a page refusal reaches the next turn.
public class CueHostTests
{
    internal static BoardReport Report(List<string> ids, int through = 0) =>
        new(through: through, figures: ids.Select(id => new BoardReport.Figure(id: id, form: "row", title: id, made: "menu")).ToList());

    /// A lesson on a conformance sheet's facts, with a menu figure f of parts a and b beside the question's own.
    private static async Task<CueHarness> Lesson(bool menu = true)
    {
        var (facts, _) = CueTimingTests.WorkedLines(BoardRoom.Lesson, count: 1);
        if (menu && facts is JSONValue.Object)
        {
            var obj = new Dictionary<string, JSONValue>(facts.ObjectValue!);
            var figures = new List<JSONValue>(obj.TryGetValue("figures", out var existing) ? existing.ArrayValue ?? [] : [])
            {
                JSONValue.Parse("""{"id": "f", "parts": ["a", "b"], "groups": []}"""),
            };
            obj["figures"] = new JSONValue.Array(figures);
            facts = new JSONValue.Object(obj);
        }
        var h = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        return h;
    }

    [Fact]
    public async Task AMarkBeforeItsFiguresShowInOneReplyFollowsTheShow()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(Report([]));
        await h.Typed("Show me.", "Look at [BOARD point f:a] this part. [BOARD show f] Here it is.");
        Assert.Equal(["show f", "point f:a"], await h.Cues());
        Assert.Empty(await h.Read(e => e.DrawingProblems));
    }

    [Fact]
    public async Task AMarkOnAFigureTheReplyClearedIsDroppedAndTold()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(Report(["f"]));
        await h.Typed("Next.", "[BOARD clear] A new one. Look at [BOARD point f:a] this part.");
        Assert.Equal(["clear"], await h.Cues());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("not-shown: f was cleared earlier in this reply"), h.State(2));
    }

    /// A figure that is neither an input nor on the menu: nothing can put it up, so its cue waits and is told.
    [Fact]
    public async Task AMarkOnAFigureNeverShownIsToldWhenTheReplyEnds()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(Report(["g"]));
        await h.Typed("Where?", "Look at [BOARD point zz:a] this part, and [BOARD point g:b] that one.");
        Assert.Equal(["point g:b"], await h.Cues());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("not-shown: zz is not on the board"), h.State(2));
    }

    /// `formats/cues.json` reading.shown: a mark on a menu figure or an input that isn't up goes with the cue that puts it up just
    /// before it, as the page's sure fix would, and a later plain show of it in the reply is dropped as changing nothing.
    [Fact]
    public async Task AMarkOnAnInputOrAMenuFigureNotUpPutsItUpFirst()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(Report(["g"]));
        await h.Typed("Where?", "Look at [BOARD point f:a] this part. [BOARD show f] There.");
        Assert.Equal(["show f", "point f:a"], await h.Cues());
        Assert.Empty(await h.Read(e => e.DrawingProblems));
        // An input: see of it goes first.
        var (facts, _) = CueTimingTests.WorkedLines(BoardRoom.Lesson, needs: has => has.Tests, count: 1);
        var l = new CueHarness(facts, SessionPurpose.Learn, mode: IOMode.Text);
        await l.StartThroughIntro();
        await l.Engine.BoardReport(Report([]));
        var input = (await l.Read(e => e.InputFigures())).Inputs.First();
        await l.Typed("And there?", $"Look at [BOARD point {input.Figure}:0] the first one.");
        Assert.Equal([$"see {input.Name}", $"point {input.Figure}:0"], await l.Cues());
        Assert.Empty(await l.Read(e => e.DrawingProblems));
    }

    /// The same point again in its line, with nothing drawn between, is dropped: the soft mark is still there. In the next line
    /// it goes, since the line's end faded it.
    [Fact]
    public async Task APointTheLaserJustMadeIsDroppedUntilSomethingElseIsDrawn()
    {
        var h = await Lesson();
        await h.Typed("Where?", "Here [BOARD point f:a] this one, [BOARD point f:a] yes.");
        await h.Typed("This one?", "Yes, [BOARD point f:a] that one. And [BOARD point f:b] this.");
        await h.Typed("And now?", "[BOARD pointer f:b \"now\"] Now [BOARD point f:b] here.");
        Assert.Equal(["point f:a", "point f:a", "point f:b", "pointer f:b \"now\"", "point f:b"], await h.Cues());
        Assert.Contains(h.GuardNotes(), n => n.Contains("again", StringComparison.Ordinal) && n.Contains("point f:a", StringComparison.Ordinal));
    }

    /// R5 of round three: show of a question's input is read as see of it, and a show of a figure that is neither on the menu
    /// nor made here is dropped with a hint that names a cue that works.
    [Fact]
    public async Task AShowOfAnInputIsASeeAndAShowOfNothingNamesTheCueThatWorks()
    {
        (JSONValue Facts, string Name)? found = null;
        foreach (var file in CueConformanceTests.Files("sheets"))
        {
            var facts = CueConformanceTests.Json(file)["facts"]!;
            var passed = (facts["params"]?.ArrayValue ?? []).FirstOrDefault(p => p["passed"]?.BoolValue == true);
            if (CueRights.Has(facts).Tests && (facts["figures"]?.ArrayValue ?? []).Count == 0 && passed?["name"]?.StringValue is { } name)
            {
                found = (facts, name);
                break;
            }
        }
        Assert.NotNull(found);
        var (factsFound, nameFound) = found.Value;
        var h = new CueHarness(factsFound, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Engine.BoardReport(Report([]));
        await h.Typed("Show me.", $"[BOARD show {CueFigures.IdFromName(nameFound)}] Here it is. [BOARD show zz] And this.");
        Assert.Equal([$"see {nameFound}"], await h.Cues());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains($"not-shown: zz is no stored figure, and this question's menu is empty; to put something up, write put {nameFound} = values"),
            h.State(2));
    }

    /// R6 of round three, in an interview only (`formats/cues.json` reading.idle): in a lesson a show of the figure in focus,
    /// already showing what it asks, goes to the page, which lights a whole map's group again or does nothing; the teacher is
    /// never told of it.
    [Fact]
    public async Task AShowOfWhatIsUpGoesToThePageInALesson()
    {
        var h = await Lesson();
        var report = Report(["g", "f"]);
        report.Focus = "f";
        await h.Engine.BoardReport(report with { });
        await h.Typed("Show me.", "Look at [BOARD show f] this one.");
        await h.Typed("And?", "Again [BOARD show f] this one.");
        Assert.Equal(["show f", "show f"], await h.Cues());
        Assert.False(h.State(2).Contains("already in view"), h.State(2));
    }

    /// A note belongs to the figure in focus and leaves the focus there (figure.json engine.note): it is on the board for every
    /// check, a show of the figure still in focus after a note changes nothing and is dropped, a show of another figure or of the
    /// note itself goes, and a show of an ownerless note in focus, dropped as idle, still counts as touching that note (the
    /// figure's own id is told to the page with the reply, as an address aimed at).
    [Fact]
    public async Task ANoteIsOnTheBoardAndLeavesTheFocusWhereItWas()
    {
        var h = await Lesson();
        var report = Report(["g", "f", "note"]);
        report.Focus = "f";
        await h.Engine.BoardReport(report with { });
        await h.Typed("Show me.", "Look at [BOARD show f] this one, and [BOARD show note] this.");
        Assert.True((await h.Cues()).SequenceEqual(["show f", "show note"]), "a note counts as on the board; a lesson's show goes to the page");
        await h.Typed("And?", "Look at [BOARD show g] that one.");
        Assert.True((await h.Cues()).SequenceEqual(["show f", "show note", "show g"]), "another figure still goes");

        report.Focus = "note";   // nothing was in focus when the note was sent: it took the focus
        report.Through = (await h.Engine.CurrentSnapshot()).BoardDrawings.LastOrDefault()?.Id ?? 0;
        await h.Engine.BoardReport(report with { });
        var before = (await h.Engine.CurrentSnapshot()).TeacherReplies;
        await h.Typed("Again?", "Look at [BOARD show note] that note.");
        Assert.True((await h.Cues()).SequenceEqual(["show f", "show note", "show g", "show note"]), "in a lesson an idle show goes too");
        var aimed = (await h.Engine.CurrentSnapshot()).Aimed(before);
        Assert.Empty(aimed);
        await h.Typed("Then?", "Look at [BOARD show f] this one.");
        Assert.Equal(["show f", "show note", "show g", "show note", "show f"], await h.Cues());
    }

    /// `<id>-example` (figure.json engine.example): the figure a put of other values pushed aside is on the board under that id,
    /// which the reader never predicts or refuses by shape. It is named in no cue until the page's report lists it; then every
    /// check treats it as any figure on the board, and a name written with _ or capitals folds to it (reading.spelling).
    [Fact]
    public async Task AFigureKeptAsItsExampleIsLearnedFromTheReport()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(Report(["f"]));
        await h.Typed("Back?", "Back to [BOARD show f-example] the first one.");
        Assert.True((await h.Cues()).Count == 0, "not predicted: nothing has said f-example is there");
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("not-shown: f-example is not on the menu and was not made in this session"), h.State(2));

        await h.Engine.BoardReport(Report(["f", "f-example"], through: (await h.Engine.CurrentSnapshot()).BoardDrawings.LastOrDefault()?.Id ?? 0));
        await h.Typed("Show it.", "Back to [BOARD show f-example] the first one, and [BOARD point F_Example:a] this part.");
        Assert.True((await h.Cues()).SequenceEqual(["show f-example", "point f-example:a"]), "shown, and its name folded as R7 reads any");
        await h.Typed("Okay.", "Go on.");
        Assert.False(h.State(4).Contains("f-example is not"), h.State(4));
    }

    /// R4 of round three: the memory of the last point lasts to its line's end, and a change of the work ends it. A reply between,
    /// or a code edit, lets the same point go again.
    [Fact]
    public async Task APointRepeatsAfterAReplyBetweenOrAChangeOfTheWork()
    {
        var h = await Lesson();
        await h.Typed("Where?", "Here [BOARD point f:a] this one.");
        await h.Typed("Hmm.", "Take your time.");
        await h.Typed("Lost again.", "Look [BOARD point f:a] here.");
        await h.Engine.CodeChanged("x = 1");
        await h.Typed("And now?", "Still [BOARD point f:a] here.");
        Assert.Equal(["point f:a", "point f:a", "point f:a"], await h.Cues());
        Assert.DoesNotContain(h.GuardNotes(), n => n.Contains("again", StringComparison.Ordinal));
    }

    /// C1 of round four: a point the page refused drew no laser, so it is not remembered; the same point on the next reply goes
    /// to the page again rather than being dropped as "the laser was just there". So does one after a tag the page never performed.
    [Fact]
    public async Task APointThePageRefusedIsNotRemembered()
    {
        var h = await Lesson();
        await h.Typed("Where?", "Here [BOARD point f:a] this one.");
        var first = (await h.Engine.CurrentSnapshot()).BoardDrawings.Last();
        var tag = Assert.IsType<BoardDrawing.CuesCase>(first.Drawing).Tag;
        var refused = new BoardResponse
        {
            V = 1, Id = "c1", Ok = true, Engine = null, Seq = first.Id,
            Results = [new BoardResult("point f:a", ok: false, code: "bad-target", hint: "there is no a")], Report = null, Error = null,
        };
        await BoardPageAnswer.Applied(refused, first.Id, tag, h.Engine);
        await h.Typed("This one?", "Yes, [BOARD point f:a] that one.");
        Assert.Equal(["point f:a", "point f:a"], await h.Cues());
        Assert.False(h.GuardNotes().Any(n => n.Contains("again", StringComparison.Ordinal)), string.Join("|", h.GuardNotes()));

        var second = (await h.Engine.CurrentSnapshot()).BoardDrawings.Last();
        var again = Assert.IsType<BoardDrawing.CuesCase>(second.Drawing).Tag;
        await BoardPageAnswer.Applied(null, second.Id, again, h.Engine);
        await h.Typed("Still?", "Yes, [BOARD point f:a] there.");
        Assert.Equal(["point f:a", "point f:a", "point f:a"], await h.Cues());
        Assert.False(h.GuardNotes().Any(n => n.Contains("again", StringComparison.Ordinal)), string.Join("|", h.GuardNotes()));
    }

    /// C3 of round four: a put of the values its figure already shows changes nothing and is dropped, told once; so is a clear of
    /// that figure followed in the same tag by the same put, as one drop. Other values go, and a put after a clear in an earlier
    /// reply goes.
    [Fact]
    public async Task APutOfWhatIsAlreadyThereIsDroppedToldOnce()
    {
        (JSONValue Facts, List<string> Put)? found = null;
        foreach (var file in CueConformanceTests.Files("sheets"))
        {
            var facts = CueConformanceTests.Json(file)["facts"]!;
            if (facts["put"]?.ArrayValue?.Select(v => v.StringValue).OfType<string>().ToList() is { Count: 2 } pair) { found = (facts, pair); break; }
        }
        Assert.NotNull(found);
        var (facts0, put) = found.Value;
        var (name, values) = (put[0], put[1]);
        var id = CueFigures.IdFromName(name);
        var h = new CueHarness(facts0, SessionPurpose.Learn, mode: IOMode.Text);
        await h.StartThroughIntro();
        await h.Engine.BoardReport(Report([]));
        await h.Typed("Show me.", $"[BOARD put {name} = {values}] Take this one.");
        await h.Typed("And?", $"[BOARD put {name} = {values}] Look at it again.");
        await h.Typed("Hmm.", "Fine.");
        Assert.True(h.State(3).Contains($"again: {id} already shows these values"), h.State(3));
        await h.Typed("Again?", $"[BOARD clear {id}; put {name} = {values}] Once more.");
        Assert.True((await h.Cues()).SequenceEqual([$"put {name} = {values}"]));
        Assert.True(h.GuardNotes().Any(n => n.Contains("told once before", StringComparison.Ordinal) && n.Contains($"put {name}", StringComparison.Ordinal)), string.Join("|", h.GuardNotes()));
        await h.Typed("Other?", $"[BOARD clear {id}] Gone. [BOARD put {name} = {values}] Back.");
        Assert.True((await h.Cues()).SequenceEqual([$"put {name} = {values}", $"clear {id}", $"put {name} = {values}"]), "a clear then a put in two tags is two cues");
    }

    /// The page's answer that a mark was taken off to make room reaches the teacher's next turn, as a refusal does, and once.
    [Fact]
    public async Task AMarkTakenOffToMakeRoomIsToldOnTheNextTurn()
    {
        var h = await Lesson();
        await h.Typed("Where?", "[BOARD callout f:a \"third\"] This one.");
        var answer = JsonSerializer.Deserialize("""
            {"v":1,"id":"c1","ok":true,"seq":1,"results":[{"cue":"callout f:a \"third\"","ok":true,
             "did":"callout callout-3 on f; took off callout-1: a figure keeps 2 callouts"}],"report":{"through":1,"figures":[],"text":"a"}}
            """, CoreJson.Default.BoardResponse);
        var tag = new CueTag("[BOARD callout f:a \"third\"]", [new Cue("callout", "callout f:a \"third\"")]);
        await BoardPageAnswer.Applied(answer, 1, tag, h.Engine);
        await h.Typed("And?", "Go on.");
        await h.Typed("Then?", "Next.");
        Assert.True(h.State(2).Contains("took off callout-1: a figure keeps 2 callouts"), h.State(2));
        Assert.False(h.State(3).Contains("took off callout-1"), "told once");
    }

    [Fact]
    public async Task AClearOfNothingIsDroppedAndTold()
    {
        var h = await Lesson();
        await h.Engine.BoardReport(Report([]));
        await h.Typed("Done.", "[BOARD clear] All of them pass. [BOARD clear g] Next.");
        Assert.Empty(await h.Cues());
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("not-shown: the board is already clear"), h.State(2));
        Assert.True(h.State(2).Contains("not-shown: g is not on the board"), h.State(2));
    }

    [Fact]
    public async Task WithNoReportFromThePageEveryCueGoes()
    {
        var h = await Lesson();
        await h.Typed("Where?", "Look at [BOARD point f:a] this part.");
        Assert.Equal(["point f:a"], await h.Cues());
    }

    [Fact]
    public async Task ARefusalAfterARefusedShowIsToldAsFollowingIt()
    {
        var h = await Lesson();
        await h.Engine.DrawingFailed("show f", "too-big: the figure is wider than the board allows");
        await h.Engine.DrawingFailed("point f:a", "bad-target: f is not on the board");
        var told = await h.Read(e => e.DrawingProblems);
        Assert.True(told.LastOrDefault()?.Contains("its show was refused (too-big", StringComparison.Ordinal) == true, string.Join("|", told));
        await h.Engine.BoardReport(Report(["f"]));
        await h.Engine.DrawingFailed("point f:a", "bad-target: no part a");
        Assert.True((await h.Read(e => e.DrawingProblems)).LastOrDefault() == "point f:a: bad-target: no part a", "a report with f on the board ends it");
    }

    [Fact]
    public async Task WordsMayHoldNumbersTheQuestionStatesOrTheSentenceSays()
    {
        var h = await Lesson();
        var stated = CueReader.TypedNumbers(Fixtures.Dossier.Examples[0].Explanation ?? "").First();
        await h.Typed("Hmm.", $"""
            [BOARD note "gap of {stated}"] That gap matters. [BOARD note "37 left"] That leaves 37 of them. [BOARD note "41 left"] Then fewer.
            """);
        Assert.Equal([$"note \"gap of {stated}\"", "note \"37 left\""], await h.Cues());
        Assert.Contains(h.GuardNotes(), n => n.Contains("typed-number", StringComparison.Ordinal) && n.Contains("41", StringComparison.Ordinal));
    }

    /// R1 of round three: a value matches in any written form. The learner spells it and the note writes digits; the sentence
    /// gives it with a word of scale; a constant of time with its unit is given; a value worked out from given ones is not.
    [Fact]
    public async Task AValueMatchesInAnyWrittenForm()
    {
        var h = await Lesson();
        await h.Typed("Can we try a twenty dollar order split three ways?",
            "[BOARD note \"$20 order\"] Take one order. [BOARD note \"100M a day\"] Say there are a hundred million of them a day. "
            + "[BOARD note \"86,400 s a day\"] A day is that many seconds. [BOARD note \"6.67 each\"] Three ways leaves a remainder.");
        Assert.Equal(["note \"$20 order\"", "note \"100M a day\"", "note \"86,400 s a day\""], await h.Cues());
        Assert.Contains(h.GuardNotes(), n => n.Contains("typed-number", StringComparison.Ordinal) && n.Contains("6.67 each", StringComparison.Ordinal));
    }

    [Fact]
    public async Task APageRefusalReachesTheNextTurn()
    {
        var h = await Lesson();
        await h.Typed("Show me.", "[BOARD point f:a] Here.");
        var drawing = (await h.Engine.CurrentSnapshot()).BoardDrawings.Last();
        var tag = Assert.IsType<BoardDrawing.CuesCase>(drawing.Drawing).Tag;
        var response = new BoardResponse
        {
            V = 1, Id = "c1", Ok = true, Engine = null, Seq = drawing.Id,
            Results = [new BoardResult("point f:a", ok: false, code: "bad-target", hint: "the grid has no a")], Report = null, Error = null,
        };
        await BoardPageAnswer.Applied(response, drawing.Id, tag, h.Engine);
        await h.Typed("Okay.", "Go on.");
        Assert.True(h.State(2).Contains("point f:a: bad-target: the grid has no a"), h.State(2));
    }
}
