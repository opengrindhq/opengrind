using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// Version 1 had one provider for every role; version 2 has one per role.
public class SettingsMigrationTests
{
    private static OpenGrindSettings Decode(string json) => SettingsTests.Decode(json);

    [Fact]
    public void ALocalSetupKeepsItsServerModelAndRemembersClaude()
    {
        var settings = Decode("""
            {"version": 1, "provider": {"kind": "localOpenAICompatible", "localBaseURL": "http://127.0.0.1:8091/v1",
             "localModel": " mlx-community/Qwen3-4B-Instruct-2507-4bit ", "localRoles": ["talker", "thinker"]},
             "models": {"talker": {"model": "claude-haiku-5-5", "effort": "medium"}, "report": {"model": "claude-opus-5-5", "effort": "xhigh"}}}
            """);
        Assert.Equal(2, settings.Version);
        Assert.Equal(new RoleModel("mlx-community/Qwen3-4B-Instruct-2507-4bit", Effort.Medium, ModelProvider.Custom), settings.Models.Talker);
        Assert.Equal(new RoleModel("mlx-community/Qwen3-4B-Instruct-2507-4bit", Effort.Medium, ModelProvider.Custom), settings.Models.Thinker);
        // a role that wasn't local stays Claude, as it was
        Assert.Equal(new RoleModel("claude-opus-5-5", Effort.Xhigh, ModelProvider.Anthropic), settings.Models.Report);
        Assert.Equal("http://127.0.0.1:8091/v1", settings.Provider.LocalServerURL?.AbsoluteUri);

        // Nothing is lost: switching back restores the Claude model the role had.
        var models = settings.Models;
        models.SwitchProvider(ModelRole.Talker, ModelProvider.Anthropic);
        Assert.Equal(new RoleModel("claude-haiku-5-5", Effort.Medium), models.Talker);
        models.SwitchProvider(ModelRole.Talker, ModelProvider.Custom);
        Assert.Equal("mlx-community/Qwen3-4B-Instruct-2507-4bit", models.Talker.Model); // and the local one comes back too
    }

    [Fact]
    public void EveryRoleLocalByDefault()
    {
        var settings = Decode("""{"version": 1, "provider": {"kind": "localOpenAICompatible", "localModel": "qwen3-4b"}}""");
        Assert.All(Enum.GetValues<ModelRole>(), role =>
        {
            Assert.Equal(ModelProvider.Custom, settings.Models[role].Provider);
            Assert.Equal("qwen3-4b", settings.Models[role].Model);
        });
        Assert.Empty(settings.RequiredKeys);
        Assert.Equal("claude-sonnet-5-5", settings.Models.Previous.GetValueOrDefault(ModelSettings.PreviousKey(ModelRole.Thinker, ModelProvider.Anthropic))?.Model);
    }

    [Fact]
    public void AClaudeSetupIsUnchanged()
    {
        var older = JSONValue.Parse(OlderFilesTests.PreSamplingConfig)["settings"]!;
        var settings = SettingsStore.Decode(SettingsTests.Bytes(older));
        var expected = new ModelSettings { Previous = [] };
        Assert.Equivalent(expected, settings.Models, strict: true);
        Assert.Equal(14, settings.Editor.FontSize); // everything else as before
    }

    [Fact]
    public void AVersion2FileIsReadAsItIs()
    {
        var saved = new OpenGrindSettings();
        saved.Models.Choose(new RoleModel("gemini-3.8-flash", Effort.Medium, ModelProvider.Gemini), ModelRole.Thinker);
        var data = SettingsStore.Encode(saved);
        Assert.Equivalent(saved, SettingsStore.Decode(data), strict: true);
        // A version 2 file never has `kind`; even one that did would be left alone.
        var odd = Decode("""{"version": 2, "provider": {"kind": "localOpenAICompatible", "localModel": "x"}}""");
        Assert.Equivalent(new ModelSettings(), odd.Models, strict: true);
    }

    /// Each session's config.json embeds the settings it ran with.
    [Fact]
    public void ASessionRecordWithLocalSettingsIsUpgradedToo()
    {
        var local = OlderFilesTests.PreSamplingConfig
            .Replace("\"kind\" : \"anthropic\"", "\"kind\" : \"localOpenAICompatible\"")
            .Replace("\"localModel\" : \"\"", "\"localModel\" : \"qwen3-4b\"");
        var record = SessionJSON.Decode<SessionRecord>(System.Text.Encoding.UTF8.GetBytes(local));
        Assert.Equal(new RoleModel("qwen3-4b", Effort.Low, ModelProvider.Custom), record.Settings.Models.Talker);
        Assert.Equal(ModelProvider.Custom, record.Settings.Models.Report.Provider);
    }
}

public class ModelCatalogTests
{
    [Fact]
    public void EveryProviderHasAPickForEveryRole()
    {
        foreach (var provider in Enum.GetValues<ModelProvider>())
        {
            foreach (var role in Enum.GetValues<ModelRole>())
            {
                var pick = ModelCatalog.Recommendation(role, provider);
                Assert.Equal(provider, pick.Choice.Provider);
                Assert.NotEmpty(pick.Reason);
                if (provider.UsesConfiguredServer)
                {
                    Assert.Empty(pick.Choice.Model); // a server you run has no fixed models
                }
                else
                {
                    Assert.NotNull(ModelCatalog.Model(pick.Choice.Model, provider));
                    var efforts = ModelCatalog.Reasoning(provider, pick.Choice.Model).Efforts;
                    Assert.True(efforts.Count == 0 || efforts.Contains(pick.Choice.Effort), $"{pick.Choice.Model} takes {pick.Choice.Effort}");
                }
            }
        }
    }

    [Fact]
    public void OnlyHaikusTalkerIsCalledMeasured()
    {
        foreach (var provider in Enum.GetValues<ModelProvider>().Where(p => p != ModelProvider.Anthropic && !p.UsesConfiguredServer))
        {
            Assert.Contains("unmeasured", ModelCatalog.Recommendation(ModelRole.Talker, provider).Reason);
        }
        Assert.Contains("0.92 s", ModelCatalog.Recommendation(ModelRole.Talker, ModelProvider.Anthropic).Reason);
        Assert.Equal(new RoleModel("claude-sonnet-5-5", Effort.Medium), ModelCatalog.Recommendation(ModelRole.Thinker, ModelProvider.Anthropic).Choice);
    }

    /// A server you run has no model to recommend, so there is nothing to take.
    [Fact]
    public void AServerHasNoPick()
    {
        foreach (var role in Enum.GetValues<ModelRole>())
        {
            foreach (var provider in Enum.GetValues<ModelProvider>())
            {
                Assert.Equal(!provider.UsesConfiguredServer, ModelCatalog.Recommendation(role, provider).HasModel);
            }
        }
    }

    /// The provider list says what each one is, not how it was tested or wired.
    [Fact]
    public void ProviderListIsPlain()
    {
        foreach (var provider in Enum.GetValues<ModelProvider>())
        {
            foreach (var word in new[] { "measured", "Responses API", "hop" })
            {
                Assert.DoesNotContain(word, provider.Detail);
            }
        }
    }

    [Fact]
    public void BestClaudeIsTheDefaults()
    {
        var best = ModelCatalog.Presets.First(p => p.Id == "best-claude");
        Assert.True(best.Matches(new ModelSettings()));
        Assert.Equal([APIKeyAccount.Anthropic], best.KeyAccounts);
    }

    [Fact]
    public void PresetsApplyAndRememberWhatTheyReplaced()
    {
        var gemini = ModelCatalog.Presets.First(p => p.Id == "budget-gemini");
        var models = new ModelSettings();
        gemini.Apply(models);
        Assert.True(gemini.Matches(models));
        Assert.Equal(new RoleModel("gemini-3.5-flash-lite", Effort.Low, ModelProvider.Gemini), models.Talker);
        Assert.Equal("gemini-3.8-flash", models.Thinker.Model);
        Assert.Equal("gemini-4-argon", models.Report.Model);
        Assert.Equal([APIKeyAccount.Gemini], gemini.KeyAccounts);
        models.SwitchProvider(ModelRole.Thinker, ModelProvider.Anthropic);
        Assert.Equal(new ModelSettings().Thinker, models.Thinker); // the Claude thinker it replaced comes back

        var mixed = ModelCatalog.Presets.First(p => p.Id == "mixed");
        Assert.Equal([APIKeyAccount.Anthropic, APIKeyAccount.Gemini], mixed.KeyAccounts);
        Assert.Equal("claude-haiku-5-5", mixed.Roles[ModelRole.Talker].Model); // keeps the measured talker
    }

    [Fact]
    public void PresetModelsAreInTheCatalogueAndPriced()
    {
        foreach (var preset in ModelCatalog.Presets)
        {
            foreach (var (role, choice) in preset.Roles)
            {
                Assert.NotNull(ModelCatalog.Model(choice.Model, choice.Provider));
                Assert.NotNull(Pricing.PricingFor(choice.Model));
            }
        }
    }

    [Fact]
    public void EveryCataloguedModelIsPricedExceptWhereTheProviderSaysContactSales()
    {
        var unpriced = ModelCatalog.Models.Where(m => m.Pricing is null).Select(m => m.Model).ToList();
        Assert.Equal(["llama-3.3-70b-versatile"], unpriced);
    }

    [Fact]
    public void ReasoningComesFromTheClientsOwnTables()
    {
        Assert.True(ModelCatalog.Reasoning(ModelProvider.OpenAI, "gpt-6.1-terra").CanTurnOff);
        Assert.False(ModelCatalog.Reasoning(ModelProvider.OpenAI, "gpt-6-astra").CanTurnOff);
        Assert.Equal([Effort.Low, Effort.Medium, Effort.High, Effort.Xhigh, Effort.Max], ModelCatalog.Reasoning(ModelProvider.OpenAI, "gpt-6-astra").Efforts);
        Assert.Equal([Effort.Low, Effort.Medium, Effort.High], ModelCatalog.Reasoning(ModelProvider.Gemini, "gemini-3.8-flash").Efforts);
        Assert.False(ModelCatalog.Reasoning(ModelProvider.Gemini, "gemini-3.5-flash-lite").CanTurnOff); // minimal isn't off
        Assert.Equal(new ModelReasoning.None(), ModelCatalog.Reasoning(ModelProvider.Groq, "llama-3.3-70b-versatile"));
        Assert.Equal(new ModelReasoning.None(), ModelCatalog.Reasoning(ModelProvider.Ollama, "anything"));
        Assert.Equal(new ModelReasoning.Claude(AnthropicModelProfile.ForModel("claude-opus-5-5")), ModelCatalog.Reasoning(ModelProvider.Anthropic, "claude-opus-5-5"));
        Assert.Equal(16_384, ModelCatalog.MaxOutputTokens(ModelProvider.Groq, "qwen/qwen3.8-27b"));
        Assert.Null(ModelCatalog.MaxOutputTokens(ModelProvider.Anthropic, "claude-opus-5-5"));
    }

    [Fact]
    public void SwitchingToAProviderWithoutAMemoryTakesItsRecommendation()
    {
        var models = new ModelSettings();
        models.SwitchProvider(ModelRole.Talker, ModelProvider.OpenAI);
        Assert.Equal(new RoleModel("gpt-6.1-terra", Effort.Low, ModelProvider.OpenAI), models.Talker);
        models.SwitchProvider(ModelRole.Report, ModelProvider.Ollama);
        Assert.Equal(ModelProvider.Ollama, models.Report.Provider);
        Assert.Empty(models.Report.Model); // typed by the user
        models.SwitchProvider(ModelRole.Talker, ModelProvider.OpenAI);
        Assert.Equal(2, models.Previous.Count); // switching to the same provider changes nothing
    }

    [Fact]
    public void ProviderNamesParseForTheCLI()
    {
        Assert.Equal(ModelProvider.Custom, ModelProvider.FromName("local"));
        Assert.Equal(ModelProvider.LmStudio, ModelProvider.FromName("LMStudio"));
        Assert.Equal(ModelProvider.Gemini, ModelProvider.FromName("gemini"));
        Assert.Equal(ModelProvider.Anthropic, ModelProvider.FromName("claude"));
        Assert.Null(ModelProvider.FromName("nope"));
    }
}

public class APIKeyVerifierTests
{
    private static (APIKeyVerifier Verifier, string Host) Verifier(ModelProvider provider, int status, string body)
    {
        var host = $"verify-{Guid.NewGuid().ToString().ToLowerInvariant()}.test";
        StubURLProtocol.Register(host, status, body);
        var @base = new Uri(provider is ModelProvider.Gemini or ModelProvider.Anthropic ? $"https://{host}" : $"https://{host}/v1");
        return (new APIKeyVerifier(new() { [provider] = @base }, StubURLProtocol.Session()), host);
    }

    private static string? Header(HttpRequestMessage? request, string name) =>
        request is not null && request.Headers.TryGetValues(name, out var values) ? values.Single() : null;

    [Fact]
    public async Task GeminiChecksAModelListingWithItsHeader()
    {
        var (verifier, host) = Verifier(ModelProvider.Gemini, 200, """{"models": []}""");
        Assert.Equal(new ClaudeKeyVerifier.Result.Valid(), await verifier.Verify("g-good", APIKeyAccount.Gemini));
        var request = StubURLProtocol.LastRequest(host);
        Assert.Equal("/v1beta/models", request?.RequestUri?.AbsolutePath);
        Assert.Equal("?pageSize=1", request?.RequestUri?.Query);
        Assert.Equal("g-good", Header(request, "x-goog-api-key"));
    }

    /// Gemini answers a bad key with 400 INVALID_ARGUMENT, not 401.
    [Fact]
    public async Task ABadGeminiKeyIsRejectedThoughItIsA400()
    {
        const string body = """{"error":{"code":400,"message":"API key not valid. Please pass a valid API key.","status":"INVALID_ARGUMENT"}}""";
        var (verifier, _) = Verifier(ModelProvider.Gemini, 400, body);
        var result = await verifier.Verify("g-bad-secret", APIKeyAccount.Gemini);
        Assert.Equal(new ClaudeKeyVerifier.Result.Rejected(400, "API key not valid. Please pass a valid API key."), result);
        Assert.DoesNotContain("g-bad-secret", result.ToString());
    }

    [Fact]
    public async Task OpenAIAndGroqUseABearerModelListing()
    {
        foreach (var provider in new[] { ModelProvider.OpenAI, ModelProvider.Groq })
        {
            var (verifier, host) = Verifier(provider, 401, """{"error":{"message":"Incorrect API key provided."}}""");
            Assert.Equal(new ClaudeKeyVerifier.Result.Rejected(401, "Incorrect API key provided."), await verifier.Verify("sk-x", provider.KeyAccount!.Value));
            Assert.Equal("/v1/models", StubURLProtocol.LastRequest(host)?.RequestUri?.AbsolutePath);
            Assert.Equal("Bearer sk-x", Header(StubURLProtocol.LastRequest(host), "authorization"));
        }
    }

    /// OpenRouter's model list is public, so only its key endpoint proves a key works.
    [Fact]
    public async Task OpenRouterChecksTheKeyEndpoint()
    {
        var (verifier, host) = Verifier(ModelProvider.OpenRouter, 200, """{"data": {"limit": null}}""");
        Assert.Equal(new ClaudeKeyVerifier.Result.Valid(), await verifier.Verify("or-x", APIKeyAccount.OpenRouter));
        Assert.Equal("/v1/key", StubURLProtocol.LastRequest(host)?.RequestUri?.AbsolutePath);
    }

    [Fact]
    public async Task AServerIsCheckedAtItsOwnAddress()
    {
        var (verifier, host) = Verifier(ModelProvider.Custom, 200, """{"data": [{"id": "qwen3-4b"}]}""");
        Assert.Equal(new ClaudeKeyVerifier.Result.Valid(), await verifier.CheckServer(new Uri($"https://{host}/v1"), null));
        Assert.Equal("/v1/models", StubURLProtocol.LastRequest(host)?.RequestUri?.AbsolutePath);
        Assert.Null(Header(StubURLProtocol.LastRequest(host), "authorization"));
        Assert.False(APIKeyVerifier.CanVerify(APIKeyAccount.Custom)); // a custom key is checked with its server
        Assert.True(APIKeyVerifier.CanVerify(APIKeyAccount.Gemini));
    }

    [Fact]
    public void EveryProviderKeyHasItsOwnItemAndVariable()
    {
        var accounts = Enum.GetValues<ModelProvider>().Select(p => p.KeyAccount).OfType<APIKeyAccount>().ToList();
        Assert.Equal(accounts.Count, accounts.ToHashSet().Count);
        Assert.Equal(Enum.GetValues<APIKeyAccount>().Length, Enum.GetValues<APIKeyAccount>().Select(a => a.EnvironmentVariable).ToHashSet().Count);
        var keys = new APIKeyStore(new InMemorySecretBackend(), new Dictionary<string, string> { ["GEMINI_API_KEY"] = "from-env" });
        Assert.Equal("from-env", keys.Key(APIKeyAccount.Gemini));
        Assert.Null(keys.Key(APIKeyAccount.OpenAI));
    }
}
