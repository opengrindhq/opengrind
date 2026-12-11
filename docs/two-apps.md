# Changing the apps together

The Mac app (Swift, `mac/`), the Windows app (C# with WinUI 3, `windows/`) and the Linux app (C# with Avalonia, `linux/`) are twins. A change to one is made to the others, by you, in the same change. This is how.

Windows and Linux share the `.NET 10` domain libraries under `windows/` and the pure C# UI logic linked into `linux/OpenGrind.App/OpenGrind.App.csproj`. The logic builds and tests on Mac, Windows and Linux. The Windows app runs on the Windows build VM; the Linux app runs natively or under `xvfb-run`.

## 1. Decide where the change starts

- **A screen or system glue** (a view, the microphone, the keychain): it lives in each app. Go to step 2.
- **A file format, the colour themes, a recorded test case, the tour**: it lives once, in `formats/` or `shared/`. Go to step 6.
- **Logic** (an engine, a parser, a prompt builder): write the Swift first. It is the reference. Then go to step 2.

## 2. Find the twins

Each twin has the same path under its app and the same names:

| Mac | Windows | Linux |
|---|---|---|
| `mac/Sources/OpenGrind<M>/<rel>/<Name>.swift` | `windows/OpenGrind.<M>/<rel>/<Name>.cs` | shared via `windows/OpenGrind.<M>/` (libraries) or linked in `linux/OpenGrind.App/OpenGrind.App.csproj` |
| a screen: `mac/Sources/OpenGrindApp/<rel>/<Name>.swift` | `windows/OpenGrind.App/<rel>/<Name>.cs` (or `.xaml` + `.xaml.cs`) | `linux/OpenGrind.App/<rel>/<Name>.cs` |
| `mac/Tests/OpenGrind<M>Tests/<rel>/<Name>.swift` | `windows/OpenGrind.<M>.Tests/<rel>/<Name>.cs` | shared via `windows/OpenGrind.<M>.Tests/` |

File names stay identical, `+` included: `InterviewEngine+Board.swift` is `InterviewEngine+Board.cs`. If a twin doesn't exist, create it. Run `jobs/check-parity/check_parity.py --status` to see how far each Mac folder has got.

## 3. Port with the same names

Types, files, members and test names match. C# casing applies: `nextPhase()` becomes `NextPhase()`, a property `isRunning` becomes `IsRunning`. Parameter labels become parameter names. Keep the same order of members, so a reader can lay the two files side by side. Change the tests in the same way; a test that exists on one side exists on the other.

Put anything that only the other system has (a Windows API call, a Mac framework) in a platform file: `Platform/` on Windows, a Mac-only folder in `parity.json`. Those files have no twin.

## 4. Logic: how Swift maps to C#

One namespace per project (`OpenGrind.Core`, `OpenGrind.Data`, and `.Tests` after it), whatever the folder. Code that has no Swift twin (the JSON context, small adapters) goes in the project's `Platform/` folder.

| Swift | C# |
|---|---|
| `struct` | `sealed record` (a class): `var` is `{ get; set; }`, `let` is `{ get; init; }`, an `init` is a constructor with the same parameters and defaults. Where Swift copies a value and changes the copy, copy it with `with { }`, and copy any list you change. |
| `==` on a struct that holds arrays or dictionaries | a record compares collections by reference. Compare them explicitly where the logic needs it; tests use `Assert.Equivalent(expected, actual, strict: true)`. |
| `enum` with no payloads | `enum`. A `String` raw value: `[JsonConverter(typeof(RawEnum<T>))]`, the raw value being the camelCase member name or its `[JsonStringEnumMemberName]`; `.rawValue` is `RawEnum.Of(x)`, `init(rawValue:)` is `RawEnum.Parse<T>(s)`. |
| `enum` with payloads | `abstract record X` with a nested `sealed record` per case (`SyncOutcome.Updated(int Seq, List<string> Shards)`); read it with a `switch` on the type. A case with no payload is a `sealed record` with no parameters. |
| an `Error` enum or struct | `abstract class XError : Exception` with a nested `sealed class` per case (or one class for a struct). `errorDescription` is `Message`; a Swift member named like an `Exception` member gets a longer name (`SQLiteError.message` is `ErrorMessage`). |
| optional, `if let` | `T?`, `is { } x`. `try?` is a `try`/`catch` that gives `null`. |
| `Codable`, synthesized | System.Text.Json source generation: register the type in `Platform/<Project>Json.cs`. Names stay camelCase; a nil optional is left out. A key Swift requires (a non-optional property, default value or not) is `[JsonRequired]`. |
| `Codable`, written by hand, or an enum with payloads | a `JsonConverter<T>` nested in the type, named `Coding`, on the type with `[JsonConverter]`. It writes the shape Swift writes: an enum with payloads is `{"case":{"label":value}}`, `_0` for an unlabelled one. |
| `Date`, `TimeInterval`, `Data` | `DateTimeOffset`, `double` seconds, `byte[]`. A `Date` in JSON is written as the Swift encoder in use writes it: default (`SwiftDate`, seconds since 2001) or `.iso8601`. |
| `Int`, `Int64`, `[T]`, `[K: V]`, `Set` | `int` (or `long` where it can pass 2^31), `long`, `List<T>`, `Dictionary<K, V>`, `HashSet<T>`. |
| `String` counts | Swift counts characters, C# UTF-16 units. Where a count or a cut can split an emoji or an accent, count text elements (`StringInfo`). |
| file `URL`, web `URL` | `string` path, `Uri`. |
| `protocol` | `interface` with an `I` (`Fetching` is `IFetching`). |
| `extension` in another file | the type is `partial`; the extension is a `partial` part in a file of the same name (`InterviewEngine+Board.cs`, `FormerIDs.cs`). |
| `extension` of a type from elsewhere (`Array where Element == X`) | a C# 14 `extension` block in a static class `<File>Extensions` in the same file. |
| a namespace `enum` (no cases) | `static class`. |
| a top-level `func` | a static method of a static class named after the file (`fileHash` in `Pointer.swift` is `Pointer.FileHash`). |
| an `init` with a label (`init(strictness:)`) | a static `Of(...)`. |
| two names C# can't tell apart (a nested type and a member, a method and a property, `date(_:)` and `date(stamp:)`) | the type gets `Type` (`RunResult.StatusType`), a case that clashes gets `Case`, a method gets a word that says what it takes (`DateFromStamp`, `CheckHealth`). |
| a `JSONValue?` property | `[JsonConverter(typeof(JSONValue.OptionalCoding))]`, so a JSON null is no value. A record with a nullable constructor parameter and no default needs `[JsonConstructor] internal X()`, or its key becomes required. |
| `throws` | throws an exception. |
| `async`, `AsyncStream` | `Task`, `Task<T>`, `IAsyncEnumerable<T>`; a `CancellationToken` only where Swift checks cancellation. |
| `actor` | `sealed class` whose state is touched only inside `lock (gate)` on a `System.Threading.Lock`, never held across an `await` (an actor is reentrant at each `await`; so is this). An actor with a large state and many files (`InterviewEngine`) runs all its code on an `EngineActor` (`Platform/EngineActor.cs`): one exclusive scheduler, so its methods need no locks; a public method is `Task`-returning and wraps its body in `Actor.Run`, a `Task { }` inside it is `Actor.Spawn`. |
| `Mutex`, `NSLock`, `NSRecursiveLock` | `System.Threading.Lock` with `lock` (it is recursive). |
| `defer` | `try`/`finally`. |
| bundled resources | embedded resources, `LogicalName` the path under the Mac's `Resources/`, read from where the one copy lives (`formats/`, `shared/`). |
| test data | read from its one copy by path (`#filePath` in Swift, `[CallerFilePath]` in C#): `shared/fixtures/<area>/`. A recorded case is made by running the Swift code. |
| Swift Testing `@Suite struct X`, `@Test func someCase()` | `public class X`, `[Fact] public void SomeCase()`; `@Test(arguments:)` is a `[Theory]`. `#expect(a == b)` is `Assert.Equal(b, a)`; `#expect(throws:)` is `Assert.Throws`. |

### Build and test the Windows logic

The logic projects target plain `net10.0`, so a Mac builds and tests them. With the .NET 10 SDK in `~/.dotnet`:

```bash
export DOTNET_ROOT=$HOME/.dotnet PATH=$HOME/.dotnet:$PATH DOTNET_CLI_TELEMETRY_OPTOUT=1
cd windows                                   # global.json here turns on Microsoft.Testing.Platform
dotnet build OpenGrind.slnx
dotnet test --solution OpenGrind.slnx
dotnet test --project OpenGrind.Data.Tests --filter-method '*SyncTests*'   # one suite
```

MSBuild's reused nodes and the compiler server stay running after a build and hold several GB: `dotnet build-server shutdown` stops them (`check` does it after its run).

`windows/tools/typecheck-app.sh [prefix ...]` type-checks the app's C# on a Mac, in seconds, with the XAML pages' generated parts left out: run it before a VM build. `jobs/local/local.sh check` runs the tests when `windows/` changed. The app project, `windows/OpenGrind.App`, isn't in the solution: WinUI builds only on Windows. The screens' pure logic is tested anyway: `OpenGrind.App.Tests` compiles those files from where they live, with `OG_PURE` defined, so a file that also draws keeps its WinUI parts between `#if !OG_PURE` and `#endif`.

### Build, run and tour the Windows app

The app is built and run on a Windows 11 Arm64 VM on this Mac, headless, driven by `windows/tools/vm/win.sh` (read it for every command). Once, and again when the catalog's live seq moves: `windows/tools/bundle-shards.sh` puts the live pointer and shards in `windows/OpenGrind.App/Resources/Shards` (never committed), so a first launch needs no network.

```bash
jobs/local/local.sh windows            # start the VM if needed, push, build, run shared/tour.json, pull the pictures
jobs/local/local.sh windows build      # or one step: push, build, tour or pull
windows/tools/vm/win.sh run-ui 'C:\og\windows\OpenGrind.App\bin\ARM64\Debug\net10.0-windows10.0.19041.0\win-arm64\OpenGrind.exe' '--data-root=C:\og\.vm\data'
windows/tools/vm/win.sh screen /tmp/desk.png   # the whole desktop, to judge the title bar and the window
windows/tools/vm/win.sh stop
```

The VM has sound (an Intel HDA device, `lib.sh`): what Windows plays comes out of the Mac's speakers, and the microphone hears silence. It lists two "Speakers"; only the one named `Speakers (2-` reaches the Mac. Speech is measured with `windows/tools/voice-bench`: `fetch-models.ps1` and `make-clips.py` fetch what it needs, `run-all.ps1` runs it.

`local.sh windows` also pushes the online assessment stops' questions from the built catalog (`mac/build/catalog`, when it is there) and names them to the tour in `OPENGRIND_TOUR_CATALOG`. The tour's pictures land in `~/.cache/opengrind-tour/windows/`, beside the Mac's in `…/mac/`, with the same names. `tour.txt` lists the stops whose screens aren't on Windows yet. The app takes `--tour=`, `--snapshots=`, `--data-root=`, `--appearance=`, `--accent=` and `--size=WxH`; `--shell-tour` (with `--tour-others`) runs the shell's own tour and navigation check, the twin of the Mac's, and writes `navigation-check.txt` beside its pictures.

What makes it a Windows app lives in `windows/OpenGrind.App/Platform/`, which has no twin:

- **The title bar** (`WindowChrome`): the page is laid out under the whole window, as on the Mac, with Windows' own caption buttons (so snap layouts work) in the palette's colours, in the tall 48-pixel row. The Mac's top row is Windows' caption region: the top 52 points and the sidebar's empty space drag, double-click to maximize and right-click for the system menu; every control in them is a pass-through region. The caption buttons sit over the page, at the right of that row, where the Mac has nothing: a room's top row leaves room for them (`RoomTopRow`), and a library page's top-right control calls `CaptionArea.KeepClear`, which moves it left while it would reach under them (with the sidebar hidden the panel starts below the row and it stays put). The move is capped at the buttons' width: a control in a panel that can't move would otherwise grow its margin on every layout pass until WinUI throws a layout cycle and the app closes (a Fundamentals card at 1100 pixels did). XAML's pictures leave Windows' buttons out, so the tour draws a stand-in for them and writes `caption-check.txt`, every button, field and text under them on each stop: it should list nothing.
- **The window** (`MainWindow`, `SingleWindow`, `SystemAccent`): one copy per data root, as on the Mac; a second launch hands its activation to the first (`AppInstance` keyed by the data root's path, so the tour's runs stay apart) and quits, and the first comes forward. The window keeps its place and size in `window.placement` and comes back there if that display is still attached, else opens at its first size, shrunk to the work area: 1512 by 945 is more than a laptop at 125 or 150% has. WinUI's own controls (a dialog's default button, a slider's thumb, selected text) take Windows' accent unless told otherwise, so `SystemAccent` points the `SystemAccentColor` family at the app's colour; a control already drawn keeps the old one until it is made again. A `ContentDialog` doesn't take the root's theme: each sets `RequestedTheme` from `Palette.IsDark`. Closing asks first if a Build draft couldn't be saved, and ends a running interview and saves it, as quitting the Mac app does.
- **Type** (`Typefaces`): Segoe UI Variable for SF Pro, its Display, Text and Small cuts at SF's own switch points, with SF's line height (1.19) and weights nudged up (medium 560, semibold 650) so pages line up and read with the Mac's. Cascadia Mono, carried in `Assets/Fonts` with its OFL licence, for SF Mono. Windows itself has no Cascadia Mono and a web page loaded from a string can't reach the app's files, so the statement pages carry a small cut of it inline (`WebPage.ForScheme`, made by `windows/tools/fonts/page_mono.py`). Its superscript digits are the full digits set smaller: Cascadia's own are a third of a digit high, and a constraint's 10⁴ read as a dot at 11.5 px.
- **Text in web views** (`WebPage`): greyscale, as WKWebView's is, by Chromium's `--disable-lcd-text` in the app's own WebView2 environment, always on; ClearType fringes light text on a dark page with colour. A sheet's dimming (WinUI's smoke layer) covers the web views on screen with no help; only the tour's picture, which lays each web view's capture over XAML's render, has to darken them itself (`WindowSnapshot.Save(dim:)`), and draw XAML that floats over a page again over the page's capture: an interview's reply dock (`overlays:`), and Go to file (`floating:`), whose light card is the page's own colour.
- **A page's web view lives with its page** (`WebPage.Leaving`): WebView2 keeps its browser's renderer until the control is closed, and nothing closes a control that has only left the tree (WKWebView frees its page with the SwiftUI view), so a statement or chapter page's view (`StatementWebView`, `SystemDesignPageView`) closes its web view once it has stayed out of the tree for a second, and starts a new one if it comes back (a room's solution tab swapped for the question loads the page again at the top, as the Mac's does). The editor and the board, which a room owns, are closed by the room's `TearDown`. A new kind of page view does the same, or every page it shows stays in memory.
- **Icons** (`Symbols`): one map from SF Symbol names to Segoe Fluent Icons glyphs, drawn 1.15 times the symbol's point size. Ported code keeps the Mac's names (`Ui.Image("house", 14, …)`). The few with no Fluent glyph that reads like the Mac's (a plain pulse, a waveform, a person in a circle) are drawn in the app's own small font, `OpenGrindSymbols.ttf` (`windows/tools/fonts/own_symbols.py`).
- **Motion** (`Motion`): SwiftUI's springs as composition springs (period from the duration, damping from the bounce), ease-outs as implicit transitions, all off when Windows' animation effects are off or the app's own Reduce animations is on (`Motion.Enabled`, the Mac's `\.reducesMotion`). Anything that moves for a long time runs on the compositor, never as a dependent XAML animation, which the UI thread steps and redraws every frame: Home's moving dashes are composition line shapes (`HomeArt.DashMotion`). Without a GPU the compositor still draws each frame on the CPU (about half a core idle on Home on the build VM), so a PC that draws in software (`GraphicsAdapter`) starts with Reduce animations on, as a low-end one does. No glass or Mica of our own.
- **Sam's orb** (`Support/SamOrbRenderer.cs`): the Mac's Metal shader as HLSL (`SamOrbShader.cs`, the same uniforms), drawn with Direct3D 11 into a composition drawing surface, not a `SwapChainPanel` (on some machines its swap chain shows as an opaque black square round the sphere), on one render thread paced by the display's vertical blank. `SamOrbMotion.cs` is the Mac's, line for line, and its tests run on a Mac. Change the shader on the Mac first and carry the change into the HLSL by hand; the uniforms' layout is the one thing both sides must keep (the renderer writes it field by field). With no usable device the orb draws the flat sphere it had before; the tour's pictures draw each orb from the shader's settled look, as the Mac's do.
- **Views that redraw for the model** (`WhileShown`): SwiftUI redraws only what is on screen. A WinUI view listens to `AppModel` with `WhileShown.Attach`, from Loaded to Unloaded, never from its constructor: a view made and replaced before it showed is never unloaded and would redraw off screen. A view that rebuilds keeps no element it reuses inside the old tree; adding it to the new one throws.
- **A sheet over a sheet** (`AccountSheets`, `SheetDialog.Over`): WinUI shows one dialog at a time, so while the welcome sheet or a start sheet is up, sign-in, buying, the plan's sheet and the key sheet are drawn inside its dialog, over it, where the Mac opens a second sheet; Cancel leaves the one underneath as it was. The sign-out question and a sign-in that belongs to another account are dialogs of their own and wait until no sheet is up.
- **Controls in the top row** (`TopRow`): a page's buttons and fields that sit in the top 52 points (Back, Pin, Companies' search) register with `TopRow.Register`, or a press on them would drag the window; the shared pieces (`PageHeader`, `BackLink`, `PinButton`, `SearchWell`, `FilterMenu`) do it themselves.
- **Keys**: Ctrl for ⌘, Alt for ⌥, Shift for ⌃ (the sidebar is Ctrl+Shift+S). There is no menu bar: `OpenGrindCommands` puts the library's commands on the window as accelerators, with the Mac's conditions for when one rests; the room screens lay the Interview menu's own on the room. A web view with the keyboard keeps every key from the window's accelerators, so the editor's page passes the room's keys it doesn't use (Ctrl+P, Ctrl+Shift+F, Ctrl+L, Ctrl+K, Ctrl+M, Ctrl+T and the like, `RoomKeys`) to the practice or interview room by message; Ctrl+[ stays the editor's outdent. The editor's right-click menu is Cut, Copy, Paste and Select all (and Go to definition and Find usages in a project room), and no page shows the browser's Back, Reload or Inspect (`WebMenu`). Per-monitor DPI (`app.manifest`): sizes are DIPs, so 100%, 125% and 150% lay out the same.
- **The whiteboard** (`Board/`, in WebView2): the page is `shared/web/board`, the one copy the Mac's synced copy comes from (`mac/board/build.sh` builds into it). `BoardController` hosts it as `EditorController` hosts the editor, and one thing differs: `ExecuteScriptAsync` doesn't wait for a promise, so a call that does (`snapshotNow`, `board.call`) is wrapped by the host in a script that posts the settled value back by id. The page's keys are the Command key's (`keys.js`), so a small script at document creation keeps Ctrl+1, Ctrl+2, Ctrl+Tab, Ctrl+\, Ctrl+[ and Ctrl+Shift+[ ] from Excalidraw and the window's accelerators get them. Pen, touch and mouse arrive as pointer events, which Excalidraw reads (pen pressure, palm rejection through its pen mode); the web view's own pinch zoom is off so a pinch is Excalidraw's. The panel's panes are laid out by `PanelArrangement` (pure, tested) in a `Canvas`, and a hidden pane is Collapsed, never removed, so once its page has started its drawing, undo history and zoom stay. The `WebView2` is made, and the page loaded, the first time the board is shown or an engine call that needs the page arrives (`EnsureStarted`, as the Mac's `start`); the room's open and each reply heard don't start it, and wait in order until something does. A web view can't be rounded to the panel's corners as WKWebView is, so the panes meet them square.
- **The code runner** (`windows/OpenGrind.Runner/Platform/`): each run in a Job Object and an AppContainer; a runtime nothing installed covers is downloaded once, checked against its pinned SHA-256, into `%LocalAppData%\OpenGrind\runtimes\<lang>\<version>`. An Apps question's framework packages (`formats/stacks.json`) go the same way into `packages`, and the finished folder is granted to the AppContainer as a runtime is; an Express run reaches them through a directory junction (`Links`), since only an administrator may make a symbolic link. The runs themselves (`Apps/FrameworkRun`) are twins; `docs/mac/modules/runner.md` says how they work. Three things differ in the container, each because it may not read C:\ or C:\Users: Node runs with the symlink flags every Node run has; the Java compile runs in its job outside the container (`Sandbox.CompilesOutsideTheContainer`: javac's zip file system asks for each jar's real path, and with `-proc:none` it runs nothing of the project's); and Java can make no temporary file there (it asks for C:\'s volume information first), so the compiled classes name Mockito's subclass mock maker, which needs none, where the Mac uses the inline one (`Sandbox.PrepareJavaClasses`): a test that mocks a final class or a static method fails on Windows only. The start sheet's runtime row for an app task (`LocalCodeRunner.RuntimeProblem`) stays quiet where a pinned runtime can be downloaded, since the run fetches it; the Mac's names the runtime to install. The container is never granted the person's own window station and desktop (`Sandbox.OnPersonsDesktop`): every program they run shares them, and a change to their security stops the GPU process of Edge, Chrome and every WebView2 app until the person signs out. It gets in there as every app package does; only a session with no display, such as the tests' SSH session, grants it its own. `windows/tools/vm/desktop-probe.ps1` tries such a change against Edge on the VM's desktop. To try them in the VM: `OG_LANE=<name> windows/tools/vm/win.sh push windows shared formats`, then `win.sh test windows/OpenGrind.Runner.Tests/OpenGrind.Runner.Tests.csproj "--filter-class *AppRunTests"`; `OPENGRIND_KEEP_RUNS=<folder>` keeps each run's folder for its `.opengrind\run.log`.
- **Speech** (`windows/OpenGrind.Speech`): the Mac's `OpenGrindAudio` as its own windows-only project on plain net10.0, so it builds and tests on a Mac: ONNX Runtime 1.32 on the CPU for the ears (Silero, Smart Turn, Parakeet EOU and TDT) and Pocket TTS, NAudio 3.3's WASAPI builders for the devices, `SpeechModelManager` for the downloads (from our own files host in parts, with the pinned upstream address as the fallback, size and SHA-256 per file from `formats/models.json`, into `%LocalAppData%\OpenGrind\models`), `WindowsSpeechStack` as `SpeechStack`. The Mac's code is the reference for the ears (`SpeechPipeline`, `VoiceActivityTracker`, `LocalSpeechOutput`, `HeardText`, `TimeStretcher` are line-for-line ports, and the Mac's tests of them are twinned in `OpenGrind.Speech.Tests`); change one, change the other. What differs on purpose: Silero runs one stream that scores each 32 ms window once (the Mac's model takes only 256 ms, so it needs four), and a 256 ms window, every 64 ms as on the Mac, takes the second highest of its eight, the re-decode window is 12 s at most, there is one recogniser (Parakeet TDT v2) and one engine (Pocket TTS) to download, and the system voice is Windows' own (`Platform/SystemVoiceEngine.cs`). Whether the capture has Windows' own echo canceller is known only once it has started (NAudio's `AcousticEchoCancellationControl` is null before `StartRecording`), so `WasapiBackend` picks system, software or none after the start, and runs our canceller only where Windows has none and the output isn't headphones. Tests that need the model files skip, with the reason, where the files aren't (`OG_SPEECH_MODELS`, `OG_SPEECH_CLIPS`). On the VM, `OG_SPEECH_MODELS`, `OG_SPEECH_INPUT`, `OG_SPEECH_INPUT_DELAY` and `OG_SPEECH_DUMP` (`Platform/SpeechTestHooks.cs`) put the bench's models, a recorded answer in place of the microphone, and a copy of what Sam played, in place of what the VM can't do; `--tour` with `interview-voice-live:<id>` (not in `shared/tour.json`) runs the scripted interview in voice mode with the real speech stack. More checks of our own run the same way and say what happened in `tour.txt`: `windows/tools/walkthrough-pause-tour.json` presses Pause while a voice walkthrough's teacher speaks, then Go on; `windows/tools/add-voice-tour.json` records three seconds in Add a voice and then cancels it; `windows/tools/step-board-tour.json` holds a lesson step's sheet with a long title open for `win.sh screen` (`OG_HOLD_SECONDS`). The shared tour's own `interview-voice` stop is the typed interview drawn as a voice one (`InterviewModel.PreviewMode`, no microphone, no audio) on both apps. The speech models for a VM run are a folder of the bench's files in the new pack: the model files `pocket\` holds are the ones `ModelFiles` pins, with the voices under `pocket\voices\`; keep a copy on the Mac in `~/VMs/opengrind-win11/voice-models` for the tests. The tour (`local.sh windows`) hands the VM's folder of the current pack, `C:\vbmodels-2610`, to the app as `OG_SPEECH_MODELS` through `RUN_UI_ENV` (`win.sh run-ui`), so its pictures show voice as downloaded, as the Mac's do; a newer pack means a new folder name in `local.sh`. To prove the app's own download, `OG_SPEECH_MODELS` an empty folder with `OG_SPEECH_DOWNLOAD=1` and `windows/tools/voice-live-tour.json` fetch the voice's models first, from the files host, and Sam speaks in what was fetched. **Changing a speech model file** (a new revision, a new pack, a new voice): edit its upstream, size and SHA-256 in `formats/models.json`, run `jobs/publish/models.py build`, run `jobs/verify/formats.py`, then put the parts up with `jobs/local/local.sh publish --models` (the Publisher keeps them in every publish after that); a file whose licence forbids redistribution gets `hosted: false` and a `why`.
- **Where files live** (`OpenGrind.Runner/Platform/DataHome.cs`): one root for the data folder, the runtimes, the C++ cache and the speech models: `%LocalAppData%\OpenGrind`, or the package's real `LocalState` when installed from the MSIX, because Windows redirects a packaged program's new folders under `%LocalAppData%` where the code runner's sandboxed children can't see them. Never build one of these paths from `SpecialFolder.LocalApplicationData` yourself.
- **Google sign-in** (`GoogleWebSignIn`, `LoopbackRedirect`, `GoogleDesktopClient`): an installed package can't declare Google's long scheme, so with a Desktop-type client in `formats/server.json` the answer comes back to a loopback address this app listens on for the one sign-in; a build with no package identity keeps the scheme route. The Mac's sign-in is the reference for the request and its checks (`GoogleSignIn`); the loopback parts have no twin.
- **State**: `Observable` (a hand-written `INotifyPropertyChanged`, read by compiled `x:Bind`) and `LocalDefaults` (`AppModel.Defaults`, `defaults.json` in the data root) stand in for `@Observable` and UserDefaults. `AppModel.Settings` is the Mac's `settings`, the same `settings.json` on both.
- **Packages** (`OpenGrind.App.csproj`): the Windows App SDK and the Windows SDK build tools; and Markdig 0.41.3 for the question page's Markdown (CommonMark with tables, BSD-2, pure managed and AOT friendly), since the Mac parses with Foundation's cmark-gfm, which .NET lacks.

### Build, test and tour the Linux app

The Linux app (`linux/OpenGrind.App`, Avalonia 11 + Skia + Chromium CEF OSR) reuses the cross-platform `net10.0` libraries (`OpenGrind.Core`, `Data`, `Dossier`, `LLM`, `Runner`, `Session`, `Speech`) and links the strictly UI-free model files from `windows/OpenGrind.App`.

```bash
cd linux
dotnet test --solution OpenGrind.Linux.slnx
../linux/tools/tour.sh --shell          # headless xvfb-run ShellTour + NavigationCheck + caption overlap check
../linux/tools/tour.sh --shared         # headless xvfb-run SharedTour against shared/tour.json
jobs/local/local.sh linux               # runs tests, --shell, and --shared
jobs/local/local.sh linux-release       # builds AppImage, .deb, .tar.gz, install.sh and signed linux-update.json
```

`linux/tools/tour.sh` runs under `xvfb-run` and seeds an offline SQLite catalog from `formats/catalog.sql` when no bundled shards exist, then verifies `navigation-check.txt` (zero `FAIL` lines) and `caption-check.txt` (zero controls overlapping the custom CSD caption buttons; set `OPENGRIND_NO_CSD=1` or run under a tiling WM to hide CSD).

What makes it a Linux app lives in `linux/OpenGrind.App/Platform/` (and `Linux*` platform files in `windows/OpenGrind.Runner/Platform/` and `windows/OpenGrind.Speech/IO/`):

- **Windowing and title bar** (`MainWindow`, `WindowChrome`, `SingleWindow`): custom client-side decorations with top-row drag and caption-button avoidance (`CaptionArea.KeepClear`), automatically disabled on tiling WMs or with `OPENGRIND_NO_CSD=1`; single-instance activation over a Unix domain socket keyed by data root; XDG directories (`~/.local/share/opengrind`, `~/.config/opengrind`, `~/.cache/opengrind`).
- **Embedded web views** (`WebPage`): Chromium CEF off-screen rendering (`CefGlue.Next.Avalonia`) for the statement page, Monaco editor and Excalidraw board, sharing `shared/web/{editor,board}` and `StatementHTML`.
- **Sam's orb** (`SamOrbRenderer`): the Mac's Metal shader ported to Skia SkSL (`SKRuntimeEffect`) sharing `SamOrbMotion.cs` and falling back to vector Skia drawing when software-rendered.
- **Code runner** (`Sandbox.Linux.cs`, `Toolchain.cs`, `Runtimes.cs`): runs user code inside `bubblewrap` (`bwrap`) with unshared user/net/pid/ipc namespaces, read-only mounts and seccomp filtering, downloading pinned Linux x64/arm64 runtimes into the data root when missing.
- **Speech** (`PipeWirePulseBackend`, `WebRtcEchoCanceller`, `LinuxSystemVoiceEngine`): PipeWire/PulseAudio (`libpulse-simple`) duplex capture/playback, WebRTC acoustic echo cancellation, CPU ONNX Runtime (Silero, Smart Turn, Parakeet, Pocket TTS), and Speech Dispatcher / espeak-ng fallback voice.
- **Secrets and updates** (`CredentialStore.cs`, `PackageUpdates`): Freedesktop `libsecret` keyring (with memory fallback for headless tours/tests), loopback Google Desktop OAuth sign-in, and Ed25519-signed `linux-update.json` manifest verification with atomic SHA-256-verified AppImage self-replacement (or `xdg-open` fallback for `.deb`, read-only AppImage, and `.tar.gz` installs).

### Build a Windows release

The release is an MSIX package for x64 and Arm64. It is built on Windows, by `windows/tools/package.ps1`, and the Mac drives that on the build VM. Nothing here signs with a real certificate, uploads or submits: those are the maintainer's steps at release.

```bash
windows/tools/bundle-shards.sh                  # the live catalog, so a first launch needs no network
OG_LANE=<name> windows/tools/package.sh         # push, build x64 and Arm64, pull to ~/.cache/opengrind-package/<version>/
OG_LANE=<name> windows/tools/package.sh --arm64 --test    # also install the Arm64 package in the VM, start it, check it made its catalog, logged no error and draws the orb, remove it
OG_LANE=<name> windows/tools/package.sh --arm64 --tour    # the same, with shared/tour.json running from the installed app (the assessment stops read mac/build/catalog, as local.sh windows does)
OG_LANE=<name> windows/tools/package.sh --arm64 --runner  # the same with windows/tools/runner-tour.json: every language's runtime downloaded into the package's folder, and Two Sum run in the sandbox
OG_LANE=<name> windows/tools/package.sh --arm64 -ReadyToRun   # trimmed ReadyToRun in place of Native AOT, the default
windows/tools/winget.py <folder> <download url>           # fill the winget manifest from the packages (refuses a test build's identity)
```

Don't `win.sh push` between building and installing: a push mirrors the Mac's folders into the VM and deletes `windows\build` there.

- **The version** is `<Version>` in `OpenGrind.App.csproj`; the manifest's `Identity Version` is that with `.0` after it (a test fails if they differ). The Store keeps the fourth number.
- **The identity** (`Name`, `Publisher`, `PublisherDisplayName` in `Package.appxmanifest`) is the Store's for the reserved name. `package.ps1 -IdentityName -Publisher -PublisherDisplayName` puts the real ones in for one build and puts the file back.
- **Signing.** With no `-Pfx` the script makes a test certificate with the manifest's publisher as its subject, signs with it and writes its public half beside the packages (`OpenGrind-test.cer`); the private key stays in `windows\build\package\.test-cert\`, which git ignores. That build installs on a machine that trusts the `.cer`, nowhere else. A real build passes `-Pfx` and `-PfxPassword` for the certificate the signing service issued. The Store upload (`.msixupload`) needs no signature: the Store signs.
- **Logos** are made from the Mac's icon drawing by `windows/tools/make-logos.py` (needs Chrome) and committed; change the icon, run it, commit the PNGs.
- **A release's addresses** go in with `-BaseUrl` (the release's download folder) and `-FeedUrl` (where `OpenGrind.appinstaller` stays, the same address for every release: it is what `apps.windows.update` in `jobs/publish/apps.json` names).
- **What is in the package** is printed after each build: the size and the biggest files. A package that uses ONNX Runtime and has no `onnxruntime.dll` fails the build.
- **Start-up** is measured by `windows/tools/startup-bench.ps1` (`-Exe` for a published folder, `-Aumid` for an installed package), which reads the marks `Platform/StartupTimer.cs` writes; `measure-variants.ps1` sets published folders side by side (run both through `win.sh run-ui`: they need a window).
- **Native AOT** is how the package is built; `package.ps1 -ReadyToRun` builds the trimmed ReadyToRun one it replaced. Native code has no built-in COM interop and no JIT, so COM is source-generated (`[GeneratedComInterface]`, `StrategyBasedComWrappers`, as in `VoiceCaptureDsp`), never `[ComImport]` or `Marshal.GetObjectForIUnknown`, and an object whose handle native code holds must stay reachable for the whole call (ONNX runs go through `OnnxModel.Run` for that). `windows/tools/aot-probe` is the check. On the Mac it shows what the compiler thinks of the libraries: `dotnet publish windows/tools/aot-probe -c Release -r osx-arm64` (40 seconds), or `ilc` by hand on `windows/tools/aot-probe/obj/Release/net10.0/osx-arm64/native/AotProbe.ilc.rsp` with `--map` (11 seconds). It compiles every type in the libraries, so it finds what the app's AOT build would. A generic instance named `…JSONValue_String_String` means two instantiations whose arguments' names join to the same symbol (the nested `JSONValue.String` against `JSONValue` and `string`). In the VM, `AotProbe.exe speech` (published for win-arm64, run through `win.sh run-ui` with `OG_SPEECH_MODELS`) runs the speech glue compiled ahead of time: the echo canceller on a synthetic echo, the devices, the microphone through the canceller while a tone plays, every model loaded at once and a line spoken.

## 5. Screens: what a port meets most

| SwiftUI | WinUI 3 | Avalonia (`linux/`) |
|---|---|---|
| `VStack`, `HStack` | `StackPanel` with `Orientation`, or `Grid` | `StackPanel` with `Orientation`, or `Grid` |
| `LazyVGrid`, `Grid` | `Grid`, or `ItemsRepeater` for long lists | `Grid` or `WrapPanel` |
| `ZStack`, `.overlay` | `Grid` with children in the same cell | `Grid` with children in the same cell |
| `@Observable` class | a class on `Observable` (Platform), its properties raising `PropertyChanged` | the same `Observable` |
| `@State`, `@Binding` | an observable property and `{x:Bind ..., Mode=TwoWay}` | observable property and `WhileShown.Attach` |
| `.sheet` | `ContentDialog` | `SheetLayer` overlay (`AccountSheets`) |
| `.onHover`, a button's `isPressed` | `Hover.Track` (Platform) | `Hover.Track` (Platform) |
| `.buttonStyle(.plain)` | `PlainButton`: the system button with the app's face as its content | `PlainButton` |
| `.onKeyPress`, `.keyboardShortcut` | `KeyboardAccelerator` | `KeyDown` + `OpenGrindCommands` |
| springs (`.spring`) | Composition spring animations (`SpringVector3NaturalMotionAnimation`) | `Motion` transitions |
| `NSViewRepresentable`, `WKWebView` | `WebView2` | `WebPage` (CEF OSR) |
| SF Symbols | Segoe Fluent Icons, looked up by the same SF Symbol name (`Ui.Image`, `SystemImage`) | Fluent System Icons + `OpenGrindSymbols.ttf` (`Symbols`) |
| `.font(.ui(size, weight))` | `Font.Ui(text, size, weight)`, or `Ui.Text(...)`; `og:Font.Size` in XAML | `Font.Ui(text, size, weight)` or `Ui.Text(...)` |
| `Palette.label2` | `Palette.Label2`: one shared brush per token, recoloured in place on a theme or appearance change | the same shared mutable brushes (`Palette`) |
| SF Pro, SF Mono | Segoe UI Variable, Cascadia Mono | Inter, Cascadia Mono |
| `⌘`, `⌥` | `Ctrl`, `Alt` | `Ctrl`, `Alt` |

Colours come from `shared/look/themes.json`, never typed into a screen. A screen looks the same as the Mac's in layout, spacing and colour; only the controls' native feel differs.

## 6. Change what is shared

Edit the file in `shared/` or `formats/`. Don't edit an app's copy. Then run:

```bash
jobs/local/local.sh sync
```

It writes each copy listed under `copies` in `parity.json`. To share a new file, add its source and the app copy there. Recorded test cases are made by running the Swift code, never by hand.

A new screen for the tour is a stop in `shared/tour.json` with its own `open` form (`codebase:<question id>`), and a case for that form in each app's `SharedTour` (Swift and C#, same name). A room is opened there through the app's own calls, with the demo's scripted models in place of a key for that stop only. Take the Mac's pictures first (`docs/mac/testing.md`), then Windows (`OG_LANE=<name> jobs/local/local.sh windows all`) and Linux (`linux/tools/tour.sh --shared`), and put the sets side by side in light and dark.

## 7. Check and commit

```bash
jobs/local/local.sh check
```

It fails on a copy that differs from its source, and on a change in an enforced folder that reached one app only. The message names each file and its twins. A file added as the port of a twin that didn't change is a port, not a one-sided change, and passes; a changed file still needs its twins changed too. Pure C# files linked from `windows/OpenGrind.App` in `linux/OpenGrind.App/OpenGrind.App.csproj` satisfy Linux parity automatically when changed on Windows.

If a change really can't apply to the other apps, end that commit message with one line:

```
Parity: mac only, <why>
```

or `Parity: windows only, <why>` or `Parity: linux only, <why>`. The reason is required. It excuses the files that commit touched, and no others.

## When a folder becomes enforced

A Mac folder is listed under `twinned` in `parity.json` once its port is done. Add it in the change that finishes the port. Before that, changes to it are not checked. Files that have no twin by design go under `macOnly`, `windowsOnly` or `linuxOnly`.

A folder with a few files still to port (the voice and updater files of `App/`, `Support/` and `Shell/`) is listed file by file, leaving those out. The lane that ports one adds it to `twinned` in the same commit, and the last one replaces the list with the folder.
