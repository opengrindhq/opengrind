namespace OpenGrind.App.Tests;

/// Ctrl+Enter on a question's page. A button with the keyboard answered it: after a question was opened from search, the sidebar's Search
/// did, and search opened again.
public class PracticeKeyTests
{
    private static bool Takes(bool onQuestionPage = true, bool roomOpen = false, bool covered = false, bool reading = false, bool inTextField = false) =>
        PracticeKey.IsTheWindows(onQuestionPage, roomOpen, covered, reading, inTextField);

    [Fact]
    public void TheWindowTakesItOnAQuestionsPage()
    {
        Assert.True(Takes());
        Assert.False(Takes(onQuestionPage: false));
    }

    [Fact]
    public void WhatIsOverThePageAndATextFieldKeepIt()
    {
        Assert.False(Takes(roomOpen: true));
        Assert.False(Takes(covered: true));
        Assert.False(Takes(reading: true));
        Assert.False(Takes(inTextField: true));
    }

    [Fact]
    public void APageHandsItOnByTheNameTheWindowKnows() => Assert.Contains($"name: '{PracticeKey.Message}'", PracticeKey.PageScript);
}
