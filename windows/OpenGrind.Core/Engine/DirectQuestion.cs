namespace OpenGrind.Core;

/// A candidate turn that asks the interviewer something and waits for the answer. When the
/// talker answers such a turn with `[WAIT]`, the engine asks it once more, directed to answer
///. In the first recorded interview the talker answered
/// "What do you think?" with `[WAIT]`, and the candidate sat in silence for 38 s until "Hello,
/// are you there?".
///
/// Only the turn's last sentence is read: a question followed by more words was answered by the
/// candidate or abandoned ("Should I use a map? No, a variable is enough."). Trailing hesitations
/// ("Um.") are skipped; "Yeah." and "Okay." are not, since they can be the candidate's own answer.
///
/// Candidates also ask themselves questions while thinking aloud, mostly in coding and testing
/// ("What do I need here?", "Is this i or i minus one?"). So:
/// - `phrases` count anywhere in the sentence, in any phase: they can only be said to someone else
///   ("what do you think", "are you there", "does that make sense", "is that right").
/// - `openers` count at the start of the sentence, after fillers, in any phase: permission or a
///   request ("can I…", "should I…", "could you…"). Speech recognition often drops the "?" from
///   these, so it isn't needed.
/// - `secondPersonVerbs` ("you think", "to you") count in a sentence that ends with "?".
/// - Outside coding and testing, any other sentence that ends with "?" counts too ("Can the prices
///   be negative?"), unless it is a question about the candidate's own next step ("What do I do
///   with the minimum?", "Where was I?", "What else?").
public sealed record DirectQuestionSettings
{
    public bool Enabled { get; set; } = true;
    public List<string> Phrases { get; set; } =
    [
        "what do you think", "what do you reckon", "what would you", "what do you mean", "what did you mean",
        "what did you say", "are you there", "are you still there", "you still there", "can you hear me",
        "could you hear me", "do you hear me", "does that make sense", "does this make sense", "does it make sense",
        "is that right", "is this right", "is that correct", "is this correct", "is that okay", "is this okay",
        "is that ok", "is this ok", "is that fine", "is this fine", "is that alright", "is that good", "is this good",
        "does that sound", "does this sound", "does that look", "does this look", "does that seem", "does this seem",
        "on the right track", "any feedback", "your feedback", "any thoughts", "your thoughts", "any hints",
        "give me a hint",
    ];
    public List<string> Openers { get; set; } =
    [
        "can i", "could i", "may i", "should i", "shall i", "am i allowed", "am i supposed", "is it okay if",
        "is it ok if", "is it fine if", "is it alright if", "would it be okay", "would it be ok", "would it be fine",
        "do i need to", "do i have to", "do we need to", "do we have to", "can we", "could we", "should we",
        "shall we", "are we allowed", "can you", "could you", "would you", "will you", "do you", "did you",
        "are you", "have you", "were you",
    ];
    public List<string> SecondPersonVerbs { get; set; } =
    [
        "to you", "you think", "you mean", "you want", "you need", "you like", "you prefer", "you expect", "you say",
        "you said",
    ];
    /// Phases where most questions are the candidate thinking aloud: only the forms above count.
    public HashSet<Phase> ThinkingAloudPhases { get; set; } = [Phase.Coding, Phase.Testing];

    public DirectQuestionSettings() { }

    /// The turn ends by asking the interviewer something.
    public bool AsksTheInterviewer(string text, Phase phase)
    {
        if (!Enabled || LastSentence(text) is not { } sentence) return false;
        var words = sentence.Words;
        // "Hello?" after a long silence: are you there.
        if (words.All(Greetings.Contains)) return true;
        var spaced = " " + string.Join(" ", words) + " ";
        if (Phrases.Any(p => spaced.Contains($" {p} ", StringComparison.Ordinal))) return true;
        var lead = words.SkipWhile(LeadingFillers.Contains).ToList();
        var leadSpaced = string.Join(" ", lead) + " ";
        if (Openers.Any(o => leadSpaced.StartsWith(o + " ", StringComparison.Ordinal))) return true;
        if (!sentence.IsQuestion) return false;
        if (SecondPersonVerbs.Any(v => spaced.Contains($" {v} ", StringComparison.Ordinal))) return true;
        if (ThinkingAloudPhases.Contains(phase)) return false;
        return !AsksThemselves(lead);
    }

    internal sealed record Sentence
    {
        public List<string> Words { get; set; }
        public bool IsQuestion { get; set; }

        public Sentence(List<string> words, bool isQuestion)
        {
            Words = words; IsQuestion = isQuestion;
        }
    }

    /// The last sentence that isn't only hesitation, as lowercased words.
    internal static Sentence? LastSentence(string text)
    {
        var sentences = new List<Sentence>();
        var current = new System.Text.StringBuilder();
        var chars = Characters.Of(text.ToLowerInvariant().Replace("’", "'"));
        for (var i = 0; i < chars.Count; i++)
        {
            var ch = chars[i];
            current.Append(ch);
            var ends = ch == "?" || ch == "!" || ch == "." || ch == "…";
            if (ends && (i + 1 == chars.Count || Characters.IsWhitespace(chars[i + 1])))
            {
                sentences.Add(new Sentence(current.ToString().SpokenWords, ch == "?"));
                current.Clear();
            }
        }
        if (current.ToString().Trimmed.Length > 0) sentences.Add(new Sentence(current.ToString().SpokenWords, false));
        return sentences.LastOrDefault(s => s.Words.Count > 0 && !s.Words.All(Hesitations.Contains));
    }

    /// "What do I do next?", "Where was I?", "What else?": the candidate's own next step. Not a
    /// question about what's expected of them ("What am I supposed to return?").
    internal static bool AsksThemselves(List<string> lead)
    {
        if (lead.Count == 0 || !WhWords.Contains(lead[0]) || lead.Any(RequirementWords.Contains)) return false;
        var rest = string.Join(" ", lead.Skip(1).Take(2));
        return SelfDirected.Any(s => rest == s || rest.StartsWith(s + " ", StringComparison.Ordinal));
    }

    internal static readonly HashSet<string> Greetings = ["hello", "hi", "hey"];
    internal static readonly HashSet<string> RequirementWords = ["supposed", "allowed", "assume", "expected", "expect", "should"];
    internal static readonly HashSet<string> Hesitations = ["um", "uh", "hmm", "hm", "mm", "mmm", "mhm", "er", "erm", "ah", "oh", "so"];
    internal static readonly HashSet<string> LeadingFillers =
    [
        .. Hesitations,
        "okay", "ok", "and", "but", "yeah", "yes", "well", "alright", "right", "then", "also", "actually", "sorry",
        "hey", "hi", "hello", "like", "just", "wait", "now",
    ];
    internal static readonly HashSet<string> WhWords = ["what", "what's", "whats", "how", "where", "where's", "why", "when", "which", "who"];
    internal static readonly List<string> SelfDirected =
    [
        "do i", "did i", "can i", "could i", "am i", "was i", "have i", "else", "next", "now", "is next",
    ];

    /// Swift's synthesized `==`: the lists and the phases by content.
    public bool Equals(DirectQuestionSettings? other) =>
        other is not null && Enabled == other.Enabled && Phrases.SequenceEqual(other.Phrases) && Openers.SequenceEqual(other.Openers)
        && SecondPersonVerbs.SequenceEqual(other.SecondPersonVerbs) && ThinkingAloudPhases.SetEquals(other.ThinkingAloudPhases);

    public override int GetHashCode() => HashCode.Combine(Enabled, Phrases.Count, Openers.Count, SecondPersonVerbs.Count);
}
