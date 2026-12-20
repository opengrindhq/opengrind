namespace OpenGrind.Core;

/// A walkthrough's lesson plan: the steps the teacher takes in order, the last of them a recap.
public sealed record LessonOutline
{
    public sealed record Step
    {
        /// What the step list shows: the step's question on one line, an approach's name, or a fixed title ("Recap").
        public string Title { get; set; }
        /// The question the step answers, what the learner should come away with, and the figures that go up in it.
        public string Ask { get; set; }
        public string Goal { get; set; }
        public List<string> Figures { get; set; }
        public bool IsRecap { get; set; }
        /// The code step: the solution goes into the editor as its reply starts to play (a coding or SQL lesson's only).
        public bool IsCode { get; set; }
        /// What of the dossier the step teaches, named for the live state: a ladder or wrong-approach id, or a recorded run.
        public string? Material { get; set; }
        /// The recorded run the material names, step by step (`LessonOutline.RunSteps`): what one step covers and what each
        /// writes, so the teacher reads the board's numbers rather than guesses them. Null when it names none.
        public string? Run { get; set; }
        /// The step as a story question's lesson writes it: its frame, expected answers, hint, beats and exit check. Null in
        /// every other lesson.
        public StoryStep? Story { get; set; }

        public Step(string title, string ask, string goal, List<string>? figures = null, bool isRecap = false, bool isCode = false,
                    string? material = null, string? run = null, StoryStep? story = null)
        {
            Title = title; Ask = ask; Goal = goal; Figures = figures ?? []; IsRecap = isRecap; IsCode = isCode; Material = material;
            Run = run; Story = story;
        }
    }

    public List<Step> Steps { get; set; }

    public LessonOutline(List<Step> steps) { Steps = steps; }

    /// The Build stage of the step at `at`, from 0: the first step's before any is heard, and none for a step that takes none.
    internal string? Stage(int? at)
    {
        var i = at ?? Math.Max(0, Steps.FindIndex(s => s.Story?.Stage is not null));
        return i >= 0 && i < Steps.Count ? Steps[i].Story?.Stage : null;
    }

    /// The outline for a question, or null when its kind has none: the lesson is then Socratic, whatever the style says.
    /// Every lesson opens on the whole thing before its parts: system design on its whole-system map, Build on its class
    /// picture (each "The big picture"), DSA and SQL on the idea seen on a small example. System design explains the question
    /// first ("The question", with the question's picture from `board`'s menu), then takes the dossier's `teaching.lesson` as
    /// written, then a recap. A coding or SQL outline is built from the ladder, the wrong
    /// approaches, the recorded runs on the board (`board`'s facts) and the follow-ups. A Build lesson takes its
    /// `teaching.lesson` as written, then the reference project as its code step, then a recap. (Swift's `init?(dossier:board:)`.)
    public static LessonOutline? Of(ProblemDossier dossier, BoardData? board = null)
    {
        switch (dossier.Format)
        {
            case SessionFormat.SystemDesign:
            {
                // The same numbered steps the teacher's prompt lists, opening and recap included, so a [STEP n] means one step to
                // both.
                if (dossier.Teaching is not { } teaching || teaching.Lesson.Count == 0) return null;
                var numbered = DossierRenderer.WalkthroughSteps(teaching, DossierRenderer.MenuFigures(board));
                var opens = DossierRenderer.OpensWithMap(teaching);
                return new LessonOutline(numbered.Select((step, i) =>
                {
                    var last = i == numbered.Count - 1;
                    var title = last ? RecapTitle : i == 0 ? QuestionTitle : i == 1 && opens ? BigPictureTitle
                        : step.Story is { } story ? OneLine(story.Title) : OneLine(step.Ask);
                    return new Step(
                        title: title, ask: OneLine(step.Ask), goal: OneLine(step.Goal),
                        figures: step.Figures ?? [], isRecap: last, story: step.Story);
                }).ToList());
            }
            case SessionFormat.Coding:
                return CodingSteps(dossier, board) is { } steps ? new LessonOutline(steps) : null;
            case SessionFormat.Build:
                return BuildSteps(dossier, board) is { } buildSteps ? new LessonOutline(buildSteps) : null;
            default:
                return null;
        }
    }

    /// A Build lesson: the classes' map first when its steps show the class picture, its written steps (6 to 11, each a
    /// question with its class diagrams), the reference project on screen, and a recap on the map. Null outside a Build round,
    /// without a written lesson, or without a reference project. With the map on the board, a step's class picture is the map:
    /// `classes:boards` becomes `classes-map:boards`, that stage's change on the map, so the full class picture goes up only when
    /// the learner asks for it (a judged lesson ended on it, every member at once, read at 67%). A written lesson keeps its steps as
    /// written, has no big picture before them (its map grows from the first), and its recap says its own beats.
    internal static List<Step>? BuildSteps(ProblemDossier d, BoardData? board = null)
    {
        if (!d.IsBuildRound || d.Teaching is not { } teaching || teaching.Lesson.Count == 0 || SolutionProject(d, CodeLanguage.Python) is null)
            return null;
        var opens = !teaching.IsStory && teaching.Lesson.Any(step => (step.Figures ?? []).Any(f => DossierRenderer.FigureID(f) == ClassesFigure));
        var map = HasClassesMap(board);
        var steps = new List<Step>();
        if (opens) steps.Add(BuildBigPicture(board, FirstClassesGroup(teaching)));
        steps.AddRange(teaching.Lesson.Select(step => new Step(OneLine(step.Story?.Title ?? step.Ask), OneLine(step.Ask), OneLine(step.Goal),
                                                               figures: (step.Figures ?? []).Select(f => map ? OnTheMap(f) : f).ToList(), story: step.Story)));
        steps.Add(new Step("The code", "How does the project say it, file by file?",
                           "Each class on screen, pointed at by file and line, tied to the decision it owns, and the main call "
                               + "followed through the files.", isCode: true, material: "the reference project, on screen"));
        if (teaching.IsStory)
        {
            var recap = DossierRenderer.StoryRecapStep(teaching, map: ClassesMapFigure);
            steps.Add(new Step(RecapTitle, recap.Ask, recap.Goal, figures: recap.Figures, isRecap: true));
            return steps;
        }
        steps.Add(new Step(RecapTitle, "Recap: what shaped the design?",
                           "Names the decisions that shaped the classes, the trap to avoid and the one idea to keep.",
                           figures: map ? [ClassesMapFigure] : [], isRecap: true));
        return steps;
    }

    /// Whether the board's menu has the classes' map.
    internal static bool HasClassesMap(BoardData? board) =>
        (board?.Facts["figures"]?.ArrayValue ?? []).Any(f => f["id"]?.StringValue == ClassesMapFigure);

    /// A step's figure name with the class picture read as its map: `classes` and `classes:G` name the map.
    internal static string OnTheMap(string name) =>
        DossierRenderer.FigureID(name) == ClassesFigure ? ClassesMapFigure + name[ClassesFigure.Length..] : name;

    /// The code step's index, from 0; null in a lesson without one.
    public int? CodeStep => Steps.FindIndex(s => s.IsCode) is var i and >= 0 ? i : null;

    /// What the step list shows for the last step.
    internal const string RecapTitle = "Recap";

    /// What the step list shows for a design lesson's first step, the question explained before any part of the solution.
    internal const string QuestionTitle = "The question";

    /// What the step list shows for a design or Build lesson's opening step, and for a DSA or SQL one's.
    internal const string BigPictureTitle = "The big picture";
    internal const string SmallExampleTitle = "The idea on a small example";

    /// A Build lesson's class picture: the figure its steps show the classes on, a group at a time.
    internal const string ClassesFigure = "classes";

    /// Its map: the same classes and lines without their members, which the build adds beside every class picture. A round of
    /// judged lessons opened on the whole class picture, eleven methods on one class, read at 67%.
    internal const string ClassesMapFigure = "classes-map";

    /// A Build lesson's opening: the classes' map, each class in a sentence, one call followed through them. The full class
    /// picture only when the board has no map. As a design lesson's map does, it goes up only as far as the group of the class
    /// picture the first step names (`upTo`), so a lesson that builds the classes up one at a time doesn't show them all first;
    /// with no group named, it shows them all.
    internal static Step BuildBigPicture(BoardData? board, string? upTo = null)
    {
        var menu = (board?.Facts["figures"]?.ArrayValue ?? []).Select(f => f["id"]?.StringValue).ToList();
        var map = menu.Contains(ClassesMapFigure);
        var opening = upTo is null
            ? (map ? "The map of the classes is on the board, each a box with no members yet. " : "The whole class picture is on the board. ")
                + "The classes are grouped into three or four roles in plain words. One call is followed through them once, from "
                + "start to end, in about two minutes. Each class gets its details in the step that zooms into it."
            : (map ? "The map's first classes are on the board, each a box with no members yet, " : "The class picture's first classes are on the board, ")
                + "the rest to come a class at a time. Say in plain words what the question asks of them and which one the "
                + "first step opens, in under a minute. Name no class that isn't up yet.";
        var ask = upTo is null ? "The big picture: what are the classes, and how does one call pass through them?"
            : "The big picture: what does the question ask of the classes, and where do we start?";
        return new Step(BigPictureTitle, ask, opening, figures: [$"{(map ? ClassesMapFigure : ClassesFigure)}:{upTo ?? "all"}"]);
    }

    /// The group of the class picture a Build lesson's first step names (`base` for `classes:base`), or null when it names
    /// none, or the whole (`classes:all`).
    internal static string? FirstClassesGroup(TeachingNotes teaching)
    {
        var named = (teaching.Lesson.FirstOrDefault()?.Figures ?? []).FirstOrDefault(f =>
            DossierRenderer.FigureID(f) == ClassesFigure && f.Contains(':') && !f.EndsWith(":all"));
        return named?[(ClassesFigure.Length + 1)..];
    }

    /// The step that explains the question (a design lesson's first), from 0; null in a lesson without one.
    public int? QuestionStep => Steps.Count > 0 && Steps[0].Title == QuestionTitle ? 0 : null;

    /// The lesson's opening on the whole, from 0: the big picture, or the idea on a small example. The first step, or the second
    /// after the question; null in a lesson that opens on neither.
    public int? OpeningStep
    {
        get
        {
            var i = QuestionStep is { } q ? q + 1 : 0;
            return i < Steps.Count && (Steps[i].Title == BigPictureTitle || Steps[i].Title == SmallExampleTitle) ? i : null;
        }
    }

    /// The lesson opens on the whole: the big picture, or the idea on a small example, first or right after the question.
    public bool OpensOnTheWhole => OpeningStep != null;

    /// The lesson's maps: the whole-system map of a design lesson, and a Build lesson's classes' map.
    internal static readonly string[] Maps = [DossierRenderer.MapFigure, ClassesMapFigure];

    /// Whether the recap walks the whole map in several stretches: a design lesson's with a map, and a written Build lesson's.
    internal bool RecapWalksTheMap(Step step) =>
        step.Figures.Contains($"{DossierRenderer.MapFigure}:all")
            || (step.Figures.Contains(ClassesMapFigure) && Steps.Any(s => s.Story is not null));

    /// The part of the lesson's map step `i` (from 0) is about: the last `diagram` or `classes-map` group its own figures name
    /// (on the classes' map, the stage whose change it shows); null for a step that names none, the question and the opening. The recap names
    /// the classes' map whole when it has it, so a Build lesson ends on the map; a design lesson's recap names nothing. A step's
    /// part is never an earlier step's: carried over, a judged lesson kept the outage part lit through four steps about clocks,
    /// disk and deletes.
    public string? MapPart(int i)
    {
        if (i < 0 || i >= Steps.Count || i == OpeningStep || i == QuestionStep) return null;
        if (Steps[i].IsRecap) return Steps[i].Figures.FirstOrDefault(f => f == ClassesMapFigure || f == $"{DossierRenderer.MapFigure}:all");
        var named = Steps[i].Figures.Where(f => Maps.Contains(DossierRenderer.FigureID(f)) && f.Contains(':') && !f.EndsWith(":all", StringComparison.Ordinal)).ToList();
        return named.Count > 0 ? named[^1] : null;
    }

    /// The most approaches a coding outline explains, and wrong ideas it shows.
    internal const int MostApproaches = 4;
    internal const int MostWrong = 2;

    /// A DSA or SQL lesson: the problem and its one idea on a small example; the ladder from the slowest approach to the best, at
    /// most four; the best one run on the example when the board holds a recorded run (DSA); up to two wrong ideas, each with
    /// the case that breaks it (for DSA with its recorded input, right answer and what the idea returns, and its run when the
    /// board holds one, so the teacher shows the numbers rather than works them out); the code; its cost and edge cases (for SQL, NULLs, ties and empty groups); a variant when there
    /// is a follow-up (DSA); the recap. Null without a ladder, or without code for its best approach.
    ///
    /// A DSA step says how much to show, so nothing is traced twice: a slower way shows two or three steps and jumps to its end;
    /// the best way works one or two moves by hand when "Watch it run" follows, which runs it to the end; a wrong idea with a
    /// run goes straight to it. Each approach's step names its time and space and the note that writes them, and a step that
    /// names a recorded run carries it step by step (`RunSteps`). The best way's idea is said in full once, in the opening, so
    /// every step after it calls it by a short name, and the recap says it in full once more. "Watch it run" passes the moves
    /// the best way's step worked by hand in one line and narrates from the next. The recap names each approach's time and
    /// space, from the ladder, in its own goal.
    internal static List<Step>? CodingSteps(ProblemDossier d, BoardData? board)
    {
        var sql = d.Sql is not null;
        if (BestApproach(d) is not { } best || best.Code(sql ? CodeLanguage.Sql : CodeLanguage.Python) is null) return null;
        var bestRun = sql ? null : RecordedRun(best, board);
        var byHand = bestRun is { } handTest ? HandMoves(best.Id, handTest, board) : 0;
        var steps = new List<Step> { SmallExample(best, sql, board) };
        foreach (var step in Ladder(d))
        {
            var isBest = step.Id == best.Id;
            var ask = isBest
                ? (sql ? $"{step.Name}: what makes this query right?" : $"{step.Name}: what is the key insight, and which pattern is it?")
                : (sql ? $"{step.Name}: how does it get the answer, and where does it fall short?"
                       : $"{step.Name}: how does it work, and why is it too slow?");
            if (sql)
            {
                steps.Add(new Step(OneLine(step.Name), ask, OneLine(step.KeyInsight.Length == 0 ? step.Idea : step.KeyInsight),
                                   material: $"the ladder's [{step.Id}]"));
                continue;
            }
            string goal;
            var material = $"the ladder's [{step.Id}]";
            string? run = null;
            if (isBest)
            {
                goal = "The rule that makes the first step's idea a method, and the pattern's name. That idea was said in full in the "
                    + "first step: call it by its short name here, and add only what the small example could not show: why it holds "
                    + "at every move, in full only if the first step left that out."
                    + (byHand > 0 ? $" Work only its {FirstMoves(byHand)} by hand, each saying which end moves and why by the short name, "
                        + $"never the reason again; the run in the next step passes {(byHand == 1 ? "it" : "them")} and takes it to the end."
                        : bestRun is not null ? " Leave its run to the next step." : " Work it on the example by hand to its answer.");
            }
            else
            {
                goal = Sentence(OneLine(step.KeyInsight.Length == 0 ? step.Idea : step.KeyInsight));
                if (RecordedRun(step, board) is { } test)
                {
                    material += $" and its recorded run on [{test}]";
                    run = RunSteps(step.Id, test, board);
                    goal += " Run it on the example: two or three steps, then step end and its answer.";
                }
                else
                {
                    goal += " Work two or three of its moves by hand on the example, then say where it ends and its answer.";
                }
            }
            steps.Add(new Step(OneLine(step.Name), ask, goal + CostLine(step), material: material, run: run));
        }
        if (bestRun is { } bestTest)
        {
            steps.Add(new Step("Watch it run", "How does it run on the example, one step at a time?",
                               "The best approach run on the example to its end, one short line a step: what moved and what "
                                   + "it keeps now, read from the run. The rule was argued in the step before: don't argue it again."
                                   + (byHand > 0 ? $" Its {FirstMoves(byHand)} {(byHand == 1 ? "was" : "were")} worked by hand in that step: say "
                                       + $"so in one short line (\"the {FirstMoves(byHand)} we did by hand\"), put the run up and move the board "
                                       + $"past {(byHand == 1 ? "it" : "them")} with `step {byHand}` and no words of their own, then narrate from "
                                       + $"step {byHand + 1}. Never tell {(byHand == 1 ? "that move" : "those moves")} again." : ""),
                               material: $"the recorded run of [{best.Id}] on [{bestTest}]",
                               run: RunSteps(best.Id, bestTest, board)));
        }
        foreach (var (wrong, i) in d.WrongApproaches.Take(MostWrong).Select((w, i) => (w, i)))
        {
            var breaking = sql ? null : BreakingCase(wrong, d, board);
            var wrongRun = breaking is { OnBoard: true } ? breaking.Value.Test : null;
            var goal = (wrongRun is not null ? StraightToTheRun : "") + OneLine(wrong.WhyWrong) + " The case that breaks it: "
                + OneLine(wrong.Counterexample);
            if (breaking?.Said is { } said)
            {
                if (goal.Length > 0 && !".!?".Contains(goal[^1])) goal += ".";
                goal += " " + said;
            }
            steps.Add(new Step(i == 0 ? "A tempting wrong idea" : "Another wrong idea",
                               $"A tempting idea: {OneLine(wrong.Idea)} Why does it fail?", goal,
                               figures: wrong.Figures ?? [],
                               material: $"the wrong approach [{wrong.Id}]" + (wrongRun is null ? "" : $" and the recorded run of [{wrong.Id}] on [{wrongRun}]"),
                               run: wrongRun is null ? null : RunSteps(wrong.Id, wrongRun, board)));
        }
        steps.Add(sql
            ? new Step("The query", "How does the query say it, clause by clause?",
                       "Each clause of the query on screen, pointed at by line, tied to the idea it carries.", isCode: true,
                       material: $"the ladder's [{best.Id}], on screen")
            : new Step("The code", "How does the code say it, line by line?",
                       "Each part of the solution on screen, pointed at by line, tied to the idea it carries by its short name, "
                           + "never its reason again.", isCode: true,
                       material: $"the ladder's [{best.Id}], on screen"));
        var costed = Ladder(d).Where(s => s.TimeComplexity.Length > 0).ToList();
        var slower = costed.Where(s => s.Id != best.Id).Select(CostText).ToList();
        steps.Add(sql
            ? new Step("NULLs, ties and empty groups", "What does the query do with NULLs, ties and empty groups?",
                       "Where a NULL, a tie or a group with no rows changes the answer, and how the query handles each.")
            : new Step("Cost and edge cases", "What does it cost, and which inputs need care?",
                       $"Time {best.TimeComplexity} and space {best.SpaceComplexity}, each in plain words then as written"
                           + (slower.Count == 0 ? "" : ", against " + string.Join("; ", slower))
                           + ". The reason for its time: what one pass of its loop does, and how many passes there can be. Then the "
                           + "edge cases the code handles, each tied to the idea by its short name, never its reason again."));
        if (!sql && d.FollowUps.Count > 0)
        {
            var variant = d.FollowUps[0];
            steps.Add(new Step("A variant", OneLine(variant.Question),
                               Sentence(OneLine(variant.GoodAnswer)) + " When an approach the lesson already taught answers it, "
                                   + "say so in one line, naming it, and add only what is new: never derive it again. It is the "
                                   + "lesson's one follow-up: never say more follow."));
        }
        steps.Add(new Step(RecapTitle, "Recap: what made it work?",
                           sql ? "Names the pattern, the key insight, the trap to avoid and the one idea to keep."
                               : "Names the pattern, the key insight in full once more, the trap to avoid, each approach's time and "
                                 + "space as written" + (costed.Count == 0 ? "" : " (" + string.Join("; ", costed.Select(CostText)) + ")")
                                 + ", and the one idea to keep.", isRecap: true));
        return steps;
    }

    /// A wrong idea's step with a recorded run on its case: the run first, with nothing worked by hand before it.
    internal const string StraightToTheRun = "Straight to its run: put its input up, run it to its end, then its answer against the right "
        + "one. Nothing worked by hand first. ";

    /// An approach's cost as its step says it: time and space, each in plain words and then as written, and the note that
    /// writes both. Empty when the approach has no time written.
    internal static string CostLine(SolutionStep step)
    {
        if (step.TimeComplexity.Length == 0) return "";
        var space = step.SpaceComplexity.Length == 0 ? "" : $", {step.SpaceComplexity} space";
        return $" Its time {step.TimeComplexity} and space {(step.SpaceComplexity.Length == 0 ? "unstated" : step.SpaceComplexity)}: "
            + $"say each in plain words, then as written (\"... written {step.TimeComplexity}\"), never in words alone; "
            + $"the note \"{step.TimeComplexity} time{space}\".";
    }

    /// An approach as the cost step and the recap list it: its name, time and space as written.
    internal static string CostText(SolutionStep step) =>
        $"{OneLine(step.Name)}, {step.TimeComplexity} time" + (step.SpaceComplexity.Length == 0 ? "" : $" and {step.SpaceComplexity} space");

    /// How many moves of the best way's recorded run its step works by hand before "Watch it run" takes over: two, or one when
    /// the run has only two steps, and none when it has one. The run's step count is the board facts', two when they have none.
    internal static int HandMoves(string solution, string test, BoardData? board)
    {
        var counted = (board?.Facts["runs"]?.ArrayValue ?? [])
            .FirstOrDefault(r => r["solution"]?.StringValue == solution && r["test"]?.StringValue == test)?["steps"]?.IntValue;
        return counted is { } count ? Math.Max(0, Math.Min(2, (int)count - 1)) : 2;
    }

    /// The moves a step worked by hand, as the lesson says them: "first move", "first two moves".
    internal static string FirstMoves(int n) => n == 1 ? "first move" : "first two moves";

    /// A text ending in a full stop, a question mark or an exclamation mark.
    internal static string Sentence(string text) => text.Length == 0 || ".!?".Contains(text[^1]) ? text : text + ".";

    /// The most steps of a recorded run a step spells out, and the most writes it gives one step.
    internal const int MostRunSteps = 12;
    internal const int MostStepWrites = 6;

    /// A recorded run step by step, read from its stored trace as the board steps it (`formats/figure.json` steps): what one
    /// step covers, what the frames before the first step set, what each step writes (each place once, with the value it ends
    /// with, in the order of those last writes), and what the run returns. Stepped by loop, a step is a pass of the followed
    /// function's loop with every pass of the loops inside it: a lesson took one step of an every-pair run for one pair, and
    /// called the board's best wrong. A place is a variable, or a place in an object written from the variable that last held
    /// it; a list or an object as a value is left out. Null without the stored run, or when the steps counted here aren't the
    /// facts' count.
    internal static string? RunSteps(string solution, string test, BoardData? board)
    {
        if (board?.Runs.FirstOrDefault(r => r["solution"]?.StringValue == solution && r["test"]?.StringValue == test) is not { } run
            || run["walk"] is not { } walk || walk["steps"]?.StringValue is not ("loop" or "call") || run["trace"]?["frames"]?.ArrayValue is not { } frames)
            return null;
        var by = walk["steps"]!.StringValue!;
        var loop = walk["loop"]?.IntValue;
        var fn = walk["fn"]?.StringValue;
        // A class's run steps a call the test makes each, named by no function: each is a call at the bottom of the stack,
        // and its text and what it returns are part of its step.
        var byTest = by == "call" && fn is null;
        var said = byTest ? 0 : 1;
        var calls = new List<string>();
        var holders = new Dictionary<string, string>();
        var start = new List<(string Place, string Text)>();
        var steps = new List<List<(string Place, string Text)>>();
        List<string>? openerSets = null;
        var inner = false;
        void Write(string place, string text)
        {
            var list = steps.Count == 0 ? start : steps[^1];
            list.RemoveAll(item => item.Place == place);
            list.Add((place, text));
        }
        foreach (var (frame, k) in frames.Select((f, k) => (f, k)))
        {
            var entered = frame["enter"]?["fn"]?.StringValue;
            if (entered is not null) calls.Add(entered);
            var followed = fn is not null ? calls.Count > 0 && calls[^1] == fn : calls.Count == 1;
            var passes = followed && frame["loop"] is not null;
            var opens = by == "call" ? entered is not null && (byTest ? calls.Count == 1 : entered == fn)
                : passes && (loop is null || (frame["of"]?.IntValue ?? 0) == loop);
            if (opens)
            {
                steps.Add([]);
                openerSets ??= (frame["set"]?.ObjectValue?.Keys ?? Enumerable.Empty<string>()).Where(IsName).OrderBy(n => n, StringComparer.Ordinal).ToList();
            }
            else if (passes && steps.Count > 0)
            {
                inner = true;
            }
            foreach (var arg in frame["enter"]?["args"]?.ArrayValue ?? [])
            {
                if (arg.ArrayValue is { Count: 2 } pair && pair[0].StringValue is { } name && pair[1]["$"]?.StringValue is { } obj) holders[obj] = name;
            }
            if (calls.Count > said && frame["enter"]?["text"]?.StringValue is { } callText) Write($"call {k}", $"calls {callText}");
            foreach (var (place, value) in (frame["set"]?.ObjectValue ?? new Dictionary<string, JSONValue>()).OrderBy(e => e.Key, StringComparer.Ordinal))
            {
                if (IsName(place) && value["$"]?.StringValue is { } obj && obj.StartsWith('o'))
                {
                    holders[obj] = place;
                    continue;
                }
                // A class's fields hold its lists and maps: `self.seen[0]`.
                if (byTest && value["$"]?.StringValue is { } held && held.StartsWith('o') && PlaceText(place, holders) is { } heldAt)
                {
                    holders[held] = heldAt;
                    continue;
                }
                if (PlaceText(place, holders) is not { } shown || ValueText(value) is not { } text) continue;
                Write(shown, $"{shown} {text}");
            }
            if (frame["exit"] is { } exit && calls.Count > 0)
            {
                if (calls.Count > said && !(byTest && exit is JSONValue.Null) && ValueText(exit) is { } text) Write($"return {k}", $"{calls[^1]} returns {text}");
                calls.RemoveAt(calls.Count - 1);
            }
        }
        var counted = (board.Facts["runs"]?.ArrayValue ?? [])
            .FirstOrDefault(r => r["solution"]?.StringValue == solution && r["test"]?.StringValue == test)?["steps"]?.IntValue;
        if (steps.Count == 0 || (counted is { } count && count != steps.Count)) return null;
        static string Items(List<(string Place, string Text)> list) =>
            string.Join(", ", list.Take(MostStepWrites).Select(item => item.Text))
                + (list.Count > MostStepWrites ? $", and {list.Count - MostStepWrites} more" : "");
        var sets = openerSets ?? [];
        var output = byTest ? "One step is one call the test makes."
            : by == "call" ? $"One step is one call of {fn ?? "the function"}."
            : "One step is one pass of the loop" + (sets.Count == 0 ? "" : " that sets " + string.Join(" and ", sets))
                + (inner ? ", with every pass of the loop inside it." : ".");
        if (start.Count > 0) output += " Before step 1: " + Items(start) + ".";
        foreach (var (list, i) in steps.Take(MostRunSteps).Select((l, i) => (l, i)))
            output += $" Step {i + 1}: " + (list.Count == 0 ? "writes nothing" : Items(list)) + ".";
        if (steps.Count > MostRunSteps) output += $" Steps {MostRunSteps + 1} to {steps.Count} go on the same way.";
        if (frames.Count > 0 && frames[^1]["error"]?.StringValue is { } error) output += $" It stops with {error}.";
        else if (run["trace"]?["result"] is { } result) output += (byTest ? " The calls return " : " It returns ") + $"{ValueText(result) ?? result.CompactText}.";
        return output;
    }

    /// A variable's name as a trace writes it, not a place in an object.
    internal static bool IsName(string place) => NamePattern.IsMatch(place);

    static readonly System.Text.RegularExpressions.Regex NamePattern = new("^[A-Za-z_][A-Za-z0-9_]*$");
    static readonly System.Text.RegularExpressions.Regex ObjectPlacePattern = new("^(o[1-9][0-9]*)(.+)$");

    /// A place as the run's steps say it: a variable as it is, a place in an object after the variable that last held the
    /// object (`o2[4]` is `dp[4]`). Null for a place no variable holds.
    internal static string? PlaceText(string place, Dictionary<string, string> holders)
    {
        if (IsName(place)) return place;
        var m = ObjectPlacePattern.Match(place);
        return m.Success && holders.TryGetValue(m.Groups[1].Value, out var holder) ? holder + m.Groups[2].Value : null;
    }

    /// A value as the run's steps say it: a number, a text, true, false or null as written, an endless number in words; null for
    /// a list, a map or an object, which the board draws.
    internal static string? ValueText(JSONValue value) => value switch
    {
        JSONValue.Array => null,
        JSONValue.Object => value["$"]?.StringValue switch { "inf" => "infinity", "-inf" => "minus infinity", _ => null },
        _ => value.CompactText,
    };

    /// A DSA or SQL lesson's opening: what is asked, on a small example on the board worked by hand, and the best approach's
    /// one idea seen working on it, before any slower way or code. The example is the question's own (the board's, when it has
    /// one) unless that is too big to work by hand, when the teacher puts up a smaller one.
    internal static Step SmallExample(SolutionStep best, bool sql, BoardData? board)
    {
        var idea = OneLine(best.KeyInsight.Length == 0 ? best.Idea : best.KeyInsight);
        if (idea.Length > 0 && !".!?".Contains(idea[^1])) idea += ".";
        var example = board?.Facts["example"]?["id"]?.StringValue;
        return sql
            ? new Step(SmallExampleTitle, "What do the tables hold, what must the query return, and what one idea gets it, "
                    + "seen on a few rows?",
                   "Each table in plain words, a few rows of the first example on the board, the answer's rows worked by "
                    + $"hand from them, and the one idea that gets them: {idea} Other ways, and the query, come after.",
                   material: example is null ? null : $"the question's example [{example}]")
            : new Step(SmallExampleTitle, "What is the problem asking, and what one idea solves it, seen on a small "
                    + "example?",
                   "The task in plain words, a small example on the board with its answer worked by hand, and the one idea "
                    + $"that gets it, seen working there: {idea} Slower ways, and the code, come after.",
                   material: example is null ? null : $"the question's example [{example}], or a smaller one when it is too big to work by hand");
    }

    /// The approach the lesson ends on and shows as code: the last optimal one, else the last.
    internal static SolutionStep? BestApproach(ProblemDossier d) =>
        d.SolutionLadder.LastOrDefault(s => s.Optimal) ?? d.SolutionLadder.LastOrDefault();

    /// The ladder in the order to explain it, slowest first and the best last, at most `MostApproaches`: the slowest is kept
    /// and the ones nearest the best.
    internal static List<SolutionStep> Ladder(ProblemDossier d)
    {
        if (BestApproach(d) is not { } best) return [];
        var before = d.SolutionLadder.Where(s => s.Id != best.Id).ToList();
        var kept = before.Count < MostApproaches ? before : [before[0], .. before.TakeLast(MostApproaches - 2)];
        return [.. kept, best];
    }

    /// The test of the board's recorded run of an approach, the question's example first; null without one.
    internal static string? RecordedRun(SolutionStep step, BoardData? board)
    {
        if (board?.Facts is not { } facts) return null;
        var runs = (facts["runs"]?.ArrayValue ?? []).Where(r => r["solution"]?.StringValue == step.Id && r["wrong"]?.BoolValue != true).ToList();
        var example = facts["example"]?["id"]?.StringValue;
        var run = runs.FirstOrDefault(r => r["test"]?.StringValue == example) ?? runs.FirstOrDefault();
        return run?["test"]?.StringValue;
    }

    /// The case a wrong idea fails, as recorded: its test, whether the board's facts list a run of the wrong idea on it (so the
    /// teacher can run it rather than work it out), and the sentence that gives its input, its right answer and what the wrong
    /// idea returns. The input and answer are the stored run's, else the dossier's test's; what it returns is only ever the stored
    /// run's result (left out when the run was cut or failed). `Said` is null when there is no such test, or when its values are
    /// too long to say (`MostCaseText`).
    internal static (string Test, bool OnBoard, string? Said)? BreakingCase(WrongApproach wrong, ProblemDossier d, BoardData? board)
    {
        var listed = (board?.Facts["runs"]?.ArrayValue ?? []).Where(r => r["solution"]?.StringValue == wrong.Id && r["wrong"]?.BoolValue == true).ToList();
        var listedRun = listed.FirstOrDefault(r => r["test"]?.StringValue == wrong.Test) ?? listed.FirstOrDefault();
        var stored = (board?.Runs ?? []).Where(r => r["solution"]?.StringValue == wrong.Id).ToList();
        if ((listedRun?["test"]?.StringValue ?? wrong.Test ?? stored.FirstOrDefault()?["test"]?.StringValue) is not { } test) return null;
        List<string> parameters = d.Signature is Signature.Function function ? function.Value.Params.Select(p => p.Name).ToList() : [];
        Dictionary<string, JSONValue>? args = null;
        JSONValue? expected = null, returns = null;
        if (stored.FirstOrDefault(r => r["test"]?.StringValue == test) is { } found)
        {
            args = found["args"]?.ObjectValue; expected = found["expected"]; returns = found["trace"]?["result"];
        }
        else if (d.Tests.FirstOrDefault(t => t.Id == test) is { } testCase)
        {
            if (parameters.Count == testCase.Args.Count)
            {
                args = new Dictionary<string, JSONValue>();
                foreach (var (name, arg) in parameters.Zip(testCase.Args)) args.TryAdd(name, arg);
            }
            expected = testCase.Expected;
        }
        string? said = null;
        if (expected is not null)
        {
            var names = parameters.Where(p => args?.ContainsKey(p) == true)
                .Concat((args?.Keys ?? Enumerable.Empty<string>()).Where(k => !parameters.Contains(k)).OrderBy(k => k, StringComparer.Ordinal));
            var input = string.Join(", ", names.Select(name => $"{name} = {args![name].CompactText}"));
            var text = "Recorded on that case" + (input.Length == 0 ? "" : $" ({input})") + $": the right answer is {expected.CompactText}"
                + (returns is null ? "." : $", and this idea returns {returns.CompactText}.");
            said = text.Length <= MostCaseText ? text : null;
        }
        return (test, listedRun is not null, said);
    }

    /// The longest a wrong idea's recorded case may be in its step's goal: a longer one is left to the counterexample's words.
    internal const int MostCaseText = 400;

    /// The solution the code step shows, in a language: the best approach's code, or a Build lesson's reference project as one
    /// text (each file under its `=== path ===` line); null when the catalog has none in it.
    public static string? Solution(ProblemDossier d, CodeLanguage language)
    {
        if (d.IsBuildRound) return SolutionProject(d, language) is { } project ? BuildProjectText.Text(project) : null;
        return BestApproach(d)?.Code(language);
    }

    /// A Build lesson's reference project, in the language the chapter shows its code in (`BuildChapter.CodeLanguage`): theirs
    /// when it is Python or Java, else Python. Null outside a Build round or when the catalog has no reference in it.
    public static BuildProject? SolutionProject(ProblemDossier d, CodeLanguage language)
    {
        var shown = BuildChapter.CodeLanguage(RawEnum.Of(language));
        if (d.Build?.Reference.TryGetValue(shown, out var files) != true || files!.Count == 0) return null;
        if (RawEnum.Parse<CodeLanguage>(shown) is not { } code) return null;
        var entry = BuildProject.EntryFile(code, d.Signature);
        if (!files.ContainsKey(entry)) return null;
        return new BuildProject(code, files, entry);
    }

    /// The tag a reply opens a step with: `[STEP 4]` for the fourth.
    public static string Tag(int number) => $"[STEP {number}]";

    internal static string OneLine(string text) => string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}

/// A walkthrough's lesson as the room shows it: the step list, the step heard last, and whether Go on is wanted.
public sealed record LessonProgress
{
    public List<string> Titles { get; set; }
    /// The step the learner is hearing, from 0: the playing line's step from its first sound, else the step heard last; null
    /// before the first.
    public int? Current { get; set; }
    /// The teacher waits for Go on (or the learner's words): after a hold, or after each stretch when the words are read.
    public bool WaitingForGoOn { get; set; }
    /// The code step, from 0: as its reply starts to play, the room puts the solution in the editor (`ShowSolution`). Null in a
    /// lesson without one.
    public int? CodeStep { get; set; }
    /// The language the solution is shown in, while it is on screen; null otherwise.
    public CodeLanguage? CodeShown { get; set; }
    /// The learner took over (`YourTurn`, or the teacher's `[YOUR_TURN]`): the room brings back the starter code and turns Run
    /// on, and the lesson no longer carries on by itself.
    public bool YourTurn { get; set; }
    /// A stepped Socratic lesson: the room shows the step list and takes a click on a step, with no Pause and no Go on, since
    /// the lesson waits for the learner. Its code step is theirs from the start (`CodeStep` is null).
    public bool Asks { get; set; }
    /// The Build stage the step being heard teaches, so the spec on screen gives away no later one. Null once the learner takes over,
    /// and in a lesson whose steps name no stage: the spec then shows every stage open.
    public string? Stage { get; set; }

    public LessonProgress(List<string> titles, int? current, bool waitingForGoOn, int? codeStep = null, CodeLanguage? codeShown = null,
                          bool yourTurn = false, bool asks = false, string? stage = null)
    {
        Titles = titles; Current = current; WaitingForGoOn = waitingForGoOn; CodeStep = codeStep; CodeShown = codeShown;
        YourTurn = yourTurn; Asks = asks; Stage = stage;
    }
}

/// A walkthrough: the teacher runs the lesson from its outline, a stretch at a time, and carries on by itself after a short
/// beat of silence. The learner interrupts with doubts, picks a step, holds it, or presses Go on.
public sealed partial class InterviewEngine
{
    /// The lesson runs on an outline: a walkthrough, or a stepped Socratic lesson (`PromptName.Steps`), on a question whose kind
    /// has one.
    internal static LessonOutline? WalkOutline(InterviewConfig config) =>
        config.TeachesAlone || PromptName.Steps(config) ? LessonOutline.Of(config.Dossier, config.Board) : null;

    /// The lesson is on its steps, until the learner takes over with Your turn (or the code step opens, in a stepped lesson).
    internal bool Stepping => Walk is { YourTurn: false };

    /// The teacher runs the lesson and carries on by itself: a walkthrough on its steps. A stepped Socratic lesson is on its
    /// steps too, but waits for the learner.
    internal bool Walking => Walk is { YourTurn: false, Asks: false };

    /// The lesson carries on by itself now: a walkthrough on its steps, or a stepped lesson in a step's explanation
    /// (`StepCarriesOn`).
    internal bool CarryingOn => Walking || StepCarriesOn;

    /// The words are heard, so the lesson carries on by itself. When they are read, people read at their own speed: it waits
    /// for Go on.
    internal bool CarriesOnByItself => Deps.SpeechOutput is not null;

    // MARK: - The room's controls

    /// The room's lesson speed: the beat after the next line is divided by it (`CarryOnBeat`).
    public Task SetLessonSpeed(double speed) => Actor.Run(() =>
    {
        if (speed <= 0) return;
        Settings.Silence.LessonSpeed = speed;
        Evaluate();
    });

    /// Go on: the next stretch now, without the beat. Lifts a hold, and ends a pause (the cut sentence is finished first).
    public Task GoOn() => Actor.Run(() =>
    {
        if (Walk is not { } w || w.YourTurn || w.Asks || !Started || Ended) return;
        w.Held = false;
        w.EmptyCarryOns = 0;
        w.GoOnNow = true;
        if (PausedAt is not null) _ = Resume();
        Evaluate();
    });

    /// The learner picked a step in the list (from 1): the teacher stops and goes there.
    public Task PickStep(int number) => Actor.Run(() =>
    {
        if (Walk is not { } w || w.YourTurn || !Started || Ended || TalkerFailure is not null || number - 1 < 0 || number - 1 >= w.Outline.Steps.Count) return;
        w.Held = false;
        w.EmptyCarryOns = 0;
        w.GoOnNow = false;
        w.PickedPending = number;
        if (PausedAt is not null) _ = Resume();
        StartRun(RunTrigger.PickedStep, directives: [new Directive.PickedStep(number)]);
        Publish();
    });

    /// The lesson for the snapshot.
    internal LessonProgress? LessonProgress
    {
        get
        {
            if (Walk is not { } w) return null;
            var idle = Started && !Ended && PausedAt is null && Run is null && Utterance is null && Turn is null && OpeningHeard;
            // The list follows the line being heard as soon as it sounds; the cursor the teacher is told about moves only once
            // some of it is heard (`WalkLineHeard`).
            var playing = Utterance is { } u && (u.AudibleAt is not null || Deps.SpeechOutput is null) ? u.Step : null;
            var waiting = !w.YourTurn && !w.Asks && Started && !Ended && (w.Held || (!CarriesOnByItself && idle && !w.Finished));
            // A stepped lesson shows no solution: its code step is the learner's own, so the room has no code step to put up.
            return new LessonProgress(
                titles: w.Outline.Steps.Select(s => s.Title).ToList(), current: playing ?? w.Current, waitingForGoOn: waiting,
                codeStep: w.Asks ? null : w.Outline.CodeStep, codeShown: w.CodeShown, yourTurn: w.YourTurn, asks: w.Asks,
                stage: w.YourTurn ? null : w.Outline.Stage(at: playing ?? w.Current));
        }
    }

    // MARK: - Carrying on

    /// What a carry-on asks for: the next stretch, a note left by an empty reply, and a drawing when the last stretches
    /// drew nothing; while a step's exit check is still to ask, the stretch ends on it once the step is done. Once the recap
    /// was heard, only its question whether to go over anything; after that question met silence, the goodbye.
    internal List<Directive> CarryOnDirectives =>
        Walk is { AtRecap: true, RecapAsked: true }
            ? [new Directive.CloseLesson()]
            : Walk is { AtRecap: true, RecapHeard: true }
            ? [new Directive.AskGoOver()]
            : [OverrunExitDue ? new Directive.ContinueLessonToExit() : new Directive.ContinueLesson(), .. Walk?.Note is { } note ? new List<Directive> { note } : [], .. DrawDirective(forTurn: "")];

    /// The next stretch, once a heard line is followed by the beat. It is asked at the line's end and held until the beat
    /// passes, so the gap is about the beat, not the beat plus the model's first sound. Nothing is asked while they speak,
    /// type, write a reply or draw, while a request or a line is in flight, while paused, after a hold, or once the recap
    /// has asked whether to go over anything and its goodbye was asked for. When a walkthrough's words are read, only Go on
    /// carries on. A stepped lesson carries on only in a step's explanation, never while its deciding question waits
    /// (`StepCarriesOn`), and has no Go on: when its words are read, it carries on once the line has been read
    /// (`StepReadingWait`).
    ///
    /// A step they picked whose reply nobody heard (a cough or an echo tail cancelled it) is asked again first, without the
    /// beat.
    internal void CheckCarryOn()
    {
        if (ReissuePickedStep()) return;
        if (!CarryingOn || Walk is not { } w || !Started || Ended || PausedAt is not null || w.Held || w.Finished || StartingRun || w.AddingTyped
            || !(w.GoOnNow || CarriesOnByItself || StepCarriesOn)
            || TalkerFailure is not null || TalkerRetry is not null || RoomPending || Utterance is not null || Turn is not null
            || Stall is not null || ReplyOwed is not null || !OpeningHeard || IntroOwed || DrawingAgo is not null)
            return;
        if (Run is { } existing && !existing.IsEarlyCarryOn) return;
        if (!w.GoOnNow)
        {
            var hold = Settings.Silence.DraftHold;
            if (LastDraftedAt is { } drafted && Elapsed - drafted < hold) { ScheduleWakeAtElapsed(drafted + hold); return; }
            if (LastTypedAt is { } typed && Elapsed - typed < hold) { ScheduleWakeAtElapsed(typed + hold); return; }
        }
        var due = Math.Max(LastInterviewerLineEnd, LastCandidateSpokeAt) + CarryOnBeat(w) + StepReadingWait;
        var beatPassed = w.GoOnNow || Elapsed >= due;

        if (Run is { } early)
        {
            if (!beatPassed) { ScheduleWakeAtElapsed(due); return; }
            // Played only if nothing it was asked on has moved while it waited.
            // The request was made with the lost switch's directives (`StartRun`), so they are compared too.
            var asked = CarryOnDirectives;
            if (DirectiveKey(early.Directives).SequenceEqual(DirectiveKey(DirectivesForTurn(extra: [.. asked,
                    .. LostDirectives(LostStateForTurn(null), asked)])))
                && early.MoveNote == PhaseGuards.Note(PhaseFacts()) && early.AskedAtWork == WorkRevision
                && early.AskedAtBoard == BoardRevision)
            {
                w.GoOnNow = false;
                early.Speculative = false;
                early.Latency.EndOfTurnAt = Now;
                Run = early;
                CommitSpeculative();
            }
            else
            {
                LogGuard("the lesson changed while the next stretch waited for the beat: asked for it again");
                CancelRun(early, restore: false);
                // The board moved by the cues of the line just heard (a run's step, a figure landing). Told nothing, the stretch
                // asked again read the moved board as its own mistake and took back what it had said.
                if (early.AskedAtBoard != BoardRevision && Board is { ByCandidate: false } && Walk is { Note: null } walking)
                    walking.Note = new Directive.BoardMovedByYourCues();
                StartCarryOn(speculative: false);
            }
            return;
        }
        var s = Settings.Silence;
        if (!(Elapsed - w.LastAskAt >= s.CarryOnRetry)) { ScheduleWakeAtElapsed(w.LastAskAt + s.CarryOnRetry); return; }
        if (beatPassed)
        {
            StartCarryOn(speculative: false);
        }
        else if (Settings.SpeculativeStart)
        {
            StartCarryOn(speculative: true);
            ScheduleWakeAtElapsed(due);
        }
        else
        {
            ScheduleWakeAtElapsed(due);
        }
    }

    /// The step they picked, asked again when its reply was cancelled before a word of it was heard. Returns whether it was.
    internal bool ReissuePickedStep()
    {
        if (Walk is not { } w || w.YourTurn || w.PickedPending is not { } number || !Started || Ended || PausedAt is not null || w.Held
            || StartingRun || w.AddingTyped || TalkerFailure is not null || TalkerRetry is not null || RoomPending
            || Utterance is not null || Turn is not null || Stall is not null || ReplyOwed is not null)
            return false;
        if (Run is { } r)
        {
            if (!r.IsEarlyCarryOn) return false;
            CancelRun(r, restore: false);
        }
        LogGuard($"the reply to the step they picked wasn't heard: asked for {LessonOutline.Tag(number)} again");
        StartRun(RunTrigger.PickedStep, directives: [new Directive.PickedStep(number)]);
        return true;
    }

    internal void StartCarryOn(bool speculative)
    {
        Walk?.LastAskAt = Elapsed;
        StartRun(RunTrigger.CarryOn, directives: CarryOnDirectives, speculative: speculative);
    }

    /// The last line heard ended on a question ("Any questions so far?"): the beat is longer, and silence still means go on.
    internal bool LastLineAsks => EndsOnAQuestion(LastInterviewerLine);

    /// The beat after the last line heard: the question's, else the stretch's, longer when the line put a figure up, and shorter or
    /// longer with the lesson's speed.
    internal double CarryOnBeat(WalkState w)
    {
        var s = Settings.Silence;
        if (LastLineAsks) return s.CarryOnAfterQuestion;
        var beat = s.CarryOnAfter + (w.LastLineShowedFigure ? s.CarryOnAfterFigure : 0);
        return Math.Max(s.CarryOnFloor, beat / s.LessonSpeed);
    }

    /// The verbs whose cue puts a figure up or shows more of one: something new to look at. A note, a mark, the laser or a
    /// run's step is not.
    internal static readonly HashSet<string> FigureUpVerbs = ["show", "add", "see", "put", "run", "try", "draw", "picture"];

    /// Whether a drawing puts a figure up.
    internal static bool PutsFigureUp(BoardDrawing drawing) =>
        drawing is BoardDrawing.CuesCase c && c.Tag.Cues.Any(cue => FigureUpVerbs.Contains(cue.Verb));

    internal static bool EndsOnAQuestion(string line)
    {
        var end = line.Length;
        while (end > 0 && (char.IsWhiteSpace(line[end - 1]) || "\"'”’)".Contains(line[end - 1]))) end--;
        return end > 0 && line[end - 1] == '?';
    }

    /// A carry-on that ended with nothing heard. The next one asks again; a second in a row holds the lesson for Go on.
    internal void NoteEmptyCarryOn()
    {
        if (Walk is not { } w) return;
        w.EmptyCarryOns += 1;
        if (w.EmptyCarryOns >= EmptyCarryOnsBeforeHold)
        {
            w.Held = true;
            LogGuard($"{w.EmptyCarryOns} carry-ons in a row said nothing: the lesson waits for the learner or Go on");
        }
    }

    internal const int EmptyCarryOnsBeforeHold = 2;

    // MARK: - The step

    /// A reply's step tag (from 1). In range, the reply opens that step; the cursor moves only once the line is heard.
    /// Out of range, it is ignored and the teacher is told on its next turn. Outside a walkthrough it is a stray.
    internal void ApplyStep(int number)
    {
        if (Walk is not { YourTurn: false } w)
        {
            Run?.StrayTags.Add(LessonOutline.Tag(number));
            return;
        }
        Run?.StepWritten = number;
        if (!(number - 1 >= 0 && number - 1 < w.Outline.Steps.Count))
        {
            w.OutOfRange = number;
            // This reply wrote the bad tag, so hearing it tells the teacher nothing about it.
            Run?.ToldOutOfRange = null;
            if (Run?.UtteranceID is { } uid && Utterance is { } cur && cur.Id == uid) cur.ToldOutOfRange = null;
            LogGuard($"ignored {LessonOutline.Tag(number)}: the lesson has {w.Outline.Steps.Count} steps");
            return;
        }
        // A written lesson goes step by step: a tag that skips ahead or goes back, unless the learner picked that step, is
        // ignored. Taken, a learner's "can we go to page loads next?" opened steps 1 2 3 5 6 4 5 7, one step's answer given
        // away with its question never asked (13 Dec).
        if (w.Asks && w.Outline.Steps.Any(st => st.Story is not null) && Run?.Trigger != RunTrigger.PickedStep && w.Current is { } current
            && number - 1 != current && number - 1 != current + 1)
        {
            w.OutOfOrder = number;
            LogGuard($"ignored {LessonOutline.Tag(number)}: out of order on step {current + 1}");
            return;
        }
        // The next step, with words said and this step's exit check still to ask: the reply ends before it, and the carry-on
        // asks the exit check (`ContinueLessonToExit`). Taken, a judged lesson skipped the exit check in 5 of 11 steps (13 Dec).
        if (w.Asks && w.Outline.Steps.Any(st => st.Story is not null) && Run?.Trigger != RunTrigger.PickedStep && w.Current is { } openStep
            && number - 1 == openStep + 1 && OverrunExitDue && (Run?.Delivered ?? 0) > 0)
        {
            LogGuard($"held {LessonOutline.Tag(number)}: step {openStep + 1}'s exit check is still to ask, so the reply ends here");
            Run?.ClosedEarly = true;
            FinishRun();
            return;
        }
        Run?.Step = number - 1;
        if (w.Current != number - 1) LightMapPart(number - 1);
        // A reply that opens a step is the lesson, not a short answer: from the tag on it is a stretch of its own under the
        // long caps in a stepped lesson and at the recap, whatever came before it (`StartStretch`). A walkthrough's stretch keeps
        // its short caps. The recap says the lesson again on purpose: no repetition check.
        Run?.Filter.StartStretch(w.Asks || w.Outline.Steps[number - 1].IsRecap);
        if (w.Outline.Steps[number - 1].IsRecap) Run?.Repetition = null;
        if (Run?.UtteranceID is { } id && Utterance is { } u && u.Id == id) u.Step = number - 1;
    }

    /// A line of the lesson was heard: the cursor follows its step, a hold its okay asks for, and what it told is told. A
    /// reply to a picked step, or one that opens it, settles the pick. A line heard to its closing question is a check-in, or at
    /// the recap the question whether to go over anything again; a recap line heard whole is not said again.
    internal void WalkLineHeard(Utterance u, string heard)
    {
        if (Walk is not { YourTurn: false } w) return;
        w.EmptyCarryOns = 0;
        w.LastLineShowedFigure = u.PutFigure;
        // The recap heard to its end is not said again; one cut off is. A map recap is heard once its stretches are.
        if ((u.Step ?? w.Current) is { } at && w.Outline.Steps[at].IsRecap && u.FeedDone && heard == u.DisplayText)
        {
            w.RecapLines += 1;
            var walksTheMap = w.Outline.RecapWalksTheMap(w.Outline.Steps[at]);
            if (!walksTheMap || w.RecapLines >= RecapStretches(w.Outline)) w.RecapHeard = true;
        }
        // A stepped lesson's line that opens another step starts that step's question afresh, a step gone back to included,
        // and so does the current step picked again in the list.
        var reopened = w.Asks && u.Trigger == RunTrigger.PickedStep && u.Step is not null && u.Step == w.Current;
        if (w.Asks && u.Step is { } opened && (opened != w.Current || reopened))
        {
            w.AskedIn = null; w.AnsweredIn = null; w.FollowUpWaits = false; w.AnswerReplyDue = false;
            w.ExitAskedIn = null; w.ExitAnsweredIn = null; w.QuestionWaitsIn = null;
            w.OutOfOrder = null;
        }
        var replyToAnswer = w.Asks && w.AnswerReplyDue;
        if ((u.Step ?? w.Current) is { } asked && EndsOnAQuestion(heard))
        {
            if (w.Outline.Steps[asked].IsRecap)
            {
                w.RecapAsked = true;
            }
            else if (w.Asks)
            {
                // The reply to their answer that ends on a question is the one follow-up to a partly right answer: it waits
                // for its own answer. A later question in the explanation doesn't stop it.
                if (w.AskedIn == asked && w.AnsweredIn == asked)
                {
                    if (w.AnswerReplyDue && !w.FollowUpWaits)
                    {
                        w.AnsweredIn = null; w.FollowUpWaits = true;
                    }
                    else if ((!w.AnswerReplyDue || w.FollowUpWaits) && w.Outline.Steps[asked].Story?.Exit is not null && w.ExitAskedIn != asked)
                    {
                        // A written step's line that ends on a question once its own is answered and replied to: its exit check;
                        // so is a question in the reply to the follow-up's answer, as the follow-up is used.
                        w.ExitAskedIn = asked;
                    }
                }
                else
                {
                    w.AskedIn = asked;
                }
            }
            else
            {
                w.CheckedInAt = asked;
            }
        }
        // A question in the reply to an answer, the exit check's included, waits for their words (a question earlier in the
        // explanation doesn't); a nudge, or a line ending on no question, ends the wait. Not waited for, a carry-on 15 s later
        // answered the reply's own question ("The ones left are the capitals.", 13 Dec).
        if (w.Asks && (u.Step ?? w.Current) is { } waitIn && !w.Outline.Steps[waitIn].IsRecap)
        {
            w.QuestionWaitsIn = EndsOnAQuestion(heard) && (w.ExitAnsweredIn == waitIn || replyToAnswer) && u.Trigger != RunTrigger.Nudge
                ? waitIn : null;
        }
        // A silence nudge told the deciding question's answer: the step counts as told, and its explanation carries on.
        if (w.Asks && u.Directives.Any(d => d is Directive.AnswerYourQuestion) && w.Current is { } toldIn && w.AskedIn == toldIn
            && w.AnsweredIn != toldIn && !w.FollowUpWaits)
        {
            w.AnsweredIn = toldIn;
        }
        // A silence nudge while a written step's exit check waits tells it: the step is done, and the lesson moves on.
        if (w.Asks && u.Trigger == RunTrigger.Nudge && w.Current is { } exitIn && w.ExitAskedIn == exitIn && w.ExitAnsweredIn != exitIn
            && (u.Step is null || u.Step == exitIn) && !EndsOnAQuestion(heard))
        {
            w.ExitAnsweredIn = exitIn;
        }
        if (w.Asks) w.AnswerReplyDue = false;
        if (u.Directives.Any(d => d is Directive.CloseLesson)) w.Closed = true;
        // "Hold on": the teacher's okay, then nothing until they speak, type or press Go on.
        if (u.Directives.Any(d => d is Directive.ThinkingTime)) w.Held = true;
        if (w.Note is { } note && u.Directives.Contains(note)) w.Note = null;
        if (u.ToldOutOfRange is { } told && w.OutOfRange == told) w.OutOfRange = null;
        if (w.PickedPending is { } picked && (u.Trigger == RunTrigger.PickedStep || u.Step == picked - 1)) w.PickedPending = null;
        if (reopened) StepReopened();
        if (u.Step is { } step) MoveCursor(step);
    }

    /// A line of the lesson started to sound: the step it opens is logged now, while the learner hears it begin, not when the
    /// line ends.
    internal void WalkLineSounded(Utterance u)
    {
        if (u.Step is { } step) LogLessonStep(step);
    }

    internal void LogLessonStep(int index)
    {
        if (Walk is not { } w || w.LoggedStep == index) return;
        w.LoggedStep = index;
        w.LessonStartedAt ??= Elapsed;
        Log(new SessionEvent.KindType.LessonStep(index + 1, w.Outline.Steps[index].Title));
    }

    /// The lesson is on step `index` (from 0): logged unless its line already was, and the stage follows it, approach from
    /// the first step, wrap-up at the recap.
    internal void MoveCursor(int index)
    {
        if (Walk is not { } w || w.YourTurn || w.Current == index) return;
        w.Current = index;
        w.StepStartedAt = Elapsed;
        LogLessonStep(index);
        var step = w.Outline.Steps[index];
        SetPhase(step.IsRecap ? Phase.WrapUp : Phase.Approach, reason: $"lesson step {index + 1}");
        if (w.Asks) StepOpened(index);
    }

    /// The live state's lesson line: the step heard last with its material, its pace and whether it may check in, and the step
    /// that comes next with its tag. At the recap, how to close. A tag that named no step is told until a reply asked with it is
    /// heard (`TalkerRun.ToldOutOfRange`).
    internal string? LessonLine()
    {
        if (Walk is not { } w) return null;
        if (w.YourTurn) return w.Asks ? StepsYourTurnLine(w) : YourTurnLine;
        if (w.Asks) return StepsLessonLine(w);
        var steps = w.Outline.Steps;
        string line;
        if (w.Current is { } i)
        {
            var step = steps[i];
            line = $"Lesson: step {i + 1} of {steps.Count}, ";
            if (step.IsRecap)
            {
                line += "the recap, the last step. "
                    + (w.RecapAsked ? RecapAskedLine : w.RecapHeard ? RecapHeardLine
                        : RecapLine(w.Outline.CodeStep is not null && !Config.Dossier.IsBuildRound,
                            map: w.Outline.RecapWalksTheMap(step)));
            }
            else
            {
                line += $"\"{step.Ask}\".";
                if (step.Goal.Length > 0) line += " Its goal: " + step.Goal + (".!?".Contains(step.Goal[^1]) ? "" : ".");
                if (step.Figures.Count > 0) line += " Its figures: " + string.Join(", ", step.Figures) + ".";
                if (MapPartShown(i) is { } part) line += MapPartLine.Replace("{part}", part, StringComparison.Ordinal);
                if (step.Material is { } material) line += " It teaches " + material + ".";
                if (step.Run is { } run) line += " Its run: " + run;
                line += PaceLine(i, w);
                line += MayCheckIn(i, w) ? CheckInAllowed : NoCheckIn;
            }
        }
        else
        {
            line = $"Lesson: {steps.Count} steps, none started yet.";
        }
        var next = (w.Current ?? -1) + 1;
        if (next >= 0 && next < steps.Count)
        {
            var step = steps[next];
            line += $" Next: step {next + 1}, " + (step.IsRecap ? "the recap" : $"\"{step.Ask}\"")
                + $", opened with {LessonOutline.Tag(next + 1)}.";
        }
        if (w.OutOfRange is { } bad)
        {
            line += $" Your tag {LessonOutline.Tag(bad)} named no step of this lesson, so it was ignored.";
        }
        // The code, only when it is next or on screen: the line costs its length on every turn it is in.
        var onCode = w.Current is { } c && steps[c].IsCode;
        if ((w.CodeShown is not null || onCode) && SolutionListing(w.CodeShown ?? Language) is { } shown)
        {
            line += $"\nThe solution on screen, read only ({SolutionLanguage(w.CodeShown ?? Language).DisplayName}), with line numbers:\n"
                + shown;
        }
        else if (next >= 0 && next < steps.Count && steps[next].IsCode && SolutionListing(Language) is { } listing)
        {
            line += "\nNext is the code. The solution as it will appear on screen when that step opens "
                + $"({SolutionLanguage(Language).DisplayName}), with line numbers:\n" + listing;
        }
        return line;
    }

    /// Step `i` (from 0) may end on "Any questions so far?": not the first, and not within `WalkCheckInEvery` steps of the last.
    internal bool MayCheckIn(int i, WalkState w) =>
        w.CheckedInAt != i && i - (w.CheckedInAt ?? -1) >= Settings.Silence.WalkCheckInEvery;

    /// Where a carry-on may end on a question (`SettleClosingQuestion`): at the recap, on the code step (the offer to write it
    /// themselves), and on a step that may check in. `step` is the one the reply opened, else the step heard last. In a stepped
    /// lesson, only a step's deciding question, while it hasn't been asked: its explanation asks nothing.
    internal bool ClosingQuestionAllowed(int? step)
    {
        if (Walk is not { } w || (step ?? w.Current) is not { } i || i < 0 || i >= w.Outline.Steps.Count) return true;
        var s = w.Outline.Steps[i];
        // A written step's stretch may end on its exit check once its own question is answered.
        if (w.Asks) return s.IsRecap || w.AskedIn != i || (s.Story?.Exit is not null && w.AnsweredIn == i && w.ExitAskedIn != i);
        return s.IsRecap || s.IsCode || MayCheckIn(i, w);
    }

    /// The live state's lesson line once the learner has taken over.
    internal const string YourTurnLine = "Lesson: your turn. They chose to write the code themselves: the starter code is back in the editor "
        + "and Run is on. The walkthrough is over; teach as your turn says, from the stage you are in.";

    /// The best approach's code in a language, numbered as the editor numbers it; null when there is none in it.
    internal string? SolutionListing(CodeLanguage language)
    {
        if (LessonOutline.Solution(Config.Dossier, language) is not { } code) return null;
        // A Build project runs to a few hundred lines over several files.
        var build = Config.Dossier.IsBuildRound;
        return TalkerTurnState.NumberedExcerpt(code, maxLines: build ? 500 : 200, maxChars: build ? 16000 : 8000);
    }

    /// The language the code step's listing is in: a Build lesson's reference comes in Python and Java only.
    internal CodeLanguage SolutionLanguage(CodeLanguage language) =>
        LessonOutline.SolutionProject(Config.Dossier, language)?.Language ?? language;

    // MARK: - The code step and Your turn

    /// The solution the code step shows, in a language: what the room puts in the editor, read only. Null outside a lesson with a
    /// code step, or when the catalog has no code in that language.
    public Task<string?> SolutionCode(CodeLanguage language) => Actor.Run(() =>
        // A stepped lesson's code step is the learner's own: no solution goes on screen.
        Walk is not { Outline.CodeStep: not null, Asks: false } ? null : LessonOutline.Solution(Config.Dossier, language));

    /// The room put the solution in the editor, read only, in `language`: as the code step's reply starts to play, and again
    /// on a language switch. It is the teacher's code, not theirs: the editor's changes don't reach `code`, the code timeline
    /// or the lines they wrote, and Run is refused, until Your turn.
    public Task ShowSolution(CodeLanguage language) => Actor.Run(() =>
    {
        if (Walk is not { } w || w.YourTurn || w.Asks || w.Outline.CodeStep is null || !Started || Ended || w.CodeShown == language) return;
        w.CodeShown = language;
        Publish();
    });

    /// The solution is on screen: the editor's text is the teacher's.
    internal bool ShowsSolution => Walk?.CodeShown is not null;

    /// A language switch while the solution is on screen: the room shows it in the new language. Nothing of the editor is
    /// theirs to snapshot; their code is the new language's starter until Your turn.
    internal void SolutionLanguageChanged(CodeLanguage newLanguage, string starterCode)
    {
        var change = new LanguageSwitch(Elapsed, Language, newLanguage);
        Language = newLanguage;
        LanguageSwitches.Add(change);
        StarterCode = starterCode;
        Code = starterCode;
        CodeLinesWritten = 0;
        Walk?.CodeShown = newLanguage;
        Log(new SessionEvent.KindType.LanguageChanged(change.From, change.To));
        AddEvent(change.EventLine);
        Publish();
    }

    /// Your turn: the learner writes it themselves. The room brings back the starter code and turns Run on; here the lesson
    /// stops carrying on, the stage moves to coding, the thinker starts (its first run reads the lesson so far, with the learn
    /// thinker's prompt), and hints, the misread-problem cut-in and the stage moves work as in a Socratic lesson. The teacher
    /// stops and hands over in a line.
    public Task YourTurn() => Actor.Run(() =>
    {
        if (!Started || Ended || !BeginYourTurn(reason: "they pressed Your turn")) return;
        if (Utterance is { } u && !u.StopRequested) TakeOver();
        if (Run is { } r) CancelRun(r, restore: r.UtteranceID is null && !r.Speculative);
        AddEvent(YourTurnEvent);
        StartRun(RunTrigger.YourTurn, directives: [new Directive.YourTurnBegan()]);
        Publish();
    });

    internal const string YourTurnEvent = "[they chose to write it themselves: the starter code is back in the editor and Run is on]";

    /// The lesson hands over to the learner, by the button or the teacher's `[YOUR_TURN]`. Returns false where there is
    /// nothing to hand over: no walkthrough, a lesson without code, or a turn already begun.
    internal bool BeginYourTurn(string reason)
    {
        if (Walk is not { } w || w.YourTurn || w.Outline.CodeStep is null || Ended) return false;
        w.YourTurn = true;
        w.CodeShown = null;
        w.Held = false;
        w.GoOnNow = false;
        w.PickedPending = null;
        w.Note = null;
        if (Run is { } r && r.IsEarlyCarryOn) CancelRun(r, restore: false);
        // The thinker comes on now: the settings have no public setter, and its schedule was off for the walkthrough.
        Settings.ThinkerSchedule.Enabled = true;
        ThinkerCadence = new ThinkerCadence(Settings.ThinkerSchedule);
        EnterCoding(reason);
        return true;
    }

    /// The stage moves to coding for Your turn. A recap heard already moved it to wrap-up; Your turn takes it back.
    internal void EnterCoding(string reason)
    {
        if (Phase == Phase.Coding || Phase >= Phase.Ended) return;
        if (Phase < Phase.Coding) { SetPhase(Phase.Coding, reason: $"your turn: {reason}"); return; }
        var from = Phase;
        Phase = Phase.Coding;
        PhaseStartedAt = Elapsed;
        PhaseTimeline.Add(new PhaseMark(Phase.Coding, Elapsed));
        Log(new SessionEvent.KindType.PhaseChanged(from, Phase.Coding, $"your turn: {reason}"));
        RequestThinker(ThinkerUpdate.Reason.PhaseChange, delay: Settings.ThinkerSchedule.TurnDebounce);
    }

    /// How the lesson keeps time: how long it and this step have run, and, once this step has run past its share while the
    /// lesson is behind (or past twice its share whatever the lesson), the order to leave out a stretch it can spare and move
    /// on. Once the steps already done took well over their share (`WalkLessonBehind`), the same for every step from here.
    /// Neither ends the lesson, cuts an explanation short or skips what a word means: the learner may ask as much as they
    /// like, and the most either takes is one stretch from a step.
    internal string PaceLine(int i, WalkState w)
    {
        if (w.LessonStartedAt is not { } started) return "";
        var shares = StepShares(w.Outline);
        double before = shares.Take(i).Sum(), share = shares[i];
        double inLesson = Elapsed - started, onStep = Elapsed - w.StepStartedAt;
        var behind = (onStep > share && inLesson > before + share) || onStep > 2 * share;
        var wellBehind = i > 0 && w.StepStartedAt - started > before * Settings.Silence.WalkLessonBehind;
        var state = wellBehind ? WellBehindPace + (behind ? " " + FinishStep : "")
            : behind ? BehindPace : "on plan.";
        return $" Pace: {PhaseGuards.Clock(inLesson)} into the lesson, {PhaseGuards.Clock(onStep)} on this step, " + state;
    }

    /// Each step's share of the lesson's time: `WalkStepTarget`, the opening on the whole `WalkOpeningShare` times it and the
    /// question `WalkQuestionShare` times it.
    ///
    /// The written steps together take at most `WalkStoryLesson`: past it, each one's share is scaled down to fit.
    internal List<double> StepShares(LessonOutline outline)
    {
        var s = Settings.Silence;
        var shares = outline.Steps.Select((step, i) =>
            step.Story is { } story ? Math.Max(s.WalkStepTarget, s.WalkStoryStretch * (story.Beats.Count + 3))
                : i == outline.OpeningStep ? s.WalkStepTarget * s.WalkOpeningShare
                : i == outline.QuestionStep ? s.WalkStepTarget * s.WalkQuestionShare : s.WalkStepTarget).ToList();
        var written = outline.Steps.Select((step, i) => step.Story is not null ? shares[i] : 0).Sum();
        if (written <= s.WalkStoryLesson) return shares;
        var scale = s.WalkStoryLesson / written;
        return outline.Steps.Select((step, i) => step.Story is not null ? shares[i] * scale : shares[i]).ToList();
    }

    // MARK: - The map

    /// Step `i`'s part of the map, when the board's menu has the map and that group: what the lesson line names and the board
    /// lights as the step opens, or in a written step once its question is settled (`MapPartHeld`). The classes' map takes the class picture's groups, the stages whose change it shows
    /// (`formats/figure.json` engine.classMap); the recap's bare map brings it back whole.
    internal string? MapPartShown(int i)
    {
        if (!Config.UsesCues || Walk?.Outline.MapPart(i) is not { } part) return null;
        var colon = part.IndexOf(':');
        var id = colon < 0 ? part : part[..colon];
        var figures = Config.Board?.Facts["figures"]?.ArrayValue ?? [];
        if (!figures.Any(f => f["id"]?.StringValue == id)) return null;
        if (colon < 0) return part;
        var group = part[(colon + 1)..];
        var owner = id == LessonOutline.ClassesMapFigure ? LessonOutline.ClassesFigure : id;
        var map = figures.FirstOrDefault(f => f["id"]?.StringValue == owner);
        if (map?["groups"]?.ArrayValue?.Select(g => g.StringValue).ToList() is not { } groups || (!groups.Contains(group) && group != "all")) return null;
        return part;
    }

    /// A reply opens step `i`: the board lights the step's own part of the map (a show of its group lights it on the pinned
    /// map, `formats/figure.json` engine.map), as the first cue of the reply's first sentence. It waits for that sentence's first
    /// tag (`ReleaseMapLight`): when the teacher's first cue shows or adds the same group, the teacher's goes alone, since the
    /// two had collided and the teacher's was refused as again. A step with no part of its own lights nothing, and the board's
    /// new step heading darkens what the last step lit. Judged lessons had gone up to five steps with the map lit where an
    /// earlier step left it.
    /// A written step's part is held while its question waits (`MapPartHeld`); the step before, left before its own was lit, has it lit here.
    internal void LightMapPart(int i)
    {
        if (Run is null) return;
        var left = Run.Trigger != RunTrigger.PickedStep && Walk?.Current is { } last && AsksWrittenQuestion(last) ? UnlitPart(last) : null;
        Run.MapLight = (MapPartHeld(i) ? null : MapPartShown(i)) ?? left;
    }

    /// Step `i` is a written one (a story question's) of a lesson that asks, with a question to answer before its part is seen.
    internal bool AsksWrittenQuestion(int i) =>
        Walk is { Asks: true, YourTurn: false } w && i >= 0 && i < w.Outline.Steps.Count
            && w.Outline.Steps[i].Story is not null && w.Outline.Steps[i].Ask.Length > 0;

    /// They asked twice to be taught, not asked: step `i`'s question is dropped unless it was already answered.
    internal bool StepQuestionDropped(int i) => LostApplies && Lost.TeachRequests >= 2 && Walk?.AnsweredIn != i;

    /// Written step `i`'s question is settled: answered or told, with the reply that took the answer heard (a wrong answer's reply asks
    /// again, and `AnsweredIn` is null once more), or dropped.
    internal bool WrittenAnswerTaken(int i) =>
        Walk is { } w && AsksWrittenQuestion(i) && ((w.AnsweredIn == i && !w.AnswerReplyDue) || StepQuestionDropped(i));

    /// Step `i`'s part of the map while it isn't lit and no line on its way lights it.
    internal string? UnlitPart(int i)
    {
        if (Walk is not { } w || MapPartShown(i) is not { } part || w.ShownParts.Contains(part)) return null;
        var coming = (Run?.Drawings ?? []).Concat(Utterance?.Chunks.SelectMany(c => c.Drawings) ?? []);
        return coming.Any(d => PartsShown(d.Drawing).Contains(part)) ? null : part;
    }

    /// Step `i`'s part of the map waits: a written step's part is the answer to its own question. Lit as the step opened, a judged
    /// lesson's learner read the answer off the board before the question. A part an earlier step lit gives nothing away.
    internal bool MapPartHeld(int i) =>
        Walk is { } w && AsksWrittenQuestion(i) && MapPartShown(i) is { } part && !w.ShownParts.Contains(part) && !WrittenAnswerTaken(i);

    /// The parts of figures a drawing's cues show or add (`diagram:cache`).
    internal static List<string> PartsShown(BoardDrawing drawing) =>
        drawing is BoardDrawing.CuesCase { Tag: var tag }
            ? tag.Cues.Where(c => c.Verb is "show" or "add")
                .Select(c => c.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries).ElementAtOrDefault(1)).OfType<string>().ToList()
            : [];

    /// The lesson line's words on step `i`'s part of the map, empty without one.
    internal string MapPartWords(int i)
    {
        if (MapPartShown(i) is not { } part) return "";
        var words = MapPartHeld(i) ? MapPartHeldLine : WrittenAnswerTaken(i) ? MapPartSettledLine : MapPartLine;
        return words.Replace("{part}", part, StringComparison.Ordinal);
    }

    /// The light-up waiting for the reply's first cue, sent now: before the tag `raw` the reply is about to read, or before its
    /// first sentence when no tag came first. Dropped when that tag's first cue is a show or an add of the same part.
    internal void ReleaseMapLight(string? raw = null)
    {
        if (Run?.MapLight is not { } part) return;
        Run.MapLight = null;
        if (raw is not null && FirstCueShows(raw, part))
        {
            LogGuard($"the teacher lights the step's part of the map itself: {part}");
            return;
        }
        LogGuard($"the board lights the step's part of the map: show {part}");
        AcceptCues($"{BoardDrawing.TagWord} show {part}", 0);
    }

    /// Whether a tag's first cue is a show or an add of `part` (`show diagram:cache`).
    internal static bool FirstCueShows(string raw, string part)
    {
        var inner = raw.Trim(' ', '\t');
        if (inner.ToUpperInvariant().StartsWith(BoardDrawing.TagWord, StringComparison.Ordinal)) inner = inner[BoardDrawing.TagWord.Length..];
        inner = inner.Trim(' ', '\t', ':');
        var first = inner.Split(';', 2)[0];
        var words = first.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return words.Length == 2 && (words[0] == "show" || words[0] == "add") && words[1] == part;
    }

    /// The lesson line's words on the step's part of the map, `{part}` its group.
    internal const string MapPartLine = " Its part of the map: {part}. The app lights it as the step opens, so don't show it again; point at a "
        + "part inside it by its name if you need to, and say in a few words where it sits in the whole before you zoom in.";
    /// The same for a written step: while its question waits, and once it is settled.
    internal const string MapPartHeldLine = " Its part of the map: {part}. It shows the answer to the step's question, so it isn't up yet: the app "
        + "lights it after the reply that takes their answer. Until then don't show it, point inside it or name what it will show; frame "
        + "the step on what is already up.";
    internal const string MapPartSettledLine = " Its part of the map: {part}. The step's question is settled, so the app lights it now: don't show it "
        + "again; point at a part inside it by its name if you need to, and say in a few words where it sits in the whole.";

    internal const string FinishStep = "Take this step to its end with one stretch fewer: leave out a side point, but keep every new word's "
        + "meaning and every number's working, and open the next step once its goal is clear (a question of theirs gets a "
        + "sentence or two first).";
    internal const string BehindPace = "behind the plan. " + FinishStep;
    internal const string WellBehindPace = "well behind the plan as a whole. From here, teach each step's main idea and leave out its side "
        + "points, at most one stretch a step; never cut an explanation short, skip a word's meaning or drop a number's working. "
        + "Answer a doubt in a sentence or two before you carry on. They may ask as much as they like: this only means no padding.";
    internal const string CheckInAllowed = " You may end this step's last stretch with a plain \"Any questions so far?\".";
    internal const string NoCheckIn = " No check-in on this step: don't ask whether they have questions.";
    /// The recap's order: what decided the design, or for a lesson with code, the solution. A design lesson that built its map
    /// ends on the whole map, walked once.
    internal static string RecapLine(bool code, bool map = false) => map ? RecapMapLine :
        $"In one stretch of about three sentences say in plain words what decided the {(code ? "solution" : "design")} most, the trap to avoid and "
            + "the one idea to keep. Then ask once whether there's anything they'd like to go over again, and stop there.";
    internal const string RecapMapLine = "The whole map is on the board. Walk it once, in three or four short stretches from where requests "
        + "come in to where things are kept: point at each part as you say in a sentence which question decided it, and keep the "
        + "reason, such as how parts that work side by side never clash. Then say the trap to avoid and the one idea to keep. Then "
        + "ask once whether there's anything they'd like to go over again, and stop there.";
    internal const string RecapHeardLine = "They have heard the recap: don't say it again. Ask once whether there's anything they'd like "
        + "to go over again, and stop there.";
    internal const string RecapAskedLine = "You have asked whether there's anything to go over again. If they said no, or nothing, close now "
        + "with [END] and a short goodbye. If they named something, go over it in a short stretch or two, with no [END], and "
        + "ask whether that settles it; close only once they have nothing more.";
    /// The map recap's stretches heard before it counts as heard (`WalkState.RecapLines`).
    internal const int MapRecapStretches = 3;

    /// A written lesson's recap walks its steps about two a stretch: an eleven-step one counted as heard after three said
    /// only page loads and the flood of views (13 Dec).
    internal static int RecapStretches(LessonOutline outline) =>
        Math.Max(MapRecapStretches, (outline.Steps.Count(s => s.Story is not null) + 1) / 2);
}
