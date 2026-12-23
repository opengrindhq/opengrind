// Ported in part: the Lists page's own rules. Missing: the gallery's order and the pickers, which need the app's list views.
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// What the Lists page says above its cards, how many stand side by side and how a list's squares are laid out.
public class ListsGalleryTests
{
    [Fact]
    public void TheLineUnderForYouSaysWhoseListsComeFirst()
    {
        HomeFile.Card pick = new("a", HomeFile.CardKind.Pick), mine = new("b", HomeFile.CardKind.Mine), goal = new("c", HomeFile.CardKind.Goal);
        Assert.Equal("One list for each of your rounds", ListsView.Line([pick]));
        Assert.Equal("Your lists first, then our picks for your rounds", ListsView.Line([mine, pick]));
        Assert.Equal("Your goal first, then pinned lists, then lists you made", ListsView.Line([goal, mine, pick]));
        Assert.True(ListsView.CardColumns(719) == 2 && ListsView.CardColumns(720) == 3);
    }

    [Fact]
    public void SquaresRunOverSeveralLinesAndNeverPastFive()
    {
        var grid = ListsView.CardGrid(75);
        Assert.True(grid.PerLine(333) == 28 && grid.Lines(75, 333) == 3);
        Assert.Equal(33, grid.Height(75, 333));
        Assert.True(ListsView.CardGrid(50).Size == 13 && ListsView.CardGrid(51).Size == 9);
        foreach (var count in new[] { 0, 1, 112, 113, 500, 1_000, 5_000 }) Assert.True(ListsView.CardGrid(count).Lines(count, 333) <= 5, $"{count} questions");
        Assert.Equal(0, grid.Height(0, 333));
        Assert.Equal(1, new SquareGrid().QuestionsPerSquare(1_000, 100));
    }

    [Fact]
    public void InAVeryLongListOneSquareStandsForSeveralQuestions()
    {
        var grid = new SquareGrid(9, 3, 1);
        SquareMark[] marks = [new(SquareMark.StrengthType.Easy, true), new(SquareMark.StrengthType.Hard, false), new(SquareMark.StrengthType.Hard, true), new(SquareMark.StrengthType.Medium, false)];
        // The harder on a tie, and green over the share that is done.
        Assert.Equal([new ListSquare(SquareMark.StrengthType.Hard, 0.5), new ListSquare(SquareMark.StrengthType.Hard, 0.5)], grid.Squares(marks, 21));
        Assert.Equal([1, 0, 1, 0], grid.Squares(marks, 60).Select(s => s.Done));
    }
}
