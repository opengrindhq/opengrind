namespace OpenGrind.Core;

/// Learn's stages, as the room's track and the mentor's panel show them: the engine's phases named for the path a learner walks. Intro and
/// clarifying are one stage (understanding the problem); every later phase has a stage of its own.
public enum LearnStage { Problem, Idea, Code, Test, Further, Recap }

public static class LearnStageExtensions
{
    extension(LearnStage)
    {
        public static LearnStage Of(Phase phase) => phase switch
        {
            Phase.NotStarted or Phase.Intro or Phase.Clarify => LearnStage.Problem,
            Phase.Approach => LearnStage.Idea,
            Phase.Coding => LearnStage.Code,
            Phase.Testing => LearnStage.Test,
            Phase.FollowUps => LearnStage.Further,
            _ => LearnStage.Recap,
        };
    }

    extension(LearnStage stage)
    {
        public int Index => (int)stage;

        public string Title => stage switch
        {
            LearnStage.Problem => "Problem",
            LearnStage.Idea => "Idea",
            LearnStage.Code => "Code",
            LearnStage.Test => "Test",
            LearnStage.Further => "Further",
            _ => "Recap",
        };

        /// The mentor panel's line for the stage.
        public string Detail => stage switch
        {
            LearnStage.Problem => "What's asked, an example by hand",
            LearnStage.Idea => "From the slow way to the insight",
            LearnStage.Code => "Write it; ask any time",
            LearnStage.Test => "Run it, understand what fails",
            LearnStage.Further => "A variant, or where else it fits",
            _ => "The pattern, in your words",
        };
    }
}

/// A system design session's stages, as the room's track and the mentor's panel name them.
public enum DesignStage { Requirements, Numbers, Design, DeepDive, Tradeoffs, WrapUp }

public static class DesignStageExtensions
{
    extension(DesignStage)
    {
        public static DesignStage Of(Phase phase) => phase switch
        {
            Phase.NotStarted or Phase.Intro or Phase.Clarify => DesignStage.Requirements,
            Phase.Approach => DesignStage.Numbers,
            Phase.Coding => DesignStage.Design,
            Phase.Testing => DesignStage.DeepDive,
            Phase.FollowUps => DesignStage.Tradeoffs,
            _ => DesignStage.WrapUp,
        };
    }

    extension(DesignStage stage)
    {
        /// The stage's name in a round of this kind.
        public string Title(DesignRound round)
        {
            if (round != DesignRound.Ml) return stage.PlainTitle;
            return stage switch
            {
                DesignStage.Requirements => "Framing",
                DesignStage.Numbers => "Data",
                DesignStage.Design => "Model",
                DesignStage.DeepDive => "Deep dive",
                DesignStage.Tradeoffs => "Evaluation",
                _ => "Wrap-up",
            };
        }

        /// The mentor panel's line for the stage, in a round of this kind.
        public string Detail(DesignRound round)
        {
            if (round != DesignRound.Ml) return stage.PlainDetail;
            return stage switch
            {
                DesignStage.Requirements => "What success means, and how to measure it",
                DesignStage.Numbers => "Where the labels come from, and the features",
                DesignStage.Design => "A baseline, then the model and the system",
                DesignStage.DeepDive => "Compare the options, and break it",
                DesignStage.Tradeoffs => "How you'd know it works, and what drifts",
                _ => "The main ideas, in your words",
            };
        }

        // `title` and `detail` are private in Swift; C# can't name a property and a method alike.
        internal string PlainTitle => stage switch
        {
            DesignStage.Requirements => "Requirements",
            DesignStage.Numbers => "Numbers",
            DesignStage.Design => "Design",
            DesignStage.DeepDive => "Deep dive",
            DesignStage.Tradeoffs => "Trade-offs",
            _ => "Wrap-up",
        };

        internal string PlainDetail => stage switch
        {
            DesignStage.Requirements => "What it must do, and how much",
            DesignStage.Numbers => "Rough sizes, and what they decide",
            DesignStage.Design => "The simplest picture, then what it needs",
            DesignStage.DeepDive => "Compare the options, and break it",
            DesignStage.Tradeoffs => "What it gave up, what breaks first",
            _ => "The main ideas, in your words",
        };
    }
}

public static class LessonStageOfQuestion
{
    extension(ProblemDossier problem)
    {
        /// The stage a Learn room's track shows at a phase: a system design round's by its kind, a Build round's step, else Learn's.
        /// The heading a Socratic lesson's notes go under (`BoardRequest.NoteHeading`).
        public string LearnStage(Phase phase) =>
            problem.IsDesign ? DesignStage.Of(phase).Title(problem.DesignRound) : problem.Format == SessionFormat.Build ? phase.Name(SessionFormat.Build) : global::OpenGrind.Core.LearnStage.Of(phase).Title;
    }
}
