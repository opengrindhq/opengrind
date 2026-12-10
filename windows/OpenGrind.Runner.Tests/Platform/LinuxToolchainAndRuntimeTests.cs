using System.Formats.Tar;
using System.IO.Compression;
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Runner.Tests;

public class LinuxToolchainAndRuntimeTests
{
    private static void RequireLinux()
    {
        if (!OperatingSystem.IsLinux()) Assert.Skip("Linux toolchain and runtime tests run on Linux only");
    }

    [Fact]
    public void LinuxCandidatesSplitsColonPath()
    {
        RequireLinux();
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-linux-path-{Guid.NewGuid():N}");
        var first = Path.Combine(root, "first");
        var second = Path.Combine(root, "second");
        try
        {
            Directory.CreateDirectory(first);
            Directory.CreateDirectory(second);
            File.WriteAllText(Path.Combine(first, "og-fake-bin"), "#!/bin/sh\n");
            File.WriteAllText(Path.Combine(second, "og-fake-bin"), "#!/bin/sh\n");
            var found = ToolchainLocator.Candidates("og-fake-bin", new Dictionary<string, string> { ["PATH"] = $"{first}:{second}:{Path.Combine(root, "missing")}" }).ToList();
            Assert.Equal([Path.Combine(first, "og-fake-bin"), Path.Combine(second, "og-fake-bin")], found);
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { }
        }
    }

    [Fact]
    public void RuntimePinsExposePythonNodeJavaButNotCppOnLinux()
    {
        RequireLinux();
        foreach (var set in new[] { RuntimePins.LinuxX64, RuntimePins.LinuxArm64 })
        {
            Assert.Contains(set, p => p.Language == CodeLanguage.Python);
            Assert.Contains(set, p => p.Language == CodeLanguage.JavaScript);
            Assert.Contains(set, p => p.Language == CodeLanguage.Java);
            Assert.DoesNotContain(set, p => p.Language == CodeLanguage.Cpp);
            foreach (var pin in set)
            {
                Assert.Equal(64, pin.Sha256.Length);
                Assert.True(pin.Sha256.All(c => char.IsAsciiHexDigitLower(c)), $"non-hex sha256: {pin.Sha256}");
                Assert.True(pin.Bytes > 1_000_000);
                Assert.StartsWith("https://", pin.Url);
            }
        }
        Assert.NotNull(RuntimePins.For(CodeLanguage.Python));
        Assert.NotNull(RuntimePins.For(CodeLanguage.JavaScript));
        Assert.NotNull(RuntimePins.For(CodeLanguage.Java));
        Assert.Null(RuntimePins.For(CodeLanguage.Cpp));
    }

    [Fact]
    public void ExtractArchiveRestoresTarGzWithExecutablePermissions()
    {
        RequireLinux();
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-tar-{Guid.NewGuid():N}");
        var archive = Path.Combine(root, "sample.tar.gz");
        var dest = Path.Combine(root, "out");
        try
        {
            Directory.CreateDirectory(root);
            using (var fs = File.Create(archive))
            using (var gz = new GZipStream(fs, CompressionLevel.Fastest))
            using (var tar = new TarWriter(gz, TarEntryFormat.Pax))
            {
                var entry = new PaxTarEntry(TarEntryType.RegularFile, "top/bin/tool")
                {
                    Mode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute,
                    DataStream = new MemoryStream(Encoding.UTF8.GetBytes("#!/bin/sh\necho ok\n")),
                };
                tar.WriteEntry(entry);
            }
            RuntimeStore.ExtractArchive(archive, dest);
            RuntimeStore.Flatten(dest);
            var tool = Path.Combine(dest, "bin", "tool");
            Assert.True(File.Exists(tool));
            if (OperatingSystem.IsLinux())
            {
                var mode = File.GetUnixFileMode(tool);
                Assert.True((mode & UnixFileMode.UserExecute) != 0, $"expected +x on {tool}, got {mode}");
            }
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { }
        }
    }

    [Fact]
    public void PlainErrorRecognizesPosixEnospc()
    {
        var io = new IOException("No space left on device") { HResult = 28 };
        Assert.Equal("There isn't enough disk space for it.", PackageStore.Plain(io));
        Assert.Equal("There isn't enough disk space for it.", RuntimeStore.Plain(io));
    }

    [Fact]
    public async Task CppInstallHintNamesClangAndLibcxxOnLinux()
    {
        RequireLinux();
        var runner = new LocalCodeRunner(
            new LocalCodeRunner.ConfigurationType(),
            toolchains: null,
            locate: () => Task.FromResult(new ToolchainDetection([])),
            sandboxProbe: () => Task.FromResult<bool?>(true),
            runtimes: null);
        var dossier = Fixtures.MakeDossier("add", Fixtures.Function("add", [("a", "int"), ("b", "int")], returns: "int"));
        var result = await runner.Run("class Solution { public: int add(int a, int b) { return a + b; } };", CodeLanguage.Cpp, dossier,
            [Fixtures.Test("t1", [1, 2], 3)]);
        Assert.Equal(RunResult.StatusType.Unavailable, result.Status);
        Assert.Contains("clang", result.Message ?? "", StringComparison.OrdinalIgnoreCase);
        Assert.Contains("libc++", result.Message ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LocalCodeRunnerExecutesRealLanguagesOnLinux()
    {
        RequireLinux();
        var detection = await ToolchainLocator.DetectAll();
        Assert.Contains(detection.Toolchains, t => t.Language == CodeLanguage.Python);
        Assert.Contains(detection.Toolchains, t => t.Language == CodeLanguage.JavaScript);
        Assert.Contains(detection.Toolchains, t => t.Language == CodeLanguage.Java);

        var dossier = Fixtures.MakeDossier("add", Fixtures.Function("add", [("a", "int"), ("b", "int")], returns: "int"));
        var tests = new List<TestCase> { Fixtures.Test("t1", [2, 3], 5), Fixtures.Test("t2", [-4, 10], 6) };
        var samples = new Dictionary<CodeLanguage, string>
        {
            [CodeLanguage.Python] = "def add(a: int, b: int) -> int:\n    return a + b\n",
            [CodeLanguage.JavaScript] = "function add(a, b) { return a + b; }\n",
            [CodeLanguage.Java] = "class Solution {\n    public int add(int a, int b) { return a + b; }\n}\n",
            [CodeLanguage.Cpp] = "class Solution {\npublic:\n    int add(int a, int b) { return a + b; }\n};\n",
        };
        foreach (var toolchain in detection.Toolchains)
        {
            var result = await Fixtures.SharedRunner.Run(samples[toolchain.Language], toolchain.Language, dossier, tests);
            Assert.True(result.Status == RunResult.StatusType.Passed, $"{toolchain.Language} ({toolchain.Version}): {result.DebugText}");
        }
    }
}
