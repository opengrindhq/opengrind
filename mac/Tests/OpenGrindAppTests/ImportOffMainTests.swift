import Foundation
import OpenGrindData
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The first launch after the update brings old progress in off the main thread: the launch stops before user.db, and the
/// import that follows on another thread gives the same file a launch in place would have made.
@MainActor
@Suite("Bringing in old progress")
struct ImportOffMainTests {
    static func oldProgress(in paths: OpenGrindPaths) throws {
        var progress = LocalProgress()
        progress.marks["two-sum"] = .init(status: .solved, at: Date(timeIntervalSince1970: 1_790_000_000))
        progress.pinnedCompanies = ["amazon"]
        try FileManager.default.createDirectory(at: paths.root, withIntermediateDirectories: true)
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        try encoder.encode(progress).write(to: paths.progressFile)
    }

    @Test func aDeferredLaunchStopsBeforeUserDBAndTheImportFinishesOnAnotherThread() async throws {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        try Self.oldProgress(in: paths)
        let launch = StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.0", deferImport: true)
        #expect(launch.importPending)
        #expect(launch.user == nil)
        #expect(!FileManager.default.fileExists(atPath: paths.userDatabase.path), "nothing is made on the main thread")
        let guardState = launch.launchGuard
        let (user, notes) = await Task.detached { StartUp.openUser(paths: paths, launchGuard: guardState, importing: true) }.value
        #expect(notes.isEmpty)
        let progress = UserProgressStore(user: user).load()
        #expect(progress.marks["two-sum"]?.status == .solved)
        #expect(progress.pinnedCompanies == ["amazon"])
        user.close()
    }

    @Test func withNothingToImportTheLaunchOpensUserDBInPlace() {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        let launch = StartUp.run(paths: paths, countsCrashes: false, updater: NoUpdater(), deferImport: true)
        #expect(!launch.importPending)
        #expect(launch.user?.mode == .readWrite)
        launch.user?.close()
    }
}
