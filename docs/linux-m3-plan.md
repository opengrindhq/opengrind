# Linux Avalonia App — Milestone 3 Implementation Plan

Implements Milestone 3 of `docs/linux-app-design.md`: Practice rooms (DSA, SQL, Build, Codebase, Online Assessment), System Design room, Behavioural StoryPage, Setup/Start sheets, and live Chromium CEF OSR CodeMirror + Excalidraw integration.

---

## Architecture Notes

- **Strictly WinUI-free links only:** Never link mixed `#if !OG_PURE` WinUI files from `windows/OpenGrind.App`. Link the 26 verified pure C# model files directly; port the 4 files with a single `DispatcherQueue`/`Clipboard` call (`PracticeModel+Build.cs`, `PracticeModel+Codebase.cs`, `AppModel+Help.cs`, `AppModel+RoomLeaving.cs`) cleanly into `linux/OpenGrind.App/`.
- **Clean M3↔M4 stubs:** Introduce lightweight `Support/SamOrb.cs` (replaced by SkSL `SamOrbRenderer` in M4) and minimal `Room/InterviewModel.cs` stub so pure M3 models (`SetupModel.cs`, `AppModel+Practice.cs`, `StatementPane.cs`) compile unmodified without altering `windows/OpenGrind.App`.
- **Live CEF OSR (`CefGlue.Next.Avalonia 156.8078.80`):**
  - `EditorController` and `BoardController` register document-start init scripts (`WebPage.Shim + config.UserScriptSource + keys + scrollbars + mono font`) via `WebPage.RegisterInitScript` and load `index.html?og=<token>` so `DirectorySchemeHandlerFactory` injects same-origin `<script src="/__opengrind_init.js?og=<token>"></script>` before `editor.js` / `board.js` (100% CSP `script-src 'self'` compliant).
  - `BoardController.Await` uses `window.webkit.messageHandlers.opengrindReply.postMessage(...)` because CEF's `EvaluateJavaScript` does not await JS Promises.
  - Headless unit tests keep `WebPage.UseEmbeddedBrowser = false`; a live `xvfb-run` CEF smoke test verifies real Chromium rendering & JS↔C# round-trip.

---

## Tasks

### Task 1: Pure M3 Links, M4 Bridge Stubs, `AppModel` Room Hooks, `EditorController`, & `BoardController`
- Link 26 verified pure M3 files into `linux/OpenGrind.App/OpenGrind.App.csproj`.
- Add minimal `Support/SamOrb.cs` and `Room/InterviewModel.cs` stubs.
- Port `Practice/{PracticeModel+Build.cs,PracticeModel+Codebase.cs,AppModel+Help.cs}`, `App/AppModel+RoomLeaving.cs`, and wire `AppModel.cs` / `AppModel+Grind.cs`.
- Port `Room/EditorController.cs` and `Board/BoardController.cs` on `AvaloniaCefBrowser`.
- **Tests:** `linux/OpenGrind.App.Tests/EditorBoardControllerTests.cs`.

### Task 2: Shared Room Chrome & Panels
- Port `Board/EditorPanel.cs` (`EditorPanelBody : Canvas` keeping editor & board mounted with `IsVisible`), `Room/{RoomColumns.cs,EditorLanguage.cs,AutocompleteSwitch.cs,StatementPane.cs,ResultsPanel.cs,CustomTestsSection.cs}`, M3 `ResultsStrip` in `Room/EditorArea.cs`, full UI views in `Room/SolveMoment.cs`, and `RoomBackLink` + leave confirmation in `Room/RoomTopRow.cs`.
- **Tests:** `linux/OpenGrind.App.Tests/RoomChromeTests.cs`.

### Task 3: Setup & Session Start Sheets
- Link `Setup/SetupModel.cs` (zero WinUI imports) and port `Setup/{StartSheet.cs,StartSheetParts.cs,PlanStartRows.cs,DossierInspector.cs}` and `Practice/{HelpStartSheet.cs,PracticeHelp.cs}`.
- Wire `App.Setup` and `App.HelpStart` in `RootView`.
- **Tests:** `linux/OpenGrind.App.Tests/SetupSheetsTests.cs`.

### Task 4: Coding, SQL, Build & Assessment Practice Room
- Port `Practice/{BuildFilesView.cs,BuildStatementPane.cs,AssessmentRunViews.cs,PracticeAttemptView.cs}` and core `PracticeScreen.cs`; wire `RootView.ShowRoom()` and `QuestionView` Attempts tab.
- **Tests:** `linux/OpenGrind.App.Tests/PracticeRoomTests.cs`.

### Task 5: Codebase & App-Task Room
- Port `Practice/{CodebaseKickoff.cs,CodebasePhaseSteps.cs,CodebaseSideChrome.cs,CodebaseViews.cs,CodebaseInterviewViews.cs,ProjectSearchView.cs,ProjectChangesView.cs}` and connect them in `PracticeScreen.cs`.
- **Tests:** `linux/OpenGrind.App.Tests/CodebaseRoomUiTests.cs`.

### Task 6: System Design Room & Behavioural StoryPage
- Port `SystemDesign/{SystemDesignQuestionView.cs,SystemDesignScreen.cs}` and `Rooms/StoryPage.cs`; route `Route.SystemDesignQuestion`, `Route.Story`, and `App.SystemDesignPractice` in `RootView`.
- **Tests:** `linux/OpenGrind.App.Tests/SystemDesignAndStoryTests.cs`.

### Task 7: Live CEF OSR End-to-End Verification & M3 `SharedTour` Stops
- Wire all M3 stops in `linux/OpenGrind.App/App/SharedTour.cs`.
- Run a live `xvfb-run` CEF OSR smoke test verifying real CodeMirror & Excalidraw `ready`, JS↔C# round-trip, and `bwrap` execution.
- Visually inspect rendered M3 screenshots with `view_file` and confirm zero caption overlaps.

### Task 8: Milestone 3 Fresh-Context Code Review & Sign-Off
- Run full unit tests, `tour.sh --shell`, `tour.sh --shared`, `check_docs.py`, and `check_parity.py`.
- Spawn fresh-context `research` subagent (`Milestone 3 Code Reviewer`) across all M3 commits; fix all Critical/Important findings with TDD before advancing to Milestone 4.
