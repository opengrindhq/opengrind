namespace OpenGrind.Core;

/// Renders a dossier as prompt text. Output is deterministic for a given dossier: it sits
/// in a cached prompt prefix, so the same input must give byte-identical text.
public static partial class DossierRenderer
{
    public enum Audience
    {
        /// Everything except reference code and the hidden test list: the talker speaks, and
        /// code in its context invites reading code aloud; failing tests reach it as run results.
        Talker,
        /// Everything, including reference implementations and every test.
        Thinker,
        /// Everything; the report also explains the optimal solution.
        Report,
        /// Learn's teacher (talker): the talker's view, with the ladder and hints framed for
        /// teaching rather than withholding, and the dossier's teaching notes when it has them.
        Teacher,
        /// Learn's second mentor (thinker) and the summary writer: everything, framed for teaching.
        Mentor,
        /// A walkthrough's teacher: the teacher's view framed for explaining, with the written solution (a design's chapter, a
        /// DSA question's editorial) and the lesson numbered for its step tags. No hint ladder and no held-back words: nothing
        /// is held back. No reference code: the code step's solution comes in the live state when it is next.
        Walker,
    }

    private static bool Teaches(Audience audience) => audience is Audience.Teacher or Audience.Mentor or Audience.Walker;
    /// The written solution the voice explains from: the mentor's and the report's, and a walkthrough's teacher's.
    private static bool SeesChapter(Audience audience) => SeesCode(audience) || audience == Audience.Walker;
    /// Reference code and every test: not for the voices (code in their context invites
    /// reading it aloud; failing tests reach them as run results).
    private static bool SeesCode(Audience audience) => audience is not (Audience.Talker or Audience.Teacher or Audience.Walker);

    private static string Lines<T>(IEnumerable<T> items, Func<T, string> line) => string.Join("\n", items.Select(line));

    /// `lesson` is a DSA, SQL or Build walkthrough's outline, numbered for its step tags; a design's lesson is in its teaching notes.
    /// `menu` is the ids of the board's figure menu (`MenuFigures`): a design walkthrough's first step shows the question's
    /// picture from it.
    public static string Render(ProblemDossier d, Audience audience, LessonOutline? lesson = null, IReadOnlyList<string>? menu = null)
    {
        if (d.CodebaseRound is { } codebaseRound) return RenderCodebase(d, codebaseRound, audience);
        if (d.BuildRound is { } buildRound && d.Build is { } blueprint) return RenderBuild(d, buildRound, blueprint, audience, lesson);
        var output = new List<string>();
        if (d.Design is { } design)
        {
            output.Add($"## {d.Title} ({design.Level}; {design.Track})");
        }
        else
        {
            output.Add($"## {d.Title} ({RawEnum.Of(d.Difficulty)}; {string.Join(", ", d.Topics)})");
        }
        output.Add($"### Statement (the candidate sees this)\n{d.Statement.Trimmed}");
        if (d.Examples.Count > 0)
        {
            output.Add("### Examples (the candidate sees these)\n" + string.Join("\n", d.Examples.Select((e, i) =>
            {
                var s = $"{i + 1}. Input: {e.Input}\n   Output: {e.Output}";
                if (e.Explanation is { Length: > 0 } x) s += $"\n   Explanation: {x}";
                return s;
            })));
        }
        if (d.Constraints.Count > 0)
        {
            output.Add("### Constraints (the candidate sees these)\n" + Lines(d.Constraints, c => $"- {c}"));
        }
        if (d.StatementFigures.Count > 0)
        {
            output.Add("### Figures (the candidate sees these drawn under the examples)\n"
                + Lines(d.StatementFigures, f => $"- {f.Caption.Trimmed}: {f.Alt.Trimmed}"));
        }
        if (!d.IsDesign) output.Add($"### Signature\n{SignatureText(d.Signature)}");
        if (d.Design is { } scaled && scaled.Scale.Count > 0)
        {
            output.Add((audience == Audience.Walker
                ? "### Scale (the figures the design rests on; work each sum aloud, and say what it decides)\n"
                : "### Scale (the figures to answer with when they ask; the sums are theirs to do)\n")
                + Lines(scaled.Scale, s => $"- {s}"));
        }

        if (d.Clarifications.Count > 0)
        {
            output.Add((audience == Audience.Walker
                ? "### Clarifications (what the design assumes: state the ones a step needs as you reach it, and answer from them when asked)\n"
                : "### Clarifications (answer these when asked; volunteer only the marked ones)\n")
                + Lines(d.Clarifications, c =>
                    $"- Q: {c.Question}\n  A: {c.Answer}{(c.Volunteer ? "\n  (volunteer this without being asked)" : "")}"
                        + FigureLine(c.Figures, audience)));
        }
        if (d.SolutionLadder.Count > 0)
        {
            output.Add((audience == Audience.Walker
                ? (d.IsDesign ? "### Ways to design it (from the simplest to the strongest: explain them in this order, each one's limit leading to the next)\n"
                              : "### Solution ladder (from brute force to optimal: explain it in this order, each one's limit leading to the next)\n")
                : Teaches(audience)
                ? (d.IsDesign ? "### Ways to design it (from the simplest to the strongest: lead them up it one step at a time)\n"
                              : "### Solution ladder (from brute force to optimal: lead them up it one step at a time)\n")
                : (d.IsDesign ? "### Ways to design it (never reveal; from the simplest to the strongest)\n"
                              : "### Solution ladder (never reveal; from brute force to optimal)\n"))
                + Lines(d.SolutionLadder, step =>
                {
                    var s = $"- [{step.Id}] {step.Name}{(step.Optimal ? (d.IsDesign ? " (strongest)" : " (optimal)") : "")}: {step.Idea}\n";
                    s += d.IsDesign ? $"  Key idea: {step.KeyInsight}"
                        : d.Sql is not null ? $"  Key insight: {step.KeyInsight}"
                        : $"  Time {step.TimeComplexity}, space {step.SpaceComplexity}. Key insight: {step.KeyInsight}";
                    if (step.CommonBugs.Count > 0) s += $"\n  {(d.IsDesign ? "Common mistakes" : "Common bugs")}: " + string.Join("; ", step.CommonBugs);
                    if (SeesCode(audience) && step.ReferencePython is { Length: > 0 } code)
                    {
                        var language = d.Sql is not null ? "SQL" : "Python";
                        s += $"\n  Reference ({language}):\n```{language.ToLowerInvariant()}\n{code.Trimmed}\n```";
                    }
                    return s;
                }));
        }
        if (d.WrongApproaches.Count > 0)
        {
            output.Add((audience == Audience.Walker
                ? "### Tempting wrong approaches (show each where the lesson meets it: the idea, the case that breaks it, and why)\n"
                : "### Tempting wrong approaches\n")
                + Lines(d.WrongApproaches, w =>
                    $"- [{w.Id}] {w.Idea}\n  Why it fails: {w.WhyWrong}\n  Counterexample: {w.Counterexample}"
                        + (audience == Audience.Walker ? "" : $"\n  Probe question: {w.Probe}")
                        + FigureLine(w.Figures, audience)));
        }
        if (d.Hints.Count > 0 && audience != Audience.Walker)
        {
            output.Add((Teaches(audience)
                ? "### Hint ladder (Socratic first: one level at a time, lowest first)\n"
                : "### Hint ladder (one level at a time, lowest first)\n")
                + Lines(d.Hints.OrderBy(h => h.Level), h => $"- Level {h.Level}: {h.Text}\n  When: {h.When}"));
        }
        if (d.NeverReveal.Count > 0 && audience != Audience.Walker)
        {
            output.Add((Teaches(audience)
                ? "### Words that give the insight away (hold them back until they find the idea or ask for the answer; then name it plainly)\n"
                : "### Never say these until the hint ladder reaches them or the candidate says them first\n")
                + Lines(d.NeverReveal, p => $"- {p}"));
        }
        if (audience != Audience.Walker && SafeWords(d) is { } words) output.Add(words);
        if (Teaches(audience) && d.Teaching is { } teaching && !teaching.IsEmpty)
        {
            output.Add(TeachingNotes(teaching, walks: audience == Audience.Walker, menu: menu));
        }
        if (lesson is not null && !d.IsDesign) output.Add(LessonText(lesson));
        if (SeesCode(audience) && d.Tests.Count > 0)
        {
            output.Add("### Tests\n" + Lines(d.Tests, t =>
            {
                var args = string.Join(", ", t.Args.Select(a => Abbreviated(a)));
                var s = $"- {t.Id} [{RawEnum.Of(t.Category)}{(t.Visible ? ", visible" : "")}]: ({args}) -> {Abbreviated(t.Expected)}";
                if (t.Note is { Length: > 0 } note) s += $"  // {note}";
                return s;
            }));
        }
        if (d.Design is { } dives && dives.DeepDives.Count > 0)
        {
            output.Add((audience == Audience.Walker
                ? "### Deeper questions (explain each in the step it belongs to, or when the learner asks)\n"
                : "### Deep dive questions (where to push; pick for the weakest part of their design)\n")
                + Lines(dives.DeepDives, q =>
                    $"- {q.Question}\n  Good answer: {q.GoodAnswer}" + (audience == Audience.Walker ? "" : PushLine(q.Push))
                        + FigureLine(q.Figures, audience)));
        }
        if (d.FollowUps.Count > 0)
        {
            output.Add("### Follow-up questions\n"
                + Lines(d.FollowUps, f => $"- {f.Question}\n  Good answer: {f.GoodAnswer}" + FigureLine(f.Figures, audience)));
        }
        if (SeesCode(audience) && d.Rubric.Count > 0)
        {
            output.Add("### Rubric\n" + Lines(d.Rubric, r => $"- {RawEnum.Of(r.Dimension)}: strong = {r.Strong}; weak = {r.Weak}"));
        }
        if (d.InterviewerNotes.Trimmed.Length > 0)
        {
            output.Add($"### Interviewer notes\n{d.InterviewerNotes.Trimmed}");
        }
        if (SeesChapter(audience) && d.Design is { } reference && reference.ReferenceDesign.Trimmed.Length > 0)
        {
            output.Add((audience == Audience.Walker
                ? "### The written solution (the chapter you teach from: its reasons and numbers are what you explain, in your own words)\n"
                : "### A reference design (one good answer, not the only one)\n") + reference.ReferenceDesign.Trimmed);
        }
        if (audience == Audience.Walker && d.Editorial is { } editorial && editorial.Trimmed.Length > 0)
        {
            output.Add("### The written solution (what you explain from: its reasons and its worked example are what you teach, "
                + "in your own words)\n" + editorial.Trimmed);
        }
        return string.Join("\n\n", output);
    }

    /// A DSA or SQL walkthrough's steps, numbered for its step tags, with what each teaches.
    internal static string LessonText(LessonOutline lesson) =>
        "### The lesson, in order (you take its steps one at a time. Open step n with [STEP n]. Pose its question and answer it; "
            + "its goal is what you have made clear before you move on, never a line to read out)\n"
            + string.Join("\n", lesson.Steps.Select((step, i) =>
                $"{i + 1}. {step.Title}\n   Question: {step.Ask}\n   Goal: {step.Goal}"
                    + (step.Material is { } material ? $"\n   Teaches: {material}" : "")
                    + (step.Run is { } run ? $"\n   Its run: {run}" : "")
                    + (step.Figures.Count == 0 ? "" : "\n   Figures: " + string.Join(", ", step.Figures))));

    /// A Build round: the blueprint stage by stage, the classes to find, where to push, and for the
    /// second interviewer and the report the chapter of this round's format. A walkthrough's teacher sees it framed for explaining,
    /// with every stage open, the chapter, and `lesson` numbered for its step tags; nothing held back.
    internal static string RenderBuild(ProblemDossier d, BuildRoundNotes round, BuildBlueprint blueprint, Audience audience,
                                       LessonOutline? lesson = null)
    {
        var walker = audience == Audience.Walker;
        var output = new List<string> { $"## {d.Title} ({RawEnum.Of(d.Difficulty)}; low-level design, {round.Format.Title})" };
        if (walker)
        {
            output.Add("### How this session runs\nA walkthrough with no clock. Their screen shows the brief and every stage's "
                + "requirements and methods from the start. You explain the design step by step, then the reference project in their "
                + "editor, read only. If they take their turn, they build it from the starter, a project of files you see in full each "
                + "turn, and a run checks every stage.");
        }
        else if (Teaches(audience))
        {
            output.Add("### How this session runs\nStage by stage, with no clock. Their screen shows the brief and the open stage's "
                + "requirements and methods; the next stage opens when a run passes every test so far. Their code is a project of "
                + "files, which you see in full each turn. Tests decide whether code works; the design is what you teach.");
        }
        else if (round.Staged)
        {
            output.Add("### How this round runs (implementation)\nWorking code with you there. Their screen shows the brief and the "
                + "open stage's requirements and methods, and the next stage opens when a run passes every test so far. Their code "
                + "is a project of files, which you see in full each turn. Tests judge each stage; the design and how they talk "
                + "decide the rest.");
        }
        else
        {
            output.Add("### How this round runs (classic)\nThey talk and sketch. Their screen shows only the opener: \""
                + blueprint.Scenario.Opener + "\". Every requirement below is hidden until they ask for it, so answer each one "
                + "only when asked. They write class skeletons and the core flows as code in the editor; it may not run, and tests "
                + "aren't part of the verdict here. The design is.");
        }
        output.Add($"### The question in full (on the question's page; the brief below is what the room shows)\n{d.Statement.Trimmed}");
        if (round.Staged || Teaches(audience)) output.Add($"### The brief (on their screen)\n{blueprint.Scenario.Brief.Trimmed}");
        output.Add($"### The class the tests call\n{SignatureText(d.Signature)}");
        output.Add((walker ? "### Stages, in order (every one is on their screen from the start)\n"
            : round.Staged || Teaches(audience)
            ? "### Stages, in order (only the open stage and the ones before it are on their screen)\n"
            : "### Requirements (hidden until asked; answer with the answer given)\n")
            + string.Join("\n", blueprint.Stages.Select((stage, i) =>
            {
                var s = $"{i + 1}. [{stage.Id}] {stage.Title}: {stage.Goal}";
                var methods = BuildSpec.Methods(stage.Id, d).Select(m => m.Name).ToList();
                if (methods.Count > 0) s += "\n   Methods: " + string.Join(", ", methods);
                foreach (var r in blueprint.Requirements.Where(r => r.Stage == stage.Id))
                {
                    s += $"\n   - {r.Text}\n     If asked \"{r.Ask}\": {r.Answer}{(r.Volunteer == true ? " (say this without being asked)" : "")}";
                }
                return s;
            })));
        if (d.Clarifications.Count > 0)
        {
            output.Add("### Other questions they may ask\n" + Lines(d.Clarifications, c =>
                $"- Q: {c.Question}\n  A: {c.Answer}{(c.Volunteer ? "\n  (volunteer this without being asked)" : "")}" + FigureLine(c.Figures, audience)));
        }
        if (round.Entities.Count > 0)
        {
            output.Add((walker
                ? "### The classes a strong design has (bring each in where the lesson needs its job, and say why it is a class of its own)\n"
                : Teaches(audience)
                ? "### The classes a strong design has (let them find each one; name a class only once they have it)\n"
                : "### The classes a strong design has (never name them first; listen for each job)\n")
                + Lines(round.Entities, e => $"- {e.ClassName}{(e.Optional == true ? " (optional)" : "")}: {e.Responsibility}"));
        }
        if (d.SolutionLadder.Count > 0)
        {
            output.Add((walker
                ? "### Ways to design it (from the simplest to the strongest: explain them in this order, each one's limit leading to the next)\n"
                : Teaches(audience)
                ? "### Ways to design it (from the simplest to the strongest: lead them up it one step at a time)\n"
                : "### Ways to design it (never reveal; from the simplest to the strongest)\n")
                + Lines(d.SolutionLadder, step =>
                {
                    var s = $"- [{step.Id}] {step.Name}{(step.Optimal ? " (strongest)" : "")}: {step.Idea}\n  Key idea: {step.KeyInsight}";
                    if (step.CommonBugs.Count > 0) s += "\n  Common mistakes: " + string.Join("; ", step.CommonBugs);
                    return s;
                }));
        }
        if (d.WrongApproaches.Count > 0)
        {
            output.Add((walker
                ? "### Tempting wrong designs (show each where the lesson meets it: the idea, the case that breaks it, and why)\n"
                : "### Tempting wrong designs\n") + Lines(d.WrongApproaches, w =>
                $"- [{w.Id}] {w.Idea}\n  Why it fails: {w.WhyWrong}\n  The case that shows it: {w.Counterexample}"
                    + (walker ? "" : $"\n  Probe question: {w.Probe}")
                    + FigureLine(w.Figures, audience)));
        }
        if (d.Hints.Count > 0 && !walker)
        {
            output.Add((Teaches(audience)
                ? "### Hint ladder (Socratic first: one level at a time, lowest first)\n"
                : "### Hint ladder (one level at a time, lowest first)\n")
                + Lines(d.Hints.OrderBy(h => h.Level), h => $"- Level {h.Level}: {h.Text}\n  When: {h.When}"));
        }
        if (d.NeverReveal.Count > 0 && !walker)
        {
            output.Add((Teaches(audience)
                ? "### Words that give the design away (hold them back until they find the idea or ask for it; then name it plainly)\n"
                : "### Never say these until the hint ladder reaches them or the candidate says them first\n")
                + Lines(d.NeverReveal, p => $"- {p}"));
        }
        if (!walker && SafeWords(d) is { } words) output.Add(words);
        if (Teaches(audience) && d.Teaching is { } teaching && !teaching.IsEmpty)
        {
            // A walkthrough's lesson is its outline, numbered below with the code step and the recap.
            var notes = walker && lesson is not null ? teaching with { Lesson = [] } : teaching;
            output.Add(TeachingNotes(notes, walks: walker));
        }
        if (lesson is not null && d.Teaching is { IsStory: true } written)
        {
            // A written lesson's steps are taught as written, so they are given whole.
            output.Add(StoryLessonText([.. lesson.Steps.Select(s => new TeachingNotes.LessonStep(s.Ask, s.Goal, s.Figures, s.Story))], walks: true));
            if (StoryTermsText(written) is { } taught) output.Add(taught);
        }
        else if (lesson is not null)
        {
            output.Add(LessonText(lesson));
        }
        string Tagged(BuildQuestion q)
        {
            var tag = q.Stage is { } stage ? $" (once stage {stage} is built)" : q.Twist is { } twist ? $" (as twist {twist})" : "";
            return $"- {q.Question}{tag}\n  Good answer: {q.GoodAnswer}" + (walker ? "" : PushLine(q.Push)) + FigureLine(q.Figures, audience);
        }
        if (round.DeepDives.Count > 0)
        {
            output.Add((walker
                ? "### Deeper questions (explain each in the step it belongs to, or when the learner asks)\n"
                : "### Questions to push on (on the code they have; pick the weakest part)\n") + Lines(round.DeepDives, Tagged));
        }
        if (blueprint.Twists.Count > 0)
        {
            output.Add((walker
                ? "### Twists (every one is open from the start: explain each where the lesson reaches it, and say why the design bends for it)\n"
                : round.Staged
                ? "### Twists (a twist with a stage arrives as that stage; talk the others through at the end, in order)\n"
                : "### Twists (give them in order once the design and core flows are down; two or three fit)\n")
                + Lines(blueprint.Twists, t =>
                    $"- [{t.Id}] \"{t.Say}\"{(t.Stage is { } stage ? $" (built as stage {stage})" : "")}\n  "
                        + (walker ? "What changes: " : "Listen for: ") + string.Join(" ", t.ListenFor)));
        }
        if (round.FollowUps.Count > 0)
        {
            output.Add("### Follow-up questions\n" + Lines(round.FollowUps, Tagged));
        }
        if (SeesCode(audience) && d.Rubric.Count > 0)
        {
            output.Add("### Rubric\n" + Lines(d.Rubric, r => $"- {RawEnum.Of(r.Dimension)}: strong = {r.Strong}; weak = {r.Weak}"));
        }
        if (d.InterviewerNotes.Trimmed.Length > 0) output.Add($"### Interviewer notes\n{d.InterviewerNotes.Trimmed}");
        if (SeesChapter(audience) && round.ReferenceDesign.Trimmed.Length > 0)
        {
            output.Add((walker
                ? "### The written solution (the chapter you teach from: its reasons are what you explain, in your own words; its code is the project on screen at the code step)\n"
                : "### A reference design, as a chapter (one good answer, not the only one; its code passes every test)\n") + round.ReferenceDesign.Trimmed);
        }
        return string.Join("\n\n", output);
    }

    /// The dossier's teaching fields (`TeachingNotes`), for Learn's prompts. A walkthrough's lesson is numbered for its step tags,
    /// with the question and the recap the engine adds round it (`WalkthroughSteps`).
    internal static string TeachingNotes(TeachingNotes t, bool walks = false, IReadOnlyList<string>? menu = null)
    {
        var output = new List<string> { "### Teaching notes" };
        if (t.Intuition.Trimmed.Length > 0) output.Add($"Intuition (the path to the insight):\n{t.Intuition.Trimmed}");
        if (walks)
        {
            if (t.Prerequisites.Count > 0)
            {
                output.Add("Prerequisites (what a newcomer doesn't know yet: explain each in everyday words where it first comes up):\n" + Lines(t.Prerequisites, p => $"- {p}"));
            }
            if (t.IsStory)
            {
                output.Add(StoryLessonText(WalkthroughSteps(t, menu), walks: true));
                if (StoryTermsText(t) is { } words) output.Add(words);
                return string.Join("\n", output);
            }
            if (t.Lesson.Count > 0)
            {
                var steps = WalkthroughSteps(t, menu);
                output.Add("The lesson, in order (you take its steps one at a time. Open step n with [STEP n]. Pose its question and answer "
                    + "it; its goal is what you have made clear before you move on, never a line to read out):\n"
                    + string.Join("\n", steps.Select((step, i) =>
                        $"{i + 1}. Question: {step.Ask}\n   Goal: {step.Goal}"
                            + ((step.Figures ?? []).Count == 0 ? "" : "\n   Figures: " + string.Join(", ", step.Figures ?? [])))));
            }
            return string.Join("\n", output);
        }
        if (t.IsStory)
        {
            output.Add(StoryLessonText(t.Lesson, walks: false));
            if (StoryTermsText(t) is { } words) output.Add(words);
            return string.Join("\n", output);
        }
        if (t.Prerequisites.Count > 0)
        {
            output.Add("Prerequisites (check them if the learner seems lost):\n" + Lines(t.Prerequisites, p => $"- {p}"));
        }
        if (t.Lesson.Count > 0)
        {
            output.Add("The lesson, in order (follow it unless the learner leads elsewhere; a step's goal is its exit test: move on "
                + "once the learner can say or do it, not when you have said it):\n"
                + string.Join("\n", t.Lesson.Select((step, i) =>
                    $"{i + 1}. Ask: {step.Ask}\n   Goal: {step.Goal}"
                        + ((step.Figures ?? []).Count == 0 ? "" : "\n   Figures: " + string.Join(", ", step.Figures ?? [])))));
        }
        return string.Join("\n", output);
    }

    /// A design walkthrough's steps: the question first, then the big picture when the lesson shows the whole-system map, the
    /// lesson as written, then a recap. `menu` is the board's figure ids, for the question's picture.
    public static List<TeachingNotes.LessonStep> WalkthroughSteps(TeachingNotes t, IReadOnlyList<string>? menu = null)
    {
        if (t.IsStory) return [QuestionStep(menu ?? []), .. t.Lesson, StoryRecapStep(t)];
        return [QuestionStep(menu ?? []), .. (OpensWithMap(t) ? [BigPictureStep(t)] : new List<TeachingNotes.LessonStep>()), .. t.Lesson, new TeachingNotes.LessonStep(
            ask: "Recap: what shaped the design?",
            goal: "Names the questions that decided the design, the trap to avoid and the one idea to keep.",
            figures: OpensWithMap(t) ? [$"{MapFigure}:all"] : null)];
    }

    /// A written lesson's recap: its beats in order, the map whole beside it. No big picture comes before a written lesson's first
    /// step: its map grows from that step, and the recap is where it is seen whole.
    /// `map` is the whole map's name on the board: a Build lesson's is its classes' map.
    internal static TeachingNotes.LessonStep StoryRecapStep(TeachingNotes t, string map = $"{MapFigure}:all")
    {
        var beats = t.Recap ?? [];
        var figures = new List<string> { map };
        foreach (var name in beats.Select(b => b.Board).OfType<string>())
        {
            if (!figures.Contains(name) && FigureID(name) != FigureID(map)) figures.Add(name);
        }
        return new(
            ask: "Recap: what shaped the design?",
            goal: beats.Count == 0 ? "Names the questions that decided the design, the trap to avoid and the one idea to keep."
                : "The recap's beats, said in order, a stretch each, with the whole map up.",
            figures: figures);
    }

    /// A written lesson's steps as the teacher's notes, numbered for its step tags when `walks` (the question and the recap round
    /// them, from `WalkthroughSteps`): each step's frame, question, the answers it expects and the ones it knows are wrong, its
    /// one hint, its beats with their board moves and notes, its exit check, its word and the map's stage beside it.
    internal static string StoryLessonText(IReadOnlyList<TeachingNotes.LessonStep> steps, bool walks)
    {
        var head = walks
            ? "The lesson, written step by step, in order (you take its steps one at a time. Open step n with [STEP n]. Each step is "
                + "written to be taught as it stands: say its frame, ask its question, take the answer as the step expects, then say its "
                + "beats in order in your own words, each with its board move and note, then its exit check):\n"
            : "The lesson, written step by step, in order (follow it unless the learner leads elsewhere: frame each step, ask its "
                + "question, take the answer as the step expects, say its beats in order in your own words, then its exit check):\n";
        return head + string.Join("\n", steps.Select((step, i) =>
        {
            if (step.Story is not { } s)
            {
                var text = $"{i + 1}. Question: {step.Ask}\n   Goal: {step.Goal}";
                if ((step.Figures ?? []).Count > 0) text += "\n   Figures: " + string.Join(", ", step.Figures ?? []);
                return text;
            }
            var lines = new List<string> { $"{i + 1}. {s.Title}", $"   Frame: {s.Frame}", $"   Question: {step.Ask}" };
            if (s.Right.Count > 0) lines.Add("   A right answer says: " + string.Join("; ", s.Right));
            foreach (var w in s.Wrong)
            {
                lines.Add($"   A known wrong answer: \"{w.Says}\". It breaks because {w.Breaks}" + (w.Shows is { } shows ? $". Show: {shows}" : ""));
            }
            if (s.Hint.Length > 0) lines.Add($"   The hint, once, when they are stuck: {s.Hint}");
            lines.Add("   Beats, in order:");
            lines.AddRange(s.Beats.Select(b => "   - " + BeatText(b)));
            if (s.Exit is { } exit) lines.Add($"   Exit check: {exit}");
            if (s.Term is { } term) lines.Add($"   The word it teaches: {term.Name}, meaning {term.Plain}");
            if (s.Map is { } map) lines.Add($"   The map beside it: {map}");
            return string.Join("\n", lines);
        }));
    }

    /// A beat as the notes list it: what to say, then its board move and its note.
    internal static string BeatText(StoryBeat b) =>
        b.Say + (b.Board is { } board ? $" [board: {board}]" : "") + (b.Note is { } note ? $" [note: {note}]" : "");

    /// A written lesson's words and its recap: each word with its meaning and the step that teaches it, which is the first place
    /// it may be said; the recap's beats in order. Null when it has neither.
    internal static string? StoryTermsText(TeachingNotes t)
    {
        var output = new List<string>();
        if (t.Terms is { Count: > 0 } terms)
        {
            var titles = new Dictionary<string, string>();
            foreach (var s in t.Lesson.Select(l => l.Story).OfType<StoryStep>()) titles.TryAdd(s.Id, s.Title);
            output.Add("Words (each is taught in its step, meaning first, then the name; never use one before its step):\n"
                + string.Join("\n", terms.Select(w => $"- {w.Name}: {w.Plain} (taught in: {titles.GetValueOrDefault(w.Step, w.Step)})")));
        }
        if (t.Recap is { Count: > 0 } recap)
        {
            output.Add("The recap's beats, in order:\n" + string.Join("\n", recap.Select(b => "- " + BeatText(b))));
        }
        return output.Count == 0 ? null : string.Join("\n", output);
    }

    /// The whole-system map's figure id: a design question's figure of the whole system, shown a group at a time.
    internal const string MapFigure = "diagram";

    /// The question's picture: its people and outside systems with its key numbers, never a part of the design.
    internal const string QuestionFigure = "question";
    /// The chart of a design question's numbers: the question's picture when it has no `question` figure.
    internal const string LoadFigure = "load";

    /// The ids of a board's figure menu; none without a board.
    public static List<string> MenuFigures(BoardData? board) =>
        (board?.Facts["figures"]?.ArrayValue ?? []).Select(f => f["id"]?.StringValue).OfType<string>().ToList();

    /// The figure a design lesson's first step shows: `question` when the menu has it, else `load`, else none.
    public static string? QuestionPicture(IReadOnlyList<string> menu) =>
        new[] { QuestionFigure, LoadFigure }.FirstOrDefault(f => menu.Contains(f));

    /// A design lesson's first step: the question in plain words, before any part of the solution. Who uses the system and the
    /// one thing they do, what it must do, and the numbers that shape it, with the question's picture up when the menu has one.
    internal static TeachingNotes.LessonStep QuestionStep(IReadOnlyList<string> menu) => new(
        ask: "The question: who uses the system and for what, what must it do, and which numbers shape it?",
        goal: "In about a minute, two to four short stretches with a note each: who uses it and the one thing they do (the "
            + "story's person comes in here), what it must do, and the three or four numbers that shape it. No part of the design "
            + "is named yet. It ends by handing over to the whole system.",
        figures: QuestionPicture(menu) is { } picture ? [picture] : null);

    /// A design lesson opens on its map when its steps show the map: every design question with a lesson and a map does.
    public static bool OpensWithMap(TeachingNotes t) =>
        !t.IsStory && t.Lesson.Any(step => (step.Figures ?? []).Any(f => FigureID(f) == MapFigure));

    /// A design lesson's opening: the map, each part in a sentence, one request walked through it. The whole map, unless the
    /// lesson's first step names a group of it: then the map as far as that group, and later steps build the rest in place.
    internal static TeachingNotes.LessonStep BigPictureStep(TeachingNotes t)
    {
        var first = (t.Lesson.FirstOrDefault()?.Figures ?? []).FirstOrDefault(f => FigureID(f) == MapFigure && f.Contains(':'));
        var upto = first ?? $"{MapFigure}:all";
        return new(
            ask: "The big picture: what are the parts of the whole system, and how does one request pass through them?",
            goal: (first == null ? "The whole map is on the board" : "The map's first parts are on the board, the rest to come a step at a time")
                + ", its parts grouped into three or four roles in plain words. One request is walked "
                + "through it once, from start to end, in about two minutes. Each part gets its name in the step that zooms into it.",
            figures: [upto]);
    }

    /// The figure a step's figure entry names: `diagram` for `diagram:start`.
    internal static string FigureID(string entry) => entry.IndexOf(':') is var i and >= 0 ? entry[..i] : entry;

    /// The figures a dossier item names, for a teacher: ids of the sheet's menu, or id:group for one group
    /// of it. An interviewer's prompts leave them out until an interview can show example groups.
    internal static string FigureLine(IReadOnlyList<string>? figures, Audience audience)
    {
        if (!Teaches(audience) || figures is null || figures.Count == 0) return "";
        return "\n  Figures: " + string.Join(", ", figures);
    }

    /// A deep dive's second push.
    internal static string PushLine(string? push)
    {
        if (push is null || push.Trimmed.Length == 0) return "";
        return $"\n  If the answer stays at the surface, push: {push.Trimmed}";
    }

    /// The dossier's safe words: what to say for a held-back phrase before the learner has found it.
    internal static string? SafeWords(ProblemDossier d)
    {
        if (d.SafeWords is not { Count: > 0 } words) return null;
        return "### Safe words (when you must name one of those before they have found it, say this instead)\n"
            + Lines(words, w => $"- for \"{w.Phrase}\": {w.Say}");
    }

    /// "two_sum(nums: list<int>, target: int) -> list<int>"
    public static string SignatureText(Signature signature)
    {
        static string Params(IEnumerable<Param> ps) => string.Join(", ", ps.Select(p => $"{p.Name}: {p.Type}"));
        switch (signature)
        {
            case Signature.Function function:
                var f = function.Value;
                var s = $"{f.Name}({Params(f.Params)}) -> {f.Returns}";
                if (f.InPlaceArgument is { } i && i >= 0 && i < f.Params.Count)
                {
                    s += $" (modifies {f.Params[i].Name} in place; its final value is the answer)";
                }
                return s;
            case Signature.Design design:
                var d = design.Value;
                var lines = new List<string> { $"class {d.ClassName}({Params(d.Constructor)})" };
                lines.AddRange(d.Methods.Select(m => $"  {m.Name}({Params(m.Params)}) -> {m.Returns}"));
                return string.Join("\n", lines);
            default:
                throw new ArgumentOutOfRangeException(nameof(signature));
        }
    }

    /// Minutes as "m:ss": 754 s → "12:34".
    public static string Clock(double seconds)
    {
        var total = (int)Math.Max(0, Math.Floor(seconds));
        return $"{total / 60}:{total % 60:00}";
    }

    /// Large test values would put tens of thousands of tokens into every thinker prompt for no
    /// benefit: the thinker reasons about them from run results. Long values are summarised.
    internal static string Abbreviated(JSONValue value, int limit = 160)
    {
        var text = value.CompactText;
        if (Characters.Count(text) <= limit) return text;
        if (value is JSONValue.Array array)
        {
            // The shown items are abbreviated too: a design test's first operation carries the
            // constructor's arguments, and a 10,000-value array there made the kth-largest
            // thinker prompt ~50K tokens (found by `opengrind simulate`).
            var items = array.Value;
            return $"[{items.Count} items: {string.Join(", ", items.Take(5).Select(i => Abbreviated(i, Math.Max(40, limit / 4))))}, …]";
        }
        if (value is JSONValue.String str)
        {
            return $"\"{Characters.Prefix(str.Value, 40)}…\" ({Characters.Count(str.Value)} chars)";
        }
        return Characters.Prefix(text, limit) + "…";
    }
}
