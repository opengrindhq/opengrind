# OpenGrind Linux App — Milestone 2 Implementation Plan

> **For agentic workers:** Follow `docs/linux-app-design.md` and `AGENTS.md` strictly. Use TDD (write failing tests first, verify failure, implement minimal passing code, verify pass). Keep `windows/OpenGrind.App` completely untouched; link only strictly WinUI-free C# files from `../windows/OpenGrind.App/`. Keep `jobs/check-docs/check_docs.py` and `jobs/check-parity/check_parity.py` green on every commit.

**Goal:** Build the Avalonia 11 (Skia) "Signal" desktop shell in `linux/`, port all core Library screens, integrate CEF OSR (`CefGlue.Next.Avalonia`) for local HTML/web surfaces, verify headless `xvfb-run` `ShellTour` (`navigation-check.txt` + `caption-check.txt`), and wire Linux tests + offline `ShellTour` into `local.sh`, `ci_plan.py`, and `.github/workflows/ci.yml`.

**Architecture:**
- `linux/OpenGrind.Linux.slnx` references `../windows/OpenGrind.{Core,Data,Dossier,LLM,Runner,Session,Speech}` alongside `linux/OpenGrind.App` and `linux/OpenGrind.App.Tests`.
- `linux/OpenGrind.App` uses **Avalonia 11.3.23** (`Avalonia.Desktop`, `Avalonia.Skia`), **Markdig 0.41.3**, and **CefGlue.Next.Avalonia 156.8078.80** (MIT, native `net10.0`, shipping `cef.runtime.linux-x64` & `cef.runtime.linux-arm64`), and links the strictly WinUI-free C# files from `../windows/OpenGrind.App/` (`Observable`, models, bridges, HTML generators, tour scripts, `SamOrbMotion`, etc.) plus `shared/look/themes.json`, `formats/server.json`, `shared/web/{editor,board}`, and `windows/OpenGrind.App/Assets/Fonts/{CascadiaMono*,OpenGrindSymbols.ttf}`.
- `linux/OpenGrind.App.Tests` uses `xunit.v3` + `Avalonia.Headless 11.3.23` so UI controls, Signal themes, symbols, CSD caption geometry, and Library screens are unit-tested headlessly in milliseconds alongside live `xvfb-run` `ShellTour` verification.

**Tech Stack:** `.NET 10`, Avalonia `11.3.23`, SkiaSharp (via Avalonia.Skia), `CefGlue.Next.Avalonia 156.8078.80`, `Markdig 0.41.3`, `libsecret-1.so.0` (with `0600` file fallback), D-Bus `org.freedesktop.portal.Settings`, `xunit.v3`, `xvfb-run`.

---

### Task 1: Linux Solution, Project Scaffolding, Bundled Fonts (`Inter` + `FluentSystemIcons`), & Icons

**Files:**
- Create: `linux/Directory.Build.props`
- Create: `linux/global.json`
- Create: `linux/OpenGrind.Linux.slnx`
- Create: `linux/OpenGrind.App/OpenGrind.App.csproj`
- Create: `linux/OpenGrind.App/Assets/Fonts/Inter-Regular.ttf` (and Medium/SemiBold/Bold + `Inter-OFL.txt`)
- Create: `linux/OpenGrind.App/Assets/Fonts/FluentSystemIcons-Regular.ttf` (and `FluentSystemIcons-Filled.ttf` + `FluentSystemIcons-MIT.txt`)
- Create: `linux/tools/make-logos.py`
- Create: `linux/OpenGrind.App/Assets/Icons/opengrind-{16,24,32,48,64,128,256,512}.png`
- Create: `linux/OpenGrind.App.Tests/OpenGrind.App.Tests.csproj`
- Create: `linux/OpenGrind.App.Tests/ScaffoldTests.cs`

**Interfaces:**
- Produces: Buildable `linux/OpenGrind.Linux.slnx`, `linux/OpenGrind.App`, `linux/OpenGrind.App.Tests`, verified OFL/MIT font assets, and hicolor PNG icons generated from `mac/scripts/app/icon/icon.svg`.

- [ ] **Step 1:** Download official OFL `Inter` TTFs (`rsms/inter`) and official MIT `FluentSystemIcons-Regular.ttf` / `FluentSystemIcons-Filled.ttf` (`microsoft/fluentui-system-icons`) + license `.txt` files into `linux/OpenGrind.App/Assets/Fonts/`.
- [ ] **Step 2:** Create `linux/tools/make-logos.py` rendering `mac/scripts/app/icon/icon.svg` to hicolor PNG scales (`16`–`512`) in `linux/OpenGrind.App/Assets/Icons/` and run it.
- [ ] **Step 3:** Create `linux/Directory.Build.props`, `linux/global.json`, `linux/OpenGrind.Linux.slnx`, `linux/OpenGrind.App/OpenGrind.App.csproj`, `linux/OpenGrind.App.Tests/OpenGrind.App.Tests.csproj`, and `ScaffoldTests.cs` verifying embedded `Themes/themes.json`, `formats/server.json`, and all bundled font files load cleanly.
- [ ] **Step 4:** Run `dotnet test --project OpenGrind.App.Tests` (Cwd: `linux/`) and verify PASS.
- [ ] **Step 5:** Commit.

---

### Task 2: Linux Platform Services (`SingleWindow`, `CredentialStore`, `GraphicsAdapter`, `OutputRoutes`, `SystemVoiceEngine`, `Audio/Speech Glue`, `DesktopSettings`)

**Files:**
- Create: `linux/OpenGrind.App/Platform/SingleWindow.cs`
- Create: `linux/OpenGrind.App/Platform/CredentialStore.cs`
- Create: `linux/OpenGrind.App/Platform/GraphicsAdapter.cs`
- Create: `linux/OpenGrind.App/Platform/OutputRoutes.cs`
- Create: `linux/OpenGrind.App/Platform/SystemVoiceEngine.cs`
- Create: `linux/OpenGrind.App/Platform/SpeakerClipPlayer.cs`
- Create: `linux/OpenGrind.App/Platform/MicrophoneRecordingInput.cs`
- Create: `linux/OpenGrind.App/Platform/PackageUpdates.cs`
- Create: `linux/OpenGrind.App/Platform/DesktopSettings.cs`
- Create: `linux/OpenGrind.App/Platform/Observable.cs`
- Create: `linux/OpenGrind.App/Platform/WhileShown.cs`
- Create: `linux/OpenGrind.App/Platform/WebKeysAndMenus.cs`
- Create: `linux/OpenGrind.App/Platform/DoubleClick.cs`
- Create: `linux/OpenGrind.App/Platform/StartupTimer.cs`
- Create: `linux/OpenGrind.App/Platform/Motion.cs`
- Create: `linux/OpenGrind.App/Platform/Hover.cs`
- Create: `linux/OpenGrind.App/Platform/SystemAccent.cs`
- Create: `linux/OpenGrind.App/Platform/NotYet.cs`
- Create: `linux/OpenGrind.App/Platform/RuntimeLine.cs`
- Create: `linux/OpenGrind.App/Platform/TalkKeyWatch.cs`
- Create: `linux/OpenGrind.App.Tests/PlatformServicesTests.cs`

**Interfaces:**
- Produces: Complete `OpenGrind.App` platform layer required by linked pure files (`AppModel+*`, `VoiceRecorder`, `MicrophoneLevelMeter`, `OutputRouteWatcher`, `SparkleUpdater`, `Secrets`, `ExploreModel`, `SearchBoxModel`, etc.).
- `SingleWindow.HandOff(dataRoot)` (Unix domain socket + lockfile activation handoff).
- `CredentialStore` (`libsecret-1.so.0` + `0600` `$XDG_DATA_HOME/OpenGrind/.secrets` fallback).
- `GraphicsAdapter.LowEndMachine` (Mesa `llvmpipe`/`softpipe`/`swrast` detection).
- `DesktopSettings` (XDG Desktop Portal D-Bus `color-scheme` & `enable-animations` watcher with safe fallback).

- [ ] **Step 1 (TDD RED):** Write `PlatformServicesTests.cs` testing `SingleWindow` lock/handoff across two sockets, `CredentialStore` `0600` file fallback round-trip (API keys + account JSON + file mode `0600` check), `GraphicsAdapter` software renderer detection, `OutputRoutes` classification, and `SystemVoiceEngine`.
- [ ] **Step 2:** Verify compilation/test failure.
- [ ] **Step 3:** Implement all `linux/OpenGrind.App/Platform/` service files.
- [ ] **Step 4:** Run `dotnet test --project OpenGrind.App.Tests` and verify PASS.
- [ ] **Step 5:** Commit.

---

### Task 3: Signal Design System (`Theme`/`Palette`, `Typefaces`, `Symbols`, `Components`, `GrindComponents`, `Dropdown`, `ResizableSplit`, `LoadingSkeleton`, `LoadingOrb`, `SheetDialog`)

**Files:**
- Create: `linux/OpenGrind.App/Support/ColorTheme.cs`
- Create: `linux/OpenGrind.App/Support/Theme.cs`
- Create: `linux/OpenGrind.App/Platform/Typefaces.cs`
- Create: `linux/OpenGrind.App/Platform/Symbols.cs`
- Create: `linux/OpenGrind.App/Support/Components.cs`
- Create: `linux/OpenGrind.App/Support/GrindComponents.cs`
- Create: `linux/OpenGrind.App/Support/Dropdown.cs`
- Create: `linux/OpenGrind.App/Support/ResizableSplit.cs`
- Create: `linux/OpenGrind.App/Support/LoadingSkeleton.cs`
- Create: `linux/OpenGrind.App/Support/LoadingOrb.cs`
- Create: `linux/OpenGrind.App/Support/ScrollBars.cs`
- Create: `linux/OpenGrind.App/Support/ScrollPlace.cs`
- Create: `linux/OpenGrind.App/Support/PageWidth.cs`
- Create: `linux/OpenGrind.App/Support/CardText.cs`
- Create: `linux/OpenGrind.App/Support/AppIcon.cs`
- Create: `linux/OpenGrind.App/Support/APIKeyEntry.cs`
- Create: `linux/OpenGrind.App/Support/ModelFailureViews.cs`
- Create: `linux/OpenGrind.App/Platform/SheetDialog.cs`
- Create: `linux/OpenGrind.App.Tests/HeadlessFixture.cs`
- Create: `linux/OpenGrind.App.Tests/SignalDesignSystemTests.cs`

**Interfaces:**
- Produces: Full Avalonia "Signal" design system matching Windows/Mac tokens, typography, icons, and custom controls; `HeadlessFixture` bootstrapping `Avalonia.Headless` + Skia for UI unit tests.

- [ ] **Step 1 (TDD RED):** Write `SignalDesignSystemTests.cs` testing: (a) all 5 themes from `shared/look/themes.json` apply live in light/dark mode mutating `Palette` brushes in place, (b) every SF Symbol name in `Symbols` maps to a real glyph present in the bundled `FluentSystemIcons-*.ttf` or `OpenGrindSymbols.ttf` (verified via `SKTypeface.ContainsGlyph`), (c) `Ui.Text`/`Ui.Image`/`SignalButton`/`Dropdown`/`ResizableSplit`/`LoadingSkeleton`/`SheetDialog` instantiate and lay out cleanly under `Avalonia.Headless`.
- [ ] **Step 2:** Verify failure.
- [ ] **Step 3:** Implement all Signal theme, font, symbol, and control files.
- [ ] **Step 4:** Run `dotnet test --project OpenGrind.App.Tests` and verify PASS.
- [ ] **Step 5:** Commit.

---

### Task 4: Custom CSD Chrome (`WindowChrome`, `CaptionArea`, `TopRow`), `AppModel`, `MainWindow`, `RootView`, & `Shell`

**Files:**
- Create: `linux/OpenGrind.App/Platform/WindowChrome.cs`
- Create: `linux/OpenGrind.App/Platform/CaptionArea.cs`
- Create: `linux/OpenGrind.App/Platform/TopRow.cs`
- Create: `linux/OpenGrind.App/App.axaml`
- Create: `linux/OpenGrind.App/App.axaml.cs`
- Create: `linux/OpenGrind.App/Program.cs`
- Create: `linux/OpenGrind.App/OpenGrindApp.cs`
- Create: `linux/OpenGrind.App/App/AppModel.cs`
- Create: `linux/OpenGrind.App/App/NetworkWatch.cs`
- Create: `linux/OpenGrind.App/App/RootView.cs`
- Create: `linux/OpenGrind.App/App/RecoveryView.cs`
- Create: `linux/OpenGrind.App/App/OpenGrindCommands.cs`
- Create: `linux/OpenGrind.App/App/SidebarAccountRow.cs`
- Create: `linux/OpenGrind.App/App/SampleAccount.cs`
- Create: `linux/OpenGrind.App/Platform/AccountSheets.cs`
- Create: `linux/OpenGrind.App/Shell/SidebarParts.cs`
- Create: `linux/OpenGrind.App/Shell/UpdateViews.cs`
- Create: `linux/OpenGrind.App/Shell/VoiceDownloadLine.cs`
- Create: `linux/OpenGrind.App.Tests/WindowChromeAndShellTests.cs`

**Interfaces:**
- Produces: Full launchable Avalonia desktop window (`1512 × 945` default, `1100 × 680` min), custom CSD caption buttons (`138 × 48`, tiling WM auto-hide), `CaptionArea.KeepClear` & `Overlaps`, `RootView` sidebar + inset panel shell + overlay modal/search/caption layers, and `AppModel` linking all strictly WinUI-free `AppModel+*` partials from `../windows/OpenGrind.App/App/`.

- [ ] **Step 1 (TDD RED):** Write `WindowChromeAndShellTests.cs` verifying: (a) tiling WM detection (`sway`, `Hyprland`, `i3`, `OPENGRIND_NO_CSD=1`) sets `CaptionArea.ButtonsWidth == 0` while floating desktops (`GNOME`, `KDE`) reserve `138`, (b) `CaptionArea.KeepClear` shifts an overlapping top-right button out of `CaptionArea.Area(width)` and `CaptionArea.Overlaps` reports 0 overlaps after layout, (c) `RootView` renders sidebar + panel, switches sections (`Home`, `Explore`, `Lists`, `Companies`, `Settings`), and switches light/dark cleanly.
- [ ] **Step 2:** Verify failure.
- [ ] **Step 3:** Implement WindowChrome, CaptionArea, AppModel, MainWindow, RootView, and Shell components; link the strictly WinUI-free `AppModel+*` partials in `OpenGrind.App.csproj`.
- [ ] **Step 4:** Run `dotnet test --project OpenGrind.App.Tests` and verify PASS.
- [ ] **Step 5:** Commit.

---

### Task 5: Embedded Chromium (CEF OSR) WebView Layer (`Platform/WebPage.cs`, `Statement/PageTheme.cs`, `Statement/StatementView.cs`)

**Files:**
- Create: `linux/OpenGrind.App/Platform/WebPage.cs`
- Create: `linux/OpenGrind.App/Statement/PageTheme.cs`
- Create: `linux/OpenGrind.App/Statement/StatementView.cs`
- Create: `linux/OpenGrind.App.Tests/WebPageAndStatementTests.cs`

**Interfaces:**
- Produces: Single-process-init CEF OSR (`CefGlue.Next.Avalonia`) host with `--disable-lcd-text`, private `<DataRoot>/CEF` cache, `https://editor.opengrind.invalid/` & `https://board.opengrind.invalid/` custom scheme handlers, `window.webkit.messageHandlers` `Proxy` shim, `WebPage.Rebuilds` (3/min cap), `WebPage.Leaving` (1 s grace timer), `WebPage.ForScheme` (dark-mode + base64 `CascadiaMono-Page-*.woff2`), and `StatementView` rendering problem statements with clean headless fallback in unit tests.

- [ ] **Step 1 (TDD RED):** Write `WebPageAndStatementTests.cs` testing `WebPage.Rebuilds` (3 allowed per minute, 4th denied), `WebPage.ForScheme` injecting dark CSS + base64 `CascadiaMono` WOFF2, `WebPage.Shim` proxy shape, and `StatementView` displaying `StatementHTML` / `SQLStatementHTML` content cleanly under `Avalonia.Headless`.
- [ ] **Step 2:** Verify failure.
- [ ] **Step 3:** Implement `Platform/WebPage.cs`, `Statement/PageTheme.cs`, and `Statement/StatementView.cs`.
- [ ] **Step 4:** Run `dotnet test --project OpenGrind.App.Tests` and verify PASS.
- [ ] **Step 5:** Commit.

---

### Task 6: Core Library Screens — Part 1 (`Home` + `HomeArt`, `Goal`, `Explore` + Virtualized `ExploreTable`)

**Files:**
- Create: `linux/OpenGrind.App/Home/HomeArtEngine.cs`
- Create: `linux/OpenGrind.App/Home/HomeArtView.cs`
- Create: `linux/OpenGrind.App/Home/HomeScreen.cs`
- Create: `linux/OpenGrind.App/Goal/GoalPage.cs`
- Create: `linux/OpenGrind.App/Explore/ExploreMenu.cs`
- Create: `linux/OpenGrind.App/Explore/ExploreTable.cs`
- Create: `linux/OpenGrind.App/Explore/ExploreScreen.cs`
- Create: `linux/OpenGrind.App.Tests/HomeGoalExploreTests.cs`

**Interfaces:**
- Consumes: Linked `HomeArtScenes.cs`, `HomeLayout.cs`, `ExploreModel.cs`, `LibraryFilters.cs`.
- Produces: Full Signal `HomeScreen` (with Skia geometric `HomeArtView` respecting `HomeArtClock.Still`), `GoalPage`, and `ExploreScreen` with virtualized `ExploreTable`, category strip, subject sidebar, search, filters, and sort.

- [ ] **Step 1 (TDD RED):** Write `HomeGoalExploreTests.cs` verifying `HomeScreen`, `GoalPage`, and `ExploreScreen` layout cleanly at `1800 × 1000` and `1100 × 700` with zero `CaptionArea.Overlaps`, and `ExploreScreen` responds to category/search/difficulty/sort changes.
- [ ] **Step 2:** Verify failure.
- [ ] **Step 3:** Implement `Home`, `Goal`, and `Explore` screens.
- [ ] **Step 4:** Run `dotnet test --project OpenGrind.App.Tests` and verify PASS.
- [ ] **Step 5:** Commit.

---

### Task 7: Core Library Screens — Part 2 (`Lists`, `Companies`, `Question`, `Search`)

**Files:**
- Create: `linux/OpenGrind.App/Lists/{ListsView.cs,ListDetailView.cs,ListOutline.cs,ListNameSheet.cs,ListSheets.cs,CompanyListSheet.cs}`
- Create: `linux/OpenGrind.App/Companies/{CompaniesView.cs,CompanyScreen.cs}`
- Create: `linux/OpenGrind.App/Question/{QuestionView.cs,QuestionSolutions.cs,ApproachSolution.cs,PageSolutionReader.cs,BuildSolutionsTab.cs,QuestionSidePanel.cs,QuestionAskedAt.cs,AskedAtMonths.cs,AskedAtSection.cs,DeckBar.cs,QuestionMenu.cs,QuestionFlagLine.cs,QuestionFlagSheet.cs,QuestionTapSheet.cs}`
- Create: `linux/OpenGrind.App/Search/SearchBox.cs`
- Create: `linux/OpenGrind.App.Tests/LibraryDetailScreensTests.cs`

**Interfaces:**
- Consumes: Linked `CatalogListCache.cs`, `CompanyBrowse.cs`, `LoopWords.cs`, `ListDetailViewRules.cs`, `SearchBoxModel.cs`, `StatementHTML.cs`, `MarkdownHTML.cs`, `SQLStatementHTML.cs`, `CodeColours.cs`.
- Produces: Complete Lists, Companies, Question (Statement, Solutions, History, Asked At, Side Panel, Flags), and Search overlay views.

- [ ] **Step 1 (TDD RED):** Write `LibraryDetailScreensTests.cs` verifying `ListsView`, `ListDetailView`, `CompaniesView`, `CompanyScreen`, `QuestionView`, and `SearchBox` render and navigate cleanly with zero `CaptionArea.Overlaps`.
- [ ] **Step 2:** Verify failure.
- [ ] **Step 3:** Implement `Lists`, `Companies`, `Question`, and `Search` views.
- [ ] **Step 4:** Run `dotnet test --project OpenGrind.App.Tests` and verify PASS.
- [ ] **Step 5:** Commit.

---

### Task 8: Settings, Onboarding, & Headless `xvfb-run` Tour Harness (`WindowSnapshot`, `ShellTour`, `SharedTour`, `linux/tools/tour.sh`)

**Files:**
- Create: `linux/OpenGrind.App/Settings/{SettingsView.cs,SettingsStyle.cs,AppearancePane.cs,KeysPane.cs,ModelsPane.cs,ModelAvailabilityLine.cs,VoicePane.cs,HearingSection.cs,ReportPolicySection.cs,AdvancedPane.cs,AddVoiceSheet.cs}`
- Create: `linux/OpenGrind.App/Support/{VoiceDropdown.cs,VoiceSampleViews.cs}`
- Create: `linux/OpenGrind.App/Onboarding/OnboardingView.cs`
- Create: `linux/OpenGrind.App/App/WindowSnapshot.cs`
- Create: `linux/OpenGrind.App/Shell/ShellTour.cs`
- Create: `linux/OpenGrind.App/App/SharedTour.cs`
- Create: `linux/tools/tour.sh`
- Create: `linux/OpenGrind.App.Tests/SettingsOnboardingTourTests.cs`

**Interfaces:**
- Consumes: Linked `OnboardingModel.cs`, `APIKeyController.cs`, `AddVoiceModel.cs`, `TalkerCaption.cs`, `NavigationCheck.cs`, `ScreensTour.cs`.
- Produces: Full Settings (all panes) & Onboarding views, `WindowSnapshot` (`RenderTargetBitmap` PNG writer + `-2.png` modal capture), headless `ShellTour` & `SharedTour`, and `linux/tools/tour.sh` driving `xvfb-run`.

- [ ] **Step 1 (TDD RED):** Write `SettingsOnboardingTourTests.cs` verifying `SettingsView` (all panes + live theme switch), `OnboardingView`, and `WindowSnapshot` writing valid non-blank PNGs under `Avalonia.Headless`.
- [ ] **Step 2:** Verify failure.
- [ ] **Step 3:** Implement `Settings`, `Onboarding`, `WindowSnapshot`, `ShellTour`, `SharedTour`, and `linux/tools/tour.sh`.
- [ ] **Step 4:** Run `dotnet test --project OpenGrind.App.Tests` AND run real `linux/tools/tour.sh --shell` under `xvfb-run`; confirm 0 failures in `navigation-check.txt`, 0 overlaps in `caption-check.txt`, and inspect rendered PNG screenshots visually with `view_file`!
- [ ] **Step 5:** Commit.

---

### Task 9: CI & Local Script Wiring (`local.sh`, `ci_plan.py`, `ci.yml`) + Full Milestone 2 Verification & Fresh-Context Review

**Files:**
- Modify: `jobs/local/ci_plan.py`
- Modify: `.github/workflows/ci.yml`
- Modify: `jobs/local/local.sh`

**Interfaces:**
- Produces: PR CI on `ubuntu-latest` (`x64`) running `dotnet test` on `linux/OpenGrind.Linux.slnx` + offline `xvfb-run` `ShellTour` (checking `navigation-check.txt` and `caption-check.txt`) whenever `linux/`, `windows/OpenGrind.Runner/Platform/`, `windows/OpenGrind.Speech/`, `shared/`, or `formats/` change.

- [ ] **Step 1:** Update `jobs/local/ci_plan.py` (with unit tests if `ci_plan.py` has tests!), `.github/workflows/ci.yml`, and `jobs/local/local.sh`.
- [ ] **Step 2:** Run full Milestone 2 verification: `dotnet test` across Linux & shared projects, `linux/tools/tour.sh --shell` under `xvfb-run`, `python3 jobs/check-parity/check_parity.py`, and `python3 jobs/check-docs/check_docs.py`.
- [ ] **Step 3:** Commit and run fresh-context whole-branch code review (`review-package`) on Milestone 2; fix all Critical/Important findings with TDD before moving to Milestone 3.
