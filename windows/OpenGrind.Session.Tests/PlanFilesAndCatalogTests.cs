using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Settings and session files from before the plan still load, one made on the plan reads back as it ran, and DeepSeek is reached
/// through OpenRouter with its thinking switchable.
public class PlanFilesTests
{
    [Fact]
    public void AnOldSettingsFileLoadsWithTheSwitchOffAndNoRoleOnThePlan()
    {
        var settings = SettingsTests.Decode("""{"version":2,"models":{"talker":{"provider":"gemini","model":"gemini-3.5-flash-lite","effort":"low"}}}""");
        Assert.Null(settings.Models.UsePlan); // undecided: the app decides from the keys stored
        Assert.Equal(ModelProvider.Gemini, settings.Models.Talker.Provider);
        Assert.All(Enum.GetValues<ModelRole>(), role => Assert.Null(settings.Models[role].Plan));
        Assert.False(settings.RunsOnPlan);
    }

    [Fact]
    public void ASessionConfigFromBeforeThePlanStillLoads()
    {
        using var temp = new TemporaryDirectory();
        var url = temp.File("config.json");
        File.WriteAllText(url, OlderFilesTests.PreSamplingConfig);
        var record = SessionJSON.Read<SessionRecord>(url);
        Assert.NotEqual(true, record.Settings.Models.UsePlan);
        Assert.False(record.Settings.RunsOnPlan);
    }

    [Fact]
    public void APlanSessionsSettingsReadBackAsTheyRan()
    {
        var settings = new OpenGrindSettings().Applying(PlanRoutingTests.Roles);
        settings.Models.UsePlan = true;
        var again = SettingsStore.Decode(SettingsStore.Encode(settings));
        Assert.Equivalent(settings, again, strict: true);
        Assert.Equal(new PlanRoute(PlanFormat.Chat, ModelRole.Thinker), again.Models.Thinker.Plan);
        Assert.Equal(new PlanRoute(PlanFormat.Gemini, ModelRole.Report), again.Models.Report.Plan);
    }

    [Fact]
    public void TheOwnChoicesInTheSettingsFileAreNeverTheSessionsPlanRoles()
    {
        var own = new OpenGrindSettings();
        own.Models.UsePlan = true;
        _ = own.Applying(PlanRoutingTests.Roles); // a session's copy
        var file = Encoding.UTF8.GetString(SettingsStore.Encode(own));
        Assert.DoesNotContain("\"plan\" :", file); // the plan's models are for one session only
        Assert.Equal("claude-haiku-5-5", own.Models.Talker.Model);
    }

    [Fact]
    public void APlanReportEstimateSaysNoAmount()
    {
        var choice = new RoleModel("claude-opus-5-5", Effort.High, ModelProvider.Anthropic, new PlanRoute(PlanFormat.Claude, ModelRole.Report));
        var estimate = ReportCostEstimator.Estimate(12_000, choice);
        Assert.IsType<ReportCostEstimate.PriceType.OnPlan>(estimate.Price);
        foreach (var words in new[] { estimate.Short, estimate.Detail, estimate.ButtonTitle() })
        {
            Assert.DoesNotContain("$", words);
            Assert.DoesNotContain("free", words);
        }
        Assert.Equal("Write the report", estimate.ButtonTitle());
    }
}

public class DeepSeekTests
{
    public const string Model = "deepseek/deepseek-v4.1-flash-1017";

    [Fact]
    public void ItIsInTheCatalogueUnderOpenRouterOnly()
    {
        var entry = ModelCatalog.Model(Model, ModelProvider.OpenRouter);
        Assert.NotNull(entry);
        Assert.Equal("A cheap teacher; trails Sonnet as a thinker", entry.GoodFor);
        Assert.All(Enum.GetValues<ModelProvider>(), provider => Assert.DoesNotContain("deepseek", provider.Id)); // no provider of its own
    }

    [Fact]
    public void ItHasAPriceFromOpenRoutersList()
    {
        var price = Pricing.PricingFor(Model);
        Assert.NotNull(price);
        Assert.Equal(0.036, price.InputPerMTok);
        Assert.Equal(0.50, price.OutputPerMTok);
        Assert.True(Math.Abs(price.InputPerMTok * price.CacheReadMultiplier - 0.01) < 1e-9);
    }

    [Fact]
    public void AFastRoleCanTurnItsThinkingOff()
    {
        if (ModelCatalog.Reasoning(ModelProvider.OpenRouter, Model) is not ModelReasoning.Levels { Value: var levels })
        {
            Assert.Fail("expected named levels");
            return;
        }
        Assert.True(levels.CanTurnOff);
        Assert.Equal("none", levels.Value(ThinkingMode.Disabled, Effort.Low));
        Assert.Equal("low", levels.Value(ThinkingMode.ProviderDefault, Effort.Medium)); // medium isn't one of the model's levels: the one below
        Assert.Equal("high", levels.Value(ThinkingMode.ProviderDefault, Effort.Xhigh));
        Assert.True(ModelCatalog.Reasoning(ModelProvider.OpenRouter, Model).CanTurnOff);
    }

    [Fact]
    public async Task TheRequestAsksOpenRouterForNoReasoning()
    {
        var server = new RecordingServer(SeenReply.Json(402, """{"error":{"message":"x","code":"insufficient_credits"}}"""), host: "openrouter.ai");
        var settings = new OpenGrindSettings();
        settings.Models.Talker = new RoleModel(Model, Effort.Low, ModelProvider.OpenRouter);
        var keys = new APIKeyStore(new InMemorySecretBackend(new() { [APIKeyAccount.Anthropic] = "a", [APIKeyAccount.OpenRouter] = "or-key" }),
            new Dictionary<string, string>());
        var models = new ChatModelFactory(settings, keys, server.Transport()).MakeModels();
        var request = new ChatRequest(Model, [new SystemBlock("You are Sam.")], [ChatMessage.User("Hi.")], 250, ChatRequest.PurposeType.Talker,
            thinking: ThinkingMode.Disabled, effort: Effort.Low);
        try { await foreach (var _ in models.Talker.Stream(request)) { } } catch { }
        var sent = server.Requests.First();
        Assert.Equal("/api/v1/chat/completions", sent.Path);
        Assert.Equal("none", sent.Json["reasoning"]?["effort"]?.StringValue);
    }
}
