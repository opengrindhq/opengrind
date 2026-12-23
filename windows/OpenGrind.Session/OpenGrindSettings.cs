// The settings are class records: a change made through a nested setting (`settings.Models.Choose(...)`,
// `settings.Editor.FontSize = 18`) changes that object in place, as a Swift `var` would. A copy that must not see later changes
// is `settings.Copy()`.
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session;

/// The five jobs a language model does in OpenGrind.
[JsonConverter(typeof(RawEnum<ModelRole>))]
public enum ModelRole
{
    /// Every spoken line (Claude Haiku 5.5, thinking off).
    Talker,
    /// Background notebook and playbook (Claude Sonnet 5.5).
    Thinker,
    /// The post-interview report (Claude Opus 5.5), and Learn's summary.
    Report,
    /// Every line Learn's mentor says: the talker of a Learn session (Claude Sonnet 5.5, thinking
    /// off). An interview never uses it.
    Teacher,
    /// The Codebase room's assistant, in its With AI formats only: the talker's fast model by default. Its strong
    /// model on request is the thinker's, so it needs no second role.
    Assistant,
}

public static class ModelRoleExtensions
{
    extension(ModelRole)
    {
        /// The role whose model speaks in a session of `purpose`: the talker in an interview, the
        /// teacher in Learn. A Learn session runs its teacher in the talker's place, so the engine,
        /// the cache keeper and the failure handling all say "talker"; this maps them back.
        public static ModelRole Voice(SessionPurpose purpose) => purpose == SessionPurpose.Interview ? ModelRole.Talker : ModelRole.Teacher;
    }

    extension(ModelRole role)
    {
        public string Id => RawEnum.Of(role);
        public string DisplayName => role switch
        {
            ModelRole.Talker => "Talker",
            ModelRole.Thinker => "Thinker",
            ModelRole.Report => "Report",
            ModelRole.Teacher => "Teacher",
            ModelRole.Assistant => "Assistant",
            _ => throw new ArgumentOutOfRangeException(nameof(role)),
        };
    }
}

/// Everything the user can set in Settings, persisted as `settings.json`.
///
/// Read leniently wherever it was saved (`settings.json`, and each session's `config.json`): a
/// key missing from the file takes its default, at any depth, so a file written by an older
/// version still loads and new settings appear with their defaults (`Backfill`). Decoding one
/// with a plain deserializer is strict and fails on an older file. `version` is for
/// migrations that need more than that.
public sealed partial record OpenGrindSettings
{
    /// The settings format this build writes.
    /// Version 2 (30 Oct 2026) moved the provider from one setting for every role into each
    /// role (`RoleModel.provider`); `SettingsMigration` reads version 1 files.
    public const int CurrentVersion = 2;

    public int Version { get; set; } = CurrentVersion;
    /// Addresses of the servers you run (Ollama, LM Studio, a custom URL) and how they are
    /// sampled. Which provider answers each role is in `models`.
    public ProviderSettings Provider { get; set; } = new();
    /// Provider, model id and effort per role.
    public ModelSettings Models { get; set; } = new();
    /// The interviewer's voice.
    public VoiceSettings Voice { get; set; } = new();
    /// Voices cloned from a recording, oldest first. One is chosen through `voice`
    /// (`VoiceSettings.clone(_:)`).
    public List<ClonedVoice> ClonedVoices { get; set; } = [];
    /// How fast the interviewer speaks, whichever voice it is. Lessons don't use it.
    public SpeakingSpeed SpeakingSpeed { get; set; } = SpeakingSpeed.Normal;
    /// The lesson speed last chosen in a Learn room (`LessonSpeed`): the next lesson starts at it.
    public double LessonSpeed { get; set; } = 1.0;
    /// Patient ↔ snappy; see `TurnTakingSensitivity`.
    public TurnTakingSensitivity TurnTaking { get; set; } = TurnTakingSensitivity.Balanced;
    /// The candidate's side: the recogniser's dictionary.
    public RecognitionSettings Recognition { get; set; } = new();
    /// How hard the ears listen, and push-to-talk.
    public HearingSettings Hearing { get; set; } = new();
    /// What the setup screen starts with.
    public InterviewDefaults Interview { get; set; } = new();
    /// What you are preparing for, from the first screen or Home's Change: which tabs Home has, which lists come first, and the role and
    /// level a company's page opens at.
    public Preparing Preparing { get; set; } = new();
    /// Whether the report is written when an interview ends (Settings → Interview).
    public ReportPolicy ReportAfterInterview { get; set; } = ReportPolicy.Ask;
    /// Light, dark, or the system's, for the whole app (the editor follows unless pinned). Light until you choose: long explanations
    /// read best on it. A saved file keeps what it says.
    public AppAppearance Appearance { get; set; } = AppAppearance.Light;
    /// The colour theme's id (Settings → Appearance → Colour). The app's
    /// `Resources/Themes/themes.json` lists them; empty (nothing chosen yet) or an id it no longer
    /// lists reads as that file's default, so no theme is named here.
    public string Accent { get; set; } = "";
    /// Whether the app icon in the taskbar and the app switcher takes the colour theme's.
    public bool AppIconMatchesAccent { get; set; } = true;
    public EditorSettings Editor { get; set; } = new();
    /// Interviewer captions in the interview room (on by default; docs/mac/ui.md).
    public bool ShowCaptions { get; set; } = true;
    /// Settings → Appearance → Reduce animations: Home's drawings and the app's other decoration stay still. Null until you choose, and
    /// then it is on only on a low-end machine (`LowEndMachine`). The system's own Reduce Motion stills them either way.
    public bool? ReduceAnimations { get; set; }
    public DebugSettings Debug { get; set; } = new();
    /// Where the catalog is read from and where posts go.
    public CommunitySettings Community { get; set; } = new();
    public OpenGrindSettings() { }

    /// A copy that shares nothing with this one, as a Swift value copy (written and read back).
    public OpenGrindSettings Copy() =>
        JsonSerializer.Deserialize(JsonSerializer.SerializeToUtf8Bytes(this, SessionJson.Default.OpenGrindSettings), SessionJson.Default.OpenGrindSettings)!;

    /// Whether the decoration stays still: your choice in Settings, else whether the machine is `lowEnd`.
    public bool ReducesAnimations(bool lowEnd) => ReduceAnimations ?? lowEnd;

    /// The engine's settings for an interview: models and efforts from `models`, end-of-turn
    /// thresholds from `turnTaking`, everything else from `base` (the defaults when null).
    ///
    /// The talker runs with thinking off, and Claude rejects thinking-off above
    /// a per-model effort (`high` on Haiku 5.5 and Sonnet 5.5), which would fail every talker
    /// turn; the effort is clamped to what the model accepts.
    ///
    /// A talker that reasons anyway gets `talkerMaxTokensWhenThinking` instead of the cap sized
    /// for one spoken line: Opus 5.5, GPT-6 Astra and Sol, Gemini 3.8 Flash and 4 Argon, GPT-OSS
    /// can't turn it off, or `base` asks for thinking. Reasoning counts toward the output
    /// limit on every provider, and a turn that spends 250 tokens thinking ends with no text,
    /// which the engine treats like [WAIT]. Servers you run yourself keep the line-sized cap
    /// (nothing is sent to switch their thinking on or off).
    public EngineSettings EngineSettings(EngineSettings? @base = null)
    {
        var settings = (@base ?? new EngineSettings()) with { };
        var talker = Models.Talker;
        settings.TalkerModel = talker.Model;
        settings.TalkerEffort = settings.TalkerThinking == ThinkingMode.Disabled && talker.Provider == ModelProvider.Anthropic
            ? ClampedForThinkingOff(talker.Effort, talker.Model)
            : talker.Effort;
        var reasoning = ModelCatalog.Reasoning(talker.Provider, talker.Model);
        var talkerThinks = settings.TalkerThinking != ThinkingMode.Disabled || !reasoning.CanTurnOff;
        if (talkerThinks && !talker.Provider.UsesConfiguredServer)
        {
            settings.TalkerMaxTokens = Math.Max(settings.TalkerMaxTokens, TalkerMaxTokensWhenThinking(talker.Effort));
            settings.RepairMaxTokens = settings.TalkerMaxTokens;
        }
        // The plan refuses a reply size over the role's cap.
        if (talker.Plan is { } route && PlanRoute.ReplyCap(route.Role) is { } cap) settings.TalkerMaxTokens = Math.Min(settings.TalkerMaxTokens, cap);
        settings.ThinkerModel = Models.Thinker.Model;
        settings.ThinkerEffort = Models.Thinker.Effort;
        // The thinker always reasons, and reasoning counts toward the output limit, so its notebook gets the same room.
        if (settings.ThinkerThinking != ThinkingMode.Disabled && !Models.Thinker.Provider.UsesConfiguredServer)
        {
            settings.ThinkerMaxTokens = Math.Max(settings.ThinkerMaxTokens, TalkerMaxTokensWhenThinking(Models.Thinker.Effort));
        }
        // The drawer and a board repair ask for thinking off, which Opus 5.5 and the other models that always reason can't do: they
        // would spend their small caps thinking and return nothing.
        var drawer = Models.Drawer ?? Models.Thinker;
        if (!drawer.Provider.UsesConfiguredServer && !ModelCatalog.Reasoning(drawer.Provider, drawer.Model).CanTurnOff)
        {
            settings.Drawer = settings.Drawer with { MaxTokens = Math.Max(settings.Drawer.MaxTokens, TalkerMaxTokensWhenThinking(Effort.Low)) };
        }
        settings.DrawerModel = Models.Drawer?.Model;
        settings.DrawerEffort = Models.Drawer?.Effort;
        var policy = settings.TurnPolicy;
        TurnTaking.Apply(ref policy);
        settings.TurnPolicy = policy;
        var filter = settings.NoiseFilter;
        Hearing.Room.Apply(ref filter);
        settings.NoiseFilter = filter;
        settings.PushToTalk = Hearing.HoldToTalk;
        return settings;
    }

    /// The talker's output limit when it thinks. Text still streams sentence by sentence, so a
    /// higher limit costs no latency; it only stops counting the line's length. 16K leaves
    /// room for thinking up to effort high; the API guide asks for 64K at xhigh and max.
    internal static int TalkerMaxTokensWhenThinking(Effort effort) => effort switch
    {
        Effort.Xhigh or Effort.Max => 64_000,
        _ => 16_000,
    };

    /// The report model's generator: the report's role as the settings name it. The limit is the local simulations' (they were written
    /// within 16K) for a server you run, and the 64K the report needs on the cloud; clients cap it to a model's own limit when the
    /// catalogue knows it.
    public ReportGenerator ReportGenerator()
    {
        var maxTokens = Models.Report.Provider.UsesConfiguredServer ? 16_000 : OpenGrind.Core.ReportGenerator.DefaultMaxTokens;
        return new ReportGenerator(Models.Report.Model, maxTokens, Models.Report.Effort);
    }

    /// The keys the chosen roles can't run without, in `APIKeyAccount` order.
    [JsonIgnore]
    public List<APIKeyAccount> RequiredKeys
    {
        get
        {
            var needed = new HashSet<APIKeyAccount>();
            foreach (var role in Enum.GetValues<ModelRole>())
            {
                if (Models[role].Plan is not null) continue;
                var provider = Models[role].Provider;
                if (provider.RequiresKey && provider.KeyAccount is { } account) needed.Add(account);
            }
            return Enum.GetValues<APIKeyAccount>().Where(needed.Contains).ToList();
        }
    }

    internal static Effort ClampedForThinkingOff(Effort effort, string model)
    {
        if (AnthropicModelProfile.ForModel(model).MaxEffortWithThinkingOff is not { } ceiling) return effort;
        Effort[] order = [Effort.Low, Effort.Medium, Effort.High, Effort.Xhigh, Effort.Max];
        var e = Array.IndexOf(order, effort);
        var c = Array.IndexOf(order, ceiling);
        if (e < 0 || c < 0) return effort;
        return e > c ? ceiling : effort;
    }
}

/// The servers you run yourself and the custom URL: where they are and how they are
/// sampled. Which provider answers each role is `RoleModel.provider`.
///
/// Version 1 also had `kind` (Claude or local, for every role), `localModel` and `localRoles`;
/// `SettingsMigration` turns them into per-role providers.
public sealed record ProviderSettings
{
    /// The custom OpenAI-compatible server's API root, including `/v1` (`mlx_lm.server` by
    /// default; the name is version 1's, kept so older files keep their URL).
    [JsonPropertyName("localBaseURL")] public string LocalBaseURL { get; set; } = "http://127.0.0.1:8080/v1";
    /// Ollama's OpenAI-compatible root.
    [JsonPropertyName("ollamaBaseURL")] public string OllamaBaseURL { get; set; } = "http://127.0.0.1:11434/v1";
    /// LM Studio's server root.
    [JsonPropertyName("lmStudioBaseURL")] public string LmStudioBaseURL { get; set; } = "http://127.0.0.1:1234/v1";
    /// Sampling for every role on a server you run. Qwen3 Instruct's recommendation by default
    /// (0.7 / 0.8 / 20): local servers decode greedily unless told, and a greedy 4B talker
    /// repeated its nudge line verbatim four times running. A null
    /// field in the file sends nothing for it, leaving the server's default. Hosted providers
    /// never get any.
    public LocalSampling LocalSampling { get; set; } = new();
    /// Put the JSON schema of structured-output calls (thinker, report) in the prompt as well as
    /// in `response_format` for servers you run (`OpenAICompatibleClient.Configuration.schemaInPrompt`).
    /// Turn off only for a server known to constrain decoding to the schema.
    public bool LocalSchemaInPrompt { get; set; } = true;

    public ProviderSettings() { }

    /// The configured address for a provider at an address you set, as text.
    public string? BaseURLText(ModelProvider provider) => provider switch
    {
        ModelProvider.Ollama => OllamaBaseURL,
        ModelProvider.LmStudio => LmStudioBaseURL,
        ModelProvider.Custom => LocalBaseURL,
        _ => null,
    };

    public void SetBaseURLText(string text, ModelProvider provider)
    {
        switch (provider)
        {
            case ModelProvider.Ollama: OllamaBaseURL = text; break;
            case ModelProvider.LmStudio: LmStudioBaseURL = text; break;
            case ModelProvider.Custom: LocalBaseURL = text; break;
        }
    }

    /// The API root for `provider`: its fixed address, or the configured one if it is an
    /// http(s) URL. Null for a configured address that isn't.
    public Uri? BaseURL(ModelProvider provider)
    {
        if (provider.FixedBaseURL is { } fixedURL) return fixedURL;
        return BaseURLText(provider) is { } text ? WebURL.Parse(text) : null;
    }

    /// `localBaseURL` as a URL, if it is an http(s) URL.
    [JsonIgnore]
    public Uri? LocalServerURL => BaseURL(ModelProvider.Custom);
}

/// Temperature, top-p and top-k for a local model server; null sends nothing for that field.
///
/// Encoded with explicit nulls: reading saved settings fills keys missing from the file with
/// their defaults (`Backfill`), so a null left out of the file would come back as the default.
public sealed record LocalSampling
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public double? Temperature { get; set; } = OpenAICompatibleClient.Sampling.Qwen3Instruct.Temperature;
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public double? TopP { get; set; } = OpenAICompatibleClient.Sampling.Qwen3Instruct.TopP;
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public int? TopK { get; set; } = OpenAICompatibleClient.Sampling.Qwen3Instruct.TopK;

    [JsonConstructor]
    public LocalSampling() { }

    public LocalSampling(double? temperature, double? topP, int? topK)
    {
        Temperature = temperature; TopP = topP; TopK = topK;
    }

    /// What the client sends.
    [JsonIgnore]
    public OpenAICompatibleClient.Sampling ClientSampling => new(Temperature, TopP, TopK);
}

/// Who answers a role, with which model, at what effort.
public sealed record RoleModel
{
    /// Added in version 2; a file without it is Claude (`SettingsMigration` handles version 1's
    /// local roles).
    [JsonRequired] public ModelProvider Provider { get; set; }
    /// The id sent to the provider; anything may be typed, not only catalogue models.
    [JsonRequired] public string Model { get; set; }
    [JsonRequired] public Effort Effort { get; set; }
    /// Set only while a session runs through the plan (`ModelSettings.applying`): the plan's route for this role. `provider` is then
    /// the provider whose catalogue describes the model, and no key is used. Never in `settings.json`; a session's `config.json`
    /// keeps it, so the record says what ran. Optional, so every older file reads without it.
    public PlanRoute? Plan { get; set; }

    /// Swift's `init(provider: = .anthropic, model:, effort:, plan: = nil)`, with the defaulted ones last.
    public RoleModel(string model, Effort effort, ModelProvider provider = ModelProvider.Anthropic, PlanRoute? plan = null)
    {
        Provider = provider;
        Model = model;
        Effort = effort;
        Plan = plan;
    }
}

/// Model per role. Defaults follow the ADRs: Haiku talker at low effort, Sonnet thinker at
/// medium, Opus for the report at high.
public sealed partial record ModelSettings
{
    public RoleModel Talker { get; set; } = new("claude-haiku-5-5", Effort.Low);
    public RoleModel Thinker { get; set; } = new("claude-sonnet-5-5", Effort.Medium);
    public RoleModel Report { get; set; } = new("claude-opus-5-5", Effort.High);
    /// Sonnet, not the interview's Haiku: a teacher's explanations matter more than a quick
    /// first word. A judgement, not yet a measurement.
    public RoleModel Teacher { get; set; } = new("claude-sonnet-5-5", Effort.Low);
    /// The talker's fast model. A settings file written before the assistant existed gets the talker's own choice
    /// (`SettingsMigration`), so it needs no key the person hasn't already given.
    public RoleModel Assistant { get; set; } = new("claude-haiku-5-5", Effort.Low);
    /// The board's drawer. Null, as in every file written before it existed, runs it on the thinker's choice;
    /// not a role of its own in Settings, so `ModelRole` doesn't list it.
    public RoleModel? Drawer { get; set; }
    /// The last choice per role on each provider it has left, keyed `"talker/gemini"`, so
    /// switching a role back to a provider restores the model typed for it there. Version 1's
    /// Claude model ids for roles that were on the local server are kept here too.
    public Dictionary<string, RoleModel> Previous { get; set; } = [];
    /// "Use my plan": at the start of each session every role is filled from the plan's own table, and the choices above are left
    /// alone. Null until the person chooses in Settings → Models or a fix that switches it: the app then decides from
    /// whether a key is stored (`AppModel.usesPlan`). Left out of the file while null, so a file without it reads as undecided, and one
    /// that says false (every file the first plan build wrote) stays on keys.
    public bool? UsePlan { get; set; }

    public ModelSettings() { }

    /// Swift's `subscript(role:)`. The getter hands out the stored object: change a role with the setter, `Choose` or `SetModel`,
    /// not through the object it returns, or a copy that shares it changes too.
    public RoleModel this[ModelRole role]
    {
        get => role switch
        {
            ModelRole.Talker => Talker,
            ModelRole.Thinker => Thinker,
            ModelRole.Report => Report,
            ModelRole.Teacher => Teacher,
            ModelRole.Assistant => Assistant,
            _ => throw new ArgumentOutOfRangeException(nameof(role)),
        };
        set
        {
            switch (role)
            {
                case ModelRole.Talker: Talker = value; break;
                case ModelRole.Thinker: Thinker = value; break;
                case ModelRole.Report: Report = value; break;
                case ModelRole.Teacher: Teacher = value; break;
                case ModelRole.Assistant: Assistant = value; break;
            }
        }
    }

    /// The drawer's choice in use: its own, else the thinker's.
    [JsonIgnore]
    public RoleModel DrawerChoice => Drawer ?? Thinker;

    /// Gives the drawer a provider and a model of its own (`--drawer-provider`, `--drawer-model`), starting from the choice in use.
    /// A provider it isn't on yet brings the thinker's recommendation there.
    public void SetDrawer(ModelProvider? provider = null, string? model = null)
    {
        if (provider is null && model is null) return;
        var choice = DrawerChoice with { };
        if (provider is { } p && p != choice.Provider) choice = ModelCatalog.Recommendation(ModelRole.Thinker, p).Choice;
        if (model is not null) choice.Model = model;
        Drawer = choice;
    }

    internal static string PreviousKey(ModelRole role, ModelProvider provider) => $"{role.Id}/{provider.Id}";

    /// Sets `role` to `choice`, remembering the choice it replaces for its provider. An effort
    /// the model doesn't offer in that role becomes the one it would run at.
    public void Choose(RoleModel choice, ModelRole role)
    {
        var current = this[role];
        if (current.Provider != choice.Provider) Previous[PreviousKey(role, current.Provider)] = current;
        this[role] = choice with { };
        SettleEffort(role);
    }

    /// Moves `role` to `provider`: the model last used there for this role, else the
    /// catalogue's recommendation (an empty model on a server you run, to be typed). A
    /// remembered choice whose model was cleared isn't restored: an empty model can't run.
    public void SwitchProvider(ModelRole role, ModelProvider provider)
    {
        if (this[role].Provider == provider) return;
        var remembered = Previous.GetValueOrDefault(PreviousKey(role, provider)) is { } r && r.Model.Trim(' ').Length > 0 ? r : null;
        Choose(remembered ?? ModelCatalog.Recommendation(role, provider).Choice, role);
    }

    /// Sets `role`'s model on its current provider (picked from a list, or a typed id once it
    /// is committed), settling the effort as `choose` does. Typing calls nothing: a half-typed
    /// id would settle the effort against a model nobody chose.
    public void SetModel(string model, ModelRole role)
    {
        this[role] = this[role] with { Model = model };
        SettleEffort(role);
    }

    /// Brings a saved effort the model doesn't offer in `role` to the level it runs at (Haiku's
    /// talker at `xhigh` runs at `high`), so the effort list always shows what is used.
    internal void SettleEffort(ModelRole role)
    {
        if (ModelCatalog.EffectiveEffort(this[role], role) is { } effective && effective != this[role].Effort)
        {
            this[role] = this[role] with { Effort = effective };
        }
    }
}

/// The text-to-speech engine for live lines and the phrase cache.
[JsonConverter(typeof(RawEnum<VoiceEngine>))]
public enum VoiceEngine
{
    /// PocketTTS 100M: streaming, ~30 ms to first audio, can clone. Default.
    Pocket,
    /// Kokoro 82M: clean but not streaming.
    Kokoro,
    /// The system's own voices: always available, no download, slower to start.
    System,
}

public static class VoiceEngineExtensions
{
    extension(VoiceEngine engine)
    {
        public string Id => RawEnum.Of(engine);
        public string DisplayName => engine switch
        {
            VoiceEngine.Pocket => "PocketTTS",
            VoiceEngine.Kokoro => "Kokoro",
            VoiceEngine.System => "Built-in voice (sounds robotic)",
            _ => throw new ArgumentOutOfRangeException(nameof(engine)),
        };
    }
}

public sealed partial record VoiceSettings
{
    public VoiceEngine Engine { get; set; } = VoiceEngine.Pocket;
    /// The engine's voice name (`alba` for PocketTTS, `af_heart` for Kokoro, a system voice's
    /// identifier for the system voice), or `clone:<id>` for a cloned
    /// PocketTTS voice (`ClonedVoice`). Null is the engine's default.
    public string? Voice { get; set; }
    public VoiceSettings() { }
}

/// What the setup screen (and the CLI) starts with.
public sealed record InterviewDefaults
{
    public CodeLanguage Language { get; set; } = CodeLanguage.Python;
    /// The language the last Codebase room was started or switched to, kept apart from `language` because a project may not come in
    /// every language. Null until one is chosen.
    public CodeLanguage? CodebaseLanguage { get; set; }
    /// The framework the last app task's room was started in (`formats/stacks.json`'s word), kept as the Codebase language is.
    public string? CodebaseFramework { get; set; }
    public double DurationMinutes { get; set; } = 45.0;
    public Strictness Strictness { get; set; } = Strictness.Standard;
    /// How Learn's teacher runs a lesson: the start sheet's last choice. Settings files from before there were two styles read as the default.
    public TeachingStyle Teaching { get; set; } = TeachingStyle.Walkthrough;
    public IOMode Mode { get; set; } = IOMode.Voice;
    /// Interview or practice: the setup screen's last choice.
    public SessionKind Kind { get; set; } = SessionKind.Interview;
    public string InterviewerName { get; set; } = "Sam";
    /// Used by the interviewer if set.
    public string? CandidateName { get; set; }
    public InterviewDefaults() { }
}

/// Whether an interview's report is written as it ends. The report is the one call whose cost the
/// person can choose to spend, so by default the end screen asks, showing the estimate.
[JsonConverter(typeof(RawEnum<ReportPolicy>))]
public enum ReportPolicy
{
    /// The end screen offers "Write the report (about $x)" or "Skip for now".
    Ask,
    /// Written at once; the end screen shows what it is spending.
    Always,
    /// Not written; the report screen offers Write report, as History does.
    Never,
}

/// The app's appearance (Settings → Appearance). `system` follows Windows.
[JsonConverter(typeof(RawEnum<AppAppearance>))]
public enum AppAppearance { System, Light, Dark }

[JsonConverter(typeof(RawEnum<EditorTheme>))]
public enum EditorTheme
{
    /// Match the app's appearance (the default). The raw value is `system` because settings
    /// files and the editor page already use that name.
    System,
    Light,
    Dark,
}

public static class EditorThemeExtensions
{
    extension(EditorTheme theme)
    {
        /// The theme the editor page should draw while the app is dark or light: a pinned theme as
        /// it is, `system` as the app's. Resolved here rather than left to the page's
        /// `prefers-color-scheme`, so the editor switches in the same moment as the app around it.
        public EditorTheme Resolved(bool appIsDark) => theme == EditorTheme.System
            ? (appIsDark ? EditorTheme.Dark : EditorTheme.Light)
            : theme;
    }
}

/// Passed straight to the editor (`setTheme`, `setFontSize`, `setVimMode`, `setAutocomplete`; docs/mac/modules/editor.md).
public sealed record EditorSettings
{
    /// Swift's `9...36`.
    public static readonly (int LowerBound, int UpperBound) FontSizeRange = (9, 36);

    public EditorTheme Theme { get; set; } = EditorTheme.System;
    /// Points; the editor clamps to 9–36. The design's 15 (line height 26). A settings file
    /// saved with 14, the first default, keeps it: the store only fills keys a file lacks.
    public int FontSize { get; set; } = 15;
    public bool VimMode { get; set; } = false;
    /// The Autocomplete switch in a room's status row: a list of words from the open files and the language's keywords. Off by default.
    public bool Autocomplete { get; set; } = false;
    /// Spaces per indent in the editor and in starter code: 4, the usual judges' default, or 2.
    public int IndentSize { get; set; } = 4;
    public EditorSettings() { }

    /// `fontSize` within `fontSizeRange`, what the editor will actually use.
    [JsonIgnore]
    public int ClampedFontSize => Math.Min(Math.Max(FontSize, FontSizeRange.LowerBound), FontSizeRange.UpperBound);

    /// `indentSize` as the editor takes it: 2, or 4 for anything else.
    [JsonIgnore]
    public int ClampedIndentSize => IndentSize == 2 ? 2 : 4;
}

public sealed record DebugSettings
{
    /// The interview room's debug drawer (notebook, playbook, latency, cost). Off by default.
    public bool ShowDrawer { get; set; } = false;
    /// Keep audio recordings of sessions. **Not implemented**: the value is stored and saved
    /// with each session's config, and nothing reads it (`recordingIsImplemented`). The
    /// microphone's only capture handler belongs to the ears inside OpenGrindAudio, so a recorder
    /// needs a hook there (docs/mac/modules/session.md § Recordings).
    public bool KeepRecordings { get; set; } = false;
    public DebugSettings() { }

    /// Whether `keepRecordings` does anything. False until OpenGrindAudio can hand the session the
    /// processed microphone stream; a settings screen should disable or hide the toggle meanwhile.
    public const bool RecordingIsImplemented = false;
}

// MARK: - Persistence

/// Reads and writes `settings.json`.
public sealed record SettingsStore
{
    public string FileURL { get; }

    /// - Parameter paths: `OpenGrindPaths.Standard` in the app (when null); a temporary root in tests.
    public SettingsStore(OpenGrindPaths? paths = null)
    {
        FileURL = (paths ?? OpenGrindPaths.Standard).SettingsFile;
    }

    private SettingsStore(string fileURL)
    {
        FileURL = fileURL;
    }

    /// Swift's `init(fileURL:)`.
    public static SettingsStore Of(string fileURL) => new(fileURL);

    public abstract class LoadError : Exception
    {
        private LoadError(string message) : base(message) { }

        /// The file exists but isn't valid settings JSON.
        public sealed class Corrupt(string reason) : LoadError($"The settings file couldn't be read: {reason}")
        {
            public string Reason { get; } = reason;
        }
    }

    /// The saved settings, or the defaults if there is no file yet.
    public OpenGrindSettings Load()
    {
        if (!File.Exists(FileURL)) return new OpenGrindSettings();
        var data = File.ReadAllBytes(FileURL);
        try
        {
            return Decode(data);
        }
        catch (Exception error)
        {
            throw new LoadError.Corrupt(ErrorText.Describe(error));
        }
    }

    /// The saved settings, never failing: a corrupt file is renamed aside
    /// (`settings.corrupt-<timestamp>.json`, so nothing the user set is silently lost) and the
    /// defaults are returned with a message for the UI.
    public (OpenGrindSettings Settings, string? Problem) LoadOrDefaults()
    {
        try
        {
            return (Load(), null);
        }
        catch (Exception error)
        {
            var stamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var aside = Path.Combine(Path.GetDirectoryName(FileURL) ?? "", $"settings.corrupt-{stamp}.json");
            try { File.Move(FileURL, aside); } catch { }
            return (new OpenGrindSettings(), $"{error.Message} Defaults are in use; the old file was kept as {Path.GetFileName(aside)}.");
        }
    }

    /// Writes atomically, pretty-printed with sorted keys (stable diffs, easy to hand-edit).
    public void Save(OpenGrindSettings settings)
    {
        if (Path.GetDirectoryName(FileURL) is { Length: > 0 } folder) Directory.CreateDirectory(folder);
        var copy = settings with { Version = OpenGrindSettings.CurrentVersion };
        AtomicFile.Write(FileURL, Encode(copy));
    }

    public static byte[] Encode(OpenGrindSettings settings) =>
        SwiftJSON.PrettySorted(JsonSerializer.SerializeToUtf8Bytes(settings, SessionJson.Default.OpenGrindSettings));

    /// Lays the file's values over the defaults, then decodes (`Backfill`, which also reads the
    /// settings saved in each session's `config.json`). Missing keys at any depth keep their
    /// defaults; unknown keys are ignored; a value of the wrong type is an error.
    internal static OpenGrindSettings Decode(byte[] data)
    {
        var file = JSONValue.Parse(data);
        if (file is not JSONValue.Object) throw new LoadError.Corrupt("the top level isn't an object");
        // `Backfill.Decode` upgrades an older format first (`SettingsMigration`).
        var settings = Backfill.Decode<OpenGrindSettings>(file);
        settings.Version = OpenGrindSettings.CurrentVersion;
        return settings;
    }
}

/// Where the catalog, the evidence and the API live. Empty fields mean this build's defaults
/// (`ServerFile.defaultBaseURL`; the GitHub client id in the app's own settings), so a fork can
/// point the app at its own server without rebuilding it.
public sealed record CommunitySettings
{
    [JsonPropertyName("serverURL")] public string ServerURL { get; set; } = "";
    [JsonPropertyName("githubClientID")] public string GithubClientID { get; set; } = "";
    public CommunitySettings() { }

    /// A fork's own server, when a usable one is set: http or https, with a host. Null otherwise, and the signed pointer's `apiBase` is used,
    /// so a typo can't point the feed, the counts and your posts at nowhere.
    [JsonIgnore]
    public Uri? ApiOverride => WebURL.Parse(ServerURL);

    [JsonIgnore]
    public Uri ResolvedServerURL => ApiOverride ?? ServerFile.DefaultBaseURL;

    /// Empty, or an address the app will use: what the field has to say something about.
    [JsonIgnore]
    public bool ServerURLIsUsable => ServerURL.Trim(' ').Length == 0 || ApiOverride is not null;
}

/// A machine slow enough that the app keeps its decoration still until you choose otherwise (`OpenGrindSettings.ReduceAnimations`):
/// four cores or fewer, or under 6 GB of memory. On two slow cores Home's moving drawings alone kept about a third of a core busy.
public static class LowEndMachine
{
    public static bool IsLowEnd(int processors, ulong memoryBytes) => processors <= 4 || (memoryBytes > 0 && memoryBytes < 6UL << 30);

    /// This machine. The memory is what .NET sees of it, which is the machine's own outside a container.
    public static bool Current => IsLowEnd(Environment.ProcessorCount, (ulong)Math.Max(0, GC.GetGCMemoryInfo().TotalAvailableMemoryBytes));
}

/// `URL(string:)` with an http or https scheme and a host, as the settings check one. No twin: Foundation's parsing in one place.
internal static class WebURL
{
    public static Uri? Parse(string text)
    {
        var trimmed = text.Trim(' ');
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var url)) return null;
        var scheme = url.Scheme.ToLowerInvariant();
        if (scheme != "http" && scheme != "https") return null;
        return string.IsNullOrEmpty(url.Host) ? null : url;
    }
}
