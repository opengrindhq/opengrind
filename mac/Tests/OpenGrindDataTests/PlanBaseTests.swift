import Foundation
import Testing
@testable import OpenGrindData

/// `planBase` in the signed pointer's payload: optional, https only, and never a reason to refuse a pointer.
@Suite("Pointer planBase")
struct PlanBaseTests {
    private func payload(_ extra: String) throws -> PointerPayload {
        let json = #"""
        {"schema":1,"seq":3,"data":"2026-11-17T00:00:00Z","expires":"2026-12-01T00:00:00Z","apps":{"mac":{"min":"1.0.0","latest":"1.0.0"}},
         "apiBase":"https://api.example.invalid","shardBase":"https://files.example.invalid","shards":{}\#(extra)}
        """#
        return try JSONDecoder().decode(PointerPayload.self, from: Data(json.utf8))
    }

    @Test func withoutOneThereIsNoPlan() throws {
        let payload = try payload("")
        #expect(payload.planBase == nil)
        #expect(payload.planURL == nil)
    }

    @Test func anHttpsAddressIsTheAppsPlan() throws {
        let payload = try payload(#","planBase":"https://plan.example.invalid""#)
        #expect(payload.planURL == URL(string: "https://plan.example.invalid"))
    }

    @Test func anythingElseIsNoPlanAndNotAnError() throws {
        for base in ["http://plan.example.invalid", "plan.example.invalid", "https://", ""] {
            let payload = try payload(#","planBase":"\#(base)""#)
            #expect(payload.planURL == nil, "\(base)")
            #expect(payload.apiBase == "https://api.example.invalid")
        }
    }
}
