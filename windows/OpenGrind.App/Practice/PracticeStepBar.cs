using OpenGrind.Core;

namespace OpenGrind.App;

/// Whether a list's Next can open the next room at once, with the same settings. Only what truly needs a choice goes through
/// the start sheet: a toolchain that isn't there for the last language used, or one not known yet.
public abstract record PracticeStart
{
    public sealed record Room(CodeLanguage Language) : PracticeStart;
    public sealed record Sheet : PracticeStart;

    public static PracticeStart Decide(bool isSQL, CodeLanguage preferred, List<CodeLanguage>? installed)
    {
        if (isSQL) return new Room(CodeLanguage.Sql);
        if (installed is null || !installed.Contains(preferred)) return new Sheet();
        return new Room(preferred);
    }
}

/// The step on from a finished question of a list or a round: the solve card's Next and its way back (`SolveCard`).
public sealed record PracticeStep(string ListName, int Position, int Total, string Finished, PracticeStep.NextType? Next, string BackLabel)
{
    public sealed record NextType(string Id, string Title);
}
