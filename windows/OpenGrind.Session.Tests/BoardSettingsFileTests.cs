using System.Text.Json;

namespace OpenGrind.Session.Tests;

/// The board is no setting: a settings file saved while it was one still loads, and what
/// is saved no longer has the key.
public class BoardSettingsFileTests
{
    [Fact]
    public void AFileFromWhenTheBoardWasASettingStillLoads()
    {
        foreach (var old in new[] { """{"newBoard": true}""", """{"newBoard": false}""", """{"newBoard": null, "showCaptions": false}""" })
        {
            Assert.Equal(OpenGrindSettings.CurrentVersion, SettingsTests.Decode(old).Version);
        }
        Assert.False(SettingsTests.Decode("""{"newBoard": true, "showCaptions": false}""").ShowCaptions); // its other keys are read
    }

    [Fact]
    public void SavedSettingsNeverCarryTheOldKey()
    {
        using var saved = JsonDocument.Parse(SettingsStore.Encode(new OpenGrindSettings()));
        Assert.False(saved.RootElement.TryGetProperty("newBoard", out _));
        var resaved = SettingsTests.Decode("""{"newBoard": true}""");
        using var again = JsonDocument.Parse(SettingsStore.Encode(resaved));
        Assert.False(again.RootElement.TryGetProperty("newBoard", out _)); // a file saved again drops it
    }
}
