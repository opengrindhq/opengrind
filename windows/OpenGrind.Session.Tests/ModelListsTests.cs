using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// What the Models pane's effort list offers per role, read from the clients' own tables. The
/// first list offered every Claude effort to the talker and the provider's levels to a talker
/// that never sends them.
public class EffortSettingTests
{
    private static List<string> Levels(ModelRole role, ModelProvider provider, string model) =>
        ModelCatalog.EffortSettingFor(role, provider, model).Levels.Select(l => l.WireValue).ToList();

    /// The talker runs with thinking off, which Haiku and Sonnet refuse above high: the session
    /// clamps `xhigh` and `max` to high, so offering them chose nothing.
    [Fact]
    public void ClaudesTalkerStopsWhereThinkingOffDoes()
    {
        Assert.Equal(["low", "medium", "high"], Levels(ModelRole.Talker, ModelProvider.Anthropic, "claude-haiku-5-5"));
        Assert.Equal(["low", "medium", "high"], Levels(ModelRole.Talker, ModelProvider.Anthropic, "claude-sonnet-5-5"));
        // Opus always thinks, at any effort
        Assert.Equal(["low", "medium", "high", "xhigh", "max"], Levels(ModelRole.Talker, ModelProvider.Anthropic, "claude-opus-5-5"));
        // a thinking role takes every effort
        Assert.Equal(["low", "medium", "high", "xhigh", "max"], Levels(ModelRole.Thinker, ModelProvider.Anthropic, "claude-haiku-5-5"));
    }

    /// With thinking off, a model with named levels is sent `off` or its lowest level whatever
    /// effort is saved (`ReasoningLevels.value`): there is nothing to choose.
    [Fact]
    public void ATalkerOnNamedLevelsIsFixed()
    {
        (ModelProvider, string, EffortSetting)[] cases =
        [
            (ModelProvider.OpenAI, "gpt-6.1-terra", new EffortSetting.Fixed("none", true)),
            (ModelProvider.OpenAI, "gpt-6-astra", new EffortSetting.Fixed("low", false)),
            (ModelProvider.Gemini, "gemini-3.5-flash-lite", new EffortSetting.Fixed("minimal", false)),
            (ModelProvider.Gemini, "gemini-3.8-flash", new EffortSetting.Fixed("low", false)),
            (ModelProvider.Gemini, "gemini-2.5-flash", new EffortSetting.Fixed("budget 0", true)),
            (ModelProvider.Gemini, "gemini-2.5-pro", new EffortSetting.Fixed(null, false)),
            (ModelProvider.Groq, "qwen/qwen3.8-27b", new EffortSetting.Fixed("none", true)),
            (ModelProvider.OpenRouter, "anthropic/claude-haiku-5.5", new EffortSetting.Fixed("none", true)),
            (ModelProvider.Groq, "llama-3.3-70b-versatile", new EffortSetting.None()),
            (ModelProvider.Ollama, "qwen3:4b", new EffortSetting.None()),
        ];
        foreach (var (provider, model, expected) in cases)
        {
            Assert.Equal(expected, ModelCatalog.EffortSettingFor(ModelRole.Talker, provider, model));
        }
        // What is shown is what the client sends.
        foreach (var (provider, model) in new[] { (ModelProvider.OpenAI, "gpt-6.1-terra"), (ModelProvider.OpenAI, "gpt-6-astra") })
        {
            var sent = OpenAIModelProfile.ForModel(model).Value(ThinkingMode.Disabled, Effort.Max);
            Assert.Equal(new EffortSetting.Fixed(sent, sent == "none"), ModelCatalog.EffortSettingFor(ModelRole.Talker, provider, model));
        }
    }

    [Fact]
    public void OtherRolesGetTheLevelsTheModelTakes()
    {
        Assert.Equal(["low", "medium", "high"], Levels(ModelRole.Thinker, ModelProvider.Gemini, "gemini-3.8-flash"));
        // minimal is below every effort; only the talker reaches it
        Assert.Equal(["low", "medium", "high"], Levels(ModelRole.Thinker, ModelProvider.Gemini, "gemini-3.5-flash-lite"));
        Assert.Equal(["low", "medium", "high", "xhigh", "max"], Levels(ModelRole.Report, ModelProvider.OpenAI, "gpt-6-astra"));
        Assert.Equal(["low", "medium", "high"], Levels(ModelRole.Report, ModelProvider.Groq, "openai/gpt-oss-120b"));
        Assert.Equal(["low", "medium", "high", "xhigh", "max"], Levels(ModelRole.Thinker, ModelProvider.OpenRouter, "google/gemini-3.8-flash"));
        // efforts aren't mapped onto budgets
        Assert.Equal(new EffortSetting.None(), ModelCatalog.EffortSettingFor(ModelRole.Thinker, ModelProvider.Gemini, "gemini-2.5-flash"));
        Assert.Equal(new EffortSetting.None(), ModelCatalog.EffortSettingFor(ModelRole.Report, ModelProvider.LmStudio, "qwen3-8b"));
    }

    /// The roles' thinking modes are the ones their requests are sent with.
    [Fact]
    public void EachRoleThinksAsItsRequestsDo()
    {
        var engine = new EngineSettings();
        Assert.Equal(engine.TalkerThinking, ModelCatalog.Thinking(ModelRole.Talker));
        Assert.Equal(engine.ThinkerThinking, ModelCatalog.Thinking(ModelRole.Thinker));
        var report = new ReportGenerator("claude-opus-5-5", 1000, Effort.High);
        Assert.Equal(report.Thinking, ModelCatalog.Thinking(ModelRole.Report));
    }

    /// The list's selected row is the level the model runs at.
    [Fact]
    public void TheEffectiveEffortIsWhatTheClientSends()
    {
        Assert.Equal(Effort.High, ModelCatalog.EffectiveEffort(new RoleModel("claude-haiku-5-5", Effort.Xhigh), ModelRole.Talker));
        Assert.Equal(Effort.Xhigh, ModelCatalog.EffectiveEffort(new RoleModel("claude-haiku-5-5", Effort.Xhigh), ModelRole.Thinker));
        Assert.Equal(Effort.High, ModelCatalog.EffectiveEffort(new RoleModel("gemini-3.8-flash", Effort.Max, ModelProvider.Gemini), ModelRole.Thinker));
        Assert.Null(ModelCatalog.EffectiveEffort(new RoleModel("gemini-3.8-flash", Effort.Max, ModelProvider.Gemini), ModelRole.Talker));
        // The engine clamps the Claude talker the same way.
        var settings = new OpenGrindSettings();
        settings.Models.Talker.Effort = Effort.Max;
        Assert.Equal(ModelCatalog.EffectiveEffort(settings.Models.Talker, ModelRole.Talker), settings.EngineSettings().TalkerEffort);
    }

    [Fact]
    public void EveryRecommendedEffortIsOfferedInItsRole()
    {
        foreach (var provider in Enum.GetValues<ModelProvider>())
        {
            foreach (var role in Enum.GetValues<ModelRole>())
            {
                var pick = ModelCatalog.Recommendation(role, provider).Choice;
                var levels = ModelCatalog.EffortSettingFor(role, provider, pick.Model).Levels.Select(l => l.Effort).ToList();
                Assert.True(levels.Count == 0 || levels.Contains(pick.Effort), $"{provider} {role}: {pick.Model} at {pick.Effort}");
            }
        }
    }
}

/// Switching provider, picking a model and the saved effort, as the Models pane does them.
public class ModelChoiceTests
{
    /// A remembered choice is restored, but its effort is the level it would run at, so the
    /// list never shows a selection it doesn't have.
    [Fact]
    public void ARememberedEffortTheModelDoesntTakeIsSettled()
    {
        var models = new ModelSettings { Thinker = new RoleModel("gemini-3.8-flash", Effort.Max, ModelProvider.Gemini) };
        models.SwitchProvider(ModelRole.Thinker, ModelProvider.Anthropic);
        Assert.Equal(new ModelSettings().Thinker, models.Thinker);
        models.SwitchProvider(ModelRole.Thinker, ModelProvider.Gemini);
        Assert.Equal(new RoleModel("gemini-3.8-flash", Effort.High, ModelProvider.Gemini), models.Thinker);
    }

    [Fact]
    public void PickingAModelSettlesTheEffort()
    {
        var models = new ModelSettings { Talker = new RoleModel("claude-opus-5-5", Effort.Max) };
        models.SetModel("claude-haiku-5-5", ModelRole.Talker);
        Assert.Equal(new RoleModel("claude-haiku-5-5", Effort.High), models.Talker); // Haiku's talker stops at high
        models.SetModel("claude-opus-5-5", ModelRole.Talker);
        Assert.Equal(Effort.High, models.Talker.Effort); // nothing is raised back
        models.SetModel("my-own-claude", ModelRole.Talker);
        Assert.Equal("my-own-claude", models.Talker.Model);
    }

    /// A cleared model can't run; switching back to that provider takes its recommendation.
    [Fact]
    public void AClearedModelIsNotRestored()
    {
        var models = new ModelSettings();
        models.SwitchProvider(ModelRole.Talker, ModelProvider.Gemini);
        models.Talker.Model = "";
        models.SwitchProvider(ModelRole.Talker, ModelProvider.Anthropic);
        models.SwitchProvider(ModelRole.Talker, ModelProvider.Gemini);
        Assert.Equal(ModelCatalog.Recommendation(ModelRole.Talker, ModelProvider.Gemini).Choice, models.Talker);
    }

    /// Each model's "Recommended for" badge comes from the recommendation table; every
    /// recommended model is one the provider's list shows.
    [Fact]
    public void EveryRecommendedModelIsInItsProvidersList()
    {
        foreach (var provider in Enum.GetValues<ModelProvider>().Where(p => !p.UsesConfiguredServer))
        {
            var listed = ModelCatalog.ModelsFor(provider).Select(m => m.Model).ToList();
            foreach (var role in Enum.GetValues<ModelRole>())
            {
                Assert.Contains(ModelCatalog.Recommendation(role, provider).Choice.Model, listed);
            }
        }
        Assert.All(ModelCatalog.Models, m => Assert.True(m.GoodFor.Length > 0 && m.GoodFor.Length <= 50, "one short line each"));
    }
}

/// The models a server you run reports, for the model list.
public class ServerModelListerTests
{
    public static ServerModelLister Lister() => new(StubURLProtocol.Session());

    public static string Host() => $"server-{Guid.NewGuid().ToString().ToLowerInvariant()}.test";

    [Fact]
    public async Task OllamaIsAskedForItsTagsFirst()
    {
        var host = Host();
        StubURLProtocol.Register(host, 200, """
            {"models": [{"name": "qwen3:4b", "model": "qwen3:4b", "size": 2600000000,
              "details": {"parameter_size": "4.0B", "quantization_level": "Q4_K_M"}},
             {"name": "llama3.2:latest", "details": {}}]}
            """, path: "/api/tags");
        var answer = await Lister().List(ModelProvider.Ollama, new Uri($"http://{host}:11434/v1"));
        if (answer is not ServedModels.Models { Value: var models })
        {
            Assert.Fail($"expected models, got {answer}");
            return;
        }
        Assert.Equal(["qwen3:4b", "llama3.2:latest"], models.Select(m => m.Id));
        Assert.StartsWith("4.0B · Q4_K_M · ", models[0].Detail);
        Assert.Null(models[1].Detail);
        Assert.Equal(["/api/tags"], StubURLProtocol.RequestedPaths(host));
    }

    /// An Ollama behind something that only passes `/v1` still lists its models.
    [Fact]
    public async Task OllamaFallsBackToTheOpenAIListing()
    {
        var host = Host();
        StubURLProtocol.Register(host, 404, "404 page not found", path: "/api/tags");
        StubURLProtocol.Register(host, 200, """{"object": "list", "data": [{"id": "qwen3:4b"}]}""", path: "/v1/models");
        var answer = await Lister().List(ModelProvider.Ollama, new Uri($"http://{host}/v1"));
        Assert.Equal(new ServedModels.Models([new ServedModel("qwen3:4b")]), answer);
        Assert.Equal(["/api/tags", "/v1/models"], StubURLProtocol.RequestedPaths(host));
    }

    [Fact]
    public async Task LmStudioAndACustomServerUseTheOpenAIListingWithTheKey()
    {
        var host = Host();
        StubURLProtocol.Register(host, 200, """{"data": [{"id": "qwen3-8b"}, {"id": "text-embedding-nomic"}]}""");
        var answer = await Lister().List(ModelProvider.Custom, new Uri($"https://{host}/v1"), key: "sk-local");
        Assert.Equal(new ServedModels.Models([new ServedModel("qwen3-8b"), new ServedModel("text-embedding-nomic")]), answer);
        Assert.Equal(["/v1/models"], StubURLProtocol.RequestedPaths(host));
        Assert.Equal("Bearer sk-local", StubURLProtocol.LastRequest(host)?.Headers.GetValues("authorization").Single());
    }

    [Fact]
    public async Task NothingListeningIsUnreachable()
    {
        var answer = await Lister().List(ModelProvider.LmStudio, new Uri($"http://{Host()}:1234/v1"));
        if (answer is not ServedModels.Unreachable { Detail: var why })
        {
            Assert.Fail($"expected unreachable, got {answer}");
            return;
        }
        Assert.Contains(":1234", why);
    }

    [Fact]
    public async Task SomethingElseAtTheAddressIsAFailure()
    {
        var host = Host();
        StubURLProtocol.Register(host, 200, "<html>router login</html>");
        Assert.IsType<ServedModels.Failed>(await Lister().List(ModelProvider.Custom, new Uri($"http://{host}/v1")));
        StubURLProtocol.Register(host, 401, """{"error": {"message": "bad key"}}""");
        Assert.Equal(new ServedModels.Failed("The server answered 401: bad key"), await Lister().List(ModelProvider.Custom, new Uri($"http://{host}/v1")));
    }

    [Fact]
    public void Addresses()
    {
        Assert.Equal("http://127.0.0.1:11434/api/tags", ServerModelLister.OllamaTagsURL(new Uri("http://127.0.0.1:11434/v1"))?.AbsoluteUri);
        Assert.Equal("http://box.lan:11434/api/tags", ServerModelLister.OllamaTagsURL(new Uri("http://box.lan:11434/v1/"))?.AbsoluteUri);
        Assert.Equal("127.0.0.1:8080", ServerModelLister.HostAndPort(new Uri("http://127.0.0.1:8080/v1")));
    }
}
