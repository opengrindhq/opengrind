import AppKit
import AuthenticationServices
import OpenGrindSession

/// Runs Google's sign-in page in macOS's own sign-in sheet (`ASWebAuthenticationSession`) and hands back the URL Google sends the
/// answer to. The session catches that address itself, from the callback scheme it is given, so nothing is registered in Info.plist
/// and no other app can be handed the code. The page can use the person's existing Google session in Safari.
@MainActor
final class GoogleWebSignIn: NSObject, ASWebAuthenticationPresentationContextProviding {
    private var session: ASWebAuthenticationSession?

    /// Opens `url`; returns the callback URL, or throws `GoogleSignIn.SignInError.denied` when the sheet is closed.
    static func run(url: URL, callbackScheme: String) async throws -> URL {
        let runner = GoogleWebSignIn()
        return try await withTaskCancellationHandler {
            try await runner.start(url: url, callbackScheme: callbackScheme)
        } onCancel: {
            Task { @MainActor in runner.session?.cancel() }
        }
    }

    private func start(url: URL, callbackScheme: String) async throws -> URL {
        try await withCheckedThrowingContinuation { continuation in
            let session = ASWebAuthenticationSession(url: url, callback: .customScheme(callbackScheme)) { callback, error in
                if let callback {
                    continuation.resume(returning: callback)
                } else if let error = error as? ASWebAuthenticationSessionError, error.code == .canceledLogin {
                    continuation.resume(throwing: GoogleSignIn.SignInError.denied)
                } else {
                    continuation.resume(throwing: GoogleSignIn.SignInError.google(error?.localizedDescription ?? "Google didn't answer."))
                }
            }
            session.presentationContextProvider = self
            self.session = session
            if !session.start() {
                continuation.resume(throwing: GoogleSignIn.SignInError.google("The sign-in sheet couldn't open."))
            }
        }
    }

    func presentationAnchor(for session: ASWebAuthenticationSession) -> ASPresentationAnchor {
        NSApp.keyWindow ?? NSApp.windows.first ?? ASPresentationAnchor()
    }
}
