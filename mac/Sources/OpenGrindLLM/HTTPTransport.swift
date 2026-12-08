import Foundation
import Synchronization

/// The HTTP layer shared by the model clients: one `URLSession`, so every request to the
/// same host rides the same HTTP/2 connection once it is open (see `AnthropicClient.warmUp()`).
///
/// Responses are delivered as a stream of chunks exactly as the network hands them over,
/// which is what the SSE parsers need. Cancelling the consumer cancels the
/// `URLSessionDataTask` immediately (the stream's termination handler calls `cancel()`),
/// so a barge-in stops the download and frees the connection's stream right away.
public final class HTTPTransport: Sendable {
    /// The process-wide transport. Talker, thinker and report clients built with the
    /// default share it, and with it the warm connection.
    public static let shared = HTTPTransport()

    let session: URLSession
    private let router: Router

    /// - Parameter configuration: Tests pass a configuration whose `protocolClasses`
    ///   contain a mock `URLProtocol`.
    public init(configuration: URLSessionConfiguration = HTTPTransport.defaultConfiguration()) {
        let router = Router()
        self.router = router
        // The session retains its delegate until invalidated. Transports live as long as
        // the clients that use them, which is normally the whole process.
        self.session = URLSession(configuration: configuration, delegate: router, delegateQueue: nil)
    }

    deinit { session.finishTasksAndInvalidate() }

    /// The configuration `shared` uses: no URL cache, no cookies, fail fast when offline
    /// (an interview can't wait for connectivity), and a generous resource timeout because
    /// a report on Opus can legitimately stream for minutes. The per-request
    /// idle timeout is set on each `URLRequest` by the client.
    public static func defaultConfiguration() -> URLSessionConfiguration {
        let config = URLSessionConfiguration.ephemeral
        config.urlCache = nil
        config.requestCachePolicy = .reloadIgnoringLocalCacheData
        config.httpCookieStorage = nil
        config.httpShouldSetCookies = false
        config.waitsForConnectivity = false
        config.timeoutIntervalForResource = 900
        return config
    }

    enum Chunk: Sendable {
        case response(HTTPURLResponse)
        case data(Data)
    }

    /// Starts `request` and streams the response head followed by body chunks.
    func stream(_ request: URLRequest) -> AsyncThrowingStream<Chunk, Error> {
        AsyncThrowingStream { continuation in
            let task = session.dataTask(with: request)
            router.register(task.taskIdentifier, continuation)
            continuation.onTermination = { _ in task.cancel() }
            task.resume()
        }
    }

    /// Runs `request` to completion and returns the whole body. Used for the non-streaming
    /// calls (cache priming, warm-up) so that they share the session and its connection.
    func send(_ request: URLRequest) async throws -> (HTTPURLResponse, Data) {
        var response: HTTPURLResponse?
        var body = Data()
        for try await chunk in stream(request) {
            switch chunk {
            case .response(let r): response = r
            case .data(let d): body.append(d)
            }
        }
        // A cancelled caller ends the stream early without an error; don't hand back a
        // truncated body as if it were complete.
        try Task.checkCancellation()
        guard let response else { throw URLError(.badServerResponse) }
        return (response, body)
    }

    /// Routes session delegate callbacks to the continuation of the task they belong to.
    private final class Router: NSObject, URLSessionDataDelegate, Sendable {
        private let continuations = Mutex<[Int: AsyncThrowingStream<Chunk, Error>.Continuation]>([:])

        func register(_ id: Int, _ continuation: AsyncThrowingStream<Chunk, Error>.Continuation) {
            continuations.withLock { $0[id] = continuation }
        }

        private func continuation(for task: URLSessionTask) -> AsyncThrowingStream<Chunk, Error>.Continuation? {
            continuations.withLock { $0[task.taskIdentifier] }
        }

        func urlSession(
            _ session: URLSession, dataTask: URLSessionDataTask, didReceive response: URLResponse,
            completionHandler: @escaping @Sendable (URLSession.ResponseDisposition) -> Void
        ) {
            if let http = response as? HTTPURLResponse {
                continuation(for: dataTask)?.yield(.response(http))
                completionHandler(.allow)
            } else {
                continuation(for: dataTask)?.finish(throwing: URLError(.badServerResponse))
                completionHandler(.cancel)
            }
        }

        func urlSession(_ session: URLSession, dataTask: URLSessionDataTask, didReceive data: Data) {
            continuation(for: dataTask)?.yield(.data(data))
        }

        func urlSession(_ session: URLSession, task: URLSessionTask, didCompleteWithError error: Error?) {
            let continuation = continuations.withLock { $0.removeValue(forKey: task.taskIdentifier) }
            if let error { continuation?.finish(throwing: error) } else { continuation?.finish() }
        }
    }
}
