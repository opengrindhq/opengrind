using System.Text.Json;
using System.Text.Json.Nodes;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

// What the person attaches to a prompt: the open file, @ files, Ctrl+K's lines and a failing test. Every model is a fake
// (CodebaseSessionTests.cs): nothing here reaches a real model or an API key.

public class CodebaseContextSendTests
{
    internal static BuildProject Project(Dictionary<string, string> files) => CodebaseLookupRunTests.Project(files);

    [Fact]
    public void AFileThatFitsGoesWholeWithNumberedLines()
    {
        var p = Project(new() { ["a/x.py"] = "one\ntwo\nthree\n" });
        var sent = CodebaseContext.Attach(new CodebaseAttachment.File("a/x.py", 2), p, 200)!;
        Assert.True(sent.Kind == CodebaseAttached.KindType.File && sent.Target == "a/x.py" && sent.From == 1 && sent.To == 3 && sent.Of == 3 && !sent.Repeated);
        Assert.Equal("a/x.py, lines 1-3 of 3, as it was when attached with message 1:\n1: one\n2: two\n3: three", sent.Text);
        Assert.True(sent.Summary == "Attached x.py, lines 1–3" && sent.LineCount == 3);
        Assert.Null(CodebaseContext.Attach(new CodebaseAttachment.File("gone.py", null), p, 200));
        Assert.Equal("e.py is empty.", CodebaseContext.Attach(new CodebaseAttachment.File("e.py", null), Project(new() { ["e.py"] = "" }), 200)?.Text);
    }

    [Fact]
    public void ALongFileSendsTheLinesAroundTheCursor()
    {
        Assert.Equal((150, 349), CodebaseContext.Window(500, 250, 200));
        Assert.Equal((1, 200), CodebaseContext.Window(500, null, 200));
        Assert.Equal((301, 500), CodebaseContext.Window(500, 490, 200));
        Assert.Equal((1, 50), CodebaseContext.Window(50, 40, 200));
        Assert.Null(CodebaseContext.Window(0, 1, 200));
        var text = string.Join("\n", Enumerable.Range(1, 300).Select(i => $"x{i}"));
        var sent = CodebaseContext.Attach(new CodebaseAttachment.File("big.py", 150), Project(new() { ["big.py"] = text }), 200)!;
        Assert.True(sent.From == 50 && sent.To == 249);
        Assert.StartsWith("big.py, lines 50-249 of 300 (the lines around their cursor), as it was when attached with message 1:\n50: x50", sent.Text);
    }

    [Fact]
    public void PickedLinesSendThoseLinesCutToTheLimit()
    {
        var text = string.Join("\n", Enumerable.Range(1, 300).Select(i => $"x{i}"));
        var p = Project(new() { ["big.py"] = text });
        var sent = CodebaseContext.Attach(new CodebaseAttachment.Lines(new CodebaseLines("big.py", 12, 14)), p, 200)!;
        Assert.Equal(CodebaseAttached.KindType.Lines, sent.Kind);
        Assert.Equal("big.py, lines 12-14 of 300 (the lines they picked), as it was when attached with message 1:\n12: x12\n13: x13\n14: x14", sent.Text);
        var @long = CodebaseContext.Attach(new CodebaseAttachment.Lines(new CodebaseLines("big.py", 1, 290)), p, 200)!;
        Assert.True(@long.From == 1 && @long.To == 200);
        // Ctrl+K's snapshot goes under the numbers the lines had then, whatever was typed above them since.
        var snap = CodebaseContext.Attach(new CodebaseAttachment.Lines(new CodebaseLines("big.py", 12, 13), ["old 12", "old 13"]), p, 200, turn: 4)!;
        Assert.Equal("big.py, lines 12-13 of 300 (the lines they picked, as they were when picked), as it was when attached with message 4:\n12: old 12\n13: old 13", snap.Text);
    }

    [Fact]
    public void AFailureSendsItsNameMessageAndPlace()
    {
        var note = CodebaseFailureNote.Of(new CodebaseAppRun.Line(CodebaseAppRun.Line.KindType.Failed, "createsABooking", "expected 201 but was 500", "src/test/BookingTest.java:42"));
        Assert.Equal(new CodebaseFailureNote("createsABooking", "expected 201 but was 500", "src/test/BookingTest.java", 42), note);
        Assert.True(note.Place == "src/test/BookingTest.java:42" && note.Question == "Why does createsABooking fail?");
        var sent = CodebaseContext.Attach(new CodebaseAttachment.Failure(note), Project(new() { ["a.py"] = "" }), 200)!;
        Assert.True(sent.Kind == CodebaseAttached.KindType.Failure && sent.Target == "createsABooking" && sent.LineCount == 0);
        Assert.Equal("A failing test from their last run, as the room showed it.\nTest: createsABooking\nPlace: src/test/BookingTest.java:42\nMessage:\nexpected 201 but was 500", sent.Text);
        Assert.Equal("Attached the failing test createsABooking", sent.Summary);
        var @long = new CodebaseFailureNote("t", string.Join("\n", Enumerable.Range(1, 100)));
        var cut = CodebaseContext.Attach(new CodebaseAttachment.Failure(@long), Project(new() { ["a.py"] = "" }), 200)!;
        Assert.EndsWith("\n40", cut.Text);
    }

    [Fact]
    public void TheSameTextTheChatHoldsGoesAsANote()
    {
        var p = Project(new() { ["a.py"] = "one\n" });
        var first = CodebaseContext.Attach(new CodebaseAttachment.File("a.py", null), p, 200)!;
        var again = CodebaseContext.Attach(new CodebaseAttachment.File("a.py", null), p, 200, 2, [first])!;
        Assert.True(again.Repeated && again.Text == "a.py, lines 1-1, unchanged since it was attached with message 1.");
        Assert.Equal("Attached a.py, line 1 (already in the chat)", again.Summary);
        var changed = CodebaseContext.Attach(new CodebaseAttachment.File("a.py", null), Project(new() { ["a.py"] = "two\n" }), 200, 2, [first])!;
        Assert.True(!changed.Repeated && changed.Text.EndsWith("1: two"), "a changed file goes again");
        // A, then B, then A again: only the newest block counts, so A goes whole again.
        var back = CodebaseContext.Attach(new CodebaseAttachment.File("a.py", null), p, 200, 3, [first, changed])!;
        Assert.True(!back.Repeated && back.Text.EndsWith("1: one"));
    }

    [Fact]
    public void BlocksOlderThanTheLastTurnsAreLeftOut()
    {
        static CodebaseAttached File(int turn, string line, bool repeated = false) =>
            new(CodebaseAttached.KindType.File, "a.py", 1, 1, 1, repeated ? "a.py, lines 1-1, unchanged" : $"a.py {turn}\n1: {line}", repeated, turn);
        List<(string, List<CodebaseAttached>)> turns =
            [("one", [File(1, "x")]), ("two", [File(2, "y")]), ("three", [File(3, "y", repeated: true)]), ("four", []), ("five", [File(5, "z")])];
        var sent = CodebaseContext.Messages(turns);
        Assert.Equal("<attached>\n(a.py, lines 1-1, attached with message 1: left out here. Look it up if you need it.)\n</attached>\n\none", sent[0]);
        Assert.Contains("attached with message 2: left out here", sent[1]);
        Assert.Equal("<attached>\na.py 2\n1: y\n</attached>\n\nthree", sent[2]);
        Assert.True(sent[3] == "four" && sent[4] == "<attached>\na.py 5\n1: z\n</attached>\n\nfive");
        Assert.Contains("unchanged", CodebaseContext.Messages(turns.Take(3).ToList())[2]);
    }

    [Fact]
    public void TheMessagePutsEachAttachmentBeforeThePrompt()
    {
        var a = new CodebaseAttached(CodebaseAttached.KindType.File, "a.py", 1, 1, 1, "a.py, lines 1-1 of 1, as it is now:\n1: x");
        Assert.Equal("Why?", CodebaseContext.Message("Why?", []));
        Assert.Equal("<attached>\na.py, lines 1-1 of 1, as it is now:\n1: x\n</attached>\n\nWhy?", CodebaseContext.Message("Why?", [a]));
        Assert.Equal("they attached the file a.py: 40 lines", CodebaseAttached.Compact(CodebaseAttached.KindType.File, "a.py", 40));
        Assert.Equal("they attached the failing test `t`", CodebaseAttached.Compact(CodebaseAttached.KindType.Failure, "t", 0));
    }
}

public class CodebasePromptContextTests
{
    internal static readonly BuildProject Project = new(CodeLanguage.Python,
        new() { ["a.py"] = "a\n", ["b.py"] = "b\n", ["c.py"] = "c\n", ["d.py"] = "d\n", ["e.py"] = "e\n" }, "a.py");

    [Fact]
    public void TheOpenFileFollowsTheActiveTabUntilTakenOff()
    {
        var context = new CodebasePromptContext();
        Assert.Equal("a.py", context.OpenFile("a.py", Project));
        Assert.Equal("b.py", context.OpenFile("b.py", Project));
        Assert.True(context.OpenFile("nope.py", Project) is null && context.OpenFile(null, Project) is null);
        context.FollowsOpenFile = false;
        Assert.True(context.OpenFile("a.py", Project) is null && context.OffersOpenFile("a.py", Project));
        context.FollowsOpenFile = true;
        context.Sent();
        Assert.Equal("a.py", context.OpenFile("a.py", Project));
    }

    [Fact]
    public void PickedLinesWinOverTheOpenFile()
    {
        var context = new CodebasePromptContext { Lines = new CodebaseLines("a.py", 1, 1) };
        Assert.Null(context.OpenFile("a.py", Project));
        Assert.Equal([new CodebaseAttachment.Lines(new CodebaseLines("a.py", 1, 1))], context.Attachments("a.py", 1, Project));
        context.Pick(new CodebaseLines("b.py", 1, 1), Project);
        Assert.Equal(["b"], context.Picked!);
        Assert.Equal([new CodebaseAttachment.Lines(new CodebaseLines("b.py", 1, 1), ["b"])], context.Attachments(null, null, Project));
        context.Sent();
        Assert.Null(context.Lines);
    }

    [Fact]
    public void AtFilesAreThreeAtMostAndGoAfterTheOpenFile()
    {
        var context = new CodebasePromptContext();
        Assert.True(context.Add("b.py") && !context.Add("b.py") && context.Add("c.py") && context.Add("d.py"));
        Assert.True(!context.Add("e.py") && !context.CanAddFile, "three at most");
        context.Failure = new CodebaseFailureNote("t", "m");
        Assert.Equal([
            new CodebaseAttachment.File("a.py", 4), new CodebaseAttachment.File("b.py", null), new CodebaseAttachment.File("c.py", null),
            new CodebaseAttachment.File("d.py", null), new CodebaseAttachment.Failure(new CodebaseFailureNote("t", "m")),
        ], context.Attachments("a.py", 4, Project));
        Assert.Null(context.OpenFile("b.py", Project));
        context.Remove("c.py");
        Assert.Equal(["b.py", "d.py"], context.Files);
        context.Sent();
        Assert.True(context.Files.Count == 0 && context.Failure is null);
    }

    [Fact]
    public void ChipsFollowARenameAndGoWithADelete()
    {
        var context = new CodebasePromptContext();
        context.Add("b.py"); context.Add("c.py");
        context.Pick(new CodebaseLines("b.py", 1, 1), Project);
        context.Moved("b.py", "pkg/b.py");
        Assert.True(context.Files.SequenceEqual(["pkg/b.py", "c.py"]) && context.Lines?.Path == "pkg/b.py" && context.Picked!.SequenceEqual(["b"]));
        context.Deleted("pkg/b.py");
        Assert.True(context.Files.SequenceEqual(["c.py"]) && context.Lines is null && context.Picked is null);
    }

    [Fact]
    public void AnAskKeepsAHalfTypedPrompt()
    {
        var note = new CodebaseFailureNote("t", "m");
        Assert.Equal("Why does t fail?", CodebasePromptContext.AskPrompt("  ", note));
        Assert.Equal("I think the clock", CodebasePromptContext.AskPrompt("I think the clock", note));
    }

    [Fact]
    public void AnAtAtTheEndOpensThePicker()
    {
        Assert.Equal("", CodebasePromptContext.Mention("@"));
        Assert.Equal("app", CodebasePromptContext.Mention("look at @app"));
        Assert.Null(CodebasePromptContext.Mention("mail a@b"));
        Assert.Null(CodebasePromptContext.Mention("@app and"));
        Assert.Null(CodebasePromptContext.Mention("no at"));
        Assert.Equal("look at ", CodebasePromptContext.DroppingMention("look at @app"));
        Assert.Equal("plain", CodebasePromptContext.DroppingMention("plain"));
        var context = new CodebasePromptContext();
        context.Add("b.py");
        Assert.Equal(["a.py", "c.py"], context.Picks("", ["a.py", "b.py", "c.py"]));
        Assert.Equal(["c.py"], context.Picks("c", ["a.py", "b.py", "c.py"]));
    }
}

public class CodebaseContextSessionTests
{
    [Fact]
    public async Task AnAttachedFileGoesWithThePromptAndIsLogged()
    {
        var model = new CodebaseFakeModel("It adds nothing: tally/counter.py:5-6.", "Still the same.");
        var session = CodebaseLookupLoopTests.Session(model);
        var turn = await session.Ask("What does add do?", [new CodebaseAttachment.File("tally/counter.py", null)]);
        Assert.True(turn.Prompt == "What does add do?");
        Assert.Equal(["Attached counter.py, lines 1–6"], turn.Attached.Select(a => a.Summary));
        Assert.Equal(["prompt", "attach", "reply"], session.Log.Lines.Select(l => l.Action.Kind));
        Assert.Equal(new CodebaseAction.Attach(1, CodebaseAttached.KindType.File, "tally/counter.py", 6), session.Log.Lines[1].Action);
        Assert.Equal(2, turn.Attached[0].LogLine);
        var sent = model.Requests[^1].Messages[^1].Text;
        Assert.StartsWith("<attached>\ntally/counter.py, lines 1-6 of 6, as it was when attached with message 1:\n1: class Counter:", sent);
        Assert.EndsWith("</attached>\n\nWhat does add do?", sent);
        // The next prompt carries the first with what was attached, and the same file unchanged goes as a note.
        var second = await session.Ask("And now?", [new CodebaseAttachment.File("tally/counter.py", null)]);
        Assert.True(second.Attached[0].Repeated);
        var messages = model.Requests[^1].Messages;
        Assert.True(messages[0].Text.Contains("1: class Counter:") && messages[2].Text.StartsWith("<attached>\ntally/counter.py, lines 1-6, unchanged since it was attached with message 1."));
        // Saved with the chat; a turn saved before attachments still reads.
        var data = JsonSerializer.Serialize(turn, CoreJson.Default.CodebaseChatTurn);
        Assert.Equal(data, JsonSerializer.Serialize(JsonSerializer.Deserialize(data, CoreJson.Default.CodebaseChatTurn)!, CoreJson.Default.CodebaseChatTurn));
        var old = JsonNode.Parse(data)!.AsObject();
        old.Remove("attached");
        Assert.Empty(JsonSerializer.Deserialize(old.ToJsonString(), CoreJson.Default.CodebaseChatTurn)!.Attached);
    }

    [Fact]
    public async Task AFailureIsAttachedAndTheRightsStayInAnAssessment()
    {
        var @long = string.Join("\n", Enumerable.Range(1, 10).Select(i => $"    step_{i}()"));
        var model = new CodebaseFakeModel($"Try:\n```python\n{@long}\n```");
        var session = CodebaseLookupLoopTests.Session(model, CodebaseFormat.Assessment);
        var note = new CodebaseFailureNote("ex-fix", "expected 1, got 0");
        var turn = await session.Ask(note.Question, [new CodebaseAttachment.Failure(note), new CodebaseAttachment.File("tally/counter.py", null)]);
        Assert.Equal([CodebaseAttached.KindType.Failure, CodebaseAttached.KindType.File], turn.Attached.Select(a => a.Kind));
        Assert.Equal(["prompt", "attach", "attach", "reply"], session.Log.Lines.Select(l => l.Action.Kind));
        Assert.Equal(new CodebaseAction.Attach(1, CodebaseAttached.KindType.Failure, "ex-fix", 0), session.Log.Lines[1].Action);
        Assert.True(turn.Reply.CutBlocks.SequenceEqual([0]), "the snippet rule holds with context attached");
        var line = JsonDocument.Parse(session.Log.JsonLines().Split('\n')[1]).RootElement;
        Assert.True(line.GetProperty("kind").GetString() == "attach" && line.GetProperty("what").GetString() == "failure" && line.GetProperty("target").GetString() == "ex-fix");
        Assert.Equal(session.Log.Lines, CodebaseWorkLog.Parse(session.Log.JsonLines()).Lines);
    }

    [Fact]
    public async Task TwoChipsThatSendTheSameTextSendItOnce()
    {
        var model = new CodebaseFakeModel("Fine.");
        var session = CodebaseLookupLoopTests.Session(model);
        var turn = await session.Ask("Look", [new CodebaseAttachment.File("solution.py", null), new CodebaseAttachment.File("solution.py", 1), new CodebaseAttachment.File("gone.py", null)]);
        Assert.True(turn.Attached.Count == 1 && session.Log.Lines.Count(l => l.Action.Kind == "attach") == 1);
    }
}
