import Foundation
import Testing
@testable import OpenGrindCore

/// A recorded Learn session on laptop speakers: four echoes of Sam's line were
/// answered as the candidate's, and one real answer began over the line.
@Suite struct EchoFilterTests {
    let filter = EchoFilter()
    let line = "On day three the price is two. What is the lowest price so far there?"

    func evidence(_ confidence: Float) -> SpeechEvidence {
        SpeechEvidence(speechSeconds: 0.9, voicedSeconds: 0.8, peakVoice: 1, meanVoice: 1, peakAboveFloorDB: 74,
                       recognizerConfidence: confidence)
    }

    func reason(_ text: String, confidence: Float, began: Bool = true, ended: TimeInterval = -0.05,
                route: OutputRoute = .speakers) -> String? {
        filter.echoReason(route: route, beganDuringLine: began, endedAfterLine: ended, text: text,
                          evidence: evidence(confidence), line: line)
    }

    @Test func anUnsureTurnThatEndsWithTheLineIsEcho() {
        #expect(reason("Which time so far they have?", confidence: 0.70) != nil)
        #expect(reason("Eight round.", confidence: 0.44, ended: -0.02) != nil)
        #expect(reason("That's free of rock.", confidence: 0.70, ended: 0.05) != nil)
    }

    @Test func theLinesOwnWordsAreEchoHoweverSure() {
        #expect(reason("lowest price so far", confidence: 0.95) != nil)
        #expect(reason("Lowest prize so far", confidence: 0.95) != nil, "one letter off is the line's word")
        #expect(reason("Lowest is four", confidence: 0.95) == nil)
    }

    /// "The final class, what was the most lowest one, hundred percent?" began 1.7 s before the
    /// line ended and ran 1.8 s past it: the candidate's own answer.
    @Test func anAnswerThatRunsPastTheLineCounts() {
        #expect(reason("The most lowest one, hundred percent?", confidence: 0.68, ended: 1.82) == nil)
    }

    /// Echo stops with the line: a turn that paused with the line still going isn't its tail.
    @Test func aTurnThatPausedWellBeforeTheLineEndedIsNotATail() {
        #expect(reason("Which time so far they have?", confidence: 0.70, ended: -2.5) == nil)
        #expect(reason("lowest price so far", confidence: 0.95, ended: -2.5) == nil)
        #expect(reason("Which time so far they have?", confidence: 0.70, ended: -0.5) != nil)
    }

    @Test func speechAfterTheLineAndHeadphonesAreUntouched() {
        #expect(reason("Eight.", confidence: 0.44, began: false, ended: 9.2) == nil)
        #expect(reason("Two.", confidence: 0.5, began: false, ended: 0.3) == nil)
        #expect(reason("Which time so far they have?", confidence: 0.70, route: .headphones) == nil)
    }

    /// Another recorded Learn session, on speakers: "If you open the dollar, we've got a lot
    /// of red or third one." over the line, with no partial, re-decoded at 0.59.
    @Test func wordsOnlyTheRedecodeHeardAndIsUnsureOfAreEchoOverTheLine() {
        func evidence(live: Bool, _ confidence: Float?) -> SpeechEvidence {
            SpeechEvidence(speechSeconds: 2.1, voicedSeconds: 1.4, peakVoice: 0.85, meanVoice: 0.85, peakAboveFloorDB: 69,
                           recognizerConfidence: confidence, streamingHeard: live)
        }
        #expect(filter.overLineReason(route: .speakers, evidence: evidence(live: false, 0.59)) != nil)
        #expect(filter.overLineReason(route: .unknown, evidence: evidence(live: false, 0.76)) != nil)
        #expect(filter.overLineReason(route: .speakers, evidence: evidence(live: false, nil)) != nil, "no score is no surer")
        #expect(filter.overLineReason(route: .speakers, evidence: evidence(live: false, 0.82)) == nil, "\"My category.\": sure")
        #expect(filter.overLineReason(route: .speakers, evidence: evidence(live: true, 0.59)) == nil, "the live recogniser heard words")
        #expect(filter.overLineReason(route: .headphones, evidence: evidence(live: false, 0.59)) == nil)
        #expect(filter.overLineReason(route: .speakers, evidence: nil) == nil)
    }

    @Test func soundsLike() {
        let words: Set = ["all", "the", "days", "up", "to"]
        #expect(EchoFilter.isInLine("ways", words))
        #expect(EchoFilter.isInLine("day", words))
        #expect(!EchoFilter.isInLine("out", words))
        #expect(!EchoFilter.isInLine("at", words), "two-letter words must match exactly")
    }
}
