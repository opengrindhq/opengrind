# OpenGrind Linux App — Milestone 1 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make OpenGrind's `.NET 10` shared libraries (`OpenGrind.Data`, `OpenGrind.Session`, `OpenGrind.Runner`, and `OpenGrind.Speech`) fully functional and unit-tested on Linux (`x64` and `arm64`) — including OS platform dispatch, POSIX process/sandbox execution (`bwrap` + `rlimit` fallback), Linux toolchains and pinned `.tar.xz`/`.tar.gz` runtimes, native PipeWire/PulseAudio audio + WebRTC AEC, and system TTS fallback — as the verified foundation for Milestone 2's Avalonia UI shell.

**Architecture:** Reuse the existing `net10.0` projects in `windows/` without breaking `jobs/check-parity/check_parity.py` or touching `windows/OpenGrind.App`. Place Linux Runner and Speech platform implementations under `windows/OpenGrind.Runner/Platform/` and `windows/OpenGrind.Speech/IO/Linux/` (already `windowsOnly` in `parity.json`), compile a tiny C ABI wrapper (`linux/native/aec/`) over `libwebrtc-audio-processing`, and apply minimal `OperatingSystem.IsLinux()` dispatches to the few twinned Data/Session/Runner files that hardcode Windows conventions.

**Tech Stack:** .NET 10 (`net10.0`, C# 14, `IsAotCompatible=true`, `Nullable=enable`), `xunit.v3` on `Microsoft.Testing.Platform`, `libc` `[LibraryImport]` (`posix_spawn` + `addchdir_np`/`addclosefrom_np` + `waitid` + `realpath`), Bubblewrap (`bwrap`), `SharpCompress` + `System.Formats.Tar`, `libpulse.so.0`, `libwebrtc-audio-processing`, `espeak-ng`/`speech-dispatcher`.

**Spec:** `docs/linux-app-design.md` (companion component guide: `docs/mac-and-windows-components.md`). Subsequent milestones (M2 Avalonia Signal shell + CEF OSR + headless `xvfb-run` `ShellTour`, M3 Practice/Build/Codebase/Assessment + CodeMirror/Excalidraw, M4 Live Interview/Learn + SkSL Orb + Voice, M5 Reports/Share/Feed/Account/Signed Updater/AppImage Packaging) each get their own follow-up plan building on M1's interfaces.

## Global Constraints

- Minimum Linux baseline: **Ubuntu 22.04 LTS (`glibc 2.35`) / Debian 12 (`glibc 2.36`)** for `linux-x64` and `linux-arm64`; both **PulseAudio** and **PipeWire** are first-class audio servers.
- Build rules (`windows/Directory.Build.props`, `windows/global.json`): `net10.0`, `Nullable=enable`, `InvariantGlobalization=true`, `IsAotCompatible=true`, strict `WarningsAsErrors` (`nullable;CS4014;CS8509;CS8524;IL2xxx;IL3xxx;SYSLIB1xxx`), `xunit.v3` on `Microsoft.Testing.Platform`. Run `dotnet test` from `windows/`.
- Parity gate (`parity.json`, `jobs/check-parity/check_parity.py`): Keep `windows/OpenGrind.App` completely untouched; put Linux platform code in `windows/OpenGrind.Runner/Platform/` and `windows/OpenGrind.Speech/IO/` (both `windowsOnly`). Any commit modifying a twinned file outside `Platform/` must end with `Parity: windows only, <why>`.
- Docs gate (`jobs/check-docs/check_docs.py`): No tracked `.md` files outside the allowlist (`docs/*.md` allowed; no `.md` inside `linux/`), and no banned numbered-decision or journal reference patterns in any tracked text file.
- Safety & testing (`AGENTS.md`): Never commit keys/secrets, never name/link outside sites, never spend paid AI keys on tests. Because OpenGrind already has `xunit.v3` unit tests across all 8 `.NET` test projects, every task follows TDD (write failing test → verify fail → implement → verify pass → commit).

## Review Focus

1. **Hardcoded `"windows"` platform leak on Linux:** `SyncClient.GetUpdateStatus()` reading `apps.windows` instead of `apps.linux`, or `ClientVersion.Header` / `RecoveryReport` sending `windows/...` on Linux instead of `linux/...`. *(Pinned by Task 1 tests.)*
2. **Parent-directory symlink escape in `Workspace.RealPath` on Linux:** When a parent directory of a run workspace is a symlink, leaf-only `DirectoryInfo.ResolveLinkTarget` returns the un-canonicalized path, breaking `bwrap --bind <realpath>` and write-confinement checks. *(Pinned by Task 2 tests.)*
3. **Orphan grandchild surviving timeout & PID reuse race:** A candidate program spawns a background child (`sleep 60 &`) and exits or hits wall-clock timeout; `ChildProcess.KillGroup` and `PollExit` must kill the entire process group via `kill(-pgid, SIGKILL)` while holding the zombie (`WNOWAIT`) so no orphan survives. *(Pinned by Task 2 tests.)*
4. **Restricted user namespaces (`bwrap` missing/denied) & fork-bomb vs worker threads:** When `bwrap` is absent or blocked by AppArmor/container policies, `Sandbox.IsAvailable()` returns `false` without throwing and `Launcher` falls back cleanly to `rlimit` + temp `HOME`; when `bwrap` succeeds, network, outside-workspace writes, and child `fork` are blocked while worker threads remain allowed. *(Pinned by Task 3 tests.)*
5. **Tarball extraction losing POSIX execute bits + Linux `ENOSPC` (`HResult == 28`) + headless audio degradation:** Extracting `.tar.gz`/`.tar.xz` runtimes must preserve `+x` mode bits and verify SHA-256; Linux disk-full (`HResult == 28`) must surface the plain disk-space message; audio/TTS backends must degrade cleanly without crashing on headless Linux without a PulseAudio/PipeWire daemon or `espeak-ng`. *(Pinned by Tasks 4, 5, and 6 tests.)*

---

### Task 1: Platform OS Dispatch in `OpenGrind.Data` and `OpenGrind.Session`

**Files:**
- Modify: `windows/OpenGrind.Data/Pointer.cs:69-71`
- Modify: `windows/OpenGrind.Data/SyncClient.cs:52-55`
- Modify: `windows/OpenGrind.Data/ClientVersion.cs:31-33`
- Modify: `windows/OpenGrind.Session/RecoveryReport.cs:31-33`
- Modify: `windows/OpenGrind.Data.Tests/CatalogSupport.cs:174-176`
- Modify: `windows/OpenGrind.Session.Tests/QuestionFlagTests.cs:853-855`
- Create: `windows/OpenGrind.Data.Tests/Platform/LinuxPlatformTests.cs`
- Create: `windows/OpenGrind.Session.Tests/Platform/RecoveryReportPlatformTests.cs`

**Interfaces:**
- Consumes: `PointerPayload.Apps`, `ClientVersion.Current`, `ClientVersion.Clean(string?)`, `SyncClient.GetUpdateStatus()`, `RecoveryReport.Send(string)`
- Produces:
  - `PointerPayload.Linux` (`PointerPayload.App?`)
  - `PointerPayload.CurrentApp` (`PointerPayload.App?`, returns `Linux` on Linux and `Windows` otherwise)
  - `ClientVersion.Platform` (`string`, `"linux"` on Linux and `"windows"` otherwise)
  - `ClientVersion.Header` (`$"{Platform}/{Current}"`)

- [ ] **Step 1: Write failing unit tests for Linux platform dispatch**

Create `windows/OpenGrind.Data.Tests/Platform/LinuxPlatformTests.cs`:

```csharp
using OpenGrind.Data;

namespace OpenGrind.Data.Tests;

public class LinuxPlatformTests
{
    [Fact]
    public void ClientVersionUsesLinuxPlatformOnLinux()
    {
        var expected = OperatingSystem.IsLinux() ? "linux" : "windows";
        Assert.Equal(expected, ClientVersion.Platform);
        Assert.StartsWith($"{expected}/", ClientVersion.Header);
    }

    [Fact]
    public void PointerPayloadSelectsCurrentAppByOperatingSystem()
    {
        var winApp = new PointerPayload.App("1.0.0", "1.1.0");
        var linuxApp = new PointerPayload.App("1.2.0", "1.3.0", "https://downloads.example.invalid/linux-update.json");
        var payload = new PointerPayload
        {
            Schema = 1, Seq = 1, Data = "d", Expires = "2030-01-01T00:00:00Z",
            ApiBase = "https://api.example.invalid", ShardBase = "https://shards.example.invalid",
            Apps = new() { ["windows"] = winApp, ["linux"] = linuxApp },
        };
        Assert.Equal(linuxApp, payload.Linux);
        Assert.Equal(OperatingSystem.IsLinux() ? linuxApp : winApp, payload.CurrentApp);
    }

    [Fact]
    public void SyncClientUpdateStatusReadsLinuxEntryOnLinux()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "verifies Linux apps.linux selection");
        using var w = new Work();
        // apps.windows says 1.0.0/1.0.0 (Current), while apps.linux requires 2.0.0.
        var release = w.MakeRelease(1, apps: new Dictionary<string, object?>
        {
            ["mac"] = new Dictionary<string, object?> { ["min"] = "1.0.0", ["latest"] = "1.0.0" },
            ["windows"] = new Dictionary<string, object?> { ["min"] = "1.0.0", ["latest"] = "1.0.0" },
            ["linux"] = new Dictionary<string, object?> { ["min"] = "2.0.0", ["latest"] = "2.1.0", ["notes"] = "Linux update" },
        });
        w.Bundle(release);
        var client = new SyncClient(CatalogFile.Open(w.Config()), new StubFetcher(), "1.5.0");
        Assert.Equal<SyncClient.UpdateStatus>(new SyncClient.UpdateStatus.Required("2.0.0", "Linux update"), client.GetUpdateStatus());
    }
}
```

*(Note: verify `CatalogSupport.cs` helper signature for `Release(...)` when writing the test and expose an optional `apps` parameter if needed.)*

Create `windows/OpenGrind.Session.Tests/Platform/RecoveryReportPlatformTests.cs`:

```csharp
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.Session.Tests;

public class RecoveryReportPlatformTests
{
    [Fact]
    public async Task RecoveryReportSendsCurrentPlatformHeader()
    {
        var stub = new StubAPI(new StubAPI.Reply(200, """{"ok":true}"""));
        var report = new RecoveryReport(new Uri("https://api.example.invalid"), "1.2.3", stub.Http);
        await report.Send("user-db");
        var seen = Assert.Single(stub.Requests);
        Assert.Equal($"{ClientVersion.Platform}/1.2.3", seen.Headers["OpenGrind-Client"]);
    }
}
```

- [ ] **Step 2: Run tests to verify failure**

Run:
```bash
dotnet test --project OpenGrind.Data.Tests --filter-class '*LinuxPlatformTests*'
dotnet test --project OpenGrind.Session.Tests --filter-class '*RecoveryReportPlatformTests*'
```
Expected: FAIL to compile (`ClientVersion.Platform`, `PointerPayload.Linux`, `PointerPayload.CurrentApp` not defined) or FAIL assertion (`windows/1.2.3` != `linux/1.2.3`).

- [ ] **Step 3: Implement OS platform dispatch in `Pointer.cs`, `SyncClient.cs`, `ClientVersion.cs`, and `RecoveryReport.cs`**

- In `windows/OpenGrind.Data/Pointer.cs`: add `public App? Linux => Apps.GetValueOrDefault("linux");` and `public App? CurrentApp => OperatingSystem.IsLinux() ? Linux : Windows;` right after `Windows`.
- In `windows/OpenGrind.Data/SyncClient.cs:54`: change `Payload.Windows` to `Payload.CurrentApp`.
- In `windows/OpenGrind.Data/ClientVersion.cs:32`: add `public static string Platform => OperatingSystem.IsLinux() ? "linux" : "windows";` and update `Header => $"{Platform}/{Current}";`.
- In `windows/OpenGrind.Session/RecoveryReport.cs:32`: replace `"windows/"` with `$"{ClientVersion.Platform}/"`.
- In `windows/OpenGrind.Data.Tests/CatalogSupport.cs:175`: add `["linux"] = App()` beside `"mac"` and `"windows"`, and support optional custom `apps` override for `LinuxPlatformTests`.
- In `windows/OpenGrind.Session.Tests/QuestionFlagTests.cs:854`: change `"windows/"` to `$"{ClientVersion.Platform}/"`.

- [ ] **Step 4: Run Data and Session tests to verify pass**

Run:
```bash
dotnet test --project OpenGrind.Data.Tests
dotnet test --project OpenGrind.Session.Tests --filter-class '*RecoveryReportPlatformTests*|*QuestionFlagWireTests*'
```
Expected: PASS (0 failures).

- [ ] **Step 5: Commit**

```bash
git add windows/OpenGrind.Data/ windows/OpenGrind.Session/ windows/OpenGrind.Data.Tests/ windows/OpenGrind.Session.Tests/
git commit -m "feat(linux): dispatch platform id in Data and Session

Parity: windows only, Linux shares the .NET 10 Data and Session libraries while Mac stays macOS-only."
```

---

### Task 2: Linux POSIX Process Spawning, Supervision, Signals & RealPath

**Files:**
- Create: `windows/OpenGrind.Runner/Platform/Posix.cs`
- Create: `windows/OpenGrind.Runner/Platform/ChildProcess.Linux.cs`
- Modify: `windows/OpenGrind.Runner/Platform/ChildProcess.cs`
- Modify: `windows/OpenGrind.Runner/Platform/Signals.cs`
- Modify: `windows/OpenGrind.Runner/Platform/Executables.cs`
- Modify: `windows/OpenGrind.Runner/Workspace.cs:33-47`
- Create: `windows/OpenGrind.Runner.Tests/Platform/LinuxChildProcessTests.cs`

**Interfaces:**
- Consumes: `ChildProcess.Launch`, `ChildProcess.Exit`, `ChildProcess.SpawnError`, `Supervision.Supervise`, `Signals`, `Workspace.RealPath`
- Produces:
  - `Posix.RealPath(string path)` → `string?` (libc `realpath(3)`)
  - `Posix.AvailableStackKB()` → `int` (`getrlimit(RLIMIT_STACK)` capped at 64 MiB)
  - `ChildProcess.Spawn(Launch)` working on `OperatingSystem.IsLinux()` via `posix_spawn` (`POSIX_SPAWN_SETPGROUP | POSIX_SPAWN_SETSIGDEF | POSIX_SPAWN_SETSIGMASK`, `addopen` for stdin=`/dev/null`, stdout, stderr/`adddup2`, `addchdir_np`, `addclosefrom_np(3)`)
  - `ChildProcess.PollExit()` / `KillGroup()` / `GroupFootprint()` working on Linux (`waitid(P_PID, ..., WEXITED|WNOHANG|WNOWAIT)` + `kill(-pid, SIGKILL)` + `waitpid`, and `/proc/<pid>/smaps_rollup` / `/proc/<pid>/statm` sum across process group)
  - `Signals.FromPosixSignal(int rawSignal)` → `int` (normalizes Linux `SIGBUS = 7` to `Signals.SIGBUS`)
  - `Executables.CompileFlags` returning `["-stdlib=libc++"]` on Linux

- [ ] **Step 1: Write failing unit tests in `windows/OpenGrind.Runner.Tests/Platform/LinuxChildProcessTests.cs`**

Cover:
1. `SpawnCapturesStdoutStderrAndCleanEnvironment`: spawns `/bin/sh -c 'echo out; echo err >&2; env'`, verifies stdout/stderr separation and that parent process env vars (e.g. an injected sentinel var) do NOT leak into child.
2. `WorkspaceRealPathResolvesParentSymlinks`: creates a symlinked parent directory `link -> real`, calls `Workspace.RealPath(Path.Combine(link, "sub"))`, asserts it equals `Path.Combine(real, "sub")`.
3. `KillGroupStopsGrandchildOnTimeout`: spawns `/bin/sh -c 'sleep 60 & echo $! > child.pid; sleep 60'` with 1 s deadline, asserts `Termination.Killed(KillReason.Timeout)` and verifies the grandchild PID in `child.pid` is dead (`kill(pid, 0)` fails / `/proc/<pid>` gone within 2 s).
4. `GroupFootprintDetectsMemoryAllocation`: spawns a child that allocates & touches ~32 MiB of memory (`python3 -c 'a = bytearray(40*1024*1024); ...'`), runs `Supervision.Supervise` with `MemoryLimit = 16UL << 20`, asserts `Termination.Killed(KillReason.Memory)`.
5. `LinuxSignalsNormalizeSigbus`: asserts `Signals.FromPosixSignal(7) == Signals.SIGBUS` on Linux, `Signals.FromPosixSignal(11) == Signals.SIGSEGV`, and `Executables.CompileFlags` contains `"-stdlib=libc++"` on Linux.

- [ ] **Step 2: Run tests to verify failure**

Run: `dotnet test --project OpenGrind.Runner.Tests --filter-class '*LinuxChildProcessTests*'`
Expected: FAIL (`the runner starts programs on Windows only` / compile error for `FromPosixSignal`).

- [ ] **Step 3: Implement `Posix.cs`, `ChildProcess.Linux.cs`, `ChildProcess.cs` Linux dispatch, `Signals.cs`, `Executables.cs`, and `Workspace.cs`**

- `Posix.cs`: `[LibraryImport("libc", SetLastError = true)]` bindings for `posix_spawn`, `posix_spawn_file_actions_init/destroy/addopen/adddup2/addchdir_np/addclosefrom_np`, `posix_spawnattr_init/destroy/setflags/setpgroup/setsigdefault/setsigmask`, `sigemptyset/sigfillset/sigdelset`, `waitid`, `waitpid`, `kill`, `realpath`, `free`, `getrlimit`, `strerror`. Allocate opaque buffers safely sized for glibc on both `x86_64` and `aarch64` (`posix_spawn_file_actions_t` = 80 bytes → allocate 128; `posix_spawnattr_t` = 336 bytes → allocate 512; `sigset_t` = 128 bytes; `siginfo_t` = 128 bytes; verify struct/constant values for both x86_64 & arm64 Linux: `O_RDONLY=0`, `O_WRONLY=1`, `O_CREAT=0x40`, `O_TRUNC=0x200`, `P_PID=1`, `WNOHANG=1`, `WEXITED=4`, `WNOWAIT=0x01000000`, `RLIMIT_STACK=3`, `POSIX_SPAWN_SETPGROUP=0x02`, `POSIX_SPAWN_SETSIGDEF=0x04`, `POSIX_SPAWN_SETSIGMASK=0x08`).
- `ChildProcess.Linux.cs`: implement `SpawnOnLinux`, `PollExitOnLinux` (preserving `WNOWAIT` → `kill(-Pid, SIGKILL)` → `waitpid(Pid, out status, 0)`, normalizing wait status via `Signals.FromPosixSignal`), `KillGroupOnLinux` (`kill(-Pid, SIGKILL)`), `GroupFootprintOnLinux` (scan `/proc/<num>/stat` to find all PIDs with `pgrp == Pid`, sum `Pss:` or `Rss:` from `/proc/<p>/smaps_rollup` with fallback to `/proc/<p>/statm` resident pages × `Environment.SystemPageSize`).
- `ChildProcess.cs`: branch on `OperatingSystem.IsLinux()` in `Spawn`, `PollExit`, `KillGroup`, `GroupFootprint`, `CapMemory` (no-op on Linux since `Supervision` polls `GroupFootprint`), `Close`.
- `Signals.cs`: add `FromPosixSignal(int raw)` mapping `7 → SIGBUS` on Linux (`10 → SIGBUS` on macOS) and returning `raw` otherwise.
- `Executables.cs`: `CompileFlags => OperatingSystem.IsWindows() ? ["-static"] : OperatingSystem.IsLinux() ? ["-stdlib=libc++"] : [];`.
- `Workspace.cs`: in `RealPath(string path)`, when `!OperatingSystem.IsWindows()`, call `Posix.RealPath(path)` so parent symlinks are resolved completely.

- [ ] **Step 4: Run tests to verify pass**

Run: `dotnet test --project OpenGrind.Runner.Tests --filter-class '*LinuxChildProcessTests*|*SupportTests*'`
Expected: PASS (0 failures).

- [ ] **Step 5: Commit**

```bash
git add windows/OpenGrind.Runner/ windows/OpenGrind.Runner.Tests/Platform/LinuxChildProcessTests.cs
git commit -m "feat(linux): implement POSIX ChildProcess, /proc memory supervision, Signals, and RealPath

Parity: windows only, Linux runner platform layer under windows/OpenGrind.Runner/Platform plus Workspace.RealPath symlink resolution."
```

---

### Task 3: Linux Sandbox (`bwrap` + Seccomp/Rlimit Fallback) and `Launcher` Linux Path

**Files:**
- Create: `windows/OpenGrind.Runner/Platform/Sandbox.Linux.cs`
- Modify: `windows/OpenGrind.Runner/Platform/Sandbox.cs`
- Modify: `windows/OpenGrind.Runner/Platform/Launcher.cs`
- Create: `windows/OpenGrind.Runner.Tests/Platform/LinuxSandboxTests.cs`

**Interfaces:**
- Consumes: `ChildProcess`, `Posix`, `Workspace`, `Command`, `Supervision`
- Produces:
  - `Sandbox.IsAvailable()` returning `true` on Linux when `bwrap` succeeds in a real probe, `false` when `bwrap` is absent or user namespaces are restricted, `null` only on probe timeout
  - `Sandbox.LinuxBwrapExecutable()` → `string?`
  - `Sandbox.BuildLinuxBwrapArgs(string workspaceRealPath, Command command, bool allowProcessCreation)` → `List<string>`
  - `Launcher.AvailableStackKB()` returning `Posix.AvailableStackKB()` on Linux (capped at 64 MiB)
  - `Launcher.Environment(Command, Workspace)` returning clean POSIX env on Linux (`PATH=/usr/local/bin:/usr/bin:/bin`, `HOME=workspace`, `TMPDIR=workspace`, `LANG=en_US.UTF-8`, `LC_ALL=en_US.UTF-8`)
  - `Launcher.Launch(...)` on Linux executing `/bin/sh -c 'ulimit -t "$1" || exit 125; [ "$2" = 0 ] || ulimit -s "$2" 2>/dev/null; shift 2; exec nice -n 10 "$@"'` with `bwrap` when `Sandboxed` and `bwrap` is available (and seccomp BPF filter denying `fork`/`vfork` and non-thread `clone`/`clone3` when `!allowProcessCreation` — verifying BPF syscall numbers per arch `x86_64` & `arm64` — or graceful fallback to `rlimit` + isolated `HOME` when `bwrap` is unavailable)

- [ ] **Step 1: Write failing unit tests in `windows/OpenGrind.Runner.Tests/Platform/LinuxSandboxTests.cs`**

Cover:
1. `LauncherUsesCleanPosixEnvironmentOnLinux`: verifies `PATH=/usr/local/bin:/usr/bin:/bin`, `HOME == workspace.Path`, `TMPDIR == workspace.Path`, no Windows `SystemRoot` or `USERPROFILE`, and command overrides merge cleanly.
2. `BuildLinuxBwrapArgsContainsIsolationFlags`: verifies `--unshare-net`, `--die-with-parent`, `--new-session`, `--ro-bind`, `/`, `--dev`, `/dev`, `--proc`, `/proc`, `--tmpfs`, `/tmp`, `--bind`, workspace path, `--`, executable and arguments.
3. `CpuLimitKillsSpinningProcessWithSigxcpu`: launches `python3 -c 'while True: pass'` with `cpuSeconds: 1`, asserts `Termination.Finished(ChildProcess.Exit.Signaled(Signals.SIGXCPU))`.
4. `SandboxProbeReturnsCleanBoolWithoutThrowing`: calls `await Sandbox.IsAvailable()` and verifies it returns `true` or `false` (never throws).
5. `WhenBwrapAvailableSandboxBlocksOutsideWritesNetworkAndForksWhileAllowingThreads`: if `await Sandbox.IsAvailable() == true`, runs shell/python checks proving:
   - writing to `inside.txt` succeeds while writing to `/tmp/opengrind-outside-<id>.txt` fails;
   - connecting to `1.1.1.1:80` fails (network isolated);
   - spawning a child process (`os.fork()` / subprocess) is blocked when `allowProcessCreation: false`, while `threading.Thread` succeeds!

- [ ] **Step 2: Run tests to verify failure**

Run: `dotnet test --project OpenGrind.Runner.Tests --filter-class '*LinuxSandboxTests*'`
Expected: FAIL (`Launcher` returns Windows env / tries `Sandbox.ContainerSid` / throws).

- [ ] **Step 3: Implement `Sandbox.Linux.cs`, update `Sandbox.cs` and `Launcher.cs`**

- `Sandbox.Linux.cs`:
  - Locate `bwrap` (`/usr/bin/bwrap`, `/bin/bwrap`, `PATH`).
  - Build `bwrap` args: `--unshare-net --die-with-parent --new-session --ro-bind / / --dev /dev --proc /proc --tmpfs /tmp --bind <ws> <ws> --chdir <ws>` plus optional `--seccomp <fd>` (using `memfd_create` / pipe + arch-aware BPF program blocking `fork`/`vfork` and `clone`/`clone3` without `CLONE_THREAD` (`0x00010000`) when `!allowProcessCreation`, kept open across `posix_spawn` only for that one `fd` and closed in parent after spawn; if seccomp fd creation is unsupported, continue cleanly with `bwrap` filesystem/net isolation).
  - Note on `bwrap --ro-bind / /` and `/tmp`: since `workspace` often lives under `/tmp/opengrind-runs/...`, pass `--tmpfs /tmp` **before** `--bind <ws> <ws>` so `<ws>` mounts cleanly on top of `/tmp`!
  - `IsAvailableOnLinux()`: runs a real `bwrap` probe creating `written.txt` in a temp dir inside a 30 s `ProbeWatch`; returns `true` only if exit 0 and `written.txt` exists, `null` on timeout, `false` if `bwrap` missing or user namespaces blocked.
- `Sandbox.cs`:
  - In `IsAvailable()`: dispatch to `Sandbox.IsAvailableOnLinux()` when `OperatingSystem.IsLinux()`.
  - In `PrepareJavaClasses(string classes)`: return early when `!OperatingSystem.IsWindows()` (Linux Java can create temp files inside `workspace`, so Mockito keeps its full inline mock maker!).
- `Launcher.cs`:
  - `AvailableStackKB()`: return `OperatingSystem.IsLinux() ? Posix.AvailableStackKB() : 64 * 1024;`.
  - `Environment(...)`: return clean POSIX env on Linux.
  - `Launch(...)`: on Linux, wrap in `/bin/sh -c 'ulimit -t "$1" || exit 125; [ "$2" = 0 ] || ulimit -s "$2" 2>/dev/null; shift 2; exec nice -n 10 "$@"'` with `bwrap` arguments when `Sandboxed && Sandbox.LinuxBwrapExecutable() is not null` (and pass `SeccompFd` if `!allowProcessCreation`). Note: keep `closefrom` strictly above any seccomp fd passed to `bwrap`.

- [ ] **Step 4: Install `bubblewrap` if needed on devbox and run tests**

Run: `sudo apt-get update && sudo apt-get install -y -qq bubblewrap && dotnet test --project OpenGrind.Runner.Tests --filter-class '*LinuxSandboxTests*'`
Expected: PASS (note: if the remote VM container itself restricts nested unprivileged user namespaces, `Sandbox.IsAvailable()` returns `false` cleanly and the fallback path is verified; if user namespaces are allowed, full `bwrap` isolation assertions pass too!).

- [ ] **Step 5: Commit**

```bash
git add windows/OpenGrind.Runner/Platform/ windows/OpenGrind.Runner.Tests/Platform/LinuxSandboxTests.cs
git commit -m "feat(linux): add Bubblewrap sandbox with rlimit fallback and POSIX Launcher"
```

---

### Task 4: Linux Toolchain Discovery, Pinned `.tar.xz`/`.tar.gz` Runtimes, and Non-`Platform/` Runner Fixes

**Files:**
- Modify: `windows/OpenGrind.Runner/OpenGrind.Runner.csproj` (add `SharpCompress 0.50.8` for `.tar.xz` extraction)
- Modify: `windows/OpenGrind.Runner/Platform/Toolchain.cs`
- Modify: `windows/OpenGrind.Runner/Platform/Runtimes.cs`
- Modify: `windows/OpenGrind.Runner/LocalCodeRunner.cs:389-395`
- Modify: `windows/OpenGrind.Runner/TraceRecorder+Java.cs:248`
- Modify: `windows/OpenGrind.Runner/TraceRecorder+Cpp.cs:182-190`
- Modify: `windows/OpenGrind.Runner/Apps/PackageStore.cs:152-160`
- Create: `windows/OpenGrind.Runner.Tests/Platform/LinuxToolchainAndRuntimeTests.cs`

**Interfaces:**
- Consumes: `ChildProcess`, `ToolProbe`, `Launcher`, `Sandbox`, `Executables`
- Produces:
  - `ToolchainLocator.DetectAll` discovering Linux `python3`/`python`, `node` (incl. `~/.nvm`, `~/.volta`), `java`+`javac` (incl. `JAVA_HOME`, `/usr/lib/jvm/*`), and `clang++` (probing `-stdlib=libc++ -fsanitize=undefined` compiles & links!)
  - `RuntimePins.LinuxX64`, `RuntimePins.LinuxArm64`, and `RuntimePins.ForThisMachine` returning Linux Python/Node/OpenJDK pins on Linux (no C++ pin — C++ uses host `clang++` + `libc++`)
  - `RuntimeStore.ExtractArchive(string archivePath, string destination)` supporting `.zip`, `.tar.gz`/`.tgz`, and `.tar.xz` while preserving POSIX executable mode bits (`UnixFileMode`)
  - `LocalCodeRunner.InstallHint` showing clear Linux distro install instructions for C++ (`clang` + `libc++-dev` + `libc++abi-dev`)
  - `PackageStore.Plain` & `Runtimes.Plain` recognizing POSIX `ENOSPC` (`HResult == 28`) and Linux data directory wording

- [ ] **Step 1: Write failing unit tests in `windows/OpenGrind.Runner.Tests/Platform/LinuxToolchainAndRuntimeTests.cs`**

Cover:
1. `LinuxCandidatesSplitsColonPath`: verifies `ToolchainLocator.Candidates("my-tool", new() { ["PATH"] = $"{first}:{second}" })` finds both in order on Linux.
2. `RuntimePinsExposePythonNodeJavaButNotCppOnLinux`: verifies `RuntimePins.LinuxX64` and `RuntimePins.LinuxArm64` contain `Python`, `JavaScript`, and `Java` pins with valid 64-hex SHA-256 hashes and no `Cpp` pin.
3. `ExtractArchiveRestoresTarGzAndTarXzWithExecutablePermissions`: constructs a temporary `.tar.gz` archive containing `top/bin/tool` with Unix mode `0755`, extracts via `RuntimeStore.ExtractArchive` + `Flatten`, verifies `bin/tool` exists and has `UnixFileMode.UserExecute` set!
4. `PlainErrorRecognizesPosixEnospc`: verifies `PackageStore.Plain(new IOException("no space") { HResult = 28 })` and `RuntimeStore.Plain(...)` return `"There isn't enough disk space for it."`.
5. `CppInstallHintNamesClangAndLibcxxOnLinux`: verifies `LocalCodeRunner` unavailable message for missing C++ on Linux instructs installing `clang` and `libc++`.
6. `LocalCodeRunnerExecutesRealPythonJavaScriptJavaAndCppOnLinux`: runs a simple Two-Sum-style function via `LocalCodeRunner` in Python, JavaScript, Java, and C++ (when `libc++-dev` is installed) and asserts `RunResult.StatusType.Passed`!

- [ ] **Step 2: Run tests to verify failure**

Run: `dotnet test --project OpenGrind.Runner.Tests --filter-class '*LinuxToolchainAndRuntimeTests*'`
Expected: FAIL.

- [ ] **Step 3: Implement Linux toolchain discovery, `.tar.gz`/`.tar.xz` runtime extraction, and non-`Platform/` fixes**

- Verify real upstream Linux `x64` & `arm64` URLs, byte sizes, and SHA-256 digests from official Node (`SHASUMS256.txt`), Microsoft Build of OpenJDK (`.sha256sum.txt`), and `python-build-standalone` (GitHub release checksums) before pinning them in `RuntimePins.LinuxX64` / `RuntimePins.LinuxArm64`.
- In `Toolchain.cs`:
  - Update `Candidates(name, env)`: on Windows split by `;` and filter `\WindowsApps`; on Linux split by `:` (or if a test explicitly passes `;` with `\WindowsApps` as in `SupportTests.cs:105`, keep `SupportTests` passing cleanly — check if `SupportTests.cs` needs `Path.PathSeparator`!).
  - Add Linux paths in `PythonCandidates` (`python3`, `python`, `/usr/local/bin`, `/usr/bin`, downloaded), `Java` (`JAVA_HOME`, `java` on PATH, `/usr/lib/jvm/*`, downloaded), `Node` (`node`, `~/.nvm/versions/node/v*/bin`, `~/.volta/bin`, `/usr/local/bin`, `/usr/bin`, downloaded), and `Cpp` (`clang++`, `clang++-18`, `clang++-19`, etc. — probe `--version` AND compile/link a 3-line `#include <vector>` test with `-std=c++17 -stdlib=libc++ -D_LIBCPP_HARDENING_MODE=_LIBCPP_HARDENING_MODE_EXTENSIVE -fsanitize=undefined` in a temp dir so a `clang++` missing `libc++-dev` or `libclang-rt` is never falsely reported as ready!).
  - Update `ToolProbe.Attempt` environment for Linux (`PATH=/usr/local/bin:/usr/bin:/bin`, `HOME=temp`, `TMPDIR=temp`, `LANG=en_US.UTF-8`).
- In `Runtimes.cs`:
  - Add `LinuxX64` and `LinuxArm64` pins; update `ForThisMachine` for `OperatingSystem.IsLinux()`.
  - Implement `internal static void ExtractArchive(string archivePath, string destination)` handling `.zip` (`ZipFile.ExtractToDirectory`), `.tar.gz`/`.tgz` (`GZipStream` + `TarReader` setting `UnixFileMode` on Linux), and `.tar.xz` (`SharpCompress.Compressors.Xz.XZStream` + `TarReader` setting `UnixFileMode` on Linux), with zip-slip path traversal validation (`Path.GetFullPath(target).StartsWith(...)`).
  - Update `Plain(Exception)` to handle `io.HResult == 28` (`ENOSPC`) and OS-appropriate folder message.
- In `LocalCodeRunner.cs:389-395`: return Linux `clang` + `libc++-dev` install hint when `OperatingSystem.IsLinux() && language == CodeLanguage.Cpp && reason is null`.
- In `TraceRecorder+Java.cs:248`: change `"jar.exe"` to `Executables.Name("jar")`.
- In `TraceRecorder+Cpp.cs:182-190`: on Linux, locate `lldb` beside `clang++` or on `PATH`, run `lldb -P`, verify `lldb/__init__.py` exists, and locate matching `python3`.
- In `Apps/PackageStore.cs:157-158`: handle `io.HResult == 28` and OS-appropriate folder wording.

- [ ] **Step 4: Install C++ libc++ dev packages on devbox and run all `OpenGrind.Runner.Tests`**

Run:
```bash
sudo apt-get install -y -qq libc++-18-dev libc++abi-18-dev libunwind-18-dev libclang-rt-18-dev
dotnet test --project OpenGrind.Runner.Tests
```
Expected: ALL Linux runner tests PASS, including existing `RunnerBehaviourTests`, `LimitsTests`, `TypeCoverageTests`, `KindCoverageTests`, `CustomTestRunTests`, `CppRuntimeCacheTests`, `SQLiteJudgeTests`, and `LinuxToolchainAndRuntimeTests`!

- [ ] **Step 5: Commit**

```bash
git add windows/OpenGrind.Runner/ windows/OpenGrind.Runner.Tests/
git commit -m "feat(linux): add Linux toolchain discovery, tar.gz/tar.xz runtimes, and C++ libc++ support

Parity: windows only, Linux runner toolchains, pinned tarballs, and small Windows-ism fixes in shared Runner files."
```

---

### Task 5: Linux Audio Backend (`PipeWirePulseBackend`), `IMicrophoneTap`, and `LinuxOutputRoutes`

**Files:**
- Create: `windows/OpenGrind.Speech/IO/IMicrophoneTap.cs`
- Modify: `windows/OpenGrind.Speech/IO/MicrophoneTap.cs` (implement `IMicrophoneTap`)
- Create: `windows/OpenGrind.Speech/IO/Linux/LinuxOutputRoutes.cs`
- Create: `windows/OpenGrind.Speech/IO/Linux/PulseAudioNative.cs`
- Create: `windows/OpenGrind.Speech/IO/Linux/PipeWirePulseBackend.cs`
- Create: `windows/OpenGrind.Speech/IO/Linux/LinuxMicrophoneTap.cs`
- Modify: `windows/OpenGrind.Speech/WindowsSpeechStack.cs:55`
- Create: `windows/OpenGrind.Speech.Tests/LinuxAudioTests.cs`

**Interfaces:**
- Consumes: `IAudioBackend`, `IPlaybackSource`, `StreamingResampler`, `OutputRoute`
- Produces:
  - `IMicrophoneTap : IDisposable` (`Start(Action<float[], int> onBlock, Action<string> onProblem)`, `Stop()`) + `MicrophoneTapFactory.Create()`
  - `LinuxOutputRoutes.ClassifyPort(string? portName, string? iconName, string? description)` → `OutputRoute` (`Headphones` / `Speakers` / `Unknown`)
  - `LinuxOutputRoutes.TryGetDefaultRoute()` → `OutputRoute` and `LinuxOutputRoutes.Watch(Action<OutputRoute> onChanged)` → `IDisposable`
  - `PipeWirePulseBackend : IAudioBackend` (`[SupportedOSPlatform("linux")]`) supporting both PulseAudio (Ubuntu 22.04) and PipeWire (`pipewire-pulse` on Ubuntu 24.04+/Fedora) via `libpulse.so.0`: 24 kHz pull playback resampled to device rate, mono capture with `media.role=phone` + `filter.want=echo-cancel` stream property and `WebRtcEchoCanceller` fallback when `!systemEchoControl && Route != Headphones`, real stream latency in `OutputLatencySeconds`, active sink port `Route`/`RouteChanged`, and hotplug `Rebuilt`
  - `LinuxMicrophoneTap : IMicrophoneTap` (plain raw capture with no AEC/NS/AGC for level meter and voice cloning)

- [ ] **Step 1: Write failing unit tests in `windows/OpenGrind.Speech.Tests/LinuxAudioTests.cs`**

Cover:
1. `ClassifyPortIdentifiesHeadphonesHeadsetBluetoothSpeakersAndUnknown`: `[Theory]` covering `"analog-output-headphones"`, `"headset-output"`, `"bluez-output"` / icon `"audio-headset"`, `"analog-output-speaker"`, `"hdmi-output-0"`, and `null`/`"lineout"`.
2. `PipeWirePulseBackendDegradesGracefullyWithoutAudioServer`: creates `new PipeWirePulseBackend()` with an unreachable `PULSE_SERVER` / headless environment, calls `StartPlayback`/`StartCapture`, verifies `Problem` or controlled `InvalidOperationException` is raised without segfault/unhandled crash, and `Dispose()` is idempotent.
3. `MicrophoneTapFactoryReturnsLinuxImplementationOnLinux`: asserts `MicrophoneTapFactory.Create()` returns `LinuxMicrophoneTap` on Linux and `Dispose()` works cleanly even if never started.
4. `AudioIOTimelineWorksWithPipeWirePulsePlaybackResampling`: unit-tests `PipeWirePulseBackend.PullBlock(IPlaybackSource, float[] scratch, StreamingResampler?, Action<float[]>? echoRef)` directly, proving 24 kHz mono samples pull cleanly, feed echo reference at 16 kHz from the render pull (not early schedule), and resample to 48 kHz stereo/mono cleanly.

- [ ] **Step 2: Run tests to verify failure**

Run: `dotnet test --project OpenGrind.Speech.Tests --filter-class '*LinuxAudioTests*'`
Expected: FAIL to compile (`IMicrophoneTap`, `LinuxOutputRoutes`, `PipeWirePulseBackend` not defined).

- [ ] **Step 3: Implement `IMicrophoneTap`, `LinuxOutputRoutes`, `PulseAudioNative`, `PipeWirePulseBackend`, `LinuxMicrophoneTap`, and wire `WindowsSpeechStack`**

- Use `[LibraryImport("libpulse.so.0")]` (threaded mainloop `pa_threaded_mainloop_*`, `pa_context_*`, `pa_stream_*`, `pa_proplist_*` — AOT-compatible, works identically on PulseAudio 15/16 [Ubuntu 22.04] and PipeWire's `pipewire-pulse` [Ubuntu 24.04+/Fedora]!).
- On `StartPlayback`: connect `pa_stream` at 24 kHz (or sink rate with `StreamingResampler`) with `PA_STREAM_INTERPOLATE_TIMING | PA_STREAM_AUTO_TIMING_UPDATE`, pull 480-sample (20 ms) chunks from `IPlaybackSource`, feed 16 kHz reference to `WebRtcEchoCanceller` (when active) right inside the render callback, query `pa_stream_get_latency` for `OutputLatencySeconds`, and query default sink's `active_port` for `Route`.
- On `StartCapture`: set `pa_proplist` `media.role=phone` and (when `Route != OutputRoute.Headphones`) `filter.want=echo-cancel`; inspect stream/server echo-cancel state, and enable `WebRtcEchoCanceller` fallback if server-side AEC is inactive and `Route != OutputRoute.Headphones`.
- Subscribe to `PA_SUBSCRIPTION_MASK_SINK | PA_SUBSCRIPTION_MASK_SERVER` so default sink / port changes fire `RouteChanged` and `Rebuilt`.
- In `WindowsSpeechStack.cs:55`: `BackendFactory = backend ?? (() => OperatingSystem.IsWindows() ? new WasapiBackend() : OperatingSystem.IsLinux() ? new PipeWirePulseBackend() : new OfflineAudioBackend());`.

- [ ] **Step 4: Run Speech tests to verify pass**

Run: `dotnet test --project OpenGrind.Speech.Tests`
Expected: PASS (0 failures).

- [ ] **Step 5: Commit**

```bash
git add windows/OpenGrind.Speech/ windows/OpenGrind.Speech.Tests/LinuxAudioTests.cs
git commit -m "feat(linux): add PipeWire/PulseAudio backend, IMicrophoneTap, and LinuxOutputRoutes"
```

---

### Task 6: Linux In-Process Software AEC (`libwebrtc-audio-processing`) and System Voice Fallback (`espeak-ng` / `speech-dispatcher`)

**Files:**
- Create: `linux/native/aec/opengrind_aec.cpp`
- Create: `linux/native/aec/build.sh`
- Create: `windows/OpenGrind.Speech/IO/Linux/WebRtcEchoCanceller.cs`
- Create: `windows/OpenGrind.Speech/IO/Linux/LinuxSystemVoiceEngine.cs`
- Create: `windows/OpenGrind.Speech.Tests/LinuxAecAndTtsTests.cs`

**Interfaces:**
- Consumes: `StreamingResampler`, `ISpeechEngine`, `WavFile` / PCM WAV parser
- Produces:
  - Native C ABI in `libopengrind_aec.so`: `og_aec_create(int sample_rate)`, `og_aec_process_render(void* handle, const float* samples_160)`, `og_aec_process_capture(void* handle, const float* mic_160, float* out_160)`, `og_aec_destroy(void* handle)`
  - `WebRtcEchoCanceller : IDisposable` (`TryCreate(out string? why)`, `AddReference(float[] samples16k)`, `Process(float[] block, int rate)` → `float[]?` at 16 kHz mono, 160-sample frames, matching `SoftwareEchoCanceller` API)
  - `LinuxSystemVoiceEngine : ISpeechEngine` (`DecodeWav(byte[] wav)` → `float[]` at 24 kHz mono, `Synthesize(string text, CancellationToken)` via `espeak-ng --stdout` or `speech-dispatcher`, `ListVoices()` → `List<(string Id, string Name)>`)

- [ ] **Step 1: Write failing unit tests in `windows/OpenGrind.Speech.Tests/LinuxAecAndTtsTests.cs`**

Cover:
1. `WebRtcEchoCancellerAttenuatesSyntheticEcho`: when `libopengrind_aec.so` is available, feeds 2 seconds of synthetic speech-like signal (sum of tones/noise) as both render reference and delayed mic capture (`delay = 20 ms`), asserts output RMS after convergence drops by >= 10 dB relative to input RMS!
2. `WebRtcEchoCancellerReturnsCleanReasonWhenNativeLibraryMissing`: calls `WebRtcEchoCanceller.TryCreate(out var why, libraryPath: "/nonexistent/libopengrind_aec.so")`, asserts returns `null` and `why` is non-empty (never crashes).
3. `LinuxSystemVoiceEngineDecodesAndResamplesWavTo24kHz`: builds an in-memory 16 kHz 16-bit mono PCM WAV (0.1 s tone), passes to `LinuxSystemVoiceEngine.DecodeWav(wav)`, asserts returned `float[]` length is ~2400 samples (24 kHz) and peak amplitude matches input.
4. `LinuxSystemVoiceEngineSynthesizesNonEmptyAudioWithEspeakNg`: when `espeak-ng` is installed, synthesizes `"Hello from OpenGrind"` via `LinuxSystemVoiceEngine`, asserts at least one non-empty `float[]` chunk is yielded with non-zero energy.
5. `LinuxSystemVoiceEngineDegradesQuietlyWhenMissing`: constructs engine with missing executable path, verifies `Synthesize` yields cleanly or throws a clear recoverable error handled by `LocalSpeechOutput` without crashing.

- [ ] **Step 2: Run tests to verify failure**

Run: `dotnet test --project OpenGrind.Speech.Tests --filter-class '*LinuxAecAndTtsTests*'`
Expected: FAIL to compile (`WebRtcEchoCanceller`, `LinuxSystemVoiceEngine` not defined).

- [ ] **Step 3: Build `linux/native/aec/opengrind_aec.cpp` and implement `WebRtcEchoCanceller.cs` + `LinuxSystemVoiceEngine.cs`**

- Install dev dependencies on devbox: `sudo apt-get install -y -qq libwebrtc-audio-processing-dev libpulse-dev espeak-ng`.
- `linux/native/aec/opengrind_aec.cpp`: ~70-line C++ wrapper exposing `extern "C"` `og_aec_create/process_render/process_capture/destroy` over `webrtc::AudioProcessing` (`0.3.1` API on Ubuntu 22.04/24.04 — `AudioProcessing::Create()`, `echo_cancellation()->Enable(true)`, `StreamConfig(16000, 1)`), compiled by `linux/native/aec/build.sh` into `libopengrind_aec.so` (and copied beside `OpenGrind.Speech` output when built).
- `WebRtcEchoCanceller.cs`: uses `NativeLibrary.TryLoad` + unmanaged function pointers (100% Native AOT compatible, no `DllImport` hard crash when missing!), 200 ms (3200-sample) capped reference queue under separate `referenceGate`, `StreamingResampler(rate, 16_000)`, 160-sample (10 ms) framing. Wire into `PipeWirePulseBackend` when `!systemEchoControl && Route != OutputRoute.Headphones`.
- `LinuxSystemVoiceEngine.cs`: runs `espeak-ng -v <voice> --stdout <text>` (stdin closed, arguments passed as `ProcessStartInfo.ArgumentList` — never shell-interpolated!) capturing WAV stdout, decoding 16-bit PCM RIFF/WAV chunks (any channel count/sample rate → mono 24 kHz via `StreamingResampler`), plus `ListVoices()` parsing `espeak-ng --voices=en`.

- [ ] **Step 4: Build `libopengrind_aec.so` and run Speech tests**

Run:
```bash
linux/native/aec/build.sh
dotnet test --project OpenGrind.Speech.Tests
```
Expected: ALL Speech tests PASS (including real synthetic echo cancellation >= 10 dB and real `espeak-ng` synthesis!).

- [ ] **Step 5: Commit**

```bash
git add linux/native/aec/ windows/OpenGrind.Speech/IO/Linux/ windows/OpenGrind.Speech.Tests/LinuxAecAndTtsTests.cs
git commit -m "feat(linux): add WebRTC software echo canceller and espeak-ng system voice fallback"
```

---

### Task 7: Full Milestone 1 Verification Gate

**Files:**
- No new source files; full verification across all `.NET 10` test projects, `check-docs`, and `check-parity`.

- [ ] **Step 1: Verify repo gates (`check_docs.py` and `check_parity.py`)**

Run:
```bash
python3 jobs/check-docs/check_docs.py
python3 jobs/check-parity/check_parity.py
```
Expected: Both exit 0 (`docs rule ok`, `references ok`, parity ok).

- [ ] **Step 2: Run every `.NET 10` test suite on Linux**

Run from `windows/`:
```bash
for proj in OpenGrind.Data.Tests OpenGrind.LLM.Tests OpenGrind.Dossier.Tests OpenGrind.Runner.Tests OpenGrind.Session.Tests OpenGrind.Speech.Tests OpenGrind.App.Tests; do
  MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 dotnet test --project "$proj" || exit 1
done
```
*(Also verify `OpenGrind.Core.Tests` if `.NET 10.0.2xx` is installed under `~/.dotnet` — Ubuntu apt's `10.0.115` hits a Roslyn 5.0.0 `CS0570` bug on pre-existing `PromptNameExtensions` `internal` C# 14 extension blocks.)*
Expected: Every test project builds cleanly with zero errors and passes 100% of active tests on Linux!

- [ ] **Step 3: Shut down MSBuild servers and verify clean `git status`**

Run:
```bash
dotnet build-server shutdown
git status -s
```
Expected: Clean working tree on our Linux feature branch, ready to plan and execute Milestone 2 (Avalonia "Signal" shell + CEF OSR + headless `xvfb-run` `ShellTour`).
