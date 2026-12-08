import Foundation

/// Who answers a model role. Each role picks one, with an official API key where the
/// provider needs one; there is no sign-in with an account or subscription (the rejected path
/// is in the ADR).
public enum ModelProvider: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    /// The Claude Messages API.
    case anthropic
    /// The Gemini API with an AI Studio key (`generateContent`).
    case gemini
    /// OpenAI's Responses API.
    case openai
    /// OpenRouter's OpenAI-compatible chat completions, any model it routes to.
    case openrouter
    /// Groq's OpenAI-compatible chat completions.
    case groq
    /// Ollama on this Mac (no key).
    case ollama
    /// LM Studio's server on this Mac (no key).
    case lmStudio
    /// Any other OpenAI-compatible server at a URL: `mlx_lm.server` (the old "local server"
    /// setting), a hosted service, with an optional key.
    case custom

    public var id: String { rawValue }

    /// "Claude", "Gemini", … for pickers and captions.
    public var displayName: String {
        switch self {
        case .anthropic: "Claude"
        case .gemini: "Gemini"
        case .openai: "OpenAI"
        case .openrouter: "OpenRouter"
        case .groq: "Groq"
        case .ollama: "Ollama"
        case .lmStudio: "LM Studio"
        case .custom: "Custom server"
        }
    }

    /// What it is, in one line under its name in the provider list.
    public var detail: String {
        switch self {
        case .anthropic: "Anthropic's models"
        case .gemini: "Google's models; Flash has a free tier"
        case .openai: "OpenAI's GPT-6 models"
        case .openrouter: "Many vendors' models with one key"
        case .groq: "Open models on very fast hardware"
        case .ollama: "Models you run with Ollama on this Mac; no key needed"
        case .lmStudio: "Models LM Studio serves on this Mac; no key needed"
        case .custom: "Any OpenAI-compatible server; a key is optional"
        }
    }

    /// The Keychain item holding its key; nil where none is used.
    public var keyAccount: APIKeyAccount? {
        switch self {
        case .anthropic: .anthropic
        case .gemini: .gemini
        case .openai: .openai
        case .openrouter: .openrouter
        case .groq: .groq
        case .custom: .custom
        case .ollama, .lmStudio: nil
        }
    }

    /// Whether a role on it can't run without a key (a custom server's key is optional).
    public var requiresKey: Bool { keyAccount != nil && self != .custom }

    /// Runs at an address the user sets (Settings → Advanced), with the local sampling
    /// settings and the schema in the prompt.
    public var usesConfiguredServer: Bool {
        switch self {
        case .ollama, .lmStudio, .custom: true
        default: false
        }
    }

    /// The API root for providers at a fixed address (OpenAI-style roots include `/v1`).
    public var fixedBaseURL: URL? {
        switch self {
        case .anthropic: URL(string: "https://api.anthropic.com")
        case .gemini: URL(string: "https://generativelanguage.googleapis.com")
        case .openai: URL(string: "https://api.openai.com/v1")
        case .openrouter: URL(string: "https://openrouter.ai/api/v1")
        case .groq: URL(string: "https://api.groq.com/openai/v1")
        case .ollama, .lmStudio, .custom: nil
        }
    }

    /// Where to create a key, said in words for the Keys pane: the app names no outside site (AGENTS.md).
    public var whereToGetAKey: String? {
        switch self {
        case .anthropic: "In your Anthropic account, open API keys and create one."
        case .gemini: "In Google AI Studio, open API keys and create one."
        case .openai: "In your OpenAI account, open API keys and create one."
        case .openrouter: "In your OpenRouter account, open Keys and create one."
        case .groq: "In your Groq account, open API keys and create one."
        case .ollama, .lmStudio, .custom: nil
        }
    }

    /// Parses a CLI or settings name: the raw value, case-insensitively, plus `lmstudio`, and
    /// `local` for the custom server (the CLI's old `--provider local`).
    public init?(name: String) {
        let lowered = name.trimmingCharacters(in: .whitespaces).lowercased()
        switch lowered {
        case "local", "custom": self = .custom
        case "lmstudio", "lm-studio": self = .lmStudio
        case "claude": self = .anthropic
        case "google": self = .gemini
        default:
            guard let match = Self.allCases.first(where: { $0.rawValue.lowercased() == lowered }) else { return nil }
            self = match
        }
    }
}
