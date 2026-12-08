using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// An ML system design round: the same engine as HLD, with its own phase names, rubric and words.
internal static partial class Fixtures
{
    public static ProblemDossier MlDossier
    {
        get
        {
            var d = DesignDossier;
            d.Id = "ml-sample";
            d.TimePlan = DesignRound.Ml.TimePlan;
            d.Design!.Track = "Machine Learning Systems";
            d.Design!.TrackID = "ml";
            return d;
        }
    }
}

public class DesignRoundTests
{
    private readonly InterviewConfig interview = new(Fixtures.MlDossier);
    private InterviewConfig Learn => interview with { Purpose = SessionPurpose.Learn };

    [Fact]
    public void Rounds()
    {
        Assert.Equal(DesignRound.Ml, DesignRound.Of("ml"));
        Assert.Equal(DesignRound.Hld, DesignRound.Of("hld"));
        Assert.Equal(DesignRound.Hld, DesignRound.Of("genai"));
        Assert.Equal(DesignRound.Hld, DesignRound.Of(null));
        Assert.Equal(DesignRound.Ml, Fixtures.MlDossier.DesignRound);
        Assert.Equal(DesignRound.Hld, Fixtures.DesignDossier.DesignRound);
    }

    [Fact]
    public void Names()
    {
        Assert.Equal("Problem framing", Phase.Clarify.Name(SessionFormat.SystemDesign, DesignRound.Ml));
        Assert.Equal("Data and features", Phase.Approach.Name(SessionFormat.SystemDesign, DesignRound.Ml));
        Assert.Equal("Evaluation and monitoring", Phase.FollowUps.Name(SessionFormat.SystemDesign, DesignRound.Ml));
        Assert.Equal("Wrap-up", Phase.WrapUp.Name(SessionFormat.SystemDesign, DesignRound.Ml));
        Assert.Equal("Estimation and API", Phase.Approach.Name(SessionFormat.SystemDesign));
        Assert.Equal("Coding", Phase.Coding.Name(SessionFormat.Coding, DesignRound.Ml));
    }

    [Fact]
    public void Dimensions()
    {
        var ml = RubricDimension.Dimensions(SessionFormat.SystemDesign, DesignRound.Ml);
        Assert.Equal([RubricDimension.Framing, RubricDimension.DataAndFeatures, RubricDimension.ModelChoice, RubricDimension.Evaluation,
                      RubricDimension.ServingAndMonitoring, RubricDimension.Communication], ml);
        Assert.Contains(RubricDimension.Estimation, RubricDimension.Dimensions(SessionFormat.SystemDesign));
        Assert.Equal(45, DesignRound.Ml.TimePlan.Total);
    }

    /// Every role's prompt takes the ML round's words, with nothing left to fill.
    [Fact]
    public void Prompts()
    {
        var talker = new TalkerPrompt(interview).SystemPrompt;
        Assert.Contains("Problem framing 6 min", talker, StringComparison.Ordinal);
        Assert.Contains("- Data and features:", talker, StringComparison.Ordinal);
        Assert.DoesNotContain("- Estimation and API:", talker, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", talker, StringComparison.Ordinal);
        var teacher = new TalkerPrompt(Learn).SystemPrompt;
        Assert.Contains("- Problem framing:", teacher, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", teacher, StringComparison.Ordinal);
        var thinker = new ThinkerSession(interview).SystemPrompt;
        Assert.Contains("approach is data and features", thinker, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", thinker, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", new ThinkerSession(Learn).SystemPrompt, StringComparison.Ordinal);
    }

    /// The report and the notebook ask for the ML dimensions.
    [Fact]
    public void Schemas()
    {
        var input = new ReportInput(
            interview, [new TranscriptEntry(Speaker.Candidate, "hello", 1, end: 2)], codeTimeline: [], testRuns: [],
            evidence: [], finalNotebook: null, phaseTimeline: [new PhaseMark(Phase.Approach, 400)], hintLevelGiven: 0, endReason: EndReason.Completed, elapsed: 900);
        var request = new ReportGenerator().Request(input);
        var system = request.System.FirstOrDefault()?.Text ?? "";
        Assert.Contains("framing, dataAndFeatures, modelChoice, evaluation, servingAndMonitoring, communication", system, StringComparison.Ordinal);
        Assert.Contains("Data and features 6:40", ReportGenerator.RenderSession(input), StringComparison.Ordinal);
        var schema = Report.Schema(SessionFormat.SystemDesign, DesignRound.Ml).CompactText;
        Assert.True(schema.Contains("servingAndMonitoring", StringComparison.Ordinal) && !schema.Contains("\"estimation\"", StringComparison.Ordinal));
        Assert.Contains("dataAndFeatures", Notebook.Schema(SessionFormat.SystemDesign, DesignRound.Ml).CompactText, StringComparison.Ordinal);
    }

    /// Directives speak of the ML round's steps.
    [Fact]
    public void Directives()
    {
        var moved = new Directive.MovedToFollowUps("8 minutes").TextFor(SessionFormat.SystemDesign, DesignRound.Ml);
        Assert.Contains("evaluation and monitoring", moved, StringComparison.Ordinal);
        var intro = new Directive.Intro("Sam", 45).TextFor(SessionFormat.SystemDesign, DesignRound.Ml);
        Assert.Contains("what success means", intro, StringComparison.Ordinal);
        Assert.Contains("trade-offs", new Directive.MovedToFollowUps("8 minutes").TextFor(SessionFormat.SystemDesign), StringComparison.Ordinal);
    }

    [Fact]
    public void OldFiles()
    {
        var notes = Fixtures.MlDossier.Design! with { TrackID = null };
        var data = JsonSerializer.Serialize(notes, CoreJson.Default.DesignNotes);
        var back = JsonSerializer.Deserialize(data, CoreJson.Default.DesignNotes)!;
        Assert.Null(back.TrackID);
        Assert.Equal(DesignRound.Hld, DesignRound.Of(back.TrackID));
    }
}
