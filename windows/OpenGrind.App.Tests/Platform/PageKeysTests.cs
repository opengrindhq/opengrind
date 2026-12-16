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
}
