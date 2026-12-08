import Foundation
import Testing
@testable import OpenGrindAudio

/// What a voice is cloned from: too short, silent, too quiet, a long clip's 10 s window, and
/// the trimming and levelling before it is saved.
@Suite("Voice clip")
struct VoiceClipTests {
    static let rate = VoiceClip.sampleRate

    /// Syllables of a voiced buzz at `amplitude`, 0.2 s apart with a pause every fourth.
    static func speech(seconds: Double, amplitude: Float = 0.3, rate: Double = rate) -> [Float] {
        (0..<Int(seconds * rate)).map { index in
            let t = Double(index) / rate
            let word = t.truncatingRemainder(dividingBy: 1.0)
            let syllable = word.truncatingRemainder(dividingBy: 0.2)
            guard word < 0.8, syllable < 0.16 else { return 0 }
            return amplitude * Float(sin(Double.pi * syllable / 0.16) * sin(2 * Double.pi * 160 * t))
        }
    }

    static func silence(seconds: Double, rate: Double = rate) -> [Float] {
        [Float](repeating: 0, count: Int(seconds * rate))
    }

    @Test func aGoodClipHasNoProblem() {
        #expect(VoiceClip.problem(in: Self.speech(seconds: 8)) == nil)
    }

    @Test func underThreeSecondsOfSpeechIsTooShort() {
        // Long enough as a file, but the speech in it spans two seconds.
        let clip = Self.silence(seconds: 2) + Self.speech(seconds: 2) + Self.silence(seconds: 3)
        guard case .tooShort(let seconds) = VoiceClip.problem(in: clip) else {
            Issue.record("expected too short, got \(String(describing: VoiceClip.problem(in: clip)))")
            return
        }
        #expect(abs(seconds - 1.8) < 0.1, "the span from the first syllable to the last")
        #expect(VoiceClip.Problem.tooShort(seconds: seconds).localizedDescription.contains("at least 3 seconds"))
    }

    @Test func silenceAndFaintNoiseAreSilent() {
        #expect(VoiceClip.problem(in: Self.silence(seconds: 8)) == .silent)
        let hiss = (0..<Int(8 * Self.rate)).map { _ in Float.random(in: -0.0005...0.0005) }
        #expect(VoiceClip.problem(in: hiss) == .silent)
        #expect(VoiceClip.problem(in: []) == .silent)
    }

    @Test func speechFarFromTheMicrophoneIsTooQuiet() {
        // Above the speech threshold (−45 dBFS), below what carries a voice (−38).
        let clip = Self.speech(seconds: 8, amplitude: 0.014)
        let analysis = VoiceClip.analyze(clip)
        #expect(analysis.speechSeconds > 1)
        #expect(analysis.loudness < -38 && analysis.loudness > -45)
        #expect(VoiceClip.problem(with: analysis) == .tooQuiet)
    }

    @Test func aLongClipIsCutToTheChosenTenSeconds() throws {
        // 12 s of silence, then 13 s of speech: the first 10 s would be silent.
        let clip = Self.silence(seconds: 12) + Self.speech(seconds: 13)
        #expect(VoiceClip.latestStart(duration: 25) == 15)
        #expect(VoiceClip.window(start: 20, duration: 25) == 15...25, "a start past the end is pulled back")
        #expect(VoiceClip.window(start: -3, duration: 25) == 0...10)
        #expect(VoiceClip.window(start: 0, duration: 6) == 0...6, "a short clip is used whole")
        #expect(throws: VoiceClip.Problem.silent) { try VoiceClip.prepare(clip, start: 0) }
        let prepared = try VoiceClip.prepare(clip, start: 12.5)
        let seconds = Double(prepared.count) / Self.rate
        #expect(seconds <= VoiceClip.maximumSeconds)
        #expect(seconds > 9.5)
    }

    @Test func silenceIsTrimmedOffTheEnds() throws {
        let clip = Self.silence(seconds: 1.5) + Self.speech(seconds: 5) + Self.silence(seconds: 2)
        let prepared = try VoiceClip.prepare(clip)
        let seconds = Double(prepared.count) / Self.rate
        // The speech spans 0–4.76 s of its 5 s (the last word ends early); 0.15 s kept each side.
        #expect(abs(seconds - (4.76 + 0.3)) < 0.06, "\(seconds) s")
    }

    @Test func quietSpeechIsRaisedAndLoudSpeechLeftAlone() throws {
        let quiet = try VoiceClip.prepare(Self.speech(seconds: 6, amplitude: 0.1))
        #expect(abs((quiet.map(abs).max() ?? 0) - 0.89) < 0.01, "raised to −1 dBFS")
        let faint = try VoiceClip.prepare(Self.speech(seconds: 6, amplitude: 0.025))
        #expect(abs((faint.map(abs).max() ?? 0) - 0.25) < 0.01, "by 20 dB at most")
        let loud = try VoiceClip.prepare(Self.speech(seconds: 6, amplitude: 0.95))
        #expect(abs((loud.map(abs).max() ?? 0) - 0.95) < 0.01, "never lowered")
    }

    @Test func otherRatesAreResampledTo24kHz() throws {
        let prepared = try VoiceClip.prepare(Self.speech(seconds: 12, rate: 48_000), sampleRate: 48_000)
        let seconds = Double(prepared.count) / Self.rate
        // The 10 s window at 24 kHz; its last word ends at 9.76 s, 0.15 s kept after it.
        #expect(abs(seconds - 9.91) < 0.03, "\(seconds) s")
    }

    @Test func savesAs24kHzMonoAndReadsBack() throws {
        let directory = FileManager.default.temporaryDirectory.appending(path: "opengrind-clip-\(UUID().uuidString)")
        defer { try? FileManager.default.removeItem(at: directory) }
        let url = directory.appending(path: "clones/a.wav")
        let clip = try VoiceClip.prepare(Self.speech(seconds: 6))
        try VoiceClip.write(clip, to: url)
        // Read whole: one read of the file's length used to stop at the last full 2048-frame
        // block (141,312 of these 141,840 frames).
        let read = try VoiceClip.read(url)
        #expect(read.count == clip.count, "\(read.count) of \(clip.count) frames")
        #expect(zip(read, clip).allSatisfy { abs($0 - $1) < 1e-4 })
    }
}
