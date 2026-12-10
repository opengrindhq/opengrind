# OpenGrind: Mac and Windows Components Reference

This document maps how OpenGrind's Mac (`mac/`, Swift 6 + SwiftUI) and Windows (`windows/`, C# / .NET 10 + WinUI 3) apps are built, how they share `formats/` and `shared/`, which pieces are already cross-platform `.NET 10`, and where the platform-specific boundaries sit for porting to Linux.

---

## 1. Repository Layout and Twin Architecture

OpenGrind is a local-first desktop app. Question browsing, code execution, SQL judging, and voice processing (VAD, turn detection, STT, TTS) all run locally. Only LLM calls (Talker, Thinker, Drawer, Report) and write-only community endpoints (sign-in, shared interviews, company reports, flags) touch the network.

| Path | Role |
|---|---|
| `catalog/` | Question folders (`statement.md`, `learn.md`, tests, solutions), companies, lists, topics, and framework apps. |
| `formats/` | Single source of truth for schemas and contracts (`catalog.sql`, `user.sql`, `evidence.sql`, `api.yaml`, `board.schema.json`, `figure.schema.json`, `cues.json`, `models.json`, `stacks.json`, `server.json`, `latest.schema.json`). |
| `shared/` | Shared assets consumed by both apps: `look/themes.json`, `web/editor/` (CodeMirror), `web/board/` (Excalidraw + board engine), `harness/` (language runners), `fixtures/` (Swift-recorded test cases), and `tour.json` (84 automated visual tour stops). |
| `mac/` | Reference implementation in Swift 6 / SwiftUI / AppKit / Metal / `WKWebView` (macOS 26+). |
| `windows/` | Exact twin in C# / .NET 10 / WinUI 3 / Direct3D 11 / `WebView2` (Windows 11). |
| `jobs/` | Catalog builder, Publisher, verifiers, `check-docs`, `check-parity`, `check-prompts`, `local/local.sh`, `local/ci_plan.py`. |
| `server/` | Write-only Cloudflare Worker API and D1 migrations. |

### How Parity Is Enforced (`parity.json`, `jobs/check-parity/check_parity.py`)

- **File-for-file twinning (currently 563/563 twinned):**
  - `mac/Sources/OpenGrind<Mod>/<rel>/<Name>.swift` ↔ `windows/OpenGrind.<Mod>/<rel>/<Name>{.cs,.xaml,.xaml.cs}`
  - `mac/Tests/OpenGrind<Mod>Tests/<rel>/<Name>.swift` ↔ `windows/OpenGrind.<Mod>.Tests/<rel>/<Name>.cs`
  - File names keep `+` extension suffixes (for example `InterviewEngine+Board.swift` ↔ `InterviewEngine+Board.cs`).
- **Platform-only escape hatches:** Files under `windows/**/Platform/**`, `windows/OpenGrind.Speech/**`, `windows/tools/**`, `*.csproj`/`*.slnx`/`*.props`, and `macOnly` entries (`OpenGrindCLI`, `OpenGrindAudio`, `dock/`, `scripts/`, `tools/`, `Resources/`, AppKit-only window/tour helpers) have no twin.
- **Synced copies vs direct links:** Mac bundles copies of 5 `shared/` and `formats/` paths into `mac/Sources/*/Resources/` via `jobs/local/local.sh sync` (`parity.json` `copies`). Windows embeds/copies them directly from `../../shared/` and `../../formats/` in `.csproj` files, so it needs no synced copies.
- **Gate behavior:** `check_parity.py` blocks one-sided edits to twinned files unless the twin also changed, the file is a newly added port, or the commit message ends with `Parity: mac only, <why>` / `Parity: windows only, <why>`.
- **Docs gate (`jobs/check-docs/check_docs.py`):** Tracked `.md` files are restricted to an explicit allowlist (`README.md`, `AGENTS.md`, `CLAUDE.md`, `.github/*.md`, `docs/*.md`, `docs/mac/*.md`, `docs/mac/modules/*.md`, catalog content, and `OpenGrindCore` prompts).

---

## 2. Module Map and .NET 10 Cross-Platform Audit

All 7 Windows logic libraries and 8 test projects in `windows/OpenGrind.slnx` target plain **`net10.0`** (`windows/Directory.Build.props`) with `Nullable=enable`, `InvariantGlobalization=true`, `IsAotCompatible=true`, strict `WarningsAsErrors` (nullability, unawaited tasks, non-exhaustive switches, AOT/trimmer diagnostics), and `xunit.v3` on `Microsoft.Testing.Platform` (`windows/global.json`). Only `windows/OpenGrind.App/OpenGrind.App.csproj` targets `net10.0-windows10.0.19041.0` (WinUI 3) and sits outside `OpenGrind.slnx`.

| Layer | Mac (`mac/Sources/`) | Windows (`windows/`) | OS Dependencies in Windows `.NET 10` Project |
|---|---|---|---|
| **Core** | `OpenGrindCore` | `OpenGrind.Core` | **None.** Pure managed `net10.0`. `Platform/` holds Swift parity shims (`EngineActor`, `CoreJson`, `SwiftDate`, `RawEnum`, etc.). |
| **Data** | `OpenGrindData` | `OpenGrind.Data` | **None.** Pure managed `net10.0` + `Microsoft.Data.Sqlite` (cross-platform `e_sqlite3`), `SharpCompress` (`.xz`), `BouncyCastle.Cryptography` (Ed25519). |
| **LLM** | `OpenGrindLLM` | `OpenGrind.LLM` | **None.** Pure managed HTTP/SSE streaming clients for Anthropic, OpenAI (Chat + Responses), Gemini, OpenAI-compatible local models, and fakes. |
| **Dossier** | `OpenGrindDossier` | `OpenGrind.Dossier` | **None.** Pure managed `net10.0` dossier, System Design, and Codebase page decoders. |
| **Session** | `OpenGrindSession` | `OpenGrind.Session` | **None directly.** Includes pure managed `LoopbackRedirect` (`TcpListener`) and `GoogleDesktopClient`. Transitively calls `OpenGrind.Runner.DataHome.Root` (which already guards `GetCurrentPackageFamilyName` behind `OperatingSystem.IsWindows()`). |
| **Runner** | `OpenGrindRunner` | `OpenGrind.Runner` | **Platform-isolated.** Core orchestration, adapters, `SQLiteJudge`, `Comparator`, `Apps/PackageStore`, and `Apps/FrameworkRun` are pure `net10.0`. Win32 P/Invokes live in `Platform/` (`Win32`, `ChildProcess`, `Sandbox`, `Launcher`, `Toolchain`, `Runtimes`, `Signals`, `Executables`, `DataHome`, `Links`, `node-stack.js`). |
| **Speech** | `OpenGrindAudio` *(macOnly)* | `OpenGrind.Speech` *(windowsOnly)* | **Mostly cross-platform.** All ONNX Runtime 1.32 CPU inference (Silero VAD, Smart Turn, Parakeet EOU, Parakeet TDT v2, Pocket TTS), `SpeechModelManager`, `SpeechPipeline`, `VoiceActivityTracker`, `LocalSpeechOutput`, `Resampler`, `TimeStretcher`, `PhraseCache`, and `VoiceClip` are pure `net10.0` (100/111 unit tests run on Linux today, and the 11 `RealModelTests` run anywhere `OG_SPEECH_MODELS` is set). Only `IO/WasapiBackend.cs`, `IO/VoiceCaptureDsp.cs`, `IO/SoftwareEchoCanceller.cs`, `IO/MicrophoneTap.cs`, and `Platform/MicrophonePrivacy.cs` touch Windows. |
| **Desktop UI** | `OpenGrindApp` (305 `.swift`) | `OpenGrind.App` (322 `.cs`, 9 `.xaml`) | **WinUI 3 + `Platform/` (34 `.cs` files).** Crucially, **117 `.cs` files (~36%)** already compile on plain `net10.0` under `OG_PURE` in `OpenGrind.App.Tests`, and **~97% of the WinUI layer is imperative C#** rather than XAML. |
| **CLI** | `OpenGrindCLI` *(macOnly)* | *(none)* | Headless interview simulation, benchmarks, and dossier generation. |

---

## 3. UI Architecture and the "Signal" Design System

### Startup, Shell, and Window Lifecycle

- **Ordered startup (`App/StartUp.*`):** Both apps run the exact same crash-safe boot sequence: `LaunchGuard.Begin()` → `Updater.Start()` → stop if Recovery mode (so a broken build can still update before touching SQLite) → open `user.db` → open `catalog.db` asynchronously → mark `FirstScreenShown()` → start background shard sync.
- **Single window & single instance:**
  - Mac uses a single SwiftUI `Window("OpenGrind", id: "main")` (never `WindowGroup`, so two rooms cannot fight over the microphone).
  - Windows (`Platform/SingleWindow.cs`) registers a per-data-root `AppInstance` key (`OpenGrind-<sha256(dataRoot)[..12]>`) so tours stay isolated while normal launches hand focus back to the running window.
  - Default content size is `1512 × 945` (min `1100 × 680`, clamped to display work area). Placement persists in `defaults.json` (`window.placement`) on Windows.
- **Safe close (`PrepareForQuit`):** Closing intercepts quit, flushes story drafts and Build/Codebase drafts (prompting `"Quit without saving your draft?"` if flush fails), closes Practice/SystemDesign boards, and ends a live interview or gives a running report a 12-second grace window.
- **Root shell (`App/RootView.*`):** Hand-built split layout (never `NavigationSplitView` or `NavigationStack`). Switches full-window modes cleanly (`recovery`, `requiredUpdate`, `interview`, `practice`, `systemDesign`, `library`). On Windows, `RootView.xaml` is a 6-layer `Grid` of `ContentPresenter`s (`Library`, `SolutionLayer`, `Room`, `TopRowItem`, `SearchLayer`, `CaptionLayer`).
- **Central state (`App/AppModel.*`):** `@Observable` on Mac, `Observable` (`INotifyPropertyChanged` base in `Platform/Observable.cs`) on Windows, split across feature partials (`+Browse`, `+Cards`, `+Data`, `+Flags`, `+Grind`, `+Navigation`, `+Plan`, `+Readiness`, `+ReferenceFigure`, `+RoomLeaving`, `+Search`, `+Share`, `+Work`, plus Practice/Voice/Explore partials).

### UI Feature Folders (25 Twinned Modules)

| Area | Folders | Key Components |
|---|---|---|
| **Shell & Navigation** | `App/`, `Shell/`, `Search/`, `Onboarding/` | `AppModel`, `RootView`, `AppSidebar`, `NavigationTrail`, `OpenGrindCommands`, `SearchBox` (`⌘K`/`Ctrl+K`), `OnboardingView`, `UpdateBanner`, `RequiredUpdateView`, `RecoveryView`, `SharedTour`, `ShellTour`, `NavigationCheck`, `WindowSnapshot`. |
| **Library & Browsing** | `Home/`, `Goal/`, `Explore/`, `Lists/`, `Companies/`, `Feed/`, `Library/` | `HomeScreen` + animated `HomeArt`, `GoalPage` (replaces Home when a goal is set), `ExploreScreen` + virtualized `ExploreTable`, `ListsView`/`ListDetailView` + `ListOutline`, `CompaniesView`/`CompanyScreen`, `FeedView`/`ExperienceView`. |
| **Question & Content** | `Question/`, `Statement/`, `SystemDesign/` | `QuestionView` (Statement / Solutions / Asked at / Attempts tabs, side rail hidden on Solutions), `StatementView`/`StatementHTML`/`SQLStatementHTML`/`MarkdownHTML`, `SystemDesignQuestionView`/`SystemDesignScreen`/`SystemDesignPageView` (stepped chapters + expandable SVG figures). |
| **Rooms (Practice, Interview, Learn)** | `Setup/`, `Room/`, `Practice/`, `Board/`, `Rooms/` | `StartSheet`/`SessionReadiness`, `InterviewScreen` (3 draggable columns: statement, editor/board, Sam pane or collapsed chip), `PracticeScreen` (zero-AI Coding/SQL/Build/Codebase/Online Assessment + "Ask Sam" handoff), `EditorController`, `BoardController`, `EditorPanelBody`, `CardPanel` (flashcards), `StoryPage` (behavioural stories). |
| **Review & Sharing** | `Report/`, `Report/Blocks/`, `Share/` | `HistoryStack`, `ReportView`, `LearnSummaryView`, `CodebaseAttemptReview`, `ProgressPage`, `AssessmentRunPage`, vector charts (`SkillRadar`, `SkillTrends`, `PhaseTimeline`, `VerdictScale`, `WhatYouChanged`, `DesignBoardPair`), 3-step `ShareView` composer. |
| **Settings, Account & Support** | `Settings/`, `Account/`, `Support/` | In-window `SettingsView` (Keys, Models, Voice, Appearance, Report Policy, Advanced), `SignInSheet`/`GoogleWebSignIn`/`PlanBuySheet`, `Theme`/`ColorTheme`, `Components`/`GrindComponents`, `Dropdown`, `ResizableSplit`, `LoadingSkeleton`/`LoadingOrb`, `ScrollBars`, `SamOrb*`, `VoiceRecorder`/`ClipPlayer`/`VoiceCatalog`. |

### Visual System ("Signal")

- **Opaque surface hierarchy (strictly no glass/Mica):** `base` (`#EDEEF3` / `#0B0C10`) → `panel` (`#FFFFFF` / `#131419`, 8 pt inset, 12 pt radius, 1 pt rim) → `raised` → `raised2` → `sunken`.
- **5 colour themes (`shared/look/themes.json`):** `indigo` (default), `ocean`, `teal`, `rose`, `graphite`. All hues avoid semantic green, amber, red, and With-AI violet. Windows mutates one shared `SolidColorBrush` per token in-place (`Palette.Apply(dark)`) and fires `Palette.Changed`.
- **Typography & icons:**
  - Mac uses SF Pro + SF Mono + SF Symbols.
  - Windows maps to Segoe UI Variable (weights nudged: medium 560, semibold 650, line-height 1.19×), bundles OFL `CascadiaMono.ttf` (plus subsetted WOFF2 cuts with enlarged superscript digits via `windows/tools/fonts/page_mono.py`), and maps ~120 SF Symbol names to Segoe Fluent Icons + 3 custom glyphs in `OpenGrindSymbols.ttf` (`windows/tools/fonts/own_symbols.py`).
- **Custom controls & widgets:** Stock OS pickers/switches are replaced by app-drawn `OpenGrindButton`, `ChoiceTrack`, `OpenGrindSwitch`, `Dropdown` (borderless `NSPanel` on Mac; styled `Flyout` on Windows), `ResizableSplit` (7 named presets + double-click reset), `LoadingSkeleton` (0.3 s delay, 1.4 s sweep across 5 shapes), `LoadingOrb` (2.2 s breath), and `ScrollBars` (`scrollbars.js` injected into every web view).
- **Sam's Orb (`Support/SamOrb*`):**
  - `SamOrbMotion` (`OG_PURE`) drives a single morphing sphere across 5 moods (`idle`, `listening`, `hearing`, `thinking`, `speaking`) using critically damped springs and underdamped level springs.
  - Uniform buffer is 40 floats (160 bytes, 16-byte aligned) fed to an identical single-pass Ashima 3D Simplex noise shader (zero textures, premultiplied BGRA output): compiled at runtime to Metal on Mac (`CAMetalDisplayLink` 120 Hz / 30 Hz thread) and HLSL (`vs_4_0`/`ps_4_0`) via Direct3D 11 on Windows (`WaitForVBlank` thread into `ICompositionDrawingSurfaceInterop`, WARP/flat-circle fallback).
- **Reduce Motion & `LowEndMachine`:** Defaults Reduce Animations ON when `processors <= 4` or `RAM < 6 GiB` (plus DXGI software-rasterizer detection in `GraphicsAdapter.cs` on Windows) or when the OS Reduce Motion setting is enabled.
- **Title bar & keyboard rules:**
  - Top 52 pt row acts as a window drag strip (`WindowTitleBar` on Mac; `WindowChrome` + `TopRow` passthrough + `CaptionArea.KeepClear` 138×48 right-edge clearance on Windows).
  - Shortcuts map `⌘` → `Ctrl`, `⌥` → `Alt`, `⌃` → `Shift` (except `Ctrl+Tab` and `Ctrl+-`). On Windows, `Platform/WebKeysAndMenus.cs` (`RoomKeys`) injects a capture-phase JS `keydown` forwarder so 16 `Ctrl` room shortcuts escape WebView2.

### Windows Platform Abstraction Layer (`windows/OpenGrind.App/Platform/` — 34 Files)

| Category | Files |
|---|---|
| **Window & Chrome** | `WindowChrome.cs`, `CaptionArea.cs`, `TopRow.cs`, `SingleWindow.cs`, `SystemAccent.cs`, `GraphicsAdapter.cs`, `StartupTimer.cs` |
| **UI & Rendering Glue** | `Typefaces.cs`, `Symbols.cs`, `Motion.cs`, `Hover.cs`, `DoubleClick.cs`, `Observable.cs` (`OG_PURE`), `WhileShown.cs` (`OG_PURE`), `AccountSheets.cs`, `NotYet.cs`, `RuntimeLine.cs` |
| **WebView Hosting** | `WebPage.cs` (shared private `CoreWebView2Environment` with `--disable-lcd-text --in-process-gpu`, `window.webkit.messageHandlers` shim, 2-rAF reveal, `ForScheme` CSS/font rewrite, 1 s `Leaving` teardown, 3/min crash rebuild, `DrawWebViews` snapshot), `WebKeysAndMenus.cs` (`OG_PURE`) |
| **Secrets, Auth & Updates** | `CredentialStore.cs` (`advapi32!CredReadW/WriteW/DeleteW`), `ProtocolActivation.cs` (`HKCU` scheme + named pipe), `PackageUpdates.cs` (Store / `.appinstaller`) |
| **Audio & Input** | `SystemVoiceEngine.cs` (WinRT `SpeechSynthesizer`), `OutputRoutes.cs` (NAudio `PKEY_AudioEndpoint_FormFactor`), `SpeakerClipPlayer.cs`, `MicrophoneRecordingInput.cs` (`OG_PURE`), `TalkKeyWatch.cs` (60 Hz `GetAsyncKeyState` PTT), `SpeechTestHooks.cs` |
| **State & Helpers** | `LocalDefaults.cs` (`OG_PURE`, `defaults.json`), `MainActor.cs` (`OG_PURE`), `PrettyJSON.cs`, `ListDetailViewRules.cs` (`OG_PURE`), `AppModel+HistoryView.cs`, `AppModel+ShareView.cs` |

---

## 4. WebView-Hosted Subsystems (`shared/web/`)

All three web surfaces share the same HTML/JS assets and `window.webkit.messageHandlers` message protocol (shimmed via a `Proxy` to `window.chrome.webview.postMessage` on Windows).

1. **Code Editor (`shared/web/editor/`, `Room/EditorController.*`, `Room/EditorBridge.*`):**
   - Built from `mac/editor/src/` (CodeMirror 6 + `@codemirror/merge` + `@replit/codemirror-vim` + Lezer language packs). Strict CSP (`default-src 'none'; script-src 'self'; style-src 'unsafe-inline'`).
   - Served via `loadFileURL` (Mac) or virtual host `https://editor.opengrind.invalid/` (Windows). Boot config injected as `window.opengrindConfig`; `EditorVersionGate` drops stale edits/runs.
   - **No external LSP server:** Go-to-definition (`F12`), Find usages (`Shift+F12`), and CodeLens usage counts run entirely in-page using Lezer AST parsers for Java, Python, and JavaScript (`mac/editor/src/symbols.js`).
2. **Whiteboard (`shared/web/board/`, `Board/BoardController.*`, `Board/BoardBridge.*`, `Board/EditorPanel.*`):**
   - Built from `mac/board/src/` (React 19 + `@excalidraw/excalidraw` 0.18.1 + deterministic layout/animation engine + offline bundled fonts).
   - Served via `loadFileURL` (Mac) or `https://board.opengrind.invalid/` (Windows) with pinch-zoom disabled so Excalidraw owns gestures.
   - **Lazy creation & hidden persistence:** Created on first reveal or `startsPage: true` engine call; kept mounted (`isHidden` / `Visibility.Collapsed`) across Tabs/Stacked/Side-by-Side layouts so undo history and zoom persist.
   - **Async Promise bridge:** Mac awaits `window.opengrind.board.call(request)` via `WKWebView.callAsyncJavaScript`; Windows wraps `ExecuteScriptAsync` in an async IIFE posting `opengrindReply` back to a `TaskCompletionSource` by request ID.
   - **Overlay canvas:** Teacher laser pointer and pen dot render on a separate pointer-events-none `<canvas>` aligned to Excalidraw's scroll/zoom, never polluting the scene or PNG snapshots.
3. **Statement & System Design Pages (`Statement/StatementView.*`, `SystemDesign/SystemDesignPageView.*`):**
   - Self-contained HTML loaded via `loadHTMLString` / `NavigateToString` with strict CSP, Markdown parsed by `cmark-gfm` (Mac) or `Markdig` (Windows), inline sanitized SVGs, and `<style id="og-theme">` patched live on theme switches.
   - Inline statement views forward wheel deltas and report `ResizeObserver` height. Windows disposes off-screen `WebView2` instances after a 1-second unload grace timer (`WebPage.Leaving`) to reclaim 27–65 MB per page.

---

## 5. Code Runner (`OpenGrindRunner` / `OpenGrind.Runner`)

- **DSA & Build (`shared/harness/`):** Single runner process executes all tests (`<harness> spec.json results.jsonl START`), relaunching after crashes from `crashedIndex + 1`; expected outputs never enter the sandbox.
  - Python (`harness.py`, 255–512 MB worker thread stack), JS (`harness.js`, `node-stack.js` worker on Windows), Java (`OpenGrindHarness.java`, 64 MB worker thread, implicit imports prepended on line 1), C++ (`CppRuntimeCache` PCH + `.o` per toolchain, `-std=c++17 -O2 -fsanitize=undefined`, `opengrind_hardening.hpp` using **`libc++` internals** `<__config>`/`<__verbose_abort>`).
- **SQL (`SQLiteJudge`):** In-process `:memory:` SQLite with `sqlite3_set_authorizer` (SELECT/READ/FUNCTION/RECURSIVE only), `sqlite3_progress_handler` (every 2000 VM ops), `SQLITE_LIMIT_LENGTH = 4 MB`, `MaxRows = 10_000`. Already 100% cross-platform via `Microsoft.Data.Sqlite`.
- **Apps / Framework Tasks (`formats/stacks.json`, `Apps/PackageStore`, `Apps/FrameworkRun`):**
  - Supports **Spring Boot 3.4.5** (Maven Central `.jar`s + JUnit ConsoleLauncher + Mockito), **Django 5.2.19** (pure-Python `-none-any.whl` wheels + in-process `DiscoverRunner` on `:memory:` SQLite), and **Express 5.3.0** (pure-JS `.tgz` tarballs + `node:test` + `light-my-request`, no sockets).
  - **`formats/stacks.json` is already 100% OS-agnostic** — zero platform-specific package pins exist or are needed.
- **Sandboxing comparison:**
  - **Mac (`Sandbox.swift`):** `sandbox-exec` SBPL profile (deny `network*`, deny `file-write*` except `realpath(workspace)` + `/dev/null`, deny `process-fork` on test runs) + `ulimit -t/-s` + `nice -n 10` + `POSIX_SPAWN_SETPGROUP`/`CLOEXEC_DEFAULT` + 5 ms `proc_pid_rusage` memory polling + `killpg`.
  - **Windows (`Platform/Sandbox.cs`, `ChildProcess.cs`, `Launcher.cs`):** 0-capability AppContainer (`OpenGrind.CodeRunner`, explicit `GrantRead`/`GrantWrite` ACLs) + Job Object (`KILL_ON_JOB_CLOSE`, `ACTIVE_PROCESS = 1|64`, `JOB_TIME`, `JOB_MEMORY`, `BELOW_NORMAL_PRIORITY_CLASS`, UI restrictions, explicit `HANDLE_LIST`). Compilers (`clang*`, Apps `javac -proc:none`) run in the Job Object outside AppContainer; Mockito uses `mock-maker-subclass` because AppContainer blocks Java temp files.
- **Runtimes (`Platform/Runtimes.cs`):** Mac discovers installed toolchains only. Windows discovers installed toolchains first, then auto-downloads pinned `.zip`s (Python 3.15, Node 26, OpenJDK 25, `llvm-mingw` with `libc++`) with SHA-256 verification into `<DataHome>/runtimes/`.
- **Minor Windows-isms outside `Platform/` to fix for Linux:** `TraceRecorder+Java.cs` hardcodes `"jar.exe"`, `TraceRecorder+Cpp.cs` hardcodes `"lldb.exe"`, `Signals.cs` defines `SIGBUS = 10` (macOS; Linux is `7`), `Workspace.RealPath` resolves leaf symlinks only, `PackageStore`/`Runtimes` check only Windows `0x80070070` for disk-full (not POSIX `ENOSPC = 28`), and `LanguageAdapters.cs` assumes `clang++` defaults to `libc++` (Linux `clang++` needs `-stdlib=libc++`).

---

## 6. Speech Stack (`OpenGrindAudio` / `OpenGrind.Speech`)

- **Mac (`OpenGrindAudio`):** `FluidAudio` + Core ML (Smart Turn, Parakeet, Kokoro/Pocket) + AVFoundation VPIO (hardware AEC).
- **Windows (`OpenGrind.Speech`, plain `net10.0`):** ONNX Runtime 1.32 CPU (`libonnxruntime.so` for Linux x64/arm64 is already bundled in the NuGet package!):
  - **Ears:** Silero VAD v6.2.1 (1 stream, 32 ms sub-windows, second-highest of 8 per 64 ms hop) → Smart Turn v3.2 fp32 (last 8 s, 80-band Whisper log-mel) → Parakeet EOU 120M INT8 (streaming 160 ms chunks) → Parakeet TDT 0.6B v2 INT8 (turn batch re-decode, capped at 12 s on CPU).
  - **Mouth:** Kyutai Pocket TTS 100M INT8 (`SentencePieceTokenizer`, zero-copy `OrtIoBinding`, streams 24 kHz mono float32) + lazy `mimi_encoder.onnx` for voice cloning + `PhraseCache` (32 MB RAM + disk WAV) + WSOLA `TimeStretcher`.
  - **Model downloads (`SpeechModelManager` + `formats/models.json`):** 25 MiB chunks from the OpenGrind files Worker with per-part SHA-256 and HTTP Range fallback to upstream HuggingFace/GitHub URLs (already handles POSIX `ENOSPC = 28`).
- **Audio format contract (`IAudioBackend`):**
  - Capture: device native mono `float[]` → resampled to 16 kHz for `SpeechPipeline` (and 16 kHz / 10 ms / 160-sample frames for AEC).
  - Playback: pulls 24 kHz mono `float[]` in 480-sample (20 ms) blocks → resampled to device rate/channels; reports accurate `OutputLatencySeconds` (used by `OutputEnvelope` for Sam's orb and `HeardText` barge-in truncation).
  - **Important AEC finding:** `Windows`' `SoftwareEchoCanceller.cs` is **not** cross-platform — it wraps `VoiceCaptureDsp.cs` (COM `mfwmaaec.dll`), and feeds reference from the playback render callback (not early `Schedule` calls). Plain `MicrophoneTap` (no AEC/NS/AGC) is required separately for the setup level meter and 24 kHz voice cloning recorder.

---

## 7. Persistence, Secrets, Auth, and Auto-Update

- **Data Root (`OpenGrindPaths` / `DataHome`):**
  - Mac: `~/Library/Application Support/OpenGrind`
  - Windows: `%LOCALAPPDATA%\OpenGrind` (unpackaged) or `%LOCALAPPDATA%\Packages\<PFN>\LocalState` (MSIX)
  - Linux (`DataHome.cs` fallback today): `$XDG_DATA_HOME/OpenGrind` (`~/.local/share/OpenGrind`)
  - Contains `catalog.db`, `user.db`, `backups/`, `shards/`, `sync-state.json`, `settings.json`, `defaults.json` (Windows), `sessions/<id>/` (`events.jsonl`, `report-input.json`, `outcome.json`, `board.excalidraw`, etc.), `build-drafts/`, `system-design/`, `tests/`, `models/`, `voices/`, `runtimes/`, `packages/`.
- **Secrets (`Secrets.*`, `APIKeyStore`, `Community`):**
  - Mac: File-based Login Keychain (`SecItem*`, masked preview in `kSecAttrComment` to avoid prompts).
  - Windows: Windows Credential Manager (`advapi32!CredReadW/WriteW/DeleteW`, `TargetName = "{service}/{account}"`, not DPAPI).
  - Tours disable credential storage completely (`UsesKeychain == false` → `InMemorySecretBackend` / `InMemoryAccountStore`).
- **Google Sign-In (`GoogleSignIn`, `GoogleWebSignIn`):**
  - PKCE `S256` OAuth exchange for `id_token` → `CommunityClient.ExchangeGoogleIDToken`.
  - Mac uses `ASWebAuthenticationSession` with reversed custom scheme.
  - Windows uses **pure managed `LoopbackRedirect`** (`http://127.0.0.1:<ephemeral>/` via `TcpListener`, 5 s/conn timeout, 16 KB header cap) with the Desktop OAuth client (falling back to `HKCU` custom scheme + named pipe only in dev builds). `LoopbackRedirect` already works on Linux with zero changes!
- **Auto-Updates (`SparkleUpdater`, `UpdateViews`, `jobs/publish/apps.json`, `formats/latest.schema.json`):**
  - Ed25519-signed `latest.json` drives `UpdateBanner` (`Available`) and `RequiredUpdateView` (`Required`).
  - Mac wraps Sparkle 2.10.1 (`apps.mac.update` → `appcast.xml`). Windows uses Store link or `PackageManager.RequestAddPackageByAppInstallerFileAsync` (`apps.windows.update` → `OpenGrind.appinstaller`).
  - `formats/latest.schema.json` already permits an `apps.linux` entry.

---

## 8. Testing, Visual Tours, and Build Tooling

- **`OG_PURE` testing (`OpenGrind.App.Tests`):** Links 117 files from `windows/OpenGrind.App` with `OG_PURE` defined, gating WinUI types behind `#if !OG_PURE` so pure UI models, layout solvers, HTML/report builders, and `SamOrbMotion` test on Mac and Linux via `dotnet test --solution OpenGrind.slnx` (run from `windows/`).
- **Visual parity tour (`shared/tour.json`, `SharedTour`, `WindowSnapshot`):**
  - 84 stops at exact `1512 × 945` DIPs in `light` and `dark`, outputting `<id>-<appearance>.png` (+ `-2.png` for modal sheets/dialogs/popovers) and `tour.txt` on a fresh temp `--data-root`.
  - Composites 5 layers offscreen (UI tree + captured WebViews clipped to scroll containers + floating overlays/dim + offscreen-rendered settled `SamOrb` + caption button stand-ins on Windows / dropdown panels on Mac).
- **Structural tour (`ShellTour`, `NavigationCheck`, `CaptionArea`/`BandCheck`):**
  - Runs at `1800 × 1000` (`large`) and `1100 × 700` (`small`), outputting `navigation-check.txt` (`PASS`/`FAIL` assertions across every navigation trail) and `caption-check.txt` (verifies zero controls overlap caption buttons).
- **CI & local workflows (`jobs/local/local.sh`, `jobs/local/ci_plan.py`, `.github/workflows/ci.yml`):**
  - `local.sh quick` runs `check_docs`, `check_prompts`, `check_parity`, `diagrams --check`.
  - `local.sh check` additionally runs catalog/format verifiers, Python/Node tests, and `dotnet test --solution OpenGrind.slnx` whenever `windows/`, `shared/`, `formats/`, or prompts changed.
  - `windows/tools/aot-probe/` verifies Native AOT compilation of all 7 `.NET 10` libraries ahead of time (`dotnet publish -c Release -r <rid>`).
