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

public static class ReportDocumentLanguage
{
    extension(ReportDocument document)
    {
        /// "Java", or "Python 3 → Java" when the editor was switched.
        public string LanguageLabel =>
            document.StartLanguage is { } start ? $"{start.DisplayName} → {document.Language.DisplayName}" : document.Language.DisplayName;

        /// "Also drafted in Python 3; kept in the session folder, under drafts." Null without other drafts.
        public string? DraftsNote
        {
            get
            {
                if (document.OtherDrafts.Count == 0) return null;
                var names = string.Join(", ", document.OtherDrafts.Select(d => d.Language.DisplayName));
                return $"Also drafted in {names}; kept in the session folder, under drafts.";
            }
        }
    }
}
