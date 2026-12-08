import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// The plan's gaps closed on 18 Nov: the undecided choice, the server's replies the
/// app now reads (an account gone or refused, a moment's limit, a check not done), roles read one by one, the talker's reply cap,
/// and a plan refusal while a session is being prepared. Against stand-ins only: nothing here has met the plan's server.
@Suite("Plan gaps")
struct PlanGapsTests {
    private let utc = TimeZone(identifier: "UTC")!
    private let us = Locale(identifier: "en_US")

    // MARK: The choice

    @Test func aFileWithoutTheChoiceReadsAsUndecidedAndOneThatSaysKeepsIt() throws {
        #expect(try SettingsStore.decode(Data(#"{"version":2}"#.utf8)).models.usePlan == nil)
        #expect(try SettingsStore.decode(Data(#"{"version":2,"models":{"usePlan":false}}"#.utf8)).models.usePlan == false,
                "every file the first plan build wrote says false, and stays on keys")
        #expect(try SettingsStore.decode(Data(#"{"version":2,"models":{"usePlan":true}}"#.utf8)).models.usePlan == true)
    }

    @Test func anUndecidedChoiceIsLeftOutOfTheFileAndAMadeOneIsWritten() throws {
        let undecided = String(decoding: try SettingsStore.encode(OpenGrindSettings()), as: UTF8.self)
        #expect(!undecided.contains("usePlan"))
        var chosen = OpenGrindSettings()
        chosen.models.usePlan = false
        let again = try SettingsStore.decode(SettingsStore.encode(chosen))
        #expect(again.models.usePlan == false)
    }

    // MARK: The server's replies

    @Test func eachReplyIsReadByItsCodeOrItsStatus() {
        #expect(PlanFailure.read(status: 401, code: "unauthorized", message: "This account no longer exists.") == .unauthorized,
                "an account that is gone signs in again, like an expired session")
        #expect(PlanFailure.read(status: 403, code: "forbidden", message: "No.") == .forbidden)
        #expect(PlanFailure.read(status: 403, code: nil, message: nil) == .forbidden)
        #expect(PlanFailure.read(status: 503, code: "unavailable", message: "Later.") == .unavailable)
        #expect(PlanFailure.read(status: 429, code: "rate_limited", message: "Wait.") == .rateLimited)
        #expect(PlanFailure.read(status: 429, code: "daily_limit", message: "Tomorrow.") == .dailyLimit)
        #expect(PlanFailure.read(detail: "HTTP 403 forbidden: Not for this account.") == .forbidden)
        #expect(PlanFailure.read(detail: "No API key.") == .unauthorized, "signed out mid-session: no session to send")
        #expect(PlanFailure.read(detail: "Connection: The network connection was lost.") == .offline("The network connection was lost."))
    }

    @Test func eachReplyIsSortedSoOnlyWhatAMomentFixesIsRetried() {
        func kind(_ status: Int, _ code: String) -> ModelFailureKind {
            ModelFailureKind.classify(ChatModelError.http(status: status, type: code, message: "x"), family: .plan)
        }
        #expect(ProviderFamily(providerName: "plan-talker") == .plan)
        #expect(kind(403, "forbidden") == .blocked, "never retried")
        #expect(!kind(403, "forbidden").isTemporary)
        #expect(kind(401, "unauthorized") == .keyRejected)
        #expect(kind(429, "daily_limit") == .outOfCredit, "not temporary: waiting a second won't help")
        #expect(kind(503, "unavailable").isTemporary)
        #expect(kind(429, "rate_limited").isTemporary)
        #expect(kind(402, "used_up") == .outOfCredit)
    }

    @Test func theWordsSayWhatHappenedAndNeverTheNetworksText() {
        #expect(PlanFailure.forbidden.sentences() == ("Sorry, the plan isn't available for this account.", "Your own key still works for Learn and Interview."))
        #expect(PlanFailure.rateLimited.sentences() == ("Your report is still being written on the plan.", "Try again in a moment."))
        #expect(PlanFailure.unavailable.sentences() == ("Couldn't check your plan just now.", "Try again shortly."))
        let offline = PlanFailure.offline("NSURLErrorDomain -1009 The Internet connection appears to be offline.")
        #expect(!offline.line.contains("NSURLErrorDomain"))
        #expect(!PlanFailure.other(status: 0, message: "Unreadable answer: junk").line.contains("junk"))
        #expect(PlanFailure.wrongModel.sentences().advice?.hasPrefix("Retry") == true)
        #expect(PlanFailure.dailyLimit.sentences().advice == "You can use your own key until then.")
    }

    @Test func aRefusedAccountIsNeverOfferedRetry() {
        func text(_ detail: String) -> ModelFailureText {
            ModelFailureText(ModelFailure(purpose: .talker, kind: .blocked, providerName: "plan-talker", model: "m", detail: detail))
        }
        #expect(!text("HTTP 403 forbidden: Not for this account.").offersRetry)
        #expect(!text("HTTP 429 daily_limit: Tomorrow.").offersRetry, "not before midnight UTC")
        #expect(text("HTTP 503 unavailable: Later.").offersRetry)
        #expect(text("HTTP 429 rate_limited: Wait.").offersRetry)
    }

    @Test func aBlockedStartNamesThePlanOnlyWhenItIsOffered() {
        let refused = ModelFailure(purpose: .talker, kind: .keyRejected, providerName: "anthropic-talker", model: "claude-haiku-5-5", detail: "HTTP 401: bad")
        #expect(!ModelFailureText(refused).advice.contains("plan"), "a room offers the plan as a button, not a sentence")
        #expect(SessionBlocker.missingAPIKey(.anthropic).message(offersPlan: true).contains("OpenGrind plan"))
        #expect(SessionBlocker.missingAPIKey(.anthropic).message(offersPlan: false) == SessionBlocker.missingAPIKey(.anthropic).message)
    }

    // MARK: While preparing

    @Test func aPlanRefusalWhilePreparingIsThePlansNeverTheKeys() {
        func blocker(_ status: Int, _ code: String) -> SessionBlocker? {
            InterviewSession.planBlocker(.http(status: status, type: code, message: "x"))
        }
        #expect(blocker(401, "unauthorized") == .plan(.unauthorized))
        #expect(blocker(403, "forbidden") == .plan(.forbidden))
        #expect(blocker(402, "used_up") == .plan(.usedUp))
        #expect(blocker(402, "no_plan") == .plan(.noPlan))
        #expect(blocker(429, "daily_limit") == .plan(.dailyLimit))
        #expect(blocker(426, "update_required") == .plan(.updateRequired))
        #expect(blocker(429, "rate_limited") == nil, "a moment's limit: the first reply may still work")
        #expect(blocker(503, "unavailable") == nil)
        #expect(blocker(409, "wrong_model") == nil)
        #expect(InterviewSession.planBlocker(.missingAPIKey) == .plan(.unauthorized))
        #expect(SessionBlocker.plan(.usedUp).message.hasPrefix(PlanWords.monthUsedUpTitle))
        #expect(!SessionBlocker.plan(.unauthorized).message.contains("key"))
    }

    // MARK: Roles, and the talker's cap

    @Test func oneRoleThisBuildCantCallCostsTheRolesButNotTheRestOfThePlan() throws {
        let json = #"""
        {"status":"active","used":20,"resets":"2026-12-17T09:30:00Z","roles":{
          "talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},
          "thinker":{"format":"responses","model":"some-new-model","effort":"medium"},
          "report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},
          "teacher":{"format":"gemini","model":"gemini-3.8-flash","effort":"low"},
          "dossier":{"format":"claude","model":"x","effort":null}}}
        """#
        let plan = try JSONDecoder().decode(PlanState.self, from: Data(json.utf8))
        #expect(plan.status == .active && plan.percentUsed == 20, "the month still reads")
        #expect(plan.roles == nil)
        #expect(plan.rolesUnreadable)
        let fine = json.replacingOccurrences(of: #""format":"responses""#, with: #""format":"chat""#)
        let read = try JSONDecoder().decode(PlanState.self, from: Data(fine.utf8))
        #expect(read.roles?.thinker.format == .chat, "a role this build doesn't know (dossier) is left aside")
        #expect(!read.rolesUnreadable)
    }

    @Test func aThinkingTalkerOnThePlanNeverAsksForMoreThanItsCap() {
        let opus = PlanRoleModel(format: .claude, model: "claude-opus-5-5", effort: "high")
        var settings = OpenGrindSettings()
        settings.models.talker = ModelSettings().roleModel(for: .talker, from: opus)
        #expect(settings.engineSettings().talkerMaxTokens == 4_000)
        var own = OpenGrindSettings()
        own.models.talker = RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high)
        #expect(own.engineSettings().talkerMaxTokens >= 16_000, "on a key of your own the larger budget stays")
        #expect(PlanRoute.replyCap(.talker) == 4_000)
        #expect(PlanRoute.replyCap(.report) == nil, "the contract sets no cap there")
    }

    @Test func aPacksOnlyPersonReadsAboutTheirPacks() {
        let failure = ModelFailure(purpose: .talker, kind: .outOfCredit, providerName: "plan-talker", model: "m", detail: "HTTP 402 used_up: Done.")
        let words = ModelFailureText(failure, plan: PlanState(status: .noPlan), timeZone: utc, locale: us)
        #expect(words.title == "Your packs are used up")
    }
}
