using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The demo's failing models, for the snapshot tour's pictures of every failure screen: a
/// blocked start, the paused room, the stopped analysis and the report.
/// The errors are shaped like the providers' documented ones (docs/mac/modules/llm.md § Failures);
/// nothing here is used outside `--demo`, and no real API is called.
public static class DemoFailures
{
    /// (Swift's `Scenario`; C# can't name a type and a property alike.)
    public enum ScenarioType
    {
        /// Every model works.
        None,
        /// The start check says the talker isn't in Claude's list for the key.
        BlockedStart,
        /// The thinker fails at once (a rate limit); the talker after its second line (out of
        /// credit); the report always (a model the key can't use).
        FailingInterview,
    }

    private static readonly Lock gate = new();
    private static ScenarioType scenario = ScenarioType.None;

    /// The scenario the demo's models play, read and set under a lock (Swift's `Mutex`).
    public static ScenarioType Scenario
    {
        get
        {
            lock (gate) return scenario;
        }
        set
        {
            lock (gate) scenario = value;
        }
    }

    /// The demo's start check: all available, or the talker missing under `BlockedStart`.
    public static readonly SessionServices.ModelCheckType ModelCheck = (_, roles) =>
    {
        var blocked = Scenario == ScenarioType.BlockedStart;
        return Task.FromResult(roles.ToDictionary(
            role => role,
            role => blocked && role == ModelRole.Talker ? (ModelCheckResult)new ModelCheckResult.Missing(9) : new ModelCheckResult.Available()));
    };

    /// The demo's models, failing as the scenario says.
    public static ChatModels Models(ProblemDossier dossier, CodeLanguage language, bool learn = false, BoardData? board = null, bool walkthrough = false)
    {
        var working = DemoInterview.Models(dossier, language, learn, board, walkthrough);
        if (Scenario != ScenarioType.FailingInterview) return working;
        return Failing(working);
    }

    /// `working` with the thinker failing at once, the talker after two lines and the report always.
    public static ChatModels Failing(ChatModels working) =>
        new(
            talker: new FailingModel(working.Talker, succeeding: 2, error: TalkerError, providerName: "anthropic-talker"),
            thinker: new FailingModel(working.Thinker, succeeding: 0, error: ThinkerError, providerName: "anthropic-thinker"),
            report: new FailingModel(working.Report, succeeding: 0, error: ReportError, providerName: "anthropic-report"));

    /// Switch model in the demo: the working scripted model for the role, whatever was picked.
    public static SessionServices.ModelSwitchType ModelSwitch(ProblemDossier dossier, CodeLanguage language, BoardData? board = null) =>
        (role, settings) =>
        {
            var working = DemoInterview.Models(dossier, language, board: board);
            IChatModel model = role == ModelRole.Talker ? FreshTalker.Make(dossier, language, board) : working[role];
            return new RenamedModel(model, providerName: $"{RawEnum.Of(settings.Models[role].Provider)}-{RawEnum.Of(role)}");
        };

    /// Claude's answer when the account has no credit (a 400, not a 402: widely reported,
    /// not in the error table).
    public static readonly ChatModelError TalkerError = new ChatModelError.Http(
        400, "invalid_request_error",
        "Your credit balance is too low to access the Anthropic API. Please go to Plans & Billing to upgrade or purchase credits.");
    public static readonly ChatModelError ThinkerError = new ChatModelError.Http(
        429, "rate_limit_error",
        "This request would exceed your organization's rate limit of 50 requests per minute. Please reduce the prompt length or the maximum tokens requested, or try again later.");
    public static readonly ChatModelError ReportError = new ChatModelError.Http(
        404, "not_found_error", "model: claude-opus-5-5");
}

/// Passes the first `succeeding` calls to `inner`, then fails every call with `error`.
file sealed class FailingModel(IChatModel inner, int succeeding, ChatModelError error, string providerName) : IChatModel
{
    private int calls = -1;

    public string ProviderName { get; } = providerName;

    public bool AcceptsImages(string model) => inner.AcceptsImages(model);

    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        var call = Interlocked.Increment(ref calls);
        return call >= succeeding ? Failure() : inner.Stream(request);
    }

    private async IAsyncEnumerable<ChatEvent> Failure()
    {
        await Task.Delay(TimeSpan.FromMilliseconds(400));
        throw error;
#pragma warning disable CS0162 // an iterator needs a yield; the stream only ever fails
        yield break;
#pragma warning restore CS0162
    }
}

/// A model under the provider name of what was picked, so the room's notices name it.
file sealed class RenamedModel(IChatModel inner, string providerName) : IChatModel
{
    public string ProviderName { get; } = providerName;
    public bool AcceptsImages(string model) => inner.AcceptsImages(model);
    public IAsyncEnumerable<ChatEvent> Stream(ChatRequest request) => inner.Stream(request);
}

/// The scripted talker after a switch: it carries on from the script's third line.
file static class FreshTalker
{
    public static IChatModel Make(ProblemDossier dossier, CodeLanguage language, BoardData? board)
    {
        var counter = 1;
        return new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((_, _) =>
            {
                var index = Interlocked.Increment(ref counter);
                var lines = DemoInterview.InterviewerScript(new DemoCues(board, learn: false, dossier: dossier));
                return Task.FromResult(new ScriptedChatModel.Response(lines[Math.Min(index, lines.Count - 1)], usage: new Usage(inputTokens: 2_400, outputTokens: 30)));
            }),
            pacing: ScriptedChatModel.Pacing.Realistic, providerName: "demo-talker");
    }
}
