// Ported in part: the voices in the settings and their selection. Missing: `aSessionsConfigKeepsTheVoiceItWasRecordedWith` (a
// decoder date strategy, which System.Text.Json has no twin for), `deletingAVoiceDeletesItsClipAndEmbedding` and
// `ClonedVoiceModelTests` (the clips and PocketTTS come with the audio module).
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// Cloned voices in the settings, their selection, and their files.
public class ClonedVoiceTests
{
    private static readonly Guid Id = Guid.Parse("6F1A2B3C-4D5E-4F60-8172-839405A6B7C8");

    [Fact]
    public void AnOlderSettingsFileHasNoClonedVoices()
    {
        // Written before cloning existed: no "clonedVoices" key at all.
        var settings = SettingsTests.Decode("""{"version": 2, "voice": {"engine": "pocket", "voice": "paul"}}""");
        Assert.Empty(settings.ClonedVoices);
        Assert.Equal("paul", settings.Voice.Voice);
        Assert.Null(settings.Voice.CloneID);
    }

    [Fact]
    public void ClonedVoicesRoundTripThroughTheFile()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(new OpenGrindPaths(temp.Url));
        var settings = new OpenGrindSettings();
        var voice = new ClonedVoice(Id, "Priya", DateTimeOffset.FromUnixTimeMilliseconds(1_793_000_000_700), seconds: 9.4);
        settings.ClonedVoices = [voice];
        settings.Voice = VoiceSettings.CloneVoice(Id);
        store.Save(settings);
        var read = store.Load();
        Assert.Equivalent(settings, read, strict: true); // the date is kept to the second, as written
        Assert.Equal($"{SwiftUUID.Text(Id)}.wav", read.ClonedVoices[0].File);
        var text = File.ReadAllText(store.FileURL);
        Assert.Contains("\"created\" : \"2026-10-26T", text); // a readable date, whatever the encoder's strategy
        Assert.Contains($"\"voice\" : \"clone:{SwiftUUID.Text(Id)}\"", text);
    }

    [Fact]
    public void ADamagedEntryIsReadLeniently()
    {
        var voices = SettingsTests.Decode("""
        {"clonedVoices": [
            {"id": "6F1A2B3C-4D5E-4F60-8172-839405A6B7C8", "created": 813000000},
            {"file": "0B6C1E52-7C5A-4D8B-9E10-2F3A4B5C6D7E.wav", "name": "  "}
        ]}
        """).ClonedVoices;
        Assert.Equal(2, voices.Count);
        Assert.Equal("Cloned voice", voices[0].Name);
        Assert.Equal($"{SwiftUUID.Text(Id)}.wav", voices[0].File);
        Assert.Equal(SwiftDate.FromSeconds(813_000_000), voices[0].Created); // a number is a reference-date timestamp
        Assert.Equal(Guid.Parse("0B6C1E52-7C5A-4D8B-9E10-2F3A4B5C6D7E"), voices[1].Id); // the id comes from the file name
        Assert.Equal("Cloned voice", voices[1].Name);
        Assert.Equal(ClonedVoice.DistantPast, voices[1].Created);
    }

    [Fact]
    public void TheSelectionNamesTheClone()
    {
        var settings = VoiceSettings.CloneVoice(Id);
        Assert.Equal(VoiceEngine.Pocket, settings.Engine);
        Assert.Equal($"clone:{SwiftUUID.Text(Id)}", settings.Voice);
        Assert.Equal(Id, settings.CloneID);
        Assert.True(settings.IsClone);
        var kokoro = settings with { Engine = VoiceEngine.Kokoro };
        Assert.Null(kokoro.CloneID); // only PocketTTS speaks clones
        var builtIn = new VoiceSettings { Voice = "paul" };
        Assert.True(builtIn.CloneID is null && !builtIn.IsClone);
        var broken = new VoiceSettings { Voice = "clone:not-a-uuid" };
        Assert.True(broken.IsClone && broken.CloneID is null);
    }
}
