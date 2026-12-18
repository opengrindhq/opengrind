namespace OpenGrind.App.Tests;

/// Ctrl+Enter and Ctrl+R on a question's page. A button with the keyboard answered Ctrl+Enter: after a question was opened from search, the
/// sidebar's Search did, and search opened again. A statement with the keyboard kept both.
public class PageKeysTests
{
    private static bool Takes(bool onQuestionPage = true, bool roomOpen = false, bool covered = false, bool reading = false, bool inTextField = false) =>
        PageKeys.IsTheWindows(onQuestionPage, roomOpen, covered, reading, inTextField);

    [Fact]
    public void TheWindowTakesThemOnAQuestionsPage()
    {
        Assert.True(Takes());
        Assert.False(Takes(onQuestionPage: false));
    }

    [Fact]
    public void WhatIsOverThePageAndATextFieldKeepThem()
    {
        Assert.False(Takes(roomOpen: true));
        Assert.False(Takes(covered: true));
        Assert.False(Takes(reading: true));
        Assert.False(Takes(inTextField: true));
    }

    [Fact]
    public void APageHandsBothOnByTheNameTheWindowKnows()
    {
        Assert.Contains($"const keys = [{(int)'\r'}, {(int)'R'}];", PageKeys.PageScript);
        Assert.Contains($"{{ name: '{PageKeys.Message}', body: event.keyCode }}", PageKeys.PageScript);
    }

    /// On Windows a page with the keyboard keeps Ctrl+= from the room, so the room's board didn't zoom while the question had the keyboard.
    [Fact]
    public void APageHandsTheBoardsZoomKeysOn()
    {
        Assert.Equal(1, PageKeys.ZoomStep(0xBB));
        Assert.Equal(1, PageKeys.ZoomStep(0x6B));
        Assert.Equal(-1, PageKeys.ZoomStep(0xBD));
        Assert.Equal(-1, PageKeys.ZoomStep(0x6D));
        Assert.Equal(0, PageKeys.ZoomStep('0'));
        Assert.Null(PageKeys.ZoomStep('R'));
        Assert.Contains($"{{ name: '{PageKeys.ZoomMessage}', body: event.keyCode }}", PageKeys.PageScript);
    }
}
