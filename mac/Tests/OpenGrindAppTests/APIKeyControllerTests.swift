import Foundation
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// When the Keychain refuses, the person is told, and a key that is still stored stays removable.
@MainActor
@Suite("API key failures")
struct APIKeyControllerTests {
    /// Holds one key and refuses every change to it.
    struct RefusingBackend: SecretBackend {
        var stored: String?

        func read(service: String, account: String) throws -> String? { stored }

        func write(_ secret: String, service: String, account: String) throws {
            throw APIKeyStoreError.keychain(operation: "save", status: -25308, message: "refused")
        }

        func delete(service: String, account: String) throws {
            throw APIKeyStoreError.keychain(operation: "delete", status: -25308, message: "refused")
        }
    }

    private func controller(stored: String?) -> APIKeyController {
        let keys = APIKeyStore(backend: RefusingBackend(stored: stored), environment: [:])
        let controller = APIKeyController(account: .custom, keys: keys, verifier: nil)
        controller.refresh()
        return controller
    }

    @Test func aFailedSaveSaysWhyAndKeepsWhatWasPasted() async {
        let controller = controller(stored: nil)
        #expect(controller.failure == nil)
        controller.draft = "sk-new"
        await controller.save()
        #expect(controller.failure?.contains("couldn't save") == true)
        #expect(controller.draft == "sk-new")
        #expect(!controller.hasKey, "nothing was stored before or after")
    }

    @Test func aFailedSaveOverAKeyLeavesItRemovable() async {
        let controller = controller(stored: "sk-old-key-value")
        controller.draft = "sk-new"
        await controller.save()
        #expect(controller.failure != nil)
        #expect(controller.hasKey)
    }

    @Test func aFailedRemoveSaysWhyAndCanBeTriedAgain() {
        let controller = controller(stored: "sk-old-key-value")
        controller.remove()
        #expect(controller.failure?.contains("couldn't delete") == true)
        #expect(controller.hasKey, "the key is still stored")
        controller.remove()
        #expect(controller.hasKey, "a second failure doesn't forget it")
    }

    @Test func aWorkingKeyHasNoFailure() {
        let controller = controller(stored: "sk-old-key-value")
        #expect(controller.failure == nil)
        #expect(controller.hasKey)
    }
}
