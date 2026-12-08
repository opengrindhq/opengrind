import ArgumentParser
import FluidAudio
import Foundation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession

extension BenchCommand {
    /// `opengrind bench accuracy`: word error rate, key-term accuracy and re-decode latency of
    /// each recogniser on interview speech rendered from tools/stt-bench/utterances.json.
    struct Accuracy: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            commandName: "accuracy",
            abstract: "Recognition accuracy on interview speech: word error rate, key terms, latency.",
            discussion: """
                Reads tools/stt-bench/utterances.json and the audio render.py made from it \
                (audio/<voice>/<id>.wav), runs every engine on every voice, and prints corpus WER \
                (all lines, and the conversation lines alone), the share of key terms that came out \
                right, and decode time per utterance and per 5 s turn. Files only: the microphone \
                is never opened.

                Engines: tdt-v3, tdt-v2, tdt-ultra, tdt-bark3 (Parakeet TDT versions); add +ctc for \
                CTC vocabulary boosting. apple-speech and apple-dictation (SpeechAnalyzer), with \
                -us or -in for the locale, and +ctx for contextual strings.

                Examples:
                  opengrind bench accuracy --engines tdt-v3 tdt-v2 tdt-v3+ctc
                  opengrind bench accuracy --voices rishi aman --engines apple-speech-in+ctx --misses
                  opengrind bench accuracy --render pocket-alba
                """)

        @OptionGroup var data: DataOptions

        @Option(help: ArgumentHelp("The corpus directory.", valueName: "dir"))
        var corpus = "tools/stt-bench"

        @Option(parsing: .upToNextOption, help: "Voices (folders under audio/); all of them by default.")
        var voices: [String] = []

        @Option(parsing: .upToNextOption, help: "Engines to compare.")
        var engines: [String] = ["tdt-v3"]

        @Option(parsing: .upToNextOption, help: "Only these kinds: complexity technique identifier numbers conversation.")
        var kinds: [String] = []

        @Option(help: "Which vocabulary the boosted engines get: all, dossier (dossier and code, as before), general, dictionary (--dictionary alone), none.")
        var vocabulary = "all"

        @Option(help: "A user dictionary to send first, comma-separated (\"Dijkstra,functools\").")
        var dictionary: String?

        @Option(help: "Most terms a boosted engine keeps.")
        var terms: Int?

        @Option(help: "CTC context-biasing weight (FluidAudio's size-aware default when unset).")
        var cbw: Float?

        @Option(name: .customLong("min-similarity"), help: "CTC minimum string similarity (size-aware default when unset).")
        var minSimilarity: Float?

        @Flag(help: "Turn FluidAudio's acoustic spotter rescue on.")
        var rescue = false

        @Flag(name: .customLong("no-aliases"), help: "Don't add known mishearings as aliases.")
        var noAliases = false

        @Flag(help: "Run the CTC pass after the TDT decode instead of alongside it.")
        var serial = false

        @Flag(name: .customLong("no-preflight"), help: "Run the CTC pass even when no word is near a term.")
        var noPreflight = false

        @Flag(help: "Print every utterance whose key terms didn't all come out right.")
        var misses = false

        @Flag(help: "Score what the engine passes on: big-O phrases rewritten as notation (ComplexityPhrases), read against each line's `after`.")
        var rewrite = false

        @Option(help: ArgumentHelp("Write every transcript as JSON lines here.", valueName: "file"))
        var out: String?

        @Option(help: ArgumentHelp("Render the corpus with a PocketTTS voice (pocket-<name>) and stop.", valueName: "voice"))
        var render: String?

        @Flag(help: "With --render, replace files that exist.")
        var force = false

        func run() async throws {
            SpeechKit.quietFluidAudio()
            let root = URL(fileURLWithPath: (corpus as NSString).expandingTildeInPath, isDirectory: true)
            let utterances = try Corpus.load(root.appending(path: "utterances.json"))
                .filter { kinds.isEmpty || kinds.contains($0.kind) }
            if let render {
                try await renderPocket(render, utterances: utterances, root: root)
                return
            }
            let audioRoot = root.appending(path: "audio", directoryHint: .isDirectory)
            let voiceNames = voices.isEmpty
                ? ((try? FileManager.default.contentsOfDirectory(atPath: audioRoot.path)) ?? []).filter { !$0.hasPrefix(".") }.sorted()
                : voices
            guard !voiceNames.isEmpty else {
                throw ValidationError("No audio under \(audioRoot.path). Run python3 tools/stt-bench/render.py first.")
            }
            let vocabularies = try await problemVocabularies(for: utterances)
            let sink = try out.map { path -> FileHandle in
                FileManager.default.createFile(atPath: path, contents: nil)
                return try FileHandle(forWritingTo: URL(fileURLWithPath: path))
            }
            defer { try? sink?.close() }

            var rows: [[String]] = []
            var summary: [[String]] = []
            for spec in engines {
                Terminal.info(Terminal.dim("Loading \(spec)…"))
                let engine: BenchEngine
                do {
                    engine = try await BenchEngine.make(spec, boost: boostSettings())
                } catch {
                    rows.append([spec, "failed to load: \(describe(error))"])
                    continue
                }
                // Warm-up: CoreML specialises on first use.
                _ = try? await engine.transcriber.transcribe([Float](repeating: 0, count: 16_000))
                var total = Score()
                var latency5s: [Double] = []
                for voice in voiceNames {
                    var score = Score()
                    var turnAudio: [Float] = []
                    for (problem, group) in Dictionary(grouping: utterances, by: \.problem).sorted(by: { $0.key < $1.key }) {
                        await engine.transcriber.setVocabulary(engine.usesVocabulary ? vocabularies[problem] ?? [] : [])
                        for utterance in group.sorted(by: { $0.id < $1.id }) {
                            let file = audioRoot.appending(path: "\(voice)/\(utterance.id).wav")
                            guard FileManager.default.fileExists(atPath: file.path) else { continue }
                            let audio = try AudioFileReader.readMono(file, sampleRate: 16_000)
                            let start = DispatchTime.now().uptimeNanoseconds
                            let hypothesis: String
                            do {
                                let heard = try await engine.transcriber.transcribe(audio)
                                hypothesis = rewrite ? ComplexityPhrases.rewrite(heard, after: utterance.after) : heard
                            } catch {
                                Terminal.warn("\(spec) \(voice) \(utterance.id): \(describe(error))")
                                continue
                            }
                            let seconds = Double(DispatchTime.now().uptimeNanoseconds - start) / 1e9
                            let result = score.add(utterance, hypothesis: hypothesis, seconds: seconds, audioSeconds: Double(audio.count) / 16_000)
                            if misses, result.missed.isEmpty == false {
                                Terminal.say("\(spec) \(voice) \(utterance.id) missed \(result.missed.joined(separator: ", "))\n    said:  \(utterance.text)\n    heard: \(hypothesis)")
                            }
                            if let sink {
                                let report = await engine.boostReport()
                                var line: [String: Any] = [
                                    "engine": spec, "voice": voice, "id": utterance.id, "kind": utterance.kind, "text": utterance.text,
                                    "heard": hypothesis, "edits": result.edits, "words": result.words, "missed": result.missed,
                                    "ms": Int(seconds * 1000), "audio": Double(audio.count) / 16_000,
                                ]
                                if let report {
                                    line["decoded"] = report.decoded
                                    line["rescored"] = report.rescored
                                    line["replacements"] = report.replacements
                                }
                                if let data = try? JSONSerialization.data(withJSONObject: line, options: [.sortedKeys]) {
                                    sink.write(data + Data("\n".utf8))
                                }
                            }
                            // 5 s turns for timing: consecutive utterances joined.
                            turnAudio += audio
                            if turnAudio.count >= 80_000, latency5s.count < 30 {
                                let turn = Array(turnAudio.prefix(80_000))
                                let t0 = DispatchTime.now().uptimeNanoseconds
                                _ = try? await engine.transcriber.transcribe(turn)
                                latency5s.append(Double(DispatchTime.now().uptimeNanoseconds - t0) / 1e9)
                                turnAudio = []
                            }
                        }
                    }
                    rows.append([spec, voice] + score.columns)
                    total.merge(score)
                }
                summary.append([spec] + total.columns + [Terminal.ms(Stats.median(latency5s))])
                await engine.close()
            }
            Terminal.say(Terminal.table(["Engine", "Voice"] + Score.header, rows))
            Terminal.say("")
            Terminal.say(Terminal.table(["Engine (all voices)"] + Score.header + ["5 s turn"], summary))
        }

        func boostSettings() -> VocabularyBoost {
            var boost = VocabularyBoost()
            if let terms { boost.maximumTerms = terms }
            boost.cbw = cbw
            boost.minSimilarity = minSimilarity
            boost.spotterRescue = rescue
            boost.mishearingAliases = !noAliases
            boost.concurrent = !serial
            boost.skipWithoutCandidates = !noPreflight
            return boost
        }

        /// Per problem, the terms a session would send at the start of coding: the dictionary
        /// (empty here), the dossier's vocabulary, the general list and the identifiers of the
        /// starter code plus the optimal reference solution.
        func problemVocabularies(for utterances: [Corpus.Utterance]) async throws -> [String: [String]] {
            let catalog = data.catalog()
            var out: [String: [String]] = [:]
            for problem in Set(utterances.map(\.problem)) {
                let dossier = try await data.dossier(id: problem, in: catalog)
                let solution = dossier.solutionLadder.last(where: \.optimal) ?? dossier.solutionLadder.last
                let code = LocalCodeRunner.starterCode(for: dossier, language: .python) + "\n" + (solution?.referencePython ?? "")
                let identifiers = InterviewEngine.identifiers(in: code, limit: 60)
                let words = SpeechVocabulary.parseDictionary(dictionary ?? "")
                switch vocabulary {
                case "none": out[problem] = []
                case "general": out[problem] = SpeechVocabulary.general
                case "dictionary": out[problem] = words
                case "dossier": out[problem] = Array(NSOrderedSet(array: words + dossier.vocabulary + identifiers)) as? [String] ?? []
                default: out[problem] = SpeechVocabulary.terms(dictionary: words, dossier: dossier.vocabulary, identifiers: identifiers)
                }
            }
            return out
        }

        func renderPocket(_ voice: String, utterances: [Corpus.Utterance], root: URL) async throws {
            guard voice.hasPrefix("pocket-") else { throw ValidationError("--render takes pocket-<voice>, e.g. pocket-alba.") }
            let name = String(voice.dropFirst("pocket-".count))
            let tts = try await SpeechKit(paths: data.paths).voice(.pocket, voice: name, temperature: 0)
            let directory = root.appending(path: "audio/\(voice)", directoryHint: .isDirectory)
            try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
            var rendered = 0
            for utterance in utterances {
                let file = directory.appending(path: "\(utterance.id).wav")
                if FileManager.default.fileExists(atPath: file.path), !force { continue }
                let audio = try await tts.render(utterance.tts ?? utterance.text)
                let samples = StreamingResampler.resample(audio.samples, from: audio.sampleRate, to: 16_000)
                try AudioFileReader.write(samples, sampleRate: 16_000, to: file)
                rendered += 1
            }
            Terminal.say("\(voice): rendered \(rendered), \(utterances.count - rendered) already there")
        }
    }
}

/// tools/stt-bench/utterances.json.
enum Corpus {
    struct Utterance: Decodable {
        var id: String
        var problem: String
        var kind: String
        var text: String
        var tts: String?
        /// The interviewer's line before it, which `--rewrite` reads it against.
        var after: String?
        var terms: [String]
    }

    private struct File: Decodable { var utterances: [Utterance] }

    static func load(_ url: URL) throws -> [Utterance] {
        try JSONDecoder().decode(File.self, from: Data(contentsOf: url)).utterances
    }
}

/// Totals for one engine on one voice (or all of them).
struct Score {
    var edits = 0
    var words = 0
    var conversationEdits = 0
    var conversationWords = 0
    var termsHit = 0
    var termsTotal = 0
    var seconds: [Double] = []
    var audioSeconds: [Double] = []

    struct Line {
        var edits: Int
        var words: Int
        var missed: [String]
    }

    mutating func add(_ utterance: Corpus.Utterance, hypothesis: String, seconds: Double, audioSeconds: Double) -> Line {
        let reference = TranscriptScoring.words(utterance.text)
        let heard = TranscriptScoring.words(hypothesis)
        let distance = TranscriptScoring.editDistance(reference: reference, hypothesis: heard)
        edits += distance
        words += reference.count
        if utterance.kind == "conversation" {
            conversationEdits += distance
            conversationWords += reference.count
        }
        let missed = utterance.terms.filter { !TranscriptScoring.contains(term: $0, in: heard) }
        termsHit += utterance.terms.count - missed.count
        termsTotal += utterance.terms.count
        self.seconds.append(seconds)
        self.audioSeconds.append(audioSeconds)
        return Line(edits: distance, words: reference.count, missed: missed)
    }

    mutating func merge(_ other: Score) {
        edits += other.edits; words += other.words
        conversationEdits += other.conversationEdits; conversationWords += other.conversationWords
        termsHit += other.termsHit; termsTotal += other.termsTotal
        seconds += other.seconds; audioSeconds += other.audioSeconds
    }

    static let header = ["WER", "WER (conversation)", "Key terms", "Decode (median / p90)", "Audio (median)"]

    var columns: [String] {
        [
            percent(edits, words), percent(conversationEdits, conversationWords),
            "\(percent(termsHit, termsTotal)) (\(termsHit)/\(termsTotal))",
            "\(Terminal.ms(Stats.median(seconds))) / \(Terminal.ms(Stats.percentile(seconds, 0.9)))",
            String(format: "%.1f s", Stats.median(audioSeconds) ?? 0),
        ]
    }

    private func percent(_ part: Int, _ whole: Int) -> String {
        whole == 0 ? "—" : String(format: "%.1f%%", 100 * Double(part) / Double(whole))
    }
}

/// Nemotron streaming used as a turn recogniser for the bench: the whole turn is streamed
/// through at once and finished, so its time is an upper bound on what a live stream would leave
/// after the last word.
actor NemotronTurnTranscriber: TurnTranscriber {
    private let manager: StreamingNemotronMultilingualAsrManager
    private let biased: Bool

    init(manager: StreamingNemotronMultilingualAsrManager, biased: Bool) {
        self.manager = manager
        self.biased = biased
    }

    func transcribe(_ samples: [Float]) async throws -> String {
        await manager.reset()
        _ = try await manager.process(samples: samples)
        return try await manager.finish().trimmingCharacters(in: .whitespaces)
    }

    func setVocabulary(_ terms: [String]) async {
        guard biased else { return }
        // Aliases would be boosted and emitted as written, so only the spoken form goes in.
        let prepared = VocabularyTerms.prepare(terms).map { CustomVocabularyTerm(text: VocabularyTerms.spokenForm(of: $0)) }
        await manager.setCustomVocabulary(prepared)
    }
}

/// One recogniser under test.
struct BenchEngine {
    var transcriber: any TurnTranscriber
    /// Whether the engine is given the problem's vocabulary.
    var usesVocabulary: Bool

    static func make(_ spec: String, boost: VocabularyBoost) async throws -> BenchEngine {
        let parts = spec.split(separator: "+").map(String.init)
        let base = parts[0]
        let modifiers = Set(parts.dropFirst())
        if base.hasPrefix("tdt-") {
            let version: AsrModelVersion
            switch base.dropFirst(4) {
            case "v3": version = .v3
            case "v2": version = .v2
            case "ultra": version = .ultra
            case "bark3": version = .bark3
            case "bark3clean": version = .bark3Clean
            case "phonon2": version = .phonon2
            default: throw ValidationError("Unknown TDT version in \(spec).")
            }
            let models = try await AsrModels.downloadAndLoad(version: version)
            if modifiers.contains("ctc") {
                let ctc = try await CtcModels.downloadAndLoad(variant: .ctc110m)
                return BenchEngine(transcriber: ParakeetTDTTranscriber(models: models, ctcModels: ctc, boost: boost), usesVocabulary: true)
            }
            return BenchEngine(transcriber: ParakeetTDTTranscriber(models: models), usesVocabulary: false)
        }
        if base.hasPrefix("apple-") {
            let pieces = base.split(separator: "-").map(String.init)
            guard pieces.count == 3, let module = AppleSpeechTranscriber.Module(rawValue: pieces[1]) else {
                throw ValidationError("Apple engines are apple-speech-us, apple-dictation-in, …")
            }
            let wanted = Locale(identifier: pieces[2] == "in" ? "en-IN" : pieces[2] == "gb" ? "en-GB" : "en-US")
            guard let locale = try await AppleSpeechTranscriber.prepare(locale: wanted, module: module) else {
                throw ValidationError("\(wanted.identifier) isn't supported by \(module.rawValue).")
            }
            let usesContext = modifiers.contains("ctx")
            return BenchEngine(
                transcriber: AppleSpeechTranscriber(locale: locale, module: module, usesContext: usesContext), usesVocabulary: usesContext)
        }
        if base.hasPrefix("nemotron-") {
            // nemotron-560, nemotron-1120: Nemotron 3.5 streaming (the Latin-script build), the
            // whole turn streamed through and finished; +bias for its decode-time vocabulary bias.
            guard let chunk = Int(base.dropFirst("nemotron-".count)) else { throw ValidationError("nemotron-560 or nemotron-1120.") }
            let directory = try await StreamingNemotronMultilingualAsrManager.downloadVariant(languageCode: "en-US", chunkMs: chunk)
            let manager = StreamingNemotronMultilingualAsrManager()
            try await manager.loadModels(from: directory)
            await manager.setLanguage("en-US")
            return BenchEngine(transcriber: NemotronTurnTranscriber(manager: manager, biased: modifiers.contains("bias")), usesVocabulary: modifiers.contains("bias"))
        }
        throw ValidationError("Unknown engine \(spec).")
    }

    func boostReport() async -> ParakeetTDTTranscriber.BoostReport? {
        guard let tdt = transcriber as? ParakeetTDTTranscriber else { return nil }
        return await tdt.lastBoost
    }

    func close() async {}
}
