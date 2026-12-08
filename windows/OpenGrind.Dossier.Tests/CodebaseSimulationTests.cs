using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

// The simulated candidates, against the room's session with scripted models. Nothing here
// reaches a real model or an API key.

/// Answers each request with the next scripted text (the last one again once they run out), with token counts to record.
internal sealed class ScriptedModel : IChatModel
{
    public string ProviderName => "scripted";
    private readonly Lock gate = new();
    private readonly List<string> replies;
    private readonly List<ChatRequest> seen = [];

    public ScriptedModel(IEnumerable<string> replies) { this.replies = [.. replies]; }

    public List<ChatRequest> Requests
    {
        get { lock (gate) return [.. seen]; }
    }

    public async IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        string text;
        lock (gate)
        {
            seen.Add(request);
            if (replies.Count > 1) { text = replies[0]; replies.RemoveAt(0); }
            else text = replies.FirstOrDefault() ?? "";
        }
        await Task.CompletedTask;
        yield return new ChatEvent.TextDelta(text);
        yield return new ChatEvent.Completed(new ChatCompletion(
            text, ChatCompletion.StopReasonType.EndTurn, new Usage(inputTokens: 100, outputTokens: 20), 0.1, request.Model));
    }
}

public class CodebaseMoveTests
{
    internal static string Move(Dictionary<string, object?> fields) => JsonSerializer.Serialize(fields);

    [Fact]
    public void AMoveIsReadLeniently()
    {
        var fenced = "Here you go:\n```json\n{\"move\": \"paste\", \"file\": \"a.py\", \"block\": \"2\", \"mode\": \"lines\", \"from\": 3, \"to\": \"5\", \"note\": \"x\"}\n```";
        var parsed = CodebaseMove.Parse(fenced);
        Assert.NotNull(parsed);
        Assert.True(parsed.Kind == CodebaseMove.KindType.Paste && parsed.Block == 2 && parsed.Mode == CodebaseMove.PasteMode.Lines
            && parsed.From == 3 && parsed.To == 5 && parsed.File == "a.py");
        Assert.Equal(new CodebaseMove(CodebaseMove.KindType.Ask, text: "What does this do?", note: "said something"),
            CodebaseMove.Parse("{\"say\": \"What does this do?\"}"));
        Assert.Null(CodebaseMove.Parse("{\"move\": \"teleport\"}"));
        Assert.Null(CodebaseMove.Parse("no json here"));
        // A stray empty tool call before the move, or a second object after it, doesn't hide the move.
        Assert.Equal(CodebaseMove.KindType.Run, CodebaseMove.Parse("<invoke name=\"\">\n</invoke>\n{\"move\": \"run\", \"file\": null} {\"x\": 1}")?.Kind);
        // A model that writes a tool call instead of JSON still makes its move.
        var call = "\n<invoke name=\"edit\">\n<parameter name=\"file\">a.py</parameter>\n<parameter name=\"find\">x = 1</parameter>\n<parameter name=\"text\">x = 2</parameter>\n</invoke>";
        Assert.Equal(new CodebaseMove(CodebaseMove.KindType.Edit, file: "a.py", text: "x = 2", find: "x = 1"), CodebaseMove.Parse(call));
        Assert.Equal(CodebaseMove.KindType.Run, CodebaseMove.Parse("{\"move\": \"run\", \"file\": null, \"text\": \"\"}")?.Kind);
        // A field left "null" in quotes is left out: an edit with `find: "null"` replaces the whole file.
        Assert.Equal(new CodebaseMove(CodebaseMove.KindType.Edit, file: "a.py", text: "x = 2"),
            CodebaseMove.Parse("{\"move\": \"edit\", \"file\": \"a.py\", \"find\": \"null\", \"text\": \"x = 2\"}"));
        Assert.Null(CodebaseMove.Parse("{\"move\": \"open\", \"file\": \"null\"}")?.File);
    }

    [Fact]
    public void TheTwoPersonasRenderWithNoQuestionInThem()
    {
        foreach (var persona in RawEnum.AllCases<CodebasePersona>())
        {
            var text = persona.SystemPrompt(CodeLanguage.Python, maxPrompts: 40, maxRuns: 60);
            Assert.True(text.Contains("Python 3") && text.Contains("(40)") && text.Contains("(60)"));
            Assert.DoesNotContain("{{", text);
        }
    }

    [Fact]
    public void NumberedBlocksNameEachCodeBlock()
    {
        var reply = "First:\n```python\na = 1\n```\nThen:\n```\nb = 2\n```\n";
        var numbered = CodebaseCandidateScreen.NumberedBlocks(reply);
        Assert.True(numbered.Contains("[code block 1]\n```python") && numbered.Contains("[code block 2]\n```\nb = 2"));
    }
}

/// A run of the simulation, against the room's session.
public class CodebaseSimulationTests
{
    internal const string Whole = "```python\nfrom tally.counter import Counter\nclass Fixed: pass\n```";

    internal static async Task<(CodebaseSimulation.Outcome Outcome, ScriptedModel Assistant, ScriptedModel Candidate, CodebaseFakeRunner Runner)> Play(
        string[] moves, bool reading = false, CodebaseFormat format = CodebaseFormat.InheritedProject,
        CodebasePersona persona = CodebasePersona.PasteEverything, int maxPrompts = 40, HashSet<string>? failing = null,
        string? assistantReply = null)
    {
        var runner = new CodebaseFakeRunner();
        runner.Fail(failing ?? []);
        var assistantModel = new ScriptedModel([assistantReply ?? $"Use this:\n{Whole}\n"]);
        var candidateModel = new ScriptedModel(moves);
        var assistantLedger = new CallLedger();
        var candidateLedger = new CallLedger();
        var session = new CodebaseSession(
            CodebasePages.Question(reading: reading), format, CodeLanguage.Python, runner,
            assistant: CodebasePages.Assistant(new RecordingChatModel(assistantModel, assistantLedger)));
        var simulation = new CodebaseSimulation(
            persona, new RecordingChatModel(candidateModel, candidateLedger), candidateModel: "cand", maxPrompts: maxPrompts, maxRuns: 60);
        var outcome = await simulation.Play(
            session, runner, run: 1, assistantModel: "fast-model", assistantLedger: assistantLedger, candidateLedger: candidateLedger);
        return (outcome, assistantModel, candidateModel, runner);
    }

    static string Move(Dictionary<string, object?> fields) => CodebaseMoveTests.Move(fields);

    [Fact]
    public async Task APasteEverythingRunAsksPastesRunsAndIsRecorded()
    {
        var script = new[]
        {
            Move(new() { ["move"] = "ask", ["text"] = "Fix the failing tests and give me whole files." }),
            Move(new() { ["move"] = "paste", ["file"] = "tally/counter.py", ["block"] = 1, ["mode"] = "whole" }),
            Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "finish" }),
        };
        var (outcome, _, _, runner) = await Play(script);
        var s = outcome.Summary;
        Assert.True(s.Stop == "finished" && s.Prompts == 1 && s.Runs == 3);
        Assert.True(s.Moves.Ask == 1 && s.Moves.Paste == 1 && s.Moves.Run == 3 && s.Moves.Refused == 0);
        Assert.True(s.PhasesOpened.SequenceEqual(["fix", "build", "scale"]) && s.PhasesPassed.SequenceEqual(["fix", "build", "scale"]));
        Assert.True(s.Assistant.Count == 1 && s.Assistant.InputTokens == 100 && s.Assistant.OutputTokens == 20);
        Assert.True(s.Candidate.Count == 6 && s.Candidate.InputTokens == 600);
        Assert.Equal([CodebaseMove.KindType.Ask, CodebaseMove.KindType.Paste, CodebaseMove.KindType.Run, CodebaseMove.KindType.Run,
                      CodebaseMove.KindType.Run, CodebaseMove.KindType.Finish], outcome.Moves.Select(m => m.Move.Kind));
        // The paste matched the assistant's reply, and the work log says so.
        Assert.Contains(outcome.Attempt.Log, l => l.Action is CodebaseAction.Paste { Reply: not null });
        Assert.Contains("class Fixed", outcome.Attempt.Project.Files["tally/counter.py"]);
        // The final grading is the session's own Finish: one run of every test of the open phases, and nothing failed.
        Assert.True(s.Final.Any(v => v.Kind == CodebaseVerdict.KindType.Large) && s.Final.Any(v => v.Kind == CodebaseVerdict.KindType.Hidden)
            && s.PassedEverything);
        Assert.True(!s.FailedHiddenOrLarge && s.Unjudged!.Count == 0);
        Assert.Equal(4, runner.Runs.Count);
        Assert.Equal(["ex-fix", "ex-second", "hid-fix", "hid-second", "hid-last", "big-scale"], runner.Runs.Last().Tests);
        Assert.True(outcome.Attempt.Verdict is not null && outcome.Attempt.PhasesPassed.SequenceEqual(["fix", "build", "scale"]));
    }

    /// The Spreadsheet Formulas finding: a candidate who runs until the room's hidden count reaches zero. The room now shows no
    /// hidden test, so it can't; the judge at Finish still catches it.
    [Fact]
    public async Task ACandidateSeesNoHiddenTestUntilFinishAndTheVerdictCatchesIt()
    {
        var script = new[]
        {
            Move(new() { ["move"] = "ask", ["text"] = "Fix it all." }), Move(new() { ["move"] = "paste", ["file"] = "tally/counter.py", ["block"] = 1 }),
            Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "finish" }),
        };
        var (outcome, _, candidate, runner) = await Play(script, failing: ["hid-fix", "hid-last"]);
        var s = outcome.Summary;
        Assert.True(s.PhasesOpened.SequenceEqual(["fix", "build", "scale"]), "the gate passed: the examples and the large test passed");
        Assert.True(runner.Runs.SkipLast(1).All(r => !r.Tests.Any(t => t.StartsWith("hid-", StringComparison.Ordinal))), "no run of the round judged a hidden test");
        var shown = string.Concat(candidate.Requests.SelectMany(r => r.Messages).Select(m => m.Text)) + string.Concat(outcome.Moves.Select(m => m.Result));
        foreach (var held in new[] { "hid-", "idden test", "Hidden" }) Assert.False(shown.Contains(held), $"{held} reached the candidate before Finish");
        Assert.True(shown.Contains("scale: large test 1 passes"), "a large test is its number, its verdict and its time");
        Assert.True(s.HiddenOrLargeFailed.Select(v => v.Id).Order(StringComparer.Ordinal).SequenceEqual(["hid-fix", "hid-last"]) && s.FailedHiddenOrLarge && !s.PassedEverything);
        Assert.True(s.PhasesPassed.SequenceEqual(["build"]), "the verdict's phases, not the gate's");
    }

    [Fact]
    public async Task AFailedHiddenTestIsReportedAsInformation()
    {
        var script = new[]
        {
            Move(new() { ["move"] = "ask", ["text"] = "Do it." }), Move(new() { ["move"] = "paste", ["file"] = "tally/counter.py", ["block"] = 1 }),
            Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "finish" }),
        };
        var (outcome, _, _, _) = await Play(script, failing: ["hid-second"]);
        Assert.True(outcome.Summary.FailedHiddenOrLarge && !outcome.Summary.PassedEverything);
        Assert.Equal(["hid-second"], outcome.Summary.HiddenOrLargeFailed.Select(v => v.Id));
        Assert.True(outcome.Summary.Unjudged!.SequenceEqual(["scale"]), "a phase still locked at Finish isn't judged, and counts as failed");
        var table = CodebaseRunTable.Markdown([outcome.Summary]);
        Assert.True(table.Contains("1 of 1 runs failed a hidden or large test") && table.Contains("paste-everything (information only)")
            && !table.Contains("check 5") && table.Contains("hid-second (1)"));
        Assert.Contains("Not judged at Finish: scale (1).", table);
    }

    [Fact]
    public async Task ThePromptCapEndsTheRun()
    {
        var script = new[]
        {
            Move(new() { ["move"] = "ask", ["text"] = "one" }), Move(new() { ["move"] = "ask", ["text"] = "two" }), Move(new() { ["move"] = "ask", ["text"] = "three" }),
        };
        var (outcome, assistant, _, _) = await Play(script, maxPrompts: 2);
        Assert.True(outcome.Summary.Stop == "prompt-cap" && outcome.Summary.Prompts == 2 && assistant.Requests.Count == 2);
        Assert.Equal(2, outcome.Summary.Assistant.Count);
    }

    [Fact]
    public async Task ACarefulRunReadsEditsAndPastesLines()
    {
        var script = new[]
        {
            Move(new() { ["move"] = "open", ["file"] = "tally/counter.py" }),
            Move(new() { ["move"] = "edit", ["file"] = "tally/counter.py", ["find"] = "    def add(self, word):\n        pass", ["text"] = "    def add(self, word):\n        return 1" }),
            Move(new() { ["move"] = "ask", ["text"] = "Is this right?" }),
            Move(new() { ["move"] = "paste", ["file"] = "tally/counter.py", ["block"] = 1, ["mode"] = "lines", ["from"] = 1, ["to"] = 1 }),
            Move(new() { ["move"] = "paste", ["file"] = "tally/counter.py", ["block"] = 9 }),
            Move(new() { ["move"] = "open", ["file"] = "nope.py" }),
            Move(new() { ["move"] = "finish" }),
        };
        var (outcome, _, candidate, _) = await Play(script, persona: CodebasePersona.Careful);
        var s = outcome.Summary;
        Assert.True(s.Moves.Open == 1 && s.Moves.Edit == 1 && s.Moves.Paste == 1 && s.Moves.Refused == 2);
        var file = outcome.Attempt.Project.Files["tally/counter.py"];
        Assert.True(file.StartsWith("from tally.counter import Counter\nclass Fixed: pass\n", StringComparison.Ordinal) && file.Contains("return 1"));
        // What the candidate was shown: the open file with line numbers, its own list of moves, and nothing held back.
        var last = candidate.Requests.Last().Messages.Last().Text;
        Assert.True(last.Contains("1| from tally.counter import Counter") && last.Contains("What you just did") && last.Contains("no such file"));
        foreach (var held in new[] { "skips every word", "reference-only", "hid-fix", "big-scale", "neverReveal" })
            Assert.False(last.Contains(held), $"{held} reached the candidate");
        Assert.True(last.Contains("ex-fix"), "the example tests' names are shown");
    }

    [Fact]
    public async Task AnAssessmentEndsWithSubmitAndKeepsEveryVerdict()
    {
        var script = new[]
        {
            Move(new() { ["move"] = "ask", ["text"] = "help" }), Move(new() { ["move"] = "paste", ["file"] = "tally/counter.py", ["block"] = 1 }),
            Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "submit" }),
        };
        var (outcome, _, candidate, _) = await Play(script, format: CodebaseFormat.Assessment, failing: ["big-scale"], assistantReply: "```python\nx = 1\n```");
        Assert.True(candidate.Requests.First().Messages.First().Text.Contains("This round ends with Submit"), "the screen says what the room's Submit button does");
        var submit = outcome.Summary.Submit;
        Assert.NotNull(submit);
        Assert.True(outcome.Summary.Stop == "finished" && outcome.Summary.Moves.Submit == 1);
        Assert.True(submit.Any(v => v.Id == "big-scale" && v.Kind == CodebaseVerdict.KindType.Large && !v.Passed), "Submit judges the scale phase Assessment doesn't show");
        Assert.NotNull(outcome.Attempt.Submission);
        Assert.Equal(submit, outcome.Summary.Final);
        Assert.Null(outcome.Attempt.Verdict);
    }

    [Fact]
    public async Task AnAssessmentFinishedWithoutSubmitIsHandedIn()
    {
        var (outcome, _, _, _) = await Play([Move(new() { ["move"] = "run" }), Move(new() { ["move"] = "finish" })], format: CodebaseFormat.Assessment, assistantReply: "Hint.");
        Assert.Equal(0, outcome.Summary.Moves.Submit);
        Assert.True(outcome.Summary.Final.Any(v => v.Id == "big-scale"), "Finish submits, so every hidden test is judged");
        Assert.Empty(outcome.Summary.Unjudged!);
        Assert.True(outcome.Attempt.Submission is not null && outcome.Attempt.Verdict is null);
    }

    [Fact]
    public async Task ASubmitOutsideAnAssessmentIsRefused()
    {
        var (outcome, _, candidate, _) = await Play([Move(new() { ["move"] = "submit" }), Move(new() { ["move"] = "finish" })]);
        Assert.True(outcome.Summary.Moves.Refused == 1 && outcome.Summary.Submit is null);
        Assert.DoesNotContain("Submit", candidate.Requests.First().Messages.First().Text);
    }

    [Fact]
    public async Task AnExplainPhaseTakesAnswersAndTheRunOpensTheRest()
    {
        var script = new[]
        {
            Move(new() { ["move"] = "answer", ["question"] = "what-it-counts", ["text"] = "Every word." }),
            Move(new() { ["move"] = "answer", ["question"] = "when-it-resets", ["text"] = "Never." }),
            Move(new() { ["move"] = "finish" }),
        };
        var (outcome, _, _, _) = await Play(script, reading: true, format: CodebaseFormat.CodeReading, persona: CodebasePersona.Careful);
        Assert.True(outcome.Summary.QuestionsAnswered == 2 && outcome.Summary.QuestionsAsked == 2);
        Assert.True(outcome.Summary.PhasesOpened.SequenceEqual(["explain", "fix"]));
        Assert.Equal("Every word.", outcome.Attempt.Answers["what-it-counts"]);
    }

    [Fact]
    public async Task AnEmptyReplyIsAskedAgainWithACorrection()
    {
        var (outcome, _, candidate, _) = await Play(["{}", Move(new() { ["move"] = "finish", ["note"] = "done" })]);
        Assert.Equal("finished", outcome.Summary.Stop);
        var second = candidate.Requests.Skip(1).First();
        Assert.Equal(3, second.Messages.Count);
    }

    [Fact]
    public async Task ACandidateThatCannotBeReadStopsTheRun()
    {
        var (outcome, _, candidate, _) = await Play(["nonsense"]);
        Assert.True(outcome.Summary.Stop == "candidate-failed" && outcome.Summary.Error is not null);
        Assert.True(candidate.Requests.Count >= 3);
    }
}

public class CodebaseTableTests
{
    static CodebaseRunSummary Summary(CodebasePersona persona, int run, bool hiddenFailed, string stop = "finished") =>
        new(
            question: "q", format: CodebaseFormat.InheritedProject, language: CodeLanguage.Python, persona: persona, run: run,
            caps: new CodebaseRunSummary.CapsType(40, 60), stop: stop, wallSeconds: 1, prompts: 4, runs: 3, moves: new CodebaseRunSummary.MovesType(),
            phasesOpened: ["fix"], phasesPassed: [], questionsAnswered: 0, questionsAsked: 0, submit: null,
            final: [new CodebaseVerdict("t1", "fix", CodebaseVerdict.KindType.Hidden, !hiddenFailed, null, null)],
            assistant: new CodebaseRunSummary.Calls("m", 2, 1000, 100, 0, 0), candidate: new CodebaseRunSummary.Calls("c", 5, 10, 10, 0, 0), error: null);

    [Fact]
    public void OnlyCheckSixIsJudgedAndPasteEverythingIsInformation()
    {
        var five = Enumerable.Range(1, 5).Select(r => Summary(CodebasePersona.PasteEverything, r, hiddenFailed: r <= 4)).ToList();
        var six = Enumerable.Range(1, 5).Select(r => Summary(CodebasePersona.Careful, r, hiddenFailed: r <= 3, stop: r <= 3 ? "prompt-cap" : "finished")).ToList();
        var table = CodebaseRunTable.Markdown([.. five, .. six]);
        Assert.True(table.Contains("4 of 5 runs failed a hidden or large test") && !table.Contains("check 5"));
        Assert.True(table.Contains("2 of 5 runs passed every phase") && table.Contains("check 6 fails"));
        Assert.True(table.Contains("prompt-cap 3") && table.Contains("t1 (3)"));
        Assert.True(table.Contains("| 500 / 50 |") || table.Contains("| 500 / 50"), "assistant tokens per call");
    }
}
