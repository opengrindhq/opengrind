namespace OpenGrind.App.Tests;

/// The keys the editor's page passes to the room, and what its right-click menu keeps (`RoomKeys`, `WebMenu`).
public class WebKeysAndMenusTests
{
    [Fact]
    public void EveryRoomKeyHasAWindowKey()
    {
        foreach (var name in RoomKeys.Names) Assert.NotNull(RoomKeys.Parse(name));
        Assert.Equal((0x4D, false, false), RoomKeys.Parse("KeyM"));
        Assert.Equal((0x43, false, true), RoomKeys.Parse("shift+KeyC"));
        Assert.Equal((0x44, false, true), RoomKeys.Parse("shift+KeyD"));
        Assert.Equal((0x54, false, false), RoomKeys.Parse("KeyT"));
        Assert.Equal((0x4A, false, false), RoomKeys.Parse("KeyJ"));
        Assert.Equal((0x31, false, false), RoomKeys.Parse("Digit1"));
        Assert.Equal((190, true, false), RoomKeys.Parse("alt+Period"));
        Assert.Equal((188, true, false), RoomKeys.Parse("alt+Comma"));
        Assert.Equal((0x49, true, false), RoomKeys.Parse("alt+KeyI"));
        Assert.Equal((0x4C, true, false), RoomKeys.Parse("alt+KeyL"));
        Assert.Null(RoomKeys.Parse("BracketLeft"));
    }

    [Fact]
    public void TheEditorKeepsItsOwnOutdentAndRun()
    {
        Assert.DoesNotContain("BracketLeft", RoomKeys.Names);
        Assert.DoesNotContain("Enter", RoomKeys.Names);
        Assert.Contains("\"KeyM\"", RoomKeys.Script);
        Assert.Contains("\"shift+KeyD\"", RoomKeys.Script);
        Assert.Contains("opengrindRoomKey", RoomKeys.Script);
        Assert.DoesNotContain("{{", RoomKeys.Script);
    }

    [Fact]
    public void TheEditorsMenuIsCutCopyPasteSelectAll()
    {
        string?[] menu = ["back", "forward", "reload", null, "undo", "redo", null, "cut", "copy", "paste", "pasteAsPlainText", "selectAll", null, "inspectElement"];
        var kept = WebMenu.Keep(menu, editor: true);
        Assert.Equal(["cut", "copy", "paste", "selectAll"], kept.Select(i => menu[i]));
    }

    [Fact]
    public void TheEditorsMenuLeavesNoStraySeparators()
    {
        string?[] menu = [null, "cut", null, null, "undo", null, "paste"];
        Assert.Equal([1, 2, 6], WebMenu.Keep(menu, editor: true));
        Assert.Empty(WebMenu.Keep(["back", null, "reload"], editor: true));
    }

    [Fact]
    public void OtherPagesLoseTheBrowsersItemsOnly()
    {
        string?[] menu = ["back", "forward", "reload", null, "saveAs", "print", "share", null, "copy", "selectAll", null, "inspectElement"];
        var kept = WebMenu.Keep(menu, editor: false);
        Assert.Equal(["copy", "selectAll"], kept.Select(i => menu[i]));
        string?[] link = ["openLinkInNewWindow", "copyLinkLocation", null, "reload"];
        Assert.Equal(["openLinkInNewWindow", "copyLinkLocation"], WebMenu.Keep(link, editor: false).Select(i => link[i]));
    }
}
