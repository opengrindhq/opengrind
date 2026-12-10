using System.Net.Sockets;
using Avalonia.Input;
using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class PlatformServicesTests : IDisposable
{
    private readonly string tempDir;

    public PlatformServicesTests()
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-linux-plat-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { Directory.Delete(tempDir, recursive: true); } catch { }
    }

    // ── SingleWindow ──────────────────────────────────────────────────────────

    [Fact]
    public void SingleWindow_SocketPath_IsShortDeterministicAndCaseSensitive()
    {
        var a = SingleWindow.SocketPath(Path.Combine(tempDir, "RootA"));
        var aAgain = SingleWindow.SocketPath(Path.Combine(tempDir, "RootA") + "/");
        var lower = SingleWindow.SocketPath(Path.Combine(tempDir, "roota"));

        Assert.Equal(a, aAgain);
        Assert.NotEqual(a, lower);
        Assert.True(a.Length < 100, $"Unix socket path too long ({a.Length} bytes): {a}");
        Assert.EndsWith(".sock", a, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SingleWindow_SecondInstanceHandsOffAndActivatesFirst()
    {
        var root = Path.Combine(tempDir, "instance-test");
        Directory.CreateDirectory(root);
        var activated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var (firstHandedOff, firstLock) = await SingleWindow.TryHandOff(root, () => activated.TrySetResult());
        Assert.False(firstHandedOff);
        Assert.NotNull(firstLock);

        try
        {
            var (secondHandedOff, secondLock) = await SingleWindow.TryHandOff(root);
            Assert.True(secondHandedOff);
            Assert.Null(secondLock);

            var winner = await Task.WhenAny(activated.Task, Task.Delay(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken));
            Assert.Same(activated.Task, winner);
        }
        finally
        {
            firstLock!.Dispose();
        }

        // After the first instance exits cleanly, a fresh launch takes ownership again.
        var (thirdHandedOff, thirdLock) = await SingleWindow.TryHandOff(root);
        try
        {
            Assert.False(thirdHandedOff);
            Assert.NotNull(thirdLock);
        }
        finally
        {
            thirdLock?.Dispose();
        }
    }

    [Fact]
    public async Task SingleWindow_ReplacesStaleSocketFile()
    {
        var root = Path.Combine(tempDir, "stale-socket");
        Directory.CreateDirectory(root);
        var socketPath = SingleWindow.SocketPath(root);
        Directory.CreateDirectory(Path.GetDirectoryName(socketPath)!);

        // Leave a stale dead file at socketPath (simulating a SIGKILL'd process that never unlinked its socket).
        await File.WriteAllTextAsync(socketPath, string.Empty, TestContext.Current.CancellationToken);
        Assert.True(Path.Exists(socketPath));

        var (handedOff, handle) = await SingleWindow.TryHandOff(root);
        try
        {
            Assert.False(handedOff);
            Assert.NotNull(handle);
            // A second launch can now hand off to the newly bound live socket.
            var (secondHandedOff, secondHandle) = await SingleWindow.TryHandOff(root);
            Assert.True(secondHandedOff);
            Assert.Null(secondHandle);
        }
        finally
        {
            handle?.Dispose();
        }
    }

    // ── CredentialStore ───────────────────────────────────────────────────────

    [Fact]
    public void FileSecretStore_RoundTripsAndEnforcesMode0600()
    {
        var file = Path.Combine(tempDir, "sub", ".secrets");
        var store = new FileSecretStore(file);

        Assert.Null(store.Read("opengrind.api", "anthropic"));

        store.Write("sk-ant-test-1234", "opengrind.api", "anthropic");
        store.Write("sk-openai-5678", "opengrind.api", "openai");

        Assert.Equal("sk-ant-test-1234", store.Read("opengrind.api", "anthropic"));
        Assert.Equal("sk-openai-5678", store.Read("opengrind.api", "openai"));

        if (!OperatingSystem.IsWindows())
        {
            var fileMode = File.GetUnixFileMode(file);
            Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, fileMode);

            var dirMode = File.GetUnixFileMode(Path.GetDirectoryName(file)!);
            Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute, dirMode);
        }

        // Overwrite existing secret
        store.Write("sk-ant-rotated-9999", "opengrind.api", "anthropic");
        Assert.Equal("sk-ant-rotated-9999", store.Read("opengrind.api", "anthropic"));

        // Delete existing and missing
        store.Delete("opengrind.api", "anthropic");
        Assert.Null(store.Read("opengrind.api", "anthropic"));
        Assert.Equal("sk-openai-5678", store.Read("opengrind.api", "openai"));
        store.Delete("opengrind.api", "never-existed");
    }

    [Fact]
    public void CredentialManagerBackends_RoundTripApiKeyAndAccount()
    {
        var file = Path.Combine(tempDir, "cred-backend", ".secrets");
        var backend = new CredentialManagerSecretBackend(new FileSecretStore(file));
        var keys = new APIKeyStore(backend, new Dictionary<string, string>());

        keys.SetKey("sk-ant-linux-key-abcdef", APIKeyAccount.Anthropic);
        Assert.True(keys.HasKey(APIKeyAccount.Anthropic));
        Assert.Equal("sk-ant-linux-key-abcdef", keys.Key(APIKeyAccount.Anthropic));

        keys.DeleteKey(APIKeyAccount.Anthropic);
        Assert.False(keys.HasKey(APIKeyAccount.Anthropic));

        var accountStore = new CredentialManagerAccountStore(new FileSecretStore(file));
        Assert.Null(accountStore.Load());
        var account = new CommunityClient.Account("sess_token_linux", "octocat", "2025-01-01", canPost: true);
        accountStore.Save(account);
        var loaded = accountStore.Load();
        Assert.NotNull(loaded);
        Assert.Equal("sess_token_linux", loaded!.Session);
        Assert.Equal("octocat", loaded.Login);
        Assert.True(loaded.CanPost);

        accountStore.Delete();
        Assert.Null(accountStore.Load());
    }

    // ── GraphicsAdapter ───────────────────────────────────────────────────────

    [Theory]
    [InlineData("llvmpipe (LLVM 18.1.3, 256 bits)", null, null, true, true)]
    [InlineData("softpipe", null, null, true, true)]
    [InlineData("swrast", null, null, true, true)]
    [InlineData("Google SwiftShader", null, null, true, true)]
    [InlineData("AMD Radeon RX 7800 XT", "1", null, true, true)]
    [InlineData("AMD Radeon RX 7800 XT", null, "llvmpipe", true, true)]
    [InlineData(null, null, null, false, true)]
    [InlineData("AMD Radeon RX 7800 XT", null, null, true, false)]
    [InlineData("Mesa Intel(R) Iris(R) Xe Graphics", "0", null, true, false)]
    [InlineData("NVIDIA GeForce RTX 4070", null, null, true, false)]
    public void GraphicsAdapter_ClassifiesSoftwareRenderers(
        string? renderer, string? libglSoftware, string? galliumDriver, bool hasGpuNode, bool expectedSoftware)
    {
        Assert.Equal(expectedSoftware, GraphicsAdapter.IsSoftwareRenderer(renderer, libglSoftware, galliumDriver, hasGpuNode));
    }

    [Fact]
    public void GraphicsAdapter_DrawsInSoftware_DoesNotThrow()
    {
        _ = GraphicsAdapter.DrawsInSoftware();
    }

    // ── OutputRoutes & SystemVoiceEngine & VoiceCatalog ───────────────────────

    [Fact]
    public void OutputRoutes_CurrentAndMonitor_WorkSafelyHeadless()
    {
        var route = OutputRoutes.Current();
        Assert.True(Enum.IsDefined(route));
        using var sub = OutputRoutes.Monitor(_ => { });
        Assert.NotNull(sub);

        var watcher = new OutputRouteWatcher();
        watcher.Start();
        Assert.True(Enum.IsDefined(watcher.Route));
        watcher.Stop();
    }

    [Fact]
    public async Task SystemVoiceEngine_Synthesizes24kHzAudio()
    {
        var engine = new SystemVoiceEngine(null);
        Assert.Equal("system", engine.EngineID);
        Assert.Equal(24_000, engine.SampleRate);
        await engine.Prepare();

        var totalSamples = 0;
        await foreach (var chunk in engine.Synthesize("Hello from Linux.", TestContext.Current.CancellationToken))
            totalSamples += chunk.Length;
        Assert.True(totalSamples > 0, "Expected synthesized samples from Linux SystemVoiceEngine");
    }

    [Fact]
    public void VoiceCatalog_ListsPocketAndSystemVoices()
    {
        var clones = new[] { new ClonedVoice(Guid.NewGuid(), "Sam Clone", seconds: 8.5) };
        var pocket = VoiceCatalog.Options(VoiceEngine.Pocket, clones);
        Assert.Null(pocket[0].Id);
        Assert.Equal("Michael", pocket[0].Name);
        Assert.Contains(pocket, o => o.IsClone && o.Name == "Sam Clone" && o.Group == "Your voices");

        var system = VoiceCatalog.Options(VoiceEngine.System);
        Assert.Null(system[0].Id);
        Assert.Equal("Best installed voice", system[0].Name);
    }

    // ── DesktopSettings & DoubleClick ─────────────────────────────────────────

    [Theory]
    [InlineData("(<uint32 1>,)", DesktopColorScheme.Dark)]
    [InlineData("(<uint32 2>,)", DesktopColorScheme.Light)]
    [InlineData("(<uint32 0>,)", DesktopColorScheme.NoPreference)]
    [InlineData("variant uint32 1", DesktopColorScheme.Dark)]
    [InlineData("variant uint32 2", DesktopColorScheme.Light)]
    [InlineData("", DesktopColorScheme.NoPreference)]
    public void DesktopSettings_ParsesPortalColorScheme(string raw, DesktopColorScheme expected)
    {
        Assert.Equal(expected, DesktopSettings.ParsePortalColorScheme(raw));
    }

    [Theory]
    [InlineData("[Settings]\ngtk-enable-animations=0\n", false)]
    [InlineData("[Settings]\ngtk-enable-animations = false\n", false)]
    [InlineData("[Settings]\ngtk-enable-animations=1\n", true)]
    [InlineData("[Settings]\ngtk-enable-animations=true\n", true)]
    [InlineData("[Settings]\ngtk-theme-name=Adwaita\n", true)]
    public void DesktopSettings_ParsesGtkEnableAnimations(string ini, bool expected)
    {
        Assert.Equal(expected, DesktopSettings.ParseGtkEnableAnimations(ini));
    }

    [Theory]
    [InlineData("[Settings]\ngtk-double-click-time=350\n", 350)]
    [InlineData("[Settings]\ngtk-double-click-time=50\n", 200)]
    [InlineData("[Settings]\ngtk-double-click-time=5000\n", 1000)]
    [InlineData("[Settings]\n", 400)]
    public void DoubleClick_ParsesAndClampsGtkSetting(string ini, long expected)
    {
        Assert.Equal(expected, DoubleClick.ParseGtkDoubleClickTime(ini));
    }

    // ── Observable, WhileShown, Motion, WebKeysAndMenus, PackageUpdates ───────

    private sealed class CounterModel : Observable
    {
        private int count;
        public int Count { get => count; set => Set(ref count, value); }
    }

    [Fact]
    public void ObservableAndWhileShown_SubscribeAndUnsubscribeCleanly()
    {
        var model = new CounterModel();
        var notifications = 0;
        var watcher = new WhileShown(model, (_, _) => notifications++);

        model.Count = 1;
        Assert.Equal(0, notifications);

        watcher.Shown();
        watcher.Shown(); // idempotent
        model.Count = 2;
        model.Count = 2; // same value -> no event
        Assert.Equal(1, notifications);

        watcher.Hidden();
        watcher.Hidden(); // idempotent
        model.Count = 3;
        Assert.Equal(1, notifications);
    }

    [Fact]
    public void Motion_ReducedTogglesEnabledAndFiresChanged()
    {
        var original = Motion.Reduced;
        var changes = 0;
        void OnChanged() => changes++;
        Motion.Changed += OnChanged;
        try
        {
            Motion.SetReduced(true);
            Assert.False(Motion.Enabled);
            var afterTrue = changes;
            Motion.SetReduced(true); // idempotent
            Assert.Equal(afterTrue, changes);
            Motion.SetReduced(false);
            Assert.Equal(afterTrue + 1, changes);
        }
        finally
        {
            Motion.Changed -= OnChanged;
            Motion.SetReduced(original);
        }
    }

    [Fact]
    public void WebKeysAndMenus_ParsesEveryRoomKeyAndFiltersMenu()
    {
        foreach (var name in RoomKeys.Names)
        {
            var parsed = RoomKeys.Parse(name);
            Assert.NotNull(parsed);
            Assert.NotEqual(Key.None, parsed!.Value.Key);
        }
        Assert.Contains("opengrindRoomKey", RoomKeys.Script, StringComparison.Ordinal);

        var menu = new string?[] { null, "back", "cut", null, null, "reload", "copy", "inspectElement", null };
        var keptPage = WebMenu.Keep(menu, editor: false);
        Assert.Equal([2, 3, 6], keptPage);

        var keptEditor = WebMenu.Keep(new string?[] { "back", "cut", "paste", "customItem", "selectAll" }, editor: true);
        Assert.Equal([1, 2, 4], keptEditor);
    }

    [Fact]
    public void PackageUpdates_DetectsPackagedAppImageVsDevBuild()
    {
        Assert.Null(PackageUpdates.FactsFromEnvironment(null, null));
        var appImage = PackageUpdates.FactsFromEnvironment("/home/user/OpenGrind.AppImage", null);
        Assert.NotNull(appImage);
        Assert.False(appImage!.FromStore);
        Assert.Equal("a development build", SparkleUpdater.Refusal(null, "https://example.invalid/update.json"));
        Assert.Null(SparkleUpdater.Refusal(appImage, "https://example.invalid/update.json"));
    }

    [Fact]
    public void MicrophoneLevelMeter_AndDemoVoiceRecorder_WorkOnLinux()
    {
        var silence = new float[160];
        Assert.Equal(0f, MicrophoneLevelMeter.Rms(silence));
        Assert.Equal(0.0, MicrophoneLevelMeter.NormalizedLevel(0f));

        var loud = Enumerable.Repeat(0.5f, 160).ToArray();
        Assert.True(MicrophoneLevelMeter.NormalizedLevel(MicrophoneLevelMeter.Rms(loud)) > 0.8);
        Assert.Equal(0.8, MicrophoneLevelMeter.Smoothed(1.0, 0.0), precision: 5);

        var recorder = new VoiceRecorder(VoiceRecorder.Environment.Demo);
        Assert.Equal(VoiceRecorder.PhaseType.Idle, recorder.Phase);
        recorder.Discard();
    }
}
