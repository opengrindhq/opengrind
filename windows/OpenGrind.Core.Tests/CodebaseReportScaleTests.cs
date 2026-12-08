using System.Text.Json;
using System.Text.Json.Nodes;
using OpenGrind.Core;

namespace OpenGrind.Core.Tests;

/// A Codebase report's scale and verdict: a report written before they were kept reads as it did (out of 4, no verdict), and one that keeps
/// them reads them back.
public class CodebaseReportScaleTests
{
    /// A small made-up report: one scored dimension, no work log.
    internal static CodebaseReport MakeReport(Report.HireSignal? overall = null, int? scoreScale = null)
    {
        var attempt = new CodebaseAttempt(
            question: "q", format: CodebaseFormat.CodeReading, language: CodeLanguage.Java,
            project: new BuildProject(CodeLanguage.Java, [], "Main.java"),
            phasesOpened: [], phasesPassed: [], answers: [], chat: [], log: [], lastRun: null, submission: null, seconds: 120);
        return new CodebaseReport(
            kind: CodebaseReportKind.Interview, format: CodebaseFormat.CodeReading, outcome: [],
            measures: new CodebaseMeasures(attempt, [], [], [], [], []), strip: new CodebaseStrip([], 120), headline: "Sample headline.",
            dimensions: [new CodebaseReport.DimensionType(CodebaseDimension.ProblemSolving, score: 3, summary: "Sample summary.", moments: [])],
            explain: [], nextTime: [], droppedMoments: 0, overall: overall, scoreScale: scoreScale);
    }

    private static JsonObject Fields(CodebaseReport report) =>
        JsonNode.Parse(JsonSerializer.Serialize(report, CoreJson.Default.CodebaseReport))!.AsObject();

    private static CodebaseReport RoundTrip(CodebaseReport report) =>
        JsonSerializer.Deserialize(JsonSerializer.Serialize(report, CoreJson.Default.CodebaseReport), CoreJson.Default.CodebaseReport)!;

    [Fact]
    public void AnOldReportIsOutOfFourWithNoVerdict()
    {
        var old = MakeReport();
        var fields = Fields(old);
        Assert.False(fields.ContainsKey("overall") || fields.ContainsKey("scoreScale"), "nothing new is written for a report that has neither");
        var read = RoundTrip(old);
        Assert.Null(read.Overall);
        Assert.Null(read.ScoreScale);
        Assert.Equal(4, read.MaxScore);
    }

    [Fact]
    public void AReportOnFiveKeepsItsScaleAndVerdict()
    {
        var report = MakeReport(Report.HireSignal.LeanHire, 5);
        var fields = Fields(report);
        Assert.Equal("leanHire", fields["overall"]!.GetValue<string>());
        Assert.Equal(5, fields["scoreScale"]!.GetValue<int>());
        var read = RoundTrip(report);
        Assert.Equal(Report.HireSignal.LeanHire, read.Overall);
        Assert.Equal(5, read.MaxScore);
    }
}
