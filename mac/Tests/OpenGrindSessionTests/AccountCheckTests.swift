import Foundation
import Testing
@testable import OpenGrindSession

/// The hourly sync asks what became of the account only while something waits for the server; otherwise once a launch and once a day.
@Suite("Account check")
struct AccountCheckTests {
    @Test func aPostOrOpenFlagWaits() {
        #expect(AccountCheck.isWaiting(postStatuses: ["live", "held"], flags: []))
        #expect(AccountCheck.isWaiting(postStatuses: ["unsent"], flags: []))
        #expect(!AccountCheck.isWaiting(postStatuses: ["live", "hidden"], flags: []))
        let open = LocalQuestionFlag(questionID: "a", kind: "other", status: LocalQuestionFlag.open)
        let unsent = LocalQuestionFlag(questionID: "b", kind: "other")
        let fixed = LocalQuestionFlag(questionID: "c", kind: "other", status: LocalQuestionFlag.fixed)
        let refused = LocalQuestionFlag(questionID: "d", kind: "other", status: LocalQuestionFlag.refused)
        #expect(AccountCheck.isWaiting(postStatuses: [], flags: [fixed, open]))
        #expect(!AccountCheck.isWaiting(postStatuses: [], flags: [unsent, fixed, refused]), "an unsent flag is the flag outbox's to send")
    }

    @Test func dueOnLaunchThenHalfHourlyWhileWaitingElseDaily() {
        let now = Date(timeIntervalSince1970: 1_800_000_000)
        #expect(AccountCheck.isDue(lastCheck: nil, waiting: false, now: now), "the launch's first sync always asks")
        #expect(!AccountCheck.isDue(lastCheck: now.addingTimeInterval(-1_200), waiting: true, now: now))
        #expect(AccountCheck.isDue(lastCheck: now.addingTimeInterval(-1_800), waiting: true, now: now))
        #expect(!AccountCheck.isDue(lastCheck: now.addingTimeInterval(-23 * 3_600), waiting: false, now: now))
        #expect(AccountCheck.isDue(lastCheck: now.addingTimeInterval(-24 * 3_600), waiting: false, now: now))
    }
}
