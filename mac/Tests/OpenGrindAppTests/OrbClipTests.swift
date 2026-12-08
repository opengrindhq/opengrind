import AVFoundation
import Foundation
import Metal
import OpenGrindAudio
import Testing
@testable import OpenGrindApp

/// Dev only: renders the orb's motion offscreen into MP4 clips, because nobody can watch the
/// live orb from a snapshot. Skipped unless `OPENGRIND_ORB_CLIPS` names a directory:
///
///     OPENGRIND_ORB_CLIPS=/tmp/orb-clips swift test --filter OrbClipTests
///
/// One 4 s clip per state, one that moves idle → listening → hearing → thinking → speaking,
/// and one with Reduce Motion, each in light and dark at 60 fps. Speaking is driven by the
/// envelope of a real PocketTTS line rendered offline (never played), and its audio is muxed
/// into the clip so the sync can be checked by ear. Hearing uses made-up microphone levels.
/// Needs PocketTTS on disk; without it speaking falls back to a synthetic envelope and says so.
@Suite("Orb clips", .serialized)
struct OrbClipTests {
    static let directory = ProcessInfo.processInfo.environment["OPENGRIND_ORB_CLIPS"].map { URL(fileURLWithPath: $0) }

    @Test(.enabled(if: directory != nil), .timeLimit(.minutes(10)))
    func renderClips() async throws {
        let directory = Self.directory!
        try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        let renderer = try #require(SamOrbRenderer.shared)
        let line = await Self.spokenLine()
        print("orb clips: speaking from \(line.source), \(String(format: "%.2f", Double(line.samples.count) / line.rate)) s")

        let lead = 0.5
        let speaking = VoiceEnvelope(samples: line.samples, sampleRate: line.rate, frameRate: 60, leadingSilence: lead, duration: 12)
        let journeySpeechStart = 4.6
        let journeyVoice = VoiceEnvelope(
            samples: line.samples, sampleRate: line.rate, frameRate: 60, leadingSilence: journeySpeechStart + 0.35, duration: 12)
        let peak = speaking.readings.map(\.level).max() ?? 0
        print("orb clips: envelope peak \(peak), mean while playing \(Self.mean(speaking.readings.filter(\.playing).map(\.level)))")

        let clips: [Clip] = [
            Clip(name: "idle", seconds: 4) { _ in (.idle, 0) },
            Clip(name: "listening", seconds: 4) { _ in (.listening, 0) },
            Clip(name: "hearing", seconds: 4) { t in (.hearing, Self.fakeMicrophone(t)) },
            Clip(name: "thinking", seconds: 4) { _ in (.thinking, 0) },
            Clip(name: "speaking", seconds: 4, voice: speaking, audio: (line.samples, line.rate, lead)) { _ in (.speaking, 0) },
            Clip(name: "journey", seconds: 8.5, voice: journeyVoice, audio: (line.samples, line.rate, journeySpeechStart + 0.35)) { t in
                switch t {
                case ..<1.0: (.idle, 0)
                case ..<2.0: (.listening, 0)
                case ..<3.4: (.hearing, Self.fakeMicrophone(t - 2.0))
                case ..<journeySpeechStart: (.thinking, 0)
                default: (.speaking, 0)
                }
            },
            Clip(name: "reduce-motion", seconds: 4, voice: speaking, audio: (line.samples, line.rate, lead), reduceMotion: true) { t in
                t < 0.3 ? (.listening, 0) : (.speaking, 0)
            },
        ]
        for dark in [false, true] {
            for clip in clips {
                let url = directory.appending(path: "orb-\(clip.name)-\(dark ? "dark" : "light").mp4")
                try await Self.render(clip, dark: dark, renderer: renderer, to: url)
                print("orb clips: wrote \(url.path)")
            }
        }
    }

    /// GPU and CPU time per frame at the room's size, idle and speaking. Prints, doesn't assert.
    @Test(.enabled(if: directory != nil))
    func measureFrameCost() throws {
        let renderer = try #require(SamOrbRenderer.shared)
        print("orb bench: shader compile \(String(format: "%.1f", renderer.compileSeconds * 1000)) ms")
        // The room's orb: 120 pt with its halo, on a 2× display.
        let side = Int(((120 + 2 * SamOrb.margin(size: 120, aura: true)) * 2).rounded())
        let texture = try #require(renderer.makeTexture(width: side, height: side))
        for mood in [SamOrb.Mood.listening, .speaking, .thinking, .hearing] {
            var motion = OrbMotion(mood: mood)
            var inputs = OrbInputs(mood: mood, radius: Float(120 / (120 + 2 * SamOrb.margin(size: 120, aura: true))))
            inputs.microphone = 0.5
            var gpu: [Double] = []
            var cpu: [Double] = []
            for frame in 0..<240 {
                let start = CFAbsoluteTimeGetCurrent()
                let u = motion.step(dt: 1.0 / 120, inputs: inputs, voice: .init(level: Float(0.5 + 0.4 * sin(Double(frame) / 7)), anticipation: 0, playing: true))
                let buffer = try #require(renderer.queue.makeCommandBuffer())
                renderer.encode(u, to: texture, in: buffer)
                buffer.commit()
                cpu.append(CFAbsoluteTimeGetCurrent() - start)
                buffer.waitUntilCompleted()
                if frame >= 20 { gpu.append(buffer.gpuEndTime - buffer.gpuStartTime) }
            }
            cpu.removeFirst(20)
            print(String(format: "orb bench: %@ %d px: GPU %.3f ms/frame (median), CPU %.3f ms/frame (median)",
                         "\(mood)", side, Self.median(gpu) * 1000, Self.median(cpu) * 1000))
        }
    }

    // MARK: Clips

    struct Clip {
        var name: String
        var seconds: Double
        var voice: VoiceEnvelope?
        var audio: (samples: [Float], rate: Double, offset: Double)?
        var reduceMotion = false
        var script: (Double) -> (SamOrb.Mood, Double)
    }

    static let fps = 60.0
    /// The clip's frame: the room's 120 pt orb at 2×, on the interviewer panel's colour.
    static let side = 520

    static func render(_ clip: Clip, dark: Bool, renderer: SamOrbRenderer, to url: URL) async throws {
        try? FileManager.default.removeItem(at: url)
        // Video and audio are written apart and then joined: one writer with both inputs
        // stalled on the video input however the audio was interleaved.
        let videoURL = clip.audio == nil ? url : url.deletingPathExtension().appendingPathExtension("video.mp4")
        try? FileManager.default.removeItem(at: videoURL)
        let writer = try AVAssetWriter(outputURL: videoURL, fileType: .mp4)
        let video = AVAssetWriterInput(mediaType: .video, outputSettings: [
            AVVideoCodecKey: AVVideoCodecType.h264, AVVideoWidthKey: side, AVVideoHeightKey: side,
            AVVideoCompressionPropertiesKey: [AVVideoAverageBitRateKey: 8_000_000, AVVideoExpectedSourceFrameRateKey: 60],
        ])
        video.expectsMediaDataInRealTime = false
        let adaptor = AVAssetWriterInputPixelBufferAdaptor(assetWriterInput: video, sourcePixelBufferAttributes: [
            kCVPixelBufferPixelFormatTypeKey as String: kCVPixelFormatType_32BGRA,
            kCVPixelBufferWidthKey as String: side, kCVPixelBufferHeightKey as String: side,
        ])
        writer.add(video)
        guard writer.startWriting() else { throw writer.error ?? CocoaError(.fileWriteUnknown) }
        writer.startSession(atSourceTime: .zero)

        let texture = try #require(renderer.makeTexture(width: side, height: side))
        let background = dark ? SIMD3<Double>(0x13, 0x14, 0x19) / 255 : SIMD3<Double>(1, 1, 1)
        let size: CGFloat = 120
        let canvas = size + 2 * SamOrb.margin(size: size, aura: true)
        var motion = OrbMotion(mood: clip.script(0).0, seed: 2.5)
        let frames = Int(clip.seconds * fps)
        for index in 0..<frames {
            let t = Double(index) / fps
            let (mood, mic) = clip.script(t)
            let inputs = OrbInputs(mood: mood, microphone: mic, reduceMotion: clip.reduceMotion, dark: dark, aura: true,
                                   radius: Float(size / canvas))
            let reading = clip.voice.map { $0.readings[min(index, $0.readings.count - 1)] }
            let u = motion.step(dt: 1 / fps, inputs: inputs, voice: reading)
            try Self.draw(u, renderer: renderer, to: texture, background: background)
            var spins = 0
            while !video.isReadyForMoreMediaData {  // waits: the video writer's own readiness, bounded by its spins (OPENGRIND_ORB_CLIPS)
                if writer.status == .failed { throw writer.error ?? CocoaError(.fileWriteUnknown) }
                spins += 1
                if spins > 5000 { throw ClipError.stalled("video input never became ready") }
                try await Task.sleep(for: .milliseconds(1))  // waits: the video writer's own readiness, bounded by its spins (OPENGRIND_ORB_CLIPS)
            }
            var pixelBuffer: CVPixelBuffer?
            CVPixelBufferPoolCreatePixelBuffer(nil, adaptor.pixelBufferPool!, &pixelBuffer)
            let pb = try #require(pixelBuffer)
            CVPixelBufferLockBaseAddress(pb, [])
            texture.getBytes(CVPixelBufferGetBaseAddress(pb)!, bytesPerRow: CVPixelBufferGetBytesPerRow(pb),
                             from: MTLRegionMake2D(0, 0, side, side), mipmapLevel: 0)
            CVPixelBufferUnlockBaseAddress(pb, [])
            adaptor.append(pb, withPresentationTime: CMTime(value: CMTimeValue(index), timescale: CMTimeScale(fps)))
        }
        video.markAsFinished()
        await writer.finishWriting()
        if writer.status != .completed { throw writer.error ?? CocoaError(.fileWriteUnknown) }

        guard let audio = clip.audio else { return }
        let audioURL = url.deletingPathExtension().appendingPathExtension("audio.m4a")
        try? FileManager.default.removeItem(at: audioURL)
        let total = Int(clip.seconds * audio.rate)
        let offset = Int(audio.offset * audio.rate)
        let format = AVAudioFormat(standardFormatWithSampleRate: audio.rate, channels: 1)!
        let buffer = AVAudioPCMBuffer(pcmFormat: format, frameCapacity: AVAudioFrameCount(total))!
        buffer.frameLength = AVAudioFrameCount(total)
        let channel = buffer.floatChannelData![0]
        for i in 0..<total { channel[i] = 0 }
        for i in 0..<audio.samples.count where offset + i < total { channel[offset + i] = audio.samples[i] }
        do {
            let file = try AVAudioFile(forWriting: audioURL, settings: [
                AVFormatIDKey: kAudioFormatMPEG4AAC, AVSampleRateKey: audio.rate, AVNumberOfChannelsKey: 1, AVEncoderBitRateKey: 64_000,
            ])
            try file.write(from: buffer)
        }
        let composition = AVMutableComposition()
        let videoAsset = AVURLAsset(url: videoURL)
        let audioAsset = AVURLAsset(url: audioURL)
        let videoTrack = try #require(try await videoAsset.loadTracks(withMediaType: .video).first)
        let audioTrack = try #require(try await audioAsset.loadTracks(withMediaType: .audio).first)
        let duration = try await videoAsset.load(.duration)
        try composition.addMutableTrack(withMediaType: .video, preferredTrackID: kCMPersistentTrackID_Invalid)!
            .insertTimeRange(CMTimeRange(start: .zero, duration: duration), of: videoTrack, at: .zero)
        let audioDuration = try await audioAsset.load(.duration)
        try composition.addMutableTrack(withMediaType: .audio, preferredTrackID: kCMPersistentTrackID_Invalid)!
            .insertTimeRange(CMTimeRange(start: .zero, duration: CMTimeMinimum(duration, audioDuration)), of: audioTrack, at: .zero)
        let export = try #require(AVAssetExportSession(asset: composition, presetName: AVAssetExportPresetPassthrough))
        try await export.export(to: url, as: .mp4)
        try? FileManager.default.removeItem(at: videoURL)
        try? FileManager.default.removeItem(at: audioURL)
    }

    enum ClipError: Error { case stalled(String) }

    static func draw(_ u: OrbUniforms, renderer: SamOrbRenderer, to texture: MTLTexture, background: SIMD3<Double>) throws {
        let buffer = try #require(renderer.queue.makeCommandBuffer())
        renderer.encode(u, to: texture, clear: MTLClearColor(red: background.x, green: background.y, blue: background.z, alpha: 1), in: buffer)
        buffer.commit()
        buffer.waitUntilCompleted()
    }

    // MARK: Inputs

    /// A PocketTTS line rendered to memory, or a synthetic syllable envelope without the model.
    static func spokenLine() async -> (samples: [Float], rate: Double, source: String) {
        let text = "Okay, nice. Before you write it, walk me through how you'd handle duplicates in the input."
        let manager = ModelManager()
        if manager.isDownloaded(.pocketTTS) {
            do {
                try await manager.ensure(.pocketTTS)
                let engine = PocketTTSEngine(manager: manager.pocket)
                try await engine.prepare()
                let audio = try await engine.render(text)
                if let trimmed = SpeechTrimmer.speechSpan(audio.samples, sampleRate: audio.sampleRate) {
                    let start = max(0, trimmed.lowerBound - Int(0.03 * audio.sampleRate))
                    return (Array(audio.samples[start...]), audio.sampleRate, "PocketTTS (alba)")
                }
                return (audio.samples, audio.sampleRate, "PocketTTS (alba)")
            } catch {
                print("orb clips: PocketTTS failed (\(error)); using a synthetic envelope")
            }
        }
        let rate = 24_000.0
        let samples = (0..<Int(rate * 4)).map { i -> Float in
            let t = Double(i) / rate
            let syllable = pow(max(0, sin(2 * .pi * 4.2 * t)), 2) * (0.5 + 0.5 * sin(2 * .pi * 0.6 * t))
            return Float(syllable * 0.3 * sin(2 * .pi * 180 * t))
        }
        return (samples, rate, "a synthetic envelope (PocketTTS isn't downloaded)")
    }

    /// Made-up microphone levels shaped like someone talking: syllables in phrases, with gaps.
    static func fakeMicrophone(_ t: Double) -> Double {
        let phrase = max(0, sin(2 * .pi * 0.42 * t + 0.4))
        let syllable = pow(max(0, sin(2 * .pi * 4.6 * t)), 1.5)
        return min(1, 0.15 + 0.7 * phrase * (0.35 + 0.65 * syllable))
    }

    static func median(_ values: [Double]) -> Double {
        let sorted = values.sorted()
        return sorted.isEmpty ? 0 : sorted[sorted.count / 2]
    }

    static func mean(_ values: [Float]) -> Float {
        values.isEmpty ? 0 : values.reduce(0, +) / Float(values.count)
    }
}
