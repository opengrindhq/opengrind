import AppKit
import Foundation
import OpenGrindAudio
import Testing
@testable import OpenGrindApp

/// Sam's orb: one form whose parameters ease between states, the voice level driving it while
/// speaking, Reduce Motion stilling it, and the still pictures the marks and the tour use.
@Suite("Sam's orb")
struct SamOrbTests {
    static let frame = 1.0 / 120

    static func run(_ motion: inout OrbMotion, _ inputs: OrbInputs, seconds: Double, voice: VoiceLevelMeter.Reading? = nil) -> [OrbUniforms] {
        (0..<Int(seconds / frame)).map { _ in motion.step(dt: frame, inputs: inputs, voice: voice) }
    }

    /// The largest change of each drawn parameter between two frames.
    static func largestStep(_ frames: [OrbUniforms]) -> Float {
        zip(frames, frames.dropFirst()).map { a, b in
            [abs(a.scale - b.scale), abs(a.deform - b.deform), abs(a.glow - b.glow), abs(a.hue - b.hue), abs(a.gather - b.gather),
             abs(a.ripple - b.ripple), abs(a.brightness - b.brightness), abs(a.flow - b.flow), abs(a.wobble - b.wobble)].max()!
        }.max() ?? 0
    }

    @Test func everyChangeOfStateIsAMorphNotACut() {
        for from in OrbMotion.moods {
            for to in OrbMotion.moods where to != from {
                // Steady levels throughout: only the state changes.
                let voice = VoiceLevelMeter.Reading(level: 0.6, anticipation: 0, playing: true)
                var motion = OrbMotion(mood: from)
                _ = Self.run(&motion, OrbInputs(mood: from, microphone: 0.5), seconds: 1, voice: voice)
                let frames = Self.run(&motion, OrbInputs(mood: to, microphone: 0.5), seconds: 2, voice: voice)
                #expect(Self.largestStep(frames) < 0.03, "\(from) → \(to)")
                // And it arrives: two seconds later it looks like the new state.
                let target = OrbMotion.look(to, voice: 0.6, mic: 0.5)
                #expect(abs(Double(frames.last!.glow) - target.glow * (1 + 4 * target.breath)) < 0.08 + 4 * target.breath, "\(from) → \(to)")
                #expect(abs(Double(frames.last!.hue) - target.hue) < 0.04, "\(from) → \(to)")
            }
        }
    }

    @Test func phasesNeverJumpWhenTheSpeedChanges() {
        var motion = OrbMotion(mood: .idle)
        var frames = Self.run(&motion, OrbInputs(mood: .idle), seconds: 0.5)
        frames += Self.run(&motion, OrbInputs(mood: .speaking), seconds: 1, voice: .init(level: 1, anticipation: 0, playing: true))
        // The fastest flow is under 1/s and the fastest wobble under 2/s: per 120 Hz frame, tiny.
        for (a, b) in zip(frames, frames.dropFirst()) {
            #expect(b.flow >= a.flow && b.flow - a.flow < 0.01)
            #expect(b.wobble >= a.wobble && b.wobble - a.wobble < 0.02)
        }
    }

    @Test func speakingMovesWithTheVoiceLevel() {
        var quiet = OrbMotion(mood: .speaking)
        var loud = OrbMotion(mood: .speaking)
        let silent = Self.run(&quiet, OrbInputs(mood: .speaking), seconds: 1, voice: .init(level: 0, anticipation: 0, playing: true))
        let voiced = Self.run(&loud, OrbInputs(mood: .speaking), seconds: 1, voice: .init(level: 0.9, anticipation: 0, playing: true))
        #expect(voiced.last!.scale > silent.last!.scale + 0.03)
        #expect(voiced.last!.deform > silent.last!.deform + 0.01)
        #expect(voiced.last!.glow > silent.last!.glow + 0.2)
        #expect(voiced.last!.level > 0.85)
        // Without a level (a voice the meter got nothing from) speaking still moves, faster
        // than listening.
        var listening = OrbMotion(mood: .listening)
        let calm = Self.run(&listening, OrbInputs(mood: .listening), seconds: 1)
        let silentFlow = silent.last!.flow - silent.first!.flow
        #expect(silentFlow > (calm.last!.flow - calm.first!.flow) * 1.5)
        #expect(silent.last!.level == 0)
    }

    @Test func theVoiceLevelIsOnlyHeardWhileSpeaking() {
        var motion = OrbMotion(mood: .thinking)
        let frames = Self.run(&motion, OrbInputs(mood: .thinking), seconds: 1, voice: .init(level: 1, anticipation: 0, playing: true))
        #expect(frames.last!.level == 0)
    }

    @Test func theLeadInBreathesInBeforeTheFirstSound() {
        var waiting = OrbMotion(mood: .speaking)
        var leading = OrbMotion(mood: .speaking)
        let before = Self.run(&waiting, OrbInputs(mood: .speaking), seconds: 0.5, voice: .init(level: 0, anticipation: 0, playing: true))
        let lead = Self.run(&leading, OrbInputs(mood: .speaking), seconds: 0.5, voice: .init(level: 0, anticipation: 1, playing: true))
        #expect(lead.last!.glow > before.last!.glow + 0.15)
        #expect(lead.last!.scale < before.last!.scale)
    }

    @Test func hearingRipplesFollowTheMicrophone() {
        var soft = OrbMotion(mood: .hearing)
        var loud = OrbMotion(mood: .hearing)
        let a = Self.run(&soft, OrbInputs(mood: .hearing, microphone: 0.05), seconds: 1)
        let b = Self.run(&loud, OrbInputs(mood: .hearing, microphone: 0.9), seconds: 1)
        #expect(b.last!.ripple > a.last!.ripple + 0.4)
        var listening = OrbMotion(mood: .listening)
        #expect(Self.run(&listening, OrbInputs(mood: .listening, microphone: 0.9), seconds: 1).last!.ripple == 0,
                "the microphone shows only while the candidate is heard")
    }

    @Test func thinkingGathersLightAndTurns() {
        var motion = OrbMotion(mood: .thinking)
        let frames = Self.run(&motion, OrbInputs(mood: .thinking), seconds: 1)
        #expect(frames.last!.gather > 0.99)
        #expect(frames.last!.swirl != frames.first!.swirl)
    }

    @Test func reduceMotionStopsTheFlowAndSettles() {
        var motion = OrbMotion(mood: .listening)
        let inputs = OrbInputs(mood: .speaking, reduceMotion: true)
        let frames = Self.run(&motion, inputs, seconds: 3, voice: .init(level: 0.8, anticipation: 0, playing: true))
        #expect(frames.last!.flow == frames.first!.flow, "nothing flows")
        #expect(frames.last!.ripple == 0)
        #expect(frames.last!.deform < 0.01)
        #expect(frames.last!.level == 0, "the voice moves nothing")
        // The state still shows, as light and colour.
        #expect(frames.last!.glow > 0.55)
        #expect(abs(frames.last!.hue - 0.5) < 0.02)
        var settling = OrbMotion(mood: .listening)
        let still = OrbInputs(mood: .thinking, reduceMotion: true)
        _ = Self.run(&settling, still, seconds: 4)
        #expect(settling.isSettled(still), "and then stops drawing")
    }

    @Test func fullRateOnlyWhileSomethingMovesQuickly() {
        var listening = OrbMotion(mood: .listening)
        _ = Self.run(&listening, OrbInputs(mood: .listening), seconds: 2)
        #expect(!listening.wantsFullRate)
        var speaking = OrbMotion(mood: .speaking)
        _ = Self.run(&speaking, OrbInputs(mood: .speaking), seconds: 0.2)
        #expect(speaking.wantsFullRate)
        var idle = OrbMotion(mood: .idle)
        _ = Self.run(&idle, OrbInputs(mood: .speaking), seconds: 0.05)
        #expect(idle.wantsFullRate, "a change of state runs at full rate")
    }

    // MARK: Pictures

    @Test func theStillMarkIsTheShadersPictureInBothAppearances() throws {
        let renderer = try #require(SamOrbRenderer.shared)
        var pictures: [Bool: CGImage] = [:]
        for dark in [false, true] {
            let inputs = OrbInputs(mood: .speaking, dark: dark, aura: false, radius: Float(1 / 1.08))
            let image = try #require(renderer.image(OrbMotion.still(inputs), width: 64, height: 64))
            let pixels = try Self.pixels(image)
            #expect(pixels.alpha(32, 32) == 255, "the sphere is solid")
            #expect(pixels.alpha(0, 0) == 0, "no aura: the corners stay clear")
            #expect(pixels.blue(32, 32) > pixels.red(32, 32), "indigo, not grey")
            pictures[dark] = image
        }
        #expect(try Self.pixels(pictures[false]!).bytes != Self.pixels(pictures[true]!).bytes, "light and dark differ")
    }

    @Test func theHaloSpillsOutsideTheSphereOnlyWithTheAura() throws {
        let renderer = try #require(SamOrbRenderer.shared)
        let size: CGFloat = 100
        let side = size + 2 * SamOrb.margin(size: size, aura: true)
        let inputs = OrbInputs(mood: .speaking, dark: true, aura: true, radius: Float(size / side))
        let pixels = try Self.pixels(try #require(renderer.image(OrbMotion.still(inputs), width: 184, height: 184)))
        // Just outside the sphere's edge (radius 50 of 92), the halo.
        #expect(pixels.alpha(92 + 56, 92) > 40)
        #expect(pixels.alpha(0, 0) == 0, "faded out before the canvas's edge")
    }

    @MainActor
    @Test func theTourGetsAPictureFromALiveOrb() throws {
        let renderer = try #require(SamOrbRenderer.shared)
        let view = SamOrbLayerView(renderer: renderer)
        view.frame = NSRect(x: 0, y: 0, width: 80, height: 80)
        view.loop.update(OrbInputs(mood: .thinking, dark: false, aura: true, radius: 0.54), voice: nil)
        let image = try #require(view.snapshotImage())
        #expect(image.size == NSSize(width: 80, height: 80))
        let cg = try #require(image.cgImage(forProposedRect: nil, context: nil, hints: nil))
        #expect(try Self.pixels(cg).alpha(cg.width / 2, cg.height / 2) == 255)
    }

    struct Pixels {
        let bytes: [UInt8]
        let width: Int
        func at(_ x: Int, _ y: Int, _ channel: Int) -> UInt8 { bytes[(y * width + x) * 4 + channel] }
        func alpha(_ x: Int, _ y: Int) -> UInt8 { at(x, y, 3) }
        func red(_ x: Int, _ y: Int) -> UInt8 { at(x, y, 0) }
        func blue(_ x: Int, _ y: Int) -> UInt8 { at(x, y, 2) }
    }

    /// RGBA, premultiplied.
    static func pixels(_ image: CGImage) throws -> Pixels {
        var bytes = [UInt8](repeating: 0, count: image.width * image.height * 4)
        let context = try #require(CGContext(
            data: &bytes, width: image.width, height: image.height, bitsPerComponent: 8, bytesPerRow: image.width * 4,
            space: CGColorSpace(name: CGColorSpace.sRGB)!, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue))
        context.draw(image, in: CGRect(x: 0, y: 0, width: image.width, height: image.height))
        return Pixels(bytes: bytes, width: image.width)
    }
}
