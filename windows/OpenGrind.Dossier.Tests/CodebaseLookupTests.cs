using System.Text.Json;
using System.Text.Json.Nodes;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

// The assistant's lookups: the line it writes, what the room runs on the project, and the loop in the session. Every model is a
// fake (CodebaseSessionTests.cs): nothing here reaches a real model or an API key.

public class CodebaseLookupLineTests
{
    [Fact]
    public void ALookupLineIsReadStrictly()
    {
        Assert.Equal(new CodebaseLookup.RequestType.Search("def total", null), CodebaseLookup.Parse("LOOKUP search def total"));
        Assert.Equal(new CodebaseLookup.RequestType.Search("add\\(", "*.py"), CodebaseLookup.Parse("LOOKUP search add\\( in *.py"));
        Assert.Equal(new CodebaseLookup.RequestType.Search("a b", "src/**"), CodebaseLookup.Parse("LOOKUP search `a b` in `src/**`"));
        Assert.Equal(new CodebaseLookup.RequestType.Read("tally/counter.py", 3, 9), CodebaseLookup.Parse("  \nLOOKUP read tally/counter.py 3-9\nand some more"));
        Assert.Equal(new CodebaseLookup.RequestType.Read("a.py", null, null), CodebaseLookup.Parse("LOOKUP read `a.py`"));
        Assert.Equal(new CodebaseLookup.RequestType.Read("a.py", 12, null), CodebaseLookup.Parse("LOOKUP read a.py 12"));
        Assert.Equal(new CodebaseLookup.RequestType.Read("a.py", 12, 40), CodebaseLookup.Parse("LOOKUP read a.py 12–40"));
        Assert.Equal(new CodebaseLookup.RequestType.Unknown(), CodebaseLookup.Parse("LOOKUP grep x"));
        Assert.Equal(new CodebaseLookup.RequestType.Unknown(), CodebaseLookup.Parse("LOOKUP search "));
        Assert.Equal(new CodebaseLookup.RequestType.Read("a.py", null, null), CodebaseLookup.Parse("Let me look.\n\nLOOKUP read a.py"));
        Assert.Null(CodebaseLookup.Parse("One.\nTwo.\nThree.\nLOOKUP read a.py"));
        Assert.Null(CodebaseLookup.Parse("Fix it:\n```\nx = 1\n```\nLOOKUP read a.py"));
        Assert.Null(CodebaseLookup.Parse("Let me look.\nLOOKUP read a.py\nthen more"));
        Assert.Null(CodebaseLookup.Parse("lookup read a.py"));
        Assert.Null(CodebaseLookup.Parse("The answer is in a.py."));
    }

    [Fact]
    public void AReplyMayAskForSeveralLookups()
    {
        Assert.Equal(["LOOKUP search a", "LOOKUP read b.py 1-9", "LOOKUP read c.py"],
            CodebaseLookup.LookupLines("LOOKUP search a\nLOOKUP read b.py 1-9\n\nLOOKUP read c.py\nThe answer."));
        Assert.Equal(["LOOKUP search a", "LOOKUP read b.py"], CodebaseLookup.LookupLines("I'll look.\nLOOKUP search a\nLOOKUP read b.py"));
        Assert.Empty(CodebaseLookup.LookupLines("I'll look.\nLOOKUP search a\nThen.\nLOOKUP read b.py"));
        Assert.Equal(4, CodebaseLookup.LookupLines("LOOKUP a\nLOOKUP b\nLOOKUP c\nLOOKUP d").Count);
        Assert.Empty(CodebaseLookup.LookupLines("The answer."));
    }

    [Fact]
    public void LookupsAreReadOnlyWhereTheProtocolPutsThem()
    {
        Assert.Empty(CodebaseLookup.LookupLines("Write it like this:\n```\nLOOKUP read a.py\n```"));
        Assert.Empty(CodebaseLookup.LookupLines("```\nLOOKUP read a.py\n```"));
        Assert.Equal(["LOOKUP search a", "LOOKUP read b.py"], CodebaseLookup.LookupLines("Let me check both.\nLOOKUP search a\nLOOKUP read b.py"));
        Assert.Equal(["LOOKUP search a", "LOOKUP read b.py"], CodebaseLookup.LookupLines("LOOKUP search a\n\nLOOKUP read b.py"));
    }

    [Fact]
    public void AStreamingReplyIsCutOnceItsLookupsAreAsked()
    {
        var notYet = new[]
        {
            "", "LOOK", "LOOKUP search a", "LOOKUP search a\n", "LOOKUP search a\nLOO", "LOOKUP search a\nLOOKUP read b.py",
            "LOOKUP search a\n\n", "LOOKUP a\nLOOKUP b\nLOOKUP c\n", "LOOKUP a\nLOOKUP b\nLOOKUP c\nLOOK", "Let me look.\nLOOKUP search a\nmore",
            "The answer.\n",
        };
        foreach (var partial in notYet) Assert.False(CodebaseLookup.LookupsComplete(partial), partial);
        var done = new[]
        {
            "LOOKUP search a\nT", "LOOKUP search a\n\nThe answer", "LOOKUP search a\nLOOKUPS", "LOOKUP a\nLOOKUP b\nLOOKUP c\nLOOKUP d",
            "LOOKUP a\nLOOKUP b\nLOOKUP c\nThe",
        };
        foreach (var partial in done) Assert.True(CodebaseLookup.LookupsComplete(partial), partial);
    }

    [Fact]
    public void AReplyThatMayStillBeALookupIsHeldBack()
    {
        foreach (var partial in new[] { "", "  ", "LOO", "LOOKUP", "LOOKUP read", "\nLOOKUP search x" }) Assert.True(CodebaseLookup.MayBeLookup(partial), partial);
        foreach (var partial in new[] { "Look", "The", "LOOKUPS are", "lookup" }) Assert.False(CodebaseLookup.MayBeLookup(partial), partial);
    }
}

public class CodebaseLookupRunTests
{
    internal static BuildProject Project(Dictionary<string, string> files) =>
        new(CodeLanguage.Python, files, files.Keys.OrderBy(k => k, StringComparer.Ordinal).First());

    [Fact]
    public void AZeroWidthPatternStillFindsLinesForTheLookup()
    {
        // A line counts when the pattern matches it at all, a match of no length too.
        var p = Project(new() { ["a.py"] = "a\n\nb\n" });
        var search = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("^$", null), p, 200);
        Assert.True(search.Results == 1);
        Assert.Equal("1 match for `^$`:\na.py:2: ", search.Result);
        Assert.Equal(3, CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("$", null), p, 200).Results);
    }

    [Fact]
    public void ASearchGivesAtMost50MatchesWithTheirLines()
    {
        var lines = string.Join("\n", Enumerable.Range(1, 120).Select(n => $"x = {n}")) + "\n";
        var @long = "    y = '" + new string('a', 300) + "'\n";
        var p = Project(new() { ["a.py"] = lines, ["b.py"] = @long });
        var search = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("x =", null), p, 200);
        Assert.True(search.Results == 120 && search.Problem is null);
        Assert.StartsWith("120 matches for `x =`; the first 50:", search.Result);
        Assert.True(search.Result.Contains("\na.py:50: x = 50") && !search.Result.Contains("a.py:51:"));
        Assert.Equal("Searched for `x =` · 120 results", search.Summary);
        var one = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("y =", null), p, 200);
        var shown = one.Result.Split('\n')[1];
        Assert.True(shown.StartsWith("b.py:1: y = 'aaa") && shown.EndsWith('…') && shown.Length == "b.py:1: ".Length + 201, "trimmed and cut at 200");
        Assert.Equal("Searched for `y =` · 1 result", one.Summary);
        var none = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("zzz", null), p, 200, "LOOKUP search zzz");
        Assert.True(none.Results == 0 && none.Result == "No matches for `zzz`." && none.Problem is null);
    }

    [Fact]
    public void AGlobNarrowsTheFiles()
    {
        var p = Project(new() { ["src/a.py"] = "hit\n", ["src/deep/b.py"] = "hit\n", ["src/c.java"] = "hit\n", ["README.txt"] = "hit\n" });
        int Count(string glob) => CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("hit", glob), p, 200).Results;
        Assert.Equal(2, Count("*.py"));
        Assert.Equal(1, Count("src/*.py"));
        Assert.Equal(2, Count("src/**/*.py"));
        Assert.Equal(3, Count("src/"));
        Assert.Equal(2, Count("{*.java,*.txt}"));
        Assert.Equal(1, Count("src/[!a]*"));
        Assert.Equal(0, Count("*.go"));
        Assert.True(new GlobMatcher("**/b.py").Matches("src/deep/b.py") && new GlobMatcher("**/b.py").Matches("b.py"));
        var search = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("hit", "*.py"), p, 200);
        Assert.StartsWith("2 matches for `hit` in files matching `*.py`:", search.Result);
        Assert.Equal("Searched for `hit` in `*.py` · 2 results", search.Summary);
    }

    [Fact]
    public void AReadGivesNumberedLinesAndSaysWhenItCuts()
    {
        var text = string.Join("\n", Enumerable.Range(1, 300).Select(n => $"line {n}"));
        var p = Project(new() { ["src/deep/b.py"] = text, ["a/x.py"] = "", ["b/x.py"] = "one\n" });
        var some = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("src/deep/b.py", 215, 260), p, 200);
        Assert.StartsWith("src/deep/b.py, lines 215-260 of 300:\n215: line 215\n", some.Result);
        Assert.True(some.Results == 46 && some.Summary == "Read b.py, lines 215–260");
        var all = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("./src/deep/b.py", null, null), p, 200);
        Assert.True(all.Results == 200 && all.Result.EndsWith("200: line 200\n(Cut at 200 lines. Read from line 201 for more.)"));
        var end = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("deep/b.py", 290, 900), p, 200);
        Assert.True(end.Results == 11 && end.To == 300, "a path's ending names the one file it ends");
        var one = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("b/x.py", null, null), p, 200);
        Assert.Equal("Read x.py, line 1", one.Summary);
        var empty = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("a/x.py", null, null), p, 200);
        Assert.True(empty.Results == 0 && empty.Result == "a/x.py is empty.");
    }

    [Fact]
    public void ABadPatternOrPathIsAShortErrorNotACrash()
    {
        var p = Project(new() { ["a/x.py"] = "one\n", ["b/x.py"] = "two\n" });
        var bad = CodebaseLookup.Run(new CodebaseLookup.RequestType.Search("(", null), p, 200, "LOOKUP search (");
        Assert.True(bad.Results == 0 && bad.Problem == "not a valid pattern" && bad.Result.StartsWith("Error:"));
        Assert.Equal("Searched for `(` · not a valid pattern", bad.Summary);
        var missing = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("nope.py", null, null), p, 200);
        Assert.True(missing.Problem == "no such file" && missing.Result.Contains("Paths are as the file list gives them."));
        Assert.Equal("Tried to read nope.py · no such file", missing.Summary);
        var twice = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("x.py", null, null), p, 200);
        Assert.True(twice.Problem == "no such file" && twice.Result.Contains("Did you mean a/x.py, b/x.py?"));
        var past = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("a/x.py", 5, 9), p, 200);
        Assert.True(past.Problem == "past the end of the file" && past.Result.Contains("has 1 lines"));
        var unknown = CodebaseLookup.Run(new CodebaseLookup.RequestType.Unknown(), p, 200, "LOOKUP fetch x");
        Assert.True(unknown.Problem is not null && unknown.Summary == "Tried a lookup it can't make" && unknown.Action(1) is null);
    }
}

public class CodebaseLookupLoopTests
{
    internal static CodebaseSession Session(CodebaseFakeModel model, CodebaseFormat format = CodebaseFormat.InheritedProject) =>
        new(CodebasePages.Question(), format, CodeLanguage.Python, new CodebaseFakeRunner(), new ManualClock(), CodebasePages.Assistant(model));

    [Fact]
    public async Task TheAssistantLooksThingsUpThenAnswers()
    {
        var model = new CodebaseFakeModel("LOOKUP search def add", "LOOKUP read tally/counter.py 1-3\nIt will say...", "add at tally/counter.py:5 does nothing.");
        var session = Session(model);
        var turn = await session.Ask("Why does total stay at zero?");
        Assert.True(turn.Reply.Text == "add at tally/counter.py:5 does nothing." && turn.State is CodebaseChatTurn.StateType.Done);
        Assert.Equal(["Searched for `def add` · 1 result", "Read counter.py, lines 1–3"], turn.Lookups.Select(l => l.Summary));
        Assert.Equal("1 match for `def add`:\ntally/counter.py:5: def add(self, word):", turn.Lookups[0].Result);
        Assert.Equal("LOOKUP read tally/counter.py 1-3", turn.Lookups[1].Line);
        Assert.Equal(["prompt", "lookup", "lookup", "reply"], session.Log.Lines.Select(l => l.Action.Kind));
        Assert.Equal(new CodebaseAction.Lookup(1, CodebaseLookup.Tool.Search, "def add", 1), session.Log.Lines[1].Action);
        Assert.Equal(new CodebaseAction.Lookup(1, CodebaseLookup.Tool.Read, "tally/counter.py", 3), session.Log.Lines[2].Action);
        Assert.Equal([2, 3], turn.Lookups.Select(l => l.LogLine));
        // Each call carries the lookups so far: the line as the assistant's, the result as the next message.
        var last = model.Requests[^1].Messages;
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User],
            last.Select(m => m.Role));
        Assert.True(last[1].Text == "LOOKUP search def add" && last[2].Text == turn.Lookups[0].Result && last[4].Text.StartsWith("tally/counter.py, lines 1-3 of 6:"));
        // The next prompt carries the turn with its lookups as history.
        await session.Ask("And total?");
        Assert.Equal(7, model.Requests[^1].Messages.Count);
        // Saved with the chat; a turn saved before lookups still reads.
        var data = JsonSerializer.Serialize(turn, CoreJson.Default.CodebaseChatTurn);
        Assert.Equal(data, JsonSerializer.Serialize(JsonSerializer.Deserialize(data, CoreJson.Default.CodebaseChatTurn)!, CoreJson.Default.CodebaseChatTurn));
        var old = JsonNode.Parse(data)!.AsObject();
        old.Remove("lookups");
        Assert.Empty(JsonSerializer.Deserialize(old.ToJsonString(), CoreJson.Default.CodebaseChatTurn)!.Lookups);
    }

    [Fact]
    public async Task LookupsStopAtEightAndTheModelIsToldToAnswer()
    {
        var model = new CodebaseFakeModel(
            "LOOKUP search a", "LOOKUP search b", "LOOKUP search c", "LOOKUP search d", "LOOKUP search e", "LOOKUP search f",
            "LOOKUP search g", "LOOKUP search h", "LOOKUP search i", "The answer.");
        var session = Session(model);
        var turn = await session.Ask("Look everywhere");
        Assert.True(turn.Lookups.Count == 8 && turn.Reply.Text == "The answer.");
        Assert.Equal(10, model.Requests.Count);
        Assert.EndsWith(CodebaseAssistantPrompt.LookupsSpent(), turn.Lookups[7].Result);
        Assert.DoesNotContain("No lookups are left", turn.Lookups[6].Result);
        var told = model.Requests[^1].Messages;
        Assert.Equal(["LOOKUP search i", CodebaseAssistantPrompt.LookupsSpent()], told.TakeLast(2).Select(m => m.Text));
        Assert.Equal(8, session.Log.Lines.Count(l => l.Action.Kind == "lookup"));

        // One that still asks after being told gets its line shown as the answer, not run.
        var stubborn = new CodebaseFakeModel(
            "LOOKUP search a", "LOOKUP search b", "LOOKUP search c", "LOOKUP search d", "LOOKUP search e", "LOOKUP search f",
            "LOOKUP search g", "LOOKUP search h", "LOOKUP search i", "LOOKUP search j");
        var again = await Session(stubborn).Ask("Look everywhere");
        Assert.True(again.Lookups.Count == 8 && again.Reply.Text == "LOOKUP search j" && stubborn.Requests.Count == 10);
    }

    [Fact]
    public async Task ALookupReadsTheFilesAsTheyAreNow()
    {
        var model = new CodebaseFakeModel("LOOKUP search edited", "Seen.", "LOOKUP search edited", "Gone.");
        var session = Session(model);
        session.Edit("tally/counter.py", "class Counter:\n    edited now\n");
        var first = await session.Ask("What changed?");
        Assert.Contains("tally/counter.py:2: edited now", first.Lookups[0].Result);
        session.Edit("tally/counter.py", "class Counter:\n    pass\n");
        var second = await session.Ask("And now?");
        Assert.Equal(0, second.Lookups[0].Results);
        Assert.Equal(1, first.Lookups[0].Results);
    }

    [Fact]
    public async Task ALineThatIsNoLookupItCanMakeIsNeitherCountedNorLogged()
    {
        var model = new CodebaseFakeModel("LOOKUP fetch everything", "Fine.");
        var session = Session(model);
        var turn = await session.Ask("Help");
        Assert.True(turn.Lookups.Select(l => l.Summary).SequenceEqual(["Tried a lookup it can't make"]) && turn.Reply.Text == "Fine.");
        Assert.StartsWith("Error: `LOOKUP fetch everything` is not a lookup, so it didn't count.", model.Requests[^1].Messages[^1].Text);
        Assert.Equal(["prompt", "reply"], session.Log.Lines.Select(l => l.Action.Kind));
        Assert.False(turn.Lookups[0].Counts);

        // Eight real lookups still follow it; a reply of such lines is still one of the eight rounds, so they can't go on forever.
        string[] rounds = ["LOOKUP search s1\nLOOKUP search s2\nLOOKUP search s3", "LOOKUP search s4\nLOOKUP search s5\nLOOKUP search s6",
                           "LOOKUP search s7\nLOOKUP search s8"];
        var after = await Session(new CodebaseFakeModel(["LOOKUP fetch x", .. rounds, "Done."])).Ask("Look");
        Assert.True(after.Lookups.Count(l => l.Counts) == 8 && after.Reply.Text == "Done.");
        var stuck = new CodebaseFakeModel([.. Enumerable.Repeat("LOOKUP fetch x", 9), "Done."]);
        var looping = await Session(stuck).Ask("Look");
        Assert.True(looping.Lookups.Count == 8 && looping.Reply.Text == "Done." && stuck.Requests.Count == 10);
    }

    [Fact]
    public async Task SeveralLookupsInOneReplyRunTogether()
    {
        var model = new CodebaseFakeModel("LOOKUP search def add\nLOOKUP read tally/counter.py 1-3", "add at tally/counter.py:5 does nothing.");
        var session = Session(model);
        var turn = await session.Ask("Why does total stay at zero?");
        Assert.True(model.Requests.Count == 2 && turn.Reply.Text == "add at tally/counter.py:5 does nothing.");
        Assert.Equal(["Searched for `def add` · 1 result", "Read counter.py, lines 1–3"], turn.Lookups.Select(l => l.Summary));
        Assert.Equal([1, 1], turn.Lookups.Select(l => l.Round));
        Assert.Equal(["prompt", "lookup", "lookup", "reply"], session.Log.Lines.Select(l => l.Action.Kind));
        // The round goes back as one pair: the lines as the assistant wrote them, the results together in the same order.
        var sent = model.Requests[^1].Messages;
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User], sent.Select(m => m.Role));
        Assert.Equal("LOOKUP search def add\nLOOKUP read tally/counter.py 1-3", sent[1].Text);
        Assert.Equal(turn.Lookups[0].Result + "\n\n" + turn.Lookups[1].Result, sent[2].Text);
        Assert.True(sent[2].CacheBreakpoint && !sent[0].CacheBreakpoint, "the conversation's end is cached for the next call");
        // A turn saved before rounds (no round on its lookups) goes back a pair per lookup, as it went then.
        var old = turn.Lookups.Select(l => l with { Round = null }).ToList();
        Assert.Equal(4, CodebaseAssistantPrompt.Messages(old).Count());
    }

    [Fact]
    public async Task ARoundRunsAtMostThreeAndNoMoreThanTheLookupsLeft()
    {
        var model = new CodebaseFakeModel(
            "LOOKUP search a\nLOOKUP search b\nLOOKUP search c\nLOOKUP search d", "LOOKUP search e\nLOOKUP search f\nLOOKUP search g",
            "LOOKUP search h\nLOOKUP search i\nLOOKUP search j", "The answer.");
        var turn = await Session(model).Ask("Look everywhere");
        Assert.Equal(new[] { "a", "b", "c", "e", "f", "g", "h", "i" }.Select(x => $"LOOKUP search {x}"), turn.Lookups.Select(l => l.Line));
        Assert.Equal([1, 1, 1, 2, 2, 2, 3, 3], turn.Lookups.Select(l => l.Round));
        Assert.EndsWith("(Only the first 3 lookups of a reply are run. Ask again for the rest if you still need them.)", turn.Lookups[2].Result);
        Assert.EndsWith(CodebaseAssistantPrompt.LookupsSpent(), turn.Lookups[7].Result);
        Assert.DoesNotContain("No lookups are left", turn.Lookups[5].Result);
        Assert.True(model.Requests.Count == 4 && turn.Reply.Text == "The answer.");
    }

    [Fact]
    public async Task AFencedLookupLineInAnAnswerIsNotRun()
    {
        var answer = "Write it like this:\n```\nLOOKUP read tally/counter.py\n```";
        var model = new CodebaseFakeModel(answer);
        var session = Session(model);
        var turn = await session.Ask("How do I ask you to read a file?");
        Assert.True(turn.Lookups.Count == 0 && model.Requests.Count == 1 && turn.Raw == answer);
        Assert.Equal(["prompt", "reply"], session.Log.Lines.Select(l => l.Action.Kind));
    }

    [Fact]
    public async Task APrefaceThenLookupsRunsTheLookups()
    {
        var model = new CodebaseFakeModel("Let me check both.\nLOOKUP search def add\n\nLOOKUP read tally/counter.py 1-3", "Done.");
        var turn = await Session(model).Ask("Why?");
        Assert.True(turn.Lookups.Select(l => l.Line).SequenceEqual(["LOOKUP search def add", "LOOKUP read tally/counter.py 1-3"]) && turn.Reply.Text == "Done.");
        Assert.True(turn.Lookups.Select(l => l.Round).SequenceEqual([1, 1]) && model.Requests.Count == 2);
    }

    [Fact]
    public async Task AReplyIsReadNoFurtherOnceItsLookupsAreAsked()
    {
        var model = new CodebaseFakeModel("LOOKUP search def add\nThe answer is that add does nothing at all, which a long reply would go on to say.", "Done.");
        var turn = await Session(model).Ask("Why?");
        Assert.True(turn.Lookups.Select(l => l.Line).SequenceEqual(["LOOKUP search def add"]) && turn.Reply.Text == "Done." && turn.Cut is null);
        var first = model.Read[0];
        Assert.True(first.Read < first.Of / 2, "the stream was left once a line that is no lookup began");
        Assert.Equal(model.Read[1].Of, model.Read[1].Read);
    }

    [Fact]
    public async Task ContinueKeepsTheLookupsBeforeTheCutReply()
    {
        var model = new CodebaseFakeModel("LOOKUP read solution.py", "Half", " and the rest.")
            .Ending(ChatCompletion.StopReasonType.EndTurn, ChatCompletion.StopReasonType.MaxTokens, ChatCompletion.StopReasonType.EndTurn);
        var session = Session(model);
        var first = await session.Ask("Explain");
        Assert.True(first.Cut == CodebaseChatTurn.CutType.Limit && first.Lookups.Count == 1 && first.Reply.Text == "Half");
        var turn = await session.ContinueReply();
        Assert.True(turn.Raw == "Half and the rest." && turn.Lookups.SequenceEqual(first.Lookups));
        var sent = model.Requests[^1].Messages;
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User],
            sent.Select(m => m.Role));
        Assert.True(sent[1].Text == "LOOKUP read solution.py" && sent[3].Text == "Half" && sent[4].Text.Contains("stopped before it was finished"));
    }

    [Fact]
    public async Task TheAssessmentsSnippetRuleStillHoldsAfterALookup()
    {
        var @long = string.Join("\n", Enumerable.Range(1, 10).Select(i => $"    step_{i}()"));
        var model = new CodebaseFakeModel("LOOKUP read solution.py", $"Try:\n```python\n{@long}\n```");
        var session = Session(model, CodebaseFormat.Assessment);
        var turn = await session.Ask("Write it all");
        var limit = CodebaseFormat.Assessment.Assistant?.CodeBlockLines ?? 0;
        Assert.True(turn.Reply.CutBlocks.SequenceEqual([0]) && !turn.Reply.Text.Contains($"step_{limit + 1}()"));
        Assert.Contains("LOOKUP read <path>", string.Concat(model.Requests[0].System.Select(b => b.Text)));
    }
}
