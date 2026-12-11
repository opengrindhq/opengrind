using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the statement panel reads: the interview room, or a practice attempt (StatementPane view expands in Task 2).
public interface IStatementSource
{
    ProblemPresentation StatementProblem { get; }
    bool IsStatementRevealed { get; }
    string PresenterName { get; }
    QuestionFlagSubject? FlagSubject => null;
    string? Overview => null;
}

public sealed partial class InterviewModel : IStatementSource
{
    public ProblemPresentation StatementProblem
    {
        get
        {
            if (Setup.Problem.BuildRound is not { } round) return State.Problem;
            var problem = State.Problem with { };
            var stage = Snapshot.BuildStage ?? Setup.Problem.Build?.Stages.FirstOrDefault()?.Id;
            problem.Statement = BuildSpec.Markdown(Setup.Problem, round.Format, stage, Setup.Language);
            problem.Examples = BuildSpec.Examples(Setup.Problem, round.Format, stage);
            return problem;
        }
    }
    public bool IsStatementRevealed => Snapshot.ProblemRevealed;
    public string PresenterName => Setup.InterviewerName;
    public QuestionFlagSubject? FlagSubject =>
        FlagOffer?.InRoom(State.Problem.IsIdentityHidden, Snapshot.LatestRun?.FirstFailedTest, OpenedAt);
}

public sealed partial class PracticeModel : IStatementSource
{
    public ProblemPresentation StatementProblem => Presentation;
    public bool IsStatementRevealed => true;
    public string PresenterName => "";
    public QuestionFlagSubject? FlagSubject =>
        FlagOffer?.InRoom(Presentation.IsIdentityHidden, LastResult?.Result.FirstFailedTest, StartedAt);
}
