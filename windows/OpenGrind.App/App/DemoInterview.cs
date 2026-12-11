using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;
// The members `Notebook`, `Report` and `Summary` below are Swift's `notebook(run:)`, `report(for:language:)` and `summary(for:language:)`:
// inside this class the types are named by these.
using NotebookType = OpenGrind.Core.Notebook;
using ReportType = OpenGrind.Core.Report;

namespace OpenGrind.App;

/// The `--demo` launch: a text-mode interview whose talker, thinker and report are
/// `ScriptedChatModel`s, so the interview room, the editor bridge, the runner and the report can
/// be exercised without a Claude key, a microphone or audio.
///
/// The interviewer follows a fixed script through the phases (intro → clarify → approach →
/// coding → testing → follow-ups → end) one line per reply, whatever the candidate says, and
/// says up front that it is scripted. The report says so too. Nothing here is used outside demo
/// mode.
file static class DemoInterviewExtensions
{
    extension(string text)
    {
        /// The same number on every run, unlike `hashValue`.
        public int HashValueStable
        {
            get
            {
                long value = 0;
                foreach (var scalar in text.EnumerateRunes()) value = (value * 31 + scalar.Value) & 0xFFFF;
                return (int)value;
            }
        }
    }
}

public static partial class DemoInterview
{
    /// One line per talker reply, in order. Control tags move the phases the way a real talker
    /// would; `[END]` is only accepted from follow-ups on, which is where it comes.
    public static readonly List<string> TalkerLines = InterviewerScript(DemoCues.None);

    /// Learn's mentor, scripted the same way: the teaching path from the brute
    /// force to the insight, one line per reply.
    public static readonly List<string> TeacherLines = TeacherScript(DemoCues.None);

    /// A system design interview, scripted the same way.
    public static readonly List<string> DesignInterviewerLines = DesignInterviewerScript(DemoCues.None);

    /// Learn's mentor on a system, scripted the same way.
    public static readonly List<string> DesignTeacherLines = DesignTeacherScript(DemoCues.None);

    // The scripts with the board cues the session's own sheet gives (`DemoCues`). With none they are the lines above, word for
    // word: a question with no board data draws nothing.

    /// The interviewer draws once, while testing: an input put up and pointed at.
    public static List<string> InterviewerScript(DemoCues cues) =>
    [
        "Hi, I'm Sam, thanks for joining. This is a demo with scripted replies, so I won't really follow what you say. "
            + "The problem is on your screen now; read it and ask me anything.",
        "Okay. What's the first approach that comes to mind?",
        "I see. What would the time and space complexity of that be?",
        "[TO_CODING] Sounds reasonable. Go ahead and code it up.",
        "Okay. Run it whenever you're ready.",
        "[TO_TESTING] Let's test it. " + cues.Tag(cues.Line("put", "see"))
            + (cues.IsEmpty ? "Dry run it on three, one, four, two. " : "Dry run it on the input on the board. ")
            + cues.Tag(cues.Line("point")) + "Where does your loop start?",
        "[TO_FOLLOWUPS] Right. What would change if the input didn't fit in memory?",
        "[END] Okay, that's time. Thanks for your time today; that's the end of the demo.",
    ];

    /// The teacher puts an input up and points at it, marks it, then runs a stored solution and takes a step.
    public static List<string> TeacherScript(DemoCues cues) =>
    [
        "Hi, I'm Sam. This is a demo with scripted replies, so I won't really follow what you say. We'll learn this one "
            + "together, with no clock. The problem is on your screen; read it and tell me, in your own words, what it's asking.",
        "Okay. What's the simplest way you'd solve it, even if it's slow?",
        "Right. How much work is that on a big input, and which part of it gets repeated?",
        cues.Tag(cues.Line("put", "see"), cues.Line("point")) + "Here's a nudge: as you go left to right, "
            + "what do you need to remember from what you've already passed?",
        "[TO_CODING] " + cues.Tag(cues.Line("highlight")) + "That's the idea, and it's yours. Try writing it.",
        "[TO_TESTING] " + cues.Tag(cues.Line("run"), cues.Line("step")) + "Run it on the examples and see what happens.",
        "[TO_FOLLOWUPS] Nice. What would change if you could make two trades instead of one?",
        "[END] Good work today. Your summary is on its way; that's the end of the demo.",
    ];

    /// A system design interviewer may put up a one-line note and nothing else.
    public static List<string> DesignInterviewerScript(DemoCues cues) =>
    [
        "Hi, I'm Sam, thanks for joining. This is a demo with scripted replies, so I won't really follow what you say. "
            + "The question is on your screen now; read it and ask me anything.",
        cues.Tag(cues.Note("a scenario, in one line")) + "About a hundred million links a day. What else do you need to pin down?",
        "Okay. Work out the rough sizes for me.",
        "[TO_DESIGN] Alright. Draw the whole system and talk me through it.",
        "[TO_DEEP_DIVE] Let's go deeper. How do you make a code that never clashes?",
        "What happens if the part handing those out goes down?",
        "[TO_TRADEOFFS] What did your design give up, and what breaks first?",
        "[END] Okay, that's time. Thanks for your time today; that's the end of the demo.",
    ];

    /// A system design mentor shows the menu's stored figures one after another, marking and pointing at their parts. The
    /// arrow's ends may sit in the figure's second group, so it is added first: a cue naming a part not shown yet is refused.
    public static List<string> DesignTeacherScript(DemoCues cues) =>
    [
        "Hi, I'm Sam. This is a demo with scripted replies, so I won't really follow what you say. We'll work out this design "
            + "together, with no clock. It's on your screen; read it and tell me, in your own words, what it's asking.",
        cues.Tag(cues.Note("a number to keep in mind")) + "Here's the number that matters: each link is opened a hundred times. What does that tell you?",
        "[TO_DESIGN] " + cues.Tag(cues.Show(0)) + "Here's the simplest thing that could work. " + cues.Tag(cues.Line("point"))
            + "Walk one request through it.",
        cues.Tag(cues.Show(1), cues.Line("highlight")) + "Here's that request. What happens if this read is slow?",
        "[TO_DEEP_DIVE] Let's write down what's stored. " + cues.Tag(cues.Show(2)) + "And what one open decides. "
            + cues.Tag(cues.Line("callout")) + "Which of these branches is the hot one?",
        "A link has a life of its own. " + cues.Tag(cues.Show(3), cues.Line("add"), cues.Line("arrow"))
            + "And two ways to make codes. What goes wrong with a random one?",
        "[TO_TRADEOFFS] What did this design give up?",
        "[END] Good work today. Your summary is on its way; that's the end of the demo.",
    ];

    /// The talker's script for a session: its lines carry the cues of the question's own board data, when it has any.
    public static List<string> Script(ProblemDossier dossier, bool learn, BoardData? board, bool walkthrough = false)
    {
        var cues = new DemoCues(board, learn, dossier);
        if (learn && walkthrough)
        {
            if (dossier.IsDesign) return DesignWalkthroughScript(cues);
            if (LessonOutline.Of(dossier, board) is { } outline) return CodingWalkthroughScript(outline);
        }
        return dossier.IsDesign ? (learn ? DesignTeacherScript(cues) : DesignInterviewerScript(cues))
            : (learn ? TeacherScript(cues) : InterviewerScript(cues));
    }

    /// The script moves the phases whatever the candidate says, so the phase guards (which judge
    /// a move by the candidate's progress) would refuse it; the demo runs without them.
    public static EngineSettings EngineSettings
    {
        get
        {
            var settings = new EngineSettings();
            settings.PhaseGuards.Enabled = false;
            return settings;
        }
    }

    /// The four chat models for a demo interview of `dossier` in `language`; with `learn`, the
    /// scripted mentor and a Learn summary in place of the interviewer and the report (a walkthrough's teacher with
    /// `walkthrough`). With `board`, the talker's lines carry
    /// the cues that board data gives (`DemoCues`); without, none.
    public static ChatModels Models(ProblemDossier dossier, CodeLanguage language, bool learn = false, BoardData? board = null, bool walkthrough = false)
    {
        var counter = new Counter();
        var lines = Script(dossier, learn, board, walkthrough);
        var talker = new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((request, _) =>
            {
                // The notes fallback asks the talker's model too: it writes no line, and leaves the script's next line for the talker.
                if (request.Purpose == ChatRequest.PurposeType.LessonNote) return Task.FromResult(new ScriptedChatModel.Response("NONE"));
                var index = counter.Next();
                var line = lines[Math.Min(index, lines.Count - 1)];
                return Task.FromResult(new ScriptedChatModel.Response(line, usage: new Usage(inputTokens: 2_400 + 300 * index, outputTokens: 30)));
            }),
            pacing: ScriptedChatModel.Pacing.Realistic, providerName: "demo-talker");
        var thinker = new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((_, index) =>
                Task.FromResult(new ScriptedChatModel.Response(Json(Notebook(index), CoreJson.Default.Notebook), usage: new Usage(inputTokens: 6_000, outputTokens: 700)))),
            pacing: new ScriptedChatModel.Pacing(TimeSpan.FromSeconds(2), TimeSpan.Zero), providerName: "demo-thinker");
        var report = new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((_, _) =>
            {
                var answer = learn
                    ? Json(Summary(dossier, language), CoreJson.Default.LearnSummary)
                    : Json(Report(dossier, language), CoreJson.Default.Report);
                return Task.FromResult(new ScriptedChatModel.Response(answer, usage: new Usage(inputTokens: 9_000, outputTokens: 1_500)));
            }),
            pacing: new ScriptedChatModel.Pacing(TimeSpan.FromMilliseconds(1500), TimeSpan.Zero), providerName: "demo-report");
        return new ChatModels(talker, thinker, report);
    }

    /// A plausible notebook so the debug drawer has something to show.
    public static NotebookType Notebook(int run)
    {
        var notebook = NotebookType.Blank;
        notebook.Summary = $"Scripted demo notebook (run {run + 1}); nothing here reflects the candidate.";
        notebook.Understanding = new(NotebookType.UnderstandingType.LevelType.Understood, "Demo: not assessed.");
        notebook.Approach = new(current: "novel", description: "Demo: not assessed.", correctness: NotebookType.ApproachAssessment.CorrectnessType.Unclear);
        notebook.CodeReview = new(NotebookType.CodeReviewType.StatusType.InProgress, bugs: [], missingEdgeCases: ["Demo: not reviewed."]);
        notebook.Flags = new(stuck: 0.1);
        notebook.Playbook =
        [
            new("they ask about input size", "Assume the constraints on screen."),
            new("they finish coding", "Walk me through the first example."),
        ];
        notebook.PhaseAdvice = new(moveTo: null, reason: "Demo.");
        notebook.Evidence = run == 0
            ? [new(minute: 1, dimension: RubricDimension.Communication, polarity: NotebookType.EvidenceNote.PolarityType.Neutral, observation: "Demo evidence note.")]
            : [];
        return notebook;
    }

    /// A report built from the dossier itself, clearly labelled as a demo.
    public static ReportType Report(ProblemDossier dossier, CodeLanguage language)
    {
        // Different on each axis, so the demo's radar has a shape. Still scripted, and it says so.
        var optimal = dossier.SolutionLadder.FirstOrDefault(step => step.Optimal) ?? dossier.SolutionLadder.LastOrDefault();
        var dimensions = (dossier.Rubric.Count == 0
                ? RubricDimension.Dimensions(dossier.Format, dossier.DesignRound)
                : dossier.Rubric.Select(item => item.Dimension).ToList())
            .Select(dimension => new ReportType.DimensionAssessment(
                dimension, ReportType.HireSignal.LeanHire, "Scripted demo: not an assessment.",
                [new ReportType.EvidenceQuote(minute: 0.5, quote: "Demo", comment: "The demo report quotes nothing real.")],
                score: 2 + Math.Abs(RawEnum.Of(dimension).HashValueStable) % 3))
            .ToList();
        return new ReportType(
            overall: ReportType.HireSignal.LeanHire,
            headline: "Demo report from a scripted model. It doesn't assess anything you did.",
            dimensions: dimensions,
            strengths: [new ReportType.Insight("The demo ran end to end", "Nothing here looks at what you did.")],
            focusAreas:
            [
                new ReportType.Insight("Try a real interview", "This report is scripted.", nextTime: "Run a real interview, outside the demo, for actual feedback."),
            ],
            timeline:
            [
                new ReportType.TimelineEntry(0, Phase.Intro, "The scripted interviewer introduced the problem."),
                new ReportType.TimelineEntry(1, Phase.Coding, "Coding (scripted)."),
            ],
            optimalSolution: new ReportType.OptimalSolutionType(
                name: optimal?.Name ?? "Reference solution", idea: optimal?.Idea ?? "",
                timeComplexity: optimal?.TimeComplexity ?? "", spaceComplexity: optimal?.SpaceComplexity ?? "",
                explanation: optimal?.KeyInsight ?? "",
                code: language == CodeLanguage.Python ? (optimal?.ReferencePython ?? "") : "",
                comparedToCandidate: "Not compared: this is a scripted demo."));
    }

    /// A Learn summary built from the dossier itself, clearly labelled as a demo.
    public static LearnSummary Summary(ProblemDossier dossier, CodeLanguage language)
    {
        var optimal = dossier.SolutionLadder.FirstOrDefault(step => step.Optimal) ?? dossier.SolutionLadder.LastOrDefault();
        var pattern = dossier.Topics.FirstOrDefault() is { } topic ? Capitalized(topic) : "The pattern";
        var mistakes = dossier.WrongApproaches.Take(2).Select((wrong, index) =>
            new LearnSummary.MistakeType(
                mistake: $"Demo: {wrong.Idea}", lesson: $"{wrong.WhyWrong} {wrong.Counterexample}",
                minute: index + 2.0)).ToList();
        var steps = new List<LearnSummary.NextStep>
        {
            new(LearnSummary.NextStep.KindType.Practise, "Solve it again from a blank editor, without hints, to check the idea is yours.", inDays: 1),
            new(LearnSummary.NextStep.KindType.Interview, "A mock interview on it after a gap: explaining it under a little pressure is the real test.", inDays: 4),
        };
        if (dossier.FollowUps.FirstOrDefault() is { } variant)
            steps.Add(new LearnSummary.NextStep(LearnSummary.NextStep.KindType.Variant, variant.Question, inDays: null));
        return new LearnSummary(
            headline: "Demo summary from a scripted model. It doesn't describe anything you did.",
            pattern: new LearnSummary.PatternType(
                pattern, "Demo: the problem's first topic stands in for the pattern a real summary names."),
            keyInsight: optimal?.KeyInsight ?? "Demo: the key insight goes here.",
            howItWorks: string.Join(" ", new[]
            {
                optimal?.Idea,
                dossier.IsDesign ? null : optimal is null ? null : $"Time {optimal.TimeComplexity}, space {optimal.SpaceComplexity}.",
            }.OfType<string>()),
            mistakes: mistakes, connections: ["Demo: problems from your History would be named here."],
            nextSteps: steps, solutionCode: language == CodeLanguage.Python ? optimal?.ReferencePython : null);
    }

    /// The first character (a whole text element) in capitals, the rest as it is.
    private static string Capitalized(string text)
    {
        if (text.Length == 0) return "";
        var first = StringInfo.GetNextTextElement(text);
        return first.ToUpperInvariant() + text[first.Length..];
    }

    /// The value as compact, key-sorted JSON, as Swift's `JSONEncoder` with `.sortedKeys` writes it; `{}` if it can't be encoded.
    private static string Json<T>(T value, JsonTypeInfo<T> type)
    {
        try
        {
            return JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(value, type)).CompactText;
        }
        catch (Exception)
        {
            return "{}";
        }
    }

    /// Hands out 0, 1, 2… across concurrent requests.
    private sealed class Counter
    {
        private int value = -1;
        public int Next() => Interlocked.Increment(ref value);
    }
}
