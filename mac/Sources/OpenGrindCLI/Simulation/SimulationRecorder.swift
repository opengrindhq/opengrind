import Foundation
import OpenGrindCore
import Synchronization

/// The run recorder a simulated lesson hands its engine: the app's own `TraceRecorder` on the simulator's own code
/// runner, with a count of the records in flight. Virtual time stands still while one runs (`SimulationTime.boardBehind`), as it
/// does for the board page, so a record that takes real milliseconds is in before the engine's hold of a code run's news (1.5 s
/// of interview time) is over, as it is in the app.
final class SimulationRecorder: RunRecorder, @unchecked Sendable {
    private let base: any RunRecorder
    private let running = Mutex(0)

    init(_ base: any RunRecorder) { self.base = base }

    /// True while a record or a comparison is under way.
    var busy: Bool { running.withLock { $0 > 0 } }

    func canRecord() async -> Bool { await base.canRecord() }
    func canRecord(_ language: CodeLanguage) async -> Bool { await base.canRecord(language) }

    func record(_ requests: [RunRecordRequest], dossier: ProblemDossier) async -> [RunRecordOutcome] {
        running.withLock { $0 += 1 }
        defer { running.withLock { $0 -= 1 } }
        return await base.record(requests, dossier: dossier)
    }

    func accepts(_ actual: JSONValue, expected: JSONValue, args: [JSONValue], dossier: ProblemDossier) async -> Bool {
        running.withLock { $0 += 1 }
        defer { running.withLock { $0 -= 1 } }
        return await base.accepts(actual, expected: expected, args: args, dossier: dossier)
    }
}
