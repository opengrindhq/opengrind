namespace OpenGrind.App.Tests;

/// Where the keyboard goes once the start sheet has been drawn anew. A Codebase question's sheet draws itself again as its languages load,
/// and the keyboard went to the window behind it: Esc didn't close the sheet, and Enter pressed Search.
public class SheetKeyboardTests
{
    private static readonly SheetControl Practice = new("Session", "Practice, with AI");
    private static readonly SheetControl Interview = new("Session", "Interview, with AI");
    private static readonly SheetControl OnYourOwn = new("Format", "On your own");
    private static readonly SheetControl Python = new("Language", "Python");
    private static readonly SheetControl Java = new("Language", "Java");
    private static readonly SheetControl Cancel = new("", "Cancel");
    private static readonly SheetControl Start = new("Start", "");

    [Fact]
    public void StaysOnTheSameControlWhenRowsAppearAroundIt()
    {
        List<SheetControl> loaded = [new("", "Resume practice"), Practice, Interview, OnYourOwn, Python, Java, Cancel, Start];
        Assert.Equal(1, SheetControl.Place(Practice, loaded));
        Assert.Equal(3, SheetControl.Place(OnYourOwn, loaded));
        Assert.Equal(7, SheetControl.Place(Start, loaded));
    }

    [Fact]
    public void GoesToTheFirstControlWhenItsOwnHasGone()
    {
        Assert.Equal(0, SheetControl.Place(Java, [Practice, Interview, Cancel, Start]));
        // Start is off while something is missing, so it isn't among them.
        Assert.Equal(0, SheetControl.Place(Start, [Practice, Interview, Cancel]));
    }

    [Fact]
    public void TheSameWordsInAnotherPartAreAnotherControl()
    {
        SheetControl retryPackages = new("frameworkPackages", "Retry"), retryVoice = new("voiceDownload", "Retry");
        Assert.Equal(1, SheetControl.Place(retryVoice, [retryPackages, retryVoice]));
        Assert.Equal(0, SheetControl.Place(retryVoice, [Practice, retryPackages]));
    }

    [Fact]
    public void StaysOnTheSheetWhenNothingCanTakeIt() => Assert.Null(SheetControl.Place(Start, []));
}
