import Foundation
import OpenGrindData
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The launch order: the updater first, the crash guard deciding what opens, and a recovery screen that
/// opens no database.
@MainActor
@Suite("Starting up")
struct StartUpTests {
    @MainActor
    final class RecordingUpdater: UpdaterHook {
        var events: [String] = []
        var userDBExistedWhenStarted: Bool?
        let file: URL
        init(watching file: URL) { self.file = file }
        func start() {
            events.append("start")
            userDBExistedWhenStarted = FileManager.default.fileExists(atPath: file.path)
        }
        var canUpdate: Bool { true }
        func checkNow() { events.append("check") }
        func pointerChanged(newer: String?) {}
    }

    @Test func theUpdaterStartsBeforeAnyDatabaseIsOpened() {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        let updater = RecordingUpdater(watching: paths.userDatabase)
        let launch = StartUp.run(paths: paths, countsCrashes: true, updater: updater, version: "1.0.0")
        #expect(updater.events == ["start"])
        #expect(updater.userDBExistedWhenStarted == false, "user.db is opened after the updater")
        #expect(launch.user?.mode == .readWrite)
    }

    @Test func aCrashLoopReachesTheBundledCatalogAtTwoAndRecoveryAtThreeAndTheUpdaterStillRuns() {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        var decisions: [LaunchGuard.Decision] = []
        var updaterRuns = 0
        var databases: [Bool] = []
        for _ in 0..<4 {  // none of them reaches the first screen
            let updater = RecordingUpdater(watching: paths.userDatabase)
            let launch = StartUp.run(paths: paths, countsCrashes: true, updater: updater, version: "1.0.0")
            decisions.append(launch.decision)
            updaterRuns += updater.events.filter { $0 == "start" }.count
            databases.append(launch.user != nil)
            launch.user?.close()
        }
        #expect(decisions == [.normal, .normal, .bundledCatalog, .recovery])
        #expect(updaterRuns == 4, "the updater starts first, recovery included")
        #expect(databases == [true, true, true, false], "the recovery screen opens no database")
    }

    @Test func theRecoveryScreenLeavesUserDBAloneEvenWhenItIsDamaged() throws {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        for _ in 0..<3 { StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.0").user?.close() }
        let broken = Data("not a database, and it stays exactly like this".utf8)
        try broken.write(to: paths.userDatabase)
        let launch = StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.0")
        #expect(launch.decision == .recovery)
        #expect(launch.user == nil)
        #expect(try Data(contentsOf: paths.userDatabase) == broken)
        #expect(launch.previousStep == "catalog", "the recovery screen reports the step the failing launches stopped at")
        // Opening the recovery screen again and again keeps that step.
        for _ in 0..<3 { #expect(StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.0").previousStep == "catalog") }
    }

    @Test func aNewVersionGetsAnotherTry() {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        for _ in 0..<4 { StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.0").user?.close() }
        #expect(StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.1").decision == .normal)
    }

    @Test func reachingTheFirstScreenForgetsTheCrashes() {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        for _ in 0..<2 { StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.0").user?.close() }
        let third = StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.0")
        #expect(third.decision == .bundledCatalog)
        third.launchGuard?.reachedFirstScreen()
        third.user?.close()
        #expect(StartUp.run(paths: paths, countsCrashes: true, updater: NoUpdater(), version: "1.0.0").decision == .normal)
    }

    @Test func aLaunchWithItsOwnDataRootCountsNoCrashes() {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        for _ in 0..<5 { #expect(StartUp.run(paths: paths, countsCrashes: false, updater: NoUpdater()).decision == .normal) }
        #expect(!FileManager.default.fileExists(atPath: paths.launchStateFile.path))
    }

    @Test func everyNoticeHasWordsForThePerson() {
        let notices: [UserNotice] = [
            .newerThanApp(fileVersion: 3, appVersion: 1), .restoredFromSnapshot(date: Date(), damagedFile: "user.db.damaged-x"),
            .damagedNoSnapshot(damagedFile: "user.db.damaged-x"), .migrationFailed("why"), .notEnoughSpace(needed: 1), .cannotOpen("why"),
        ]
        for notice in notices { #expect(UserNoticeText.text(notice).count > 40, "\(notice)") }
        #expect(UserNoticeText.text(.newerThanApp(fileVersion: 3, appVersion: 1)).contains("update"))
    }

    // MARK: - Send report

    @Test func sendReportCarriesTheStepAndTheVersionAndNothingElse() async throws {
        RecoveryStub.reset()
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [RecoveryStub.self]
        let report = RecoveryReport(apiBase: URL(string: "https://api.example.invalid")!, version: "1.2.3", session: URLSession(configuration: configuration))
        try await report.send(step: "opening catalog.db / Step 2")
        let request = try #require(RecoveryStub.seen)
        #expect(request.url?.absoluteString == "https://api.example.invalid/v1/recovery-reports")
        #expect(request.value(forHTTPHeaderField: "OpenGrind-Client") == "mac/1.2.3")
        #expect(request.value(forHTTPHeaderField: "Authorization") == nil, "no sign-in")
        #expect(RecoveryStub.body == #"{"step":"opening-catalog-db-step-2"}"#)
    }
}

final class RecoveryStub: URLProtocol, @unchecked Sendable {
    nonisolated(unsafe) static var seen: URLRequest?
    nonisolated(unsafe) static var body: String?
    static func reset() { seen = nil; body = nil }

    override class func canInit(with request: URLRequest) -> Bool { true }
    override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }
    override func stopLoading() {}
    override func startLoading() {
        Self.seen = request
        var data = request.httpBody
        if data == nil, let stream = request.httpBodyStream {
            stream.open()
            var buffer = [UInt8](repeating: 0, count: 4096)
            var collected = Data()
            while stream.hasBytesAvailable {
                let count = stream.read(&buffer, maxLength: buffer.count)
                if count <= 0 { break }
                collected.append(buffer, count: count)
            }
            data = collected
        }
        Self.body = data.map { String(decoding: $0, as: UTF8.self) }
        let response = HTTPURLResponse(url: request.url!, statusCode: 200, httpVersion: nil, headerFields: nil)!
        client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
        client?.urlProtocol(self, didLoad: Data(#"{"ok":true}"#.utf8))
        client?.urlProtocolDidFinishLoading(self)
    }
}
