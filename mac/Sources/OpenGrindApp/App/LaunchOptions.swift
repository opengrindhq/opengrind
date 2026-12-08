import Foundation
import OpenGrindSession

/// Hidden launch arguments, for development and automated checks. None of them appears in the UI.
///
/// ```
/// open build/OpenGrind.app --args --demo
/// open build/OpenGrind.app --args --demo --data-root=/tmp/opengrind-demo --demo-problem=coin-change
/// ```
///
/// A tour (`--autoplay`, `--screens-tour` and the others) must run from a copy of the app under
/// its own bundle id, on a data root of its own: `tourRefusal` stops it otherwise.
///
/// Values must be attached with `=`. AppKit treats any launch argument that doesn't start with
/// "-" as a file to open, and when a launch opens files SwiftUI doesn't open the main window:
/// `--data-root /tmp/x` would start the app with no window at all. A value given the other way
/// is ignored and reported in `problems`.
struct LaunchOptions: Equatable {
    /// Start a text-mode interview at once with scripted models: no key, no microphone, no
    /// audio, no Keychain. Sessions go under a separate data root (see `dataRoot`) so they never
    /// mix with real History. The catalog isn't synced, but a question is downloaded when it is
    /// opened, as in the app: none ships with it.
    var demo = false
    /// Use this directory instead of `~/Library/Application Support/OpenGrind` for settings,
    /// sessions and user problems. Demo mode defaults to `$TMPDIR/OpenGrindDemo`.
    var dataRoot: URL?
    /// `--data-root` was given with no folder attached by '=' (`--data-root /x` gives AppKit `/x` as a file to open). The
    /// launch stops (`tourRefusal`): it would otherwise open the standard data root, which holds the person's own progress.
    var dataRootUnread = false
    /// The problem the demo interview uses (a catalog id); the first one otherwise.
    var demoProblemID: String?
    /// With `demo`: play the candidate's side too (`DemoAutoplay`), for unattended checks.
    var autoplay = false
    /// Show the first-run sheet even if it was completed before.
    var forceOnboarding = false
    /// With `autoplay`: the app saves PNGs of its own windows at each step here
    /// (`WindowSnapshot`), and skips the shortcut check, which activates the app and posts key
    /// events: a snapshot run can go on in the background while someone uses the Mac.
    var snapshotDirectory: URL?
    /// `light` or `dark`: the app's appearance for this launch, whatever the Appearance setting
    /// says, until the setting is changed (the snapshot tour flips it). Never saved.
    var appearance: AppAppearance?
    /// A colour theme's id (`ColorTheme`): the colour for this launch, whatever the setting says,
    /// until the setting is changed. Never saved, and the Dock plug-in isn't told.
    var accent: String?
    /// With `autoplay`: skip the main tour and play only the failure screens (`DemoFailureTour`),
    /// for a quick look at them (`--failure-tour`).
    var failureTourOnly = false
    /// With `autoplay`: only the whiteboard's pictures, in the room (`--board-tour`), about a minute.
    var boardTourOnly = false
    /// With `autoplay`: skip the main tour and play only the report's choice screens
    /// (`DemoReportTour`: the end screen's question, a skipped report, History's Write report,
    /// the setting), for a quick look at them (`--report-tour`).
    var reportTourOnly = false
    /// With `autoplay`: skip the main tour and play only Learn (`DemoLearnTour`: the setup, the
    /// room, the summary, History and the library), for a quick look (`--learn-tour`).
    var learnTourOnly = false
    /// With `autoplay`: skip the main tour and play only help when stuck (`DemoHelpTour`: practice, Ask Sam's sheet, the room
    /// with help on, help turned off, the attempt in History), for a quick look (`--help-tour`).
    var helpTourOnly = false
    /// With `autoplay`: skip the main tour and play only the Settings panes, with the Models lists, the Voice engine and cloned
    /// voices open (`--settings-tour`): the full tour reaches them last, after about 25 minutes.
    var settingsTourOnly = false
    /// Arguments that looked like ours but couldn't be used, for the log.
    var problems: [String] = []
    /// `--screens-tour`: open every catalog screen in turn, save each with `--snapshots=`, then
    /// quit (`ScreensTour`). Works without `--demo`; pair it with `--data-root=`.
    var screensTour = false
    /// `--themes-tour`: every colour theme in light and dark, switched live, with Home, Explore, a
    /// question and Settings → Appearance saved with `--snapshots=`, then quit (`ThemesTour`).
    /// The same arguments as `--screens-tour`.
    var themesTour = false
    /// `--tour=<tour.json>` with `--snapshots=` and `--data-root=`: the stops of the shared tour file, one picture each (`SharedTour`).
    var sharedTour: URL?
    /// `--start-sheet-tour`: the start sheet for a coding, SQL, Build and system design question in each session it
    /// has, and for a random interview, saved with `--snapshots=`, then quit (`StartSheetTour`). The same arguments as `--screens-tour`.
    var startSheetTour = false
    /// `--shell-tour`: the library's shell, Home and Explore in light and dark at a small and a
    /// large window, the update screens included, saved with `--snapshots=`, then quit (`ShellTour`).
    var shellTour = false
    /// With `--shell-tour`: the screens not yet rebuilt, as they look in the new shell (`--tour-others`).
    var tourOthers = false
    /// `--click-tour`: clicks every control on every kind of library page the way a person
    /// would and writes what each click did to `click-report.json` in `--snapshots=`, then quits
    /// (`ClickTour`). Pair it with `--data-root=`. `--click-tour=large` or `=small` tries one
    /// window size (`clickTourSize`).
    var clickTour = false
    var clickTourSize: String?
    /// `--title-bar-check`: double-clicks along the window's top row on each kind of screen and writes what acted as a title
    /// bar to `title-bar-check.txt` in `--snapshots=` (`TitleBarCheck`), then quits.
    var titleBarCheck = false
    /// `--click-pages=question,company`: the click tour, and the title bar check, try only the pages whose names start so.
    var clickPages: [String] = []
    /// `--system-design-tour`: System Design's Explore and Practice, then the DSA screens they sit
    /// beside (`SystemDesignTour`). The same arguments as `--screens-tour`.
    var systemDesignTour = false
    /// `--system-design-open`: start in System Design on the first question that has a solution,
    /// the solution open (`SystemDesignTour.openFirstSolution`). For showing the screens by hand.
    var systemDesignOpen = false
    /// `--report-look --demo --snapshots=<dir>`: saves sample reports under the demo's data root
    /// and photographs the report screen (`ReportLookTour`). The numbers are invented for the
    /// picture and never leave the demo's folder.
    var reportLook = false
    /// `--design-tour --demo --snapshots=<dir>`: System Design's Interview and Learn with the
    /// scripted models, from the question to the report (`DesignRoomTour`), then the app quits.
    var designTour = false
    /// `--build-tour --demo --snapshots=<dir> --catalog-dir=<dir>`: the Build room in its three formats, on real
    /// toolchains (`BuildRoomTour`), then the app quits.
    var buildTour = false
    /// `--codebase-tour --snapshots=<dir> --catalog-dir=<dir>`: a Codebase question's page, its On your own room after a Run, and a
    /// With AI start sheet and room (`CodebaseRoomTour`), then the app quits. With `--demo` the assistant is a scripted stand-in.
    var codebaseTour = false
    /// `--solution-tour`: a DSA and a SQL solution on their pages and in practice (`SolutionTour`), then the app quits.
    var solutionTour = false
    /// With `buildTour`: the question to tour (default the Parking Lot): `--build-tour-question=<id>`.
    var buildTourQuestion: String?
    /// `--catalog-dir=<dir>`: read this built catalog (`mac/build/catalog`) before the downloaded
    /// one, to try a change to the catalog before it is published.
    var catalogDirectory: URL?
    /// With `demo`: start the scripted interview as soon as the catalog loads. Not a launch
    /// argument; tests turn it off to drive the library themselves.
    var demoStartsInterview = true

    /// `OPENGRIND_NO_KEYCHAIN=1` in the environment.
    var noKeychain = false

    /// The plan's server before the signed pointer names one: `OPENGRIND_PLAN_BASE`, an https address. Read only in a debug build,
    /// so a release can never be pointed at another server by its environment.
    var debugPlanBase: URL?

    /// Whether this launch may read or write the Keychain: only a person's own launch. Every test, tour, demo and snapshot run,
    /// and any launch with a data root of its own, keeps secrets in memory, so a rebuilt app never stops on a Keychain prompt.
    /// `Secrets` is the only reader of this.
    var usesKeychain: Bool {
        !(noKeychain || demo || dataRoot != nil || snapshotDirectory != nil || autoplay || screensTour || themesTour || sharedTour != nil || startSheetTour || shellTour
          || systemDesignTour || systemDesignOpen || reportLook || designTour || buildTour || codebaseTour || failureTourOnly || boardTourOnly
          || reportTourOnly || learnTourOnly || helpTourOnly || settingsTourOnly || clickTour || titleBarCheck)
    }

    /// Whether this launch may carry on with a download a person asked for at an earlier launch (the voice download): only a
    /// person's own launch, as for the Keychain, and never inside a test run, whatever its options.
    var resumesDownloads: Bool {
        usesKeychain && !solutionTour && !Self.isTestProcess
    }

    /// The process is a test runner (`swift test`, Xcode's).
    static var isTestProcess: Bool {
        let environment = ProcessInfo.processInfo.environment
        return environment["XCTestConfigurationFilePath"] != nil || environment["XCTestBundlePath"] != nil
            || ["xctest", "swiftpm-testing-helper"].contains(ProcessInfo.processInfo.processName)
            || NSClassFromString("XCTestCase") != nil
    }

    /// The release app's bundle id, whose defaults domain holds a real user's settings.
    static let releaseBundleIdentifier = "com.dev.opengrind"

    /// Whether this launch plays a script that clicks, saves or changes a setting: every tour and the autoplayed demo.
    var isTour: Bool {
        autoplay || screensTour || themesTour || sharedTour != nil || startSheetTour || shellTour || clickTour || titleBarCheck || systemDesignTour || reportLook || designTour || buildTour || codebaseTour
    }

    /// Why this launch may not run, or nil. A `--data-root` the parse couldn't read stops any launch, tour or not. A tour saves lists, marks and settings and rewrites stored choices, so it
    /// may only run where none of that belongs to a person: on a data root of its own that is not the app's standard
    /// one, under a bundle id that is not the release app's (the defaults domain is the bundle id's, and a running
    /// OpenGrind picks its changes up). The demo's own temporary folder counts as a data root of its own.
    func tourRefusal(bundleIdentifier: String? = Bundle.main.bundleIdentifier,
                     standardRoot: URL = OpenGrindPaths.standard.root) -> String? {
        if dataRootUnread {
            return "--data-root needs its folder attached with '=' (--data-root=<folder>). Without it OpenGrind would open your own data."
        }
        guard isTour else { return nil }
        guard let root = resolvedDataRoot else {
            return "A tour saves lists and marks and changes settings, so it needs a data root of its own: add --data-root=<a new folder>."
        }
        func canonical(_ url: URL) -> String { url.resolvingSymlinksInPath().standardizedFileURL.path.lowercased() }
        if canonical(root) == canonical(standardRoot) {
            return "This data root is the app's own, where your progress and lists are. A tour would change them. Use --data-root=<a new folder>."
        }
        if bundleIdentifier == Self.releaseBundleIdentifier {
            return "This is the release app, whose stored choices (sidebar, appearance, panel widths) are yours and shared with an open OpenGrind. "
                + "Run a copy under a bundle id of its own: copy the app and change CFBundleIdentifier in its Info.plist."
        }
        return nil
    }

    /// Says why on standard error and quits, before anything is opened, when `tourRefusal` has an answer: every launch asks it.
    func refuseUnsafeTour() {
        guard let reason = tourRefusal() else { return }
        FileHandle.standardError.write(Data("OpenGrind did not start: \(reason)\n".utf8))
        exit(2)
    }

    static func parse(_ arguments: [String], environment: [String: String] = ProcessInfo.processInfo.environment) -> LaunchOptions {
        var options = LaunchOptions()
        options.noKeychain = environment["OPENGRIND_NO_KEYCHAIN"] == "1"
        options.debugPlanBase = Self.debugPlanBase(environment)
        // Skip the executable path.
        for argument in arguments.dropFirst() {
            guard argument.hasPrefix("--") else { continue }  // AppKit's own (-NSDocumentRevisionsDebugMode YES, …)
            let parts = argument.split(separator: "=", maxSplits: 1).map(String.init)
            let name = parts[0]
            let value = parts.count == 2 && !parts[1].isEmpty ? parts[1] : nil
            switch name {
            case "--demo":
                options.demo = true
            case "--autoplay":
                options.autoplay = true
            case "--failure-tour":
                options.failureTourOnly = true
            case "--board-tour":
                options.boardTourOnly = true
            case "--report-tour":
                options.reportTourOnly = true
            case "--learn-tour":
                options.learnTourOnly = true
            case "--help-tour":
                options.helpTourOnly = true
            case "--settings-tour":
                options.settingsTourOnly = true
            case "--screens-tour":
                options.screensTour = true
            case "--start-sheet-tour":
                options.startSheetTour = true
            case "--tour":
                if let value { options.sharedTour = URL(fileURLWithPath: (value as NSString).expandingTildeInPath) } else {
                    options.problems.append("--tour needs the tour file attached with '=' (--tour=<path to tour.json>)")
                }
            case "--themes-tour":
                options.themesTour = true
            case "--shell-tour":
                options.shellTour = true
            case "--tour-others":
                options.tourOthers = true
            case "--click-tour":
                options.clickTour = true
                if let value {
                    if ["large", "small"].contains(value) { options.clickTourSize = value } else {
                        options.problems.append("--click-tour takes large or small (--click-tour=small), or nothing for both")
                    }
                }
            case "--title-bar-check":
                options.titleBarCheck = true
            case "--click-pages":
                options.clickPages = value?.split(separator: ",").map(String.init) ?? []
            case "--system-design-tour":
                options.systemDesignTour = true
            case "--system-design-open":
                options.systemDesignOpen = true
            case "--report-look":
                options.reportLook = true
            case "--build-tour":
                options.buildTour = true
            case "--codebase-tour":
                options.codebaseTour = true
            case "--solution-tour":
                options.solutionTour = true
            case "--build-tour-question":
                options.buildTourQuestion = value
            case "--design-tour":
                options.designTour = true
            case "--catalog-dir":
                guard let value else {
                    options.problems.append("--catalog-dir needs a directory attached with '=' (--catalog-dir=…)")
                    continue
                }
                options.catalogDirectory = URL(fileURLWithPath: (value as NSString).expandingTildeInPath, isDirectory: true)
            case "--onboarding":
                options.forceOnboarding = true
            case "--appearance":
                if let value, let choice = AppAppearance(rawValue: value), choice != .system {
                    options.appearance = choice
                } else {
                    options.problems.append("--appearance takes light or dark (--appearance=light)")
                }
            case "--accent":
                if let value, ColorTheme.all.contains(where: { $0.id == value }) {
                    options.accent = value
                } else {
                    options.problems.append("--accent takes a colour theme's id (\(ColorTheme.all.map(\.id).joined(separator: ", ")))")
                }
            case "--snapshots":
                guard let value else {
                    options.problems.append("--snapshots needs a directory attached with '=' (--snapshots=…)")
                    continue
                }
                options.snapshotDirectory = URL(fileURLWithPath: (value as NSString).expandingTildeInPath, isDirectory: true)
            case "--data-root", "--demo-problem":
                guard let value else {
                    options.problems.append("\(name) needs a value attached with '=' (\(name)=…)")
                    if name == "--data-root" { options.dataRootUnread = true }
                    continue
                }
                if name == "--data-root" {
                    options.dataRoot = URL(fileURLWithPath: (value as NSString).expandingTildeInPath, isDirectory: true)
                } else {
                    options.demoProblemID = value
                }
            default:
                break
            }
        }
        return options
    }

    /// `OPENGRIND_PLAN_BASE` in a debug build, if it is an https address with a host; nil otherwise, and always in a release.
    static func debugPlanBase(_ environment: [String: String], debugBuild: Bool = isDebugBuild) -> URL? {
        guard debugBuild, let text = environment["OPENGRIND_PLAN_BASE"], text.hasPrefix("https://"),
              let url = URL(string: text), url.host() != nil else { return nil }
        return url
    }

    static var isDebugBuild: Bool {
        #if DEBUG
        true
        #else
        false
        #endif
    }

    /// Where the app keeps its files for these options.
    var resolvedDataRoot: URL? {
        if let dataRoot { return dataRoot }
        if demo { return FileManager.default.temporaryDirectory.appending(path: "OpenGrindDemo", directoryHint: .isDirectory) }
        return nil
    }
}
