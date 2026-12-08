using OpenGrind.Core;

namespace OpenGrind.App.Tests;

/// The room's column rules: what a drag may set, what the window leaves the editor, and what Read borrows. (In the Mac's
/// StatementRendererTests.swift.)
public class RoomColumnLayoutTests
{
    private static RoomColumnLayout.Widths W(double s, double e, double i) => new(s, e, i);

    [Fact]
    public void DefaultsAtTheDesignWidth()
    {
        // 1512 wide: 1512 − 2 × 8 outer − 2 × 8 between = 1480 for the columns.
        Assert.Equal(W(420, 744, 316), RoomColumnLayout.Resolve(1480, RoomColumnLayout.StatementDefault, RoomColumnLayout.InterviewerDefault, false));
    }

    [Fact]
    public void TheSidePanelCanBeDraggedWiderBesideAWideStatement()
    {
        var limit = RoomColumnLayout.SideDragLimit(1480, true, RoomColumnLayout.InterviewerFullMin);
        Assert.Equal(RoomColumnLayout.InterviewerMax, limit);
        var widths = RoomColumnLayout.Resolve(1480, 760, limit, true);
        // The statement gives way.
        Assert.Equal(RoomColumnLayout.InterviewerMax, widths.Interviewer);
        Assert.True(widths.Editor == RoomColumnLayout.EditorMin && widths.Statement == 1480 - RoomColumnLayout.InterviewerMax - RoomColumnLayout.EditorMin);
        // A window too narrow for anything more keeps the panel where it can be.
        Assert.Equal(RoomColumnLayout.InterviewerFullMin, RoomColumnLayout.SideDragLimit(900, true, RoomColumnLayout.InterviewerFullMin));
    }

    [Fact]
    public void ReadWidensTheStatementAndGivesItBack()
    {
        var reading = RoomColumnLayout.Resolve(1480, 420, 316, true);
        // Half the room would be 740; the editor keeps its minimum.
        Assert.Equal(1480 - 316 - RoomColumnLayout.EditorMin, reading.Statement);
        Assert.Equal(RoomColumnLayout.EditorMin, reading.Editor);
        // In a wider window Read takes half.
        Assert.Equal(860, RoomColumnLayout.Resolve(1880, 420, 316, true).Statement);
        // Never narrows a statement already wider than the reading width.
        Assert.Equal(860, RoomColumnLayout.Resolve(1880, 760, 316, true).Statement);
        Assert.Equal(684, RoomColumnLayout.Resolve(1480, 600, 316, true).Statement);
        Assert.Equal(420, RoomColumnLayout.Resolve(1480, 420, 316, false).Statement);
    }

    [Fact]
    public void TheEditorKeepsItsMinimumInTheSmallestWindow()
    {
        // The window's minimum is 1100 wide.
        var widths = RoomColumnLayout.Resolve(1100 - 32, 760, 440, false);
        Assert.Equal(RoomColumnLayout.EditorMin, widths.Editor);
        Assert.Equal(1068, widths.Statement + widths.Interviewer + widths.Editor);
        Assert.Equal(RoomColumnLayout.EditorMin, RoomColumnLayout.Resolve(1068, 420, 316, true).Editor);
    }

    [Fact]
    public void HiddenColumnsTakeNothing() => Assert.Equal(W(0, 1000, 0), RoomColumnLayout.Resolve(1000, null, null, true));

    [Fact]
    public void TheInterviewerSettlesOnTheStripOrTheFullPanel()
    {
        Assert.Equal(RoomColumnLayout.StripWidth, RoomColumnLayout.SettleInterviewer(90));
        Assert.Equal(RoomColumnLayout.StripWidth, RoomColumnLayout.SettleInterviewer(150));
        Assert.Equal(RoomColumnLayout.InterviewerFullMin, RoomColumnLayout.SettleInterviewer(200));
        Assert.Equal(300, RoomColumnLayout.SettleInterviewer(300));
        Assert.Equal(RoomColumnLayout.InterviewerMax, RoomColumnLayout.SettleInterviewer(900));
        Assert.True(RoomColumnLayout.IsStrip(RoomColumnLayout.StripWidth) && !RoomColumnLayout.IsStrip(RoomColumnLayout.InterviewerFullMin));
    }

    [Fact]
    public void TheFileTreeStepsAsideBeforeTheCodeDropsBelow560()
    {
        // F1: 607 of code beside the tree.
        Assert.False(RoomColumnLayout.HidesFileTree(784));
        // The smallest window.
        Assert.True(RoomColumnLayout.HidesFileTree(480));
        Assert.True(!RoomColumnLayout.HidesFileTree(737) && RoomColumnLayout.HidesFileTree(736));
        // Not measured yet.
        Assert.False(RoomColumnLayout.HidesFileTree(0));
        Assert.True(!RoomColumnLayout.HidesFileTree(777, RoomColumnLayout.AppFileTreeWidth) && RoomColumnLayout.HidesFileTree(776, RoomColumnLayout.AppFileTreeWidth));
    }

    [Fact]
    public void TheFileTreeKeepsTheWidthItWasDraggedToWithinWhatThePaneAllows()
    {
        // Never dragged: the tree's own width, a project's or an app task's, whatever the pane.
        Assert.Equal(RoomColumnLayout.FileTreeWidth, RoomColumnLayout.FileTreeWidthWanted(null, false, 900));
        Assert.Equal(RoomColumnLayout.AppFileTreeWidth, RoomColumnLayout.FileTreeWidthWanted(0, true, 0));
        // Dragged: kept, between the tree's least and most.
        Assert.Equal(250, RoomColumnLayout.FileTreeWidthWanted(250, false, 1200));
        Assert.Equal(RoomColumnLayout.FileTreeMin, RoomColumnLayout.FileTreeWidthWanted(50, false, 1200));
        Assert.Equal(RoomColumnLayout.FileTreeMax, RoomColumnLayout.FileTreeWidthWanted(900, true, 1200));
        // The code keeps its 560 beside it: a pane of 900 lets the tree be 339, so the tree doesn't step aside because of the drag.
        Assert.Equal(339, RoomColumnLayout.FileTreeDragLimit(900));
        Assert.Equal(339, RoomColumnLayout.FileTreeWidthWanted(400, false, 900));
        Assert.False(RoomColumnLayout.HidesFileTree(900, RoomColumnLayout.FileTreeDragLimit(900)));
        // A pane too narrow for any tree beside the code still gives the least; one not measured yet gives the most.
        Assert.Equal(RoomColumnLayout.FileTreeMin, RoomColumnLayout.FileTreeDragLimit(600));
        Assert.Equal(RoomColumnLayout.FileTreeMax, RoomColumnLayout.FileTreeDragLimit(0));
    }

    [Fact]
    public void AStripRemembersTheWidthToOpenAt() => Assert.Equal("room.assistantWidth.open", RoomDefaults.OpenWidthKey(RoomDefaults.AssistantWidthKey));
}

/// A list's Next opens the next room unless the last language can't run or isn't known yet. (In the Mac's SearchAndPracticeStepTests.swift.)
public class PracticeStartTests
{
    [Fact]
    public void Start()
    {
        Assert.Equal(new PracticeStart.Room(CodeLanguage.Java), PracticeStart.Decide(false, CodeLanguage.Java, [CodeLanguage.Python, CodeLanguage.Java]));
        // A missing toolchain is a choice to make.
        Assert.Equal(new PracticeStart.Sheet(), PracticeStart.Decide(false, CodeLanguage.Java, [CodeLanguage.Python]));
        // Toolchains not looked for yet.
        Assert.Equal(new PracticeStart.Sheet(), PracticeStart.Decide(false, CodeLanguage.Python, null));
        // SQL has one language and runs anywhere.
        Assert.Equal(new PracticeStart.Room(CodeLanguage.Sql), PracticeStart.Decide(true, CodeLanguage.Java, []));
    }
}
