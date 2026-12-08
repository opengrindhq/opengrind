import Foundation
import OpenGrindCore

/// The ears on the real microphone: `AudioIO` capture (echo-cancelled by VPIO) into the speech
/// pipeline. Event times are on the engine's clock.
public actor LocalSpeechInput: SpeechInput {
    public nonisolated let events: AsyncStream<SpeechInputEvent>
    private let continuation: AsyncStream<SpeechInputEvent>.Continuation
    private let audio: AudioIO
    private let pipeline: SpeechPipeline
    private let clock: any InterviewClock
    private var observer: UUID?
    public nonisolated let measuresRoom: Bool

    public init(audio: AudioIO, models: SpeechModels, clock: any InterviewClock, configuration: SpeechInputConfiguration = .init()) {
        (events, continuation) = AsyncStream.makeStream(of: SpeechInputEvent.self)
        measuresRoom = configuration.roomMeasurement != nil
        let continuation = self.continuation
        pipeline = SpeechPipeline(models: models, configuration: configuration) { continuation.yield($0) }
        self.audio = audio
        self.clock = clock
    }

    deinit {
        continuation.finish()
    }

    /// Opens the microphone (asks for permission the first time) and starts listening.
    public func start() async throws {
        let pipeline = self.pipeline
        let clock = self.clock
        let continuation = self.continuation
        if observer == nil {
            observer = audio.observe { event in
                switch event {
                case .problem(let message): continuation.yield(.problem(message: message))
                case .routeChanged, .graphRebuilt: break
                }
            }
        }
        do {
            // Each block has been fully captured by the time it is delivered, so "now" is a valid
            // upper bound for its last sample; SampleClock turns those bounds into exact times.
            try audio.startCapture { block, afterGap in
                pipeline.ingest(block, capturedBy: clock.now, afterGap: afterGap)
            }
        } catch {
            continuation.yield(.problem(message: "The microphone couldn't start: \(error.localizedDescription)"))
            throw error
        }
    }

    public func stop() async {
        audio.stopCapture()
        if let observer { audio.removeObserver(observer) }
        observer = nil
    }

    public func commitTurn() async { pipeline.commitTurn() }
    public func endSpeech() async { pipeline.endSpeech() }
    public func setInterviewerSpeaking(_ speaking: Bool) async { pipeline.setInterviewerSpeaking(speaking) }
    public func setVocabulary(_ terms: [String]) async { pipeline.setVocabulary(terms) }
}
