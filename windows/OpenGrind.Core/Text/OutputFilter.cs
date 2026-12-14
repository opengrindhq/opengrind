using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// The last check on every interviewer sentence before it is spoken
///. It works sentence by sentence so it can sit in the
/// streaming path: the first sentence is filtered and spoken while the model is still
/// writing the second.
///
/// It strips formatting the voice can't say, removes or rewrites praise, drops sentences
/// that break character, name internal material or talk about the candidate instead of to
/// them, blocks `neverReveal` phrases until the hint ladder has reached them, and caps the
/// length of a turn.
public sealed record OutputFilter
{
    public sealed record Settings
    {
        /// Per-turn caps outside intro and wrap-up.
        public int MaxSentences { get; set; }
        public int MaxWords { get; set; }
        /// Caps for intro (presenting the problem) and wrap-up (closing), which run longer.
        public int LongFormMaxSentences { get; set; }
        public int LongFormMaxWords { get; set; }
        /// The opening's own caps, when it carries more than the long form allows: a stepped lesson's states the whole
        /// question (13 Dec: cut at five sentences, its numbers were never said and their notes never went up). Null: the long form.
        public int? OpeningMaxSentences { get; set; }
        public int? OpeningMaxWords { get; set; }
        /// A walkthrough's answer to a short turn of theirs (at most `ShortTurnWords` words: "So it's the cache, right?"), which
        /// otherwise ran to a full stretch of sixty to seventy-five words. A carry-on keeps the stretch's caps.
        public int ShortTurnWords { get; set; } = 10;
        public int ShortAnswerMaxSentences { get; set; } = 2;
        public int ShortAnswerMaxWords { get; set; } = 45;
        /// The interviewer's name: a line that starts with it and a colon ("Sam: Hmm.") is a script's label, not speech.
        public string? OwnName { get; set; } = null;
        /// Prompts that tell the truth when sincerely asked may say "I'm an AI"; older prompts may not.
        public bool HonestAboutAI { get; set; } = false;
        /// A Build interview keeps its verdict on the design for the report: a sentence that grades the design
        /// as it is made ("That's the direction.") is dropped, as praise is.
        public bool HoldsDesignVerdict { get; set; } = false;
        /// A Codebase interview's voice never tells the candidate what to run, open or build, never says its own plan aloud, and
        /// never says the candidate's last turn back as its own line.
        public bool HoldsHands { get; set; } = false;
        /// A Codebase voice, interview or help, never says the candidate's last turn back as its own line. Help's teacher may tell
        /// them what to run, so it has this alone; an interview's has it with the rest of `holdsHands`.
        public bool DropsEchoes { get; set; } = false;
        /// A Socratic lesson's reply ends on its question: past the cap, the first sentence that asks one (at most
        /// `ClosingQuestionMostWords` words) is still said, and nothing after it. Cut at four sentences, the question at a reply's
        /// end was what a cap lost.
        public bool KeepsClosingQuestion { get; set; } = false;
        public int ClosingQuestionMostWords { get; set; } = 25;

        public Settings(int maxSentences = 3, int maxWords = 60, int longFormMaxSentences = 8, int longFormMaxWords = 150)
        {
            MaxSentences = maxSentences; MaxWords = maxWords;
            LongFormMaxSentences = longFormMaxSentences; LongFormMaxWords = longFormMaxWords;
        }
    }

    /// What the filter needs to know about the moment.
    public sealed record Context
    {
        public Phase Phase { get; set; }
        /// Highest hint level the interviewer may have given by the end of this turn.
        public int HintLevelReached { get; set; }
        private string candidateText = "";
        /// Everything the candidate has said or typed. A phrase they used first is not a leak.
        public string CandidateText
        {
            get => candidateText;
            set { candidateText = value; SaidWords = LeakWords.Of(value); }
        }
        /// `candidateText` as the leak check reads it, worked out once rather than per sentence.
        internal List<string> SaidWords { get; private set; } = [];
        /// The interviewer's last few lines, so a neutral line isn't said twice running.
        public List<string> RecentLines { get; set; } = [];
        /// What the candidate said last, since the interviewer last spoke: a line that only says it back is dropped.
        public string LastCandidateTurn { get; set; } = "";
        /// Keep the locked words held through wrap-up, which lifts them otherwise: help's wrap-up before the solution is shown
        ///.
        public bool HoldsThroughWrapUp { get; set; } = false;
        /// A Learn session: a neutral line is a teacher's, not an interviewer's.
        public bool Teaching { get; set; } = false;
        /// A walkthrough: the teacher explains, so its neutral line carries on rather than asks.
        public bool Walking { get; set; } = false;

        public Context(Phase phase, int hintLevelReached = 0, string candidateText = "", List<string>? recentLines = null)
        {
            Phase = phase; HintLevelReached = hintLevelReached; CandidateText = candidateText;
            RecentLines = recentLines ?? [];
        }
    }

    /// A `neverReveal` phrase and the hint level that unlocks it.
    public sealed record LockedPhrase
    {
        public string Phrase { get; set; }
        /// The lowest hint level whose text contains the phrase; null if no hint does, in
        /// which case only the candidate saying it (or wrap-up) unlocks it.
        public int? UnlockLevel { get; set; }
        /// The phrase as the leak check reads it (`LeakWords`).
        internal List<string> Words { get; set; }

        internal LockedPhrase(string phrase, int? unlockLevel, List<string> words)
        {
            Phrase = phrase; UnlockLevel = unlockLevel; Words = words;
        }
    }

    [JsonConverter(typeof(RawEnum<DropReason>))]
    public enum DropReason
    {
        Empty, Praise, AiIdentity, InternalTerm, Narration, Leak, LengthCap,
        /// A Codebase voice telling the candidate what to do, saying its own plan, or saying their turn back.
        Directing,
    }

    public abstract record Verdict
    {
        public sealed record Keep(string Text) : Verdict;
        public sealed record Drop(DropReason Reason) : Verdict;
    }

    /// Swift's `settings`: a member can't share its name with the nested type in C#.
    public Settings FilterSettings { get; set; }
    public List<LockedPhrase> LockedPhrases { get; init; }

    public OutputFilter(IEnumerable<string> neverReveal, IEnumerable<Hint> hints, Settings? settings = null)
    {
        FilterSettings = settings ?? new Settings();
        var hintWords = hints.Select(h => (Level: h.Level, Words: LeakWords.Of(h.Text))).ToList();
        LockedPhrases = neverReveal.Where(p => p.Trimmed.Length > 0).Select(phrase =>
        {
            var words = LeakWords.Of(phrase);
            var levels = hintWords.Where(h => LeakWords.Contains(h.Words, words)).Select(h => h.Level).ToList();
            return new LockedPhrase(phrase, levels.Count == 0 ? null : levels.Min(), words);
        }).ToList();
    }

    public OutputFilter(ProblemDossier dossier, Settings? settings = null)
        : this(dossier.NeverReveal, dossier.Hints, settings) { }

    // MARK: - Single sentence

    /// Cleans one sentence. Length caps are a per-turn concern and live in `Session`.
    public Verdict Clean(string sentence, Context context)
    {
        var s = WithoutSpeechLabel(StripFormatting(sentence));
        if (FilterSettings.OwnName is { Length: > 0 } name && s.ToLowerInvariant().StartsWith(name.ToLowerInvariant() + ":", StringComparison.Ordinal))
        {
            s = s[(name.Length + 1)..].Trimmed.CapitalizingFirstLetter();
        }
        // "Ask about the parser: what happens to..." is a note's own label in front of the question; the question is kept.
        if (FilterSettings.HoldsHands && Rx.Matches(AskLabel, s))
        {
            s = Rx.Replace(AskLabel, s, "").Trimmed.CapitalizingFirstLetter();
        }
        if (s.Length == 0 || !Characters.Of(s).Any(c => Characters.IsLetter(c) || Characters.IsNumber(c))) return new Verdict.Drop(DropReason.Empty);

        if (!FilterSettings.HonestAboutAI && Rx.Matches(AiIdentity, s)) return new Verdict.Drop(DropReason.AiIdentity);
        if (Rx.Matches(InternalTerms, s)) return new Verdict.Drop(DropReason.InternalTerm);
        if (Narrates(s)) return new Verdict.Drop(DropReason.Narration);
        if (context.LastCandidateTurn.Length > 0 && ReportsTheirTurn.IsMatch(s) && !SecondPerson.IsMatch(s)) return new Verdict.Drop(DropReason.Narration);
        if ((FilterSettings.HoldsHands || FilterSettings.DropsEchoes) && context.Phase != Phase.Intro && context.Phase != Phase.WrapUp
            && context.Phase != Phase.Ended)
        {
            if (FilterSettings.HoldsHands && (Rx.Matches(Directs, s) || Rx.Matches(Announces, s))) return new Verdict.Drop(DropReason.Directing);
            if (Echoes(s, context.LastCandidateTurn)) return new Verdict.Drop(DropReason.Directing);
        }

        if (RewritePraise(s) is not { } rewritten) return new Verdict.Drop(DropReason.Praise);
        s = rewritten;
        if (Rx.Matches(EmbeddedPraise, s)) return new Verdict.Drop(DropReason.Praise);

        if (FilterSettings.HoldsDesignVerdict && Rx.Matches(DesignVerdict, s)) return new Verdict.Drop(DropReason.Praise);
        if (Leaks(s, context)) return new Verdict.Drop(DropReason.Leak);
        return new Verdict.Keep(s);
    }

    /// True if the sentence contains a phrase that is still locked. The sentence is read as it
    /// will be heard, identifiers split into words (`LeakWords`).
    public bool Leaks(string sentence, Context context)
    {
        if (!(context.Phase < Phase.WrapUp || context.HoldsThroughWrapUp)) return false;
        var locked = LockedPhrases.Where(phrase =>
        {
            if (phrase.UnlockLevel is { } level && level <= context.HintLevelReached) return false;
            return !LeakWords.Contains(context.SaidWords, phrase.Words);
        }).ToList();
        if (locked.Count == 0) return false;
        var words = LeakWords.Of(sentence);
        return locked.Any(p => LeakWords.Contains(words, p.Words));
    }

    /// The part of the editor that counts as the candidate's own words (`OwnCode`): not a line
    /// the starter code has too. A starter line they changed is theirs, and so is a comment they wrote.
    public static string OwnCode(string code, string starter) =>
        string.Join("\n", global::OpenGrind.Core.OwnCode.Lines(code, starter));

    // MARK: - Turn

    /// Filters one turn sentence by sentence, enforcing the length cap.
    public sealed record Session
    {
        public OutputFilter Filter { get; }
        public Context Context { get; }
        public List<string> Kept { get; private set; } = [];
        public List<DropReason> Dropped { get; private set; } = [];
        private int words = 0;
        private bool capped = false;
        /// A question was said past the cap (`Settings.KeepsClosingQuestion`): nothing more is.
        private bool askedPastCap = false;
        /// The sentence just cut by the cap, said after all if the closing question comes next: cut alone, "Now say there's
        /// only one copy, and a cache node dies." left "What happens next?" asking about nothing (13 Dec).
        private string? heldSetup;
        /// The reply answers a short turn of theirs: the short answer's caps (`Settings.ShortAnswerMaxWords`).
        public bool ShortAnswer { get; set; } = false;
        /// The reply runs long whatever the phase: a walkthrough's recap, written while the stage is still the lesson's.
        public bool LongForm { get; set; } = false;
        /// Sentences kept before the stretch the caps now count (`StartStretch`).
        private int stretchStart = 0;

        internal Session(OutputFilter filter, Context context)
        {
            Filter = filter;
            Context = context;
        }

        private (int Sentences, int Words) Limits
        {
            get
            {
                var s = Filter.FilterSettings;
                if (ShortAnswer) return (s.ShortAnswerMaxSentences, s.ShortAnswerMaxWords);
                if (Context.Phase == Phase.Intro && s.OpeningMaxSentences is { } sentences && s.OpeningMaxWords is { } words) return (sentences, words);
                return LongForm || Context.Phase == Phase.Intro || Context.Phase == Phase.WrapUp
                    ? (s.LongFormMaxSentences, s.LongFormMaxWords) : (s.MaxSentences, s.MaxWords);
            }
        }

        /// A lesson step opens here, at the reply's start or after a sentence or two that closed the step before: what follows
        /// is a stretch of its own, under the long caps when `longCaps` (a stepped lesson's frame, board and question, or the
        /// recap). Counted with what came before, the new step lost its frame, board and numbers to the cap and its bare
        /// question was asked (13 Dec).
        public void StartStretch(bool longCaps)
        {
            stretchStart = Kept.Count;
            words = 0;
            capped = false;
            askedPastCap = false;
            heldSetup = null;
            ShortAnswer = false;
            if (longCaps) LongForm = true;
        }

        /// Returns the sentence to speak, or null if it was dropped.
        /// A sentence that asks: it ends on a question mark, closing quotes and brackets aside.
        internal static bool Asks(string text)
        {
            var end = text.Length;
            while (end > 0 && (char.IsWhiteSpace(text[end - 1]) || "\"'”’)".Contains(text[end - 1]))) end--;
            return end > 0 && text[end - 1] == '?';
        }

        public string? Process(string sentence)
        {
            if (capped && !(Filter.FilterSettings.KeepsClosingQuestion && !askedPastCap)) { Dropped.Add(DropReason.LengthCap); return null; }
            switch (Filter.Clean(sentence, Context))
            {
                case Verdict.Drop drop:
                    if (drop.Reason != DropReason.Empty) Dropped.Add(drop.Reason);
                    return null;
                case Verdict.Keep keep:
                    var text = keep.Text;
                    // A line's first sentence doesn't open the way either of the last two did.
                    if (Kept.Count == 0) text = Openers.Vary(text, Context.RecentLines);
                    var count = text.SpokenWords.Count;
                    if (capped)
                    {
                        if (!Asks(text) || count > Filter.FilterSettings.ClosingQuestionMostWords) return HoldOrDrop(text, count);
                        return KeepClosingQuestion(text, count);
                    }
                    // The first sentence always survives the word cap: an over-long sentence is
                    // better than silence, and the prompt keeps first sentences short anyway.
                    if (Kept.Count > stretchStart && words + count > Limits.Words)
                    {
                        capped = true;
                        if (Filter.FilterSettings.KeepsClosingQuestion && Asks(text) && count <= Filter.FilterSettings.ClosingQuestionMostWords)
                            return KeepClosingQuestion(text, count);
                        return HoldOrDrop(text, count);
                    }
                    Kept.Add(text);
                    words += count;
                    if (Kept.Count - stretchStart >= Limits.Sentences) capped = true;
                    return text;
                default:
                    return null;
            }
        }

        /// The closing question said past the cap, with the sentence held just before it.
        private string KeepClosingQuestion(string question, int count)
        {
            askedPastCap = true;
            var text = heldSetup is { } setup ? setup + " " + question : question;
            heldSetup = null;
            Kept.Add(text);
            words += text.SpokenWords.Count;
            return text;
        }

        /// A sentence past the cap is dropped; with a closing question still to come, it is held in case that question is next.
        private string? HoldOrDrop(string text, int count)
        {
            Dropped.Add(DropReason.LengthCap);
            heldSetup = Filter.FilterSettings.KeepsClosingQuestion && !Asks(text) && count <= SetupMostWords ? text : null;
            return null;
        }

        /// The longest sentence held to set up a closing question.
        internal const int SetupMostWords = 20;

        /// Call at the end of the turn. If every sentence was removed for its content, returns
        /// a neutral line to say instead (and counts it as kept).
        public string? Finish()
        {
            if (!(Kept.Count == 0 && Dropped.Any(d => d != DropReason.LengthCap))) return null;
            var line = FallbackLine(Context.Phase, Context.RecentLines, Context.Teaching, Context.Walking);
            Kept.Add(line);
            return line;
        }
    }

    /// Swift's `session(context:)`: a member can't share its name with the nested type in C#.
    public Session NewSession(Context context) => new(this, context);

    /// Filters a whole reply at once. Returns null if nothing is left to say. Everything before
    /// the last speech label ("Ask: ...") is the model's own planning and goes; a streamed reply
    /// can't do that, because what came before the label has been said by the time it arrives.
    public string? Filter(string reply, Context context)
    {
        var segmenter = new SentenceSegmenter();
        var turn = NewSession(context);
        var sentences = segmenter.Feed(reply);
        sentences.AddRange(segmenter.Finish());
        var last = sentences.FindLastIndex(s => HasSpeechLabel(StripFormatting(s)));
        if (last >= 0) sentences.RemoveRange(0, last);
        foreach (var sentence in sentences) _ = turn.Process(sentence);
        _ = turn.Finish();
        return turn.Kept.Count == 0 ? null : string.Join(" ", turn.Kept);
    }

    /// A neutral line for when a reply was filtered to nothing: the first of the phase's lines
    /// not among `recent`. The simulation of 30 Oct said "What would you try next?" three times
    /// in three minutes.
    public static string FallbackLine(Phase phase, IReadOnlyList<string>? avoiding = null, bool teaching = false, bool walking = false)
    {
        var recent = avoiding ?? [];
        var lines = walking ? WalkFallbackLines : teaching ? LessonFallbackLines : FallbackLines(phase);
        return lines.FirstOrDefault(l => !recent.Contains(l)) ?? lines[0];
    }

    /// A lesson's neutral lines, for every phase. Seen 22 Nov: a teacher's goodbye filtered to nothing came out as the interview's
    /// "Any other questions before you start?".
    public static readonly string[] LessonFallbackLines = ["Where would you like to go from here?", "Take your time. What would you like to look at next?"];

    /// A walkthrough's neutral lines: the lesson goes on after them, so they ask nothing.
    public static readonly string[] WalkFallbackLines = ["Okay, let's carry on.", "Right, let's keep going."];

    public static string[] FallbackLines(Phase phase) => phase switch
    {
        Phase.NotStarted or Phase.Intro => ["Take a look at the problem on your screen, and tell me when you're ready."],
        Phase.Clarify => ["Any other questions before you start?", "Anything else you'd like to check about the problem?"],
        Phase.Approach => ["What would you try next?", "How are you thinking about it?", "Talk me through your idea so far."],
        Phase.Coding => ["Okay, keep going.", "Sure, go ahead."],
        Phase.Testing => ["Want to walk me through an example?", "How would you check it works?"],
        Phase.FollowUps => ["What do you think?", "Tell me more about that."],
        Phase.WrapUp or Phase.Ended => ["We're about out of time. Thanks for working through this with me."],
        _ => throw new ArgumentOutOfRangeException(nameof(phase)),
    };

    // MARK: - Rules

    private static Regex I(string pattern) => Rx.Make(pattern, RegexOptions.IgnoreCase);

    /// "Ask: What total do you get?": a label the model put before the line it meant to say,
    /// after a paragraph of planning. The label goes and the line stays.
    /// A story lesson's own note labels count too: "Beat to say: the live day slides, ..." was said aloud (13 Dec).
    internal static readonly Regex SpeechLabel = I(
        @"^(?:ask|say|reply|response|answer|interviewer|you say|(?:the )?beat(?: to say)?|frame|exit check|line to say)\s*:\s*");

    internal static bool HasSpeechLabel(string sentence) => Rx.Matches(SpeechLabel, sentence);

    internal static string WithoutSpeechLabel(string sentence)
    {
        if (!HasSpeechLabel(sentence)) return sentence;
        return Rx.Replace(SpeechLabel, sentence, "").Trimmed.CapitalizingFirstLetter();
    }

    /// The candidate as "the candidate": always the model narrating, never the interviewer
    /// talking to them.
    internal static readonly Regex CandidateInThirdPerson = I(@"\b(?:the|this|our) candidate\b|\bcandidate['’]s\b");

    /// Instructions to the interviewer: "help them finish", "ask what total they get". Only
    /// with no "you" in the sentence, since the interviewer always says "you" to the candidate.
    internal static readonly Regex Instruction = I(
        @"\b(?:help|ask|tell|remind|nudge|prompt|encourage) (?:them|him|her)\b"
        + @"|\bask (?:what|whether|if|how|why|which|where|when) (?:[\w'’-]+ ){0,3}(?:they|he|she)\b"
        + @"|\bthe next thing to do is\b");

    /// An imperative to the interviewer at the start ("Ask what they get"); "Ask yourself" and
    /// "Tell me" are said to the candidate.
    internal static readonly Regex ImperativeStart = I(
        @"^(?:ask|tell|help|remind|nudge|prompt|encourage)\b(?!\s+(?:me|you|yourself|us)\b)");
    internal static readonly Regex ThirdPerson = I(@"\b(?:they|them|their|theirs|themselves)\b");
    /// "They asked how free_spots should count, so that's theirs to define." The candidate reported in the third person,
    /// which an interviewer never does to their face.
    /// "They misread one thing: watching twice counts as two views." (13 Dec): a cue's situation label said before its line.
    /// Not "want": a lesson tells what a story's people want ("They want yesterday's top 100, midnight to midnight."), and a
    /// step's frame was lost to it (13 Dec).
    internal static readonly Regex ReportsTheCandidate = I(
        @"^(?:they|they'?ve|they have)\s+(?:just\s+)?(?:asked|said|meant|seem|seemed|are asking|'re asking|already|misread|missed|mixed up|confused|forgot|skipped|guessed)\b");

    /// In a reply to their own turn, "they" opening a sentence is them: "They're stopping, and they want the viral part to write
    /// down." was said to a learner who had just said they'd stop (13 Dec). A story's people ("They want yesterday's top 100")
    /// are told in the lesson's own stretches, which answer no turn.
    internal static readonly Regex ReportsTheirTurn = I(
        @"^(?:they|they['’]?re|they are|they['’]?ve|they have)\s+(?:just\s+)?(?:want|wanted|stopping|done|finishing|wrapping|leaving|asking|ready|stuck|lost|trying)\b");

    internal static readonly Regex SecondPerson = I(@"\b(?:you|your|yours|yourself)\b");

    /// True for a sentence that talks about the candidate or tells the interviewer what to do.
    internal static bool Narrates(string sentence)
    {
        if (Rx.Matches(CandidateInThirdPerson, sentence)) return true;
        if (Rx.Matches(SecondPerson, sentence)) return false;
        if (Rx.Matches(ReportsTheCandidate, sentence)) return true;
        return Rx.Matches(Instruction, sentence)
            || (Rx.Matches(ImperativeStart, sentence) && Rx.Matches(ThirdPerson, sentence));
    }

    /// A Codebase voice telling what to do ("Run the examples now and tell me...", "Open sheet.py and point me to...") or
    /// saying its own plan ("I'll stay out of this part"). The verb ends at a word boundary, so
    /// "Running that on the empty list, what would you see?" and "Open-ended question: why?" are kept, and so are
    /// "Run me through what you changed" and "Run through it".
    internal static readonly Regex Directs = I(
        @"^(?:(?:okay|alright|got it|fine|good|right|so|now|then|just|please)[,.!]?\s+)*(?:go ahead and\s+)?"
        + @"(?:(?:run(?!\s+(?:me\s+)?through\b)|rerun|re-run|open|build|paste)(?![\w'’-])|try (?:running|opening|building|pasting)\b)"
        + @"|^i'?ll (?:stay out|hold back|leave (?:that|it|this)|keep out|wait for)\b|^i'?m not sure how (?:that|this|the)\b"
        + @"|^ask (?!me\b|you\b|yourself\b|us\b)");

    /// A sentence that only announces what the interviewer is about to do ("Probe time.", "Next question."): it says nothing
    /// the question after it doesn't. The whole sentence has to be the announcement.
    internal static readonly Regex Announces = I(
        @"^(?:(?:okay|alright|all right|right|so|now|then|well)[,.!]?\s+)*(?:(?:time for|here'?s|here is|on to|onto)\s+(?:a |another |my |the )?(?:next |last |final |one more )?"
        + @"(?:probe|question|follow-?up)|(?:a |another |one more |the next |next |my next |last |final )?(?:quick )?(?:probe|question|follow-?up)(?:\s+(?:time|now|next|for you|coming up))?"
        + @"|(?:let me|let'?s|i'?ll|i'?m going to|i will)\s+(?:ask|probe|push)\b[\w\s,'’]{0,30})\s*[.!…]*$");

    /// "Ask about the parser: ..." or "Ask about sheet.py: ...": the label of a note read aloud, in front of the line it meant to say.
    internal static readonly Regex AskLabel = I(
        @"^ask (?:them |the candidate )?(?:about |for |what |whether |how )(?:[^:?.]|\.(?!\s)){0,80}:\s*");

    /// A statement (not a question) of four or more key words, three in four of which the candidate's last turn used: the voice
    /// saying their answer back, which a person on a call doesn't do.
    internal static bool Echoes(string sentence, string turn)
    {
        if (turn.Length == 0 || sentence.Trimmed.EndsWith('?')) return false;
        var words = RepetitionGuard.KeyWords(sentence);
        if (words.Count < 4) return false;
        var said = RepetitionGuard.KeyWords(turn).ToHashSet();
        return (double)words.Count(said.Contains) / words.Count >= 0.75;
    }

    internal static readonly Regex AiIdentity = I(
        @"\b(as an ai\b|i'?m an ai\b|i am an ai\b|an ai (model|assistant)|(large )?language model|ai assistant|i'?m (just )?a (bot|chatbot|computer program))");

    /// "That's the direction", "that's the right shape", "your choice is sound": in the first Build mocks the interviewer
    /// graded the candidate's split this way after the prompt told it not to. Narrow on purpose.
    internal static readonly Regex DesignVerdict = I(
        @"\b(that'?s|that is|this is|it'?s)\s+(exactly\s+)?(the|a)\s+(right\s+|good\s+|correct\s+)?(direction|idea|shape|instinct|way to go)\b(?!\s+(of|for|to|in|on|from)\b)"
        + @"|\b(you'?re|you are|you'?ve|you have|on|in|heading in)\s+the right (direction|shape|instinct|idea|design|split|track)\b"
        + @"|\b(is|was|that'?s|it'?s)\s+the right (direction|shape|instinct|idea|design|split)\b(?!\s+(of|for|to|in|on|from)\b)"
        + @"|\bthe shape i'?d want\b"
        + @"|\b(your|that|this)\s+(\S+\s+){0,2}(choice|design|split|model|structure|approach|decision|breakdown|classes)\s+(is|looks|sounds)\s+(sound|solid|right|good)\b"
        + @"|\bthinking about it the right way\b");

    internal static readonly Regex InternalTerms = I(
        @"\b(notebooks?|dossiers?|playbooks?|hint ladder|rubric|system prompt|my instructions|control tags?|interviewer_state|live state|my notes|background notes|the notes (?:don't|do not|say|says|leave|give|list|set|mention))\b");

    private const string PraiseNouns = "question|point|idea|observation|catch|thinking|job|work|start|answer|insight|approach";

    /// Praise at the start of a sentence: "Great question!", "That's an excellent point, but ...".
    internal static readonly Regex LeadingPraise = I(
        @"^(?:(?:that'?s|that is|what|such)\s+)?(?:an?\s+)?(?:really\s+|very\s+)?"
        + @"(?:(excellent|awesome|fantastic|amazing|brilliant|wonderful|perfect|absolutely)(?:\s+(?:"
        + PraiseNouns + @"))?|(?:great|good|nice)\s+(?:" + PraiseNouns + @"))"
        + @"\s*(?:[!.,;:—–-]+\s*|$)");

    /// Praise anywhere else: the sentence exists to praise, so it goes.
    internal static readonly Regex EmbeddedPraise = I(
        @"\b(excellent|awesome|fantastic|amazing|brilliant|wonderful|impressive|well done|i love|love (that|it|this|how)|(great|good|nice) (question|job|work|catch|thinking|point|insight|observation))\b");

    private static readonly Regex PraiseNoun = Rx.Make(@"\b(" + PraiseNouns + @")\b");

    /// Removes leading praise. Returns null if nothing is left, the sentence unchanged if
    /// there was none. A bare "Absolutely" is an answer ("yes"), so it becomes "Yes".
    internal static string? RewritePraise(string sentence)
    {
        var match = LeadingPraise.Match(sentence);
        if (!match.Success) return sentence;
        var matched = match.Value;
        var rest = sentence[(match.Index + match.Length)..].Trimmed;
        var word = match.Groups[1].Success ? match.Groups[1].Value.ToLowerInvariant() : "";
        var hasNoun = PraiseNoun.IsMatch(matched.ToLowerInvariant());
        if (word == "absolutely" && !hasNoun)
        {
            var last = matched.Trimmed is { Length: > 0 } t ? t[^1] : '\0';
            var punctuation = ".!,;:".Contains(last) && last != '\0' ? last.ToString() : ".";
            var yes = "Yes" + (punctuation == "!" ? "." : punctuation);
            return rest.Length == 0 ? "Yes." : $"{yes} {rest}";
        }
        return rest.Length == 0 ? null : rest.CapitalizingFirstLetter();
    }

    private static readonly Regex Link = Rx.Make(@"\[([^\]]+)\]\([^)\s]+\)");
    private static readonly Regex Heading = Rx.Make(@"^\s*#{1,6}\s+");
    private static readonly Regex Bullet = Rx.Make(@"^\s*(?:[-*•]|\d{1,2}[.)])\s+");
    private static readonly Regex Bold = Rx.Make(@"(\*\*|__)(?=\S)(.+?)(?<=\S)\1");
    private static readonly Regex ItalicStar = Rx.Make(@"(?<![\w*])\*(?=\S)([^*\n]+?)(?<=\S)\*(?![\w*])");
    private static readonly Regex ItalicUnderscore = Rx.Make(@"(?<![\w_])_(?=\S)([^_\n]+?)(?<=\S)_(?![\w_])");
    /// "[laughs]" but not "nums[left]": a stage direction never follows a word character. "[Sam, still on the interview]" was
    /// said aloud (13 Dec).
    private static readonly Regex StageDirection = Rx.Make(@"(?<![\w\]])\[(?=[^\]]*[A-Za-z]{3})[A-Za-z ,'’_-]{3,48}\]");
    /// A whole sentence in brackets, from a capital to its stop: a note or the model's own aside, never speech. "[Here, the
    /// read-only checks on the questions are done for now; no further tool work.]" and a bracketed note were said (13 Dec).
    private static readonly Regex BracketedSentence = Rx.Make(@"(?<![\w\]])\[[A-Z][^\[\]\n]{10,300}[.?!]\]");
    /// "</br>", "<br>", "<b>": markup a model slips into speech (round one of the walkthrough simulations), never "a < b".
    private static readonly Regex Markup = I(@"</?(?:br|p|b|i|u|em|strong|span|div|li|ul|ol|sub|sup|hr|small|code)\s*/?>");
    private static readonly Regex Spaces = Rx.Make(@"\s+");

    /// Markdown, bullets, inline code ticks, stage directions and emoji out; text kept.
    internal static string StripFormatting(string text)
    {
        var s = Rx.Replace(Markup, text, " ");
        s = Rx.Replace(Link, s, "$1");
        s = Rx.Replace(Heading, s, "");
        s = Rx.Replace(Bullet, s, "");
        s = Rx.Replace(Bold, s, "$2");
        s = Rx.Replace(ItalicStar, s, "$1");
        s = Rx.Replace(ItalicUnderscore, s, "$1");
        s = s.Replace("`", "");
        s = Rx.Replace(StageDirection, s, "");
        s = Rx.Replace(BracketedSentence, s, "");
        var kept = new StringBuilder(s.Length);
        foreach (var rune in s.EnumerateRunes())
        {
            var v = rune.Value;
            if (Emoji.Dropped(v) || v == 0xFE0F || v == 0x200D) continue;
            kept.Append(rune.ToString());
        }
        return Rx.Replace(Spaces, kept.ToString(), " ").Trimmed;
    }

    /// `phrase` occurs in `text` starting at a word boundary (plural endings still match).
    internal static bool ContainsPhrase(string text, string phrase)
    {
        if (phrase.Length == 0) return false;
        var searchStart = 0;
        while (searchStart <= text.Length)
        {
            var at = text.IndexOf(phrase, searchStart, StringComparison.Ordinal);
            if (at < 0) return false;
            if (at == 0) return true;
            var before = Characters.Of(text[..at])[^1];
            if (!(Characters.IsLetter(before) || Characters.IsNumber(before))) return true;
            searchStart = at + Characters.Prefix(text[at..], 1).Length;
        }
        return false;
    }

    /// Swift's `Unicode.Scalar.Properties.isEmojiPresentation` and `isEmoji`, which .NET lacks, as `StripFormatting` asks them:
    /// below U+2600 the emoji-presentation scalars, from U+2600 up every emoji (Unicode 16 data).
    private static class Emoji
    {
        public static bool Dropped(int v) => v < 0x2600 ? In(PresentationBelow2600, v) : In(EmojiFrom2600, v);

        private static readonly (int From, int To)[] PresentationBelow2600 =
            [(0x231A, 0x231B), (0x23E9, 0x23EC), (0x23F0, 0x23F0), (0x23F3, 0x23F3), (0x25FD, 0x25FE)];

        /// Emoji=Yes at or above U+2600 (Emoji_Presentation is a subset of it).
        private static readonly (int From, int To)[] EmojiFrom2600 =
        [
            (0x2600, 0x2604), (0x260E, 0x260E), (0x2611, 0x2611), (0x2614, 0x2615), (0x2618, 0x2618), (0x261D, 0x261D),
            (0x2620, 0x2620), (0x2622, 0x2623), (0x2626, 0x2626), (0x262A, 0x262A), (0x262E, 0x262F), (0x2638, 0x263A),
            (0x2640, 0x2640), (0x2642, 0x2642), (0x2648, 0x2653), (0x265F, 0x2660), (0x2663, 0x2663), (0x2665, 0x2666),
            (0x2668, 0x2668), (0x267B, 0x267B), (0x267E, 0x267F), (0x2692, 0x2697), (0x2699, 0x2699), (0x269B, 0x269C),
            (0x26A0, 0x26A1), (0x26A7, 0x26A7), (0x26AA, 0x26AB), (0x26B0, 0x26B1), (0x26BD, 0x26BE), (0x26C4, 0x26C5),
            (0x26C8, 0x26C8), (0x26CE, 0x26CF), (0x26D1, 0x26D1), (0x26D3, 0x26D4), (0x26E9, 0x26EA), (0x26F0, 0x26F5),
            (0x26F7, 0x26FA), (0x26FD, 0x26FD), (0x2702, 0x2702), (0x2705, 0x2705), (0x2708, 0x270D), (0x270F, 0x270F),
            (0x2712, 0x2712), (0x2714, 0x2714), (0x2716, 0x2716), (0x271D, 0x271D), (0x2721, 0x2721), (0x2728, 0x2728),
            (0x2733, 0x2734), (0x2744, 0x2744), (0x2747, 0x2747), (0x274C, 0x274C), (0x274E, 0x274E), (0x2753, 0x2755),
            (0x2757, 0x2757), (0x2763, 0x2764), (0x2795, 0x2797), (0x27A1, 0x27A1), (0x27B0, 0x27B0), (0x27BF, 0x27BF),
            (0x2934, 0x2935), (0x2B05, 0x2B07), (0x2B1B, 0x2B1C), (0x2B50, 0x2B50), (0x2B55, 0x2B55), (0x3030, 0x3030),
            (0x303D, 0x303D), (0x3297, 0x3297), (0x3299, 0x3299), (0x1F004, 0x1F004), (0x1F0CF, 0x1F0CF),
            (0x1F170, 0x1F171), (0x1F17E, 0x1F17F), (0x1F18E, 0x1F18E), (0x1F191, 0x1F19A), (0x1F1E6, 0x1F1FF),
            (0x1F201, 0x1F202), (0x1F21A, 0x1F21A), (0x1F22F, 0x1F22F), (0x1F232, 0x1F23A), (0x1F250, 0x1F251),
            (0x1F300, 0x1F321), (0x1F324, 0x1F393), (0x1F396, 0x1F397), (0x1F399, 0x1F39B), (0x1F39E, 0x1F3F0),
            (0x1F3F3, 0x1F3F5), (0x1F3F7, 0x1F4FD), (0x1F4FF, 0x1F53D), (0x1F549, 0x1F54E), (0x1F550, 0x1F567),
            (0x1F56F, 0x1F570), (0x1F573, 0x1F57A), (0x1F587, 0x1F587), (0x1F58A, 0x1F58D), (0x1F590, 0x1F590),
            (0x1F595, 0x1F596), (0x1F5A4, 0x1F5A5), (0x1F5A8, 0x1F5A8), (0x1F5B1, 0x1F5B2), (0x1F5BC, 0x1F5BC),
            (0x1F5C2, 0x1F5C4), (0x1F5D1, 0x1F5D3), (0x1F5DC, 0x1F5DE), (0x1F5E1, 0x1F5E1), (0x1F5E3, 0x1F5E3),
            (0x1F5E8, 0x1F5E8), (0x1F5EF, 0x1F5EF), (0x1F5F3, 0x1F5F3), (0x1F5FA, 0x1F64F), (0x1F680, 0x1F6C5),
            (0x1F6CB, 0x1F6D2), (0x1F6D5, 0x1F6D7), (0x1F6DC, 0x1F6E5), (0x1F6E9, 0x1F6E9), (0x1F6EB, 0x1F6EC),
            (0x1F6F0, 0x1F6F0), (0x1F6F3, 0x1F6FC), (0x1F7E0, 0x1F7EB), (0x1F7F0, 0x1F7F0), (0x1F90C, 0x1F93A),
            (0x1F93C, 0x1F945), (0x1F947, 0x1F9FF), (0x1FA70, 0x1FA7C), (0x1FA80, 0x1FA89), (0x1FA8F, 0x1FAC6),
            (0x1FACE, 0x1FADC), (0x1FADF, 0x1FAE9), (0x1FAF0, 0x1FAF8),
        ];

        private static bool In((int From, int To)[] ranges, int v)
        {
            foreach (var (from, to) in ranges) if (v >= from && v <= to) return true;
            return false;
        }

    }
}
