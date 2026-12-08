import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The rules behind what the redesigned screens draw: the Connecting card's rows, the time
/// timeline, transcript dividers and events, the results strip's failure line, filters.
@Suite("Design presentation")
struct DesignPresentationTests {
    @Test func theConnectingCardFoldsTheStepsIntoThreeRows() {
        var text = PreparationProgress(mode: .text)
        #expect(ConnectingRow.rows(for: text).map(\.kind) == [.speech, .claude, .runner])
        #expect(!ConnectingRow.rows(for: text).map(\.title).contains { $0.lowercased().contains("cache") }, "how the prompt is warmed up is no row of its own")
        #expect(ConnectingRow.rows(for: text)[0].state == .skipped("Not needed in text mode"))
        #expect(ConnectingRow.rows(for: text)[1].state == .pending)
        text[.chatModels] = .done(nil)
        text[.modelCheck] = .done(nil)
        text[.connection] = .running(fraction: nil)
        #expect(ConnectingRow.rows(for: text)[1].state == .running)
        text[.connection] = .skipped("local talker")
        #expect(ConnectingRow.rows(for: text)[1].state == .running, "the prompt's warm-up is part of connecting")
        text[.promptCache] = .done(nil)
        #expect(ConnectingRow.rows(for: text)[1].state == .done, "done plus skipped is done")

        var voice = PreparationProgress(mode: .voice)
        voice[.speechModels] = .done(nil)
        #expect(ConnectingRow.rows(for: voice)[0].state == .running, "some speech steps still pending")
        voice[.voice] = .warning("fell back to the system voice")
        voice[.phrases] = .done(nil)
        voice[.microphone] = .done(nil)
        #expect(ConnectingRow.rows(for: voice)[0].state == .warning("fell back to the system voice"))
        voice[.microphone] = .failed("denied")
        #expect(ConnectingRow.rows(for: voice)[0].state == .failed("denied"), "a failure outranks a warning")
        #expect(ConnectingRow.rows(for: voice)[0].reason == "denied")
    }

    private func timing(_ phase: Phase, planned: Double, start: Double?, actual: Double?) -> PhaseTiming {
        PhaseTiming(phase: phase, planned: planned * 60, start: start.map { $0 * 60 }, actual: actual.map { $0 * 60 })
    }

    /// The design's example: Clarify and Approach over by 1 and 2 minutes, 7 to spare.
    @Test func theTimelineSplitsOffOverrunsAndTheTimeToSpare() {
        let rows = [
            timing(.intro, planned: 2, start: 0, actual: 2), timing(.clarify, planned: 3, start: 2, actual: 4),
            timing(.approach, planned: 7, start: 6, actual: 9), timing(.coding, planned: 15, start: 15, actual: 12),
            timing(.testing, planned: 8, start: 27, actual: 5), timing(.followUps, planned: 7, start: 32, actual: 5),
            timing(.wrapUp, planned: 3, start: 37, actual: 1),
        ]
        let layout = PhaseTimelineLayout(timings: rows, durationMinutes: 45, elapsed: 38 * 60)
        #expect(layout.scaleMinutes == 45)
        #expect(layout.planned.map(\.label) == ["Intro 2", "Clarify 3", "Approach 7", "Coding 15", "Testing 8", "Follow-ups 7", "Wrap-up 3"])
        #expect(layout.actual.map(\.label) == ["2", "4", "+1", "9", "+2", "12", "5", "5", "1", "7 min to spare"])
        #expect(layout.actual.filter { $0.kind == .overrun }.map(\.minutes) == [1, 2])
        #expect(abs(layout.actual.map(\.minutes).reduce(0, +) - 45) < 1e-9, "the actual row fills the scale")
        #expect(layout.summary == "38 of 45 min used · Clarify and Approach ran 3 min over between them")
        #expect(layout.actual[3].help == "Approach · 9 of 7 min · 6:00–15:00")
    }

    @Test func aRunOverTimeWidensTheScaleAndSkippedPhasesTakeNoSpace() {
        let rows = [timing(.intro, planned: 2, start: 0, actual: 3), timing(.clarify, planned: 3, start: nil, actual: nil),
                    timing(.coding, planned: 40, start: 3, actual: 45)]
        let layout = PhaseTimelineLayout(timings: rows, durationMinutes: 45, elapsed: 48 * 60)
        #expect(layout.scaleMinutes == 48)
        #expect(!layout.actual.contains { $0.phase == .clarify })
        #expect(!layout.actual.contains { $0.kind == .spare })
        #expect(layout.summary.hasSuffix("Intro and Coding ran 6 min over between them"))
        let calm = PhaseTimelineLayout(timings: [timing(.intro, planned: 2, start: 0, actual: 2)], durationMinutes: 30, elapsed: 120)
        #expect(calm.summary == "2 of 30 min used · every phase within its plan")
    }

    @Test func transcriptDividersGoWherePhasesBegan() {
        let a = TranscriptEntry(speaker: .interviewer, text: "Hi", start: 0)
        let b = TranscriptEntry(speaker: .candidate, text: "Can it be empty?", start: 50)
        let c = TranscriptEntry(speaker: .interviewer, text: "Code it up.", start: 400)
        let items = TranscriptItem.merge(
            lines: [a, b, c], phaseStarts: [(.intro, 0), (.clarify, 40), (.coding, 390), (.testing, 900)])
        #expect(items == [.line(a), .phase(.clarify, at: 40), .line(b), .phase(.coding, at: 390), .line(c), .phase(.testing, at: 900)])
        #expect(TranscriptItem.merge(lines: [a], phaseStarts: [(.intro, 0)]) == [.line(a)], "the first phase gets no divider")
    }

    @Test func testRunEventsReadAsSentences() {
        let passed = TranscriptEvent("[ran the tests: 24/24 passed]")
        #expect(passed.text == "You ran the tests · 24 of 24 passed")
        #expect(passed.passed == true)
        let failed = TranscriptEvent("[ran the tests: runtime error, 3/5 passed]")
        #expect(failed.text == "You ran the tests · runtime error, 3 of 5 passed")
        #expect(failed.passed == false)
        #expect(TranscriptEvent("[ran the tests: compile error]").passed == false)
        let other = TranscriptEvent("[silent for 45 s]")
        #expect(other.text == "Silent for 45 s" && other.passed == nil)
    }

    @Test func theFailureLineNamesTheArguments() {
        var result = AppFixtures.run([("ex1", true, true), ("ex2", false, true), ("h1", true, false), ("h2", false, false)], status: .failed)
        result.cases[1].args = [.array([.int(10), .int(9)]), .int(2)]
        let signature = AppFixtures.dossier().signature
        let summary = RunSummary(result, signature: signature)
        #expect(summary.firstFailure?.testID == "ex2", "a visible failure is shown before a hidden one")
        #expect(summary.failureInput == "nums = [10,9], k = 2" || summary.failureInput == "nums = [10, 9], k = 2")
        #expect(summary.examplesCount == "Examples 1/2")
        #expect(summary.hiddenCount == "Hidden 1/2")
        #expect(summary.hiddenTicks == [true, false])
        #expect(RunSummary.input(of: result.cases[1], signature: nil).hasSuffix(", 2"), "no names without a signature")
    }

    @Test func constraintsReadAsMaths() {
        #expect(Format.constraint("1 <= `prices.length` <= 10^5") == "1 ≤ prices.length ≤ 10⁵")
        #expect(Format.constraint("-10^4 <= nums[i] != 2^31") == "-10⁴ ≤ nums[i] ≠ 2³¹")
    }

    @Test func datesHaveNoLocaleCommas() {
        var components = DateComponents()
        components.year = 2026; components.month = 10; components.day = 27; components.hour = 21; components.minute = 40
        let date = try! #require(Calendar.current.date(from: components))
        #expect(Format.longDateTime(date).contains("2026 at "))
        #expect(Format.minutesUsed(38 * 60 + 10, of: 45) == "38 of 45 min")
        #expect(Format.minutesUsed(5, of: 45) == "1 of 45 min", "never 0")
    }
}
