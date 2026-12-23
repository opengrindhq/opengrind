using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// `opengrind dev call`: one paid call through the app's own client, under a hard cap kept in a ledger.
public class DevCallTests
{
    private const string UnixPermissions = "the test takes a folder's or a file's rights away with Unix permissions, which root ignores";

    private static string ScratchLedger() =>
        Path.Combine(Path.GetTempPath(), $"devcall-{Guid.NewGuid().ToString().ToUpperInvariant()}", "ledger.jsonl");

    private static DevCall.Job Job(string id, int maxTokens = 200, JSONValue? schema = null) =>
        new("claude-haiku-5-5", string.Concat(Enumerable.Repeat("a rule. ", 400)), maxTokens, id: id, user: "a turn",
            effort: Effort.Low, thinking: "off", schema: schema);

    private static void SetMode(string path, UnixFileMode mode)
    {
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, mode);
    }

    private const UnixFileMode Mode755 = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
        | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute;
    private const UnixFileMode Mode555 = UnixFileMode.UserRead | UnixFileMode.UserExecute
        | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute;
    private const UnixFileMode Mode444 = UnixFileMode.UserRead | UnixFileMode.GroupRead | UnixFileMode.OtherRead;

    [Fact]
    public void TheJobBecomesTheRequestTheAppSends()
    {
        var request = DevCall.Request(Job("a", schema: new Dictionary<string, JSONValue> { ["type"] = "object" }));
        Assert.True(request.System.Count == 1 && request.System[0].Cache, "the system prompt carries the cache breakpoint");
        Assert.Equal([ChatMessage.RoleType.User], request.Messages.Select(m => m.Role));
        Assert.True(request.Thinking == ThinkingMode.Disabled && request.Effort == Effort.Low && request.MaxTokens == 200);
        Assert.Equal((JSONValue)new Dictionary<string, JSONValue> { ["type"] = "object" }, request.JsonSchema);
        var conversation = Job("b");
        conversation.User = null;
        conversation.Messages = [new("user", "q"), new("assistant", "a"), new("user", "why")];
        Assert.Equal([ChatMessage.RoleType.User, ChatMessage.RoleType.Assistant, ChatMessage.RoleType.User],
            DevCall.Request(conversation).Messages.Select(m => m.Role));
        conversation.Messages.RemoveAt(conversation.Messages.Count - 1);
        Assert.ThrowsAny<DevCall.Failure>(() => DevCall.Request(conversation));
    }

    [Fact]
    public void TheWorstCaseBoundsTheInputAndTheWholeOutputLimit()
    {
        var request = DevCall.Request(Job("a", maxTokens: 1000));
        var worst = DevCall.WorstCaseOf(request);
        var characters = System.Text.Encoding.UTF8.GetByteCount(request.System[0].Text) + System.Text.Encoding.UTF8.GetByteCount(request.Messages[0].Text);
        Assert.Equal((int)Math.Ceiling(characters / 2.0) + 500, worst.InputTokens);
        var pricing = Pricing.PricingFor("claude-haiku-5-5");
        Assert.NotNull(pricing);
        var expected = pricing.Cost(new Usage(outputTokens: 1000, cacheWriteTokens: worst.InputTokens));
        Assert.True(Math.Abs(worst.CostUSD - expected) < 1e-12, "every input token is priced as a cache write");
        var unknown = Job("x");
        unknown.Model = "a-model-with-no-price";
        var thrown = Assert.Throws<DevCall.Failure.Unpriced>(() => DevCall.WorstCaseOf(DevCall.Request(unknown)));
        Assert.Equal(new DevCall.Failure.Unpriced("a-model-with-no-price"), thrown);
    }

    [Fact]
    public async Task NoKeyMeansNoCall()
    {
        var ledger = ScratchLedger();
        var model = new ScriptedChatModel("never");
        await Assert.ThrowsAnyAsync<DevCall.Failure>(() => DevCall.Run(Job("a"), ledger, hasKey: false, () => model));
        Assert.Empty(model.Requests);
        Assert.Empty(DevCall.Entries(ledger));
    }

    [Fact]
    public async Task TheCapRefusesACallWhoseWorstCaseWouldPassIt()
    {
        var ledger = ScratchLedger();
        var model = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [new ScriptedChatModel.Response("ok", usage: new Usage(inputTokens: 900, outputTokens: 50))]));
        var first = await DevCall.Run(Job("first"), ledger, hasKey: true, () => model, capUSD: 1);
        var worst = DevCall.WorstCaseOf(DevCall.Request(Job("next")));
        // A cap that holds what is spent plus a little less than the next call's worst case.
        var cap = first.SpentAfterUSD + worst.CostUSD * 0.99;
        var built = false;
        await Assert.ThrowsAnyAsync<DevCall.Failure>(() => DevCall.Run(Job("next"), ledger, hasKey: true, () => { built = true; return model; }, capUSD: cap));
        Assert.False(built, "the client is never built once the cap refuses");
        Assert.Single(model.Requests);
        Assert.Equal(["reserved", "settled"], DevCall.Entries(ledger).Select(e => e.State));
        var above = await Assert.ThrowsAsync<DevCall.Failure.CapAboveCeiling>(() => DevCall.Run(Job("big"), ledger, hasKey: true, () => model, capUSD: 3.5));
        Assert.Equal(new DevCall.Failure.CapAboveCeiling(3.5), above);
    }

    [Fact]
    public async Task TheLedgerAddsUpAndAFailedCallIsChargedItsWorstCase()
    {
        var ledger = ScratchLedger();
        // Usage within the job's worst case (about 2,100 input tokens): a call above it stops every later one.
        List<Usage> usages = [new Usage(inputTokens: 200, outputTokens: 80, cacheWriteTokens: 1500),
                              new Usage(inputTokens: 40, outputTokens: 120, cacheReadTokens: 1500)];
        var model = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [.. usages.Select(u => new ScriptedChatModel.Response("reply", usage: u)),
             ScriptedChatModel.Response.Failure(new ChatModelError.Transport("cut"))]));
        var a = await DevCall.Run(Job("a"), ledger, hasKey: true, () => model);
        var b = await DevCall.Run(Job("b"), ledger, hasKey: true, () => model);
        var priced = usages.Select(u => Pricing.Cost(u, "claude-haiku-5-5")!.Value).ToList();
        Assert.True(Math.Abs(a.CostUSD - priced[0]) < 1e-12 && Math.Abs(b.CostUSD - priced[1]) < 1e-12);
        Assert.True(Math.Abs(b.SpentBeforeUSD - a.SpentAfterUSD) < 1e-12);
        Assert.True(Math.Abs(DevCall.Spent(ledger) - priced.Sum()) < 1e-12);
        await Assert.ThrowsAnyAsync<ChatModelError>(() => DevCall.Run(Job("c"), ledger, hasKey: true, () => model));
        var entries = DevCall.Entries(ledger).Where(e => e.State == "settled").ToList();
        Assert.Equal(["a", "b", "c"], entries.Select(e => e.Job));
        var worst = DevCall.WorstCaseOf(DevCall.Request(Job("c"))).CostUSD;
        Assert.True(Math.Abs(entries[2].CostUSD - worst) < 1e-12 && entries[2].Usage is null);
        Assert.True(Math.Abs(DevCall.Spent(ledger) - (priced.Sum() + worst)) < 1e-12);
    }

    [Fact]
    public async Task ASchemaJobSendsTheSchemaAndReturnsStructuredOutput()
    {
        var ledger = ScratchLedger();
        JSONValue schema = new Dictionary<string, JSONValue>
        {
            ["type"] = "object", ["additionalProperties"] = false, ["required"] = new List<JSONValue> { "id" },
            ["properties"] = new Dictionary<string, JSONValue> { ["id"] = new Dictionary<string, JSONValue> { ["type"] = "string" } },
        };
        var model = new ScriptedChatModel("""{"id":"a-figure"}""");
        var result = await DevCall.Run(Job("s", schema: schema), ledger, hasKey: true, () => model);
        Assert.Equal(schema, model.Requests.FirstOrDefault()?.JsonSchema);
        var reply = JSONValue.Parse(result.Text);
        Assert.Equal((JSONValue)new Dictionary<string, JSONValue> { ["id"] = "a-figure" }, reply);
    }

    [Fact]
    public async Task ACallKilledBeforeItSettlesStaysChargedItsWorstCase()
    {
        var ledger = ScratchLedger();
        var model = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [new ScriptedChatModel.Response("ok", usage: new Usage(inputTokens: 10, outputTokens: 5))]));
        _ = await DevCall.Run(Job("a"), ledger, hasKey: true, () => model);
        var settled = DevCall.Spent(ledger);
        // What a process killed mid-call leaves: a reservation and no settled line.
        var worst = DevCall.WorstCaseOf(DevCall.Request(Job("b"))).CostUSD;
        var orphan = new DevCall.Entry(DateTimeOffset.UtcNow, "b", "orphan", "reserved", "claude-haiku-5-5", null, worst, worst, "worst case, before sending");
        DevCall.Append(orphan, ledger);
        Assert.True(Math.Abs(DevCall.Spent(ledger) - (settled + worst)) < 1e-12);
    }

    [Fact]
    public async Task ACallThatCostMoreThanItsWorstCaseStopsEveryLaterCall()
    {
        var ledger = ScratchLedger();
        // Far more input than the job's text could be at two characters a token.
        var model = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [new ScriptedChatModel.Response("ok", usage: new Usage(inputTokens: 2_000_000, outputTokens: 5))]));
        var first = await DevCall.Run(Job("a"), ledger, hasKey: true, () => model, capUSD: 3);
        Assert.True(first.CostUSD > first.WorstCaseUSD, "the ledger records what it really cost");
        var built = false;
        var broken = await Assert.ThrowsAsync<DevCall.Failure.BoundBroken>(() =>
            DevCall.Run(Job("b"), ledger, hasKey: true, () => { built = true; return model; }, capUSD: 3));
        Assert.Equal(new DevCall.Failure.BoundBroken("a"), broken);
        Assert.False(built);
    }

    [Fact]
    public void OnlyAFileThatDoesNotExistIsAnEmptyLedger()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows() || Environment.IsPrivilegedProcess, UnixPermissions);
        Assert.Empty(DevCall.Entries(ScratchLedger()));
        var dir = Path.Combine(Path.GetTempPath(), $"devcall-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        Directory.CreateDirectory(dir);
        var ledger = Path.Combine(dir, "ledger.jsonl");
        File.WriteAllBytes(ledger, []);
        SetMode(dir, UnixFileMode.None);
        try
        {
            // A ledger that can't be seen is not a ledger that holds nothing.
            Assert.ThrowsAny<DevCall.Failure>(() => DevCall.Entries(ledger));
        }
        finally
        {
            try { SetMode(dir, Mode755); } catch { }
        }
        // A dangling link is there but can't be read.
        var link = Path.Combine(Path.GetTempPath(), $"devcall-{Guid.NewGuid().ToString().ToUpperInvariant()}.jsonl");
        File.CreateSymbolicLink(link, $"/nonexistent/{Guid.NewGuid().ToString().ToUpperInvariant()}");
        Assert.ThrowsAny<DevCall.Failure>(() => DevCall.Entries(link));
    }

    [Fact]
    public void KeysAreCutFromErrorText()
    {
        var text = """401 for https://x/v1?key=AIzaSyA1234567890abcdefgh with sk-ant-api03-abcdefghijkl and "x-api-key": "secret1" """.TrimEnd();
        var @out = DevCall.Redacted(text);
        Assert.True(!@out.Contains("AIzaSyA1234567890abcdefgh") && !@out.Contains("sk-ant-api03-abcdefghijkl") && !@out.Contains("secret1"));
    }

    [Fact]
    public async Task ALedgerThatCantBeWrittenStopsTheCall()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows() || Environment.IsPrivilegedProcess, UnixPermissions);
        var ledger = ScratchLedger();
        Directory.CreateDirectory(Path.GetDirectoryName(ledger)!);
        File.WriteAllBytes(ledger, []);
        SetMode(ledger, Mode444);
        var model = new ScriptedChatModel("never");
        await Assert.ThrowsAnyAsync<DevCall.Failure>(() => DevCall.Run(Job("a"), ledger, hasKey: true, () => model));
        Assert.Empty(model.Requests); // nothing is sent unless its worst case can be written down first
    }

    [Fact]
    public async Task AnUnreadableLedgerStopsTheCall()
    {
        var ledger = ScratchLedger();
        Directory.CreateDirectory(Path.GetDirectoryName(ledger)!);
        File.WriteAllText(ledger, "not an entry\n");
        var model = new ScriptedChatModel("never");
        await Assert.ThrowsAnyAsync<DevCall.Failure>(() => DevCall.Run(Job("a"), ledger, hasKey: true, () => model));
        Assert.Empty(model.Requests);
    }

    // MARK: the reply's file: never pay for a reply that can't be saved

    /// A scratch folder whose path has spaces, as the app's data folder does.
    private static string SpacedFolder() =>
        Path.Combine(Path.GetTempPath(), $"devcall out {Guid.NewGuid().ToString().ToUpperInvariant()}", "Application Support");

    [Fact]
    public async Task AMissingOutputFolderIsMadeBeforeTheCall()
    {
        var root = SpacedFolder();
        var ledger = Path.Combine(root, "dev-ledger.jsonl");
        var @out = Path.Combine(root, "paid runs/replies/voice/q one/lesson/0-opening/a.json");
        var model = new ScriptedChatModel("the reply");
        var result = await DevCall.Run(Job("voice/q one/lesson/0-opening/a"), ledger, hasKey: true, () => model, @out: @out);
        var saved = JsonSerializer.Deserialize(File.ReadAllBytes(@out), SessionJson.Default.DevCallResult)!;
        Assert.True(saved.Text == "the reply" && saved.CostUSD == result.CostUSD);
        Assert.Equal(["reserved", "settled"], DevCall.Entries(ledger).Select(e => e.State));
    }

    [Fact]
    public async Task AnOutputPathThatCantBeWrittenRefusesBeforeSendingAndChargesNothing()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows() || Environment.IsPrivilegedProcess, UnixPermissions);
        var root = SpacedFolder();
        var ledger = Path.Combine(root, "dev-ledger.jsonl");
        var locked = Path.Combine(root, "locked folder");
        Directory.CreateDirectory(locked);
        SetMode(locked, Mode555);
        try
        {
            var model = new ScriptedChatModel("never");
            var built = false;
            foreach (var @out in new[] { Path.Combine(locked, "a.json"), Path.Combine(locked, "deeper/a.json"), locked })
            {
                await Assert.ThrowsAnyAsync<DevCall.Failure>(() =>
                    DevCall.Run(Job("a"), ledger, hasKey: true, () => { built = true; return model; }, @out: @out));
            }
            Assert.True(!built && model.Requests.Count == 0, "nothing is built or sent");
            Assert.True(DevCall.Entries(ledger).Count == 0 && DevCall.Spent(ledger) == 0, "nothing is charged");
        }
        finally
        {
            try { SetMode(locked, Mode755); } catch { }
        }
    }

    [Fact]
    public async Task AReplyThatCantBeWrittenAfterThePaidCallIsKeptBesideTheLedger()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows() || Environment.IsPrivilegedProcess, UnixPermissions);
        var root = SpacedFolder();
        var ledger = Path.Combine(root, "dev-ledger.jsonl");
        var folder = Path.Combine(root, "paid runs/replies");
        var @out = Path.Combine(folder, "a.json");
        // The folder is taken away while the call is out, so the write after it fails.
        var model = new OnSend(new ScriptedChatModel("a paid reply"), () =>
        {
            try { SetMode(folder, Mode555); } catch { }
        });
        DevCall.Failure? thrown = null;
        try
        {
            try
            {
                _ = await DevCall.Run(Job("a"), ledger, hasKey: true, () => model, @out: @out);
            }
            catch (DevCall.Failure failure)
            {
                thrown = failure;
            }
        }
        finally
        {
            try { SetMode(folder, Mode755); } catch { }
        }
        if (thrown is not DevCall.Failure.ReplyNotSaved { Kept: { } kept, Reply: null } notSaved)
        {
            Assert.Fail($"expected the reply to be kept, got {thrown}");
            return;
        }
        Assert.Equal(@out, notSaved.Out);
        Assert.True(thrown.Message.Contains(kept), "the error says where the reply is");
        var entries = DevCall.Entries(ledger);
        var call = entries.LastOrDefault()?.Call;
        Assert.NotNull(call);
        Assert.Equal(Path.Combine(DevCall.KeptReplies(ledger), $"{call}.json"), kept); // kept under its call id
        var saved = JsonSerializer.Deserialize(File.ReadAllBytes(kept), SessionJson.Default.DevCallResult)!;
        Assert.Equal("a paid reply", saved.Text);
        Assert.Equal(["reserved", "settled"], entries.Select(e => e.State)); // the call is charged as it was paid
    }
}

/// A model that runs `onSend` when a request goes out, then answers as `inner`.
file sealed class OnSend(ScriptedChatModel inner, Action onSend) : IChatModel
{
    public string ProviderName => inner.ProviderName;

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        onSend();
        return inner.Stream(request);
    }
}
