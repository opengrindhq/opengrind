import Darwin
import Dispatch
import Synchronization

/// Ctrl-C (or SIGTERM) during a long run: the first one asks the run to stop at the next safe
/// point and still write what it has; the second exits at once.
final class StopSignal: Sendable {
    static let shared = StopSignal()

    private let requested = Atomic<Bool>(false)
    private let sources = Mutex<[DispatchSourceSignal]>([])

    var isRequested: Bool { requested.load(ordering: .relaxed) }

    /// Starts listening for SIGINT and SIGTERM. `message` is printed on the first one.
    func install(message: String) {
        for signalNumber in [SIGINT, SIGTERM] {
            signal(signalNumber, SIG_IGN)
            let source = DispatchSource.makeSignalSource(signal: signalNumber, queue: .global())
            source.setEventHandler { [self] in
                if requested.exchange(true, ordering: .relaxed) {
                    exit(130)
                }
                Terminal.warn(message)
            }
            source.resume()
            sources.withLock { $0.append(source) }
        }
    }
}
