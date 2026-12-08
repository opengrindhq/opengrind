import ArgumentParser
import CoreAudio
import Foundation
import OpenGrindAudio
import OpenGrindCore
import Synchronization

/// `opengrind audio-check`: the interview's audio engine (microphone and voice together) through
/// every pairing of the microphones and outputs connected now, switching the system defaults the
/// way a person plugging in a mic or AirPods would. For each pairing it reports whether the
/// microphone kept delivering, whether playback kept moving, and the slowest call into the engine.
/// The original defaults are put back at the end.
struct AudioCheckCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "audio-check",
        abstract: "Run the interview's audio engine through every connected microphone and output pairing, switching devices live.",
        discussion: "Changes the system's default input and output while it runs, and puts them back. Plays a very quiet tone.")

    @Option(help: "Seconds to hold each pairing.")
    var seconds: Double = 4

    @Flag(help: "Check only the level meter's and recorder's microphone.")
    var tapOnly = false

    func run() async throws {
        guard await AudioIO.requestMicrophoneAccess() else {
            throw ValidationError("Microphone access was refused. Allow the terminal in System Settings → Privacy & Security → Microphone.")
        }
        let inputs = AudioDevices.all(scope: kAudioDevicePropertyScopeInput)
        let outputs = AudioDevices.all(scope: kAudioDevicePropertyScopeOutput)
        let originalIn = AudioDevices.defaultDevice(input: true)
        let originalOut = AudioDevices.defaultDevice(input: false)
        Terminal.info("Inputs: \(inputs.map(AudioDevices.name).joined(separator: ", "))")
        Terminal.info("Outputs: \(outputs.map(AudioDevices.name).joined(separator: ", "))")
        defer {
            AudioDevices.setDefault(originalOut, input: false)
            AudioDevices.setDefault(originalIn, input: true)
        }

        var pairs: [(AudioObjectID, AudioObjectID)] = []
        for output in outputs { for input in inputs { pairs.append((input, output)) } }
        if tapOnly {
            if try await checkPlainTap(pairs: pairs) > 0 { throw ExitCode(1) }
            return
        }
        let audio = AudioIO()
        let captured = Mutex(0)
        let problems = Mutex<[String]>([])
        _ = audio.observe { event in
            if case .problem(let message) = event { problems.withLock { $0.append(message) } }
        }
        try audio.start()
        defer { audio.stop() }
        try audio.startCapture { block, _ in captured.withLock { $0 += block.count } }

        // A quiet tone keeps the player busy so a stalled timeline shows.
        let rate = audio.playbackFormat.sampleRate
        let tone = (0..<Int(rate / 10)).map { Float(0.002 * sin(2 * Double.pi * 440 * Double($0) / rate)) }
        let feeder = Task.detached {
            var epoch = audio.playbackEpoch
            var next: Int64 = 0
            while !Task.isCancelled {
                let now = audio.playbackEpoch
                let played = audio.playbackSampleTime ?? 0
                if now != epoch || next < played { epoch = now; next = played + Int64(rate / 20) }
                while next < played + Int64(rate / 2) {
                    audio.schedule(tone, at: next)
                    next += Int64(tone.count)
                }
                try? await Task.sleep(for: .milliseconds(50))
            }
        }
        defer { feeder.cancel() }

        var failures = 0
        for (input, output) in pairs {
            AudioDevices.setDefault(output, input: false)
            AudioDevices.setDefault(input, input: true)
            let label = "\(AudioDevices.name(input)) → \(AudioDevices.name(output))"
            // Let the switch settle, then measure.
            let settle = Date()
            var slowest: TimeInterval = 0
            while Date().timeIntervalSince(settle) < seconds / 2 {
                slowest = max(slowest, Self.timed { _ = audio.playbackEpoch })
                try await Task.sleep(for: .milliseconds(50))
            }
            let capturedBefore = captured.withLock { $0 }
            let playedBefore = audio.playbackSampleTime
            let epochBefore = audio.playbackEpoch
            let start = Date()
            while Date().timeIntervalSince(start) < seconds / 2 {
                slowest = max(slowest, Self.timed { _ = audio.playbackEpoch })
                try await Task.sleep(for: .milliseconds(50))
            }
            let window = Date().timeIntervalSince(start)
            let heard = Double(captured.withLock { $0 } - capturedBefore) / 16_000 / window
            let playedAfter = audio.playbackSampleTime
            let moved = audio.playbackEpoch != epochBefore || (playedAfter ?? 0) > (playedBefore ?? 0)
            let ok = heard > 0.8 && moved && slowest < 1
            if !ok { failures += 1 }
            let line = String(
                format: "%@  %@  mic %.0f%%  playback %@  slowest call %.0f ms  route %@", ok ? "ok  " : "FAIL", label, heard * 100,
                moved ? "moving" : "stuck", slowest * 1000, audio.route.rawValue)
            Terminal.say(line)
        }
        for problem in problems.withLock({ $0 }) { Terminal.info(Terminal.dim("problem reported: \(problem)")) }
        feeder.cancel()
        audio.stop()
        failures += try await checkPlainTap(pairs: pairs)
        if failures > 0 { throw ExitCode(1) }
    }

    /// The level meter's and recorder's microphone (`MicrophoneTap`) through the same switches.
    private func checkPlainTap(pairs: [(AudioObjectID, AudioObjectID)]) async throws -> Int {
        Terminal.info("Level meter and recorder microphone:")
        let heardSeconds = Mutex(0.0)
        let lost = Mutex<String?>(nil)
        let tap = MicrophoneTap()
        let opened = Date()
        try await tap.start(
            onBlock: { block, rate in heardSeconds.withLock { $0 += Double(block.count) / rate } },
            onProblem: { message in lost.withLock { $0 = message } })
        defer { tap.stop() }
        try await Task.sleep(for: .seconds(1))
        Terminal.info(Terminal.dim(String(format: "opened in %.0f ms; %.2f s heard in the first second", Date().timeIntervalSince(opened) * 1000 - 1000, heardSeconds.withLock { $0 })))
        var failures = 0
        for (input, output) in pairs {
            AudioDevices.setDefault(output, input: false)
            AudioDevices.setDefault(input, input: true)
            try await Task.sleep(for: .seconds(seconds / 2))
            let before = heardSeconds.withLock { $0 }
            let start = Date()
            try await Task.sleep(for: .seconds(seconds / 2))
            let heard = (heardSeconds.withLock { $0 } - before) / Date().timeIntervalSince(start)
            let ok = heard > 0.8 && lost.withLock({ $0 }) == nil
            if !ok { failures += 1 }
            Terminal.say(String(
                format: "%@  %@ → %@  mic %.0f%%", ok ? "ok  " : "FAIL", AudioDevices.name(input), AudioDevices.name(output), heard * 100))
        }
        if let message = lost.withLock({ $0 }) { Terminal.info(Terminal.dim("problem reported: \(message)")) }
        return failures
    }

    private static func timed(_ body: () -> Void) -> TimeInterval {
        let start = Date()
        body()
        return Date().timeIntervalSince(start)
    }
}

/// CoreAudio's device list and system defaults, for `audio-check` only.
enum AudioDevices {
    static func all(scope: AudioObjectPropertyScope) -> [AudioObjectID] {
        var address = AudioObjectPropertyAddress(
            mSelector: kAudioHardwarePropertyDevices, mScope: kAudioObjectPropertyScopeGlobal, mElement: kAudioObjectPropertyElementMain)
        var size: UInt32 = 0
        let system = AudioObjectID(kAudioObjectSystemObject)
        guard AudioObjectGetPropertyDataSize(system, &address, 0, nil, &size) == noErr else { return [] }
        var ids = [AudioObjectID](repeating: 0, count: Int(size) / MemoryLayout<AudioObjectID>.size)
        guard AudioObjectGetPropertyData(system, &address, 0, nil, &size, &ids) == noErr else { return [] }
        return ids.filter { hasStreams($0, scope: scope) && !name($0).hasPrefix("CADefaultDeviceAggregate") }
    }

    static func name(_ device: AudioObjectID) -> String {
        var address = AudioObjectPropertyAddress(
            mSelector: kAudioObjectPropertyName, mScope: kAudioObjectPropertyScopeGlobal, mElement: kAudioObjectPropertyElementMain)
        var name: Unmanaged<CFString>?
        var size = UInt32(MemoryLayout<Unmanaged<CFString>?>.size)
        guard AudioObjectGetPropertyData(device, &address, 0, nil, &size, &name) == noErr, let name else { return "device \(device)" }
        return name.takeRetainedValue() as String
    }

    static func defaultDevice(input: Bool) -> AudioObjectID {
        var address = AudioObjectPropertyAddress(
            mSelector: input ? kAudioHardwarePropertyDefaultInputDevice : kAudioHardwarePropertyDefaultOutputDevice,
            mScope: kAudioObjectPropertyScopeGlobal, mElement: kAudioObjectPropertyElementMain)
        var device: AudioObjectID = 0
        var size = UInt32(MemoryLayout<AudioObjectID>.size)
        AudioObjectGetPropertyData(AudioObjectID(kAudioObjectSystemObject), &address, 0, nil, &size, &device)
        return device
    }

    static func setDefault(_ device: AudioObjectID, input: Bool) {
        guard device != 0 else { return }
        var address = AudioObjectPropertyAddress(
            mSelector: input ? kAudioHardwarePropertyDefaultInputDevice : kAudioHardwarePropertyDefaultOutputDevice,
            mScope: kAudioObjectPropertyScopeGlobal, mElement: kAudioObjectPropertyElementMain)
        var value = device
        AudioObjectSetPropertyData(
            AudioObjectID(kAudioObjectSystemObject), &address, 0, nil, UInt32(MemoryLayout<AudioObjectID>.size), &value)
    }

    private static func hasStreams(_ device: AudioObjectID, scope: AudioObjectPropertyScope) -> Bool {
        var address = AudioObjectPropertyAddress(mSelector: kAudioDevicePropertyStreams, mScope: scope, mElement: kAudioObjectPropertyElementMain)
        var size: UInt32 = 0
        return AudioObjectGetPropertyDataSize(device, &address, 0, nil, &size) == noErr && size > 0
    }
}
