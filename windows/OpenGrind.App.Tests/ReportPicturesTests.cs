using OpenGrind.Core;

namespace OpenGrind.App.Tests;

// The suites of mac/Tests/OpenGrindAppTests/ReportTests.swift that test the report's pictures (the radar, the trends' rows, the lanes, the chips) and the
// timeline's rules from DesignPresentationTests.swift and LearnPicturesAppTests.swift. The rest of those files come with the screens they test.

/// The skills radar.
public class RadarGeometryTests
{
    private static readonly RadarGeometry Geometry = new(new RadarGeometry.Point(100, 100), 50, 5);

    [Fact]
    public void TheFirstSkillIsStraightUpAndAFullScoreReachesTheOuterRing()
    {
        var top = Geometry.PointAt(0, 5);
        Assert.True(Math.Abs(top.X - 100) < 0.001 && Math.Abs(top.Y - 50) < 0.001);
        var zero = Geometry.PointAt(3, 0);
        Assert.Equal(Geometry.Center, zero);
    }

    [Fact]
    public void ALabelStartsOutFromTheChartAndNeverLeftOfItsFrame()
    {
        var wide = new RadarGeometry(new RadarGeometry.Point(240, 214), 150, 5);
        Assert.Equal(0, wide.LabelX(4, 18, 88)); // Communication would start 8 pt into the page's margin
        Assert.True(Math.Abs(wide.LabelX(1, 18, 88) - wide.LabelPoint(1, 18).X) < 0.001); // a label on the right starts at its anchor
        Assert.True(Math.Abs(wide.LabelX(0, 18, 88) - (240 - 44)) < 0.001); // the top label is centred
    }

    [Fact]
    public void TheSmallChartsFrameHoldsTheChartAndEveryLabelWithNothingToSpare()
    {
        List<(double Width, double Height)> labels = [(90, 15), (40, 15), (50, 15), (110, 15), (96, 15)];
        var fit = RadarGeometry.Fitted(80, labels, 10);
        double minX = double.PositiveInfinity, minY = double.PositiveInfinity;
        for (var index = 0; index < labels.Count; index++)
        {
            var label = fit.Geometry.LabelBox(index, 10, labels[index]);
            Assert.True(label.X >= -0.001 && label.Y >= -0.001 && label.X + label.Width <= fit.Width + 0.001 && label.Y + label.Height <= fit.Height + 0.001);
            minX = Math.Min(minX, label.X);
            minY = Math.Min(minY, label.Y);
        }
        Assert.True(Math.Abs(minX) < 0.001 && Math.Abs(minY) < 0.001); // the widest label on the left starts at the frame's edge
        Assert.Equal(fit.Geometry.LabelBox(3, 10, labels[3]).X, fit.Geometry.LabelX(3, 10, 110)); // no label is clamped
    }

    [Fact]
    public void AxesGoClockwise()
    {
        Assert.True(Geometry.PointAt(1, 5).X > 100);
        Assert.True(Geometry.PointAt(4, 5).X < 100);
    }

    [Fact]
    public void ThePointerPicksTheNearestAxisNearTheChartOnly()
    {
        Assert.Equal(0, Geometry.Axis(new RadarGeometry.Point(100, 60), 20));
        Assert.Equal(2, Geometry.Axis(Geometry.PointAt(2, 4), 20));
        Assert.Null(Geometry.Axis(new RadarGeometry.Point(100, 100), 20)); // the middle is on no axis
        Assert.Null(Geometry.Axis(new RadarGeometry.Point(400, 400), 20));
    }
}

/// Skills over time.
public class SkillTrendRowsTests
{
    private static List<int> Counts(int cards) => SkillTrends.Rows(Enumerable.Range(1, cards).ToList()).Select(r => r.Count).ToList();

    [Fact]
    public void EveryRowOfCardsReachesTheColumnsEdgeThreeAtMostNeverOneAlone()
    {
        Assert.Equal([3, 2], Counts(5)); // a coding report's five skills leave no hole
        Assert.Equal([3, 3], Counts(6));
        Assert.Equal([2, 2], Counts(4));
        Assert.Equal([3, 2, 2], Counts(7));
        Assert.Equal([2], Counts(2));
        Assert.Empty(SkillTrends.Rows(new List<int>()));
        Assert.Equal([1, 2, 3, 4, 5], SkillTrends.Rows(Enumerable.Range(1, 5).ToList()).SelectMany(r => r)); // in the rubric's order
    }
}

/// The session's lanes.
public class SessionLanesTests
{
    private static string Words(int n) => string.Join(" ", Enumerable.Repeat("word", n));

    [Fact]
    public void LinesCloseTogetherJoinIntoOneSpanAndAnOpenLineIsEstimatedFromItsWords()
    {
        var lines = new List<TranscriptEntry>
        {
            new(Speaker.Candidate, "one", 0, end: 5),
            new(Speaker.Candidate, "two", 7, end: 10),
            new(Speaker.Candidate, "three", 40, end: 45),
            new(Speaker.Interviewer, "not theirs", 11, end: 20),
            new(Speaker.Candidate, "a b c d e", 100),
        };
        var spans = SessionLanes.Spans(lines, Speaker.Candidate);
        Assert.Equal(3, spans.Count);
        Assert.True(spans[0].Start == 0 && spans[0].End == 10);
        Assert.Equal(102, spans[2].End);
    }

    [Fact]
    public void ATypedTurnCountsItsWordsMakeTheShareAndItHasASpanThatEndsWhenItWasSent()
    {
        // A Text-mode interview: typed messages are saved with no length (end == start).
        var lines = new List<TranscriptEntry>
        {
            new(Speaker.Interviewer, "Tell me how you would start.", 5, end: 8),
            new(Speaker.Candidate, Words(30), 60, end: 60),
            new(Speaker.Interviewer, "Go on.", 62, end: 63),
            new(Speaker.Candidate, Words(20), 120, end: 120),
            new(Speaker.Event, "Ran the tests and many other words", 130, end: 130),
        };
        var share = SessionLanes.Share(lines);
        Assert.True(share is { } s && Math.Abs(s - 50.0 / 58.0) < 1e-9); // 50 of the 58 words were the candidate's
        var spans = SessionLanes.Spans(lines, Speaker.Candidate);
        Assert.Equal(2, spans.Count);
        Assert.Equal(new SessionLanes.Span(48, 60), spans[0]); // 30 words at 2.5 a second, ending when sent
        Assert.Equal(new SessionLanes.Span(112, 120), spans[1]);
        Assert.Null(SessionLanes.Share([new TranscriptEntry(Speaker.Event, "Ran", 0)])); // nobody said anything
        var early = SessionLanes.Spans([new TranscriptEntry(Speaker.Candidate, Words(30), 5, end: 5)], Speaker.Candidate);
        Assert.Equal([new SessionLanes.Span(0, 12)], early); // sent 5 s in, 30 words still draw 12 s, from the start
    }

    [Fact]
    public void MomentsAreListedInTheOrderTheyHappenedEachWithItsTime()
    {
        var moments = SessionLanes.MomentsOf(
        [
            new Report.TimelineEntry(20, Phase.Coding, "Found the bug"),
            new Report.TimelineEntry(4, Phase.Clarify, "Asked about duplicates"),
        ]);
        Assert.Equal(["Asked about duplicates", "Found the bug"], moments.Select(m => m.Text));
        Assert.Equal([240.0, 1200.0], moments.Select(m => m.At));
    }
}

/// The time chart's labels.
public class TimeChartLabelTests
{
    private static SessionLanes.Run Run(double at, int passed, int total) => new(at, passed, total, clean: passed == total);

    [Fact]
    public void TestRunsTooCloseToDrawApartShareOneChipShowingTheLatestChipsNeverOverlap()
    {
        // The demo's three runs in the first minute of a 45-minute bar 880 pt wide.
        var runs = new List<SessionLanes.Run> { Run(40, 0, 17), Run(52, 17, 17), Run(63, 0, 3) };
        var chips = TestLabels.Place(runs, 45 * 60, 880);
        Assert.Single(chips);
        Assert.Equal(runs[2], chips[0].Shown);
        Assert.Equal(3, chips[0].Help.Split('\n').Length); // the hover lists every run

        var apart = TestLabels.Place([Run(60, 1, 3), Run(600, 3, 3), Run(2690, 3, 3)], 45 * 60, 880);
        Assert.Equal(3, apart.Count); // runs far apart keep their own chips
        Assert.True(apart[^1].X + TestLabels.Width(apart[^1].Shown) <= 880); // the last stays inside the lane

        var tiny = Run(30, 17, 17);
        Assert.Empty(TestLabels.Place([tiny], 2700, TestLabels.Width(tiny) - 1)); // no room for the count: no chip past the edge

        // Many runs at random times on narrow and wide lanes: no two chips touch, none leaves the lane.
        var random = new Random(7);
        foreach (var lane in new[] { 120.0, 300, 880 })
        {
            var many = Enumerable.Range(0, 40).Select(_ => Run(random.NextDouble() * 2700, random.Next(0, 13), 12)).ToList();
            var placed = TestLabels.Place(many, 2700, lane);
            Assert.Equal(40, placed.Sum(c => c.Runs.Count)); // every run is in some chip
            for (var i = 0; i + 1 < placed.Count; i++)
            {
                Assert.True(placed[i].X + TestLabels.Width(placed[i].Shown) + TestLabels.Gap <= placed[i + 1].X + 1e-9);
            }
            foreach (var chip in placed) Assert.True(chip.X >= 0 && chip.X + TestLabels.Width(chip.Shown) <= lane + 1e-9);
        }
    }

    [Fact]
    public void ANarrowPlannedPhaseStillHasANameToShow()
    {
        Assert.Equal("Wrap", PhaseTimelineLayout.Abbreviation("Wrap-up"));
        Assert.Equal("Follow", PhaseTimelineLayout.Abbreviation("Follow-ups"));
        Assert.Equal("Clar.", PhaseTimelineLayout.Abbreviation("Clarify"));
        Assert.Equal("Deep", PhaseTimelineLayout.Abbreviation("Deep dive"));
        Assert.Equal("Intro", PhaseTimelineLayout.Abbreviation("Intro"));
        var layout = new PhaseTimelineLayout([new PhaseTiming(Phase.WrapUp, 120, 0, 60)], 45, 60);
        Assert.Equal(["Wrap"], layout.Planned.Select(s => s.Short));
    }

    [Fact]
    public void AChipsFootIsItsPassShare()
    {
        Assert.Equal(14.0 / 22, TestLabels.Share(new SessionLanes.Run(0, 14, 22, clean: false, label: null)));
        Assert.Null(TestLabels.Share(new SessionLanes.Run(0, 0, 0, clean: false, label: "didn't compile")));
    }
}

/// The time against the plan, as the session's timeline draws it.
public class PhaseTimelineLayoutTests
{
    private static PhaseTiming Timing(Phase phase, double planned, double? start, double? actual) =>
        new(phase, planned * 60, start is { } s ? s * 60 : null, actual is { } a ? a * 60 : null);

    /// The design's example: Clarify and Approach over by 1 and 2 minutes, 7 to spare.
    [Fact]
    public void TheTimelineSplitsOffOverrunsAndTheTimeToSpare()
    {
        var rows = new List<PhaseTiming>
        {
            Timing(Phase.Intro, 2, 0, 2), Timing(Phase.Clarify, 3, 2, 4), Timing(Phase.Approach, 7, 6, 9), Timing(Phase.Coding, 15, 15, 12),
            Timing(Phase.Testing, 8, 27, 5), Timing(Phase.FollowUps, 7, 32, 5), Timing(Phase.WrapUp, 3, 37, 1),
        };
        var layout = new PhaseTimelineLayout(rows, 45, 38 * 60);
        Assert.Equal(45, layout.ScaleMinutes);
        Assert.Equal(["Intro 2", "Clarify 3", "Approach 7", "Coding 15", "Testing 8", "Follow-ups 7", "Wrap-up 3"], layout.Planned.Select(s => s.Label));
        Assert.Equal(["2", "4", "+1", "9", "+2", "12", "5", "5", "1", "7 min to spare"], layout.Actual.Select(s => s.Label));
        Assert.Equal([1.0, 2.0], layout.Actual.Where(s => s.Kind == PhaseTimelineLayout.Segment.KindType.Overrun).Select(s => s.Minutes));
        Assert.True(Math.Abs(layout.Actual.Sum(s => s.Minutes) - 45) < 1e-9); // the actual row fills the scale
        Assert.Equal("38 of 45 min used · Clarify and Approach ran 3 min over between them", layout.Summary);
        Assert.Equal("Approach · 9 of 7 min · 6:00–15:00", layout.Actual[3].Help);
    }

    [Fact]
    public void ARunOverTimeWidensTheScaleAndSkippedPhasesTakeNoSpace()
    {
        var rows = new List<PhaseTiming> { Timing(Phase.Intro, 2, 0, 3), Timing(Phase.Clarify, 3, null, null), Timing(Phase.Coding, 40, 3, 45) };
        var layout = new PhaseTimelineLayout(rows, 45, 48 * 60);
        Assert.Equal(48, layout.ScaleMinutes);
        Assert.DoesNotContain(layout.Actual, s => s.Phase == Phase.Clarify);
        Assert.DoesNotContain(layout.Actual, s => s.Kind == PhaseTimelineLayout.Segment.KindType.Spare);
        Assert.EndsWith("Intro and Coding ran 6 min over between them", layout.Summary);
        var calm = new PhaseTimelineLayout([Timing(Phase.Intro, 2, 0, 2)], 30, 120);
        Assert.Equal("2 of 30 min used · every phase within its plan", calm.Summary);
    }
}

/// The geometry of the session's timeline.
public class TimelineGeometryTests
{
    [Fact]
    public void PinsThatWouldOverlapAreSetApartAndStayInside()
    {
        var g = new TimelineGeometry(600, 600, hasBands: true, hasPins: true, [SessionTimeline.Style.Spans, SessionTimeline.Style.Chips]);
        var pins = new[] { 10.0, 12, 14, 598, 599 }.Select((at, i) => new SessionTimeline.Pin($"{i}", i + 1, at, "")).ToList();
        var xs = g.PinXs(pins);
        for (var i = 0; i + 1 < xs.Count; i++) Assert.True(xs[i + 1] - xs[i] >= TimelineGeometry.PinSize);
        Assert.True(xs[^1] <= 600 - TimelineGeometry.PinSize / 2 + 0.001 && xs[0] >= TimelineGeometry.LabelWidth);
        Assert.Equal(10, TimelineGeometry.Step(45));
        Assert.Equal(2, TimelineGeometry.Step(10));
        Assert.Equal(10, TimelineGeometry.Step(60));
        Assert.Equal(new TimelineGeometry.RowType.Axis(), g.Row(0));
        Assert.Equal(5, g.Rows.Count);
    }

    [Fact]
    public void AMomentsLabelIsItsFirstClauseAndOnlyWhereThereIsRoom()
    {
        Assert.Equal("Fixed the scale", TimelineGeometry.MomentLabel("Fixed the scale. Then moved on"));
        Assert.Equal("Cache miss path left open", TimelineGeometry.MomentLabel("Cache miss path left open, never came back to it"));
        Assert.Equal("Walked through every single case…", TimelineGeometry.MomentLabel("Walked through every single case one at a time"));
        Assert.Equal("Solved", TimelineGeometry.MomentLabel("  Solved.  "));
        // A colon after one or two words doesn't end the label.
        Assert.Equal("Sample: opened the zone code…", TimelineGeometry.MomentLabel("Sample: opened the zone code first"));
        Assert.Equal("Named the three hot paths", TimelineGeometry.MomentLabel("Named the three hot paths: reads, writes"));
        Assert.Equal("Asked about duplicates…", TimelineGeometry.MomentLabel("Asked about duplicates and the empty case")); // no dangling "and the"

        // Where your talk overlaps theirs, the pointer reads yours: it is drawn on top.
        var lane = SessionTimeline.Talk([(100, 200)], [(50, 300)], "Sam", "Sam");
        var strip = new TimelineGeometry(600, 600, hasBands: false, hasPins: false, [SessionTimeline.Style.Spans]);
        Assert.Equal(SessionTimeline.Tone.You, strip.Mark(lane.Marks, strip.X(150))!.Tone);

        var g = new TimelineGeometry(600, 600, hasBands: false, hasPins: true, []);
        var widths = g.LabelWidths([120, 132, 400]);
        Assert.Equal(0, widths[0]); // a pin right before the next has no label
        Assert.True(widths[1] > 200 && widths[1] < 400 - 132); // up to the next pin
        Assert.True(Math.Abs(widths[2] - (600 - 400 - TimelineGeometry.PinSize / 2 - TimelineGeometry.LabelGap)) < 0.001); // the last runs to the end
    }

    [Fact]
    public void UnderTwoMinutesTheScaleCountsSeconds()
    {
        Assert.Null(TimelineGeometry.SecondsStep(150));
        Assert.Equal(5, TimelineGeometry.SecondsStep(27));
        Assert.Equal(15, TimelineGeometry.SecondsStep(100));
    }

    [Fact]
    public void TheMarkNearestAPointInALaneIsFoundWithinReach()
    {
        var g = new TimelineGeometry(496, 400, hasBands: false, hasPins: false, [SessionTimeline.Style.Ticks]);
        var near = new SessionTimeline.Mark(100, SessionTimeline.Tone.Neutral, "near");
        var far = new SessionTimeline.Mark(300, SessionTimeline.Tone.Neutral, "far");
        Assert.Equal("near", g.Mark([near, far], g.X(100) + 3)!.Help);
        Assert.Null(g.Mark([near, far], g.X(200)));
        Assert.Equal("far", g.Mark([near, far], g.X(300) - 6)!.Help);
    }
}
