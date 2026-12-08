using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;
using Model = OpenGrind.Session.ModelManager.Model;

namespace OpenGrind.App.Tests;

/// What a Learn or Interview session still needs before Start, worked out from its inputs. The Mac's cases for Apple's recogniser are kept with Windows'
/// answer (it is never installed); the models Windows has no files for have their own.
public class SessionReadinessTests
{
    /// Everything a voice session with the default settings loads.
    public static readonly HashSet<Model> Everything = [Model.Vad, Model.BatchASR, Model.StreamingASR, Model.PocketTTS];

    public static SessionReadiness.Inputs Inputs(
        SessionKind kind = SessionKind.Interview, IOMode mode = IOMode.Voice, SessionReadiness.Chat? chat = null, TurnRecognizer? recognizer = null,
        VoiceEngine engine = VoiceEngine.Pocket, HashSet<Model>? downloaded = null, bool apple = false,
        MicrophoneAuthorization microphone = MicrophoneAuthorization.Authorized, SpeechDownloads.VoiceState? download = null, bool teacher = false)
    {
        var recognition = new RecognitionSettings { Model = recognizer ?? TurnRecognizer.Recommended };
        var voice = new VoiceSettings { Engine = engine };
        return new SessionReadiness.Inputs(kind, mode, chat ?? new SessionReadiness.Chat.Ready(), recognition, voice, downloaded ?? Everything, apple, microphone,
            download ?? new SpeechDownloads.VoiceState.Idle(), teacher);
    }

    public static SessionReadiness Readiness(SessionReadiness.Inputs inputs) => new(inputs);

    [Fact]
    public void PracticeNeedsNothing()
    {
        var r = Readiness(Inputs(SessionKind.Practice, IOMode.Voice, new SessionReadiness.Chat.MissingKey(APIKeyAccount.Anthropic), downloaded: [], microphone: MicrophoneAuthorization.Denied));
        Assert.True(r.IsReady);
        Assert.Empty(r.MissingModels);
    }

    [Fact]
    public void TheRunsSheetBlocksStartUntilBothPartsAreReady()
    {
        // The assistant's key is there; part 2's packages and runtime, part 1's toolchain and both parts' tests are what's left.
        var start = Readiness(Inputs(SessionKind.Interview, IOMode.Text));
        var everything = start.Adding(new SessionReadiness.Framework("Django", new SessionReadiness.Framework.PackagesType.Missing(12_000_000), "Django needs Python 3.10 or later."))
            .AddingRun(new SessionReadiness.AssessmentReadiness(CodeLanguage.Java, false, null));
        Assert.Equal(["runToolchain", "runTests", "frameworkRuntime", "frameworkPackages"], everything.Items.Select(i => i.Id));
        Assert.Equal("Install Java", everything.Items[0].Title);
        Assert.Equal("Getting the tests…", everything.Items[1].Title);
        Assert.True(everything.BlocksEveryStart);
        Assert.False(SetupModel.CanStart(needsModels: true, everything));
        Assert.Equal("Install Java, wait for the tests, install what the framework runs on and download the packages to start.",
            SetupModel.WaitingLine(everything, downloading: false));

        var failed = start.AddingRun(new SessionReadiness.AssessmentReadiness(CodeLanguage.Python, true, false));
        Assert.Equal(["runTests"], failed.Items.Select(i => i.Id));
        Assert.Equal("Download the tests", failed.Items[0].Title);
        Assert.False(SetupModel.CanStart(needsModels: true, failed));

        // Nobody has looked for the toolchain yet: no row on a guess.
        Assert.True(start.AddingRun(new SessionReadiness.AssessmentReadiness(CodeLanguage.Python, null, true)).IsReady);

        var ready = start.Adding(new SessionReadiness.Framework("Django", new SessionReadiness.Framework.PackagesType.Ready()))
            .AddingRun(new SessionReadiness.AssessmentReadiness(CodeLanguage.Python, true, true));
        Assert.True(ready.IsReady && !ready.BlocksEveryStart);
        Assert.True(SetupModel.CanStart(needsModels: true, ready));
    }

    [Fact]
    public void AnAppTasksFrameworkRowsComeFirstAndHoldEveryStart()
    {
        var practice = Readiness(Inputs(SessionKind.Practice));
        var missing = practice.Adding(new SessionReadiness.Framework("Spring Boot", new SessionReadiness.Framework.PackagesType.Missing(66_000_000)));
        Assert.Equal(["frameworkPackages"], missing.Items.Select(i => i.Id));
        Assert.Equal("Download the Spring Boot packages", missing.Items[0].Title);
        Assert.Equal("Spring Boot packages, 66 MB, downloaded once.", missing.Items[0].Reason);
        Assert.True(missing.BlocksEveryStart);
        Assert.False(SetupModel.CanStart(needsModels: false, missing), "On your own waits for the packages too");
        Assert.Equal("Download the packages to start.", SetupModel.WaitingLine(missing, downloading: false));

        var going = practice.Adding(new SessionReadiness.Framework("Django", new SessionReadiness.Framework.PackagesType.Downloading(3_000_000, 12_000_000)));
        Assert.Equal("Downloading 3 MB of 12 MB.", going.Items[0].Reason);
        Assert.Equal("Wait for the packages to start.", SetupModel.WaitingLine(going, downloading: false));

        var failed = practice.Adding(new SessionReadiness.Framework("Express", new SessionReadiness.Framework.PackagesType.Failed("the registry answered 503")));
        Assert.Equal("the registry answered 503", failed.Items[0].Reason);

        var old = Readiness(Inputs(SessionKind.Interview, IOMode.Text, new SessionReadiness.Chat.MissingKey(APIKeyAccount.Anthropic)))
            .Adding(new SessionReadiness.Framework("Spring Boot", new SessionReadiness.Framework.PackagesType.Ready(), "Spring Boot needs Java 17 or later; this Mac has 11.0.2."));
        Assert.Equal(["frameworkRuntime", "chatKey"], old.Items.Select(i => i.Id));
        Assert.Equal("Install what Spring Boot runs on", old.Items[0].Title);

        var ready = practice.Adding(new SessionReadiness.Framework("Django", new SessionReadiness.Framework.PackagesType.Ready()));
        Assert.True(ready.IsReady && !ready.BlocksEveryStart);
        Assert.True(SetupModel.CanStart(needsModels: false, ready));
        Assert.False(SetupModel.CanStart(needsModels: false, ready, waitsForFramework: true), "nothing known yet holds Start too");
        Assert.Empty(practice.Adding(null).Items);
    }

    [Fact]
    public void TextModeNeedsOnlyTheChatModels()
    {
        var ready = Readiness(Inputs(SessionKind.Interview, IOMode.Text, downloaded: [], microphone: MicrophoneAuthorization.Denied));
        Assert.True(ready.IsReady, "no speech models and no microphone in text mode");
        var noKey = Readiness(Inputs(SessionKind.Learn, IOMode.Text, new SessionReadiness.Chat.MissingKey(APIKeyAccount.Anthropic), downloaded: [], teacher: true));
        Assert.Equal([new SessionReadiness.Fix.ChatKey(APIKeyAccount.Anthropic)], noKey.Items.Select(i => i.Fix));
        Assert.Equal("Add your Claude API key", noKey.Items[0].Title);
        Assert.Contains("teacher", noKey.Items[0].Reason);
        var settings = Readiness(Inputs(SessionKind.Interview, IOMode.Text, new SessionReadiness.Chat.Settings("Choose a model for the thinker in Settings → Models.")));
        Assert.Equal([new SessionReadiness.Fix.ModelSettings()], settings.Items.Select(i => i.Fix));
        var rejected = Readiness(Inputs(SessionKind.Interview, IOMode.Text, new SessionReadiness.Chat.RejectedKey(APIKeyAccount.Gemini)));
        Assert.Equal([new SessionReadiness.Fix.ChatKey(APIKeyAccount.Gemini)], rejected.Items.Select(i => i.Fix));
        Assert.Contains("Gemini", rejected.Items[0].Reason);
    }

    [Fact]
    public void VoiceModeNeedsEveryModelTheSessionLoadsInOrder()
    {
        var r = Readiness(Inputs(downloaded: []));
        Assert.Equal([Model.Vad, Model.BatchASR, Model.StreamingASR, Model.PocketTTS], r.MissingModels);
        var bytes = r.MissingModels.Sum(m => m.ApproximateBytes);
        Assert.Equal([new SessionReadiness.Fix.VoiceDownload(r.MissingModels, bytes)], r.Items.Select(i => i.Fix));
        // One recommended model missing still blocks: a session never starts without its voice.
        var one = Readiness(Inputs(downloaded: [.. Everything.Where(m => m != Model.StreamingASR)]));
        Assert.Equal([Model.StreamingASR], one.MissingModels);
    }

    [Fact]
    public void ADownloadedStandInRecogniserIsEnough()
    {
        // Ultra chosen, not downloaded; v2 is, and the session would use it.
        var r = Readiness(Inputs(recognizer: TurnRecognizer.ParakeetUltra));
        Assert.True(r.IsReady);
        // With no recogniser that can run, the chosen one's model is what is missing.
        var none = Readiness(Inputs(recognizer: TurnRecognizer.ParakeetUltra, downloaded: [Model.Vad, Model.StreamingASR, Model.PocketTTS]));
        Assert.Equal([Model.BatchASRUltra], none.MissingModels);
    }

    [Fact]
    public void ApplesRecogniserNeedsNoParakeetOnceInstalled()
    {
        var installed = Readiness(Inputs(recognizer: TurnRecognizer.Apple, downloaded: [Model.Vad, Model.StreamingASR, Model.PocketTTS], apple: true));
        Assert.True(installed.IsReady);
        var notInstalled = Readiness(Inputs(recognizer: TurnRecognizer.Apple, downloaded: [Model.Vad, Model.StreamingASR, Model.PocketTTS]));
        Assert.Equal([Model.BatchASR], notInstalled.MissingModels);   // v2 stands in, as RecognizerChoice.MissingModel says
        var unknown = Inputs(recognizer: TurnRecognizer.Apple, downloaded: [Model.Vad, Model.StreamingASR, Model.PocketTTS]) with { AppleInstalled = null };
        Assert.True(Readiness(unknown).IsReady, "not yet asked: no Parakeet download on a guess");
        var otherUnknown = Inputs(recognizer: TurnRecognizer.ParakeetUltra, downloaded: [Model.Vad, Model.StreamingASR, Model.PocketTTS]) with { AppleInstalled = null };
        Assert.Equal([Model.BatchASRUltra], Readiness(otherUnknown).MissingModels);   // an unknown Apple stands in for nothing else
    }

    [Fact]
    public void TypedInSpokenOutNeedsOnlyTheVoice()
    {
        Assert.Equal([Model.PocketTTS], Readiness(Inputs(SessionKind.Interview, IOMode.TextInVoiceOut, downloaded: [])).MissingModels);
        Assert.Equal([Model.Kokoro], Readiness(Inputs(SessionKind.Interview, IOMode.TextInVoiceOut, engine: VoiceEngine.Kokoro, downloaded: [])).MissingModels);
        Assert.True(Readiness(Inputs(SessionKind.Interview, IOMode.TextInVoiceOut, engine: VoiceEngine.System, downloaded: [])).IsReady);
        Assert.True(Readiness(Inputs(SessionKind.Interview, IOMode.TextInVoiceOut, microphone: MicrophoneAuthorization.Denied)).IsReady, "no microphone without voice input");
    }

    [Fact]
    public void AModelWithNoFileOnWindowsIsNeverListed()
    {
        bool Available(Model m) => m is not (Model.Kokoro or Model.BatchASRv3 or Model.BatchASRUltra);
        // Kokoro's voice is the system voice here: nothing to download for it.
        var kokoro = Inputs(SessionKind.Interview, IOMode.TextInVoiceOut, engine: VoiceEngine.Kokoro, downloaded: []) with { IsAvailable = Available };
        Assert.True(Readiness(kokoro).IsReady);
        var voiceMode = Inputs(engine: VoiceEngine.Kokoro, downloaded: [Model.Vad, Model.BatchASR, Model.StreamingASR]) with { IsAvailable = Available };
        Assert.True(Readiness(voiceMode).IsReady);
        // v3 chosen with nothing downloaded: v2 is what to fetch, not a file there is none of.
        var v3 = Inputs(recognizer: TurnRecognizer.ParakeetV3, downloaded: []) with { IsAvailable = Available };
        Assert.Equal([Model.Vad, Model.BatchASR, Model.StreamingASR, Model.PocketTTS], Readiness(v3).MissingModels);
    }

    [Fact]
    public void OnlyARefusedMicrophoneBlocksVoiceMode()
    {
        Assert.True(Readiness(Inputs(microphone: MicrophoneAuthorization.NotDetermined)).IsReady, "Start asks");
        Assert.Equal([new SessionReadiness.Fix.MicrophoneDenied()], Readiness(Inputs(microphone: MicrophoneAuthorization.Denied)).Items.Select(i => i.Fix));
        Assert.Equal([new SessionReadiness.Fix.MicrophoneDenied()], Readiness(Inputs(microphone: MicrophoneAuthorization.Restricted)).Items.Select(i => i.Fix));
        Assert.Contains("Settings → Privacy & security → Microphone", Readiness(Inputs(microphone: MicrophoneAuthorization.Denied)).Items[0].Reason);
    }

    [Fact]
    public void ItemsComeKeyThenVoiceThenMicrophone()
    {
        var r = Readiness(Inputs(chat: new SessionReadiness.Chat.MissingKey(APIKeyAccount.Anthropic), downloaded: [Model.Vad], microphone: MicrophoneAuthorization.Denied));
        Assert.Equal(["chatKey", "voiceDownload", "microphone"], r.Items.Select(i => i.Id));
    }

    [Fact]
    public void TheVoiceItemSaysWhereTheDownloadIs()
    {
        var progress = new SpeechDownloads.VoiceProgress(0.34, 412_000_000, 1_200_000_000);
        var running = Readiness(Inputs(downloaded: [], download: new SpeechDownloads.VoiceState.Downloading(progress)));
        Assert.Equal("Downloading 412 MB of 1.2 GB.", running.ItemWith("voiceDownload")?.Reason);
        var problem = new DownloadProblem(DownloadFailureKind.Offline, "x");
        var failed = Readiness(Inputs(downloaded: [], download: new SpeechDownloads.VoiceState.Failed(problem)));
        Assert.Equal(problem.Message, failed.ItemWith("voiceDownload")?.Reason);
    }

    [Fact]
    public void TwoReadinessesOfTheSameModelsAreEqual()
    {
        var a = Readiness(Inputs(downloaded: []));
        var b = Readiness(Inputs(downloaded: []));
        Assert.True(a.Items.SequenceEqual(b.Items), "the model lists are compared by what is in them");
    }
}

/// The voice download's one progress, weighted by size, that never goes back.
public class VoiceProgressTests
{
    private static (SpeechDownloads.VoiceProgress Progress, Dictionary<Model, double> Fractions) Progress(
        List<Model> models, Dictionary<Model, ModelManager.Status> statuses, HashSet<Model> downloaded, Dictionary<Model, double> last, double floor = 0) =>
        SpeechDownloads.VoiceProgressOf(models, statuses, downloaded, last, floor);

    [Fact]
    public void ModelsCountForTheirSize()
    {
        List<Model> models = [Model.Vad, Model.BatchASR];
        var (progress, fractions) = Progress(models, new() { [Model.Vad] = new ModelManager.Status.Idle(), [Model.BatchASR] = new ModelManager.Status.Downloading(0.5) },
            [Model.Vad], []);
        Assert.Equal(new Dictionary<Model, double> { [Model.Vad] = 1, [Model.BatchASR] = 0.5 }, fractions);
        Assert.Equal(Model.Vad.ApproximateBytes + Model.BatchASR.ApproximateBytes, progress.BytesTotal);
        Assert.Equal(Model.Vad.ApproximateBytes + Model.BatchASR.ApproximateBytes / 2, progress.BytesDone);
        Assert.True(Math.Abs(progress.Fraction - (double)progress.BytesDone / progress.BytesTotal) < 1e-9);
    }

    [Fact]
    public void AModelWithNoProgressHoldsWhatItHadUntilItLands()
    {
        List<Model> models = [Model.PocketTTS];
        var (start, f1) = Progress(models, new() { [Model.PocketTTS] = new ModelManager.Status.Downloading(null) }, [], []);
        Assert.Equal(0, start.Fraction);
        var (held, _) = Progress(models, new() { [Model.PocketTTS] = new ModelManager.Status.Downloading(null) }, [], new() { [Model.PocketTTS] = 0.4 });
        Assert.Equal(0.4, held.Fraction);   // nil progress doesn't send the bar back
        var (loading, _) = Progress(models, new() { [Model.PocketTTS] = new ModelManager.Status.Loading() }, [], f1);
        Assert.Equal(1, loading.Fraction);   // past the download counts whole
    }

    [Fact]
    public void NeverGoesBack()
    {
        var (progress, fractions) = Progress([Model.BatchASR], new() { [Model.BatchASR] = new ModelManager.Status.Downloading(0.1) }, [], new() { [Model.BatchASR] = 0.8 });
        Assert.Equal(0.8, progress.Fraction);
        Assert.Equal(0.8, fractions[Model.BatchASR]);
        var (failed, _) = Progress([Model.BatchASR], new() { [Model.BatchASR] = new ModelManager.Status.Failed("x") }, [], new() { [Model.BatchASR] = 0.6 });
        Assert.Equal(0.6, failed.Fraction);   // a failure keeps what was fetched; a retry carries on from it
    }

    [Fact]
    public void AModelAddedMidRunDoesNotSendTheBarBack()
    {
        var (first, f1) = Progress([Model.Vad], new() { [Model.Vad] = new ModelManager.Status.Downloading(0.8) }, [], []);
        Assert.Equal(0.8, first.Fraction);
        // A much larger model joins the run: the total grows, the bar holds where it was.
        var (grown, _) = Progress([Model.Vad, Model.BatchASR],
            new() { [Model.Vad] = new ModelManager.Status.Downloading(0.9), [Model.BatchASR] = new ModelManager.Status.Idle() }, [], f1, first.Fraction);
        Assert.Equal(first.Fraction, grown.Fraction);
        Assert.Equal(Model.Vad.ApproximateBytes + Model.BatchASR.ApproximateBytes, grown.BytesTotal);   // the bytes say the total grew
    }

    [Fact]
    public void OnlyAStageChangeLooksAtTheDiskAgain()
    {
        Assert.False(SpeechDownloads.StagesDiffer(new() { [Model.Vad] = new ModelManager.Status.Downloading(0.1) }, new() { [Model.Vad] = new ModelManager.Status.Downloading(0.2) }));
        Assert.True(SpeechDownloads.StagesDiffer(new() { [Model.Vad] = new ModelManager.Status.Downloading(0.9) }, new() { [Model.Vad] = new ModelManager.Status.Loading() }));
        Assert.True(SpeechDownloads.StagesDiffer(new() { [Model.Vad] = new ModelManager.Status.Downloading(0.9) }, new() { [Model.Vad] = new ModelManager.Status.Failed("x") }));
        Assert.True(SpeechDownloads.StagesDiffer([], new() { [Model.Vad] = new ModelManager.Status.Downloading(null) }));
        Assert.False(SpeechDownloads.StagesDiffer([], new() { [Model.Vad] = new ModelManager.Status.Idle() }));
    }

    [Fact]
    public void AlreadyDownloadedModelsCountWhole()
    {
        var (progress, _) = Progress([Model.Vad, Model.StreamingASR], [], [Model.Vad, Model.StreamingASR], []);
        Assert.Equal(1, progress.Fraction);
        var (empty, _) = Progress([], [], [], []);
        Assert.True(empty.Fraction == 1 && empty.BytesTotal == 0);
    }

    [Fact]
    public void WordsForTheScreens()
    {
        var progress = new SpeechDownloads.VoiceProgress(0.349, 412_000_000, 1_200_000_000);
        Assert.Equal("412 MB of 1.2 GB", progress.BytesText);
        Assert.Equal("34%", progress.PercentText);
        Assert.Equal("461 MB", SpeechDownloads.Size(Model.BatchASRv3));
        Assert.Equal(["999 bytes", "1.5 KB", "39.8 MB", "126 MB", "1.23 GB"],
            new long[] { 999, 1_500, 39_800_000, 126_000_000, 1_234_000_000 }.Select(SpeechDownloads.ByteText));
    }
}

/// A download that stopped, in plain words.
public class DownloadProblemTests
{
    [Fact]
    public void Offline()
    {
        foreach (Exception error in new Exception[] { new HttpRequestException("no route to host"), new System.Net.Sockets.SocketException(), new TimeoutException() })
        {
            Assert.Equal(DownloadFailureKind.Offline, new DownloadProblem(error).Kind);
        }
        var problem = new DownloadProblem(new HttpRequestException("no route to host"));
        Assert.Equal("No internet connection. Retry when you're online.", problem.Message);
        Assert.True(problem.StopsTheRest);
    }

    [Fact]
    public void DiskFullWinsOverCouldNotSave()
    {
        Assert.Equal(DownloadFailureKind.DiskFull, new DownloadProblem(new IOException("full", unchecked((int)0x80070070))).Kind);
        // "The file couldn't be saved", because the disk is full.
        var wrapped = new IOException("couldn't be saved", new IOException("full", unchecked((int)0x80070070)));
        Assert.Equal(DownloadFailureKind.DiskFull, new DownloadProblem(wrapped).Kind);
    }

    [Fact]
    public void CouldNotSave()
    {
        Assert.Equal(DownloadFailureKind.CannotSave, new DownloadProblem(new UnauthorizedAccessException()).Kind);
        Assert.Equal(DownloadFailureKind.CannotSave, new DownloadProblem(new IOException("in use")).Kind);
        Assert.Equal(DownloadFailureKind.CannotSave, new DownloadProblem(new DirectoryNotFoundException()).Kind);
    }

    [Fact]
    public void Server()
    {
        Assert.Equal(DownloadFailureKind.Server, new DownloadProblem(new HttpRequestException("x", null, HttpStatusCode.ServiceUnavailable)).Kind);
        var words = new DownloadException(DownloadFailureKind.Server, "its SHA-256 differs");
        Assert.Equal(DownloadFailureKind.Server, new DownloadProblem(words).Kind);
        Assert.False(new DownloadProblem(words).StopsTheRest, "another model may still come");
    }

    [Fact]
    public void AnythingElseJustStopped()
    {
        var problem = new DownloadProblem(new InvalidOperationException("odd"));
        Assert.Equal(DownloadFailureKind.Other, problem.Kind);
        Assert.Equal("The download stopped. Try again.", problem.Message);
    }

    [Fact]
    public void TheDetailNamesNoOutsideSite()
    {
        var text = DownloadProblem.Scrubbed("Hugging Face rate limit at https://example.org/x/y?z=1, HuggingFace said no, and no such host is known (huggingface.co:443)");
        Assert.DoesNotContain("hugging", text.ToLowerInvariant());
        Assert.DoesNotContain("http", text);
        Assert.DoesNotContain(":443", text);
    }

    [Fact]
    public void TheDetailShowsNoFolderOrRepository()
    {
        var text = DownloadProblem.Scrubbed(
            "The file “/Users/jane/Library/Application Support/FluidAudio/Models/parakeet-tdt-0.6b-v2-coreml/Encoder.mlmodelc” "
                + "couldn't be saved. Fetching FluidInference/parakeet-tdt-0.6b-v2-coreml failed; see ~/.cache/fluidaudio/Models/x.bin.");
        Assert.DoesNotContain("/Users", text);
        Assert.DoesNotContain("jane", text);
        Assert.DoesNotContain("Application Support", text);
        Assert.DoesNotContain("FluidInference", text);
        Assert.DoesNotContain("parakeet-tdt", text);
        Assert.DoesNotContain(".cache", text);
        Assert.Contains("Encoder.mlmodelc", text);   // the last part of a path is kept
        Assert.Contains("x.bin", text);
        Assert.Equal("The network connection was lost.", DownloadProblem.Scrubbed("The network connection was lost."));
    }

    [Fact]
    public void AWindowsFolderIsCutToItsLastPartToo()
    {
        var text = DownloadProblem.Scrubbed(@"Access to the path 'C:\Users\Jane Doe\AppData\Local\OpenGrind\models\silero\silero_vad.onnx.part' is denied.");
        Assert.DoesNotContain("Users", text);
        Assert.DoesNotContain("Jane", text);
        Assert.DoesNotContain("AppData", text);
        Assert.Contains("silero_vad.onnx.part", text);
        Assert.EndsWith("is denied.", text);
    }

    [Fact]
    public void MessagesArePlainWords()
    {
        foreach (var kind in Enum.GetValues<DownloadFailureKind>())
        {
            var problem = new DownloadProblem(kind, "The file couldn't be saved in the folder “models”.");
            Assert.DoesNotContain("models", problem.Message);
            Assert.EndsWith(".", problem.Message);
        }
    }
}

/// The voice download carries on at the next launch only on a person's own launch.
public class VoiceDownloadResumeTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "og-voice-" + Guid.NewGuid());

    public VoiceDownloadResumeTests() => Directory.CreateDirectory(folder);

    public void Dispose()
    {
        try { Directory.Delete(folder, true); } catch { }
    }

    [Fact]
    public void NoTestTourDemoOrDataRootLaunchResumes()
    {
        var launches = new[]
        {
            new[] { "--data-root=" + folder }, ["--demo", "--data-root=" + folder], ["--tour=/tmp/tour.json"], ["--shell-tour"],
            ["--snapshots=" + folder], ["--no-credential-store", "--data-root=" + folder],
        };
        foreach (var arguments in launches)
        {
            var options = LaunchOptions.Parse(arguments);
            Assert.False(options.ResumesDownloads, string.Join(" ", arguments));
        }
        // A person's own launch would, but never inside a test run.
        Assert.True(LaunchOptions.IsTestProcess);
    }

    [Fact]
    public void ResumeForgetsWhatTodaysSettingsDontNeedAndWhatKeepsFailing()
    {
        var defaults = LocalDefaults.Load(folder);
        using var downloads = new SpeechDownloads(new WindowsSpeechStack(new AudioPaths(folder)), defaults);

        // Asked at an earlier launch, then Settings → Voice moved away from it: nothing resumes.
        defaults.Set(SpeechDownloads.AskedDefaultsKey, "kokoro");
        Assert.False(downloads.ResumeIfAsked([Model.PocketTTS]));
        Assert.Empty(SpeechDownloads.AskedModels(defaults));

        // Failed to resume twice in a row, not for being offline: it stops resuming.
        defaults.Set(SpeechDownloads.AskedDefaultsKey, "vocabularyBoost");
        defaults.Set(SpeechDownloads.ResumeFailuresKey, $"vocabularyBoost:{SpeechDownloads.ResumeGiveUp}");
        Assert.False(downloads.ResumeIfAsked([Model.VocabularyBoost]));
        Assert.Empty(SpeechDownloads.AskedModels(defaults));
        Assert.IsType<SpeechDownloads.VoiceState.Idle>(downloads.Voice);

        // Settings changed while asked: the unneeded one is forgotten, the needed one kept.
        defaults.Set(SpeechDownloads.AskedDefaultsKey, "kokoro,vocabularyBoost");
        downloads.ForgetAsked([Model.VocabularyBoost]);
        Assert.Equal([Model.VocabularyBoost], SpeechDownloads.AskedModels(defaults));
    }

    [Fact]
    public void AskedModelsAreRememberedByTheirRawNames()
    {
        var defaults = LocalDefaults.Load(folder);
        defaults.Set(SpeechDownloads.AskedDefaultsKey, "vad,streamingASR,notAModel");
        Assert.Equal([Model.Vad, Model.StreamingASR], SpeechDownloads.AskedModels(defaults));
        Assert.Equal(new Dictionary<string, int> { ["batchASR"] = 2 }, SpeechDownloads.ResumeFailures(Failing("batchASR:2")));
    }

    private LocalDefaults Failing(string text)
    {
        var defaults = LocalDefaults.Load(folder);
        defaults.Set(SpeechDownloads.ResumeFailuresKey, text);
        return defaults;
    }
}

/// The voice download itself, against a fake server, on one thread as the window has: one model after another, a stop that says why, Retry, and the
/// next launch's resume.
public class VoiceDownloadRunTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "og-voice-run-" + Guid.NewGuid());

    public void Dispose()
    {
        try { Directory.Delete(folder, true); } catch { }
    }

    private sealed class Server(Dictionary<string, byte[]> files) : HttpMessageHandler
    {
        public bool Offline { get; set; }
        public HashSet<string> Broken { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (Offline) throw new HttpRequestException("no route to host");
            var name = request.RequestUri!.AbsolutePath.TrimStart('/');
            if (Broken.Contains(name)) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(files[name]) });
        }
    }

    /// A thread with a synchronization context, as the window's: what a model does after an `await` comes back to it.
    private sealed class WindowThread : SynchronizationContext, IDisposable
    {
        private readonly BlockingCollection<(SendOrPostCallback Work, object? State)> queue = [];

        public WindowThread()
        {
            new Thread(() =>
            {
                SetSynchronizationContext(this);
                foreach (var (work, state) in queue.GetConsumingEnumerable()) work(state);
            }) { IsBackground = true }.Start();
        }

        public override void Post(SendOrPostCallback d, object? state)
        {
            // What still arrives once the window has closed has nowhere to go.
            try { queue.Add((d, state)); } catch (InvalidOperationException) { }
        }

        public void Post(Action work) => Post(_ => work(), null);
        public void Dispose() => queue.CompleteAdding();

        public Task Run(Func<Task> body)
        {
            var done = new TaskCompletionSource();
            Post(async _ =>
            {
                try { await body(); done.SetResult(); }
                catch (Exception error) { done.SetException(error); }
            }, null);
            return done.Task;
        }
    }

    private static byte[] Bytes(int count, int seed)
    {
        var bytes = new byte[count];
        new Random(seed).NextBytes(bytes);
        return bytes;
    }

    private static ModelFile File(string name, byte[] content) =>
        new("set", name, "http://models.test/" + name, content.Length, Convert.ToHexStringLower(SHA256.HashData(content)));

    /// A stack whose Vad and StreamingASR are two small files on the fake server, and the other models' files are not there at all.
    private (SpeechDownloads Downloads, Server Server, LocalDefaults Defaults) Make(WindowThread window)
    {
        var vad = Bytes(40_000, 1);
        var streaming = Bytes(60_000, 2);
        var server = new Server(new() { ["vad.onnx"] = vad, ["streaming.onnx"] = streaming });
        var manager = new SpeechModelManager(Path.Combine(folder, "models"), new HttpClient(server), model => model switch
        {
            Model.Vad => [File("vad.onnx", vad)],
            Model.StreamingASR => [File("streaming.onnx", streaming)],
            _ => null,
        });
        var defaults = LocalDefaults.Load(folder);
        var downloads = new SpeechDownloads(new WindowsSpeechStack(new AudioPaths(folder), manager), defaults, window.Post) { FinishedLinger = TimeSpan.FromMilliseconds(80) };
        return (downloads, server, defaults);
    }

    private static async Task Until(Func<bool> condition)
    {
        for (var i = 0; i < 200 && !condition(); i++) await Task.Delay(10);
        Assert.True(condition(), "it did not come about");
    }

    [Fact]
    public async Task ModelsDownloadOneAfterAnotherThenItIsFinishedAndThenQuiet()
    {
        using var window = new WindowThread();
        await window.Run(async () =>
        {
            var (downloads, _, defaults) = Make(window);
            using var _ = downloads;
            downloads.DownloadVoice([Model.Vad, Model.StreamingASR]);
            Assert.True(downloads.IsDownloadingVoice);
            Assert.Equal([Model.Vad, Model.StreamingASR], SpeechDownloads.AskedModels(defaults));
            await downloads.VoiceTask!;
            Assert.IsType<SpeechDownloads.VoiceState.Finished>(downloads.Voice);
            Assert.True(downloads.IsDownloaded(Model.Vad) && downloads.IsDownloaded(Model.StreamingASR));
            Assert.Empty(SpeechDownloads.AskedModels(defaults));   // all of it is on disk: nothing is carried on
            await Until(() => downloads.Voice is SpeechDownloads.VoiceState.Idle);
        });
    }

    [Fact]
    public async Task ALostConnectionStopsTheRunAndComesBackWithTheNetwork()
    {
        using var window = new WindowThread();
        await window.Run(async () =>
        {
            var (downloads, server, defaults) = Make(window);
            using var _ = downloads;
            server.Offline = true;
            downloads.DownloadVoice([Model.Vad, Model.StreamingASR]);
            await downloads.VoiceTask!;
            var failed = Assert.IsType<SpeechDownloads.VoiceState.Failed>(downloads.Voice);
            Assert.Equal(DownloadFailureKind.Offline, failed.Problem.Kind);
            Assert.False(downloads.IsDownloaded(Model.StreamingASR), "the next model was not tried: it would fail the same way");
            Assert.Equal([Model.Vad, Model.StreamingASR], SpeechDownloads.AskedModels(defaults));   // the next launch carries on
            Assert.Empty(SpeechDownloads.ResumeFailures(defaults));   // being offline is nobody's fault

            server.Offline = false;
            downloads.RetryVoiceIfOffline();
            await downloads.VoiceTask!;
            Assert.IsType<SpeechDownloads.VoiceState.Finished>(downloads.Voice);
        });
    }

    [Fact]
    public async Task AFailureOtherThanTheConnectionMovesOnAndRetryCarriesOnWithWhatWasLeft()
    {
        using var window = new WindowThread();
        await window.Run(async () =>
        {
            var (downloads, server, _) = Make(window);
            using var _ = downloads;
            server.Broken.Add("vad.onnx");
            downloads.DownloadVoice([Model.Vad, Model.StreamingASR]);
            await downloads.VoiceTask!;
            var failed = Assert.IsType<SpeechDownloads.VoiceState.Failed>(downloads.Voice);
            Assert.Equal(DownloadFailureKind.Server, failed.Problem.Kind);
            Assert.True(downloads.IsDownloaded(Model.StreamingASR), "the run moved on to the next model");
            Assert.False(downloads.IsDownloaded(Model.Vad));
            // The network is no cause for a Retry the program makes by itself.
            downloads.RetryVoiceIfOffline();
            Assert.IsType<SpeechDownloads.VoiceState.Failed>(downloads.Voice);

            server.Broken.Clear();
            downloads.RetryVoice();
            Assert.True(downloads.IsDownloadingVoice);
            await downloads.VoiceTask!;
            Assert.IsType<SpeechDownloads.VoiceState.Finished>(downloads.Voice);
            Assert.True(downloads.IsDownloaded(Model.Vad));
        });
    }

    [Fact]
    public async Task AResumedModelThatKeepsFailingIsGivenUpOn()
    {
        using var window = new WindowThread();
        await window.Run(async () =>
        {
            var (downloads, server, defaults) = Make(window);
            using var _ = downloads;
            server.Broken.Add("vad.onnx");
            for (var launch = 1; launch <= SpeechDownloads.ResumeGiveUp; launch++)
            {
                defaults.Set(SpeechDownloads.AskedDefaultsKey, "vad");
                Assert.True(downloads.ResumeIfAsked([Model.Vad]));
                await downloads.VoiceTask!;
                Assert.Equal(launch, SpeechDownloads.ResumeFailures(defaults)["vad"]);
                downloads.ForgetAsked([]);   // the failed run is dropped, as a new launch starts fresh
            }
            defaults.Set(SpeechDownloads.AskedDefaultsKey, "vad");
            Assert.False(downloads.ResumeIfAsked([Model.Vad]), "twice in a row is enough");
            Assert.Empty(SpeechDownloads.AskedModels(defaults));

            // The person asking now is a fresh start for it.
            server.Broken.Clear();
            downloads.DownloadVoice([Model.Vad]);
            await downloads.VoiceTask!;
            Assert.Empty(SpeechDownloads.ResumeFailures(defaults));
            Assert.True(downloads.IsDownloaded(Model.Vad));
        });
    }

    [Fact]
    public async Task AModelAlreadyOnDiskStartsNothing()
    {
        using var window = new WindowThread();
        await window.Run(async () =>
        {
            var (downloads, _, defaults) = Make(window);
            using var _ = downloads;
            downloads.DownloadVoice([Model.Vad]);
            await downloads.VoiceTask!;
            await Until(() => downloads.Voice is SpeechDownloads.VoiceState.Idle);
            downloads.DownloadVoice([Model.Vad]);
            Assert.IsType<SpeechDownloads.VoiceState.Idle>(downloads.Voice);
            Assert.Empty(SpeechDownloads.AskedModels(defaults));
        });
    }

    [Fact]
    public async Task ASingleModelDownloadShowsItsProgressAndIsNotStartedTwice()
    {
        using var window = new WindowThread();
        await window.Run(async () =>
        {
            var (downloads, _, _) = Make(window);
            using var _ = downloads;
            downloads.Download(Model.Vad);
            downloads.Download(Model.Vad);
            // The file is on disk a moment before the speech stack's status leaves Downloading: under load the test can look in between.
            await Until(() => downloads.IsDownloaded(Model.Vad) && !downloads.IsDownloading(Model.Vad));
            Assert.True(downloads.IsAvailable(Model.Vad));
            Assert.False(downloads.IsAvailable(Model.Kokoro));
        });
    }
}
