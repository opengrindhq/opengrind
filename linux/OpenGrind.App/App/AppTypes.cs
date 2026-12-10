using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The buy sheet as asked for: `Kind` null shows the two offers first.
public sealed record PlanBuyRequest(PlanCheckoutKind? Kind)
{
    public string Id => Kind is { } kind ? RawEnum.Of(kind) : "choose";
}

/// The used-up, no-plan or on-hold sheet as asked for.
public sealed record PlanSheetRequest(PlanChoiceSheet.KindType Kind, bool InSession = false);

/// Why a session or a report can't run on the plan, in a sentence for a person, with the plan's own failure when it says one.
public sealed class PlanSessionError(string message, PlanFailure? failure = null) : Exception(message)
{
    public PlanFailure? Failure { get; } = failure;

    /// Another account signed in while the plan was being asked: nothing of the answer is used.
    public static readonly PlanSessionError AccountChanged = new("You signed in as someone else while the plan was being checked. Start again.");
}

/// What the set a card panel steps through is called where it was opened, and the set after it.
public sealed record CardSetNaming(string? Name = null, CardNextSet? Next = null);

/// The set after this one, and how to open it.
public sealed record CardNextSet(string Name, Action Open);

/// What heads an open card.
public enum CardEyebrow { Subject, Topic }

public static class StoryPartWords
{
    public sealed record Words(string Label, string Hint, string Prompt);

    public const int LeastLines = 3;

    public static readonly Words Situation = new("What was happening", "The team, the goal, what was at stake.",
        "Set the scene: who was involved, what you were trying to do, and what made it hard.");
    public static readonly Words Action = new("What you did", "Your own part, in the order it happened.",
        "Your own steps, one after another. Say \"I\" for what you did, and why you chose it.");
    public static readonly Words Result = new("What came of it", "What changed, and what you'd do again.",
        "What happened because of it, with a number if you have one, and what you would change next time.");
}

public static class SessionHistoryEntryLanguage
{
    extension(SessionHistoryEntry entry)
    {
        public string LanguageLabel
        {
            get
            {
                if (entry.Practice?.LanguageSwitches is { Count: > 0 } switches)
                    return string.Join(" \u2192 ", switches.Path(entry.Record.Language).Select(l => l.DisplayName));
                if (entry.Language == entry.Record.Language) return entry.Record.Language.DisplayName;
                return $"{entry.Record.Language.DisplayName} \u2192 {entry.Language.DisplayName}";
            }
        }
    }
}
