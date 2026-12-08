using System.Net;
using System.Security.Cryptography;
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.Speech.Tests;

/// The downloads, against a fake server: progress, the SHA-256 check, carrying on from a partial file, and why a download stopped.
/// Twin in spirit of the Mac's `ModelFilesTests` and `DownloadFailureKindTests`.
public class ModelManagerTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "og-models-" + Guid.NewGuid());

    public void Dispose()
    {
        try { Directory.Delete(folder, true); } catch { }
    }

    private static byte[] Bytes(int count, int seed)
    {
        var bytes = new byte[count];
        new Random(seed).NextBytes(bytes);
        return bytes;
    }

    private static ModelFile File(string name, byte[] content, string? sha = null) =>
        new("silero", name, "http://models.test/" + name, content.Length, sha ?? Convert.ToHexStringLower(SHA256.HashData(content)));

    /// A server that answers from `files`, honouring Range, and counts what it was asked.
    private sealed class FakeServer(Dictionary<string, byte[]> files) : HttpMessageHandler
    {
        public List<(string Path, long? From)> Requests { get; } = [];
        public bool Offline { get; set; }
        public HttpStatusCode? Status { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (Offline) throw new HttpRequestException("no route to host");
            var name = request.RequestUri!.AbsolutePath.TrimStart('/');
            var from = request.Headers.Range?.Ranges.FirstOrDefault()?.From;
            lock (Requests) Requests.Add((name, from));
            if (Status is { } status) return Task.FromResult(new HttpResponseMessage(status));
            if (!files.TryGetValue(name, out var content)) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            var response = new HttpResponseMessage(from is null ? HttpStatusCode.OK : HttpStatusCode.PartialContent)
            {
                Content = new ByteArrayContent(content[(int)(from ?? 0)..]),
            };
            return Task.FromResult(response);
        }
    }

    private SpeechModelManager Manager(FakeServer server, params ModelFile[] list) =>
        new(folder, new HttpClient(server), model => model == ModelManager.Model.Vad ? list : null);

    [Fact]
    public async Task AModelDownloadsWithProgressAndIsThenOnDisk()
    {
        var one = Bytes(300_000, 1);
        var two = Bytes(100_000, 2);
        var server = new FakeServer(new() { ["a.onnx"] = one, ["b.onnx"] = two });
        using var manager = Manager(server, File("a.onnx", one), File("b.onnx", two));
        var seen = new List<ModelManager.Status>();
        manager.StatusChanged += (_, status) => { lock (seen) seen.Add(status); };
        Assert.False(manager.IsDownloaded(ModelManager.Model.Vad));

        await manager.Download(ModelManager.Model.Vad);

        Assert.True(manager.IsDownloaded(ModelManager.Model.Vad));
        Assert.Equal(one, await System.IO.File.ReadAllBytesAsync(Path.Combine(folder, "silero", "a.onnx")));
        Assert.Empty(Directory.GetFiles(folder, "*.part", SearchOption.AllDirectories));
        var fractions = seen.OfType<ModelManager.Status.Downloading>().Select(d => d.Progress).Where(p => p is not null).Select(p => p!.Value).ToList();
        Assert.NotEmpty(fractions);
        Assert.Equal(fractions.Order(), fractions);   // never goes back
        Assert.True(fractions.Last() > 0.99);
        Assert.IsType<ModelManager.Status.Idle>(seen.Last());   // downloaded, not loaded: Idle, as on the Mac
        // Once it is on disk nothing is asked of the server again.
        var asked = server.Requests.Count;
        await manager.Download(ModelManager.Model.Vad);
        Assert.Equal(asked, server.Requests.Count);
    }

    [Fact]
    public async Task AFileThatIsNotTheOneExpectedIsThrownAway()
    {
        var content = Bytes(50_000, 3);
        var server = new FakeServer(new() { ["a.onnx"] = content });
        using var manager = Manager(server, File("a.onnx", content, sha: new string('0', 64)));
        var error = await Assert.ThrowsAsync<DownloadException>(() => manager.Download(ModelManager.Model.Vad));
        Assert.Equal(DownloadFailureKind.Server, error.Kind);
        Assert.Contains("SHA-256", error.Message);
        Assert.False(manager.IsDownloaded(ModelManager.Model.Vad));
        Assert.Empty(Directory.GetFiles(folder, "*", SearchOption.AllDirectories));
        Assert.IsType<ModelManager.Status.Failed>(manager.StatusOf(ModelManager.Model.Vad));
    }

    [Fact]
    public async Task AnInterruptedDownloadCarriesOnFromWhereItStopped()
    {
        var content = Bytes(200_000, 4);
        var server = new FakeServer(new() { ["a.onnx"] = content });
        Directory.CreateDirectory(Path.Combine(folder, "silero"));
        await System.IO.File.WriteAllBytesAsync(Path.Combine(folder, "silero", "a.onnx.part"), content[..80_000]);
        using var manager = Manager(server, File("a.onnx", content));
        await manager.Download(ModelManager.Model.Vad);
        Assert.Equal([("a.onnx", (long?)80_000)], server.Requests);
        Assert.Equal(content, await System.IO.File.ReadAllBytesAsync(Path.Combine(folder, "silero", "a.onnx")));
    }

    [Fact]
    public async Task AFileCutShortIsKeptToCarryOnFrom()
    {
        var content = Bytes(100_000, 5);
        // A server that sends only the first 60 KB, as a dropped connection does.
        var server = new FakeServer(new() { ["a.onnx"] = content[..60_000] });
        using var manager = Manager(server, File("a.onnx", content));
        var error = await Assert.ThrowsAsync<DownloadException>(() => manager.Download(ModelManager.Model.Vad));
        Assert.Equal(DownloadFailureKind.Offline, error.Kind);
        Assert.Equal(60_000, new FileInfo(Path.Combine(folder, "silero", "a.onnx.part")).Length);
        Assert.False(manager.IsDownloaded(ModelManager.Model.Vad));
    }

    [Fact]
    public async Task NoConnectionIsOfflineAndAServerErrorIsAServerError()
    {
        var content = Bytes(10_000, 6);
        var server = new FakeServer(new() { ["a.onnx"] = content }) { Offline = true };
        using var manager = Manager(server, File("a.onnx", content));
        Assert.Equal(DownloadFailureKind.Offline, (await Assert.ThrowsAsync<DownloadException>(() => manager.Download(ModelManager.Model.Vad))).Kind);
        server.Offline = false;
        server.Status = HttpStatusCode.ServiceUnavailable;
        Assert.Equal(DownloadFailureKind.Server, (await Assert.ThrowsAsync<DownloadException>(() => manager.Download(ModelManager.Model.Vad))).Kind);
        server.Status = null;
        await manager.Download(ModelManager.Model.Vad);   // and it works once the server does
        Assert.True(manager.IsDownloaded(ModelManager.Model.Vad));
    }

    [Fact]
    public void ADownloadedFileOfTheWrongSizeIsNotDownloaded()
    {
        var content = Bytes(1_000, 7);
        using var manager = Manager(new FakeServer([]), File("a.onnx", content));
        Directory.CreateDirectory(Path.Combine(folder, "silero"));
        System.IO.File.WriteAllBytes(Path.Combine(folder, "silero", "a.onnx"), content[..999]);
        Assert.False(manager.IsDownloaded(ModelManager.Model.Vad));
        System.IO.File.WriteAllBytes(Path.Combine(folder, "silero", "a.onnx"), content);
        Assert.True(manager.IsDownloaded(ModelManager.Model.Vad));
    }

    [Fact]
    public void ErrorsAreSortedIntoTheKindsAPersonCanActOn()
    {
        Assert.Equal(DownloadFailureKind.Offline, DownloadFailure.Classify(new HttpRequestException("x")));
        Assert.Equal(DownloadFailureKind.Offline, DownloadFailure.Classify(new IOException("outer", new HttpRequestException("x"))));
        Assert.Equal(DownloadFailureKind.Server, DownloadFailure.Classify(new HttpRequestException("x", null, HttpStatusCode.BadGateway)));
        Assert.Equal(DownloadFailureKind.CannotSave, DownloadFailure.Classify(new UnauthorizedAccessException()));
        Assert.Equal(DownloadFailureKind.DiskFull, DownloadFailure.Classify(new IOException("There is not enough space on the disk.", unchecked((int)0x80070070))));
        // A full disk wins over everything else the error says.
        Assert.Equal(DownloadFailureKind.DiskFull, DownloadFailure.Classify(new IOException("x", new UnauthorizedAccessException()) { HResult = unchecked((int)0x80070070) }));
        Assert.Equal(DownloadFailureKind.Other, DownloadFailure.Classify(new InvalidOperationException()));
    }

    [Fact]
    public void EveryModelWindowsHasFilesForIsListedWithItsSizeAndHash()
    {
        foreach (var model in new[] { ModelManager.Model.Vad, ModelManager.Model.StreamingASR, ModelManager.Model.BatchASR, ModelManager.Model.PocketTTS, ModelManager.Model.VoiceEncoder })
        {
            var files = ModelFiles.Files(model);
            Assert.NotNull(files);
            Assert.All(files, f =>
            {
                Assert.Equal(64, f.Sha256.Length);
                Assert.StartsWith("https://", f.Url);
                Assert.True(f.Size > 0);
            });
            // The size the screens show is within a tenth of what is downloaded.
            Assert.InRange(model.ApproximateBytes / (double)ModelFiles.TotalBytes(model), 0.9, 1.1);
        }
        foreach (var model in new[] { ModelManager.Model.BatchASRv3, ModelManager.Model.BatchASRUltra, ModelManager.Model.Kokoro, ModelManager.Model.VocabularyBoost })
            Assert.False(ModelFiles.IsAvailable(model));
    }

    [Fact]
    public async Task ABuiltInVoiceIsFetchedTheFirstTimeItIsChosenAndNeverTwice()
    {
        var content = Bytes(70_000, 5);
        var server = new FakeServer(new() { ["voices/jane.safetensors"] = content });
        ModelFile? Voice(string name) =>
            name == "jane" ? new("pocket", "voices/jane.safetensors", "http://models.test/voices/jane.safetensors", content.Length, Convert.ToHexStringLower(SHA256.HashData(content))) : null;
        using var manager = new SpeechModelManager(folder, new HttpClient(server), _ => null, Voice);
        Assert.False(manager.HasVoiceFile("jane"));

        // Two asks at once are one download.
        await Task.WhenAll(manager.EnsureVoice("jane"), manager.EnsureVoice("jane"));
        Assert.True(manager.HasVoiceFile("jane"));
        Assert.Equal(content, await System.IO.File.ReadAllBytesAsync(Path.Combine(folder, "pocket", "voices", "jane.safetensors")));
        Assert.Single(server.Requests);
        await manager.EnsureVoice("jane");
        Assert.Single(server.Requests);

        // A voice this build doesn't offer is refused, not guessed at.
        var error = await Assert.ThrowsAsync<DownloadException>(() => manager.EnsureVoice("marius"));
        Assert.Contains("marius", error.Message);
    }

    [Fact]
    public async Task ABuiltInVoiceThatCannotBeFetchedSaysWhy()
    {
        var server = new FakeServer([]) { Offline = true };
        ModelFile? Voice(string name) => new("pocket", "voices/eve.safetensors", "http://models.test/voices/eve.safetensors", 1_000, new string('0', 64));
        using var manager = new SpeechModelManager(folder, new HttpClient(server), _ => null, Voice);
        var error = await Assert.ThrowsAsync<DownloadException>(() => manager.EnsureVoice("eve"));
        Assert.Equal(DownloadFailureKind.Offline, error.Kind);
        Assert.False(manager.HasVoiceFile("eve"));
    }

    [Fact]
    public void EveryVoiceTheAppOffersHasAPinnedFileAndTheDefaultComesWithTheModel()
    {
        // The Mac's `PocketVoices.all`, 16 voices; a retired or unknown name speaks with the default.
        string[] offered = ["michael", "eve", "jane", "alba", "bill_boerst", "caro_davy", "peter_yearsley", "stuart_bell", "anna", "azelma", "charles", "eponine", "fantine", "george", "paul", "vera"];
        foreach (var name in offered)
        {
            var file = ModelFiles.VoiceFile(name);
            Assert.NotNull(file);
            Assert.Equal(64, file.Sha256.Length);
            Assert.EndsWith($"/{name}.safetensors", file.Url);
            Assert.Equal(Path.Combine("pocket", "voices", name + ".safetensors"), file.RelativePath);
        }
        Assert.Null(ModelFiles.VoiceFile("sulafat"));
        Assert.Equal(PocketTtsEngine.DefaultVoice, ((PocketTtsEngine.Voice.BuiltIn)PocketTtsEngine.Named("sulafat")).Name);
        Assert.Null(ModelFiles.VoiceFile("jean"));   // its corpus is non-commercial only: not offered, not pinned
        Assert.Equal(PocketTtsEngine.DefaultVoice, ((PocketTtsEngine.Voice.BuiltIn)PocketTtsEngine.Named("jean")).Name);
        Assert.Equal("paul", ((PocketTtsEngine.Voice.BuiltIn)PocketTtsEngine.Named("paul")).Name);
        Assert.Contains(ModelFiles.Files(ModelManager.Model.PocketTTS)!, f => f.Name == "voices/michael.safetensors");
    }

    [Fact]
    public void ASafetensorsFileReadsBackItsTensorsAndRefusesOneThatPointsOutsideItself()
    {
        var file = Path.Combine(folder, "voice.safetensors");
        Directory.CreateDirectory(folder);
        static byte[] Make(string header, byte[] data)
        {
            var h = System.Text.Encoding.UTF8.GetBytes(header);
            return [.. BitConverter.GetBytes((ulong)h.Length), .. h, .. data];
        }
        var floats = new byte[8];
        BitConverter.GetBytes(1.5f).CopyTo(floats, 0);
        BitConverter.GetBytes(-2f).CopyTo(floats, 4);
        var data = floats.Concat(BitConverter.GetBytes(125L)).ToArray();
        System.IO.File.WriteAllBytes(file, Make("{\"a/cache\":{\"dtype\":\"F32\",\"shape\":[1,2],\"data_offsets\":[0,8]},\"a/offset\":{\"dtype\":\"I64\",\"shape\":[1],\"data_offsets\":[8,16]}}", data));
        var tensors = SafeTensors.Read(file);
        Assert.Equal([1.5f, -2f], tensors["a/cache"].ToFloats());
        Assert.Equal([1L, 2L], tensors["a/cache"].Shape);
        Assert.Equal([125L], tensors["a/offset"].ToLongs());

        System.IO.File.WriteAllBytes(file, Make("{\"a\":{\"dtype\":\"F32\",\"shape\":[4],\"data_offsets\":[0,16]}}", floats));
        Assert.Throws<InvalidDataException>(() => SafeTensors.Read(file));
    }

    [Fact]
    public async Task TheStackChoosesTheRecogniserThatIsOnDiskAndSaysNoWhenNoneIs()
    {
        using var stack = new WindowsSpeechStack(new AudioPaths(folder));
        var choice = await stack.Recognizer(new RecognitionSettings());
        Assert.Null(choice.Recognizer);
        Assert.Equal([ModelManager.Model.Vad, ModelManager.Model.BatchASR], stack.MissingRequiredModels(Core.IOMode.Voice));
        Assert.False(stack.IsAvailable(ModelManager.Model.Kokoro));
        var voice = await stack.Voice(new VoiceSettings());
        // Pocket isn't downloaded: the system voice, with the reason and the model to offer.
        Assert.True(voice.IsFallback);
        Assert.Equal(ModelManager.Model.PocketTTS, voice.MissingModel);
        Assert.Equal("system", voice.Engine.EngineID);
    }

    // Hosted files: the files host serves them in parts, the pinned upstream address is the fallback.

    private const string Host = "http://files.test";

    /// `content` cut into parts of `size` bytes, as formats/models.json lists them, and a file whose Url is the upstream address.
    private static (ModelFile File, Dictionary<string, byte[]> Served) Hosted(string name, byte[] content, int size, string? partHash = null)
    {
        var served = new Dictionary<string, byte[]>();
        var parts = new List<ModelPart>();
        for (var at = 0; at < content.Length; at += size)
        {
            var piece = content[at..Math.Min(content.Length, at + size)];
            var hash = Convert.ToHexStringLower(SHA256.HashData(piece))[..32];
            served["m/" + hash] = piece;
            parts.Add(new ModelPart($"{Host}/m/{partHash ?? hash}", piece.Length, hash));
        }
        var file = new ModelFile("silero", name, "http://upstream.test/" + name, content.Length, Convert.ToHexStringLower(SHA256.HashData(content)), parts);
        return (file, served);
    }

    [Fact]
    public async Task AHostedFileComesFromTheFilesHostPartByPartAndNeverFromUpstream()
    {
        var content = Bytes(250_000, 11);
        var (file, served) = Hosted("a.onnx", content, 100_000);
        served["a.onnx"] = content;   // upstream has it too; it must not be asked
        var server = new FakeServer(served);
        using var manager = Manager(server, file);
        var seen = new List<ModelManager.Status>();
        manager.StatusChanged += (_, status) => { lock (seen) seen.Add(status); };

        await manager.Download(ModelManager.Model.Vad);

        Assert.Equal(content, await System.IO.File.ReadAllBytesAsync(Path.Combine(folder, "silero", "a.onnx")));
        Assert.Equal(3, server.Requests.Count);
        Assert.All(server.Requests, r => Assert.StartsWith("m/", r.Path));
        var fractions = seen.OfType<ModelManager.Status.Downloading>().Select(d => d.Progress).Where(p => p is not null).Select(p => p!.Value).ToList();
        Assert.Equal(fractions.Order(), fractions);
        Assert.True(fractions.Last() > 0.99);
        Assert.Empty(Directory.GetFiles(folder, "*.part", SearchOption.AllDirectories));
    }

    [Fact]
    public async Task AHostedFileCarriesOnFromTheLastPartThatWasChecked()
    {
        var content = Bytes(250_000, 12);
        var (file, served) = Hosted("a.onnx", content, 100_000);
        var server = new FakeServer(served);
        Directory.CreateDirectory(Path.Combine(folder, "silero"));
        // One whole part and half of the next were saved before the quit.
        await System.IO.File.WriteAllBytesAsync(Path.Combine(folder, "silero", "a.onnx.part"), content[..150_000]);
        using var manager = Manager(server, file);

        await manager.Download(ModelManager.Model.Vad);

        Assert.Equal(content, await System.IO.File.ReadAllBytesAsync(Path.Combine(folder, "silero", "a.onnx")));
        Assert.Equal(2, server.Requests.Count);   // the second and third parts, in full
        Assert.Equal(file.Parts![1].Url.Replace(Host + "/", ""), server.Requests[0].Path);
    }

    [Fact]
    public async Task WhenTheFilesHostFailsTheUpstreamAddressCarriesOnFromTheCheckedParts()
    {
        var content = Bytes(250_000, 13);
        var (file, served) = Hosted("a.onnx", content, 100_000);
        served.Remove(file.Parts![2].Url.Replace(Host + "/", ""));   // the last part is gone from our host
        served["a.onnx"] = content;
        var server = new FakeServer(served);
        using var manager = Manager(server, file);

        await manager.Download(ModelManager.Model.Vad);

        Assert.Equal(content, await System.IO.File.ReadAllBytesAsync(Path.Combine(folder, "silero", "a.onnx")));
        Assert.Equal(("a.onnx", (long?)200_000), server.Requests.Last());   // from the end of the second part, not from the start
    }

    [Fact]
    public async Task APartThatIsNotTheOneNamedIsRefusedAndTheUpstreamFileIsUsed()
    {
        var content = Bytes(150_000, 14);
        var (file, served) = Hosted("a.onnx", content, 100_000);
        var wrong = Bytes(100_000, 99);
        served[file.Parts![0].Url.Replace(Host + "/", "")] = wrong;   // same length, other bytes
        served["a.onnx"] = content;
        using var manager = Manager(new FakeServer(served), file);

        await manager.Download(ModelManager.Model.Vad);

        Assert.Equal(content, await System.IO.File.ReadAllBytesAsync(Path.Combine(folder, "silero", "a.onnx")));
    }

    [Fact]
    public async Task WhenBothAddressesFailTheErrorIsTheDownloadsAndTheCheckedPartsAreKept()
    {
        var content = Bytes(250_000, 15);
        var (file, served) = Hosted("a.onnx", content, 100_000);
        served.Remove(file.Parts![1].Url.Replace(Host + "/", ""));
        using var manager = Manager(new FakeServer(served), file);

        var error = await Assert.ThrowsAsync<DownloadException>(() => manager.Download(ModelManager.Model.Vad));

        Assert.Equal(DownloadFailureKind.Server, error.Kind);
        Assert.Equal(100_000, new FileInfo(Path.Combine(folder, "silero", "a.onnx.part")).Length);
    }

    [Fact]
    public async Task AFileWhoseWholeHashIsWrongIsThrownAwayEvenWhenEveryPartIsRight()
    {
        var content = Bytes(150_000, 16);
        var (file, served) = Hosted("a.onnx", content, 100_000);
        using var manager = Manager(new FakeServer(served), file with { Sha256 = new string('0', 64) });

        var error = await Assert.ThrowsAsync<DownloadException>(() => manager.Download(ModelManager.Model.Vad));

        Assert.Contains("SHA-256", error.Message);
        Assert.Empty(Directory.GetFiles(folder, "*", SearchOption.AllDirectories));
    }

    [Fact]
    public void TheBundledManifestPointsEveryFileWeMayHostAtOurHostAndTheRestAtUpstream()
    {
        var all = new[] { ModelManager.Model.Vad, ModelManager.Model.StreamingASR, ModelManager.Model.BatchASR, ModelManager.Model.PocketTTS, ModelManager.Model.VoiceEncoder }
            .SelectMany(m => ModelFiles.Files(m)!)
            .Concat(new[] { "michael", "eve", "jane", "alba", "bill_boerst", "caro_davy", "peter_yearsley", "stuart_bell", "anna", "azelma", "charles", "eponine", "fantine", "george", "paul", "vera" }
                .Select(v => ModelFiles.VoiceFile(v)!));
        foreach (var file in all)
        {
            Assert.StartsWith("https://", file.Url);
            Assert.NotNull(file.Parts);
            Assert.Equal(file.Size, file.Parts.Sum(p => p.Bytes));
            Assert.All(file.Parts, p =>
            {
                Assert.InRange(p.Bytes, 1, 25 * 1024 * 1024);   // the hosting limit for one file
                Assert.Equal($"{ServerFile.DefaultBaseURL.ToString().TrimEnd('/')}/m/{p.Hash}", p.Url);
                Assert.Equal(32, p.Hash.Length);
            });
        }
    }

    [Fact]
    public async Task TheStreamingRecogniserComesWithNvidiasNoticeAndNoOtherModelDoes()
    {
        var content = Bytes(20_000, 21);
        var server = new FakeServer(new() { ["a.onnx"] = content, ["b.onnx"] = content });
        using var manager = new SpeechModelManager(folder, new HttpClient(server), model => model switch
        {
            ModelManager.Model.Vad => [File("a.onnx", content)],
            ModelManager.Model.StreamingASR => [File("b.onnx", content)],
            _ => null,
        });
        await manager.Download(ModelManager.Model.Vad);
        Assert.False(System.IO.File.Exists(Path.Combine(folder, "eou", ModelNotices.FileName)));
        await manager.Download(ModelManager.Model.StreamingASR);
        var text = await System.IO.File.ReadAllTextAsync(Path.Combine(folder, "eou", ModelNotices.FileName));
        Assert.StartsWith(ModelNotices.NvidiaNotice, text);
        Assert.Contains("NVIDIA Open Model License Agreement", text);
    }
}
