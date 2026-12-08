import Foundation
import Network

/// Tells the app when this Mac gains or loses a network path, as the system sees it. A path
/// isn't proof the catalog server answers; `AppModel.catalogUnreachable` covers that.
@MainActor
final class NetworkWatch {
    private let monitor = NWPathMonitor()

    /// `changed` gets true or false on the main actor whenever the path's status changes.
    init(changed: @escaping @MainActor (Bool) -> Void) {
        monitor.pathUpdateHandler = { path in
            let available = path.status == .satisfied
            Task { @MainActor in changed(available) }
        }
        monitor.start(queue: DispatchQueue(label: "OpenGrind.NetworkWatch"))
    }

    deinit { monitor.cancel() }
}
