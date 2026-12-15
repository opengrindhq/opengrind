using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// What Learn, Interview and Practice read from a story question: its words (`terms.yaml`), its numbers (`numbers.yaml`), and the
/// written lesson, interview and practice (`lesson.yaml`, `interview.yaml`, `practice.yaml`), each with its numbers filled in by
/// the build. The YAML's own keys are kept (`wrong_roads`, `self_check`, `held_back`), so the page reads as the files do.
public sealed partial record SystemDesignStory
{
    /// A word of `terms.yaml`.
    public sealed record Term
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public string Plain { get; set; } = "";
        [JsonRequired] public string Step { get; set; } = "";
        public List<string>? Also { get; set; }
        [JsonPropertyName("held_back")] public bool? HeldBack { get; set; }
        [JsonPropertyName("say_instead")] public string? SayInstead { get; set; }

        public Term(string id, string name, string plain, string step, List<string>? also = null, bool? heldBack = null, string? sayInstead = null)
        {
            Id = id; Name = name; Plain = plain; Step = step; Also = also; HeldBack = heldBack; SayInstead = sayInstead;
        }

        [JsonConstructor] internal Term() { }
    }

    /// A number of `numbers.yaml`, computed: its text is what every page and line says.
    public sealed record Number
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Label { get; set; } = "";
        [JsonRequired] public string Kind { get; set; } = "";
        [JsonRequired] public string Text { get; set; } = "";
        /// The text as it is said aloud ("2 million views a second").
        public string? Said { get; set; }
        public string? Worked { get; set; }
        public bool? Aside { get; set; }

        public Number(string id, string label, string kind, string text, string? said = null, string? worked = null, bool? aside = null)
        {
            Id = id; Label = label; Kind = kind; Text = text; Said = said; Worked = worked; Aside = aside;
        }

        [JsonConstructor] internal Number() { }
    }

    /// `lesson.yaml`: a step for every step of the outline, in order, and the recap.
    public sealed record LessonType
    {
        public sealed record Step
        {
            public sealed record AnswersType
            {
                public List<string>? Right { get; set; }
                public List<Wrong>? Wrong { get; set; }

                public AnswersType(List<string>? right = null, List<Wrong>? wrong = null) { Right = right; Wrong = wrong; }

                [JsonConstructor] internal AnswersType() { }
            }

            public sealed record Wrong
            {
                [JsonRequired] public string Says { get; set; } = "";
                [JsonRequired] public string Breaks { get; set; } = "";
                public string? Shows { get; set; }

                public Wrong(string says, string breaks, string? shows = null) { Says = says; Breaks = breaks; Shows = shows; }

                [JsonConstructor] internal Wrong() { }
            }

            [JsonPropertyName("step"), JsonRequired] public string StepID { get; set; } = "";
            [JsonRequired] public string Frame { get; set; } = "";
            [JsonRequired] public string Ask { get; set; } = "";
            [JsonRequired] public AnswersType Answers { get; set; } = new();
            [JsonRequired] public string Hint { get; set; } = "";
            [JsonRequired] public List<Beat> Beats { get; set; } = [];
            public string? Term { get; set; }

            public Step(string step, string frame, string ask, AnswersType answers, string hint, List<Beat> beats, string? term = null)
            {
                StepID = step; Frame = frame; Ask = ask; Answers = answers; Hint = hint; Beats = beats; Term = term;
            }

            [JsonConstructor] internal Step() { }
        }

        public sealed record Beat
        {
            [JsonRequired] public string Say { get; set; } = "";
            public string? Board { get; set; }
            public string? Note { get; set; }

            public Beat(string say, string? board = null, string? note = null) { Say = say; Board = board; Note = note; }

            [JsonConstructor] internal Beat() { }
        }

        [JsonRequired] public List<Step> Steps { get; set; } = [];
        public List<Beat> Recap { get; set; } = [];

        public LessonType(List<Step> steps, List<Beat>? recap = null) { Steps = steps; Recap = recap ?? []; }

        [JsonConstructor] internal LessonType() { }
    }

    /// `interview.yaml`.
    public sealed record InterviewType
    {
        public sealed record Clarification
        {
            [JsonRequired] public string Ask { get; set; } = "";
            [JsonRequired] public string Answer { get; set; } = "";
            public string? Shows { get; set; }

            public Clarification(string ask, string answer, string? shows = null) { Ask = ask; Answer = answer; Shows = shows; }

            [JsonConstructor] internal Clarification() { }
        }

        public sealed record Phase
        {
            [JsonPropertyName("phase"), JsonRequired] public string Name { get; set; } = "";
            [JsonRequired] public double Minutes { get; set; }
            public List<string> Steps { get; set; } = [];

            public Phase(string phase, double minutes, List<string>? steps = null) { Name = phase; Minutes = minutes; Steps = steps ?? []; }

            [JsonConstructor] internal Phase() { }
        }

        public sealed record Probe
        {
            [JsonRequired] public string Step { get; set; } = "";
            [JsonRequired] public string First { get; set; } = "";
            public List<string>? Push { get; set; }
            [JsonRequired] public string Good { get; set; } = "";

            public Probe(string step, string first, List<string>? push = null, string good = "") { Step = step; First = first; Push = push; Good = good; }

            [JsonConstructor] internal Probe() { }
        }

        public sealed record WrongRoad
        {
            [JsonRequired] public string Says { get; set; } = "";
            [JsonRequired] public string Exposes { get; set; } = "";
            public string? Shows { get; set; }

            public WrongRoad(string says, string exposes, string? shows = null) { Says = says; Exposes = exposes; Shows = shows; }

            [JsonConstructor] internal WrongRoad() { }
        }

        public sealed record Row
        {
            [JsonRequired] public string Dimension { get; set; } = "";
            [JsonRequired] public string Strong { get; set; } = "";
            [JsonRequired] public string Weak { get; set; } = "";
            public Dictionary<string, string>? Level { get; set; }

            public Row(string dimension, string strong, string weak, Dictionary<string, string>? level = null)
            {
                Dimension = dimension; Strong = strong; Weak = weak; Level = level;
            }

            [JsonConstructor] internal Row() { }
        }

        [JsonRequired] public string Opening { get; set; } = "";
        public List<Clarification> Clarifications { get; set; } = [];
        public List<Phase> Path { get; set; } = [];
        public List<Probe> Probes { get; set; } = [];
        [JsonPropertyName("wrong_roads")] public List<WrongRoad> WrongRoads { get; set; } = [];
        public LevelsType? Levels { get; set; }
        public List<Row> Rubric { get; set; } = [];
        public string? Notes { get; set; }

        public InterviewType(string opening, List<Clarification>? clarifications = null, List<Phase>? path = null, List<Probe>? probes = null,
                             List<WrongRoad>? wrongRoads = null, LevelsType? levels = null, List<Row>? rubric = null, string? notes = null)
        {
            Opening = opening; Clarifications = clarifications ?? []; Path = path ?? []; Probes = probes ?? [];
            WrongRoads = wrongRoads ?? []; Levels = levels; Rubric = rubric ?? []; Notes = notes;
        }

        [JsonConstructor] internal InterviewType() { }
    }

    /// `practice.yaml`: what the learner is asked to design alone, and the cases their board is checked against at Finish.
    public sealed record PracticeType
    {
        public sealed record Part
        {
            [JsonPropertyName("part"), JsonRequired] public string Name { get; set; } = "";
            [JsonRequired] public double Minutes { get; set; }

            public Part(string part, double minutes) { Name = part; Minutes = minutes; }

            [JsonConstructor] internal Part() { }
        }

        /// A case the finished board should pass: the situation, what passing looks like, the steps that teach it and three
        /// hints, gentlest first.
        public sealed record Checkpoint
        {
            [JsonRequired] public string Id { get; set; } = "";
            [JsonPropertyName("case"), JsonRequired] public string Case { get; set; } = "";
            [JsonRequired] public string Passes { get; set; } = "";
            public List<string> Steps { get; set; } = [];
            public List<string> Hints { get; set; } = [];

            public Checkpoint(string id, string @case, string passes, List<string>? steps = null, List<string>? hints = null)
            {
                Id = id; Case = @case; Passes = passes; Steps = steps ?? []; Hints = hints ?? [];
            }

            [JsonConstructor] internal Checkpoint() { }
        }

        public sealed record SelfCheckType
        {
            public List<string> Mid { get; set; } = [];
            public List<string> Senior { get; set; } = [];
            public List<string> Staff { get; set; } = [];

            public SelfCheckType(List<string>? mid = null, List<string>? senior = null, List<string>? staff = null)
            {
                Mid = mid ?? []; Senior = senior ?? []; Staff = staff ?? [];
            }

            [JsonConstructor] internal SelfCheckType() { }
        }

        public sealed record Variant
        {
            [JsonRequired] public string Id { get; set; } = "";
            [JsonRequired] public string Title { get; set; } = "";
            [JsonRequired] public string Change { get; set; } = "";

            public Variant(string id, string title, string change) { Id = id; Title = title; Change = change; }

            [JsonConstructor] internal Variant() { }
        }

        [JsonRequired] public string Brief { get; set; } = "";
        public List<Part> Plan { get; set; } = [];
        public List<Checkpoint> Checkpoints { get; set; } = [];
        [JsonPropertyName("self_check")] public SelfCheckType? SelfCheck { get; set; }
        public List<Variant>? Variants { get; set; }

        public PracticeType(string brief, List<Part>? plan = null, List<Checkpoint>? checkpoints = null, SelfCheckType? selfCheck = null,
                            List<Variant>? variants = null)
        {
            Brief = brief; Plan = plan ?? []; Checkpoints = checkpoints ?? []; SelfCheck = selfCheck; Variants = variants;
        }

        [JsonConstructor] internal PracticeType() { }
    }

    // MARK: - The rooms' dossier

    /// Whether Learn and Interview can run on it: it has its written lesson and interview.
    [JsonIgnore] public bool HasRooms => Lesson is not null && Interview is not null;

    /// A step's title without its "Step N: ", as the lesson's step list shows it.
    public static string PlainTitle(string title)
    {
        var colon = title.IndexOf(": ", StringComparison.Ordinal);
        return colon < 0 || !title.StartsWith("Step ", StringComparison.Ordinal) ? title : title[(colon + 2)..];
    }

    /// The map's group shown at an outline step (`map@<step>`): the step's own stage, else the latest stage before it; `final`
    /// is the final stage, or the last one when the map adds nothing at the end. Null before the map has a stage, or without a map.
    internal string? MapGroup(string step)
    {
        if (Map is not { } map) return null;
        if (map.Stages.Contains(step)) return step;
        var order = Steps.Select(s => s.Id).ToList();
        var at = step == "final" ? order.Count : order.IndexOf(step);
        if (at < 0) return null;
        return map.Stages.LastOrDefault(stage => order.IndexOf(stage) is var j && j >= 0 && j < at);
    }

    /// A picture reference as the board's menu names it: `map@<step>` is the map's figure at that step's group, `<figure>@<group>`
    /// is `<figure>:<group>`, a bare figure stays. Null for the map before it has a stage.
    public string? FigureName(string reference)
    {
        var at = reference.IndexOf('@');
        if (at < 0) return reference;
        var (figure, group) = (reference[..at], reference[(at + 1)..]);
        if (figure == "map")
        {
            if (Map is not { } map || MapGroup(group) is not { } stage) return null;
            return $"{map.Figure}:{stage}";
        }
        return $"{figure}:{group}";
    }

    /// The written lesson as the teacher's notes: each step framed, asked, its answers foreseen, its beats in order with their
    /// board moves, its exit and its word; then the recap. Steps the lesson doesn't write are left out. Null without a lesson.
    public TeachingNotes? LessonNotes()
    {
        if (Lesson is not { Steps.Count: > 0 } lesson) return null;
        var byID = new Dictionary<string, Section>();
        foreach (var s in Steps) byID.TryAdd(s.Id, s);
        var words = new Dictionary<string, Term>();
        foreach (var t in Terms ?? []) words.TryAdd(t.Id, t);
        StoryBeat BeatOf(LessonType.Beat b) => new(b.Say, b.Board is { } board ? FigureName(board) : null, b.Note);
        static StoryTerm TermOf(Term t) => new(t.Name, t.Plain, t.Step, t.Also, t.HeldBack, t.SayInstead);
        var written = new List<TeachingNotes.LessonStep>();
        foreach (var s in lesson.Steps)
        {
            if (!byID.TryGetValue(s.StepID, out var section)) continue;
            var map = MapGroup(s.StepID) is { } group ? $"{Map?.Figure ?? DossierFigures.Map}:{group}" : null;
            var wrong = (s.Answers.Wrong ?? []).Select(w => new StoryWrongAnswer(w.Says, w.Breaks, w.Shows is { } shows ? FigureName(shows) : null)).ToList();
            var beats = s.Beats.Select(BeatOf).ToList();
            var term = string.IsNullOrEmpty(s.Term) ? null : words.TryGetValue(s.Term, out var t) ? TermOf(t) : null;
            var story = new StoryStep(
                s.StepID, PlainTitle(section.Title), s.Frame, s.Answers.Right ?? [], wrong, s.Hint, beats, section.Exit, term, map);
            // The step's figures, its map stage last, so the step's part of the map is the one it lights (`LessonOutline.MapPart`).
            var figures = new List<string>();
            foreach (var name in beats.Select(b => b.Board).Concat(wrong.Select(w => w.Shows)).OfType<string>())
            {
                if (figures.Contains(name) || name == map) continue;
                if (DossierFigures.FigureID(name) == DossierFigures.Map) continue;
                figures.Add(name);
            }
            if (map is not null) figures.Add(map);
            var goal = section.Exit is { } exit ? $"They can answer: {exit}" : string.Join("; ", s.Answers.Right ?? []);
            written.Add(new TeachingNotes.LessonStep(s.Ask, goal, figures.Count == 0 ? null : figures, story));
        }
        return new TeachingNotes("", lesson: written, recap: lesson.Recap.Select(BeatOf).ToList(), terms: (Terms ?? []).Select(TermOf).ToList());
    }

    /// The question as the engine takes it, from the story's interview, lesson, practice and words: the clarifications, the steps
    /// as the ways to design it, the wrong roads, the checkpoints' hints, the probes as deep dives, the rubric with each level's
    /// line, the held-back words and what to say instead, and the page itself as the written solution.
    internal ProblemDossier? Dossier(SystemDesignQuestion question, string? trackName)
    {
        if (Interview is not { } interview || LessonNotes() is not { } teaching) return null;
        var titles = new Dictionary<string, string>();
        foreach (var s in Steps) titles.TryAdd(s.Id, PlainTitle(s.Title));
        var ideas = new Dictionary<string, string>();
        foreach (var s in Steps) if (s.Idea is { } idea) ideas.TryAdd(s.Id, idea);
        var lessonSteps = Lesson?.Steps ?? [];
        var ladder = lessonSteps.Select((s, i) => new SolutionStep(
            s.StepID, titles.GetValueOrDefault(s.StepID, s.StepID), ideas.GetValueOrDefault(s.StepID, s.Frame), "", "",
            i == lessonSteps.Count - 1, string.Join("; ", s.Answers.Right ?? []), commonBugs: [])).ToList();
        var wrong = interview.WrongRoads.Select((w, i) => new WrongApproach($"wrong-{i + 1}", w.Says, w.Exposes, "", "")
        {
            Figures = w.Shows is { } shows && FigureName(shows) is { } name ? [name] : null,
        }).ToList();
        var hints = new List<Hint>();
        foreach (var checkpoint in Practice?.Checkpoints ?? [])
        {
            for (var i = 0; i < checkpoint.Hints.Count; i++) hints.Add(new Hint(i + 1, checkpoint.Hints[i], checkpoint.Case));
        }
        var held = (Terms ?? []).Where(t => t.HeldBack == true).ToList();
        var rubric = new List<RubricItem>();
        foreach (var row in interview.Rubric)
        {
            if (RawEnum.Parse<RubricDimension>(row.Dimension) is not { } dimension) continue;
            var levels = new[] { "mid", "senior", "staff" }
                .Select(l => row.Level is { } map && map.TryGetValue(l, out var text) ? $"{char.ToUpperInvariant(l[0])}{l[1..]}: {text}" : null)
                .OfType<string>();
            rubric.Add(new RubricItem(dimension, string.Join(" ", new[] { row.Strong }.Concat(levels)), row.Weak));
        }
        var output = new ProblemDossier(
            question.Id, question.Title, question.Difficulty.CommonLevel, [], question.Statement, [], [],
            new Signature.Function(new FunctionSignature("design", [], new Core.ValueType.Void())),
            interview.Clarifications.Select(c => new Clarification(c.Ask, c.Answer,
                figures: c.Shows is { } shows && FigureName(shows) is { } name ? [name] : null)).ToList(),
            ladder, wrong, hints, [], [], DesignRound.Of(question.Track).TimePlan, rubric, held.Select(t => t.Name).ToList(),
            (Terms ?? []).SelectMany(t => new[] { t.Name }.Concat(t.Also ?? [])).ToList(), InterviewerNotes(interview, titles), "catalog");
        output.Teaching = teaching;
        output.SafeWords = held.Where(t => t.SayInstead is not null).Select(t => new SafeWord(t.Name, t.SayInstead!)).ToList();
        output.Design = new DesignNotes(
            RawEnum.Of(question.Difficulty), trackName ?? question.Track, ReferenceText(),
            (Numbers ?? []).Where(n => n.Kind == "assumption" && n.Aside != true).Select(n => $"{n.Label}: {n.Said ?? n.Text}" + (n.Worked is { } worked ? $" ({worked})" : "")).ToList(),
            interview.Probes.Select(p => new FollowUp(p.First, p.Good,
                push: (p.Push ?? []).Count == 0 ? null : string.Join(" Then: ", p.Push ?? []))).ToList(),
            question.Track);
        return output;
    }

    /// The interviewer's notes: the writer's notes, the opening line, the path with its minutes, and what each level reaches.
    /// Judged interviews handed over the fixes and the sizes the candidate should have worked out.
    internal const string NoAnswersGiven = "Give no answer of theirs away: a good answer, a fix, a size or a sum below is for judging and pushing, never to say. When they are stuck, ask a smaller question; never name the mechanism or its numbers. Quote back only what they said: a number from these notes is yours, never \"you had\".";

    internal string InterviewerNotes(InterviewType interview, Dictionary<string, string> titles)
    {
        var output = new List<string>();
        if (interview.Notes is { Length: > 0 } notes) output.Add(notes);
        output.Add($"Open with: {interview.Opening}");
        output.Add(NoAnswersGiven);
        if (interview.Path.Count > 0)
        {
            output.Add("The path, in order:\n" + string.Join("\n", interview.Path.Select(p =>
            {
                var steps = p.Steps.Select(s => titles.GetValueOrDefault(s)).OfType<string>().ToList();
                return $"- {p.Name}, about {(int)Math.Round(p.Minutes, MidpointRounding.AwayFromZero)} min" + (steps.Count == 0 ? "" : ": " + string.Join("; ", steps));
            })));
        }
        if ((interview.Levels ?? Levels) is { } l)
        {
            output.Add($"What each level reaches:\n- Mid: {l.Mid}\n- Senior: {l.Senior}\n- Staff: {l.Staff}");
        }
        return string.Join("\n\n", output);
    }

    /// The page as plain text for the second interviewer, the mentor and the report: each section under its heading, drawings
    /// left out (their captions stay).
    internal string ReferenceText() => string.Join("\n\n", Sections.Select(s =>
    {
        var html = Regex.Replace(s.Html, @"<svg\b[\s\S]*?</svg>", "");
        html = Regex.Replace(html, "</(div|figcaption|figure|summary)>", "\n");
        html = Regex.Replace(html, "</t[dh]>", " | ");
        return $"## {s.Title}\n" + CodebaseRoundNotes.PlainText(html);
    }));
}

/// The figure ids a design lesson leans on, here for the story's notes: the map's id, and an entry's figure id.
internal static class DossierFigures
{
    internal const string Map = "diagram";
    internal static string FigureID(string entry) => entry.IndexOf(':') is var i and >= 0 ? entry[..i] : entry;
}
