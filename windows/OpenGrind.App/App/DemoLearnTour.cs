// Ported in part: the walkthrough's stop and its scripted teacher. The Mac's `DemoLearnTour.Run` plays the whole Learn tour of its autoplay,
// which Windows has no twin for (`DemoAutoplay`'s note).
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

#if !OG_PURE
public static class DemoLearnTour
{
    /// A walkthrough in the type-and-read mode, a few steps in: Go on after the opening and after each stretch, and one question
    /// typed on the way. The room then shows the step list on the third step, waiting for Go on.
    public static async Task WalkThrough(InterviewModel room)
    {
        int Lines() => room.Snapshot.Transcript.Count(t => t.Speaker == Speaker.Interviewer && t.End != null);
        async Task Next(Action act)
        {
            _ = await DemoAutoplay.WaitFor("Go on", () => room.CanGoOn || !room.IsLive, timeout: 30);
            var before = Lines();
            act();
            _ = await DemoAutoplay.WaitFor("the teacher's next stretch", () => Lines() > before || !room.IsLive, timeout: 60);
        }
        await Next(room.GoOn);
        await Next(room.GoOn);
        await Next(() =>
        {
            room.Draft = "Why not a plain database for this?";
            room.SubmitReply();
        });
        await Next(room.SubmitReply);
        _ = await DemoAutoplay.WaitFor("Go on", () => room.CanGoOn || !room.IsLive, timeout: 30);
        DemoAutoplay.Step($"walkthrough: step {(room.Lesson?.Current is { } at ? at + 1 : 0)} of {room.Lesson?.Titles.Count ?? 0}");
    }

    /// A DSA or SQL walkthrough in the type-and-read mode, led with Go on to its code step: the room then shows the solution in the
    /// editor, read only, with Your turn in the dock.
    public static async Task WalkToCode(InterviewModel room)
    {
        for (var i = 0; i < 12 && room.SolutionShown is null && room.IsLive; i++)
        {
            _ = await DemoAutoplay.WaitFor("Go on", () => room.CanGoOn || room.SolutionShown is not null || !room.IsLive, timeout: 30);
            if (room.SolutionShown is not null) break;
            room.GoOn();
            await DemoAutoplay.Pause(0.3);
        }
        _ = await DemoAutoplay.WaitFor("the solution on screen", () => room.SolutionShown is not null || !room.IsLive, timeout: 30);
        _ = await DemoAutoplay.WaitFor("the code step's stretch", () => room.CanGoOn || !room.IsLive, timeout: 60);
        DemoAutoplay.Step($"walkthrough: the code step, step {(room.Lesson?.Current is { } at ? at + 1 : 0)} of {room.Lesson?.Titles.Count ?? 0}");
    }
}
#endif

/// The demo's walkthrough teacher on a system design question: it opens as a tutor, then takes the lesson's first steps a
/// stretch at a time, each opened with its step tag and drawn from the question's own figures. It is scripted, so it answers
/// a question with a stock line and carries on. Nothing names a question, so it runs on any.
public static partial class DemoInterview
{
    public static List<string> DesignWalkthroughScript(DemoCues cues) =>
    [
        "Hi, I'm Sam. This is a demo with scripted replies, so I won't really follow what you say. I'll walk you through "
            + "this design one step at a time, and you can stop me whenever you like. The question is on your screen.",
        LessonOutline.Tag(1) + " " + cues.Tag(cues.Note("reads and writes")) + "First, what it has to do. There are two jobs: "
            + "make something new, and look it up again later. The second happens far more often, so it shapes everything.",
        LessonOutline.Tag(2) + " " + cues.Tag(cues.Show(0)) + "Here's the simplest thing that works: one service in front of "
            + "one store. " + cues.Tag(cues.Line("point")) + "Every request goes through here, so this is where load lands first.",
        "Good question. Scripted answer: a plain database would work at first, and we'll see where it stops being enough. "
            + "Let's carry on.",
        LessonOutline.Tag(3) + " " + cues.Tag(cues.Show(1), cues.Line("highlight")) + "Now follow one read through it. "
            + "It asks the store every time, even for the same thing, and that is the part to fix.",
        LessonOutline.Tag(4) + " " + cues.Tag(cues.Show(2)) + "A few items take most of the reads. A cache in front keeps "
            + "them close, so most reads never reach the store.",
        LessonOutline.Tag(5) + " " + cues.Tag(cues.Show(3), cues.Line("add"), cues.Line("arrow")) + "Two servers can make "
            + "the same new key at the same moment. Handing out ranges of keys from one place stops that.",
        "[END] That's as far as the demo goes. Your summary is on its way.",
    ];
}

/// The demo's walkthrough teacher on a DSA or SQL question: each step of the outline in one stretch, opened with its tag; at the code step it
/// points at the solution on screen and offers Your turn. Its words come from the outline, so it runs on any.
public static partial class DemoInterview
{
    public static List<string> CodingWalkthroughScript(LessonOutline outline)
    {
        var steps = outline.Steps.Select((step, i) =>
        {
            var tag = LessonOutline.Tag(i + 1) + " ";
            if (step.IsCode)
                return tag + "Here's the solution, on your screen now and read only. Each part of it carries one idea from the "
                    + "steps before. When you'd like to write it yourself, press Your turn.";
            if (step.IsRecap)
                return tag + "To sum up: the slow way showed what to avoid, and one insight did the work. Anything you'd like to go "
                    + "over again?";
            return tag + step.Title + ". " + (step.Goal.Length == 0 ? step.Ask : step.Goal);
        });
        return
        [
            "Hi, I'm Sam. This is a demo with scripted replies, so I won't really follow what you say. I'll walk you "
                + "through this one a step at a time, and you can stop me whenever you like. The problem is on your screen.",
            .. steps,
            "It's yours now: the starter code is back and Run is on. I'll stay out of the way.",
            "[END] That's as far as the demo goes. Your summary is on its way.",
        ];
    }
}

public static class InterviewSetupWalkExtensions
{
    extension(InterviewSetup setup)
    {
        /// A lesson in the walkthrough style on a question that has its prompts: the demo's teacher for it is a walkthrough script.
        public bool Walks => setup.Kind == SessionKind.Learn && setup.Teaching == TeachingStyle.Walkthrough && PromptName.Walks(setup.EngineConfig);
    }
}
