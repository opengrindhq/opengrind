using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Tags the talker may put at the start of a reply.
[JsonConverter(typeof(RawEnum<ControlTag>))]
public enum ControlTag
{
    [JsonStringEnumMemberName("WAIT")] Wait,
    [JsonStringEnumMemberName("TO_CODING")] ToCoding,
    [JsonStringEnumMemberName("TO_TESTING")] ToTesting,
    [JsonStringEnumMemberName("TO_FOLLOWUPS")] ToFollowUps,
    [JsonStringEnumMemberName("TO_WRAPUP")] ToWrapUp,
    [JsonStringEnumMemberName("END")] End,
    [JsonStringEnumMemberName("NEED_THINKER")] NeedThinker,
    /// A walkthrough with code: the learner writes it themselves from here (`InterviewEngine.BeginYourTurn`).
    [JsonStringEnumMemberName("YOUR_TURN")] YourTurn,
}

/// Swift's `extension`s of `ControlTag`: its members past the raw value.
public static class ControlTagExtensions
{
    private static readonly Dictionary<string, ControlTag> DesignAliases = new()
    {
        ["TODESIGN"] = ControlTag.ToCoding, ["TODEEPDIVE"] = ControlTag.ToTesting, ["TOTRADEOFFS"] = ControlTag.ToFollowUps,
    };

    private static string Letters(string text) => string.Concat(Characters.Of(text).Where(Characters.IsLetter));

    extension(ControlTag tag)
    {
        /// The phase a `TO_*` tag asks for.
        public Phase? TargetPhase => tag switch
        {
            ControlTag.ToCoding => Phase.Coding,
            ControlTag.ToTesting => Phase.Testing,
            ControlTag.ToFollowUps => Phase.FollowUps,
            ControlTag.ToWrapUp => Phase.WrapUp,
            _ => null,
        };

        public string RawValue => RawEnum.Of(tag);

        public string Literal => $"[{RawEnum.Of(tag)}]";

        /// Swift's `literal(for:)`: the tag as a prompt of this format writes it. A system design interview has no coding or
        /// testing to move to, so it says what it is moving to. They read as the same tags.
        public string LiteralFor(SessionFormat format)
        {
            if (format != SessionFormat.SystemDesign) return tag.Literal;
            return tag switch
            {
                ControlTag.ToCoding => "[TO_DESIGN]",
                ControlTag.ToTesting => "[TO_DEEP_DIVE]",
                ControlTag.ToFollowUps => "[TO_TRADEOFFS]",
                _ => tag.Literal,
            };
        }
    }

    extension(ControlTag)
    {
        /// Swift's `init?(loose:)`: reads a tag the way a model may misspell it: any case, with spaces, hyphens or extra
        /// underscores ("to coding", "TO-FOLLOW-UPS", "To_Wrap_Up"). Only letters are compared.
        public static ControlTag? Loose(string text)
        {
            var key = Letters(text.ToUpperInvariant());
            foreach (var tag in RawEnum.AllCases<ControlTag>())
            {
                if (Letters(RawEnum.Of(tag)) == key) return tag;
            }
            return DesignAliases.TryGetValue(key, out var alias) ? alias : null;
        }
    }
}

/// Parses the talker's streamed reply into control tags and speakable sentences.
///
/// - A tag at the very start (after whitespace) is the reply's control tag. Misspellings
///   ("[to coding]") count. The only other tag the engine acts on is an `[END]` later in the reply (`.lateEnd`): a small
///   model writes it after its goodbye (18 Nov). An `[END]` glued to a word ("Thanks[END]") stays a stray.
/// - Any other tag-like bracket group, anywhere, is a stray: removed from speech, reported as
///   `.strayTag` for the log, and never acted on. Tag-like means a control tag (however spelled), a group that starts with one
///   ("[WAIT — they're thinking]"), or a capitalised label ("[NOTE]", "[PHASE: CODING]"). After a letter or digit only
///   the first two count, so `dp[MAX_N]` and `nums[i]` stay code.
/// - A `[BOARD …]` group anywhere is a drawing (`BoardDrawing`), reported as `.board` just before the
///   sentence it sits in, with how many of its words come first, or before the next sentence when
///   it follows a finished one. Tags after the last sentence come last. It is never spoken. A `[CODE …]` group (`CodeLines`)
///   is read the same way, so the lines it names are marked as the voice reaches them.
/// - A walkthrough's step tag (`[STEP 4]`, `LessonOutline.Tag`) before the reply's first words, board and control tags aside,
///   is reported as `.step`. It is not a `ControlTag`: it carries a number. One written late, within or just after the first
///   sentence ("Now one request through every box. [STEP 9]"), still opens its step, as if it stood first: dropped, the step
///   never showed in the list (round one of the walkthrough simulations). So does one further on that follows a finished
///   sentence: a reply that closes one step in two or three sentences and then opens the next lost the new step, its board
///   and its frame (story lessons of 13 Dec, six times in two lessons). Inside a later sentence, or a second one, it is a stray.
/// - Short bracketed stage directions ("[laughs]", "[pause]") are dropped silently.
/// - A model's own markup tag ("</think>", "</you>") is a stray too, wherever it stands (`MarkupTag`): the words around it are
///   said. Inline code, comparisons (`a < b`) and generics (`Map<K, V>`) stay.
/// - Fenced code blocks are dropped: the interviewer never reads code aloud.
/// - An unclosed tag-like bracket at the end of the stream (a reply cut by the token cap) is dropped too.
/// - Everything else goes through a streaming `SentenceSegmenter`.
public sealed record TalkerReplyParser
{
    public abstract record Output
    {
        public sealed record Tag(ControlTag Value) : Output;
        /// A tag-like bracket group that wasn't at the start, as written. Never spoken.
        public sealed record StrayTag(string Text) : Output;
        /// An `[END]` that wasn't at the start, as written. Never spoken; the engine ends the interview
        /// after the reply if its guards allow, and the words around it are still said.
        public sealed record LateEnd(string Text) : Output;
        public sealed record Sentence(string Text) : Output;
        /// A `[BOARD …]` tag's contents as written ("BOARD show a"), for the cue reader, or a `[CODE …]` tag's ("CODE 4-9").
        /// Comes before the sentence that carries it; `at` is how many of that sentence's words
        /// come before the tag (0 when it opens the sentence), so it can land on the next word.
        public sealed record Board(string Raw, int At = 0) : Output;
        /// A walkthrough's step tag before the reply's first words: the lesson step, from 1, the reply opens.
        public sealed record Step(int Number) : Output;
    }

    /// Longest bracket group examined in general: longer than any tag, so tags with a few
    /// extra words ("[WAIT — they're still thinking]") are recognised.
    private const int MaxBracket = 40;
    /// Longest group examined when it opens like a tag or a label ("[NOTE: ..."): a model's note to itself can run to a sentence.
    private const int MaxTagLikeBracket = 200;
    /// Longest stage direction ("[clears throat]").
    private const int MaxStageDirection = 24;
    /// Longest `[BOARD …]` tag examined: well past the cue format's longest tag (formats/cues.json tag.longest), so an
    /// over-long one still reaches the cue reader, which refuses it and says why.
    private const int MaxBoardTag = 2600;

    private readonly SentenceSegmenter segmenter;
    private string pending = "";        // raw text not yet classified (partial fence or bracket)
    private bool atStart = true;        // nothing but whitespace (and dropped stage directions) so far
    private bool inFence = false;
    private bool inCode = false;        // inside inline code (`…`)
    private bool tagAfterSpace = false;     // a markup tag was dropped after a space: the space after it goes too
    private string previous = " ";      // last character passed to the segmenter
    private string? lastWritten;        // last non-space character passed to the segmenter
    private bool spaceBeforeBoard = false;  // a space was taken out before a board tag
    private bool wordsYet = false;          // something sayable has been written
    private bool stepGiven = false;         // the reply's step tag has been read
    private int sentenceEnds = 0;           // sentences ended so far: ".", "!" or "?" followed by a space
    /// Board tags read but not yet given out, each with its place counted from the start of the
    /// sentence the segmenter is building: they go out just before the sentence that holds them.
    private List<(string Raw, int At)> waitingBoards = [];

    public TalkerReplyParser(SentenceSegmenter? segmenter = null)
    {
        this.segmenter = segmenter ?? new SentenceSegmenter();
    }

    private static List<Output> Sentences(List<string> sentences) => sentences.Select(s => (Output)new Output.Sentence(s)).ToList();

    public List<Output> Feed(string delta)
    {
        pending += delta;
        return PlaceBoards(Process(final: false));
    }

    public List<Output> Finish()
    {
        var output = Process(final: true);
        if (!inFence) output.AddRange(Sentences(segmenter.Finish()));
        output = PlaceBoards(output);
        // Tags after the last sentence come last.
        output.AddRange(waitingBoards.Select(b => (Output)new Output.Board(b.Raw, b.At)));
        waitingBoards = [];
        return output;
    }

    /// Gives each board tag out just before the sentence it sits in, with its place in that
    /// sentence. A sentence the segmenter cuts at a clause break for length (`softLimit`) takes only
    /// the tags within its own words, and the rest count on from the next piece.
    private List<Output> PlaceBoards(List<Output> outputs)
    {
        var output = new List<Output>();
        foreach (var item in outputs)
        {
            switch (item)
            {
                case Output.Board board:
                    waitingBoards.Add((board.Raw, board.At));
                    break;
                case Output.Sentence sentence:
                    var words = sentence.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
                    output.AddRange(waitingBoards.Where(b => b.At <= words).Select(b => (Output)new Output.Board(b.Raw, b.At)));
                    waitingBoards = waitingBoards.Where(b => b.At > words).Select(b => (b.Raw, b.At - words)).ToList();
                    output.Add(item);
                    break;
                default:
                    output.Add(item);
                    break;
            }
        }
        return output;
    }

    private List<Output> Process(bool final)
    {
        var output = new List<Output>();
        var text = new List<string>();   // classified speech text to hand to the segmenter
        var chars = Characters.Of(pending);
        var i = 0;
        string Slice(int from, int to) => string.Concat(chars.GetRange(from, to - from));
        void FlushText()
        {
            if (text.Count > 0)
            {
                output.AddRange(Sentences(segmenter.Feed(string.Concat(text))));
                text.Clear();
            }
        }
        // Before a board tag: what was written so far goes to the segmenter. If it ends a sentence
        // ("Okay. [BOARD …] Let's…"), that sentence is let go now, so the drawing goes with the
        // next one; otherwise ("Try it on [BOARD …] this array.") with the sentence it sits in. A
        // space just before the tag is taken out, and put back only if words follow it.
        void BoardBoundary()
        {
            if (text.Count > 0 && Characters.IsWhitespace(text[^1]))
            {
                while (text.Count > 0 && Characters.IsWhitespace(text[^1])) text.RemoveAt(text.Count - 1);
                spaceBeforeBoard = true;
            }
            FlushText();
            if (lastWritten is null || ".!?…".Contains(lastWritten, StringComparison.Ordinal))
            {
                output.AddRange(Sentences(segmenter.Finish()));
                spaceBeforeBoard = false;
            }
        }
        while (i < chars.Count)
        {
            var ch = chars[i];
            // Code fences: ``` toggles; content inside is discarded.
            if (ch == "`")
            {
                var j = i;
                while (j < chars.Count && chars[j] == "`") j += 1;
                if (j == chars.Count && !final && j - i < 3) break;   // might become a fence
                if (j - i >= 3)
                {
                    // The info string ("```python") is inside the fence and dropped with it.
                    if (!inFence) FlushText();
                    inFence = !inFence;
                    i = j;
                    atStart = false;
                    continue;
                }
                if (!inFence) { inCode = !inCode; text.AddRange(chars.GetRange(i, j - i)); previous = "`"; lastWritten = "`"; wordsYet = true; }
                i = j;
                continue;
            }
            if (inFence) { i += 1; continue; }

            if (ch == "[")
            {
                // After a letter, digit or closing bracket a bracket is indexing (`nums[i]`).
                var indexing = !atStart && (Characters.IsLetter(previous) || Characters.IsNumber(previous) || previous == "]" || previous == ")");
                var board = OpensBoardTag(chars, i + 1, indexing);
                if (board == BoardOpening.Undecided && !final) break;   // wait for the word
                if (board != BoardOpening.No)
                {
                    if (ClosingBracket(chars, i) is not { } boardClose)
                    {
                        if (chars.Count - i <= MaxBoardTag + 1 && !final) break;   // wait for the rest
                        // Cut off by the token limit, or too long to be a drawing: never spoken.
                        BoardBoundary();
                        output.AddRange(Sentences(segmenter.Finish()));
                        output.Add(new Output.StrayTag(Slice(i, chars.Count)));
                        spaceBeforeBoard = false;
                        i = chars.Count;
                        continue;
                    }
                    BoardBoundary();
                    output.Add(new Output.Board(Slice(i + 1, boardClose), segmenter.PendingWordCount));
                    i = boardClose + 1;
                    continue;
                }
                var tagLike = !indexing && OpensLikeATag(Slice(i + 1, Math.Min(chars.Count, i + 1 + MaxBracket)));
                var limit = tagLike ? MaxTagLikeBracket : MaxBracket;
                var close = chars.IndexOf("]", i, Math.Min(chars.Count, i + limit + 2) - i);
                if (close < 0)
                {
                    if (chars.Count - i <= limit + 1 && !final) break;   // wait for the rest
                    if (final && (tagLike || IsTagFragment(Slice(i + 1, chars.Count), indexing)))
                    {
                        // Cut off mid-tag by the token limit: drop the fragment.
                        FlushText();
                        output.AddRange(Sentences(segmenter.Finish()));
                        output.Add(new Output.StrayTag(Slice(i, chars.Count)));
                        i = chars.Count;
                        continue;
                    }
                    Write(ch, text); atStart = false; i += 1;
                    continue;
                }
                var inner = Slice(i + 1, close);
                var end = close + 1;
                // Before the first words, late within the first sentence or just after it, or after any finished sentence (`.step`).
                var lateStep = wordsYet && (sentenceEnds + (previous.Length == 1 && ".!?".Contains(previous, StringComparison.Ordinal) ? 1 : 0) <= 1
                    || lastWritten is { Length: 1 } && ".!?".Contains(lastWritten, StringComparison.Ordinal));
                if (!indexing && (!wordsYet || lateStep) && !stepGiven && StepNumber(inner) is { } step)
                {
                    FlushText();
                    if (wordsYet) output.AddRange(Sentences(segmenter.Finish()));
                    output.Add(new Output.Step(step));
                    stepGiven = true;
                    spaceBeforeBoard = false;
                    i = end;
                    continue;
                }
                switch (Classify(inner, indexing))
                {
                    case Bracket.TagCase tagCase:
                        // A tag is a boundary: whatever came before it is a finished sentence.
                        FlushText();
                        output.AddRange(Sentences(segmenter.Finish()));
                        // A doubled closing bracket ("[[WAIT]]") goes with the tag.
                        while (end < chars.Count && chars[end] == "]") end += 1;
                        var raw = Slice(i, end);
                        output.Add(atStart ? new Output.Tag(tagCase.Tag)
                            : tagCase.Tag == ControlTag.End && !indexing ? new Output.LateEnd(raw) : new Output.StrayTag(raw));
                        atStart = false;
                        spaceBeforeBoard = false;
                        i = end;
                        break;
                    case Bracket.Stray:
                        FlushText();
                        output.AddRange(Sentences(segmenter.Finish()));
                        output.Add(new Output.StrayTag(Slice(i, end)));
                        atStart = false;
                        spaceBeforeBoard = false;
                        i = end;
                        break;
                    case Bracket.StageDirection:
                        i = end;
                        break;
                    default:
                        for (var c = i; c < end; c++) Write(chars[c], text);
                        atStart = false;
                        i = end;
                        break;
                }
                continue;
            }
            if (ch == "<" && !inCode)
            {
                var glued = !atStart && (Characters.IsLetter(previous) || Characters.IsNumber(previous));
                var (read, length) = MarkupTag(chars, i, lastWritten, glued, final);
                if (read == Markup.Undecided) break;   // wait for the rest
                if (read == Markup.Tag)
                {
                    // After a finished sentence it is a boundary, as a stray bracket tag is.
                    if (lastWritten is not null && ".!?…".Contains(lastWritten, StringComparison.Ordinal))
                    {
                        FlushText();
                        output.AddRange(Sentences(segmenter.Finish()));
                    }
                    output.Add(new Output.StrayTag(Slice(i, i + length)));
                    tagAfterSpace = Characters.IsWhitespace(previous);
                    i += length;
                    continue;
                }
            }
            if (tagAfterSpace)
            {
                tagAfterSpace = false;
                if (Characters.IsWhitespace(ch)) { i += 1; continue; }
            }
            if (atStart && Characters.IsWhitespace(ch)) { i += 1; continue; }
            atStart = false;
            Write(ch, text);
            i += 1;
        }
        // Trailing spaces wait for what follows them: a board tag next takes one away.
        var held = new List<string>();
        if (!final)
        {
            while (text.Count > 0 && Characters.IsWhitespace(text[^1]))
            {
                held.Insert(0, text[^1]);
                text.RemoveAt(text.Count - 1);
            }
        }
        FlushText();
        pending = string.Concat(held) + (i < chars.Count ? Slice(i, chars.Count) : "");
        if (final && pending.Length > 0 && !inFence)
        {
            output.AddRange(Sentences(segmenter.Feed(pending)));
            pending = "";
        }
        return output;
    }

    /// Appends a character of speech, putting back the space a board tag took out before it
    /// unless the character is punctuation ("on this array [BOARD …]." says "on this array.").
    private void Write(string ch, List<string> text)
    {
        if (spaceBeforeBoard)
        {
            spaceBeforeBoard = false;
            if (!".,!?;:…)".Contains(ch, StringComparison.Ordinal) && !Characters.IsWhitespace(ch)) text.Add(" ");
        }
        if (Characters.IsWhitespace(ch) && previous.Length == 1 && ".!?".Contains(previous, StringComparison.Ordinal)) sentenceEnds += 1;
        text.Add(ch);
        previous = ch;
        if (!Characters.IsWhitespace(ch)) { lastWritten = ch; wordsYet = true; }
    }

    /// "STEP 4", "step: 4", "Step #4": a step tag's number, written in any case.
    internal static int? StepNumber(string inner)
    {
        var t = inner.Trimmed.ToUpperInvariant();
        if (!t.StartsWith("STEP", StringComparison.Ordinal)) return null;
        var rest = Characters.Of(t[4..]).SkipWhile(c => c is " " or ":" or "#" or "_").ToList();
        if (rest.Count == 0 || rest.Count > 3 || !rest.All(Characters.IsNumber)) return null;
        return int.TryParse(string.Concat(rest), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number)
            ? number : null;
    }

    internal enum Markup { No, Undecided, Tag }

    /// The names models give the parts of a reply: their tags are strays wherever they stand, opening or closing.
    private static readonly HashSet<string> ReplyMarkup = ["think", "thinking", "thought", "reasoning", "you", "assistant", "user", "system"];
    /// Longest name of a markup tag examined: speech waits for its end.
    private const int MaxMarkupName = 24;

    /// Whether a "<" opens a stray markup tag: an opening or closing tag of `ReplyMarkup`, or any other closing tag that stands
    /// where no sentence is under way (a judged lesson said "</you>" and "</think>" aloud after a full stop). Another closing tag
    /// inside a sentence is the subject ("close it with </div>"). `last` is the last character said; `glued`, that a letter or
    /// digit stands right before it: an opening tag there is a generic (`List<user>`). A closing tag the token limit cut off counts as whole.
    /// `rest` starts at `from`; the length is the tag's, 0 without one.
    internal static (Markup Read, int Length) MarkupTag(List<string> rest, int from, string? last, bool glued, bool final)
    {
        var i = from + 1;
        var closing = i < rest.Count && rest[i] == "/";
        if (closing) i += 1;
        var start = i;
        while (i < rest.Count && i - start <= MaxMarkupName && (Characters.IsLetter(rest[i]) || rest[i] is "_" or "-")) i += 1;
        if (i - start > MaxMarkupName) return (Markup.No, 0);
        var name = string.Concat(rest.GetRange(start, i - start));
        var whole = i < rest.Count;
        if (!whole && !final) return (Markup.Undecided, 0);
        if (whole ? rest[i] != ">" || name.Length == 0 : !closing) return (Markup.No, 0);
        var known = ReplyMarkup.Contains(name.ToLowerInvariant());
        var between = last is null || ".!?…\"”’)".Contains(last, StringComparison.Ordinal);
        if (!(closing ? known || between : known && !glued)) return (Markup.No, 0);
        return (Markup.Tag, i - from + (whole ? 1 : 0));
    }

    internal enum BoardOpening { No, Undecided, Yes }

    /// Whether a bracket group opens with the word BOARD ("[BOARD array…", "[board: note…") or CODE ("[CODE Board.java:4-9]"),
    /// or can't tell yet. After a letter or digit (`foo[BOARD …]`) only in capitals, as other tags. `rest` starts at `from`.
    internal static BoardOpening OpensBoardTag(List<string> rest, int from, bool indexing)
    {
        (string Word, Func<string, bool> IsTag)[] words = [(BoardDrawing.TagWord, BoardDrawing.IsTag), (CodeLines.TagWord, CodeLines.IsTag)];
        var undecided = false;
        var start = from;
        while (start < rest.Count && rest[start] == " ") start += 1;
        foreach (var (word, isTag) in words)
        {
            var take = Math.Min(rest.Count - start, Characters.Count(word) + 1);
            var text = take > 0 ? string.Concat(rest.GetRange(start, take)) : "";
            var read = indexing ? text : text.ToUpperInvariant();
            if (take <= Characters.Count(word))
            {
                if (word.StartsWith(read, StringComparison.Ordinal)) undecided = true;
            }
            else if (read.StartsWith(word, StringComparison.Ordinal) && isTag(text))
            {
                return BoardOpening.Yes;
            }
        }
        return undecided ? BoardOpening.Undecided : BoardOpening.No;
    }

    /// The bracket closing the group opened at `start`, counting nested brackets (a model may write
    /// `[BOARD array [9, 4, 6]]`), within `maxBoardTag` characters.
    internal static int? ClosingBracket(List<string> chars, int start)
    {
        var depth = 0;
        var i = start;
        while (i < chars.Count && i - start <= MaxBoardTag + 1)
        {
            if (chars[i] == "[") depth += 1;
            if (chars[i] == "]")
            {
                depth -= 1;
                if (depth == 0) return i;
            }
            i += 1;
        }
        return null;
    }

    private abstract record Bracket
    {
        public sealed record TagCase(ControlTag Tag) : Bracket;
        public sealed record Stray : Bracket;
        public sealed record StageDirection : Bracket;
        public sealed record Text : Bracket;
    }

    /// What a bracket group's contents are. `indexing` is true when the bracket follows a
    /// letter, digit or closing bracket, where only things that are clearly tags count.
    private static Bracket Classify(string inner, bool indexing)
    {
        if (indexing)
        {
            // `arr[end]` is code; `answer[WAIT]` is a tag glued to a word.
            if (!IsCapitals(inner) || (ControlTag.Loose(inner) ?? LeadingTag(inner)) is not { } glued) return new Bracket.Text();
            return new Bracket.TagCase(glued);
        }
        if ((ControlTag.Loose(inner) ?? LeadingTag(inner)) is { } tag) return new Bracket.TagCase(tag);
        if (StepNumber(inner) is not null) return new Bracket.Stray();
        if (IsCapitals(inner) || IsLabelled(inner) || StartsWithTagWords(inner)) return new Bracket.Stray();
        if (IsStageDirection(inner)) return new Bracket.StageDirection();
        return new Bracket.Text();
    }

    private static bool IsLetterOrUnderscore(string c) => Characters.IsLetter(c) || c == "_";
    private static bool IsUnderscoreOrUpper(string c) => c == "_" || Characters.IsUppercase(c);

    /// The first word of a group, so far, looks like a tag or a label: capitals ("[NOTE",
    /// "[TO_CODING") or a control tag's words in any case ("[wait,", "[to coding"). Decides how
    /// far to look for the closing bracket.
    private static bool OpensLikeATag(string rest)
    {
        var text = Characters.Of(rest).SkipWhile(c => c == " ").ToList();
        var word = text.TakeWhile(IsLetterOrUnderscore).ToList();
        if (word.Count(Characters.IsLetter) < 2) return false;
        if (word.All(IsUnderscoreOrUpper)) return true;
        return StartsWithTagWords(string.Concat(text));
    }

    /// "[wait, they're still going]", "[to coding now]": the group's first one to three words,
    /// in any case, spell a control tag, and something follows. Such a group is never speech,
    /// but only an exact tag at the start of the reply is honoured.
    private static bool StartsWithTagWords(string inner)
    {
        var words = new List<string>();
        var current = "";
        foreach (var c in Characters.Of(inner))
        {
            if (IsLetterOrUnderscore(c)) current += c;
            else if (current.Length > 0) { words.Add(current); current = ""; }
        }
        if (current.Length > 0) words.Add(current);
        if (words.Count <= 1) return false;
        for (var n = 1; n <= Math.Min(3, words.Count - 1); n++)
        {
            if (ControlTag.Loose(string.Concat(words.Take(n))) is not null) return true;
        }
        return false;
    }

    /// "[NOTE: ask about k]", "[PHASE - coding]": a capitalised label, then a colon or dash.
    private static bool IsLabelled(string inner)
    {
        var trimmed = Characters.Of(inner.Trimmed);
        var label = trimmed.TakeWhile(IsLetterOrUnderscore).ToList();
        if (label.Count(Characters.IsLetter) < 2 || !label.All(IsUnderscoreOrUpper)) return false;
        var after = string.Concat(trimmed.Skip(label.Count)).Trimmed;
        return after.Length > 0 && ":-—–".Contains(Characters.Prefix(after, 1), StringComparison.Ordinal);
    }

    /// "[WAIT — they're thinking]": a group whose first word, in capitals, is a tag.
    private static ControlTag? LeadingTag(string inner)
    {
        var trimmed = Characters.Of(inner.Trimmed);
        var wordChars = trimmed.TakeWhile(IsLetterOrUnderscore).ToList();
        var word = string.Concat(wordChars);
        if (wordChars.Count < 3 || wordChars.Count >= trimmed.Count || !wordChars.All(IsUnderscoreOrUpper)) return null;
        var next = trimmed[wordChars.Count];
        if (Characters.IsLetter(next)) return null;
        return RawEnum.Parse<ControlTag>(word) ?? (word.Contains('_') ? ControlTag.Loose(word) : null);
    }

    /// "[NOTE]", "[PHASE: CODING]", "[TO_FOLLOW_UPS]": capitals, digits and separators only,
    /// with at least two letters.
    private static bool IsCapitals(string inner)
    {
        var t = Characters.Of(inner.Trimmed);
        if (t.Count(Characters.IsLetter) < 2) return false;
        return t.All(c => (Characters.IsLetter(c) && Characters.IsUppercase(c)) || Characters.IsNumber(c) || " _-:/".Contains(c, StringComparison.Ordinal));
    }

    /// "[laughs]", "[pause]", "[thinking]": letters, spaces, hyphens, underscores only.
    private static bool IsStageDirection(string inner)
    {
        var chars = Characters.Of(inner);
        return chars.Count >= 3 && chars.Count <= MaxStageDirection
            && chars.All(c => Characters.IsLetter(c) || c is " " or "-" or "_");
    }

    /// The start of a tag cut off by the end of the stream: "TO_COD", "WAI", "PHASE: CO". Not
    /// "0, n)" (a half-open range), however many of its letters a tag starts with.
    private static bool IsTagFragment(string inner, bool indexing)
    {
        var t = inner.Trimmed;
        if (t.Length == 0) return !indexing;
        var chars = Characters.Of(t);
        if (!chars.All(c => Characters.IsLetter(c) || c is "_" or " " or "-")) return !indexing && IsCapitals(t);
        var letters = string.Concat(Characters.Of(t.ToUpperInvariant()).Where(Characters.IsLetter));
        var prefixOfTag = letters.Length > 0 && RawEnum.AllCases<ControlTag>()
            .Any(tag => string.Concat(RawEnum.Of(tag).Where(char.IsLetter)).StartsWith(letters, StringComparison.Ordinal));
        if (indexing) return prefixOfTag && chars.All(c => (Characters.IsLetter(c) && Characters.IsUppercase(c)) || c == "_");
        return prefixOfTag || IsCapitals(t);
    }
}
