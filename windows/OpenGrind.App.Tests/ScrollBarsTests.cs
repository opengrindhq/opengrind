// Ported in part: reading the system's setting and the options handed to the web views' script. The Mac's launch override and its bundled-script check have no
// Windows counterpart (the app doesn't change the system's scroll bars, and the script is read from the app's folder).
namespace OpenGrind.App.Tests;

/// Fading web thumbs unless the person chose "Always" (docs/mac/ui.md § Scroll bars). The system setting can't be changed from a test, so the decision is
/// read from a value.
public class ScrollBarsTests
{
    [Fact]
    public void ReadsTheSystemSetting()
    {
        Assert.Equal(ScrollBars.Setting.Automatic, ScrollBars.Of(null));
        Assert.Equal(ScrollBars.Setting.WhenScrolling, ScrollBars.Of(true));
        Assert.Equal(ScrollBars.Setting.Always, ScrollBars.Of(false));
    }

    [Fact]
    public void NeverOverridesTheNativeScrollers()
    {
        Assert.False(ScrollBars.Setting.Automatic.OverridesNativeScrollers);
        Assert.False(ScrollBars.Setting.Always.OverridesNativeScrollers, "an explicit Always is kept");
        Assert.False(ScrollBars.Setting.WhenScrolling.OverridesNativeScrollers);
    }

    [Fact]
    public void WebThumbsStayOnlyForAlways()
    {
        Assert.True(ScrollBars.Setting.Always.KeepsWebThumbsVisible);
        Assert.False(ScrollBars.Setting.Automatic.KeepsWebThumbsVisible);
        Assert.False(ScrollBars.Setting.WhenScrolling.KeepsWebThumbsVisible);
        Assert.Equal("window.opengrindScrollbars = { always: true };", ScrollBars.WebOptions(ScrollBars.Setting.Always));
        Assert.Equal("window.opengrindScrollbars = { always: false };", ScrollBars.WebOptions(ScrollBars.Setting.Automatic));
    }
}
