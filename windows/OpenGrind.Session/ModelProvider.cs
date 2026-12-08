using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Who answers a model role. Each role picks one, with an official API key where the
/// provider needs one; there is no sign-in with an account or subscription (the rejected path
/// is in the ADR).
[JsonConverter(typeof(RawEnum<ModelProvider>))]
public enum ModelProvider
{
    /// The Claude Messages API.
    Anthropic,
    /// The Gemini API with an AI Studio key (`generateContent`).
    Gemini,
    /// OpenAI's Responses API.
    [JsonStringEnumMemberName("openai")] OpenAI,
    /// OpenRouter's OpenAI-compatible chat completions, any model it routes to.
    [JsonStringEnumMemberName("openrouter")] OpenRouter,
    /// Groq's OpenAI-compatible chat completions.
    Groq,
    /// Ollama on this PC (no key).
    Ollama,
    /// LM Studio's server on this PC (no key).
    LmStudio,
    /// Any other OpenAI-compatible server at a URL: `mlx_lm.server` (the old "local server"
    /// setting), a hosted service, with an optional key.
    Custom,
}

public static class ModelProviderExtensions
{
    extension(ModelProvider)
    {
        /// Parses a CLI or settings name: the raw value, case-insensitively, plus `lmstudio`, and
        /// `local` for the custom server (the CLI's old `--provider local`).
        public static ModelProvider? FromName(string name)
        {
            var lowered = name.Trim(' ', '\t').ToLowerInvariant();
            switch (lowered)
            {
                case "local": case "custom": return ModelProvider.Custom;
                case "lmstudio": case "lm-studio": return ModelProvider.LmStudio;
                case "claude": return ModelProvider.Anthropic;
                case "google": return ModelProvider.Gemini;
            }
            foreach (var provider in Enum.GetValues<ModelProvider>())
            {
                if (RawEnum.Of(provider).ToLowerInvariant() == lowered) return provider;
            }
            return null;
        }
    }

    extension(ModelProvider provider)
    {
        public string Id => RawEnum.Of(provider);

        /// "Claude", "Gemini", … for pickers and captions.
        public string DisplayName => provider switch
        {
            ModelProvider.Anthropic => "Claude",
            ModelProvider.Gemini => "Gemini",
            ModelProvider.OpenAI => "OpenAI",
            ModelProvider.OpenRouter => "OpenRouter",
            ModelProvider.Groq => "Groq",
            ModelProvider.Ollama => "Ollama",
            ModelProvider.LmStudio => "LM Studio",
            ModelProvider.Custom => "Custom server",
            _ => throw new ArgumentOutOfRangeException(nameof(provider)),
        };

        /// What it is, in one line under its name in the provider list.
        public string Detail => provider switch
        {
            ModelProvider.Anthropic => "Anthropic's models",
            ModelProvider.Gemini => "Google's models; Flash has a free tier",
            ModelProvider.OpenAI => "OpenAI's GPT-6 models",
            ModelProvider.OpenRouter => "Many vendors' models with one key",
            ModelProvider.Groq => "Open models on very fast hardware",
            ModelProvider.Ollama => "Models you run with Ollama on this PC; no key needed",
            ModelProvider.LmStudio => "Models LM Studio serves on this PC; no key needed",
            ModelProvider.Custom => "Any OpenAI-compatible server; a key is optional",
            _ => throw new ArgumentOutOfRangeException(nameof(provider)),
        };

        /// The stored credential holding its key; null where none is used.
        public APIKeyAccount? KeyAccount => provider switch
        {
            ModelProvider.Anthropic => APIKeyAccount.Anthropic,
            ModelProvider.Gemini => APIKeyAccount.Gemini,
            ModelProvider.OpenAI => APIKeyAccount.OpenAI,
            ModelProvider.OpenRouter => APIKeyAccount.OpenRouter,
            ModelProvider.Groq => APIKeyAccount.Groq,
            ModelProvider.Custom => APIKeyAccount.Custom,
            _ => null,
        };

        /// Whether a role on it can't run without a key (a custom server's key is optional).
        public bool RequiresKey => provider.KeyAccount is not null && provider != ModelProvider.Custom;

        /// Runs at an address the user sets (Settings → Advanced), with the local sampling
        /// settings and the schema in the prompt.
        public bool UsesConfiguredServer => provider is ModelProvider.Ollama or ModelProvider.LmStudio or ModelProvider.Custom;

        /// The API root for providers at a fixed address (OpenAI-style roots include `/v1`).
        public Uri? FixedBaseURL => provider switch
        {
            ModelProvider.Anthropic => new Uri("https://api.anthropic.com"),
            ModelProvider.Gemini => new Uri("https://generativelanguage.googleapis.com"),
            ModelProvider.OpenAI => new Uri("https://api.openai.com/v1"),
            ModelProvider.OpenRouter => new Uri("https://openrouter.ai/api/v1"),
            ModelProvider.Groq => new Uri("https://api.groq.com/openai/v1"),
            _ => null,
        };

        /// Where to create a key, said in words for the Keys pane: the app names no outside site (AGENTS.md).
        public string? WhereToGetAKey => provider switch
        {
            ModelProvider.Anthropic => "In your Anthropic account, open API keys and create one.",
            ModelProvider.Gemini => "In Google AI Studio, open API keys and create one.",
            ModelProvider.OpenAI => "In your OpenAI account, open API keys and create one.",
            ModelProvider.OpenRouter => "In your OpenRouter account, open Keys and create one.",
            ModelProvider.Groq => "In your Groq account, open API keys and create one.",
            _ => null,
        };
    }
}
