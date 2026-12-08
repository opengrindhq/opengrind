import ArgumentParser
import Foundation
import OpenGrindAudio
import OpenGrindCore

extension BenchCommand {
    /// `opengrind bench pronounce`: how each voice says a line, judged by running it back through
    /// the ears' turn recogniser. The evidence that "Hmm" isn't spoken.
    struct Pronounce: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            commandName: "pronounce",
            abstract: "Render lines with each voice and transcribe them back with Parakeet, to hear how a spelling is said.",
            discussion: """
                Each line goes through the TTS normaliser as an interview line does (not with --raw), is rendered with every \
                voice (several takes: PocketTTS samples), padded with half a second of silence and transcribed \
                by the turn recogniser (Parakeet TDT v2, as the ears re-decode a turn). Prints what it heard \
                and how long the speech lasts. Nothing is played aloud.

                Examples:
                  opengrind bench pronounce --raw --line "Hmm." --line "Mm."
                  opengrind bench pronounce --voice kokoro:af_heart --voice pocket:lumi --save-dir /tmp/hmm
                """)

        @OptionGroup var data: DataOptions

        @Option(help: "A line to render (repeatable).")
        var line: [String] = ["Hmm."]

        @Option(help: "engine:voice to render with (repeatable); defaults to every PocketTTS voice the app offers.")
        var voice: [String] = PocketVoices.all.map { "pocket:\($0.id)" }

        @Flag(help: "Render each line as written, without the TTS normaliser (which leaves \"Hmm\" unsaid).")
        var raw = false

        @Option(help: "Renders per voice and line.")
        var takes = 3

        @Option(help: ArgumentHelp("Write every render here as <voice>-<line>-<take>.wav.", valueName: "dir"))
        var saveDir: String?

        @Option(help: "Write one JSON object per render to this file.")
        var json: String?

        struct Row: Encodable {
            var engine: String
            var voice: String
            var line: String
            var spoken: String
            var take: Int
            var seconds: Double
            var heard: String
        }

        func run() async throws {
            let kit = SpeechKit(paths: data.paths)
            Terminal.info(Terminal.dim("Loading recognisers…"))
            let transcriber = try await kit.manager.makeTurnTranscriber()
            if let saveDir { try FileManager.default.createDirectory(atPath: saveDir, withIntermediateDirectories: true) }
            let normalizer = SpokenTextNormalizer()
            let pad = [Float](repeating: 0, count: 8_000)
            var rows: [Row] = []
            for choice in voice {
                let parts = choice.split(separator: ":", maxSplits: 1).map(String.init)
                guard parts.count == 2, let engineChoice = VoiceEngineChoice(rawValue: parts[0]) else {
                    throw ValidationError("--voice takes engine:voice, e.g. pocket:sola or kokoro:af_heart (got \(choice)).")
                }
                Terminal.info(Terminal.dim("\(choice)…"))
                let tts = try await kit.voice(engineChoice, voice: parts[1])
                for text in line {
                    let spoken = raw ? text : normalizer.normalize(text)
                    guard !spoken.isEmpty else {
                        Terminal.warn("“\(text)” isn't spoken (the normaliser leaves nothing); --raw renders it as written.")
                        continue
                    }
                    for take in 1...max(1, takes) {
                        let rendered = try await tts.render(spoken)
                        let audio = StreamingResampler.resample(rendered.samples, from: rendered.sampleRate, to: 16_000)
                        let span = SpeechTrimmer.speechSpan(audio, sampleRate: 16_000)
                        let heard = try await transcriber.transcribe(pad + audio + pad)
                        rows.append(Row(
                            engine: parts[0], voice: parts[1], line: text, spoken: spoken, take: take,
                            seconds: span.map { Double($0.count) / 16_000 } ?? 0,
                            heard: heard))
                        if let saveDir {
                            let name = "\(parts[1])-\(Self.slug(text))-\(take).wav"
                            try AudioFileReader.write(rendered.samples, sampleRate: rendered.sampleRate,
                                                      to: URL(fileURLWithPath: saveDir).appendingPathComponent(name))
                        }
                    }
                }
            }
            Terminal.say(Terminal.table(["Voice", "Line", "Take", "Speech", "Heard"], rows.map {
                ["\($0.engine):\($0.voice)", $0.line, "\($0.take)", String(format: "%.2f s", $0.seconds),
                 Self.quoted($0.heard)]
            }))
            if let json {
                let encoder = JSONEncoder()
                let lines = try rows.map { String(decoding: try encoder.encode($0), as: UTF8.self) }
                try (lines.joined(separator: "\n") + "\n").write(toFile: json, atomically: true, encoding: .utf8)
            }
        }

        static func quoted(_ text: String) -> String {
            let trimmed = text.trimmingCharacters(in: .whitespacesAndNewlines)
            return trimmed.isEmpty ? "(nothing)" : "“\(trimmed)”"
        }

        /// A file-name-safe form of a line ("Mm-hm." → "mm-hm").
        static func slug(_ text: String) -> String {
            let kept = text.lowercased().map { $0.isLetter || $0.isNumber || $0 == "-" ? $0 : "_" }
            return String(kept).trimmingCharacters(in: CharacterSet(charactersIn: "_"))
        }
    }
}
