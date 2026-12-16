// Ported whole.
using OpenGrind.Session;

namespace OpenGrind.App;

/// The tiles under a question's title: Practice, Solution, Learn and Interview, in that order, and what each says.
/// Pure, so what a question shows is tested without a window.
public enum StartTile { Practice, Solution, Learn, Interview }

/// What the tiles' words depend on (the Mac's `StartTile.Facts`).
public sealed record StartTileFacts
{
    /// The interviewer's name, as Settings has it.
    public string Interviewer { get; init; } = "Sam";
    /// A system design question: its Practice is the board.
    public bool Design { get; init; }
    /// A Codebase question with a format that has the assistant in the room.
    public bool OffersAI { get; init; }
    /// The solution has the hints before its first approach (DSA and SQL).
    public bool HintsFirst { get; init; }
    /// The step the solution was left at, once past its first; "" for a page with no number (`SolutionPlace.ResumesAt`).
    public string? ResumesAt { get; init; }
}

public static class StartTiles
{
    extension(StartTile)
    {
        public static List<StartTile> AllCases => [StartTile.Practice, StartTile.Solution, StartTile.Learn, StartTile.Interview];

        /// The ones a question has. One it lacks is left out, never greyed. Practice is always there.
        public static List<StartTile> Shown(List<SessionKind> kinds, bool hasSolution) =>
            [.. StartTile.AllCases.Where(tile => tile.Kind() is { } kind ? kind == SessionKind.Practice || kinds.Contains(kind) : hasSolution)];

        /// Whether this change of the app model can change what a tile starts, so a page draws its strip again: a room opened or closed, or
        /// Practice opening its room. The Mac's strip follows the model by itself.
        public static bool MayHaveChanged(string? property) => property is nameof(AppModel.CanStartSomethingNew) or nameof(AppModel.PracticeOpening);

        /// Its name as it is read aloud: the mark is part of it.
        public static string Spoken(string title, bool hasAI) => hasAI ? $"{title}, with AI" : title;
    }

    extension(StartTile tile)
    {
        /// The session it starts; null for the solution, which starts none.
        public SessionKind? Kind() => tile switch
        {
            StartTile.Practice => SessionKind.Practice,
            StartTile.Learn => SessionKind.Learn,
            StartTile.Interview => SessionKind.Interview,
            _ => null,
        };

        public string Title() => tile.Kind() is { } kind ? SessionKindTiles.Title(kind) : "Solution";

        public string Symbol() => tile.Kind() is { } kind ? SessionKindTiles.Symbol(kind) : "book";

        /// Whether an AI is in it: always in Learn and Interview, in Practice only where the question offers the assistant.
        public bool HasAI(StartTileFacts facts) => tile switch
        {
            StartTile.Learn or StartTile.Interview => true,
            StartTile.Practice => facts.OffersAI,
            _ => false,
        };

        /// Its one line.
        public string Detail(StartTileFacts facts) => tile switch
        {
            StartTile.Practice => facts.OffersAI ? "On your own, or with AI" : facts.Design ? "Just you and the board" : "Just you and the tests",
            StartTile.Solution => facts.ResumesAt switch
            {
                null => facts.HintsFirst ? "Step by step, hints first" : "Step by step",
                "" => "Continue where you stopped",
                var step => $"Continue at step {step}",
            },
            StartTile.Learn => $"{facts.Interviewer} teaches, at your pace",
            _ => $"{facts.Interviewer} asks, then reports",
        };

        /// What its AI mark says under the pointer.
        public string AIHelp(StartTileFacts facts) => tile switch
        {
            StartTile.Learn => $"An AI teacher ({facts.Interviewer}) runs this",
            StartTile.Interview => $"An AI interviewer ({facts.Interviewer}) runs this",
            _ => "An AI assistant can be in the room, as in the AI-assisted rounds",
        };
    }
}
