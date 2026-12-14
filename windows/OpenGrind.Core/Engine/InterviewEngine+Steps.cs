namespace OpenGrind.Core;

/// A stepped Socratic lesson: a Socratic lesson on a question with a lesson outline (`PromptName.Steps`). It shares the
/// walkthrough's outline, `[STEP n]`, the step list, the map lit for a step, the pace and the notes column
/// (`InterviewEngine+Walkthrough.cs`, `WalkState.Asks`). What differs: each step is framed, then the teacher asks its one
/// deciding question and waits; once it is answered or told, the rest of the step carries on by itself as a walkthrough's
/// stretches do (`StepCarriesOn`), and the next step waits again for its question's answer; there is no Go on; the second mentor
/// stays on and writes each step's deciding question first in its playbook; and the code step is the learner's own from the
/// moment it opens.
public sealed partial class InterviewEngine
{
    /// A stepped lesson is in a step's explanation, so it carries on by itself as a walkthrough does (`CheckCarryOn`): a step is
    /// on, and its deciding question isn't waiting for their answer (answered, told by a silence nudge or without being asked,
    /// or the step has none).
    /// Before the first step it waits: the opening opens step 1 itself and ends on its question. While a question of the step
    /// waits (the deciding question or its follow-up), it waits for them.
    internal bool StepCarriesOn =>
        Walk is { Asks: true, YourTurn: false, Current: { } i } w && !(w.ExitAskedIn == i && w.ExitAnsweredIn != i)
        && w.QuestionWaitsIn != i
        && (w.AskedIn != i || w.AnsweredIn == i);

    /// A stepped lesson's step (not the recap, not Your turn) has run past twice its share of the time (`StepShares`), so
    /// every reply is told to close it and open the next (`Directive.StepOverrun`), not only the pace line, which a teacher
    /// following a side question passes over.
    internal bool StepOverrun =>
        Walk is { Asks: true, YourTurn: false, Finished: false, Current: { } i, LessonStartedAt: not null } w
        && i >= 0 && i + 1 < w.Outline.Steps.Count && !w.Outline.Steps[i].IsRecap
        && Elapsed - w.StepStartedAt > 2 * StepShares(w.Outline)[i];

    /// A written step whose question was answered and whose exit check is still to ask: an overrun asks it before the next
    /// step opens (`Directive.StepOverrunExit`). Told only to open the next step, judged lessons skipped the exit check.
    internal bool OverrunExitDue =>
        Walk is { Current: { } i } w && i >= 0 && i < w.Outline.Steps.Count && w.Outline.Steps[i].Story?.Exit is not null
        && w.AnsweredIn == i && w.ExitAskedIn != i;

    /// The step's deciding question and its one follow-up: the questions a step opens with that the backstop doesn't count.
    internal const int QuestionsExemptAStep = 2;

    /// A stepped lesson's step opened (its line was heard): its lost signs start again and the switch goes off, its deciding
    /// question and follow-up are exempt from the backstop, and the second mentor runs, to write the deciding question for it or
    /// the next; the code step hands the editor over, as Your turn does, with no solution shown.
    internal void StepOpened(int index)
    {
        if (Walk is not { Asks: true, YourTurn: false } w || index < 0 || index >= w.Outline.Steps.Count) return;
        LostScopeMoved();
        StepReopened();
        if (w.Outline.Steps[index].IsCode)
        {
            BeginYourTurn(reason: "the code step opened");
            return;
        }
        RequestThinker(ThinkerUpdate.Reason.StepOpened, delay: Settings.ThinkerSchedule.TurnDebounce);
    }

    /// The step (opened, or picked again in the list) starts afresh for the lost switch: no wait for an earlier question, and
    /// its deciding question and follow-up exempt from the backstop.
    internal void StepReopened()
    {
        if (!LostApplies) return;
        Lost.Wait = null;
        Lost.ExemptQuestions = QuestionsExemptAStep;
    }

    /// Words of their own account that make a turn ending on a question an answer.
    internal const int AnswerWords = 3;

    /// Their words after the step's deciding question was heard: the question is answered, whatever they said, unless the
    /// words are only a question to the teacher, a request for time to think, or a listening "okay". The teacher judges the
    /// answer; the lesson line now says to handle it and explain the rest. An answer that ends on a check ("…, is that right?")
    /// is an answer: read by its last sentence, 64 of 67 such turns in a judged lesson held every answer back, and no exit
    /// check was ever asked for (13 Dec).
    internal void StepAnswerHeard(string text)
    {
        if (Walk is not { Asks: true, YourTurn: false, Current: { } i } w) return;
        w.QuestionWaitsIn = null;
        var exitWaits = w.ExitAskedIn == i && w.ExitAnsweredIn != i;
        if (!exitWaits && (w.AskedIn != i || w.AnsweredIn == i)) return;
        var onlyAsks = Settings.DirectQuestions.AsksTheInterviewer(text, Phase) && PhaseGuards.StatementWords(text) < AnswerWords;
        if (onlyAsks || Settings.TurnPolicy.AsksForThinkingTime(text)
            || Settings.BargeIn.IsBackchannel(text))
        {
            return;
        }
        if (exitWaits)
        {
            w.ExitAnsweredIn = i;
            LogGuard($"they answered step {i + 1}'s exit check");
            return;
        }
        w.AnsweredIn = i;
        w.AnswerReplyDue = true;
        LogGuard($"they answered step {i + 1}'s question");
    }

    /// A stepped lesson whose replies are read, in its explanation: the time the last line still takes to read beyond what its
    /// end already counts (`ReadingTime`), waited before the beat, as there is no Go on.
    internal double StepReadingWait
    {
        get
        {
            if (!StepCarriesOn || CarriesOnByItself) return 0;
            var s = Settings.Silence;
            var full = Math.Min(s.ReadingCap, LastInterviewerLine.SpokenWords.Count / s.ReadingWordsPerSecond);
            return Math.Max(0, full - ReadingTime(LastInterviewerLine));
        }
    }

    /// Where step `i`'s deciding question stands, for the teacher's lesson line.
    internal static string QuestionState(bool asked, bool answered) =>
        answered ? QuestionAnswered : asked ? QuestionAsked : QuestionNotAsked;

    internal const string QuestionNotAsked = " Its deciding question: not asked yet. Frame the problem this step solves, on the board, then end "
        + "that reply on the one question the step exists to answer (your notes' first ready line, when it is this step's), and "
        + "wait. A step whose goal is only a fact has none: explain it, and open the next step once it is clear.";
    internal const string QuestionAsked = " Its deciding question: asked. Their next words are their answer: take it as \"Each step\" says.";
    internal const string QuestionDropped = " Its deciding question: none. They asked twice to be taught, not asked, so ask it no more: "
        + "frame the step, tell its answer plainly with its note, and explain the rest; the lesson carries on by itself.";
    internal const string QuestionAnswered = " Its deciding question: asked and answered. Explain the rest of the step, one idea a reply with "
        + "its note, and ask nothing more beyond one follow-up to a partly right answer. The lesson now carries on by itself: when "
        + "you are asked to carry on, give the next stretch of the explanation with its note and no question; once the step's goal "
        + "is clear, open the next step with its tag, framed and ending on its deciding question.";

    static string Sentence(string goal) => goal + (goal.Length > 0 && ".!?".Contains(goal[^1]) ? "" : ".");

    /// The live state's lesson line in a stepped lesson: the step heard last with its goal, figures, map part, material and pace,
    /// where its deciding question stands, and the step that comes next with its tag. At the recap, how to close, as in a
    /// walkthrough. No check-in lines and no code listing: the code step is theirs.
    internal string StepsLessonLine(WalkState w)
    {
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
                            map: step.Figures.Contains($"{DossierRenderer.MapFigure}:all")));
            }
            else if (step.Story is { } story)
            {
                line += $"\"{story.Title}\".";
                if (step.Figures.Count > 0) line += " Its figures: " + string.Join(", ", step.Figures) + ".";
                if (MapPartShown(i) is { } part) line += MapPartLine.Replace("{part}", part, StringComparison.Ordinal);
                line += PaceLine(i, w);
                line += LostApplies && Lost.TeachRequests >= 2 && w.AnsweredIn != i
                    ? QuestionDropped : StoryState(story, step.Ask, w, i);
            }
            else
            {
                line += $"\"{step.Ask}\".";
                if (step.Goal.Length > 0) line += " Its goal: " + Sentence(step.Goal);
                if (step.Figures.Count > 0) line += " Its figures: " + string.Join(", ", step.Figures) + ".";
                if (MapPartShown(i) is { } part) line += MapPartLine.Replace("{part}", part, StringComparison.Ordinal);
                if (step.Material is { } material) line += " It teaches " + material + ".";
                line += PaceLine(i, w);
                line += LostApplies && Lost.TeachRequests >= 2 && w.AnsweredIn != i
                    ? QuestionDropped : QuestionState(asked: w.AskedIn == i, answered: w.AnsweredIn == i);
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
            var what = step.IsRecap ? "the recap" : step.IsCode ? CodeStepNext : $"\"{step.Ask}\"";
            line += $" Next: step {next + 1}, {what}, opened with {LessonOutline.Tag(next + 1)}"
                + (w.Current is null ? " at the start of this reply, the opening." : " once this step's goal is met.");
        }
        // A written lesson names the steps after that, so a lesson that ends early says what is left, not what was taught
        // (13 Dec: "the heap and the sketch sizing are still open", both taught, with two steps never opened).
        if (w.Current is { } at && steps[at].Story is not null)
        {
            var later = Enumerable.Range(0, steps.Count).Where(k => k > at + 1 && !steps[k].IsRecap)
                .Select(k => steps[k].Story?.Title).OfType<string>().Select(t => $"\"{t}\"").ToList();
            if (later.Count > 0) line += " After that: " + string.Join(", ", later) + ".";
        }
        if (w.OutOfRange is { } bad)
        {
            line += $" Your tag {LessonOutline.Tag(bad)} named no step of this lesson, so it was ignored.";
        }
        if (w.OutOfOrder is { } skipped)
        {
            line += $" Your tag {LessonOutline.Tag(skipped)} was out of order, so it was ignored: steps open one after another. "
                + "When they ask for a later part, say in a sentence that it comes later, and go on with this step.";
        }
        return line;
    }

    /// Where a written step stands, for the teacher's lesson line: its frame and question before it is asked; once asked, how
    /// to take the answer; once answered, its beats and then its exit check; once that is asked, how to take its answer; and
    /// once that is answered, the next step.
    internal static string StoryState(StoryStep s, string ask, WalkState w, int i)
    {
        if (w.ExitAskedIn == i) return w.ExitAnsweredIn == i ? StoryExitAnswered : StoryExitAsked;
        if (w.AnsweredIn == i) return StoryAnswered + (s.Exit is { } exit ? StoryExitNext.Replace("{exit}", exit, StringComparison.Ordinal) : StoryNoExit);
        if (w.AskedIn == i) return StoryAsked;
        return StoryNotAsked.Replace("{frame}", s.Frame, StringComparison.Ordinal).Replace("{ask}", ask, StringComparison.Ordinal);
    }

    internal const string StoryNotAsked = " Its question: not asked yet. Open the step with its frame, \"{frame}\", with the map's stage up, and end "
        + "that reply on its question, in your own words: \"{ask}\". Then wait.";
    internal const string StoryAsked = " Its question: asked. Their next words are their answer. Right, as the step's right answer says: \"Yes\", its "
        + "point as a note, and leave out the beats it has already said. One of the step's known wrong answers: show its figure "
        + "where it breaks, say why in a sentence, and ask the question once more. Stuck, \"I don't know\" or wrong a second time: "
        + "give the step's hint, once; if that doesn't land, tell the answer plainly.";
    internal const string StoryAnswered = " Its question: asked and answered. Now say the step's beats in order, from the first not yet said, one "
        + "a stretch in your own words, each with its board move and its note, and ask nothing. The lesson carries on by itself.";
    internal const string StoryExitNext = " Once every beat is said, end one stretch on its exit check, \"{exit}\", and wait for their answer.";
    internal const string StoryNoExit = " Once every beat is said, open the next step with its tag.";
    internal const string StoryExitAsked = " Its exit check: asked. Their next words are their answer: confirm a right one in a sentence, or give "
        + "the right answer plainly, then open the next step with its tag.";
    internal const string StoryExitAnswered = " Its exit check: asked and answered. Confirm or correct it in a sentence, then open the next "
        + "step with its tag.";

    internal const string CodeStepNext = "the code, which they write themselves (the editor is theirs as it opens; show no solution)";

    /// The lesson line once the code step opened: their turn, and the steps after it, which come as the turn's later stages.
    internal string StepsYourTurnLine(WalkState w)
    {
        var build = Config.Dossier.IsBuildRound;
        var line = "Lesson: the code step, their turn. They " + (build
            ? "build it themselves: the starter is in the editor with every stage's methods, and Run is on."
            : "write it themselves: the starter code is in the editor and Run is on.")
            + " Teach as your turn says, from the stage you are in.";
        var after = w.Outline.CodeStep is { } code
            ? w.Outline.Steps.Skip(code + 1).Where(s => !s.IsRecap).Select(s => s.Title).ToList()
            : [];
        if (after.Count > 0)
        {
            line += " Once their code works, the lesson's last steps come as the later stages: " + string.Join(", ", after) + ".";
        }
        return line;
    }

    /// The second mentor's lesson line: the step, its goal, where its deciding question stands, and the next step with its goal,
    /// so it can write the question for the step that is on, or the next one once it has been asked. Null outside a stepped
    /// lesson, and from the code step on.
    internal string? StepsThinkerLine()
    {
        if (Walk is not { Asks: true, YourTurn: false } w) return null;
        var steps = w.Outline.Steps;
        string Describe(int i)
        {
            var step = steps[i];
            if (step.IsRecap) return $"step {i + 1}, the recap (no deciding question)";
            if (step.IsCode) return $"step {i + 1}, the code, which they write themselves (no deciding question)";
            return $"step {i + 1}, \"{step.Ask}\". Its goal: " + Sentence(step.Goal);
        }
        string line;
        if (w.Current is { } i)
        {
            line = $"Lesson: {steps.Count} steps, on " + Describe(i);
            if (!steps[i].IsRecap && LostApplies && Lost.TeachRequests >= 2)
            {
                line += " No deciding questions: they asked twice to be taught. Write the step's first line as its point, told plainly.";
            }
            else if (!steps[i].IsRecap)
            {
                line += " Its deciding question: "
                    + (w.AnsweredIn == i ? "asked and answered." : w.AskedIn == i ? "asked, waiting for their answer." : "not asked yet.");
            }
        }
        else
        {
            line = $"Lesson: {steps.Count} steps, none started yet.";
        }
        var next = (w.Current ?? -1) + 1;
        if (next >= 0 && next < steps.Count) line += " Next: " + Describe(next);
        return line;
    }
}
