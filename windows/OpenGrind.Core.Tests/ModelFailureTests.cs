using static OpenGrind.Core.Tests.EngineGuardTests;

namespace OpenGrind.Core.Tests;

/// Sorting failures into kinds, and what the engine does when the talker or the thinker fails after its retries: pause the interview (talker), stop the
/// analysis (thinker), and carry on only when the room retries or switches model. Never a backup model.
public class ModelFailureTests
{
    [Fact]
    public void ErrorsAreSortedIntoKinds()
    {
        static ModelFailureKind Kind(Exception error, ProviderFamily family = ProviderFamily.Unknown) => ModelFailureKind.Classify(error, family);
        Assert.Equal(ModelFailureKind.KeyRejected, Kind(new ChatModelError.MissingAPIKey()));
        Assert.Equal(ModelFailureKind.Temporary, Kind(new ChatModelError.Transport("The request timed out.")));
        Assert.Equal(ModelFailureKind.LocalServerDown, Kind(new ChatModelError.Transport("Could not connect to the server."), ProviderFamily.Local));
        Assert.Equal(ModelFailureKind.LocalServerDown, Kind(new HttpRequestException("Connection refused"), ProviderFamily.Local));
        Assert.Equal(ModelFailureKind.Temporary, Kind(new ChatModelError.NoCompletion()));
        Assert.Equal(ModelFailureKind.Blocked, Kind(new StructuredReplyError.Refused("Notebook")));
        Assert.Equal(ModelFailureKind.LocalServerDown, Kind(new ChatModelError.Http(404, null, "generation thread died"), ProviderFamily.Local));
        Assert.Equal(ModelFailureKind.Unknown, Kind(new ChatModelError.Http(400, "invalid_request_error", "Bad field `foo`.")));
        Assert.Equal(ModelFailureKind.Unknown, Kind(new ChatModelError.Decoding("garbage")));
        // Gemini's per-minute 429 reads like a quota; only the daily one is out of credit.
        var perMinute = new ChatModelError.Http(429, "RESOURCE_EXHAUSTED",
            "You exceeded your current quota, please check your plan and billing details. (quota: GenerateRequestsPerMinutePerProjectPerModel-FreeTier)");
        Assert.Equal(ModelFailureKind.Temporary, Kind(perMinute, ProviderFamily.Gemini));
        Assert.Equal(ModelFailureKind.OutOfCredit, Kind(perMinute, ProviderFamily.OpenAI));  // OpenAI uses the same words for insufficient_quota
        Assert.Equal(ProviderFamily.Anthropic, ProviderFamily.Of("anthropic-talker"));
        Assert.Equal(ProviderFamily.Local, ProviderFamily.Of("lmStudio-report"));
        Assert.Equal(ProviderFamily.Unknown, ProviderFamily.Of("scripted"));
    }

    [Fact]
    public void AFailureKeepsTheServersWordsForDetails()
    {
        var failure = ModelFailure.Of(
            new ChatModelError.Http(402, "billing_error", "Add a payment method."),
            ChatRequest.PurposeType.Report, "anthropic-report", "claude-opus-5-5");
        Assert.Equal(ModelFailureKind.OutOfCredit, failure.Kind);
        Assert.Equal(ProviderFamily.Anthropic, failure.Family);
        Assert.Equal("HTTP 402 billing_error: Add a payment method.", failure.Detail);
    }

    [Fact]
    public async Task AFailedThinkerStopsTheAnalysisUntilRetried()
    {
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Thinker.Enqueue(ScriptedChatModel.Reply.Failure(new ChatModelError.Http(429, "rate_limit_error", "Slow down")));
        await h.Typed("Can the list be empty?", "No, there's at least one value.");
        await h.Advance(1.25);
        await Fakes.Eventually("the thinker failure", async () => (await h.Snapshot()).ThinkerFailure is not null);
        var failure = (await h.Snapshot()).ThinkerFailure;
        Assert.NotNull(failure);
        Assert.Equal(ModelFailureKind.Temporary, failure.Kind);
        Assert.Equal(ChatRequest.PurposeType.Thinker, failure.Purpose);
        Assert.False((await h.Snapshot()).IsPaused, "the interview goes on");

        var asked = h.Thinker.RequestCount;
        await h.Typed("Can k be negative?", "No, k is at least zero.");
        await h.Advance(3);
        Assert.True(h.Thinker.RequestCount == asked, "a stopped analysis isn't asked again by itself");

        await h.Engine.RetryThinker();
        Assert.Null((await h.Snapshot()).ThinkerFailure);
        await h.Advance(30, step: 0.5);
        await Fakes.Eventually("the thinker asked again", () => h.Thinker.RequestCount > asked);
        await Fakes.Eventually("the failure cleared", async () => (await h.Snapshot()).ThinkerFailure is null);
        // The retried run carries what was said while the analysis was stopped.
        var request = h.Thinker.Requests.Last();
        Assert.Contains("Can k be negative?", string.Concat(request.Messages.Select(m => m.Text)));
    }

    [Fact]
    public async Task ASwitchedTalkerAnswersTheSameTurnWithTheTranscriptKept()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Failure(new ChatModelError.Http(400, "invalid_request_error",
            "Your credit balance is too low to access the Anthropic API. Please go to Plans & Billing to upgrade or purchase credits.")));
        await h.Engine.CodeChanged("def solve(nums, k):\n    return 0\n");
        await h.Engine.CandidateTyped("Can k be zero?");
        await Fakes.Eventually(async () => (await h.Snapshot()).TalkerFailure is not null);
        Assert.Equal(ModelFailureKind.OutOfCredit, (await h.Snapshot()).TalkerFailure?.Kind);

        var other = new ScriptedChatModel();
        other.Enqueue("Yes. Zero means duplicates.");
        await h.Engine.ReplaceTalker(other, modelID: "gemini-3-flash", effort: Effort.Low, thinking: ThinkingMode.Disabled, maxTokens: 250);
        Assert.True((await h.Snapshot()).IsPaused, "a switch alone doesn't resume: retry does");
        await h.Engine.RetryTalker();
        await Fakes.Eventually(async () => (await h.Snapshot()).Transcript.LastOrDefault()?.Text == "Yes. Zero means duplicates.");
        Assert.Equal("gemini-3-flash", other.Requests.FirstOrDefault()?.Model);
        Assert.Contains("Can k be zero?", string.Concat(other.Requests.First().Messages.Select(m => m.Text)));
        var input = await h.Engine.ReportInput();
        Assert.Contains("Hi, I'm Sam, thanks for joining. We have about 45 minutes for one problem. It's on your screen now: find two values that differ by k. Any questions before you start?",
            input.Transcript.Select(e => e.Text));
        var code = await h.Read(e => e.Code);
        Assert.True(code.Contains("def solve", StringComparison.Ordinal), "the code is untouched by the failure and the switch");
    }

    /// One documented-shape error per kind (a local server's needs a local client; its sorting is
    /// in `errorsAreSortedIntoKinds` and the provider tests).
    private static (ModelFailureKind, ChatModelError)[] ErrorPerKind =>
    [
        (ModelFailureKind.Temporary, new ChatModelError.Http(529, "overloaded_error", "Overloaded")),
        (ModelFailureKind.OutOfCredit, new ChatModelError.Http(400, "invalid_request_error", "Your credit balance is too low to access the Anthropic API.")),
        (ModelFailureKind.ModelUnavailable, new ChatModelError.Http(404, "not_found_error", "model: claude-haiku-9")),
        (ModelFailureKind.KeyRejected, new ChatModelError.Http(401, "authentication_error", "invalid x-api-key")),
        (ModelFailureKind.TooLarge, new ChatModelError.Http(413, "request_too_large", "Request exceeds the maximum allowed number of bytes.")),
        (ModelFailureKind.Blocked, new ChatModelError.Http(403, null, "Your input was flagged for moderation.")),
        (ModelFailureKind.Unknown, new ChatModelError.Http(400, "invalid_request_error", "Unexpected field `foo`.")),
    ];

    public static TheoryData<int> ErrorIndices => new(Enumerable.Range(0, 7));

    [Theory]
    [MemberData(nameof(ErrorIndices))]
    public async Task EveryKindPausesTheInterviewAtTheTalker(int index)
    {
        var (kind, error) = ErrorPerKind[index];
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Failure(error));
        await h.Engine.CandidateTyped("Can k be zero?");
        await Fakes.Eventually(async () => (await h.Snapshot()).TalkerFailure is not null);
        Assert.Equal(kind, (await h.Snapshot()).TalkerFailure?.Kind);
        Assert.True((await h.Snapshot()).IsPaused);
        await h.Engine.End();
    }

    [Theory]
    [MemberData(nameof(ErrorIndices))]
    public async Task EveryKindStopsTheAnalysisAtTheThinker(int index)
    {
        var (kind, error) = ErrorPerKind[index];
        var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
        await h.StartThroughIntro();
        h.Thinker.Enqueue(ScriptedChatModel.Reply.Failure(error));
        await h.Typed("Can the list be empty?", "No, there's at least one value.");
        await h.Advance(1.25);
        await Fakes.Eventually(async () => (await h.Snapshot()).ThinkerFailure is not null);
        Assert.Equal(kind, (await h.Snapshot()).ThinkerFailure?.Kind);
        Assert.False((await h.Snapshot()).IsPaused);
        await h.Engine.End();
    }
}
