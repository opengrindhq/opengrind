using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Something the interviewer puts on the whiteboard: a `[BOARD …]` tag of cues in the talker's reply, as the cue reader kept it. It travels with the sentence it sits in and the room hands it to the board page's engine. A teacher's `[CODE …]` tag
/// travels the same way, so it lands on its word too; the room points at the lines in the editor and the board never sees it.
public abstract record BoardDrawing
{
    public sealed record CuesCase(CueTag Tag) : BoardDrawing { public new CueTag Tag { get; init; } = Tag; }
    /// Lines of the code on screen the teacher points at.
    public sealed record CodeCase(CodeLines Lines) : BoardDrawing;

    /// The word that opens the tag, in any case.
    public const string TagWord = "BOARD";

    /// Whether a bracket group's contents are a board tag: "BOARD", in any case, then a space, a colon or nothing.
    public static bool IsTag(string inner)
    {
        var chars = Characters.Of(inner);
        var trimmed = chars.SkipWhile(c => c == " " || c == "\t").ToList();
        if (trimmed.Count < TagWord.Length || string.Concat(trimmed.Take(TagWord.Length)).ToUpperInvariant() != TagWord) return false;
        if (trimmed.Count == TagWord.Length) return true;
        var next = trimmed[TagWord.Length];
        return next == " " || next == ":" || next == "\t" || next == "\n";
    }

    /// The tag as the reply held it, for the talker's history and the session log.
    public string Tag => this switch
    {
        CuesCase c => c.Tag.Text,
        CodeCase c => c.Lines.Text,
        _ => throw new InvalidOperationException(),
    };

    /// The cues the tag holds.
    public List<Cue> Cues => this switch
    {
        CuesCase c => c.Tag.Cues,
        CodeCase => [],
        _ => throw new InvalidOperationException(),
    };

    /// The quoted stretches of a cue, with their quotes removed and their \x escapes filled: what it may put on the board in words.
    internal static List<string> QuotedWords(string cue)
    {
        var output = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        foreach (var ch in Characters.Of(cue))
        {
            if (ch == "\"")
            {
                if (quoted) { output.Add(FilledEscapes(current.ToString())); current.Clear(); }
                quoted = !quoted;
            }
            else if (quoted)
            {
                current.Append(ch);
            }
        }
        return output;
    }

    /// `\x` and two hex digits stand for one character (formats/cues.json reading.escapes).
    internal static string FilledEscapes(string text)
    {
        if (!text.Contains("\\x", StringComparison.Ordinal)) return text;
        var output = new StringBuilder();
        var rest = text;
        int at;
        while ((at = rest.IndexOf("\\x", StringComparison.Ordinal)) >= 0)
        {
            output.Append(rest, 0, at);
            var after = rest[(at + 2)..];
            var hex = Characters.Prefix(after, 2);
            if (Characters.Count(hex) == 2 && ParseHex(hex) is { } code)
            {
                output.Append(char.ConvertFromUtf32(code));
                rest = after[hex.Length..];
            }
            else
            {
                output.Append("\\x");
                rest = after;
            }
        }
        return output.Append(rest).ToString();
    }

    /// `UInt32(hex, radix: 16)` for a two-character text: hex digits, with an optional leading "+".
    private static int? ParseHex(string hex)
    {
        var digits = hex.StartsWith('+') ? hex[1..] : hex;
        if (digits.Length == 0 || !digits.All(char.IsAsciiHexDigit)) return null;
        return int.Parse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
    }
}

// MARK: - Policy

/// When the interviewer may put something on the board. The cue reader takes its verbs from it (`CueRights`):
/// an off policy gives none. Learn's teacher has a teaching policy.
[JsonConverter(typeof(RawEnum<BoardDrawingPolicy>))]
public enum BoardDrawingPolicy
{
    /// Never: a demanding interviewer says the values instead.
    Off,
    /// Inputs and test cases, whenever a picture helps (supportive).
    InputsWhenHelpful,
    /// Inputs and test cases, only when the candidate asks for a drawing or while testing (standard).
    InputsWhenAsked,
    /// Anything a teacher would draw, techniques included.
    Teaching,
    /// Learn on a system design question.
    DesignTeaching,
    /// Learn on a SQL question.
    SqlTeaching,
    /// A SQL interview's input tables, whenever a picture helps (supportive).
    SqlInputsWhenHelpful,
    /// A SQL interview's input tables, only when asked or while testing (standard).
    SqlInputsWhenAsked,
}

public static class BoardDrawingPolicyExtensions
{
    private static readonly string[] drawVerbs =
    [
        " draw", " you sketch", " to sketch", " please sketch", " sketch it", " sketch that", " sketch this",
        " sketch out", " visuali", " show me", " write it down", " write that down", " write them down",
        " write it out", " write that out",
    ];
    private static readonly string[] boardNouns = [" whiteboard", " board ", " boards ", " diagram", " picture"];
    private static readonly string[] requests =
    [
        " can you ", " could you ", " would you ", " will you ", " please ", " would help", " i'd like to see",
        " let me see", " can i see", " could i see", " can we see",
    ];

    extension(BoardDrawingPolicy)
    {
        /// The policy an interview's strictness gives (Swift's `init(strictness:)`).
        public static BoardDrawingPolicy Of(Strictness strictness) => strictness switch
        {
            Strictness.Supportive => BoardDrawingPolicy.InputsWhenHelpful,
            Strictness.Standard => BoardDrawingPolicy.InputsWhenAsked,
            _ => BoardDrawingPolicy.Off,
        };

        /// What an interview's strictness gives on a SQL question (Swift's `init(sqlStrictness:)`).
        public static BoardDrawingPolicy OfSql(Strictness sqlStrictness) => sqlStrictness switch
        {
            Strictness.Supportive => BoardDrawingPolicy.SqlInputsWhenHelpful,
            Strictness.Standard => BoardDrawingPolicy.SqlInputsWhenAsked,
            _ => BoardDrawingPolicy.Off,
        };

        /// Whether the candidate's words ask for something to be drawn or shown on the board. A verb aimed at the interviewer asks;
        /// a board word (board, diagram, picture) asks only beside a request ("can you", "please", "would help"). A question's own
        /// "sketch" and "the board says ..." asked nothing: taken as asks, they had 19 replies of a lesson draw, later steps' figures
        /// among them (13 Dec).
        public static bool AsksForADrawing(string text)
        {
            var kept = Characters.Of(text.ToLowerInvariant()).Where(c => Characters.IsLetter(c) || c == " " || c == "'");
            var lower = " " + string.Concat(kept) + " ";
            bool Has(string p) => lower.Contains(p, StringComparison.Ordinal);
            return drawVerbs.Any(Has) || boardNouns.Any(Has) && requests.Any(Has);
        }
    }

    extension(BoardDrawingPolicy policy)
    {
        /// A teacher, who draws freely and is told when a drawing doesn't reach the board.
        public bool IsTeaching => policy == BoardDrawingPolicy.Teaching || policy == BoardDrawingPolicy.DesignTeaching || policy == BoardDrawingPolicy.SqlTeaching;
    }
}

/// A drawing the interviewer made, once its sentence started playing (or was shown).
public sealed record InterviewerDrawing
{
    /// 1, 2, 3… in the order they were shown; the room applies each once.
    public int Id { get; set; }
    /// Interview seconds when it was shown.
    public double At { get; set; }
    public BoardDrawing Drawing { get; set; }

    public InterviewerDrawing(int id, double at, BoardDrawing drawing)
    {
        Id = id; At = at; Drawing = drawing;
    }
}
