import Foundation
import OpenGrindData
import OpenGrindSession

/// What starts an update. Sparkle takes this over at release (rule 8); until then nothing updates, and the
/// recovery screen says so.
@MainActor
protocol UpdaterHook {
    /// Called first at launch, before any database is opened, so a broken version can still receive its fix.
    func start()
    var canUpdate: Bool { get }
    func checkNow()
    /// A new pointer is on this Mac. `newer` is the version it says is out when that is ahead of this one.
    func pointerChanged(newer: String?)
}

@MainActor
struct NoUpdater: UpdaterHook {
    func start() {}
    var canUpdate: Bool { false }
    func checkNow() {}
    func pointerChanged(newer: String?) {}
}

/// The launch, in this order: count the launch, start the updater, open user.db, and only then let
/// anything else read. Each step is recorded, so a launch that dies leaves the name of the step it died in.
@MainActor
struct StartUp {
    enum Step {
        static let begin = "begin"
        static let updater = "updater"
        static let userDatabase = "user-db"
        static let screen = "first-screen"
    }

    var decision: LaunchGuard.Decision
    /// The step the launch before this one stopped at.
    var previousStep: String
    var launchGuard: LaunchGuard?
    var user: UserStore?
    var version: String
    /// Old files the import couldn't read or parts it couldn't bring in, in words for the person.
    var importNotes: [String] = []
    /// Old progress files wait to be brought into a new user.db: `openUser` does it, off the main thread.
    var importPending = false

    nonisolated static var appVersion: String {
        ClientVersion.current
    }

    static func hasLegacyFiles(_ paths: OpenGrindPaths) -> Bool {
        let files = FileManager.default
        return files.fileExists(atPath: paths.progressFile.path) || files.fileExists(atPath: paths.flagsFile.path)
            || ((try? files.contentsOfDirectory(atPath: paths.sessions.path))?.isEmpty == false)
    }

    /// Launches with a data root of their own (tests, tours, the demo) don't count crashes: none of them reaches a first screen.
    /// With `deferImport`, a launch that has old progress files to bring in stops before user.db: `importPending` is set, and the
    /// caller runs `openUser` off the main thread while the window says what is happening.
    static func run(paths: OpenGrindPaths, countsCrashes: Bool, updater: any UpdaterHook, version: String = appVersion, deferImport: Bool = false) -> StartUp {
        let state = countsCrashes ? LaunchGuard(file: paths.launchStateFile, version: version) : nil
        let (decision, previous) = state?.begin() ?? (.normal, "")
        var startUp = StartUp(decision: decision, previousStep: previous, launchGuard: state, user: nil, version: version)
        state?.step(Step.updater)
        updater.start()
        guard decision != .recovery else { return startUp }
        state?.step(Step.userDatabase)
        let importing = !FileManager.default.fileExists(atPath: paths.userDatabase.path) && Self.hasLegacyFiles(paths)
        if importing, deferImport {
            startUp.importPending = true
            return startUp
        }
        (startUp.user, startUp.importNotes) = openUser(paths: paths, launchGuard: state, importing: importing)
        return startUp
    }

    /// Opens user.db, bringing the old progress files in first when it is new. Slow only on that first launch, so it may run on
    /// any thread.
    nonisolated static func openUser(paths: OpenGrindPaths, launchGuard state: LaunchGuard?, importing: Bool) -> (UserStore, [String]) {
        let config = UserStoreConfig(directory: paths.root, schema: (try? UserSchema.bundled()) ?? UserSchema(version: 0, createSQL: ""))
        final class Notes: @unchecked Sendable { var lines: [String] = [] }
        let notes = Notes()
        // Bringing the old files in is slow by nature: that launch is not a crash, and it has tries of its own.
        var skipImport = false
        if importing, let state {
            skipImport = state.beginImport() > LaunchGuard.importTries
            if skipImport { notes.lines.append("Bringing in your old progress didn't finish after \(LaunchGuard.importTries) tries, so OpenGrind started with nothing. The old files are still there.") }
        }
        let user = UserStore.open(config, seed: skipImport ? nil : { db in
            // A new file takes in the old progress files, once; they stay where they are.
            let source = LegacyImport.Source.read(paths: paths)
            let report = try LegacyImport.write(source, into: db)
            notes.lines += source.unreadable.map { "Your old progress file couldn't be read. It was kept as \($0)." }
            notes.lines += report.skipped.map { "Part of your old progress couldn't be brought in (\($0)). The old files are still there." }
        })
        if importing, user.isNew { state?.importFinished() }
        state?.step("catalog")
        return (user, notes.lines)
    }
}

/// What the person is told about user.db, in the words the banner shows.
enum UserNoticeText {
    static func text(_ notice: UserNotice) -> String {
        switch notice {
        case .newerThanApp:
            "Your progress was saved by a newer OpenGrind than this one. It shows, but nothing you do will be saved until you update OpenGrind."
        case .restoredFromSnapshot(let date, _):
            "Your progress file was damaged and has been put back as it was on \(date.formatted(date: .abbreviated, time: .shortened)). The damaged file was kept."
        case .restoredAfterLoss(let date):
            "Your progress file was missing and has been put back as it was on \(date.formatted(date: .abbreviated, time: .shortened))."
        case .damagedNoSnapshot(let file):
            "Your progress file was damaged and no earlier copy could be used, so OpenGrind started a new one from your older progress files and saved sessions. The damaged file was kept as \(file)."
        case .migrationFailed:
            "OpenGrind couldn't update your progress file, so it left it exactly as it was. Progress is set aside and nothing is saved until the next launch, when it will try again."
        case .notEnoughSpace:
            "There isn't enough free space to update your progress safely. It shows, but changes aren't saved until you free some space and open OpenGrind again."
        case .cannotOpen(let why):
            "Your progress file couldn't be opened (\(why)). Nothing is saved until the next launch."
        }
    }
}

extension UserStore {
    /// Everything the person should read about user.db at launch, in order, as one message.
    func noticeText(extra: [String] = []) -> String? {
        let lines = notices.map(UserNoticeText.text) + extra
        return lines.isEmpty ? nil : lines.joined(separator: "\n")
    }
}
