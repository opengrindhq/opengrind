using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// The candidate switched the editor to another language mid-interview (or mid-practice). The editor keeps a draft per language,
/// so a switch never loses code; the engine only hears which language is on screen from now on, with that language's code.
public sealed record LanguageSwitch
{
    /// Seconds since the interview (or attempt) started.
    [JsonRequired] public double At { get; set; }
    [JsonRequired] public CodeLanguage From { get; set; }
    [JsonRequired] public CodeLanguage To { get; set; }

    public LanguageSwitch(double at, CodeLanguage from, CodeLanguage to)
    {
        At = at; From = from; To = to;
    }

    /// The line the talker and thinker see, and the transcript shows.
    [JsonIgnore] public string EventLine => $"[the candidate switched the editor to {To.DisplayName}]";
}

/// One language's code as the candidate left it: the drafts of languages not in use at the end.
public sealed record CodeDraft
{
    [JsonRequired] public CodeLanguage Language { get; set; }
    [JsonRequired] public string Code { get; set; }

    public CodeDraft(CodeLanguage language, string code)
    {
        Language = language; Code = code;
    }
}

/// Swift's `extension [LanguageSwitch]`.
public static class LanguageSwitchExtensions
{
    extension(List<LanguageSwitch> switches)
    {
        /// The language in use after these switches, starting from `initial`.
        public CodeLanguage FinalLanguage(CodeLanguage startingWith) => switches.Count > 0 ? switches[^1].To : startingWith;

        /// "Python 3 → Java → Python 3": every language used, in order; empty when there was no switch.
        public List<CodeLanguage> Path(CodeLanguage startingWith) =>
            switches.Count == 0 ? [] : [switches[0].From, .. switches.Select(s => s.To)];
    }
}
