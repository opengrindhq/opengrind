import ArgumentParser
import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession

/// `opengrind bench`: each stage of the latency budget (docs/mac/architecture.md) measured on its own,
/// and the whole chain end to end.
struct BenchCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "bench",
        abstract: "Measure latency: text-to-speech, recognition, turn detection, the language models, end to end.",
        discussion: "Nothing here opens the microphone or plays sound; speech is synthesised and fed through the ears from memory.",
        subcommands: [TTS.self, STT.self, Accuracy.self, Turn.self, Noise.self, Pronounce.self, LLM.self, EndToEnd.self])

    /// Sentences shaped like interviewer lines: a short acknowledgement, a question, a longer
    /// explanation with a number, and one with code-ish words.
    static let sentences = [
        "Okay.",
        "What happens if the array is empty?",
        "Take your time, and walk me through how you would handle a target of ten to the ninth.",
        "So you would keep a running minimum and compare each price against it as you go.",
    ]

    // MARK: - tts

    struct TTS: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            commandName: "tts", abstract: "Time to first audio and real-time factor for each TTS engine.")

        @OptionGroup var data: DataOptions

        @Option(parsing: .upToNextOption, help: "Engines to measure: pocket kokoro system phonon.")
        var engines: [VoiceEngineChoice] = [.pocket, .kokoro, .system]

        @Option(help: "A sentence to time (repeatable); defaults to four interviewer-like lines.")
        var sentence: [String] = []

        func run() async throws {
            let kit = SpeechKit(paths: data.paths)
            let sentences = sentence.isEmpty ? BenchCommand.sentences : sentence
            var rows: [[String]] = []
            for choice in engines {
                do {
                    let engine = try await kit.voice(choice, voice: nil)
                    let results = try await AudioBench.tts(engine, sentences: sentences)
                    let first = results.map(\.firstAudio), audible = results.map(\.firstAudible), rtf = results.map(\.realTimeFactor)
                    rows.append([
                        "\(engine.engineID)/\(engine.voiceID)", Self.range(first.map { $0 * 1000 }, "ms"),
                        Self.range(audible.map { $0 * 1000 }, "ms"), Self.range(rtf, "×", decimals: 1),
                        String(format: "%.1f s", results.map(\.audioDuration).reduce(0, +)),
                    ])
                } catch {
                    rows.append([choice.rawValue, "failed: \(describe(error))", "", "", ""])
                }
            }
            Terminal.say(Terminal.table(["Engine", "First audio", "First audible", "Real-time factor", "Audio"], rows))
        }

        static func range(_ values: [Double], _ unit: String, decimals: Int = 0) -> String {
            guard let low = values.min(), let high = values.max() else { return "—" }
            let format = "%.\(decimals)f"
            return "\(String(format: format, low))–\(String(format: format, high)) \(unit)"
        }
    }

    // MARK: - stt

    struct STT: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            commandName: "stt", abstract: "Streaming and batch recognition speed and word error rate.",
            discussion: "Uses --file (with --reference for WER), or synthesises the bench sentences with PocketTTS at temperature 0.")

        @OptionGroup var data: DataOptions

        @Option(help: ArgumentHelp("An audio file to recognise (any format AVFoundation reads).", valueName: "file"))
        var file: String?

        @Option(help: "What the file says, for the word error rate.")
        var reference: String?

        @Option(help: "Seconds per streaming chunk (0.16 is the app's setting).")
        var chunk: Double = 0.16

        func run() async throws {
            let kit = SpeechKit(paths: data.paths)
            var samples: [([Float], String?)] = []
            if let file {
                samples = [(try AudioFileReader.readMono(URL(fileURLWithPath: file), sampleRate: 16_000), reference)]
            } else {
                let voice = try await kit.voice(.pocket, voice: "alba", temperature: 0)
                let text = BenchCommand.sentences.joined(separator: " ")
                let audio = try await voice.render(text)
                let once = StreamingResampler.resample(audio.samples, from: audio.sampleRate, to: 16_000)
                samples = [(once, text), (once + once + once, ([String](repeating: text, count: 3)).joined(separator: " "))]
            }
            Terminal.info(Terminal.dim("Loading recognisers…"))
            let streaming = kit.manager.isDownloaded(.streamingASR) ? try await kit.manager.makeStreamingTranscriber() : nil
            let batch = kit.manager.isDownloaded(.batchASR) ? try await kit.manager.makeTurnTranscriber() : nil
            var rows: [[String]] = []
            for (audio, reference) in samples {
                let r = try await AudioBench.recognition(
                    audio: audio, reference: reference, streaming: streaming, batch: batch, chunkSeconds: chunk)
                rows.append([
                    String(format: "%.1f s", r.audioDuration),
                    Terminal.ms(Stats.median(r.streamingChunkTimes)) + " / " + Terminal.ms(r.streamingChunkTimes.max()),
                    r.streamingWER.map { String(format: "%.3f", $0) } ?? "—",
                    Terminal.ms(r.batchTime),
                    r.batchWER.map { String(format: "%.3f", $0) } ?? "—",
                ])
                if reference == nil {
                    Terminal.say("streaming: \(r.streamingText ?? "—")\nbatch: \(r.batchText ?? "—")")
                }
            }
            Terminal.say(Terminal.table(
                ["Audio", "Streaming chunk (median / max)", "Streaming WER", "Batch re-decode", "Batch WER"], rows))
        }
    }

    // MARK: - turn

    struct Turn: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            commandName: "turn",
            abstract: "The ears in real time: onset → speech started, end of speech → pause, pause → turn score and transcript.",
            discussion: """
                Synthesises each utterance (PocketTTS, temperature 0), feeds it through FileSpeechInput at \
                wall-clock pace with the live microphone's concurrent analysis, and times every event \
                against where the speech really starts and stops in the audio. Also times Smart Turn alone \
                on the whole utterance and on its first 45% (a cut-off sentence should score low).
                """)

        @OptionGroup var data: DataOptions

        @Option(help: "An utterance to measure (repeatable).")
        var utterance: [String] = []

        func run() async throws {
            let kit = SpeechKit(paths: data.paths)
            let utterances = utterance.isEmpty
                ? ["Can I assume the input fits in memory?", "I think I would use a hash map and store the complement of each number as I go."]
                : utterance
            Terminal.info(Terminal.dim("Loading models and the voice…"))
            let voice = try await kit.voice(.pocket, voice: "alba", temperature: 0)
            let models = try await kit.speechModels()
            let detector = try? await kit.manager.smartTurn()

            var turnRows: [[String]] = []
            var earRows: [[String]] = []
            for text in utterances {
                let rendered = try await voice.render(text)
                let audio = StreamingResampler.resample(rendered.samples, from: rendered.sampleRate, to: 16_000)
                guard let span = SpeechTrimmer.speechSpan(audio, sampleRate: 16_000) else { continue }
                if let detector {
                    let whole = try await AudioBench.smartTurn(detector, audio: Array(audio[..<span.upperBound]) + Self.silence(0.2))
                    let cut = try await AudioBench.smartTurn(
                        detector, audio: Array(audio[..<(span.lowerBound + (span.count * 45) / 100)]) + Self.silence(0.2))
                    turnRows.append([Self.short(text), String(format: "%.3f", whole.probability), String(format: "%.3f", cut.probability),
                                     Terminal.ms(whole.medianTotal)])
                }

                let clock = SystemClock()
                let ears = FileSpeechInput(models: models, configuration: SpeechInputConfiguration(), pace: .realTime, clock: clock)
                let log = EventTimes()
                let reader = Task { for await event in ears.events { log.add(event, at: clock.now) } }
                try await ears.start()
                await ears.injectSilence(seconds: 0.5)
                // The feeder runs in real time from now; the speech starts after the silence.
                let injectedAt = clock.now
                await ears.inject(samples: audio)
                await ears.injectSilence(seconds: 2.0)
                try await Task.sleep(for: .seconds(0.5 + Double(audio.count) / 16_000 + 2.2))
                await ears.stop()
                reader.cancel()
                let onset = injectedAt + 0.5 + Double(span.lowerBound) / 16_000
                let end = injectedAt + 0.5 + Double(span.upperBound) / 16_000
                let started = log.first { if case .speechStarted = $0 { true } else { false } }
                let paused = log.last { if case .paused = $0 { true } else { false } }
                let afterPause = { (match: (SpeechInputEvent) -> Bool) -> TimeInterval? in
                    guard let paused else { return nil }
                    return log.first(after: paused, where: match).map { $0 - paused }
                }
                earRows.append([
                    Self.short(text),
                    Terminal.ms(started.map { $0 - onset }),
                    Terminal.ms(paused.map { $0 - end }),
                    Terminal.ms(afterPause { if case .turnScore = $0 { true } else { false } }),
                    Terminal.ms(afterPause { if case .transcript = $0 { true } else { false } }),
                    log.lastTranscript ?? "—",
                ])
            }
            if !turnRows.isEmpty {
                Terminal.say(Terminal.table(["Utterance", "Smart Turn, whole", "first 45%", "time (median)"], turnRows))
                Terminal.say("")
            }
            Terminal.say(Terminal.table(
                ["Utterance", "onset → started", "end → paused", "paused → score", "paused → transcript", "Transcript"], earRows))
        }

        static func silence(_ seconds: Double) -> [Float] { [Float](repeating: 0, count: Int(seconds * 16_000)) }
        static func short(_ text: String) -> String { text.count > 40 ? String(text.prefix(37)) + "…" : text }
    }

    // MARK: - llm

    struct LLM: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            commandName: "llm",
            abstract: "Time to first token for the talker (or thinker) with the real prompt.",
            discussion: """
                Sends real talker requests (the frozen system prompt with a dossier, a growing conversation \
                of clarifying questions, the turn-scoped state) to the configured provider and prints first \
                byte, first token, total and output speed per call. The first call includes cache writes \
                (Claude) or the prefill of the whole prompt (local).

                Examples:
                  opengrind bench llm --problem coin-change
                  opengrind bench llm --dossier d.json --provider local --local-url http://127.0.0.1:8091/v1 --local-model mlx-community/Qwen3-4B-Instruct-2507-4bit
                  opengrind bench llm --role thinker --calls 3
                """)

        @OptionGroup var data: DataOptions
        @OptionGroup var providers: ProviderOptions

        @Option(help: "A library problem for the prompt (id).")
        var problem: String?

        @Option(help: ArgumentHelp("A dossier file for the prompt.", valueName: "path"))
        var dossier: String?

        @Option(help: "talker or thinker.")
        var role: ModelRole = .talker

        @Option(help: "How many calls.")
        var calls = 5

        func validate() throws {
            if role != .talker && role != .thinker { throw ValidationError("--role is talker or thinker.") }
        }

        func run() async throws {
            let dossier = try await ProblemLocator.dossier(problem: problem, dossierPath: self.dossier, data: data)
            var settings = data.loadSettings()
            try providers.apply(to: &settings)
            let activity = ModelActivity()
            let (models, raw) = try providers.makeModels(settings: settings, keys: CLIKeys.store(), activity: activity)
            let engineSettings = settings.engineSettings()
            let config = InterviewConfig(dossier: dossier, mode: .voice)
            if raw.talkerWarmsUp, role == .talker {
                if let trip = await raw.warmUp() { Terminal.info(Terminal.dim("connection warm-up \(Terminal.ms(trip))")) }
            }
            let questions = dossier.clarifications.map(\.question) + ["Okay, I think I'd start with a brute force.", "Does that make sense?"]
            var rows: [[String]] = []
            switch role {
            case .talker:
                let prompt = try TalkerPrompt(config: config)
                var conversation = TalkerConversation()
                conversation.add("[the candidate joins the call]")
                conversation.commit(conversation.prepare(state: "Clock: 45:00 left. Phase: intro."), interviewerSaid: "Hi, I'm Sam. Let's get started.")
                for index in 0..<calls {
                    conversation.add(questions[index % questions.count])
                    let turn = conversation.prepare(state: "Clock: \(44 - index):00 left. Phase: clarify, \(index):00 of its 4:00 used.")
                    let request = prompt.request(
                        messages: turn.messages, model: engineSettings.talkerModel, maxTokens: engineSettings.talkerMaxTokens,
                        effort: engineSettings.talkerEffort, thinking: engineSettings.talkerThinking)
                    let completion = try await models.talker.complete(request)
                    conversation.commit(turn, interviewerSaid: completion.text)
                    rows.append(Self.row(index, activity.calls.last, completion))
                }
            default:
                var session = try ThinkerSession(config: config)
                for index in 0..<calls {
                    let update = ThinkerUpdate(
                        reasons: [.candidateTurn], elapsed: Double(60 * (index + 1)), totalDuration: 2700, phase: .clarify,
                        phaseElapsed: Double(60 * index), phaseBudget: 240, hintLevelGiven: 0,
                        newTranscript: [TranscriptEntry(speaker: .candidate, text: questions[index % questions.count], start: Double(60 * index))],
                        code: nil, language: .python)
                    let request = session.request(
                        for: update, model: engineSettings.thinkerModel, maxTokens: engineSettings.thinkerMaxTokens,
                        effort: engineSettings.thinkerEffort, thinking: engineSettings.thinkerThinking)
                    let completion = try await models.thinker.complete(request)
                    var row = Self.row(index, activity.calls.last, completion)
                    do {
                        _ = try session.record(completion)
                        row.append("notebook ok")
                    } catch {
                        row.append("notebook unreadable: \(describe(error))")
                    }
                    rows.append(row)
                }
            }
            Terminal.say(Terminal.table(
                ["#", "First byte", "First token", "Total", "Out tokens", "Tokens/s", "Cache read", "Reply"] + (role == .thinker ? ["Notebook"] : []), rows))
            let done = activity.calls.filter { $0.outcome == .completed }
            Terminal.say("median first token \(Terminal.ms(Stats.median(done.compactMap(\.firstToken)))), "
                + "median total \(Terminal.ms(Stats.median(done.compactMap(\.total))))")
        }

        static func row(_ index: Int, _ call: ModelActivity.Call?, _ completion: ChatCompletion) -> [String] {
            let out = completion.usage.outputTokens
            let generating = (call?.total ?? 0) - (call?.firstToken ?? 0)
            return [
                "\(index + 1)", Terminal.ms(call?.firstByte), Terminal.ms(call?.firstToken), Terminal.ms(call?.total), "\(out)",
                generating > 0 && out > 0 ? String(format: "%.0f", Double(out) / generating) : "—",
                "\(completion.usage.cacheReadTokens)",
                String(completion.text.replacingOccurrences(of: "\n", with: " ").prefix(60)),
            ]
        }
    }

    // MARK: - e2e

    struct EndToEnd: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            commandName: "e2e",
            abstract: "End-to-end reply latency: synthesised candidate speech → ears → engine → talker → TTS → first audio.",
            discussion: """
                Runs the real engine with the real ears and mouth on an offline audio engine (no devices), \
                asks the dossier's clarifying questions out loud after the intro, and prints the engine's own \
                per-turn latency waterfall (TurnLatency), the same numbers an interview logs.
                """)

        @OptionGroup var data: DataOptions
        @OptionGroup var providers: ProviderOptions

        @Option(help: "A library problem (id).")
        var problem: String?

        @Option(help: ArgumentHelp("A dossier file.", valueName: "path"))
        var dossier: String?

        @Option(help: "How many questions to ask.")
        var turns = 4

        @Flag(name: .customLong("no-thinker"), help: "Run without the thinker, so only the talker uses the model server.")
        var noThinker = false

        @Option(help: ArgumentHelp("Keep events.jsonl and conversation.wav here.", valueName: "dir"))
        var out: String?

        func run() async throws {
            let dossier = try await ProblemLocator.dossier(problem: problem, dossierPath: self.dossier, data: data)
            var settings = data.loadSettings()
            try providers.apply(to: &settings)
            let activity = ModelActivity()
            let (models, raw) = try providers.makeModels(settings: settings, keys: CLIKeys.store(), activity: activity)
            let config = InterviewConfig(dossier: dossier, mode: .voice)
            if raw.talkerWarmsUp {
                _ = await raw.warmUp()
                _ = try? await raw.primeTalkerCache(config: config, settings: settings.engineSettings())
            }
            let clock = SystemClock()
            let rig = try await AudioRig.make(paths: data.paths, voice: settings.voice, candidateVoice: "michael", clock: clock)
            let outURL = out.map { URL(fileURLWithPath: $0, isDirectory: true) }
            if let outURL { try FileManager.default.createDirectory(at: outURL, withIntermediateDirectories: true) }
            let sink = try SimulationSink(fileURL: outURL?.appending(path: "events.jsonl"))
            var engineSettings = settings.engineSettings()
            engineSettings.outputRoute = .headphones
            if noThinker { engineSettings.thinkerSchedule.enabled = false }
            let engine = try InterviewEngine(
                config: config,
                dependencies: EngineDependencies(
                    talker: models.talker, thinker: models.thinker, speechInput: rig.ears, speechOutput: rig.mouth,
                    codeRunner: nil, clock: clock, eventSink: sink),
                settings: engineSettings,
                starterCode: LocalCodeRunner.starterCode(for: dossier, language: config.language))
            let drain = Task { for await _ in engine.snapshots {} }
            rig.start()
            await engine.start()
            Terminal.info(Terminal.dim("Waiting for the intro…"))
            await Self.waitForLine(after: 0, sink: sink, clock: clock, timeout: 120)
            let questions = dossier.clarifications.map(\.question)
            for index in 0..<min(turns, max(questions.count, 1)) {
                let question = questions.isEmpty ? "Can I assume the input fits in memory?" : questions[index]
                Terminal.info("asking: \(question)")
                let before = sink.counters.linesFinished
                _ = await rig.speak(question, stopIf: { false })
                await Self.waitForLine(after: before, sink: sink, clock: clock, timeout: 60)
                try await Task.sleep(for: .seconds(1))
            }
            await engine.end(reason: .userEnded)
            drain.cancel()
            rig.stop(writingTo: outURL)
            sink.close()

            let replies = sink.events.compactMap { event -> TurnLatency? in
                guard case .latency(let turn) = event.kind, turn.trigger == "candidateTurn" else { return nil }
                return turn
            }
            var rows: [[String]] = []
            for (index, turn) in replies.enumerated() {
                rows.append(["\(index + 1)"] + turn.stages.map { "\($0.name) \(Terminal.ms($0.seconds))" } + ["total \(Terminal.ms(turn.total))"])
            }
            Terminal.say(rows.map { $0.joined(separator: "  ") }.joined(separator: "\n"))
            let summary = LatencySummary(turns: replies)
            Terminal.say("")
            Terminal.say("median total \(Terminal.ms(summary.medianTotal)), p90 \(Terminal.ms(summary.p90Total)), "
                + "median request → first token \(Terminal.ms(summary.medianTimeToFirstToken)) over \(summary.measuredTurns) replies")
            Terminal.say(summary.stages.map { "\($0.name) \(Terminal.ms($0.median))" }.joined(separator: " · "))
        }

        static func waitForLine(after count: Int, sink: SimulationSink, clock: SystemClock, timeout: TimeInterval) async {
            let deadline = clock.now + timeout
            while clock.now < deadline, sink.counters.linesFinished <= count {
                try? await Task.sleep(for: .milliseconds(50))
            }
        }
    }
}

/// Event arrival times for `bench turn`.
final class EventTimes: @unchecked Sendable {
    private var events: [(SpeechInputEvent, TimeInterval)] = []
    private let lock = NSLock()

    func add(_ event: SpeechInputEvent, at time: TimeInterval) {
        lock.withLock { events.append((event, time)) }
    }

    func first(where match: (SpeechInputEvent) -> Bool) -> TimeInterval? {
        lock.withLock { events.first { match($0.0) }?.1 }
    }

    func last(where match: (SpeechInputEvent) -> Bool) -> TimeInterval? {
        lock.withLock { events.last { match($0.0) }?.1 }
    }

    func first(after time: TimeInterval, where match: (SpeechInputEvent) -> Bool) -> TimeInterval? {
        lock.withLock { events.first { $0.1 >= time && match($0.0) }?.1 }
    }

    var lastTranscript: String? {
        lock.withLock {
            events.last { if case .transcript = $0.0 { true } else { false } }.flatMap { if case .transcript(let t, _, _) = $0.0 { t } else { nil } }
        }
    }
}

extension ModelRole: ExpressibleByArgument {}
