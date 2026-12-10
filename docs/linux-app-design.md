# OpenGrind Linux App — Design Document

## 1. Intent and Why

OpenGrind is a local-first desktop app for interview preparation on macOS (`mac/`, Swift 6 + SwiftUI) and Windows (`windows/`, C# / .NET 10 + WinUI 3). This design brings the **exact same UI ("Signal"), features, local code execution, local voice stack, and automated visual parity** natively to Linux.

A deep audit of the codebase (`docs/mac-and-windows-components.md`) shows that the Linux port does **not** require rewriting OpenGrind's domain logic:
- All five core C# libraries (`OpenGrind.Core`, `OpenGrind.Data`, `OpenGrind.LLM`, `OpenGrind.Dossier`, `OpenGrind.Session`) target plain `net10.0` with zero Win32 P/Invokes. Only four files in `Data`/`Session` (`Pointer.cs`, `SyncClient.cs`, `ClientVersion.cs`, `RecoveryReport.cs`) hardcode `"windows"` and need simple OS dispatch (`OperatingSystem.IsLinux()`).
- `OpenGrind.Runner` isolates Windows process/sandbox code inside `Platform/`, while `SQLiteJudge`, `Comparator`, `Apps/PackageStore`, `Apps/FrameworkRun`, and `formats/stacks.json` are already cross-platform.
- `OpenGrind.Speech` already runs Silero VAD, Smart Turn, Parakeet EOU, Parakeet TDT v2, and Pocket TTS on plain `net10.0` via `Microsoft.ML.OnnxRuntime` 1.32 (which ships `libonnxruntime.so` for `linux-x64` and `linux-arm64`), with 100/111 unit tests passing on Linux today.
- Of the 117 `OG_PURE`-tested files in `windows/OpenGrind.App`, **~63 files are strictly WinUI-free** and can be linked directly on Linux, while **~97% of `windows/OpenGrind.App` is imperative programmatic C#** (only 9 minimal `.xaml` files), making view porting mechanical.

By building a Linux Avalonia UI (Skia) shell in `linux/` on top of the existing `.NET 10` libraries, Linux gets exact parity with minimal duplication while preserving the repo's parity and documentation gates.

---

## 2. Goals, Non-Goals, and Anti-Goals

### Goals
- **Exact "Signal" UI and feature parity** across all 25 UI feature folders (`Home`, `Goal`, `Explore`, `Lists`, `Companies`, `Feed`, `Library`, `Question`, `Statement`, `SystemDesign`, `Setup`, `Room`, `Practice`, `Board`, `Rooms`, `Report`, `Report/Blocks`, `Share`, `Settings`, `Account`, `Onboarding`, `Search`, `Shell`, `Support`, `App`).
- **Identical visual polish on X11 and Wayland:** Opaque layered ink surfaces (no glass/blur), 5 live-switchable colour themes from `shared/look/themes.json`, live light/dark switching, Reduce Motion / `LowEndMachine`, custom controls (`Dropdown`, `ChoiceTrack`, `ResizableSplit`, `LoadingSkeleton`, `LoadingOrb`), bundled fonts/icons, and real-time Sam's Orb.
- **Full local web surfaces:** `shared/web/editor` (CodeMirror 6 + in-page Lezer Go-to-definition/Find-usages), `shared/web/board` (Excalidraw + deterministic board engine), and HTML/SVG statement & system design chapters.
- **Full local code runner:** Sandboxed execution for Python, JavaScript, Java, C++ (with `libc++` hardening + UBSan), SQL (in-process SQLite), and Apps tasks (Spring Boot, Django, Express), with system toolchain discovery, SHA-256-verified auto-download of pinned Linux runtimes for Python/Node/OpenJDK, and clear distro install guidance for `clang++` + `libc++`.
- **Full local voice stack:** On-device Silero VAD, Smart Turn, Parakeet EOU/TDT v2, Pocket TTS, voice cloning, native PipeWire and PulseAudio audio + AEC + headphone/speaker route detection, in-process WebRTC APM fallback, and `speech-dispatcher`/`espeak-ng` system voice fallback.
- **Automated visual and structural parity:** Headless `xvfb-run` execution of `ShellTour` (`1800 × 1000` and `1100 × 700`, `navigation-check.txt`, `caption-check.txt`) in PR CI, and full 84-stop `shared/tour.json` (`1512 × 945` light/dark) locally and weekly.
- **Self-contained distribution & updates:** AppImage and `.tar.gz` for `linux-x64` and `linux-arm64` targeting an **Ubuntu 22.04 LTS (`glibc 2.35`) / Debian 12 (`glibc 2.36`)** floor, XDG storage, `libsecret` key storage with file fallback, Google OAuth via `LoopbackRedirect`, and signed Linux update manifest (`formats/`) with atomic `$APPIMAGE` self-update built and published via `.github/workflows/release.yml`.

### Non-Goals
- Rewriting core engine, sync, LLM, dossier, or speech inference logic in another language.
- Refactoring `windows/OpenGrind.App`'s 1:1 file layout with `mac/` during this port.
- Building/hosting custom self-contained Linux LLVM + C sysroot archives for zero-prereq C++ on bare desktops.
- Porting `mac/Sources/OpenGrindCLI` in this effort.
- Global unfocused Push-to-Talk via XDG `GlobalShortcuts` (both Mac and Windows only trigger Push-to-Talk while OpenGrind has window focus).
- Distro-native packaging (`.deb`, `.rpm`, Flatpak, AUR) in the initial release.
- Requiring Native AOT (`PublishAot=true`) on day one (ship Trimmed ReadyToRun first while preserving `IsAotCompatible=true`).

### Anti-Goals
- Breaking `jobs/check-parity/check_parity.py`, `jobs/check-docs/check_docs.py`, or ongoing Mac/Windows PRs mid-port.
- Letting the Linux UI degrade into stock GTK/desktop chrome, blurry LCD-fringed web text, or broken z-order overlays behind web views.
- Shipping an X11-only child-window WebView hack that breaks under Wayland compositors.
- Silently disabling C++ hardening or shipping voice interviews without echo cancellation and headphone-vs-speaker detection.

---

## 3. Hard Repository Constraints

1. **Markdown & Reference Gate (`jobs/check-docs/check_docs.py`):** Tracked `.md` files are restricted to an allowlist (`docs/*.md` is allowed; no tracked `.md` files inside `linux/` or nested `docs/linux/` unless `check_docs.py` and `AGENTS.md` are updated together). All tracked text files must avoid banned numbered-decision/journal reference patterns. *(Design call: this spec lives at `docs/linux-app-design.md` to satisfy `check_docs.py`.)*
2. **Parity Gate (`parity.json`, `jobs/check-parity/check_parity.py`):**
   - `check_parity.py` stays 2-way (`mac` ↔ `windows`) during Milestones 1–5 so ongoing Mac/Windows PRs are never blocked mid-port. Full 3-way parity (`mac` ↔ `windows` ↔ `linux`) activates after Milestone 5 completes, treating shared/linked strictly pure files as satisfying Linux parity without duplication.
   - `windows/**/Platform/**`, `windows/OpenGrind.Speech/**`, and `windows/**/*.csproj`/`*.slnx`/`*.props` are already `windowsOnly`, so adding Linux platform files inside `windows/OpenGrind.Runner/Platform/` and `windows/OpenGrind.Speech/IO/` passes `check_parity.py` untouched. *(Design call: keep Linux Runner/Speech platform files there so `windows/OpenGrind.slnx` builds and tests cleanly on both Linux and Windows.)*
   - The small set of twinned files outside `Platform/` that need Linux OS dispatch — `Pointer.cs`, `SyncClient.cs`, `ClientVersion.cs`, `RecoveryReport.cs` (hardcoded `"windows"`) and `TraceRecorder+Java.cs`, `TraceRecorder+Cpp.cs`, `Workspace.cs`, `Apps/PackageStore.cs`, `LanguageAdapters.cs` — land cleanly in Milestone 1 with `Parity: windows only, <why>` commit trailers (or matching Mac alignment where appropriate).
3. **Single Source of Truth (`formats/`, `shared/`):** Never duplicate `shared/` or `formats/` into `linux/` source control; reference `../../shared/` and `../../formats/` directly from `.csproj` files. Any format change (`formats/linux-update.schema.json`, `formats/server.schema.json`, `formats/server.json`) is made in `formats/` first, verified by `jobs/verify/formats.py`, and synced to Mac copies via `jobs/local/local.sh sync`.
4. **`.NET 10` Build Standards (`windows/Directory.Build.props`, `windows/global.json`):** `net10.0`, `Nullable=enable`, `InvariantGlobalization=true`, `IsAotCompatible=true`, strict `WarningsAsErrors` (nullable, `CS4014`, `CS8509`, `CS8524`, `IL2xxx`/`IL3xxx`, `SYSLIB1xxx`), `xunit.v3` on `Microsoft.Testing.Platform`.
5. **Repo Rules (`AGENTS.md`):** Never commit keys/secrets, never name/link external sites, never spend paid AI keys on tests, never show fabricated data outside tour/sample fixtures, and update docs (`docs/releasing.md`, `docs/two-apps.md`) and diagrams (`jobs/local/local.sh diagrams`) in the same change when release flows or diagrams change.

---

## 4. Approaches Considered

| Approach | Summary | Trade-offs | Decision |
|---|---|---|---|
| **A. `.NET 10` Shared Libraries + Avalonia UI (Skia) + CEF OSR** | Add `linux/` referencing existing `net10.0` `OpenGrind.*` libraries and linking the ~63 strictly WinUI-free files from `windows/OpenGrind.App`; port UI views in `linux/OpenGrind.App` mirroring `windows/OpenGrind.App`'s exact folder/file names; host CodeMirror/Excalidraw/Statements via CEF Off-Screen Rendering; render Sam's Orb via SkSL; native PipeWire/PulseAudio + WebRTC APM; Bubblewrap sandbox. | **Pros:** Maximizes reuse (~100% of logic/ONNX/SQL/Apps + ~63 pure UI files); keeps `windows/OpenGrind.App` 1:1 with `mac/` untouched; ~97% imperative C# structure ports mechanically from Windows; CEF OSR works identically on X11, Wayland, and headless `xvfb-run` with zero airspace bugs and Mac-like rounded corners; single Skia pipeline renders UI, CEF, and Sam's Orb cleanly for `WindowSnapshot`.<br>**Cons:** Larger bundle size due to CEF (~80–120 MB compressed); requires careful CEF OSR input/IME/DPI forwarding; initial ReadyToRun instead of Native AOT until CEF interop is AOT-proven. | **Chosen** |
| **B. `.NET 10` Backend + Web UI Shell (Photino / Electron / CEF HTML)** | Keep `.NET 10` backend as a local IPC server and rewrite the entire Signal UI in HTML/CSS/TypeScript. | **Pros:** Web layout/CSS familiarity.<br>**Cons:** Rewrites all 25 screens and custom controls from scratch; abandons C# twin structure and pure UI reuse; adds IPC overhead for audio meters, Sam's Orb, and split-pane dragging. | Rejected |
| **C. Separate Native Stack (Rust + GTK4/Slint/Tauri)** | Build an independent Linux app in Rust. | **Pros:** Small native binaries, native GTK4/Wayland.<br>**Cons:** Duplicates the entire interview engine, SQLite shard sync, LLM clients, dossier parser, code runner, and ONNX speech pipeline across a third language. | Rejected |

### Key Subsystem Trade-Offs Decided
- **UI Logic Reuse & Parity Timing:** Keep `windows/OpenGrind.App` untouched; link only the ~63 strictly WinUI-free files (never linking the 54 mixed `#if !OG_PURE` WinUI files or DirectX `SamOrbRenderer.cs`), port those 54 mixed files in `linux/OpenGrind.App`, and enable 3-way `check_parity.py` only after Milestone 5 completes.
- **WebView:** Embedded Chromium (CEF) in **Off-Screen Rendering (OSR)** mode over native child-window CEF (fragile Wayland subsurfaces, airspace z-order bugs) and WebKitGTK (GTK/Wayland quirks, rendering drift from WebView2).
- **Audio & AEC:** **Native PipeWire and PulseAudio backend** (both first-class for the Ubuntu 22.04–24.04+ range; built-in WebRTC AEC, sink-port headphone detection, accurate `OutputLatencySeconds`) + bundled **`libwebrtc-audio-processing`** in-process fallback + **`speech-dispatcher`/`espeak-ng`** fallback, chosen over MiniAudio/PortAudio because Windows' `SoftwareEchoCanceller.cs` wraps Windows COM `mfwmaaec.dll`.
- **Sam's Orb:** **SkSL (`SKRuntimeEffect`)** inside Avalonia's Skia pipeline over a dedicated raw OpenGL/Vulkan thread.
- **Window Chrome:** **Custom CSD** (`ExtendClientAreaToDecorationsHint`) with **fixed right-side caption buttons** in the 52 px top row (matching Windows' `CaptionArea.KeepClear` and `caption-check.txt`), automatically hidden on tiling WMs.
- **Typography & Icons:** **Bundled Inter (OFL) + Cascadia Mono (OFL) + Fluent System Icons (MIT TTF) + `OpenGrindSymbols.ttf`** over distro system fonts.
- **Code Runner Sandbox & Runtimes:** **Bubblewrap (`bwrap`) + `rlimit`/process-group** (with `rlimit` + temp `HOME` fallback); system toolchains first + **auto-download of pinned Linux `.tar.xz`/`.tar.gz` runtimes for Python, Node, and OpenJDK**; **system `clang++` + `libc++-dev`** (with `-stdlib=libc++` and clear distro install hint in `StartSheet`/`RuntimeProblem`) for C++, avoiding 600–800 MB upstream LLVM tarballs that lack a C sysroot.
- **Minimum OS Baseline:** **Ubuntu 22.04 LTS (`glibc 2.35`) / Debian 12 (`glibc 2.36`)** floor for both `linux-x64` and `linux-arm64`, built inside pinned `ubuntu:22.04` containers.
- **Compilation, Updates & Releases:** **Trimmed ReadyToRun self-contained** (keeping `IsAotCompatible=true`), shipped as **AppImage** and **`.tar.gz`**; new Ed25519-signed Linux update manifest schema in `formats/` (`apps.linux.update` on GitHub Releases) signed by a dedicated Linux release key in `formats/server.json`; built, signed, and uploaded via `.github/workflows/release.yml`.
- **CI Scope:** PR CI on `ubuntu-latest` (`x64`) runs `dotnet test` + offline `ShellTour` (`navigation-check.txt`, `caption-check.txt`); full 84-stop `SharedTour` runs locally and on the weekly CI workflow; `arm64` builds/tests weekly and at release.

---

## 5. Architecture of the Linux App

### 5.1 Repository and Project Layout

```
linux/
  OpenGrind.Linux.slnx               # References ../windows/OpenGrind.{Core,Data,Dossier,LLM,Runner,Session,Speech} + Linux App & Tests
  Directory.Build.props              # Mirrors windows/Directory.Build.props (net10.0, Nullable, AOT-compatible warnings, xunit.v3)
  global.json                        # SDK 10.0.100 + Microsoft.Testing.Platform test runner
  OpenGrind.App/
    OpenGrind.App.csproj             # Avalonia 11 + SkiaSharp + Markdig + CEF OSR + links ~63 strictly WinUI-free files + embeds shared/ & formats/
    App.axaml / App.axaml.cs
    OpenGrindApp.cs                  # MainWindow (placement, min size 1100x680, default 1512x945, async close interception)
    Assets/
      Fonts/                         # Inter (OFL), CascadiaMono (OFL, linked from windows/OpenGrind.App/Assets/Fonts), FluentSystemIcons (MIT), OpenGrindSymbols.ttf
      Icons/                         # PNG icon scales generated from mac/scripts/app/icon/icon.svg
    Platform/                        # Linux-only UI/OS glue (twin role of windows/OpenGrind.App/Platform/)
    <25 feature folders>/            # Exact folder & file names matching mac/Sources/OpenGrindApp/ and windows/OpenGrind.App/
  OpenGrind.App.Tests/               # Linux-specific UI/platform tests (CSD layout, caption overlap, SkSL uniforms, CEF bridge, secrets, update manifest verification)
  tools/
    package.sh                       # Drives pinned ubuntu:22.04 container builds for linux-x64 & linux-arm64 AppImage, .tar.gz, and signed update manifest
    bundle-shards.sh                 # Fetches live catalog shards into Resources/Shards (uncommitted)
    tour.sh                          # Runs SharedTour & ShellTour headlessly under xvfb-run
    make-logos.py                    # Generates Linux hicolor PNG icons from mac/scripts/app/icon/icon.svg
```

- **Shared `.NET 10` libraries (`windows/`):**
  - `OpenGrind.Core`, `OpenGrind.LLM`, `OpenGrind.Dossier`: zero changes needed.
  - `OpenGrind.Data` & `OpenGrind.Session`: update the 4 files that hardcode `"windows"` (`Pointer.cs`, `SyncClient.cs`, `ClientVersion.cs`, `RecoveryReport.cs`) to resolve `"linux"` vs `"windows"` via `OperatingSystem.IsLinux()` (and verify `DataHome.Root` yields `$XDG_DATA_HOME/OpenGrind`).
  - `OpenGrind.Runner`: add Linux implementations under `windows/OpenGrind.Runner/Platform/` (already `windowsOnly`) plus the small cross-platform fixes (`TraceRecorder+Java.cs`, `TraceRecorder+Cpp.cs`, `Workspace.cs`, `Apps/PackageStore.cs`, `LanguageAdapters.cs`, `Signals.cs`).
  - `OpenGrind.Speech`: add Linux audio/AEC implementations under `windows/OpenGrind.Speech/IO/` (already `windowsOnly`), wired in `WindowsSpeechStack` when `OperatingSystem.IsLinux()`.
  - `windows/OpenGrind.App`: stays completely untouched. `linux/OpenGrind.App.csproj` links only the **~63 strictly WinUI-free files** (such as `SamOrbMotion.cs`, `ColorTheme.cs`, `LaunchOptions.cs`, `StartUp.cs`, `LocalDefaults.cs`, `Observable.cs`, `WhileShown.cs`, `MainActor.cs`, `Format.cs`, `CardText.cs`, `DemoInterview.cs`, `ReportDocument.cs`, `ReportMarkdown.cs`, `MarkdownHTML.cs`, `CodeColours.cs`, `SQLStatementHTML.cs`, `EditorBridge.cs`, `BoardBridge.cs`, `WebKeysAndMenus.cs`, etc.), while the **54 mixed `#if !OG_PURE` files** (plus `SamOrbRenderer.cs`) and all other WinUI screens have clean Avalonia twins inside `linux/OpenGrind.App/`.

### 5.2 UI Shell, Signal Design System, and Platform Glue (`linux/OpenGrind.App/`)

- **Startup & Lifecycle (`StartUp`, `MainWindow`, `SingleWindow`):**
  - Exact boot order: `ThreadPool.SetMinThreads(>=16, io)` → `SingleWindow.HandOff(dataRoot)` (Unix domain socket + lockfile in `$XDG_RUNTIME_DIR` or `/tmp` keyed by `SHA256(dataRoot)[..12]`, forwarding focus/activation to the running instance) → `LaunchGuard.Begin()` → `SparkleUpdater.Start()` → stop if Recovery → `UserStore.Open` → async `OpenCatalog` → `FirstScreenShown()` → background `SyncCatalog()`.
  - Window defaults to `1512 × 945` (min `1100 × 680`, clamped to display work area). `LocalDefaults` (`defaults.json`) persists `"window.placement"`: *(Design call)* full `x,y,w,h,maximized` on X11, and `w,h,maximized` on Wayland where compositors own positioning.
  - Async `Window.Closing` cancellation invokes `app.ShouldQuit()` (`PrepareForQuit(12s)`), showing an Avalonia confirmation dialog if a Build/Codebase draft fails to flush.
- **Custom CSD Title Bar (`Platform/WindowChrome.cs`, `Platform/CaptionArea.cs`, `Platform/TopRow.cs`):**
  - Uses Avalonia `ExtendClientAreaToDecorationsHint = true` with `ExtendClientAreaChromeHints = NoChrome` and renders OpenGrind's minimize/maximize/close buttons in the top-right `138 × 48` zone of the 52 px top row, painted from `Palette`.
  - Empty areas of the top 52 px row and sidebar call `BeginMoveDrag` on pointer down and toggle maximize on double-click; interactive controls in `TopRow` handle pointer events normally.
  - Top-right library controls apply `CaptionArea.KeepClear` (matching Windows' capped margin shift) and `CaptionArea.Overlaps` drives `caption-check.txt`.
  - **Tiling WM fallback:** Detects tiling WMs (`XDG_CURRENT_DESKTOP` / `DESKTOP_SESSION` matching `sway`, `Hyprland`, `i3`, `bspwm`, `awesome`, `dwm`, `qtile`, `river`, `niri`, `xmonad`, `herbstluftwm`, or `OPENGRIND_NO_CSD=1`), hides the app-drawn caption buttons, and sets `CaptionArea.ButtonsWidth = 0` so top-right controls reclaim the full width.
- **Themes, Fonts, Icons, and Motion:**
  - `Support/Theme.cs` reads `shared/look/themes.json` directly, allocates one shared mutable `SolidColorBrush` / `LinearGradientBrush` per `Palette` token, and mutates them in-place on `Palette.Apply(dark)` + `Palette.Changed` (exact Windows pattern).
  - Live OS dark/light detection and Reduce Motion subscribe to XDG Desktop Portal (`org.freedesktop.portal.Settings`: `color-scheme` and `org.gnome.desktop.interface` `enable-animations`) over D-Bus.
  - `Platform/Typefaces.cs` loads bundled `Inter` (display tracking `-3.5%`, line height `1.19×`, optical weights matched to SF Pro/Segoe) and `CascadiaMono.ttf` (plus WOFF2 statement cuts from `windows/tools/fonts/page_mono.py`).
  - `Platform/Symbols.cs` maps the ~120 SF Symbol names to bundled **Fluent System Icons (MIT TTF)** + `OpenGrindSymbols.ttf` (`pulse`, `waveform`, `personCircle`), keeping identical `Ui.Image("<sf-name>", ...)` call sites.
  - `Platform/GraphicsAdapter.cs` detects Mesa software rasterizers (`llvmpipe`, `softpipe`, `swrast`, `LIBGL_ALWAYS_SOFTWARE=1`) and feeds `LowEndMachine` / `ReduceAnimations` identically to Windows' DXGI check.
  - Modal sheets (`SheetDialog` / `AccountSheets`) use a window-local dimmed overlay layer inside `RootView` (no 1-dialog OS limit; clean `-2.png` snapshots). `Dropdown` renders as a borderless overlay popup inside `MainWindow` (avoiding Wayland popup positioning quirks and ensuring snapshot capture).
- **Sam's Orb (`Support/SamOrbRenderer.cs`, `Support/SamOrbShader.cs`):**
  - Reuses linked `SamOrbMotion.cs` line-for-line with the exact 40-float (160-byte) `OrbUniforms` layout.
  - Ports the 210-line Ashima 3D Simplex noise fragment shader to **SkSL (`SKRuntimeEffect`)** rendered via an Avalonia `ICustomDrawOperation` paced by `TopLevel.RequestAnimationFrame` (60/120 Hz active, 30 Hz breathing, paused when covered or Reduce Motion settled).
  - Fallback: flat gradient sphere if `SKRuntimeEffect` compilation fails.
  - `SnapshotImage(settled: true)` renders the same `SKRuntimeEffect` into an offscreen `SKSurface` (`Bgra8888`, premultiplied) for still marks and `WindowSnapshot`.
- **Keyboard Shortcuts & Push-to-Talk:**
  - Adopts Windows' `Ctrl`/`Alt`/`Shift` shortcut map (`OpenGrindCommands`) and `RoomKeys` interception table.
  - *(Design call)* Because **CEF runs in OSR mode**, Avalonia receives every OS key event before forwarding to CEF: room shortcuts and focused Push-to-Talk modifier keys (Right `Alt`, Right `Ctrl`, etc.) work uniformly on both Wayland and X11 even while the editor or whiteboard has keyboard focus, matching Mac and Windows focused-only PTT with zero extra permissions.

### 5.3 Embedded Chromium (CEF OSR) WebView Layer

- **Shared CEF Host (`Platform/WebPage.cs`):**
  - Single CEF initialization per process (`--disable-lcd-text` for greyscale text matching WKWebView/WebView2, private cache under `<DataRoot>/CEF`, pinch-zoom disabled on board, devtools/autofill/navigation shortcuts disabled).
  - Custom scheme handler serves `Resources/Editor` at `https://editor.opengrind.invalid/` and `Resources/Board` at `https://board.opengrind.invalid/` offline with strict CSP preserved.
  - Paints CEF `OnPaint` BGRA dirty rects into an Avalonia `WriteableBitmap` clipped to the panel's `12 pt` rounded corners (matching Mac WKWebView).
  - Forwards Avalonia pointer, touch/pen pressure, wheel, keyboard, clipboard, and IME composition events into CEF (`SendMouseMoveEvent`, `SendMouseClickEvent`, `SendMouseWheelEvent`, `SendKeyEvent`, `ImeSetComposition`/`ImeCommitText`), scaling cleanly for fractional HiDPI.
- **JS ↔ Native Bridge:**
  - Document-start script installs the `window.webkit.messageHandlers` `Proxy` shim forwarding to CEF's JS message binding (`opengrind`, `opengrindReply`, `opengrindRoomKey`, `opengrindPageDrawn`, `scrollWheel`, `statementHeight`, `expandFigure`, `codeLanguage`, `copyCode`) so `shared/web/editor` and `shared/web/board` run unmodified.
  - Reuses Windows' `opengrindReply` async IIFE `TaskCompletionSource` bridge for `BoardController` (`board.call`, `snapshotNow`), `WebMenu.Keep` for trimmed right-click menus (`Go to definition` / `Find usages` in project rooms), `WebPage.ForScheme` for dark-mode + inline base64 `CascadiaMono-Page-*.woff2` injection on statement/system-design HTML pages, 2-rAF anti-flash opacity reveal, 1-second `WebPage.Leaving` teardown for off-screen statement/chapter pages, and 3/min renderer crash rebuild.
  - `EditorPanelBody` keeps both editor and board CEF controls mounted (`IsVisible = false`, never detached) across Tabs/Stacked/Side-by-Side switches so undo history and zoom persist.

### 5.4 Linux Code Runner (`windows/OpenGrind.Runner/Platform/`)

- **Process Spawning & Supervision (`ChildProcess` Linux path):**
  - Spawns child processes in a dedicated process group (`setpgid(0, 0)`), closing inherited FDs (`close_range` / `O_CLOEXEC`), resetting signals/masks, binding stdin=`/dev/null` and stdout/stderr files, setting `nice(10)`, `RLIMIT_CPU` (`cpuSeconds`), and `RLIMIT_STACK` (64 MiB).
  - Clean POSIX env: `PATH=/usr/local/bin:/usr/bin:/bin`, `HOME=<workspace>`, `TMPDIR=<workspace>`, `LANG=en_US.UTF-8`, `LC_ALL=en_US.UTF-8`.
  - `GroupFootprint()` sums RSS/PSS across all PIDs in the process group via `/proc/<pid>/smaps_rollup` (falling back to `/proc/<pid>/statm`) on the existing 5 ms / 20 ms `Supervision.Supervise` loop.
  - `PollExit()` / `KillGroup()` uses `waitid(P_PID, pid, ..., WEXITED | WNOHANG | WNOWAIT)` + `kill(-pid, SIGKILL)` + `waitpid` (preventing PID reuse races, matching Mac).
  - `Signals.cs` uses real Linux signal numbers (`SIGBUS = 7`, `WIFSIGNALED`/`WTERMSIG`).
- **Sandboxing (`Sandbox` Linux path):**
  - Primary sandbox uses **Bubblewrap (`bwrap`)** when available and unprivileged user namespaces succeed (`Sandbox.IsAvailable()` probes `bwrap --unshare-net --ro-bind / / --bind <tmp> <tmp> -- /bin/sh -c 'echo ok > ...'`):
    - `--unshare-net` (blocks all TCP/UDP/loopback networking), `--die-with-parent`, `--new-session`.
    - `--ro-bind / /`, `--dev /dev`, `--proc /proc`, `--tmpfs /tmp`, `--bind <realpath(workspace)> <realpath(workspace)>` (writes allowed exclusively in workspace and `/dev/null`).
    - Process-creation cap when `!allowProcessCreation`: `RLIMIT_NPROC` or a small seccomp-bpf filter passed via `--seccomp <fd>` denying `fork`/`vfork` and `clone`/`clone3` without `CLONE_THREAD` (so Python/Java/Node worker threads still run while child processes are blocked).
  - **Automatic fallback:** When `bwrap` is absent or user namespaces are restricted (e.g., hardened Ubuntu AppArmor profiles or nested containers), falls back cleanly to `rlimit` + process group + `PR_SET_NO_NEW_PRIVS` + isolated temp `HOME`/`TMPDIR` inside workspace, logging the fallback.
- **Toolchains, Pinned Runtimes, and C++ `libc++`:**
  - `ToolchainLocator` searches `:`-separated `PATH` + standard Linux locations (`/usr/local/bin`, `/usr/bin`, `~/.nvm`, `~/.volta`, `/usr/lib/jvm/*`, `JAVA_HOME`) + `RuntimeStore.Shared.ReadyExecutables(lang)`.
  - **Auto-downloaded runtimes (Python, Node, OpenJDK):** `Runtimes.cs` adds pinned Linux `x64` and `arm64` entries for Python (`python-build-standalone`), Node.js (`.tar.xz`), and OpenJDK (`.tar.gz`), extends extraction to `.tar.gz`/`.tar.xz` (`SharpCompress` + `System.Formats.Tar`) preserving POSIX executable mode bits, and stores SHA-256-verified runtimes under `$XDG_DATA_HOME/OpenGrind/runtimes/<lang>/<version>/`.
  - **C++ (`clang++` + `libc++`):** Because upstream Linux LLVM tarballs are 600–800 MB and ship no C sysroot (`stdio.h`/`crt1.o`/`libc.so`), C++ is discovered from the host rather than auto-downloaded. `Executables.CompileFlags` passes `-stdlib=libc++` on Linux (matching `jobs/verify/runner.py`) so `shared/harness/opengrind_hardening.hpp` compiles cleanly; `ToolchainLocator.Cpp` probes that `clang++ -stdlib=libc++ -fsanitize=undefined` links and runs. When missing, `LocalCodeRunner.RuntimeProblem` and `StartSheet` display a clear distro install hint (e.g., `apt install clang libc++-dev libc++abi-dev` / `dnf install clang libcxx-devel` / `pacman -S clang libc++`), matching Mac's Xcode CLT prompt.
  - Apps framework tasks (`Spring Boot`, `Django`, `Express`) reuse `formats/stacks.json`, `PackageStore`, and `FrameworkRun` untouched (`Links.Directory` already creates POSIX symlinks off Windows).

### 5.5 Linux Speech Stack (`windows/OpenGrind.Speech/IO/` + `linux/OpenGrind.App/Platform/`)

- **Zero-change ONNX Engine:** `OnnxModel`, `SileroVoiceModel`, `SmartTurnDetector`, `ParakeetEouTranscriber`, `ParakeetTdtTranscriber`, `PocketTts`, `SpeechModelManager`, `formats/models.json`, `SpeechPipeline`, `VoiceActivityTracker`, `LocalSpeechOutput`, `PhraseCache`, `VoiceClip`, `TimeStretcher`, and `StreamingResampler` all run unmodified on Linux `x64` and `arm64` via `Microsoft.ML.OnnxRuntime` 1.32.
- **Native PipeWire and PulseAudio Backend (`PipeWirePulseBackend : IAudioBackend`):**
  - Supports **both PulseAudio (Ubuntu 22.04 LTS default) and PipeWire (Ubuntu 24.04+/Fedora default)** as first-class audio servers (note: PipeWire's `pipewire-pulse` compatibility layer also lets a PulseAudio client operate seamlessly on both when desired, with optional direct PipeWire stream properties for native echo-cancel nodes).
  - Plays 24 kHz mono blocks pulled in 480-sample (20 ms) increments, resampled to the sink mix rate, reporting real stream latency (`OutputLatencySeconds`) for `OutputEnvelope` and `HeardText`.
  - Captures mono `float[]` blocks for `SpeechPipeline`, requesting server-side WebRTC echo cancellation (`media.role=phone` / `filter.want=echo-cancel`) when active output is speakers.
  - Subscribes to sink/port hotplug notifications (`Rebuilt` + `RouteChanged`) and classifies `OutputRoute.Headphones` (`analog-output-headphones`, `headset`, Bluetooth A2DP/HFP) vs `OutputRoute.Speakers` (`analog-output-speaker`, HDMI) vs `Unknown` for both `IAudioBackend.Route` and `OutputRoutes` (`OutputRouteWatcher`).
- **In-Process Software AEC Fallback (`WebRtcEchoCanceller`):**
  - Uses bundled `libwebrtc-audio-processing` (compiled against the `ubuntu:22.04` / `glibc 2.35` baseline; 16 kHz mono, 10 ms / 160-sample frames) whenever server-side AEC is unavailable and `Route != OutputRoute.Headphones`.
  - Feeds the echo reference directly from the playback render pull callback (tracking actual speaker timing, never early `AudioIO.Schedule` calls), matching `WasapiBackend`.
- **Plain Microphone Tap, Clip Player, and System Voice Fallback:**
  - Extracts `IMicrophoneTap` behind a platform factory so `MicrophoneLevelMeter` and `VoiceRecorder` capture raw mic audio (bypassing AEC/NS/AGC so voice cloning is clean), and wires `SpeakerClipPlayer` through `IAudioBackend`.
  - `LinuxSystemVoiceEngine` (`ISpeechEngine`) synthesizes fallback system speech via `speech-dispatcher` (`spd-say`/libspeechd) or `espeak-ng --stdout` WAV piped into existing `SystemVoiceEngine.Decode(byte[] wav)` (24 kHz mono resample), and populates `VoiceCatalog.SystemVoices()`.
  - `MicrophonePrivacy` already returns `Authorized` on Linux; error/guidance strings use Linux desktop wording.

### 5.6 Persistence, Secrets, Google Sign-In, Signed Updates, and Release Packaging

- **Persistence:** `$XDG_DATA_HOME/OpenGrind` (`~/.local/share/OpenGrind`, already returned by `DataHome.Root` on Linux), overridable via `--data-root=<folder>`. Identical layout (`catalog.db`, `user.db`, `backups/`, `shards/`, `settings.json`, `defaults.json`, `sessions/`, `build-drafts/`, `system-design/`, `tests/`, `models/`, `voices/`, `runtimes/`, `packages/`, `CEF/`, `log.txt`).
- **Secrets (`Platform/CredentialStore.cs`):** Implements `ISecretBackend` and `IAccountStoring` against Freedesktop Secret Service (`libsecret-1.so.0` — works with GNOME Keyring and KWallet), automatically falling back to an owner-only (`0600`) file under `$XDG_DATA_HOME/OpenGrind/.secrets` on headless/minimal desktops without a Secret Service daemon. Tours keep `UsesKeychain == false` (`InMemorySecretBackend` / `InMemoryAccountStore`).
- **Google Sign-In (`Account/GoogleWebSignIn.cs`):** Reuses `OpenGrind.Session`'s existing pure managed `LoopbackRedirect` (`http://127.0.0.1:<ephemeral>/`) + `GoogleDesktopClient` and opens the auth URL via `xdg-open` (zero `.desktop` URL scheme registration required).
- **Signed Linux Update Manifest & Self-Update (`formats/`, `App/SparkleUpdater.cs`, `Platform/PackageUpdates.cs`, `jobs/publish/apps.json`):**
  - **New format schema (`formats/linux-update.schema.json`):** Defines a compact JSON manifest hosted on GitHub Releases (pointed to by `apps.linux.update` in `jobs/publish/apps.json`, e.g., `https://github.com/opengrindhq/opengrind/releases/latest/download/linux-update.json`) containing `version`, per-arch (`x64`, `arm64`) `appimage` (`url`, `size`, `sha256`) and `tarball` (`url`, `size`, `sha256`), and an Ed25519 signature envelope (`"opengrind-linux-update-v1\n" + payload`). Verified by `jobs/verify/formats.py`.
  - **Dedicated Trust Root:** Adds `linuxReleaseKeys` (Ed25519 public key array, supporting key rotation just like `pointerKeys`) to `formats/server.schema.json` and `formats/server.json` (synced to Mac's copy via `local.sh sync`), keeping release-signing trust cleanly separated from the Publisher's `pointerKeys` (matching Sparkle's separate Ed25519 key on Mac).
  - **Client Behavior:** `UpdateBanner` (`Available`) and `RequiredUpdateView` (`Required`) trigger from `latest.json` (`apps.linux`). When `$APPIMAGE` is set and writable, `CheckNow()` fetches `apps.linux.update`, verifies its Ed25519 signature against `linuxReleaseKeys`, downloads the matching `x64`/`arm64` AppImage to a sibling `.part` file, verifies exact size and SHA-256, marks `+x`, atomically `rename()`s over `$APPIMAGE`, and prompts/relaunches. For `.tar.gz` or read-only installs, opens the release download URL via `xdg-open`.
- **Minimum Baseline, Packaging & Release Pipeline (`linux/tools/package.sh`, `.github/workflows/release.yml`, `docs/releasing.md`):**
  - **Minimum Baseline:** **Ubuntu 22.04 LTS (`glibc 2.35`) / Debian 12 (`glibc 2.36`)** for both `linux-x64` and `linux-arm64`.
  - `linux/tools/package.sh` builds inside pinned **`ubuntu:22.04`** containers (`linux/amd64` and `linux/arm64`) so all ReadyToRun `.NET 10` binaries, `libwebrtc-audio-processing`, native audio shims, and AppImage runtime link strictly against `glibc <= 2.35`.
  - Publishes self-contained Trimmed ReadyToRun (`PublishReadyToRun=true`, `PublishTrimmed=true`, keeping `IsAotCompatible=true` checked via `aot-probe`), injecting `OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET` at package time (matching `windows/tools/package.ps1`, never committed), bundling CEF runtime/locales/paks, `libonnxruntime.so`, `libwebrtc-audio-processing`, bundled fonts (`Inter`, `CascadiaMono`, `FluentSystemIcons`, `OpenGrindSymbols.ttf`), `shared/web/{editor,board}`, `shared/harness`, bundled catalog shards (`Resources/Shards`), `.desktop` launcher, and hicolor PNG icons into **AppImage** and **`.tar.gz`**.
  - `.github/workflows/release.yml` adds Linux `x64` and `arm64` build jobs (using the `release` GitHub Environment for `OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET` and the Linux Ed25519 release signing key), generates and signs `linux-update.json`, and attaches both architectures' AppImages, `.tar.gz` archives, and `linux-update.json` to the GitHub Release alongside the Mac artifacts (updating `docs/releasing.md` in the same change).

### 5.7 Automated Visual & Structural Parity (`SharedTour`, `ShellTour`, CI)

- **Headless Tour (`linux/tools/tour.sh`):** Runs `OpenGrind --tour=shared/tour.json --snapshots=<dir>` and `--shell-tour --tour-others --snapshots=<dir>` under `xvfb-run` (with `--data-root` auto-isolated in `/tmp/OpenGrind-tour-<pid>`, `UsesKeychain = false`, `ResumesDownloads = false`, `HomeArtClock.Still = true`).
- **`WindowSnapshot`:** Because Avalonia renders UI, CEF OSR bitmaps, and SkSL Sam's Orb in a single Skia scene graph, `WindowSnapshot` renders `RootView` directly to an offscreen `RenderTargetBitmap` at exact `1512 × 945` DIPs (plus separate `-2.png` for modal sheets/dialogs/popovers and `CaptionArea.StandIn()` when caption buttons are hidden on headless Xvfb), producing pixel-comparable PNGs alongside `tour.txt`, `navigation-check.txt`, and `caption-check.txt`.
- **CI & `local.sh`:**
  - **PR CI (`.github/workflows/ci.yml`, `jobs/local/ci_plan.py`):** Runs on `ubuntu-latest` (`x64`) whenever `linux/`, `windows/OpenGrind.Runner/Platform/`, `windows/OpenGrind.Speech/`, `shared/`, or `formats/` change — executing `dotnet test --solution linux/OpenGrind.Linux.slnx` plus lightweight **offline `ShellTour`** under `xvfb-run` (verifying zero failures in `navigation-check.txt` and zero overlaps in `caption-check.txt`, with no live network/speech-model downloads required).
  - **Weekly & Local Sign-Off:** The full 84-stop `SharedTour` (with live shards, assessment catalog, and speech models) runs locally via `linux/tools/tour.sh` and on the weekly CI workflow; `arm64` builds and tests run weekly (`ubuntu-24.04-arm`) and in `.github/workflows/release.yml`.
  - **Parity Graduation:** Once Milestone 5 finishes, extend `jobs/check-parity/check_parity.py` and `parity.json` to 3-way enforcement (`mac` ↔ `windows` ↔ `linux`), allowing linked strictly pure `windows/OpenGrind.App` files to satisfy Linux parity without duplication.

---

## 6. Phased Milestones

1. **Milestone 1 — Linux Runner, Data/Session OS Dispatch & Speech Backends Green on `.NET 10`**
   - Fix the 4 hardcoded `"windows"` platform strings (`Pointer.cs`, `SyncClient.cs`, `ClientVersion.cs`, `RecoveryReport.cs`) and the ~5 non-`Platform/` Windows-isms in `OpenGrind.Runner`.
   - Implement Linux `ChildProcess`, `Sandbox` (`bwrap` + seccomp/rlimit fallback), `Signals`, `Toolchain`, `Runtimes` (`.tar.xz`/`.tar.gz` for Python, Node, OpenJDK; system `clang++ -stdlib=libc++` discovery + distro install hint).
   - Implement `PipeWirePulseBackend` (first-class PulseAudio & PipeWire), `WebRtcEchoCanceller` (`libwebrtc-audio-processing`), `IMicrophoneTap`, `OutputRoutes`, and `LinuxSystemVoiceEngine` in `OpenGrind.Speech`.
   - Gate: `dotnet test --solution windows/OpenGrind.slnx` passes on Linux with real Python/JS/Java/C++/SQL/Apps execution tests and ONNX speech tests green.
2. **Milestone 2 — Avalonia "Signal" Shell, Core Library Screens, CEF OSR, and Headless Tour Harness**
   - Scaffold `linux/OpenGrind.Linux.slnx` and `linux/OpenGrind.App` linking only the ~63 strictly WinUI-free files; build `Theme`/`Palette`, `Typefaces` (Inter + Cascadia Mono), `Symbols` (Fluent System Icons + `OpenGrindSymbols`), `Components`/`GrindComponents`, `Dropdown`, `ResizableSplit`, `LoadingSkeleton`/`LoadingOrb`, `WindowChrome`/`CaptionArea` (with tiling WM detection), `SingleWindow`, `CredentialStore` (`libsecret` + `0600` file fallback), `StartUp`, and `RootView`.
   - Build CEF OSR `WebPage` host (`StatementView`, `SystemDesignPageView`) and headless `xvfb-run` `SharedTour` / `ShellTour` / `WindowSnapshot` / `navigation-check.txt` / `caption-check.txt`.
   - Port Library screens: `Home` (including `HomeArt`), `Goal`, `Explore` (virtualized `ExploreTable`), `Lists`, `Companies`, `Question`, `Statement`, `Search`, `Settings`, `Onboarding`, `Shell`.
   - Wire Linux `dotnet test` + offline `ShellTour` into `local.sh check`, `ci_plan.py`, and `ci.yml`.
   - Gate: App launches natively on X11 & Wayland; `ShellTour` (`navigation-check.txt`, `caption-check.txt`) and library stops of `shared/tour.json` pass headlessly under `xvfb-run`.
3. **Milestone 3 — Practice, Build, Codebase, Assessment Rooms + CodeMirror & Excalidraw**
   - Wire `EditorController` (`shared/web/editor` + `RoomKeys` + Lezer symbols), `BoardController` (`shared/web/board` + `opengrindReply` promise bridge + hidden pane preservation), and `EditorPanelBody`.
   - Port `Setup` (`StartSheet`), `Practice` (Coding, SQL, Build, Codebase, Online Assessment, `QuickOpenPalette`, `ProjectSearchView`, `ProjectChangesView`, `CustomTestBench`), `SystemDesign` whiteboard room, and `Rooms` (`CardPanel`, `StoryPage`).
   - Gate: All Practice, Build, Codebase, Assessment, and System Design tour stops pass and execute code locally inside `bwrap`.
4. **Milestone 4 — Live Interview & Learn Rooms, SkSL Sam's Orb, and PipeWire/PulseAudio Voice**
   - Port `Room` (`InterviewScreen`, 3 draggable columns, `SamPane`/`SamStrip`, `ResultsPanel`, `DebugDrawer`, `SolveMoment`, `TalkKeyMonitor`, `HoldToTalkControl`) and "Ask Sam" help handoff.
   - Implement SkSL `SamOrbRenderer` driven by linked `SamOrbMotion.cs` (live + offscreen `SKSurface` snapshots).
   - Connect live PipeWire/PulseAudio speech, voice cloning (`VoiceRecorder`/`AddVoiceSheet`/`ClipPlayer`), and speech downloads.
   - Gate: Full voice interview, voice walkthrough lesson, board cueing, and voice cloning work end-to-end; all interview/learn tour stops pass.
5. **Milestone 5 — Reports, Share, Feed, Account, Signed Self-Updater, Packaging, and 84-Stop Sign-Off**
   - Port `Report` + `Report/Blocks` (all vector charts and diff views), `Share`, `Feed`, `Account` (`GoogleWebSignIn` via `LoopbackRedirect` + `xdg-open`).
   - Add `formats/linux-update.schema.json`, `linuxReleaseKeys` in `formats/server.schema.json` + `formats/server.json` (synced to Mac), `apps.linux` in `jobs/publish/apps.json`, `jobs/verify/formats.py` checks, and `SparkleUpdater` / `PackageUpdates` atomic `$APPIMAGE` self-update.
   - Build `linux/tools/package.sh` (pinned `ubuntu:22.04` containers for `linux-x64` & `linux-arm64` AppImage + `.tar.gz`), integrate Linux release jobs into `.github/workflows/release.yml`, update `docs/releasing.md` and `docs/two-apps.md`, enable weekly `SharedTour` + `arm64` CI, and activate 3-way `check_parity.py` enforcement.
   - Gate: All 84 stops of `shared/tour.json` match Mac/Windows in light & dark with zero `caption-check.txt` overlaps and zero `navigation-check.txt` failures, and the `ubuntu:22.04`-built AppImage runs cleanly on Ubuntu 22.04, Ubuntu 24.04, and Debian 12.

---

## 7. Left to the Builder

The following implementation details are intentionally left to the implementation plan and builder:
- **CEF OSR binding library:** Choosing the cleanest `.NET 10` CEF OSR binding (e.g., `CefGlue` / `Avalonia.CefGlue` vs a thin `[LibraryImport]` C-API wrapper over `libcef.so` that also accelerates future Native AOT migration).
- **PipeWire/PulseAudio interop binding:** Choosing between direct `libpulse` / `libpipewire-0.3` P/Invoke (`[LibraryImport]`) vs a tiny native C shim shared library (`libopengrind_audio_linux.so`) wrapping PulseAudio/PipeWire + `libwebrtc-audio-processing` into a clean C ABI (compiled inside the pinned `ubuntu:22.04` container).
- **Exact upstream pinned runtime URLs & hashes:** Selecting the exact `python-build-standalone`, Node.js, and Adoptium/Microsoft OpenJDK Linux `x64`/`arm64` release tarballs (verified against `glibc 2.35`) and pinning their SHA-256 digests.
- **Avalonia internal widget helpers:** Structuring the `Ui.*` builder helper API, virtualized `ExploreTable` control, and exact Inter optical weight/tracking adjustments to match `shared/tour.json` pixel metrics.
- **Incremental screen porting order** within each milestone and exact `aot-probe` validation steps before enabling Native AOT in a follow-up release.
