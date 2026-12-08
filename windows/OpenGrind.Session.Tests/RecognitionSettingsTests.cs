// The Mac's `asrVersion` checks are left out: that is the Mac speech library's model version, which Windows has no twin for.
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

public class RecognitionSettingsTests
{
    /// Each recogniser's row says how to choose it; the figures are for Advanced.
    [Fact]
    public void RecogniserRowsArePlain()
    {
        foreach (var recognizer in Enum.GetValues<TurnRecognizer>())
        {
            Assert.False(recognizer.Summary.Any(char.IsDigit), recognizer.ToString());
            Assert.True(!recognizer.Summary.Contains("key terms") && !recognizer.Summary.Contains("moondream"), recognizer.ToString());
        }
        Assert.Equal("English only.", TurnRecognizer.ParakeetV2.Summary);
        Assert.Contains("largest download", TurnRecognizer.ParakeetUltra.Summary);
    }

    /// Turn-taking is described in words, with no silences in seconds.
    [Fact]
    public void TurnTakingIsInWords()
    {
        var steps = Enum.GetValues<TurnTakingSensitivity>();
        Assert.Equal(steps.Length, steps.Select(s => s.PlainDescription).Distinct().Count());
        foreach (var step in steps) Assert.False(step.PlainDescription.Any(char.IsDigit), step.ToString());
    }

    [Fact]
    public void TheDictionaryIsEmptyByDefaultAndRoundTrips()
    {
        Assert.Empty(new OpenGrindSettings().Recognition.Dictionary);
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(new OpenGrindPaths(temp.Url));
        var settings = new OpenGrindSettings();
        settings.Recognition.Dictionary = ["Kestrelmoor", "functools"];
        store.Save(settings);
        Assert.Equal(["Kestrelmoor", "functools"], store.Load().Recognition.Dictionary);
    }

    [Fact]
    public void AFileFromBeforeTheDictionaryReadsAsEmpty()
    {
        var settings = SettingsTests.Decode("""{"turnTaking": "snappy", "voice": {"engine": "kokoro"}}""");
        Assert.Equal(new RecognitionSettings(), settings.Recognition);
        Assert.Equal(TurnTakingSensitivity.Snappy, settings.TurnTaking);
    }

    [Fact]
    public void TheSessionHandsTheCleanedDictionaryToTheEngine()
    {
        var settings = new OpenGrindSettings();
        settings.Recognition.Dictionary = ["  heapq ", "HEAPQ", "Kestrelmoor", ""];
        using var temp = new TemporaryDirectory();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Voice), settings,
            new SessionServices(
                new SessionServices.ModelsSource.Provided(InterviewSessionTests.ScriptedModels().Models), runner: new FakeCodeRunner(),
                store: new SessionStore(temp.Url)));
        Assert.Equal(["heapq", "Kestrelmoor"], session.EngineConfig.SpeechDictionary);
    }

    /// TDT v2 replaced v3 for the re-decode on 30 Oct. Onboarding downloads
    /// `BatchASR`, the recommendation's model, so the two must stay the same model.
    [Fact]
    public void TheReDecodeIsParakeetV2()
    {
        Assert.Equal(TurnRecognizer.ParakeetV2, new OpenGrindSettings().Recognition.Model);
        Assert.Equal(ModelManager.Model.BatchASR, TurnRecognizer.Recommended.Model);
        Assert.Contains(ModelManager.Model.BatchASR, ModelManager.Model.Essential);
        Assert.Equal([ModelManager.Model.Vad, ModelManager.Model.BatchASR], SpeechStack.RequiredModels(IOMode.Voice));
    }

    // MARK: - The choice of recogniser

    [Fact]
    public void TheChoiceRoundTripsUnderAStableName()
    {
        using var temp = new TemporaryDirectory();
        var store = new SettingsStore(new OpenGrindPaths(temp.Url));
        var settings = new OpenGrindSettings();
        settings.Recognition.Model = TurnRecognizer.ParakeetUltra;
        store.Save(settings);
        var text = File.ReadAllText(store.FileURL);
        Assert.Contains("\"model\" : \"parakeet-ultra\"", text);
        Assert.Equal(TurnRecognizer.ParakeetUltra, store.Load().Recognition.Model);
    }

    [Fact]
    public void AFileWithoutTheChoiceGetsTheRecommendation()
    {
        var settings = SettingsTests.Decode("""{"recognition": {"dictionary": ["heapq"]}}""");
        Assert.Equal(TurnRecognizer.ParakeetV2, settings.Recognition.Model);
        Assert.Equal(["heapq"], settings.Recognition.Dictionary);
    }

    /// A later build's recogniser, or one this build dropped, mustn't cost the whole file.
    [Theory]
    [InlineData("\"whisper-large-v9\"")]
    [InlineData("42")]
    [InlineData("null")]
    [InlineData("{\"name\": \"x\"}")]
    public void AnUnknownOrMistypedChoiceReadsAsTheRecommendation(string value)
    {
        var settings = SettingsTests.Decode("""{"turnTaking": "snappy", "recognition": {"model": """ + value + """, "dictionary": ["heapq"]}}""");
        Assert.Equal(TurnRecognizer.ParakeetV2, settings.Recognition.Model);
        Assert.Equal(["heapq"], settings.Recognition.Dictionary);
        Assert.Equal(TurnTakingSensitivity.Snappy, settings.TurnTaking); // the rest of the file still reads
    }

    [Fact]
    public void EachRecogniserNeedsItsOwnModel()
    {
        Assert.Equal([ModelManager.Model.Vad, ModelManager.Model.BatchASRv3], SpeechStack.RequiredModels(IOMode.Voice, TurnRecognizer.ParakeetV3));
        Assert.Equal([ModelManager.Model.Vad, ModelManager.Model.BatchASRUltra], SpeechStack.RequiredModels(IOMode.Voice, TurnRecognizer.ParakeetUltra));
        Assert.Equal([ModelManager.Model.Vad], SpeechStack.RequiredModels(IOMode.Voice, TurnRecognizer.Apple)); // the system supplies Apple's model
        Assert.Empty(SpeechStack.RequiredModels(IOMode.TextInVoiceOut, TurnRecognizer.ParakeetV3));
    }

    [Fact]
    public void ARecogniserThatCanRunIsUsedAsChosen()
    {
        var choice = RecognizerChoice.Resolve(TurnRecognizer.ParakeetV3, _ => true);
        Assert.Equal(TurnRecognizer.ParakeetV3, choice.Recognizer);
        Assert.False(choice.IsFallback);
        Assert.Null(choice.FallbackReason);
        Assert.Null(choice.MissingModel);
    }

    [Fact]
    public void AMissingParakeetFallsBackToTheBestDownloadedOneWithANotice()
    {
        // v3 chosen, not downloaded; Ultra and v2 are: v2 first, as the bench ranks them.
        var both = RecognizerChoice.Resolve(TurnRecognizer.ParakeetV3, r => r != TurnRecognizer.ParakeetV3);
        Assert.Equal(TurnRecognizer.ParakeetV2, both.Recognizer);
        Assert.Equal("Parakeet TDT v3 isn't downloaded, so Parakeet TDT v2 transcribes your turns. Download it in Settings → Voice.", both.FallbackReason);
        // Only Ultra downloaded.
        var ultra = RecognizerChoice.Resolve(TurnRecognizer.ParakeetV2, r => r == TurnRecognizer.ParakeetUltra);
        Assert.Equal(TurnRecognizer.ParakeetUltra, ultra.Recognizer);
        Assert.True(ultra.IsFallback);
        Assert.Null(ultra.MissingModel); // something can run, so nothing blocks the interview
    }

    /// Apple's recogniser is much less accurate: it's used when chosen, never as a stand-in.
    [Fact]
    public void AppleIsNeverAStandIn()
    {
        var onlyApple = RecognizerChoice.Resolve(TurnRecognizer.ParakeetV2, r => r == TurnRecognizer.Apple);
        Assert.Null(onlyApple.Recognizer);
        Assert.Equal(ModelManager.Model.BatchASR, onlyApple.MissingModel);
        Assert.Equal("Parakeet TDT v2 isn't downloaded, and no other recogniser is downloaded.", onlyApple.FallbackReason);

        var apple = RecognizerChoice.Resolve(TurnRecognizer.Apple, r => r == TurnRecognizer.Apple || r == TurnRecognizer.ParakeetV2);
        Assert.Equal(TurnRecognizer.Apple, apple.Recognizer);
        Assert.False(apple.IsFallback);
    }

    [Fact]
    public void AppleNotInstalledFallsBackToParakeet()
    {
        var choice = RecognizerChoice.Resolve(TurnRecognizer.Apple, r => r == TurnRecognizer.ParakeetV3);
        Assert.Equal(TurnRecognizer.ParakeetV3, choice.Recognizer);
        Assert.Equal("Apple on-device isn't installed on this PC, so Parakeet TDT v3 transcribes your turns. Install it in Settings → Voice.", choice.FallbackReason);
        var nothing = RecognizerChoice.Resolve(TurnRecognizer.Apple, _ => false);
        Assert.Null(nothing.Recognizer);
        Assert.Equal(ModelManager.Model.BatchASR, nothing.MissingModel); // the download that unblocks it is v2's, as onboarding offers
    }

    /// The blocker names the chosen recogniser's model, not v2's.
    [Fact]
    public void NothingDownloadedBlocksOnTheChosenModel()
    {
        var choice = RecognizerChoice.Resolve(TurnRecognizer.ParakeetUltra, _ => false);
        Assert.Equal(ModelManager.Model.BatchASRUltra, choice.MissingModel);
        var blocker = new SessionBlocker.SpeechModelsMissing([choice.MissingModel!.Value]);
        Assert.Contains("Accurate transcription (Parakeet Ultra)", blocker.Message);
    }
}
