namespace OpenGrind.Core;

/// Something the engine wants from the talker on a turn, rendered into the turn-scoped
/// state message. The engine decides *when*; the talker decides the words.
internal abstract record Directive
{
    private Directive() { }

    public sealed record Intro(string InterviewerName, int Minutes) : Directive;
    /// Learn's opening: no length to announce, and a learner to put at ease.
    public sealed record LearnIntro(string TeacherName) : Directive;
    /// Help's opening: no greeting speech and no problem to present, their work as it stands.
    public sealed record HelpJoin : Directive;
    public sealed record AnswerAfterStall : Directive;
    public sealed record Nudge(string Suggestion) : Directive;
    public sealed record ThinkingTime : Directive;
    public sealed record MidThought : Directive;
    public sealed record CutIn(CutInReason Reason, string? Line, bool OpenerSaid) : Directive;
    /// `left` is the time left when the limit fired, already worded ("10 minutes").
    public sealed record TimeWarning(string Left) : Directive;
    public sealed record MovedToFollowUps(string Left) : Directive;
    public sealed record MovedToWrapUp : Directive;
    public sealed record TimeUp : Directive;
    public sealed record OverBudget(Phase Value) : Directive;
    public sealed record Hint(int Level, string? Wording) : Directive;
    /// The talker asked for a move the phase guards refused; this turn is asked again.
    public sealed record MoveRefused(ControlTag Value, Phase Stay, string Reason) : Directive;
    /// The talker's previous reply repeated a recent line and wasn't said.
    public sealed record RepeatedLine : Directive;
    /// The talker answered `[WAIT]` to a turn that asks the interviewer something
    /// (`DirectQuestionSettings`); this turn is asked again.
    public sealed record AnswerDirectQuestion : Directive;
    /// The talker's reply was a move tag and nothing after it; this turn is asked again.
    /// `moved`: the tag moved the interview (otherwise it was already in `phase`).
    public sealed record WordlessMove(ControlTag Value, Phase Phase, bool Moved) : Directive;
    /// A pause stopped the interviewer's last line partway through.
    public sealed record FinishCutLine : Directive;
    /// A sound stopped the interviewer's last line, and it wasn't them speaking
    /// (`InterviewEngine.goOnAfterFalseCut`).
    public sealed record FinishFalselyCutLine : Directive;
    /// They spoke before the opening was heard: answer them, then open (`InterviewEngine.introOwed`).
    public sealed record AnswerBeforeOpening : Directive;
    /// They took the floor before the opening was finished (`InterviewEngine.openingCut`).
    public sealed record FinishCutOpening : Directive;
    /// Learn: draw or mark this turn, because they asked to see it (`asked`) or the teacher's
    /// last explanations left the board alone (`InterviewEngine.repliesWithoutDrawing`).
    public sealed record Draw(bool Asked) : Directive;
    /// A Build round: their run passed every test so far, and the next stage has opened.
    public sealed record StageOpened(string Label, string Goal, string? Twist) : Directive;
    /// Learn: their code run was just told and the teacher hasn't answered it (`InterviewEngine+AfterRun.swift`). `yours`: it
    /// failed, and the board holds the run of their own code on a test it failed, not yet put up. `run` names the
    /// code run it answers (`RunReaction.id`), so a reply heard for one run never answers a later one.
    public sealed record RanTests(bool Passed, bool Yours, int Run) : Directive;
    /// A Codebase Interview: they pasted a big block of the assistant's code; ask for a walkthrough before it runs.
    public sealed record WalkThroughPaste(int Lines, string File) : Directive;
    /// A Codebase Interview: every phase this format runs has passed.
    public sealed record CodebaseAllPassed : Directive;
    /// A walkthrough's opening: greet, say it will walk them through it, present the problem, ask nothing.
    public sealed record WalkIntro(string TeacherName) : Directive;
    /// A stepped Socratic lesson's opening: greet, say how the steps go, present the problem, ask whether they're ready. The
    /// first step comes on their answer, since the lesson doesn't carry on by itself.
    public sealed record StepsIntro(string TeacherName) : Directive;
    /// A walkthrough: the next stretch of the lesson, from where it stopped (`InterviewEngine.CheckCarryOn`).
    public sealed record ContinueLesson : Directive;
    /// `ContinueLesson` while the step's question is answered and its exit check is still to ask (`OverrunExitDue`): told
    /// to open the next step once the step was done, judged lessons skipped the exit check in most steps (13 Dec).
    public sealed record ContinueLessonToExit : Directive;
    /// A walkthrough: the learner picked this step (from 1) in the lesson's list.
    public sealed record PickedStep(int Number) : Directive;
    /// A walkthrough: the last reply was only a step tag.
    public sealed record WordlessStep : Directive;
    /// A walkthrough: the board moved, by the cues of the teacher's own last reply, while the next stretch waited for the beat,
    /// and that stretch is asked again (`InterviewEngine.CheckCarryOn`). Not a mistake to correct.
    public sealed record BoardMovedByYourCues : Directive;
    /// A walkthrough's recap asked whether to go over anything again, and silence followed: the goodbye and `[END]`.
    public sealed record CloseLesson : Directive;
    /// A walkthrough's recap was heard but not its question whether to go over anything: that question alone, no recap again.
    public sealed record AskGoOver : Directive;
    /// A walkthrough: the reply opened with a move or `[END]` the lesson refused; this turn is asked again.
    public sealed record LessonMoveRefused(ControlTag Value, string Reason) : Directive;
    /// A walkthrough: they pressed Your turn and write it themselves now (`InterviewEngine.YourTurn`).
    public sealed record YourTurnBegan : Directive;
    /// A Socratic lesson or help: the lost switch is on (`InterviewEngine+Lost.cs`). Explain, and ask nothing.
    public sealed record ExplainWhileLost : Directive;
    /// A Socratic lesson or help: the first silence nudge after the teacher's question gives its answer instead of asking again.
    public sealed record AnswerYourQuestion : Directive;
    /// A Socratic lesson or help: the last replies in a row ended on a question, so this one explains.
    public sealed record ExplainNext : Directive;
    /// A stepped lesson: the step has run past twice its share of the time (`InterviewEngine.StepOverrun`). Close it and open
    /// the next.
    public sealed record StepOverrun : Directive;
    /// A lesson from a written story: the step has run past twice its time with its exit check still to ask. Ask it, then
    /// open the next.
    public sealed record StepOverrunExit : Directive;

    /// One-shot directives stay pending until a reply carrying them is heard.
    public bool IsOneShot => this is TimeWarning or MovedToFollowUps or MovedToWrapUp or TimeUp or StageOpened or WalkThroughPaste or CodebaseAllPassed;

    public bool IsRunReaction => this is RanTests;
    public bool IsTimeWarning => this is TimeWarning;
    public bool IsMovedToFollowUps => this is MovedToFollowUps;

    /// "10 minutes", "a minute", "under a minute": the time left as a directive says it.
    public static string MinutesLeft(double seconds)
    {
        var minutes = (int)Math.Round(seconds / 60, MidpointRounding.AwayFromZero);
        return minutes switch
        {
            < 1 => "under a minute",
            1 => "a minute",
            _ => $"{minutes} minutes",
        };
    }

    /// The directive as this format says it: a system design session has no code to steer towards.
    /// The opening also says it takes no tag: a model sometimes opens with one by habit, then
    /// corrects itself in words, and the correction would be spoken.
    public string TextFor(SessionFormat format, DesignRound round = DesignRound.Hld)
    {
        switch (this)
        {
            case Intro or LearnIntro or WalkIntro: return FormatText(format, round) + " " + NoTagOnOpening;
            // A stepped lesson's opening is step 1's too: told both "start with [STEP 1]" and "no tag", two teachers of 13 Dec took
            // the second and opened with no step and no question.
            case StepsIntro: return FormatText(format, round) + " " + OnlyTheStepTagOnOpening;
            default: return FormatText(format, round);
        }
    }

    public const string NoTagOnOpening = "No tag on this turn: start with the greeting itself.";
    public const string OnlyTheStepTagOnOpening = "[STEP 1] is the only tag before the greeting, then board tags as usual: no other tag on this turn.";

    private string FormatText(SessionFormat format, DesignRound round)
    {
        if (this is LessonMoveRefused { Value: var refusedTag, Reason: var refusedReason }) return LessonMoveRefusedText(refusedTag, refusedReason, format);
        if (format == SessionFormat.Build) return BuildText;
        if (format == SessionFormat.Codebase) return CodebaseText;
        if (format != SessionFormat.SystemDesign) return Text;
        if (round == DesignRound.Ml && MlText is { } ml) return ml;
        switch (this)
        {
            case Intro { InterviewerName: var name, Minutes: var minutes }:
                return $"Open the interview. Greet the candidate, say you're {name}, and say in one sentence how this goes "
                    + $"(about {minutes} minutes: requirements, rough numbers, the design on the board, then we go deep on parts of it). "
                    + "Then present the problem: it's on their screen now; give the gist in a sentence or two and invite questions. Don't read it out.";
            case LearnIntro { TeacherName: var name }:
                return $"Open the session. Greet them, say you're {name}, and say in one sentence how this goes (a relaxed "
                    + "session to learn how to design this together: no clock, ask for help any time). Then present it: "
                    + "it's on their screen now; give the gist in a sentence and ask them to read it and tell you, in their "
                    + "own words, what's being asked. Don't read it out.";
            case TimeWarning { Left: var left }:
                return $"About {left} are left and they haven't drawn the design yet. Mention the time in one short "
                    + "sentence and steer them toward the whole picture.";
            case MovedToFollowUps { Left: var left }:
                return $"About {left} are left, so the interview has moved to trade-offs. Close the current step in one "
                    + "sentence and ask what their design gave up, or what breaks first.";
            case OverBudget { Value: var phase }:
                switch (phase)
                {
                    case Phase.Approach:
                        return "The numbers are over their time budget. At this opening, ask them to start on the design ([TO_DESIGN]).";
                    case Phase.Coding:
                        return "The first picture is over its time budget. If they're close, let them finish; otherwise ask them to "
                            + "walk you through it, and start the deep dive ([TO_DEEP_DIVE]).";
                    case Phase.Testing:
                        return "The deep dive is over its time budget. Move on to trade-offs ([TO_TRADEOFFS]).";
                    case Phase.FollowUps:
                        return "Trade-offs are over their time budget. Move to wrap-up ([TO_WRAPUP]).";
                    default:
                        return Text;
                }
            case MoveRefused { Value: var tag, Stay: var stay, Reason: var reason }:
                return $"You started your reply with {tag.LiteralFor(format)}, but the app keeps the interview in the "
                    + $"{stay.Name(format, round).ToLowerInvariant()} phase: {reason}. Don't announce a move or use that tag now; "
                    + CarryOnDesigning(stay, round) + ".";
            case WordlessMove { Value: var tag, Phase: var phase, Moved: var moved }:
            {
                var name = phase.Name(format, round).ToLowerInvariant();
                return moved
                    ? $"Your reply was only {tag.LiteralFor(format)}, so the interview is now in the {name} phase but you said "
                        + "nothing. Say your line for it now, without the tag: " + OpeningDesign(phase, round) + "."
                    : $"Your reply was only {tag.LiteralFor(format)}, but the interview is already in the {name} phase, so it "
                        + "changed nothing and nothing was said. Answer their last turn now without the tag, or [WAIT] "
                        + "if it needs no answer.";
            }
            case Draw { Asked: var asked }:
                return asked
                    ? "They asked to see it on the board. Draw it in this reply, each tag just before the sentence that talks about it."
                    : "Your last replies explained without the board. In this one, draw or mark something as you talk: the "
                        + "system as it stands, the request you're walking as a sequence, a ring on the part you're asking about, a number as a note. Only a one-word reply or [WAIT] goes without.";
            case CutIn { Reason: var reason, Line: var line, OpenerSaid: var openerSaid }:
            {
                if (reason != CutInReason.WrongApproach) return Text;
                var s = openerSaid
                    ? "You have just interrupted them by saying \"Sorry, let me stop you there.\" Don't repeat that. Now ask one short question"
                    : "Redirect them now with one short question";
                if (line is not null && line.Trimmed.Length > 0) s += $", for example: \"{line.Trimmed}\"";
                return s + ". Why: this design can't meet a requirement they were given. Ask; don't explain the answer.";
            }
            default:
                return Text;
        }
    }

    /// An ML round's wording, where it differs from an HLD round's: what the steps are for. Null where
    /// the HLD wording already fits.
    private string? MlText
    {
        get
        {
            switch (this)
            {
                case Intro { InterviewerName: var name, Minutes: var minutes }:
                    return $"Open the interview. Greet the candidate, say you're {name}, and say in one sentence how this goes "
                        + $"(about {minutes} minutes: what success means, the data, the model and system on the board, then we go deep, "
                        + "and finish on how you'd know it works). Then present the problem: it's on their screen now; give the gist in a "
                        + "sentence or two and invite questions. Don't read it out.";
                case TimeWarning { Left: var left }:
                    return $"About {left} are left and they haven't put the model and system on the board yet. Mention the time in one "
                        + "short sentence and steer them toward the whole picture.";
                case MovedToFollowUps { Left: var left }:
                    return $"About {left} are left, so the interview has moved to evaluation and monitoring. Close the current step in "
                        + "one sentence and ask how they would know it works, offline and with real people.";
                case OverBudget { Value: var phase }:
                    switch (phase)
                    {
                        case Phase.Clarify:
                            return "Framing is over its time budget. If they have a goal, a label and a metric, ask them to move on to the data.";
                        case Phase.Approach:
                            return "Data and features are over their time budget. At this opening, ask them to put the model and system "
                                + "on the board ([TO_DESIGN]).";
                        case Phase.Testing:
                            return "The deep dive is over its time budget. Move on to evaluation and monitoring ([TO_TRADEOFFS]).";
                        case Phase.FollowUps:
                            return "Evaluation and monitoring are over their time budget. Move to wrap-up ([TO_WRAPUP]).";
                        default:
                            return null;
                    }
                default:
                    return null;
            }
        }
    }

    /// A Build round's wording: the work is classes and the code behind them.
    private string BuildText
    {
        get
        {
            switch (this)
            {
                case Intro { InterviewerName: var name, Minutes: var minutes }:
                    return $"Open the interview. Greet the candidate, say you're {name}, and say in one sentence how this goes "
                        + $"(about {minutes} minutes: questions, the classes, building it, then some changes to the rules). Then present the "
                        + "problem: it's on their screen now; give the gist in a sentence and invite questions. Don't read it out.";
                case LearnIntro { TeacherName: var name }:
                    return $"Open the session. Greet them, say you're {name}, and say in one sentence how this goes (a relaxed "
                        + "session to design and build this together: no clock, ask for help any time). Then present it: it's on "
                        + "their screen now; give the gist in a sentence and ask them what classes they'd start from. Don't read it out.";
                case TimeWarning { Left: var left }:
                    return $"About {left} are left and they haven't started building. Mention the time in one short sentence and "
                        + "steer them toward code.";
                case MovedToFollowUps { Left: var left }:
                    return $"About {left} are left, so the interview has moved to twists. Close the current step in one sentence, "
                        + "then say the next twist itself, what changes in the world, in your own words, and ask which classes change.";
                case OverBudget { Value: Phase.Approach }:
                    return "Class design is over its time budget. At this opening, if they have a workable set of classes, tell "
                        + "them to go ahead and build it ([TO_CODING]); if not, help them commit to their best split so far.";
                case OverBudget { Value: Phase.Testing }:
                    return "Testing is over its time budget. Move on to a twist ([TO_FOLLOWUPS]).";
                case OverBudget { Value: Phase.FollowUps }:
                    return "Twists are over their time budget. Move to wrap-up ([TO_WRAPUP]).";
                case StageOpened { Label: var label, Goal: var goal, Twist: var twist }:
                {
                    var change = twist is null ? "" : $"This stage is a change to the rules: \"{twist}\". ";
                    return $"Their last run passed every test so far, so {label} is open and on their screen now. {change}"
                        + $"Tell them in one or two short spoken sentences what it adds ({goal}), without listing its requirements "
                        + "or naming the classes it should touch. If a twist question about it is due, ask it after.";
                }
                default:
                    return Text;
            }
        }
    }

    /// A Codebase Interview's words: a project to show around, then mostly watching.
    private string CodebaseText
    {
        get
        {
            switch (this)
            {
                case Intro { InterviewerName: var name, Minutes: var minutes }:
                    return $"Open the interview. Greet the candidate, say you're {name}, and say in one sentence how this goes (about {minutes} "
                        + "minutes on a project someone else wrote, in parts that open as their runs pass). Then show them around in two or three "
                        + "short sentences, from the orientation notes: the files, the tests view, Run and the task panel. Give the gist of the brief "
                        + "in a sentence; it's on their screen, so don't read it out. Don't name anything that is wrong, and don't say you're an AI unless they ask.";
                case TimeWarning { Left: var left }:
                    return $"About {left} are left and they haven't started on the code. Mention the time in one short sentence, as an invitation to begin when they are ready "
                        + "and not as an order. Say nothing of what to open, run or build, and don't say what you are about to do next.";
                case MovedToFollowUps { Left: var left }:
                    return $"About {left} are left, so the work is over. Close the current step in one sentence, then ask the first closing "
                        + "question from the wrap-up notes: what they would change next.";
                case OverBudget { Value: Phase.Coding }:
                    return "The work is over its planned time. Let them go on; say nothing about it unless they ask.";
                case OverBudget { Value: Phase.Testing }:
                    return "Move on to the close ([TO_FOLLOWUPS]) and ask what they would change next.";
                case OverBudget { Value: Phase.FollowUps }:
                    return "The close is over its time. Move to wrap-up ([TO_WRAPUP]).";
                case StageOpened { Label: var label }:
                    return $"Their run passed everything so far, so the next part, {label}, is open on their screen now. Say in one short "
                        + "sentence that it's up and ask them to read it. Don't explain it or say how to do it.";
                case WalkThroughPaste { Lines: var lines, File: var file }:
                    return $"They just pasted {lines} lines of the assistant's code into {file}. Ask them, in one short sentence, to walk you "
                        + "through what it does before they run it (or now, if they already ran it). Don't say whether it's right.";
                // Only help in a Codebase room answers a run: an Interview watches runs in silence.
                case RanTests { Passed: true }:
                    return "Their run passed every test it judged (the event line). Say so in a few words and let them go on; the hidden "
                        + "tests wait for their Finish. If they're already on to something, follow them instead.";
                case RanTests { Passed: false }:
                    return "Their run just failed (the event line says what: an example, with what came back against what it expects, or an "
                        + "error). React in one or two short sentences: point them at it as a question, its input and what came back. Don't "
                        + "name the bug or the fix.";
                case CodebaseAllPassed:
                    return "Every part passes now. Ask one probe you haven't asked yet, on cost or an edge case; once it is answered, or if they say "
                        + "they're done, move to the close ([TO_FOLLOWUPS]) and ask what they would change next.";
                default:
                    return Text;
            }
        }
    }

    private static string OpeningDesign(Phase phase, DesignRound round)
    {
        if (round == DesignRound.Ml)
        {
            switch (phase)
            {
                case Phase.Coding: return "ask them to put the model and the system on the board and talk you through them";
                case Phase.FollowUps: return "ask how they would know it works, offline and with real people";
                default: break;
            }
        }
        return phase switch
        {
            Phase.Coding => "ask them to draw the whole system and talk you through it",
            Phase.Testing => "pick the part of their design you want to push on, and ask about it",
            Phase.FollowUps => "ask what their design gave up",
            Phase.WrapUp => "say you're about out of time and ask if they have any questions for you",
            _ => "carry on with this step",
        };
    }

    private static string CarryOnDesigning(Phase phase, DesignRound round)
    {
        if (round == DesignRound.Ml)
        {
            switch (phase)
            {
                case Phase.Clarify: return "ask what they want to pin down about the goal, the label or how success is measured";
                case Phase.Approach: return "ask where the labels come from, or which features must be fresh";
                case Phase.Testing: return "keep pushing: how the label could mislead, a feature that leaks the future, what the logs can't show";
                case Phase.FollowUps: return "ask another: what drifts first, how they'd notice, or what they'd build next";
                default: break;
            }
        }
        return phase switch
        {
            Phase.Clarify or Phase.Approach => "ask what they want to pin down, or what the numbers come to",
            Phase.Coding => "let them keep drawing, and answer only what they asked",
            Phase.Testing => "keep pushing on the design: what happens when a part fails, or why not the other way",
            Phase.FollowUps => "ask another: what breaks first, a changed constraint, or what they would build next",
            _ => "carry on with the current step",
        };
    }

    public string Text
    {
        get
        {
            switch (this)
            {
                case Intro { InterviewerName: var name, Minutes: var minutes }:
                    return $"Open the interview. Greet the candidate, say you're {name}, and say in one sentence how this goes "
                        + $"(about {minutes} minutes: questions, approach, code, then testing). Then present the problem: it's on "
                        + "their screen now; give the gist in a sentence or two and invite questions. Don't read it out.";
                case LearnIntro { TeacherName: var name }:
                    return $"Open the session. Greet them, say you're {name}, and say in one sentence how this goes (a relaxed "
                        + "session to learn this problem together: no clock, ask for help any time). Then present the problem: "
                        + "it's on their screen now; give the gist in a sentence and ask them to read it and tell you, in their "
                        + "own words, what's being asked. Don't read it out.";
                case HelpJoin:
                    return "Open by joining their attempt, with no greeting beyond a word: one sentence about their work as it stands "
                        + "(the live state, and what happened before you joined), then ask what they're stuck on.";
                case AnswerAfterStall:
                    return "You asked for a moment to look at what they said; your background notes are now fresh. "
                        + "Answer their last point now, briefly. Don't use [NEED_THINKER].";
                case Nudge { Suggestion: var suggestion }:
                    return "They've been quiet for a while (see the event). Nudge gently in one short sentence, "
                        + $"for example: \"{suggestion}\". If a hint is due, the nudge can be the hint's question.";
                case ThinkingTime:
                    return "They asked for time to think. Reply with a very short okay (\"Sure, take your time.\") or [WAIT].";
                case MidThought:
                    return "They stopped mid-sentence and have been quiet for a while, working it out. Don't ask a new question "
                        + "or restate yours. Say [WAIT], or help them go on in two or three words (\"Go on.\", \"Okay, and then?\").";
                case CutIn { Reason: var reason, Line: var line, OpenerSaid: var openerSaid }:
                {
                    var s = openerSaid
                        ? "You have just interrupted them by saying \"Sorry, let me stop you there.\" Don't repeat that. "
                            + "Now ask one short question"
                        : "Redirect them now with one short question";
                    if (line is not null && line.Trimmed.Length > 0) s += $", for example: \"{line.Trimmed}\"";
                    s += ". Why: " + CutInWhy(reason) + " Ask; don't explain the answer.";
                    return s;
                }
                case TimeWarning { Left: var left }:
                    return $"About {left} are left and they haven't started coding. Mention the time in one short "
                        + "sentence and steer them toward coding.";
                case MovedToFollowUps { Left: var left }:
                    return $"About {left} are left, so the interview has moved to follow-ups. Close the current step in one "
                        + "sentence (it's fine to leave a fix unfinished) and ask one follow-up question.";
                case MovedToWrapUp:
                    return "We're nearly out of time, so the interview has moved to wrap-up. Say you're about out of time "
                        + "and ask if they have any questions for you.";
                case TimeUp:
                    return "Time is up. Thank them in one or two short sentences and close. Start your reply with [END].";
                case OverBudget { Value: var phase }:
                    switch (phase)
                    {
                        case Phase.Clarify:
                            return "Clarifying is over its time budget. Invite them to talk about how they'd approach it.";
                        case Phase.Approach:
                            return "The approach discussion is over its time budget. At this opening, if they have a workable plan, "
                                + "tell them to go ahead and code it ([TO_CODING]); if not, help them commit to their best idea so far.";
                        case Phase.Coding:
                            return "Coding is over its time budget. If they're close, let them finish; otherwise ask them to "
                                + "wrap up and walk you through an example ([TO_TESTING]).";
                        case Phase.Testing:
                            return "Testing is over its time budget. Move on to a follow-up question ([TO_FOLLOWUPS]).";
                        case Phase.FollowUps:
                            return "Follow-ups are over their time budget. Move to wrap-up ([TO_WRAPUP]).";
                        default:
                            return "This phase is over its time budget. Move on at this opening.";
                    }
                case Hint { Level: var level, Wording: var wording }:
                {
                    var s = $"A hint is due: give hint level {level} now";
                    if (wording is not null && wording.Trimmed.Length > 0) s += $" ({wording.Trimmed})";
                    return s + ". Prefer a question that points at it, and go no further than this level.";
                }
                case MoveRefused { Value: var tag, Stay: var stay, Reason: var reason }:
                    return $"You started your reply with {tag.Literal}, but the app keeps the interview in the "
                        + $"{stay.DisplayName.ToLowerInvariant()} phase: {reason}. Don't announce a move or use that tag now; "
                        + CarryOn(stay) + ".";
                case RepeatedLine:
                    return "Your previous reply repeated something you had already said, so it wasn't spoken. Don't repeat "
                        + "yourself: reply to what they said in new words, or [WAIT].";
                case AnswerDirectQuestion:
                    return "They asked you directly and are waiting for your answer. Answer it now, briefly: one or two "
                        + "short sentences. Don't [WAIT].";
                case FinishCutLine:
                    return "They paused the interview while you were talking, so they missed the end of your last line. "
                        + "Say what they missed in one short sentence. Don't mention the pause.";
                case AnswerBeforeOpening:
                    return "They spoke before you opened. Answer what they said in a few words first (\"Yes, I can hear you.\"), "
                        + "then open as above. Greet them once. If all they made was a sound like \"Hmm\", just open.";
                case FinishCutOpening:
                    return "They spoke before you finished your opening (it ends in \"—\"). Answer them first, then finish the opening "
                        + "in a sentence or two. Don't repeat what they heard.";
                case FinishFalselyCutLine:
                    return "A sound on their side stopped your last line partway through, but they didn't say anything. "
                        + "Carry on from the sentence that was cut: say it again in full, then the rest of what you meant. "
                        + "Don't repeat what they heard before it, and don't mention the interruption.";
                case Draw { Asked: var asked }:
                    return asked
                        ? "They asked to see it on the board. Draw it in this reply, each tag just before the sentence that talks about it."
                        : "Your last replies explained without the board. In this one, draw or mark something as you talk: the "
                            + "example's input, the next cell, a ring on what you're asking about. Only a one-word reply or [WAIT] goes without.";
                case StageOpened { Label: var label, Goal: var goal }:
                    return $"Their last run passed every test so far, so {label} is open ({goal}). Tell them in a sentence or two.";
                case WalkThroughPaste { Lines: var lines, File: var file }:
                    return $"They just pasted {lines} lines into {file}. Ask them to walk you through it before they run it.";
                case CodebaseAllPassed:
                    return "Every part passes now. Ask one question about cost or an edge case.";
                case RanTests { Passed: true }:
                    return "Their run just passed every test (the event line). Say so in one short sentence, then take the lesson to its "
                        + "next step in one question: what it costs, a case worth checking, or what to carry to the next problem. The "
                        + "code works, so don't go back to planning it. If they're already on to something, follow them instead.";
                case RanTests { Passed: false, Yours: false }:
                    return "Their run just failed (the event line says what: a test, with what came back against what it expects, or an "
                        + "error). React in one or two short sentences: point them at it as a question, for a test its input and what "
                        + "came back. Don't name the bug or the fix.";
                case RanTests { Passed: false, Yours: true }:
                    return "Their run just failed, and the board holds the run of their own code on a test it failed (the line \"Their code's run\""
                        + "). Unless they've already said what's wrong in their code, put it up in this reply with run yours, ask what "
                        + "they expect the first step to do, and take it one step a reply after that. Say only what the Run line gives; "
                        + "don't name the bug or the fix.";
                case WalkIntro { TeacherName: var name }:
                    return $"Open the session. Greet them, say you're {name}, and say in one sentence how this goes: you'll walk them "
                        + "through it step by step at the board, and they can stop you any time with a question. Then present it: it's on "
                        + "their screen now; give the gist in a sentence or two. Don't read it out, and don't ask them anything. The "
                        + "lesson's first step comes in your next reply.";
                case StepsIntro { TeacherName: var name }:
                    return $"Open the session. Greet them, say you're {name}, and say in one sentence how this goes: you'll take it step by "
                        + "step at the board, asking them one question a step and explaining the rest, and they can stop you any time with "
                        + "a question. Then present it: it's on their screen now; give the gist in a sentence or two. Don't read it out. This "
                        + "reply opens step 1 too, so start it with [STEP 1], and after the gist frame step 1 and end on its deciding question. "
                        + "Don't ask whether they're ready.";
                case ContinueLesson or ContinueLessonToExit:
                    return "Carry on the lesson from where it stopped, in one small stretch: one idea in two or three short sentences, about "
                + "forty words, with its point written as a note. If the step "
                        + (this is ContinueLessonToExit
                            ? "you're on is done, end this stretch on its exit check, in your own words, and wait: the next step opens after "
                                + "their answer. If your last turn answered "
                            : "you're on is done, open the next one with its step tag, as the lesson line says. If your last turn answered ")
                        + "their question, start with a few words naming where the lesson was, worded afresh each time, then finish "
                        + "the thought that was cut. Don't repeat what they heard, and don't end on a question you mean to answer yourself.";
                case PickedStep { Number: var number }:
                    return $"They picked step {number} in the lesson's list. Go there now: open your reply with {LessonOutline.Tag(number)}, "
                        + "say in a few words that you're going there, and teach it.";
                case WordlessStep:
                    return "Your last reply was only a step tag, so nothing was said and the lesson didn't move. Say that step now, with "
                        + "its tag at the start.";
                case BoardMovedByYourCues:
                    return "While this stretch waited, the board moved by the cues of your own last reply: a run's step, a figure or a "
                        + "note landing. That is not a mistake. Go on from what the board shows now, and take back nothing you said.";
                case AskGoOver:
                    return "They have heard the recap, so don't say it again. Ask once, in a sentence, whether there's anything they'd "
                        + "like to go over again, and stop there.";
                case CloseLesson:
                    return "You asked whether there's anything to go over again, and they said nothing. Close now: a short goodbye in a "
                        + "sentence, with [END] at the start of the reply. Don't recap again.";
                case LessonMoveRefused { Value: var tag, Reason: var reason }:
                    return LessonMoveRefusedText(tag, reason, SessionFormat.Coding);
                case YourTurnBegan:
                    return "They chose to write it themselves, and the starter code is back in the editor. In a sentence or two, hand it "
                        + "over: it's theirs now, you'll stay out of the way while they type, and they can ask you anything. Don't ask "
                        + "them anything, and no tag on this turn.";
                case ExplainWhileLost:
                    return "They are lost: they've said they don't follow, or gone quiet after your questions. Explain this point now, "
                        + "plainly, in short sentences, with its point written as a note. Ask nothing, not even a check, until they "
                        + "answer something or ask you something.";
                case AnswerYourQuestion:
                    return "They've been quiet for a while after your question (see the event). Don't ask it again or nudge: answer it "
                        + "yourself now, plainly, in a sentence or two with its point written as a note, then say what it means here. "
                        + "Ask nothing.";
                case ExplainNext:
                    return "Your last replies each ended on a question. In this one, explain the next point yourself, with its point "
                        + "written as a note, and end without a question.";
                case StepOverrun:
                    return "This step has run past twice its time (the lesson line's pace). Close it in this reply. Before the next step's "
                        + "tag say one sentence at most: an answer to what they just asked, if anything, with the step's point, and that "
                        + "you can come back to it at the end. Then the tag, at the start of a sentence, and open that step, framed and ending on its "
                        + "question.";
                case StepOverrunExit:
                    return "This step has run past twice its time (the lesson line's pace). In this reply, answer what they just asked, "
                        + "if anything, in a sentence; don't follow a side question further, and say you can come back to it at the end. "
                        + "Then end the reply on the step's exit check, in your own words, and wait: the next step opens after their answer.";
                case WordlessMove { Value: var tag, Phase: var phase, Moved: var moved }:
                {
                    var name = phase.DisplayName.ToLowerInvariant();
                    return moved
                        ? $"Your reply was only {tag.Literal}, so the interview is now in the {name} phase but you said "
                            + "nothing. Say your line for it now, without the tag: " + Opening(phase) + "."
                        : $"Your reply was only {tag.Literal}, but the interview is already in the {name} phase, so it "
                            + "changed nothing and nothing was said. Answer their last turn now without the tag, or [WAIT] "
                            + "if it needs no answer.";
                }
                default:
                    throw new InvalidOperationException($"No text for {this}");
            }
        }
    }

    /// A refused move in a walkthrough, with the tag as this format writes it.
    private static string LessonMoveRefusedText(ControlTag tag, string reason, SessionFormat format) =>
        $"You started your reply with {tag.LiteralFor(format)}, but {reason}. Don't use that tag now; carry on the lesson.";

    /// What a phase's first line does, for a move made without one.
    private static string Opening(Phase phase) => phase switch
    {
        Phase.Coding => "tell them to go ahead and code it",
        Phase.Testing => "ask them to walk you through an example or run the tests",
        Phase.FollowUps => "ask a follow-up question",
        Phase.WrapUp => "say you're about out of time and ask if they have any questions for you",
        _ => "carry on with this step",
    };

    /// What to do instead of a refused move, by the phase the interview stays in.
    private static string CarryOn(Phase phase) => phase switch
    {
        Phase.Clarify or Phase.Approach => "ask how they'd approach it, or probe the idea they have",
        Phase.Coding => "let them keep coding, and answer only what they asked",
        Phase.Testing => "keep testing: an example to trace, or the failing case as a question",
        Phase.FollowUps => "ask another follow-up: a variant, a different constraint, scale or trade-offs",
        _ => "carry on with the current step",
    };

    private static string CutInWhy(CutInReason reason) => reason switch
    {
        CutInReason.Misunderstanding => "they seem to be solving a different problem from the one asked.",
        CutInReason.WrongApproach => "their approach can't work and the time for the approach is spent.",
        CutInReason.Rambling => "they've been talking for a long time without converging; help them focus.",
        CutInReason.TimeLimit => "time is short and they need to move on.",
        CutInReason.None => "it's needed now.",
        _ => throw new ArgumentOutOfRangeException(nameof(reason)),
    };
}
