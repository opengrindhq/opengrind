using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// What the first review of the Codebase core found, each kept fixed.
public class CodebaseReviewTests
{
    internal static CodebaseQuestion NoHiddenTests() => CodebasePage.Question(CodebasePages.PageWithoutHiddenTests());

    [Fact]
    public async Task SubmitWaitsForTheHiddenTests()
    {
        var session = new CodebaseSession(NoHiddenTests(), CodebaseFormat.Assessment, CodeLanguage.Python, new CodebaseFakeRunner(), new ManualClock(),
                                          CodebasePages.Assistant(new CodebaseFakeModel()));
        await Assert.ThrowsAsync<CodebaseSessionError.HiddenTestsMissing>(() => session.Submit());
    }

    [Fact]
    public async Task AConversationOfSeveralTurnsStillHoldsNothingHeldBack()
    {
        var @long = string.Join("\n", Enumerable.Range(1, 9).Select(i => $"    step_{i}()"));
        var model = new CodebaseFakeModel($"First:\n```python\n{@long}\n```", "Second.", "Third.");
        var runner = new CodebaseFakeRunner();
        var session = new CodebaseSession(CodebasePages.Question(), CodebaseFormat.Assessment, CodeLanguage.Python, runner, new ManualClock(),
                                          CodebasePages.Assistant(model));
        await session.Ask("Write add for me");
        await session.Run();
        session.Edit("tally/counter.py", "class Counter:\n    changed\n");
        await session.Ask("And now?");
        await session.Ask("Anything else?");
        Assert.Equal(3, model.Requests.Count);
        foreach (var request in model.Requests)
        {
            var sent = string.Join("\n", request.System.Select(b => b.Text).Concat(request.Messages.Select(m => m.Text)));
            foreach (var held in new[] { "skips every word", "T1", "reference-only", "hid-fix", "big-scale", "ex-fix", "every word given" })
            {
                Assert.False(sent.Contains(held), $"{held} reached the assistant");
            }
            Assert.False(sent.Contains("Cut to 6 lines"), "the cut note is the person's, never the model's");
        }
        // The model reads its own reply back as it wrote it; the person saw it cut.
        var last = string.Concat(model.Requests[^1].Messages.Select(m => m.Text));
        Assert.Contains("step_9()", last);
        Assert.DoesNotContain("step_9()", session.Chat[0].Reply.Text);
        Assert.Contains("changed", string.Concat(model.Requests[^1].System.Select(b => b.Text)));
    }

    [Fact]
    public void TildeFencesAndWindowsLineBreaksAreCutToo()
    {
        var body = Enumerable.Range(1, 9).Select(i => $"x{i}").ToList();
        var tilde = new CodebaseReply("~~~\n" + string.Join("\n", body) + "\n~~~\nafter", 6);
        Assert.True(tilde.CodeBlocks.SequenceEqual([string.Join("\n", body.Take(6))]) && !tilde.Text.Contains("x7") && tilde.Text.Contains("after"));
        var crlf = new CodebaseReply("```\r\n" + string.Join("\r\n", body) + "\r\n```", 6);
        Assert.True(crlf.CutBlocks.SequenceEqual([0]) && !crlf.Text.Contains("x7"));
        // A ``` line inside a ~~~ block doesn't close it.
        var mixed = new CodebaseReply("~~~\na\n```\nb\n~~~", null);
        Assert.Equal(["a\n```\nb"], mixed.CodeBlocks);
    }

    [Fact]
    public void AWindowsFileIsReadAtItsLinesToo()
    {
        var text = string.Join("\r\n", Enumerable.Range(1, 250).Select(i => $"line {i}")) + "\r\n";
        var project = new BuildProject(CodeLanguage.Python, new Dictionary<string, string> { ["a.py"] = text }, "a.py");
        var read = CodebaseLookup.Run(new CodebaseLookup.RequestType.Read("a.py", null, null), project, 200, "LOOKUP read a.py");
        Assert.True(read.Result.Contains("200: line 200\n") && !read.Result.Contains("201: line 201") && read.Result.Contains("of 250"));
        Assert.DoesNotContain("\r", read.Result);
    }

    [Fact]
    public void ClosingBracketsAloneAreNobodysPaste()
    {
        var block = "    }\n}\n";
        Assert.False(CodebasePasteMatch.Matches("}\n}", block));
        Assert.False(CodebasePasteMatch.Matches("  }\n}", "if x {\n  y()\n  }\n}"));
        Assert.True(CodebasePasteMatch.Matches("  y()\n  }", "if x {\n  y()\n  }\n}"));
        Assert.True(CodebasePasteMatch.Matches("a\r\nb", "a\nb"));
    }
}
