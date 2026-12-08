using System.Text;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// The prompt templates shipped as resources in `Resources/Prompts` (embedded here as `Prompts/<name>.md`).
[JsonConverter(typeof(RawEnum<PromptName>))]
public enum PromptName
{
    Talker, Thinker, Report, Candidate,
    /// Learn: the teacher's talker and thinker, the summary
    /// that replaces the report, and the learner `opengrind simulate --learn` plays.
    Learn,
    [JsonStringEnumMemberName("learn-thinker")] LearnThinker,
    [JsonStringEnumMemberName("learn-summary")] LearnSummary,
    Learner,
    /// System design: the same roles, on a board with no code.
    [JsonStringEnumMemberName("design-talker")] DesignTalker,
    [JsonStringEnumMemberName("design-thinker")] DesignThinker,
    [JsonStringEnumMemberName("design-report")] DesignReport,
    [JsonStringEnumMemberName("design-learn")] DesignLearn,
    [JsonStringEnumMemberName("design-learn-thinker")] DesignLearnThinker,
    [JsonStringEnumMemberName("design-learn-summary")] DesignLearnSummary,
    /// A system design walkthrough: the teacher explains the lesson step by step and the learner interrupts with doubts; its
    /// summary. No thinker watches a walkthrough.
    [JsonStringEnumMemberName("design-learn-walk")] DesignLearnWalk,
    [JsonStringEnumMemberName("design-learn-walk-summary")] DesignLearnWalkSummary,
    /// A DSA or SQL walkthrough: the same, with the code step and Your turn, after which the lesson is a Socratic one's coding
    /// stage and the thinker watches; its summary.
    [JsonStringEnumMemberName("learn-walk")] LearnWalk,
    [JsonStringEnumMemberName("learn-walk-summary")] LearnWalkSummary,
    /// A Build walkthrough: the design step by step, then the reference project on screen and Your turn, after which the lesson is
    /// a Socratic Build lesson's build stage and the thinker watches; its summary.
    [JsonStringEnumMemberName("build-learn-walk")] BuildLearnWalk,
    [JsonStringEnumMemberName("build-learn-walk-summary")] BuildLearnWalkSummary,
    /// A Socratic lesson on the same outline (`Steps`): the walkthrough's steps, each framed, then one deciding question,
    /// then the rest explained; the code step is the learner's own. One per kind, as the walkthrough's are, with their
    /// summaries.
    [JsonStringEnumMemberName("design-learn-steps")] DesignLearnSteps,
    [JsonStringEnumMemberName("design-learn-steps-summary")] DesignLearnStepsSummary,
    [JsonStringEnumMemberName("learn-steps")] LearnSteps,
    [JsonStringEnumMemberName("learn-steps-summary")] LearnStepsSummary,
    [JsonStringEnumMemberName("build-learn-steps")] BuildLearnSteps,
    [JsonStringEnumMemberName("build-learn-steps-summary")] BuildLearnStepsSummary,
    [JsonStringEnumMemberName("design-candidate")] DesignCandidate,
    [JsonStringEnumMemberName("design-learner")] DesignLearner,
    /// Build: classes designed and built, stage by stage or talked through.
    [JsonStringEnumMemberName("build-talker")] BuildTalker,
    [JsonStringEnumMemberName("build-thinker")] BuildThinker,
    [JsonStringEnumMemberName("build-report")] BuildReport,
    [JsonStringEnumMemberName("build-learn")] BuildLearn,
    [JsonStringEnumMemberName("build-learn-thinker")] BuildLearnThinker,
    [JsonStringEnumMemberName("build-learn-summary")] BuildLearnSummary,
    [JsonStringEnumMemberName("build-candidate")] BuildCandidate,
    [JsonStringEnumMemberName("build-learner")] BuildLearner,
    /// Help on a card or a story question: talk only, with the kind's part in its slot.
    [JsonStringEnumMemberName("talk-help")] TalkHelp,
    [JsonStringEnumMemberName("talk-help-thinker")] TalkHelpThinker,
    /// The Codebase room's assistant: its format's rights, the brief and the files, no question.
    [JsonStringEnumMemberName("codebase-assistant")] CodebaseAssistant,
    /// A Codebase Interview: the interviewer who shows them around and mostly watches, and its second.
    [JsonStringEnumMemberName("codebase-talker")] CodebaseTalker,
    [JsonStringEnumMemberName("codebase-thinker")] CodebaseThinker,
    /// Its report, and the With AI practice's review after Finish.
    [JsonStringEnumMemberName("codebase-report")] CodebaseReport,
    [JsonStringEnumMemberName("codebase-review")] CodebaseReview,
    /// Help in an On your own Codebase room: the teacher and its second.
    [JsonStringEnumMemberName("codebase-help")] CodebaseHelp,
    [JsonStringEnumMemberName("codebase-help-thinker")] CodebaseHelpThinker,
}

/// Swift's `extension`s of `PromptName`.
public static class PromptNameExtensions
{
    extension(PromptName name)
    {
        public string RawValue => RawEnum.Of(name);
    }

    extension(PromptName)
    {
        /// Whether a session is a walkthrough on a question kind that has a walkthrough's prompts: a system design lesson, or a DSA,
        /// SQL or Build one whose outline can be built (`LessonOutline`). Any other walkthrough setup is taught as Socratic.
        public static bool Walks(InterviewConfig config) =>
            config.TeachesAlone && !config.Dossier.IsTalk && !config.Dossier.IsCodebaseRound
            && (config.Dossier.IsDesign || LessonOutline.Of(config.Dossier, config.Board) is not null);

        /// Whether a session is a Socratic lesson on a question that has a lesson outline (`LessonOutline`): a system design, DSA, SQL
        /// or Build lesson that `Walks` would walk in the other style. It takes the outline's steps and asks one deciding
        /// question a step. Help never does, and a question without an outline keeps the Socratic lesson without steps.
        public static bool Steps(InterviewConfig config) =>
            config.Purpose == SessionPurpose.Learn && config.TeachingStyle != TeachingStyle.Walkthrough && !config.Dossier.IsTalk
            && !config.Dossier.IsCodebaseRound && LessonOutline.Of(config.Dossier, config.Board) is not null;

        /// The prompt that speaks in a session like this one.
        internal static PromptName Speaker(InterviewConfig config)
        {
            if (PromptName.Walks(config))
                return config.Dossier.IsDesign ? PromptName.DesignLearnWalk : config.Dossier.IsBuildRound ? PromptName.BuildLearnWalk : PromptName.LearnWalk;
            if (PromptName.Steps(config))
                return config.Dossier.IsDesign ? PromptName.DesignLearnSteps : config.Dossier.IsBuildRound ? PromptName.BuildLearnSteps : PromptName.LearnSteps;
            if (config.Dossier.IsTalk) return PromptName.TalkHelp;
            if (config.Dossier.IsCodebaseRound) return config.IsHelp ? PromptName.CodebaseHelp : PromptName.CodebaseTalker;
            if (config.Dossier.IsBuildRound) return config.IsLearning ? PromptName.BuildLearn : PromptName.BuildTalker;
            return (config.Dossier.IsDesign, config.IsLearning) switch
            {
                (false, false) => PromptName.Talker,
                (false, true) => PromptName.Learn,
                (true, false) => PromptName.DesignTalker,
                (true, true) => PromptName.DesignLearn,
            };
        }

        /// The prompt that watches in a session like this one.
        internal static PromptName Watcher(InterviewConfig config)
        {
            if (config.Dossier.IsTalk) return PromptName.TalkHelpThinker;
            if (config.Dossier.IsCodebaseRound) return config.IsHelp ? PromptName.CodebaseHelpThinker : PromptName.CodebaseThinker;
            if (config.Dossier.IsBuildRound) return config.IsLearning ? PromptName.BuildLearnThinker : PromptName.BuildThinker;
            return (config.Dossier.IsDesign, config.IsLearning) switch
            {
                (false, false) => PromptName.Thinker,
                (false, true) => PromptName.LearnThinker,
                (true, false) => PromptName.DesignThinker,
                (true, true) => PromptName.DesignLearnThinker,
            };
        }
    }
}

public abstract class PromptLibraryError : Exception
{
    private PromptLibraryError(string message) : base(message) { }

    public sealed class Missing(string name, string searched) : PromptLibraryError(
        $"Prompt '{name}.md' is missing from the OpenGrindCore bundle (looked in {searched}). "
        + "Check that Package.swift copies Resources/Prompts.")
    {
        public string Name { get; } = name;
        public string Searched { get; } = searched;
    }

    public sealed class Unreadable(string name, string reason) : PromptLibraryError($"Prompt '{name}.md' could not be read: {reason}")
    {
        public string Name { get; } = name;
        public string Reason { get; } = reason;
    }

    public sealed class UnreplacedPlaceholders(string name, List<string> placeholders) : PromptLibraryError(
        $"Prompt '{name}' still has placeholders after rendering: {string.Join(", ", placeholders)}")
    {
        public string Name { get; } = name;
        public List<string> Placeholders { get; } = placeholders;
    }
}

/// Loads prompt templates from the assembly's resources and fills `{{PLACEHOLDER}}` slots.
///
/// Templates are plain Markdown so they can be read and edited without touching code.
/// Rendering is strict: a placeholder left unfilled is an error, because a literal
/// `{{DOSSIER}}` reaching the model would silently remove the problem from its context.
public static class PromptLibrary
{
    public static string Template(PromptName name) => Template(RawEnum.Of(name));

    /// A template by its file name, for the parts of a prompt that differ by kind of round (`DesignRound`).
    public static string Template(string named)
    {
        var assembly = typeof(PromptLibrary).Assembly;
        using var stream = assembly.GetManifestResourceStream($"Prompts/{named}.md")
            ?? throw new PromptLibraryError.Missing(named, $"{assembly.GetName().Name} resources, Prompts/");
        try
        {
            using var reader = new StreamReader(stream, new UTF8Encoding(false, true));
            return reader.ReadToEnd();
        }
        catch (Exception error)
        {
            throw new PromptLibraryError.Unreadable(named, error.Message);
        }
    }

    /// A part of a prompt kept in its own file (`board-teaching.md`, `mode-voice.md`): read, its
    /// closing line breaks dropped (the template it goes into keeps its own around the slot), then
    /// rendered as strictly as a whole prompt. So no prompt wording lives in code: code supplies
    /// only values, such as a drawing's limits or the person's role.
    public static string Part(string name, IReadOnlyDictionary<string, string>? values = null)
    {
        var text = Template(name);
        while (text.EndsWith('\n')) text = text[..^1];
        return Render(text, name, values ?? new Dictionary<string, string>());
    }

    /// Replaces each `{{KEY}}` in the template with its value, in one pass, so text inside a
    /// value (a dossier with `{{` in its code) is never treated as a placeholder. Throws if
    /// the template has a placeholder with no value.
    public static string Render(string template, string name, IReadOnlyDictionary<string, string> values)
    {
        var missing = Placeholders(template).Where(p => !values.ContainsKey(p)).ToList();
        if (missing.Count > 0) throw new PromptLibraryError.UnreplacedPlaceholders(name, missing);
        var output = new StringBuilder();
        var rest = 0;
        while (NextPlaceholder(template, rest) is { } found)
        {
            output.Append(template, rest, found.Start - rest);
            output.Append(values[found.Key]);
            rest = found.End;
        }
        output.Append(template, rest, template.Length - rest);
        return output.ToString();
    }

    /// The `{{UPPER_CASE}}` placeholders in a text, in order of appearance, without duplicates.
    public static List<string> Placeholders(string text)
    {
        var found = new List<string>();
        var rest = 0;
        while (NextPlaceholder(text, rest) is { } next)
        {
            if (!found.Contains(next.Key)) found.Add(next.Key);
            rest = next.End;
        }
        return found;
    }

    /// The next `{{KEY}}` from `from` on, where KEY starts with a capital and has only capitals, digits and `_`.
    private static (int Start, int End, string Key)? NextPlaceholder(string text, int from)
    {
        var rest = from;
        while (true)
        {
            var open = text.IndexOf("{{", rest, StringComparison.Ordinal);
            if (open < 0) return null;
            var close = text.IndexOf("}}", open + 2, StringComparison.Ordinal);
            if (close < 0) return null;
            var key = text[(open + 2)..close];
            if (key.Length > 0 && Characters.IsUppercase(Characters.Prefix(key, 1))
                && Characters.Of(key).All(c => (Characters.IsUppercase(c) && Characters.IsASCII(c)) || c == "_" || Characters.IsNumber(c)))
            {
                return (open, close + 2, key);
            }
            rest = open + 2;
        }
    }
}
