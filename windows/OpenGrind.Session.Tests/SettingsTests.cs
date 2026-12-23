using System.Text;
using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

public class SettingsTests
{
    internal static OpenGrindSettings Decode(string json) => SettingsStore.Decode(Encoding.UTF8.GetBytes(json));

    internal static byte[] Bytes(JSONValue value) => JsonSerializer.SerializeToUtf8Bytes(value, CoreJson.Default.JSONValue);

    [Fact]
    public void AServerAddressNeedsAWebSchemeAndAHost()
    {
        static CommunitySettings Community(string text) => new() { ServerURL = text };
        Assert.True(Community("").ApiOverride is null && Community("").ServerURLIsUsable, "empty means this build's own");
        Assert.Equal("https://example.test/api", Community(" https://example.test/api ").ApiOverride?.AbsoluteUri);
        Assert.NotNull(Community("http://127.0.0.1:8787").ApiOverride);
        Assert.NotNull(Community("HTTPS://example.test").ApiOverride);
        foreach (var typo in new[] { "ftp://example.test", "https:", "https://", "example.test", "not a url" })
        {
            Assert.Null(Community(typo).ApiOverride);
            Assert.False(Community(typo).ServerURLIsUsable, typo);
            Assert.Equal(ServerFile.DefaultBaseURL, Community(typo).ResolvedServerURL);
        }
    }

    [Fact]
    public void DefaultsFollowTheDecisionRecords()
    {
        var settings = new OpenGrindSettings();
        Assert.Equal(OpenGrindSettings.CurrentVersion, settings.Version);
        Assert.All(Enum.GetValues<ModelRole>(), role => Assert.Equal(ModelProvider.Anthropic, settings.Models[role].Provider));
        Assert.Equal(new RoleModel("claude-haiku-5-5", Effort.Low), settings.Models.Talker);
        Assert.Equal(new RoleModel("claude-sonnet-5-5", Effort.Medium), settings.Models.Thinker);
        Assert.Equal("claude-opus-5-5", settings.Models.Report.Model);
        Assert.Equal(VoiceEngine.Pocket, settings.Voice.Engine);
        Assert.Null(settings.Voice.Voice);
        Assert.Equal(TurnTakingSensitivity.Balanced, settings.TurnTaking);
        Assert.Equal(EditorTheme.System, settings.Editor.Theme);
        Assert.Equal(15, settings.Editor.FontSize); // the design's 15 pt
        Assert.False(settings.Editor.VimMode);
        Assert.False(settings.Editor.Autocomplete, "Autocomplete is off until it is turned on");
        Assert.False(settings.Debug.ShowDrawer);
        Assert.False(settings.Debug.KeepRecordings);
        Assert.False(DebugSettings.RecordingIsImplemented, "nothing records yet; the toggle mustn't pretend");
        Assert.Equal(45, settings.Interview.DurationMinutes);
        Assert.Equal([APIKeyAccount.Anthropic], settings.RequiredKeys);
    }

    [Fact]
    public void RoundTripsThroughTheFile()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(new OpenGrindPaths(temp.Url));
        Assert.Equivalent(new OpenGrindSettings(), store.Load(), strict: true); // no file yet means defaults

        var settings = new OpenGrindSettings();
        settings.Provider.LocalBaseURL = "http://127.0.0.1:1234/v1";
        settings.Models.Choose(new RoleModel("qwen3-4b", Effort.Low, ModelProvider.Custom), ModelRole.Talker);
        settings.Models.Thinker = new RoleModel("gemini-3.8-flash", Effort.High, ModelProvider.Gemini);
        settings.Voice = new VoiceSettings { Engine = VoiceEngine.Kokoro, Voice = "af_heart" };
        settings.TurnTaking = TurnTakingSensitivity.Snappy;
        settings.Editor.Theme = EditorTheme.Dark;
        settings.Editor.FontSize = 18;
        settings.Editor.VimMode = true;
        settings.Editor.Autocomplete = true;
        settings.Debug.ShowDrawer = true;
        settings.Debug.KeepRecordings = true;
        settings.Interview.Language = CodeLanguage.Cpp;
        settings.Interview.Mode = IOMode.Text;
        settings.ShowCaptions = false;
        store.Save(settings);

        Assert.True(File.Exists(temp.File("settings.json")));
        Assert.Equivalent(settings, store.Load(), strict: true);
        var text = File.ReadAllText(store.FileURL);
        Assert.Contains("\"version\" : 2", text);
        Assert.Contains("\"talker/anthropic\"", text); // the Claude talker it replaced is remembered
        Assert.Contains("\"turnTaking\" : \"snappy\"", text);
    }

    /// Settings → Models lists every provider for every role, and what a role is set to comes back as it was set after
    /// Settings, or the app, is closed and opened again. Looked at for the Teacher, which was reported to lose an entry.
    [Fact]
    public void EveryRoleKeepsEveryProviderAcrossASaveAndALoad()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(new OpenGrindPaths(temp.Url));
        foreach (var role in Enum.GetValues<ModelRole>())
        {
            foreach (var provider in Enum.GetValues<ModelProvider>())
            {
                var settings = new OpenGrindSettings();
                settings.Models.SwitchProvider(role, provider);
                store.Save(settings);
                var loaded = store.Load();
                Assert.Equivalent(settings, loaded, strict: true);
                Assert.Equal(provider, loaded.Models[role].Provider);
            }
        }
    }

    /// The default font size went from 14 to the design's 15 on 30 Oct. Every saved settings
    /// file has the key (the app saves the whole struct), so it keeps whatever it says.
    [Fact]
    public void ASavedFontSizeOutlivesTheNewDefault()
    {
        Assert.Equal(14, Decode("""{"editor": {"fontSize": 14, "theme": "system"}}""").Editor.FontSize);
        Assert.Equal(15, Decode("""{"editor": {"theme": "dark"}}""").Editor.FontSize);
        var older = JSONValue.Parse(OlderFilesTests.PreSamplingConfig)["settings"]!;
        Assert.Equal(14, SettingsStore.Decode(Bytes(older)).Editor.FontSize); // the first real session's settings
    }

    /// The Autocomplete switch is new: a file without the key has it off, and a file that has it on keeps it.
    [Fact]
    public void AutocompleteIsOffInAFileThatLacksItAndKeepsWhatAFileSays()
    {
        Assert.False(Decode("""{"editor": {"fontSize": 14, "theme": "system", "vimMode": true}}""").Editor.Autocomplete);
        Assert.True(Decode("""{"editor": {"autocomplete": true}}""").Editor.Autocomplete);
        var older = JSONValue.Parse(OlderFilesTests.PreSamplingConfig)["settings"]!;
        Assert.False(SettingsStore.Decode(Bytes(older)).Editor.Autocomplete); // the first real session's settings
    }

    /// The indent size is new: a file without it indents by four, one that says two keeps it, and anything else is four.
    [Fact]
    public void IndentIsFourInAFileThatLacksItAndKeepsTwo()
    {
        Assert.Equal(4, Decode("""{"editor": {"fontSize": 14}}""").Editor.ClampedIndentSize);
        Assert.Equal(2, Decode("""{"editor": {"indentSize": 2}}""").Editor.ClampedIndentSize);
        Assert.Equal(4, Decode("""{"editor": {"indentSize": 3}}""").Editor.ClampedIndentSize);
    }

    /// The speaking speed is new: a file without it speaks at Normal, and a file that has one keeps it.
    [Fact]
    public void SpeakingSpeedIsNormalInAFileThatLacksItAndKeepsWhatAFileSays()
    {
        Assert.Equal(SpeakingSpeed.Normal, Decode("""{"voice": {"engine": "pocket"}}""").SpeakingSpeed);
        Assert.Equal(SpeakingSpeed.Slower, Decode("""{"speakingSpeed": "slower"}""").SpeakingSpeed);
    }

    /// A lesson at speed s: the voice at 0.8·s of its own pace, 0.4/s s between sentences; the interview setting plays no part. An
    /// interview or help speaks at the setting's speed with no added pause.
    [Fact]
    public void ALessonsPaceScalesWithItsSpeedAndAnInterviewFollowsTheSetting()
    {
        Assert.Equal(new SpeakingPace(1, 0.32), SpeakingPace.Lesson(1));
        Assert.Equal(new SpeakingPace(2, 0.16), SpeakingPace.Lesson(2));
        Assert.Equal(0.75, SpeakingPace.Lesson(0.75).Rate);
        var settings = new OpenGrindSettings { SpeakingSpeed = SpeakingSpeed.Faster, LessonSpeed = 1.5 };
        Assert.Equal(SpeakingPace.Lesson(1.5), SpeakingPace.Of(settings, SessionPurpose.Learn));
        Assert.Equal(new SpeakingPace(1.15), SpeakingPace.Of(settings, SessionPurpose.Interview));
        Assert.Equal(new SpeakingPace(1.15), SpeakingPace.Of(settings, SessionPurpose.Help));
    }

    /// The slider's range and steps, and the keys' quarters either way, stopping at the ends; anything else in a file is taken to the
    /// nearest step within the range.
    [Fact]
    public void TheLessonSpeedSteps()
    {
        Assert.Equal(1.25, LessonSpeed.Faster(1));
        Assert.Equal(1.5, LessonSpeed.Faster(1.3));
        Assert.Equal(2, LessonSpeed.Faster(1.95));
        Assert.Equal(2, LessonSpeed.Faster(2));
        Assert.Equal(0.75, LessonSpeed.Slower(1));
        Assert.Equal(1.25, LessonSpeed.Slower(1.3));
        Assert.Equal(0.75, LessonSpeed.Slower(0.8));
        Assert.Equal(0.75, LessonSpeed.Slower(0.75));
        Assert.Equal(1.3, LessonSpeed.Nearest(1.3));
        Assert.Equal(1.1, LessonSpeed.Nearest(1.12));
        Assert.Equal(1.15, LessonSpeed.Nearest(1.15));
        Assert.Equal(2, LessonSpeed.Nearest(9));
        Assert.Equal(0.75, LessonSpeed.Nearest(0.1));
        Assert.Equal(1, LessonSpeed.Nearest(double.NaN));
        Assert.Equal(["0.75×", "1×", "1.15×", "1.5×", "2×"], new[] { 0.75, 1, 1.15, 1.5, 2 }.Select(LessonSpeed.Label));
    }

    /// The lesson speed is kept in the settings file: a file without it starts lessons at 1×.
    [Fact]
    public void TheLessonSpeedIsKeptAndAFileWithoutItIsAt1x()
    {
        Assert.Equal(1, Decode("""{"voice": {"engine": "pocket"}}""").LessonSpeed);
        Assert.Equal(1.5, Decode("""{"lessonSpeed": 1.5}""").LessonSpeed);
    }

    /// The app is light until you choose, and a file that names an appearance keeps it, the system's included;
    /// the editor's `system` theme means "match the app" and resolves to the app's appearance.
    [Fact]
    public void AppearanceDefaultsToLightAndTheEditorMatchesTheApp()
    {
        Assert.Equal(AppAppearance.Light, new OpenGrindSettings().Appearance);
        Assert.Equal(AppAppearance.Light, Decode("""{"editor": {"theme": "system"}}""").Appearance);
        Assert.Equal(AppAppearance.System, Decode("""{"appearance": "system"}""").Appearance);
        Assert.Equal(AppAppearance.Dark, Decode("""{"appearance": "dark"}""").Appearance);

        Assert.Equal(EditorTheme.Dark, EditorTheme.System.Resolved(appIsDark: true));
        Assert.Equal(EditorTheme.Light, EditorTheme.System.Resolved(appIsDark: false));
        Assert.Equal(EditorTheme.Light, EditorTheme.Light.Resolved(appIsDark: true)); // a pinned theme stays pinned
        Assert.Equal(EditorTheme.Dark, EditorTheme.Dark.Resolved(appIsDark: false));
    }

    /// The colour theme arrived on 27 Nov: older files have neither key and get
    /// no choice (the theme file's default, Indigo) with the icon following it; a saved choice is kept.
    [Fact]
    public void AFileFromBeforeColourThemesGetsTheDefaultAndAMatchingIcon()
    {
        var old = Decode("""{"appearance": "dark", "editor": {"theme": "system"}}""");
        Assert.Empty(old.Accent); // no choice: the app reads it as the theme file's default
        Assert.True(old.AppIconMatchesAccent);
        Assert.Equal(AppAppearance.Dark, old.Appearance); // the rest of the file still reads
        var chosen = Decode("""{"accent": "teal", "appIconMatchesAccent": false}""");
        Assert.Equal("teal", chosen.Accent);
        Assert.False(chosen.AppIconMatchesAccent);
    }

    /// Reduce animations arrived on 10 Dec: an older file has no choice, so the machine decides; a saved choice wins on any machine.
    [Fact]
    public void ReduceAnimationsFollowsTheMachineUntilChosen()
    {
        var old = Decode("""{"appearance": "dark"}""");
        Assert.Null(old.ReduceAnimations);
        Assert.True(old.ReducesAnimations(lowEnd: true));
        Assert.False(old.ReducesAnimations(lowEnd: false));
        var on = Decode("""{"reduceAnimations": true}""");
        Assert.True(on.ReducesAnimations(lowEnd: false));
        var off = Decode("""{"reduceAnimations": false}""");
        Assert.False(off.ReducesAnimations(lowEnd: true));
        Assert.DoesNotContain("reduceAnimations", System.Text.Encoding.UTF8.GetString(SettingsStore.Encode(old)));
    }

    [Fact]
    public void ALowEndMachineHasFourCoresOrUnderSixGigabytes()
    {
        const ulong gb = 1UL << 30;
        Assert.True(LowEndMachine.IsLowEnd(processors: 4, memoryBytes: 16 * gb));
        Assert.True(LowEndMachine.IsLowEnd(processors: 8, memoryBytes: 4 * gb));
        Assert.False(LowEndMachine.IsLowEnd(processors: 8, memoryBytes: 8 * gb));
        Assert.False(LowEndMachine.IsLowEnd(processors: 6, memoryBytes: 0), "memory unknown: the cores decide");
    }

    [Fact]
    public void MissingKeysAtAnyDepthKeepTheirDefaults()
    {
        var settings = Decode("""{"turnTaking": "patient", "models": {"talker": {"model": "claude-haiku-5-5-20261015"}}, "future": 3}""");
        Assert.Equal(TurnTakingSensitivity.Patient, settings.TurnTaking);
        Assert.Equal("claude-haiku-5-5-20261015", settings.Models.Talker.Model);
        Assert.Equal(Effort.Low, settings.Models.Talker.Effort); // a missing nested field keeps its default
        Assert.Equal(new ModelSettings().Thinker, settings.Models.Thinker);
        Assert.Equal(new VoiceSettings(), settings.Voice);
        Assert.Equal(OpenGrindSettings.CurrentVersion, settings.Version);
    }

    [Fact]
    public void AFileFromBeforeLocalSamplingGetsTheDefaults()
    {
        // A version-1 file as the first release wrote it: no localSampling, no localSchemaInPrompt.
        var settings = Decode("""
            {"version": 1, "provider": {"kind": "localOpenAICompatible", "localBaseURL": "http://127.0.0.1:8091/v1",
             "localModel": "mlx-community/Qwen3-4B-Instruct-2507-4bit", "localRoles": ["talker"]}}
            """);
        Assert.Equal(new RoleModel("mlx-community/Qwen3-4B-Instruct-2507-4bit", Effort.Low, ModelProvider.Custom), settings.Models.Talker);
        Assert.Equal("http://127.0.0.1:8091/v1", settings.Provider.LocalServerURL?.AbsoluteUri);
        Assert.Equal(new LocalSampling(), settings.Provider.LocalSampling);
        Assert.Equal(LLM.OpenAICompatibleClient.Sampling.Qwen3Instruct, settings.Provider.LocalSampling.ClientSampling);
        Assert.True(settings.Provider.LocalSchemaInPrompt);
    }

    [Fact]
    public void ASamplingFieldSwitchedOffStaysOff()
    {
        // A missing key takes its default on load, so "send nothing" has to be an explicit null.
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(new OpenGrindPaths(temp.Url));
        var settings = new OpenGrindSettings();
        settings.Provider.LocalSampling.TopK = null;
        settings.Provider.LocalSampling.Temperature = 0.6;
        settings.Provider.LocalSchemaInPrompt = false;
        store.Save(settings);
        var text = File.ReadAllText(store.FileURL);
        Assert.Contains("\"topK\" : null", text);
        var loaded = store.Load();
        Assert.Equal(new LocalSampling(temperature: 0.6, topP: 0.8, topK: null), loaded.Provider.LocalSampling);
        Assert.False(loaded.Provider.LocalSchemaInPrompt);
        Assert.Equivalent(settings, loaded, strict: true);
    }

    [Fact]
    public void AWrongTypeIsReportedWithItsPath()
    {
        using var temp = new TemporaryDirectory();
        var store = SettingsStore.Of(temp.File("settings.json"));
        File.WriteAllText(store.FileURL, """{"editor": {"fontSize": "big"}}""");
        var error = Assert.Throws<SettingsStore.LoadError.Corrupt>(() => store.Load());
        Assert.StartsWith("editor.fontSize:", error.Reason);
    }

    [Fact]
    public void ACorruptFileIsSetAsideAndDefaultsAreUsed()
    {
        using var temp = new TemporaryDirectory();
        var store = SettingsStore.Of(temp.File("settings.json"));
        File.WriteAllText(store.FileURL, "{ not json");
        Assert.ThrowsAny<SettingsStore.LoadError>(() => store.Load());

        var (settings, problem) = store.LoadOrDefaults();
        Assert.Equivalent(new OpenGrindSettings(), settings, strict: true);
        Assert.Contains("settings.corrupt-", problem);
        Assert.False(File.Exists(store.FileURL));
        Assert.Contains(Directory.GetFiles(temp.Url), f => Path.GetFileName(f).StartsWith("settings.corrupt-", StringComparison.Ordinal));
    }

    [Fact]
    public void FontSizeIsClampedForTheEditor()
    {
        var editor = new EditorSettings { FontSize = 80 };
        Assert.Equal(36, editor.ClampedFontSize);
        editor.FontSize = 2;
        Assert.Equal(9, editor.ClampedFontSize);
    }

    [Fact]
    public void EachRolesProviderDecidesWhichKeysAreNeeded()
    {
        var settings = new OpenGrindSettings();
        Assert.Equal([APIKeyAccount.Anthropic], settings.RequiredKeys);
        foreach (var role in Enum.GetValues<ModelRole>()) settings.Models.SwitchProvider(role, ModelProvider.Ollama);
        Assert.Empty(settings.RequiredKeys); // every role on a server you run
        settings.Models.SwitchProvider(ModelRole.Thinker, ModelProvider.Gemini);
        settings.Models.SwitchProvider(ModelRole.Report, ModelProvider.OpenAI);
        Assert.Equal([APIKeyAccount.Gemini, APIKeyAccount.OpenAI], settings.RequiredKeys);
        settings.Models.SwitchProvider(ModelRole.Talker, ModelProvider.Custom);
        Assert.Equal([APIKeyAccount.Gemini, APIKeyAccount.OpenAI], settings.RequiredKeys); // a custom server's key is optional

        var provider = new ProviderSettings();
        Assert.Equal("http://127.0.0.1:11434/v1", provider.BaseURL(ModelProvider.Ollama)?.AbsoluteUri);
        Assert.Equal("http://127.0.0.1:1234/v1", provider.BaseURL(ModelProvider.LmStudio)?.AbsoluteUri);
        Assert.Equal("https://api.groq.com/openai/v1", provider.BaseURL(ModelProvider.Groq)?.AbsoluteUri);
        provider.LocalBaseURL = "not a url";
        Assert.Null(provider.LocalServerURL);
        provider.LocalBaseURL = " http://127.0.0.1:8080/v1 ";
        Assert.Equal("http://127.0.0.1:8080/v1", provider.LocalServerURL?.AbsoluteUri);
    }
}

public class EngineSettingsMappingTests
{
    [Fact]
    public void BalancedIsExactlyTheBehaviourSpec()
    {
        var engine = new OpenGrindSettings().EngineSettings();
        var spec = new TurnPolicy();
        Assert.Equal(spec, engine.TurnPolicy);
        Assert.Equal(0.2, engine.TurnPolicy.HighScoreSilence);
        Assert.Equal(0.7, engine.TurnPolicy.MidScoreSilence);
        Assert.Equal(1.6, engine.TurnPolicy.LowScoreSilence);
        Assert.Equal(2.5, engine.TurnPolicy.LowScoreSilenceThinkingAloud);
        Assert.Equal(0.8, engine.TurnPolicy.ContinuationPenalty);
        Assert.Equal(12, engine.TurnPolicy.MidThoughtSilence);
        Assert.Equal(0.6, engine.TurnPolicy.SpeculativeScore);
    }

    [Fact]
    public void ModelsAndEffortsComeFromSettings()
    {
        var settings = new OpenGrindSettings();
        settings.Models.Talker = new RoleModel("claude-haiku-5-5", Effort.Medium);
        settings.Models.Thinker = new RoleModel("claude-opus-5-5", Effort.High);
        var engine = settings.EngineSettings();
        Assert.Equal("claude-haiku-5-5", engine.TalkerModel);
        Assert.Equal(Effort.Medium, engine.TalkerEffort);
        Assert.Equal(ThinkingMode.Disabled, engine.TalkerThinking);
        Assert.Equal("claude-opus-5-5", engine.ThinkerModel);
        Assert.Equal(Effort.High, engine.ThinkerEffort);
        Assert.Equal(ThinkingMode.Adaptive, engine.ThinkerThinking);
    }

    [Fact]
    public void DrawerFollowsTheThinkerUntilGivenItsOwn()
    {
        var settings = new OpenGrindSettings();
        settings.Models.Thinker = new RoleModel("claude-opus-5-5", Effort.High);
        Assert.Null(settings.Models.Drawer);
        Assert.Equal(settings.Models.Thinker, settings.Models.DrawerChoice);
        var engine = settings.EngineSettings();
        Assert.Null(engine.DrawerModel);
        Assert.Equal("claude-opus-5-5", engine.DrawerModelInUse);
        Assert.Equal(Effort.High, engine.DrawerEffortInUse);
        // What --drawer-model does: the drawer keeps the thinker's provider and effort, with its own model.
        settings.Models.SetDrawer(model: "claude-sonnet-5-5");
        Assert.Equal(new RoleModel("claude-sonnet-5-5", Effort.High), settings.Models.Drawer);
        Assert.Equal("claude-opus-5-5", settings.Models.Thinker.Model);
        engine = settings.EngineSettings();
        Assert.Equal("claude-sonnet-5-5", engine.DrawerModelInUse);
        Assert.Equal("claude-opus-5-5", engine.ThinkerModel);
        // A file written before the drawer existed reads with none.
        var old = Backfill.Decode<OpenGrindSettings>(new JSONValue.Object(new() { ["models"] = new JSONValue.Object([]) }));
        Assert.Null(old.Models.Drawer);
    }

    [Fact]
    public void TalkerEffortIsClampedToWhatThinkingOffAllows()
    {
        var settings = new OpenGrindSettings();
        settings.Models.Talker = new RoleModel("claude-haiku-5-5", Effort.Max);
        Assert.Equal(Effort.High, settings.EngineSettings().TalkerEffort); // Haiku 5.5 rejects thinking off above high
        settings.Models.Talker = new RoleModel("some-local-model", Effort.Max);
        Assert.Equal(Effort.Max, settings.EngineSettings().TalkerEffort); // unknown models pass through
        var @base = new EngineSettings { TalkerThinking = ThinkingMode.Adaptive };
        settings.Models.Talker = new RoleModel("claude-haiku-5-5", Effort.Max);
        Assert.Equal(Effort.Max, settings.EngineSettings(@base).TalkerEffort); // only thinking-off is limited
    }

    /// Opus 5.5 can't turn thinking off, and its thinking counts toward max_tokens: with the
    /// talker's 250 the turn could end before any text, which the engine hears as [WAIT].
    [Fact]
    public void ATalkerThatThinksGetsRoomToThink()
    {
        var settings = new OpenGrindSettings();
        Assert.Equal(250, settings.EngineSettings().TalkerMaxTokens); // Haiku with thinking off: one spoken line
        settings.Models.Talker = new RoleModel("claude-opus-5-5", Effort.Low);
        Assert.Equal(16_000, settings.EngineSettings().TalkerMaxTokens);
        settings.Models.Talker.Effort = Effort.Max;
        Assert.Equal(64_000, settings.EngineSettings().TalkerMaxTokens); // the API guide's minimum at xhigh and max
        Assert.Equal(Effort.Max, settings.EngineSettings().TalkerEffort); // the effort is the user's to choose

        var @base = new EngineSettings { TalkerThinking = ThinkingMode.Adaptive };
        settings.Models.Talker = new RoleModel("claude-haiku-5-5", Effort.Low);
        Assert.Equal(16_000, settings.EngineSettings(@base).TalkerMaxTokens); // any talker asked to think

        settings.Models.Talker = new RoleModel("qwen3-4b", Effort.Low, ModelProvider.Custom);
        Assert.Equal(250, settings.EngineSettings().TalkerMaxTokens); // nothing switches a local server's thinking on or off
    }

    /// Reasoning counts toward the output limit on every provider, so a talker that can't turn
    /// it off gets the same room as Opus; one that can keeps the line-sized cap.
    [Fact]
    public void OtherProvidersTalkersGetRoomWhenTheyCantStopReasoning()
    {
        var settings = new OpenGrindSettings();
        (RoleModel, int)[] cases =
        [
            (new RoleModel("gemini-3.5-flash-lite", Effort.Low, ModelProvider.Gemini), 16_000),  // minimal isn't off
            (new RoleModel("gemini-2.5-flash", Effort.Low, ModelProvider.Gemini), 250),  // budget 0 is off
            (new RoleModel("gpt-6.1-terra", Effort.Low, ModelProvider.OpenAI), 250),  // none
            (new RoleModel("gpt-6.1-sol", Effort.Low, ModelProvider.OpenAI), 16_000),
            (new RoleModel("openai/gpt-oss-20b", Effort.Low, ModelProvider.Groq), 16_000),
            (new RoleModel("qwen/qwen3.8-27b", Effort.Low, ModelProvider.Groq), 250),
            (new RoleModel("llama-3.3-70b-versatile", Effort.Low, ModelProvider.Groq), 250),
            (new RoleModel("anthropic/claude-haiku-5.5", Effort.Low, ModelProvider.OpenRouter), 250),
        ];
        foreach (var (talker, cap) in cases)
        {
            settings.Models.Talker = talker;
            Assert.Equal(cap, settings.EngineSettings().TalkerMaxTokens);
            Assert.Equal(Effort.Low, settings.EngineSettings().TalkerEffort); // only Claude's effort is clamped
        }
    }

    /// The thinker always reasons, and the drawer asks for thinking off, which Opus 5.5 can't do: 2,400 tokens of drawing would be
    /// spent thinking (27 Nov audit of every call's output limit).
    [Fact]
    public void TheThinkerAndTheDrawerGetRoomWhenTheirThinkingCountsAgainstTheLimit()
    {
        var settings = new OpenGrindSettings();
        Assert.Equal(16_000, settings.EngineSettings().ThinkerMaxTokens); // Sonnet, adaptive: room for the thinking and the notebook
        Assert.Equal(2_400, settings.EngineSettings().Drawer.MaxTokens); // Sonnet 5.5's thinking is between tools only
        settings.Models.Thinker = new RoleModel("claude-opus-5-5", Effort.Max);
        Assert.Equal(64_000, settings.EngineSettings().ThinkerMaxTokens);
        Assert.Equal(16_000, settings.EngineSettings().Drawer.MaxTokens); // the drawer rides on the thinker's model
        Assert.Null(settings.EngineSettings().RepairMaxTokens); // a talker that turns thinking off: the repair keeps its one-tag cap
        settings.Models.Talker = new RoleModel("claude-opus-5-5", Effort.Low);
        Assert.Equal(16_000, settings.EngineSettings().RepairMaxTokens); // a talker that reasons anyway
        settings.Models.Talker = new RoleModel("claude-haiku-5-5", Effort.Low);
        settings.Models.Drawer = new RoleModel("claude-haiku-5-5", Effort.Low);
        Assert.Equal(2_400, settings.EngineSettings().Drawer.MaxTokens); // a drawer model that can turn thinking off keeps the small cap
        settings.Models.Thinker = new RoleModel("qwen3-4b", Effort.Low, ModelProvider.Custom);
        settings.Models.Drawer = null;
        Assert.Equal(8_000, settings.EngineSettings().ThinkerMaxTokens); // a server of your own: nothing is sent to turn thinking on
    }

    [Fact]
    public void TheReportHasRoomToThinkOnClaudeAndALimitLocally()
    {
        var settings = new OpenGrindSettings();
        Assert.Equal(64_000, settings.ReportGenerator().MaxTokens);
        settings.Models.Report = new RoleModel("qwen3-30b", Effort.High, ModelProvider.LmStudio);
        Assert.Equal(16_000, settings.ReportGenerator().MaxTokens);
        settings.Models.Talker = new RoleModel("qwen3-4b", Effort.Low, ModelProvider.Custom);
        settings.Models.Report = new RoleModel("gemini-4-argon", Effort.High, ModelProvider.Gemini);
        Assert.Equal(64_000, settings.ReportGenerator().MaxTokens); // a cloud report keeps room to think
    }

    [Fact]
    public void OtherEngineSettingsComeFromTheBase()
    {
        var @base = new EngineSettings();
        @base.Silence.CodingNudgeAfter = 99;
        @base.ThinkerSchedule.Enabled = false;
        var settings = new OpenGrindSettings { TurnTaking = TurnTakingSensitivity.Snappy };
        var engine = settings.EngineSettings(@base);
        Assert.Equal(99, engine.Silence.CodingNudgeAfter);
        Assert.False(engine.ThinkerSchedule.Enabled);
        Assert.Equal(new BargeInPolicy(), engine.BargeIn); // barge-in isn't part of turn-taking sensitivity
    }

    [Fact]
    public void EveryThresholdMovesMonotonicallyFromPatientToSnappy()
    {
        var steps = Enum.GetValues<TurnTakingSensitivity>().Select(s => s.Thresholds).ToList();
        foreach (var (slower, faster) in steps.Zip(steps.Skip(1)))
        {
            Assert.True(slower.HighScoreSilence >= faster.HighScoreSilence);
            Assert.True(slower.MidScoreSilence > faster.MidScoreSilence);
            Assert.True(slower.LowScoreSilence > faster.LowScoreSilence);
            Assert.True(slower.LowScoreSilenceThinkingAloud > faster.LowScoreSilenceThinkingAloud);
            Assert.True(slower.ContinuationPenalty > faster.ContinuationPenalty);
            Assert.True(slower.MidThoughtSilence > faster.MidThoughtSilence);
            Assert.True(slower.SpeculativeScore > faster.SpeculativeScore);
        }
        foreach (var t in steps)
        {
            Assert.True(t.HighScoreSilence >= 0.2, "below the ears' 200 ms pause debounce nothing changes");
            Assert.True(t.HighScoreSilence < t.MidScoreSilence);
            Assert.True(t.MidScoreSilence < t.LowScoreSilence);
            Assert.True(t.LowScoreSilence < t.LowScoreSilenceThinkingAloud);
        }
    }

    [Fact]
    public void ApplyingASensitivityLeavesWordListsAndScoreBandsAlone()
    {
        var policy = new TurnPolicy();
        TurnTakingSensitivity.Patient.Apply(ref policy);
        Assert.Equal(0.85, policy.HighScore);
        Assert.Equal(0.5, policy.MidScore);
        Assert.True(policy.ContinuationWords.SetEquals(TurnPolicy.DefaultContinuationWords));
        Assert.True(policy.ThinkingAloudPhases.SetEquals([Phase.Coding, Phase.Testing]));
        Assert.Equal(0.4, policy.HighScoreSilence);
        Assert.Equal(2.2, policy.LowScoreSilence);
        // A low-score pause in discussion: 1.6 s balanced, 2.2 s patient, 1.1 s snappy.
        var snappy = new TurnPolicy();
        TurnTakingSensitivity.Snappy.Apply(ref snappy);
        Assert.Equal(1.1, snappy.RequiredSilence(0.2, "I would sort it", Phase.Approach));
        Assert.Equal(2.2, policy.RequiredSilence(0.2, "I would sort it", Phase.Approach));
    }
}
