namespace OpenGrind.Core.Tests;

public class ReportGeneratorTests
{
    readonly ReportInput input = new(
        config: new InterviewConfig(Fixtures.Dossier, language: CodeLanguage.Python),
        transcript:
        [
            new TranscriptEntry(Speaker.Interviewer, "Hi, the problem is on your screen.", start: 2, end: 8),
            new TranscriptEntry(Speaker.Candidate, "Can k be zero?", start: 40, end: 42),
            new TranscriptEntry(Speaker.Interviewer, "", plannedText: "Never heard.", start: 43, interrupted: true),
            new TranscriptEntry(Speaker.Event, "[ran the tests: 1/2 passed]", start: 1500),
        ],
        codeTimeline: [new CodeSnapshot(at: 900, code: "def f():\n    pass"), new CodeSnapshot(at: 1400, code: "def f():\n    return True")],
        testRuns: [new TestRunRecord(at: 1500, code: "def f():\n    return True", result: Fixtures.PassingRun)],
        evidence:
        [
            new Notebook.EvidenceNote(minute: 0.7, dimension: RubricDimension.Communication, polarity: Notebook.EvidenceNote.PolarityType.Positive,
                                      observation: "Asked about k = 0", quote: "Can k be zero?"),
        ],
        finalNotebook: Fixtures.Notebook(), phaseTimeline: [new PhaseMark(Phase.Intro, at: 0), new PhaseMark(Phase.Clarify, at: 30)],
        hintLevelGiven: 1, endReason: EndReason.TimeUp, elapsed: 2700);

    [Fact]
    public void RequestShape()
    {
        var r = new ReportGenerator().Request(input);
        Assert.True(r.Model == "claude-opus-5-5" && r.Thinking == ThinkingMode.Adaptive && r.Effort == Effort.High
            && r.Purpose == ChatRequest.PurposeType.Report);
        Assert.Equal(Report.Schema(), r.JsonSchema);
        Assert.True(r.System.FirstOrDefault()?.Text.Contains("seen.add(x)") == true, "the report explains the optimal solution");
        var user = r.Messages[0].Text;
        Assert.Contains("ran 45 min, ended: timeUp", user);
        Assert.Contains("Hints given: up to level 1 of 3.", user);
        Assert.True(user.Contains("[0:40] Candidate:\nT1 Can k be zero?"), "the candidate's lines carry the ids the report cites");
        Assert.DoesNotContain("Never heard.", user);
        Assert.Contains("### C2: final code at 23:20", user);
        Assert.Contains("[0.7 min] communication, positive: Asked about k = 0 Quote: \"Can k be zero?\"", user);
    }

    [Fact]
    public void ParsesAReport()
    {
        var json = """
            {"overall":"leanHire","headline":"Solid.","dimensions":[{"dimension":"coding","signal":"hire","summary":"Clean.","evidence":[{"minute":20,"quote":"seen = set()","comment":"Good choice."}]}],
             "wentWell":["Asked about k = 0"],"toWorkOn":["Test before saying done"],
             "timeline":[{"minute":0,"phase":"intro","event":"Problem presented"}],
             "optimalSolution":{"name":"Seen set","idea":"Remember values","timeComplexity":"O(n)","spaceComplexity":"O(n)","explanation":"...","code":"def f(): pass","comparedToCandidate":"Same."}}
            """;
        var report = ReportGenerator.Of("{{LANGUAGE}}{{STRICTNESS}}{{DOSSIER}}").Parse(
            new ChatCompletion(json, ChatCompletion.StopReasonType.EndTurn, new Usage(), totalTime: 1, model: "claude-opus-5-5"));
        Assert.Equal(Report.HireSignal.LeanHire, report.Overall);
        Assert.Equal(20, report.Dimensions.First().Evidence.First().Minute);
        Assert.Equal(Phase.Intro, report.Timeline.First().Phase);
    }

    [Fact]
    public async Task GenerateRunsTheModel()
    {
        var json = """
            {"overall":"noHire","headline":"h","dimensions":[],"wentWell":[],"toWorkOn":[],"timeline":[],
             "optimalSolution":{"name":"n","idea":"i","timeComplexity":"t","spaceComplexity":"s","explanation":"e","code":"c","comparedToCandidate":"x"}}
            """;
        var model = new ReportScriptedChatModel(json);
        var (report, completion) = await new ReportGenerator().Generate(input, model);
        Assert.Equal(Report.HireSignal.NoHire, report.Overall);
        Assert.Equal("claude-opus-5-5", completion.Model);
    }

    [Fact]
    public void SnapshotSelectionKeepsTheFinalAndSpreadsTheRest()
    {
        var timeline = Enumerable.Range(0, 20).Select(i => new CodeSnapshot(at: i * 60.0, code: $"v{i}")).ToList();
        var picked = ReportGenerator.SelectSnapshots(timeline, limit: 5);
        Assert.Equal(5, picked.Count);
        Assert.True(picked.First().Code == "v0" && picked.Last().Code == "v19");
        var dupes = new List<CodeSnapshot> { new(at: 0, code: "a"), new(at: 1, code: "a"), new(at: 2, code: ""), new(at: 3, code: "b") };
        Assert.Equal(["a", "b"], ReportGenerator.SelectSnapshots(dupes, limit: 5).Select(s => s.Code));
    }
}

public class SimulatedCandidateTests
{
    public static TheoryData<CandidatePersona> Personas => new(RawEnum.AllCases<CandidatePersona>());

    [Theory]
    [MemberData(nameof(Personas))]
    public void SeesOnlyWhatACandidateSees(CandidatePersona persona)
    {
        var sim = new SimulatedCandidate(Fixtures.Dossier, CodeLanguage.Java, persona);
        var r = sim.Request("Hi, the problem is on your screen.", currentCode: "", elapsed: 30, remaining: 2670);
        var everything = string.Concat(r.System.Select(b => b.Text)) + string.Concat(r.Messages.Select(m => m.Text));
        Assert.Contains("Pair With Gap", everything);
        Assert.Contains("has_pair_with_gap(nums: list<int>, k: int) -> bool", everything);
        Assert.True(everything.Contains("twoSum"), "Java naming note");
        Assert.Contains(persona.Brief, everything);
        foreach (var secret in new[] { "hash set", "seen.add", "Seen set", "partner", "one, five, three", "Strong candidates handle", "zero-k", "Then you need two equal values" })
            Assert.False(everything.Contains(secret), $"leaked: {secret}");
        Assert.True(r.Purpose == ChatRequest.PurposeType.SimulatedCandidate && r.JsonSchema == SimulatedCandidateReply.Schema);
    }

    /// P6 of round three: the persona that learns from cases asks at two or three separate moments, each in its own words, and
    /// never names the board; its brief holds no question's content.
    [Fact]
    public void TheCasePersonaAsksAtSeparateMomentsInItsOwnWords()
    {
        var brief = CandidatePersona.AsksExamples.Brief;
        Assert.Contains("two or three separate moments", brief);
        Assert.Contains("phrased differently", brief);
        Assert.Contains("never using the words board or draw", brief);
        // Round four: in wave four it worked cases of its own, so the interviewer was never asked for one.
        Assert.Contains("ask the interviewer outright", brief);
        Assert.Contains("don't make one up yourself", brief);
        Assert.Contains("wait for the interviewer's case", brief);
    }

    /// Live try: the persona who runs a slipped attempt of their own writes it early, runs it, says what they see
    /// and not why, and waits for the mentor; its brief holds no question's, technique's or product's words.
    [Fact]
    public void TheOwnCodePersonaRunsASlippedAttemptAndWaitsForHelp()
    {
        var brief = CandidatePersona.RunsOwnCode.Brief;
        Assert.Contains("exactly one plausible slip", brief);
        Assert.Contains("Press Run as soon as it is written", brief);
        Assert.Contains("don't see why", brief);
        Assert.Contains("don't change the code at random", brief);
        Assert.Contains("step by step", brief);
    }

    /// The two personas that ask for a picture: they name no question, input or technique, and one asks about the learner's own
    /// working, the other for the candidate's input to be drawn but never the solution.
    [Fact]
    public void ThePicturePersonasAskInGeneralWords()
    {
        var learner = CandidatePersona.AsksToSeeWorking.Brief;
        Assert.Contains("draw or show it", learner);
        Assert.Contains("never the same sentence twice", learner);
        Assert.Contains("wait for what the teacher puts up", learner);
        var candidate = CandidatePersona.AsksForInputDrawn.Brief;
        Assert.Contains("drawn out", candidate);
        Assert.Contains("don't ask for the solution to be drawn", candidate);
        foreach (var brief in new[] { learner, candidate })
            foreach (var named in new[] { "array", "string", "graph", "two-sum", "stack", "sort", "hash" })
                Assert.DoesNotContain(named, brief.ToLowerInvariant());
        Assert.True(RawEnum.AllCases<CandidatePersona>().Contains(CandidatePersona.AsksToSeeWorking)
            && RawEnum.AllCases<CandidatePersona>().Contains(CandidatePersona.AsksForInputDrawn));
    }

    /// The learner new to the topic goes by new on the command line, asks what an unexplained word means and never pretends,
    /// in general words.
    [Fact]
    public void TheNewcomerAsksWhatAWordMeansAndNeverPretends()
    {
        Assert.Equal<CandidatePersona?>(CandidatePersona.Newcomer, RawEnum.Parse<CandidatePersona>("new"));
        var brief = CandidatePersona.Newcomer.Brief;
        Assert.Contains("ask what it means before anything else", brief);
        Assert.Contains("never pretend to understand", brief);
        foreach (var named in new[] { "array", "string", "graph", "two-sum", "stack", "sort", "hash" })
            Assert.DoesNotContain(named, brief.ToLowerInvariant());
    }

    /// The three Socratic learners that test whether the teacher stops asking go by their names on the command line: one goes
    /// silent twice for over two minutes and misses a question, one asks for the sums and once to be taught, one gives right
    /// answers of its own; none names a question or a technique.
    [Fact]
    public void TheLearnersWhoTestTheAskingDoWhatTheirNamesSay()
    {
        Assert.Equal<CandidatePersona?>(CandidatePersona.DriftsOff, RawEnum.Parse<CandidatePersona>("driftsOff"));
        Assert.Equal<CandidatePersona?>(CandidatePersona.DoTheMath, RawEnum.Parse<CandidatePersona>("doTheMath"));
        Assert.Equal<CandidatePersona?>(CandidatePersona.OwnWay, RawEnum.Parse<CandidatePersona>("ownWay"));
        var drifts = CandidatePersona.DriftsOff.Brief;
        Assert.Contains("twice in the lesson", drifts);
        Assert.Contains("at least two and a half minutes", drifts);
        Assert.Contains("miss a question", drifts);
        var math = CandidatePersona.DoTheMath.Brief;
        Assert.Contains("do the math for you", math);
        Assert.Contains("just teach me", math);
        Assert.Contains("working alternative to the obvious one", CandidatePersona.OwnWay.Brief);
        foreach (var persona in new[] { CandidatePersona.DriftsOff, CandidatePersona.DoTheMath, CandidatePersona.OwnWay })
            foreach (var named in new[] { "array", "string", "graph", "two-sum", "stack", "sort", "hash" })
                Assert.DoesNotContain(named, persona.Brief.ToLowerInvariant());
    }

    [Fact]
    public void AHiddenMarkIsNeverToldToTheLearner()
    {
        var line = "map (network): The map. Shown: g1. Marks: p1 at a \"hot, cold\", p2 at b (hidden), p3 at c.";
        Assert.Equal("A figure (network): The map. Marks: p1 at a \"hot, cold\", p3 at c.", BoardSight.Visible(line));
        Assert.Equal("A figure (row): X.\nA figure (row): Y.", BoardSight.Visible("x (row): X. Marks: p2 at b (hidden).\ny (row): Y."));
        // the next group isn't drawn yet
        Assert.Equal("A figure (network, system): D. Values: X.\nA figure (grid): E.",
            BoardSight.Visible("d (network, system): D. Shown: a. Next: b (1 of 3). Values: X.\ne (grid): E. Next: c."));
        Assert.Equal("A figure (row): Y. Marks: p1 at a.", BoardSight.Visible("y (row): Y. Marks: p1 at a."));
        // ids are never drawn as words
        Assert.Equal("On the board, oldest first:\nA figure (row): Leo's list. Values: none / P31.\nA figure: erased.",
            BoardSight.Visible("On the board, oldest first:\nIn focus: stub-list.\nstub-list (row): Leo's list. Shown: stub, rebuilt. All shown. Values: none / P31.\nold-map: erased."));
    }

    [Fact]
    public void TheBoardIsSeenAsThePageReportsItWhenItChanges()
    {
        var sight = new BoardSight();
        Assert.Null(sight.Event(null));
        Assert.True(sight.Event(new BoardReport(text: "The board is empty.")) is null, "an empty board is not news before anything was on it");
        var figure = new BoardReport.Figure("sketch", "network", "sketch", "drawer");
        var up = new BoardReport(through: 1, figures: [figure], text: "On the board: sketch (network): the parts.");
        var seen = sight.Event(up);
        Assert.True(seen?.Contains("sketch (network): the parts.") == true, seen ?? "");
        Assert.True(sight.Event(up) is null, "told once");
        var stepped = up with { Run = new BoardReport.RunType("s", "t", 1, 3, "step 1 of 3") };
        Assert.True(sight.Event(stepped)?.Contains("step 1 of 3") == true);
        Assert.True(sight.Event(new BoardReport(through: 2, text: "The board is empty."))?.Contains("The board is empty.") == true, "cleared is news");
    }

    [Fact]
    public void ConversationAlternatesAndDecodes()
    {
        var sim = new SimulatedCandidate(Fixtures.Dossier, CodeLanguage.Python, CandidatePersona.Average);
        _ = sim.Request("Hi.", currentCode: "", elapsed: 10, remaining: 2690);
        var reply = sim.Record(new ChatCompletion("{\"say\":\"Can k be zero?\",\"code\":null,\"runTests\":false}",
                                                  ChatCompletion.StopReasonType.EndTurn, new Usage(), totalTime: 1, model: "m"));
        Assert.Equal(new SimulatedCandidateReply("Can k be zero?"), reply);
        var r = sim.Request(null, events: ["ran the tests: 1/2 passed"], currentCode: "def f(): pass", elapsed: 20, remaining: 2680);
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User], r.Messages.Select(m => m.Role));
        Assert.Contains("(The interviewer says nothing.)", r.Messages[2].Text);
        Assert.Contains("Event: ran the tests", r.Messages[2].Text);
        Assert.Contains("def f(): pass", r.Messages[2].Text);
    }

    // From LearnTests.swift (theLearnerAndSummaryPromptsRender): the half that needs no talker prompt. Its first half, the teacher's
    // system prompt, waits for TalkerPrompt (the talker stream's LearnTests.cs).
    [Fact]
    public void TheLearnerAndSummaryPromptsRender()
    {
        var learner = new SimulatedCandidate(Fixtures.Dossier, CodeLanguage.Python, CandidatePersona.Struggling, learning: true);
        Assert.Contains("someone learning a coding problem with a mentor", learner.SystemPrompt);
        Assert.Empty(PromptLibrary.Placeholders(learner.SystemPrompt));
        var candidate = new SimulatedCandidate(Fixtures.Dossier, CodeLanguage.Python, CandidatePersona.Struggling);
        Assert.Contains("software engineering candidate", candidate.SystemPrompt);
    }
}
