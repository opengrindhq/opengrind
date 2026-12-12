# OpenGrindAudio: the ears and the mouth

`OpenGrindAudio` implements the `SpeechInput` and `SpeechOutput` ports on the Mac: echo-cancelled microphone, voice activity, streaming and batch speech recognition, end-of-turn scoring, text-to-speech, a phrase cache, and the model downloads behind them. This document holds what the code can't say: why it is built this way, what was measured, what was tried and dropped, and what is still open.

All numbers are from the development Mac (Apple M5 Pro, 24 GB, macOS 27.0.1, Swift 6.4), FluidAudio 0.18.0 and ONNX Runtime 1.24.2, unless stated otherwise. Smart Turn runs on Core ML in the app; the thread timings and the int8 comparison were measured on ONNX Runtime and say so.

## Contents

- [Threads](#threads)
- [The ears](#the-ears)
- [Smart Turn and the log-mel front end](#smart-turn-and-the-log-mel-front-end)
- [Recognition](#recognition)
- [The mouth](#the-mouth)
- [AudioIO](#audioio)
- [Models: where they come from and where they live](#models-where-they-come-from-and-where-they-live)
- [Measured numbers](#measured-numbers)
- [Quirks we hit](#quirks-we-hit)
- [Roads not taken](#roads-not-taken)
- [Notes for the engine and app (contract semantics)](#notes-for-the-engine-and-app-contract-semantics)
- [Testing](#testing)
- [Limitations and next steps](#limitations-and-next-steps)

## Threads

- **The tap block** (a CoreAudio thread) only copies channel 0 into a preallocated lock-free ring and signals a semaphore: no allocation, no locks, no Swift concurrency. Yielding `[Float]` into an `AsyncStream` from the tap would take a lock and allocate per callback on a CoreAudio thread. It would probably have been fine (the tap thread is not the render thread), but the ring costs nothing and removes the question.
- **Our capture thread** drains the ring, resamples to 16 kHz and hands blocks to the pipeline as a non-blocking enqueue. A new thread runs for each start of capture, so its first block is the one after a gap ([Time](#time)).
- **The pipeline is one command loop**, not an actor with methods: with methods, `commitTurn` could run while `ingest` was suspended on a CoreML call and see a half-processed frame. Every command (audio, commit, interviewer-speaking, vocabulary, analysis results) goes through one `AsyncStream`.
- **Pause analysis** runs on two detached tasks (Smart Turn on the GPU, TDT on the ANE) that post back into the loop; file input runs them inline so its events don't depend on machine speed.
- **`AudioIO`'s events go out on a separate queue** from its graph changes, because a handler that calls back into `AudioIO` from inside a graph change would deadlock.
- **The voice level's timer** runs on its own serial queue at 60 Hz only while there is audio to measure ([Voice level](#voice-level)); `record` is called from the mouth's actor as it schedules.

## The ears

### Voice activity: an energy gate for timing, Silero for judgement

Neither signal is good enough alone. An energy gate on 20 ms frames (RMS against a tracked noise floor) is precise to 20 ms but fooled by keyboards, chairs and doors; Silero VAD is robust to non-speech noise but its windows are 256 ms long and, measured, it doesn't let go of speech until a whole window has passed. So onsets come from energy and are confirmed by Silero; pauses come from energy alone.

- **The floor may rise at most 3 dB/s**, so speech can't drag it up; and a frame must also be above −55 dBFS absolute, because VPIO's noise suppressor can push the floor to digital silence, where a relative margin alone calls anything speech.
- **An onset needs 3 loud frames (60 ms)**: a keyboard click is 1–2.
- **A confirming Silero window must begin after the previous speech ended.** Measured: a 256 ms window whose *first* 80 ms is speech still scores 1.0, so without the rule any bump right after a pause is "confirmed" by the tail of the previous sentence.
- **Pauses come from energy, not Silero**: Silero scored windows 1.0 until they were almost entirely past the last word, so a Silero-timed pause lands 256–320 ms after the speech ends even with four streams (up to 512 ms with one), against the behaviour spec's 100–250 ms. Measured end-to-end in real time: end of speech → `paused` delivered in **233–252 ms**.
- **Steady noise** (typing, a fan) never drops the energy, so Silero below 0.3 for 0.6 s also ends speech; Silero's probability on digital silence is 0.10–0.21, not 0, which is why the threshold is 0.3.
- **A soft speaker below the gate** starts speech on two Silero windows ≥ 0.85 in a row.

**Four interleaved Silero streams.** FluidAudio's Silero is a single 256 ms "unified" model (8 × 32 ms windows fused into one CoreML call); feeding it shorter chunks just pads them. Four independent states offset by 1024 samples give a fresh probability every 64 ms for ~1 ms of ANE time per 256 ms of audio. Onset confirmation needs a window holding ~70 ms of speech (measured: 70 ms at a window's end already scores 0.90), so it lands 70–134 ms after the onset instead of 70–326 ms. Measured end-to-end: speech onset → `speechStarted` delivered in **105–142 ms**.

### The streaming recogniser

Parakeet EOU 120M, fed from 0.3 s before the onset (pre-roll, so the 60 ms onset requirement never clips the first phoneme).

- **160 ms chunks, not 320 ms.** Measured on the same sentence: 160 ms mode emits a partial every 80 ms and its end-of-utterance token ~0.3 s after the last word; 320 ms mode ("320 ms" is a 630 ms window with a 320 ms hop) was 0.3 s later on partials and 1.1 s late on end-of-utterance, useless as a turn signal. 160 ms has higher WER on paper (8% vs 5% on LibriSpeech), but partials are only for the UI and barge-in; the talker always gets the TDT re-decode.
- **End-of-utterance is sticky** until `reset()` in FluidAudio. The recogniser is reset at the start of every *segment* (speech after a pause longer than the 0.6 s feeding tail), which costs nothing because segments begin in silence; the partial stays cumulative by concatenating finished segments.
- After a pause the recogniser keeps getting audio for 0.6 s so its end-of-utterance head can speak, then isn't fed until speech resumes.

### At each pause: Smart Turn and the re-decode

Smart Turn (last 8 s) and Parakeet TDT (whole turn) run in parallel on the audio up to the pause decision, which includes the 200 ms of silence after the last word, matching how Pipecat runs Smart Turn after its VAD's stop delay.

The score is fused with the streaming recogniser's end-of-utterance flag: `p' = p + (1 − p) · 0.5` when the flag was raised after the speech stopped. EOU arrives ~300 ms after the last word, after the pause has been reported, so the fused score usually comes as a **second `turnScore` for the same pause**, 80–90 ms after the first. Measured through the pipeline: final pause 0.981 → 0.990 (PocketTTS at temperature 0) and 0.498 → 0.749 (system voice).

Observed Smart Turn scores (fp32) on synthesised speech, deterministic renderings:

| Audio | System voice (Samantha) | PocketTTS, temperature 0 |
|---|---|---|
| "I think I would use a hash map … as I go." — whole | 0.308 | 0.978 |
| the same, cut at 45% ("…store the comp-") | 0.033 | 0.007 |
| its mid-sentence comma pause ("…of each number,") | 0.969 | 0.747 |
| "Can I assume that the input array always fits in memory?" — whole | **0.017** | 0.821 |
| the same question, cut at 45% | 0.074 | 0.738 |

The model hears intonation, and that cuts both ways. A cut-off sentence is reliably low. But a TTS voice that drops its pitch at a comma looks finished (0.75–0.97), the compact system voice's flat ending looks unfinished (0.31), and a yes/no question's *rise* barely registers as an ending. Real speakers are what the model was trained on, so these numbers say more about TTS prosody than about candidates, but questions matter most in a clarify phase: `TurnPolicy` should treat a transcript ending in "?" (TDT punctuates) as a strong end-of-turn signal of its own. At PocketTTS's default temperature 0.7 the prosody is sampled, and one run in four flipped the whole/cut ordering.

**Long turns.** Re-decoding the whole turn at every pause is accurate and cheap up to ~30 s (≤ 200 ms). Beyond that only the audio since the previous pause's decode point is decoded and the earlier text reused; pauses are silence, so no word straddles the seam.

**The window follows the machine.** 30 s (12 s on Windows) is the most. Live, each re-decode's time per second of audio is measured, older decodes fading, and the window shrinks until a whole re-decode takes 0.4 s, inside the engine's 0.5 s wait for a transcript; it never goes below 3 s. It only matters once a decode has finished, since before that there is nothing to anchor on, so no measurement is needed up front. On the Neural Engine it stays at 30 s. On Windows on two slow cores (8.9 s of audio in 0.68 s) it comes to about 5 s; with 12 s there, a turn of 9–12 s gets its transcript 0.9–1.1 s after the speech stops, past the wait, and the interviewer gets the streaming recogniser's rougher text. File input keeps the fixed window, so a test's events don't depend on the machine.

### Ordering and staleness

Score and transcript are computed by separate tasks so the ~10 ms score doesn't wait for the 45–140 ms re-decode (a transcript that wins the race is held so the order stays `paused` → `turnScore` → `transcript`). Measured in real time: `paused` → `turnScore` takes 15 ms (about 70 ms when the score waits for the re-decode). Results for a pause that has already ended are dropped: a turn-end probability for a pause that is over could start a speculative talker call. A re-decode that comes back after its pause ended still anchors the next decode of the same turn: it covers the turn up to a pause as one in time does. On a slow PC the speaker often goes on before the decode is back; dropping it would leave long turns with no recent anchor, so each re-decode would run from far back and come back later still. Simulated on 3,000 answers with the measured window, keeping late text put every last transcript inside the 0.5 s wait on two slow cores, where stopping late decodes instead left half of them late. What is stopped is a re-decode whose turn has ended (a commit, or speech after one): Windows ends a run under way (ONNX Runtime's `RunOptions.Terminate`), and both apps skip one that hasn't started; Core ML can't stop a prediction once it has started.

### Time

The microphone path can't know when a sample was captured, but every block has certainly been captured by the time it is delivered, so each delivery bounds the stream's origin from above. The minimum over the last 10 s of bounds absorbs delivery jitter and follows slow drift between the audio crystal and the system clock (tens of ppm, ~0.1 s over 45 minutes).

**A capture gap breaks that.** After a device change the sample count carries on but skips the gap, so the bounds from before it win the minimum for 10 s and every event is stamped early by the gap. A 1.5 s gap made a 200 ms breath read as 1.7 s of silence, enough to end the turn and talk over the candidate (reproduced on the real `SampleClock`). The first block after capture restarts is marked in the audio stream itself and resets the clock. Marking it in the stream, not on `AudioIO`'s `graphRebuilt` event, keeps the reset ordered with the audio: that event goes out on another queue after capture has already restarted. Times of samples before the gap are then late by the gap rather than later ones early, which only makes a silence look shorter.

### Noise that became words

Recorded test sessions had short candidate turns the person didn't say: "Be okay.", "Orfend.", "That is", "Mm.", "That's", "Some five.". Parakeet TDT always writes words for the audio it is given, so anything that got past the voice detector became a turn and the interviewer answered it. Every transcript comes with `SpeechEvidence` (an `evidence` event just before it), and the engine's `NoiseFilter` drops a turn of one or two words with under 0.3 s of Silero-confirmed speech and weak evidence of a voice (core.md).

**What the logs could and couldn't say.** The session logs have speech events and turn scores, no audio. Replayed (8 sessions, 153 candidate turns, 24 of one or two words): no duration separates the six flagged fragments from the 18 others. By the energy gate's start → pause they were 0.22, 0.32, 0.37, 0.66, 1.06 and 1.58 s, while real-looking "Okay." and "Yeah." turns ran 0.06–0.54 s. Turn scores (0.06–0.96) don't separate them either. Missing partials don't: the flagged ones had none, but neither did 11 of the 18 others, and on the bench below half of the real short answers produced no partial from Parakeet EOU. What did stand out: four of the six began within 2 s of the interviewer's line ending, two of them 0.09–0.13 s before the playback's end was reported. Hence the **interviewer's tail**: the raised thresholds the ears use while the interviewer talks (+8 dB, Silero 0.85, 5 onset frames) stay for 0.5 s after the line ends, and an onset seen in the tail is forgotten when it ends unless its sound is still going.

**`opengrind bench noise`** measured the rest: ten short answers ("Yes.", "No.", "Okay.", "Yeah.", "Sure.", "Right.", "Mm-hmm.", "Hello?", "Got it.", "O of n.") by four `say` voices (Rishi and Aman en-IN, Samantha, Daniel) and PocketTTS Alba, at three loudnesses (loudest 20 ms frame at −20, −35 and −45 dBFS); and 15 noises at −25 and −40 dBFS: keyboard clicks, a desk thump, a breath, a cough, a chair creak, three words played backwards, a muffled sentence (someone in the next room), the last 0.5 s of an interviewer line (echo), and five macOS alert sounds. Each over three backgrounds (digital silence, as voice processing leaves a quiet room; a −62 dBFS room; a −48 dBFS fan), after 2.5 s of the background alone so the room is measured first, with fresh Silero state per clip. Synthetic speech and synthetic noise; real rooms will differ. Debug build.

What the evidence looked like (Normal):
- **Real short answers in quiet backgrounds**: Silero's mean over the turn 0.82–1.00, nearly always ≥ 0.9, at every loudness: Silero is close to gain-invariant, which is what protects a quiet "yes". Silero-confirmed speech is short: median 0.33 s, as little as 0.08 s for a clipped "No.".
- **Non-speech noises that got through** (the gate stopped most: 11 of 20 reached a transcript over silence, 6 over the room, 2 under the fan): Silero means 0.28–0.81 and recogniser confidences 0.42–0.73, except the chair creak, which came out as "Mm-hmm." with Silero at 0.93–0.97.
- **Speech-like noise** (reversed words, a muffled voice, the echo tail) scores like speech on every signal (Silero 0.76–1.00, confidence up to 0.99). Nothing here can drop it; the tail rule and push-to-talk are the answers to echo.
- **A loud fan drags Silero's mean down for real words too**: plain "Right." or "Yes." averaged 0.47–0.58 under it.

`voicedSeconds` counts Silero windows at or above the speech threshold, each holding ≥ 70 ms of the turn's speech, and converts: n such windows mean about (n − 1) × 64 ms − 256 ms + 140 ms of speech (quantised to 64 ms). The 116 ms is subtracted, not added: adding it reads 0.23 s high, which a unit test on a 0.6 s tone pins.

Results with the chosen numbers (dropped / reached a transcript):

| Room setting, background | Real short answers dropped | Non-speech noise dropped | Speech-like noise dropped |
|---|---|---|---|
| Normal, silence | 0 / 149 | 8 / 11 | 0 / 9 |
| Normal, −62 dBFS room | 0 / 150 | 5 / 6 | 0 / 10 |
| Normal, −48 dBFS fan | 9 / 124 | 2 / 2 | 1 / 8 |
| Quiet room, silence / room | 0 / 299 | 11 / 17 | 0 / 18 |
| Noisy room, −62 room / −48 fan | 0 / 150, 1 / 119 | 4 / 5, 2 / 2 | 0 / 19 |

Choosing them:
- **0.3 s of Silero-confirmed speech**, not the 0.4 s first suggested: with the corrected count, 0.3 and 0.4 drop the same in quiet rooms, and every 64 ms more widens what a fan can take.
- **Silero mean below 0.8 is weak.** 0.85 dropped a real very quiet "Sure." (0.82); 0.7 let the alert sounds through.
- **Recogniser confidence below 0.6 counts only while Silero is under 0.9.** Alone it dropped a soft "Sure." heard as "Showed." (0.60, Silero 0.92); with the guard it still catches an alert heard as "Okay." (Silero 0.81, confidence 0.56) and the fan's echo heard as "Yeah." (0.85, 0.55).
- **Quiet room** drops below 0.2 s only (fewer noises caught, 11 of 17, for a room where little gets through anyway). **Noisy room** lowers the weak-voice line to 0.7, because under a fan real words average about 0.5; its stricter gate does the rest (below).
- The 9 real answers Normal drops under the −48 dBFS fan (normal and very quiet takes from Aman, Samantha and Daniel) are what Noisy room is for: 1 there. A fan that loud after voice processing is unusual (its suppressor takes most steady noise out), but it is where the setting matters.

**Recogniser confidence** is FluidAudio's `ASRResult.confidence`, the mean softmax probability of the tokens TDT emitted (0.1 for an empty decode, which is reported as no confidence). Apple's recogniser and the streaming text give none; then only Silero decides.

**Real microphone.** Four short turns from six recorded voice sessions, at least two of them real, run through the context rule and the calibration:

| Session, t | Heard | Partial | Silero mean / voiced | Recogniser | Last line, gap | Outcome |
|---|---|---|---|---|---|---|
| Learn, kth largest (1400), 111 s | "Seven." | "seven" | 0.37 / 0.14 s | 0.77 | "…which number sits in third place?", 4.2 s | **counts** (question, both heard, ≥ 0.6) |
| Best time (0326), 34 s | "Uh" | none | 0.87 / 0.20 s | 0.46 | "Any questions before we start?", 11.6 s | dropped (outside 8 s; no partial, unsure) |
| Best time (0326), 56 s | "Hello." | none | 0.72 / 0.08 s | 0.81 | same line, 34 s | dropped (no question pending; within 8 s it would have been unclear) |
| Kth largest (0331), 36 s | "Okay." | none | 0.49 / 0.08 s | 0.54 | "Any questions before we start?", 14.6 s | dropped (outside 8 s; within, still dropped: no partial, 0.54) |

What the real turns that counted looked like: of 37 turns of three or more words, Silero means were mostly 0.79–1.0 (per-session medians 0.93–1.0); the low ones were "So one, ten, four and seven." (0.32, recogniser 0.88) and one at 0.56. Short turns that counted: "Yeah." 0.67, "No." 0.68, "No questions." 0.45 and "Hello." 0.78, all with ≥ 0.3 s voiced. So on this microphone Silero is not uniformly low; single short words are where it drops, and the 85%-of-median line works out at 0.79–0.8: **the calibration changes nothing for these sessions**. It is there for a microphone whose ordinary speech scores like the fan bench (≈ 0.5), and its 0.45 floor sits above most non-speech noise on the bench (0.28–0.81, chair 0.28), with the confidence rule still standing behind it.

Choosing the context numbers:
- **8 s window**: "Seven." came 4.2 s after the question while the learner thought; the two "Any questions?" fragments at 11.6 and 14.6 s were a filler and an unsure "Okay." that nothing would have lost. Four of six phantom turns in recorded sessions began within 2 s of a line ending, so the window alone can't be the test: both recognisers must agree.
- **Both recognisers and 0.6** to count: every phantom turn and every non-speech noise on the bench had no streaming partial; "Seven." had one and 0.77.
- **Unclear at a partial alone, or at 0.75 without one**: the bench's non-speech noises reached 0.73 at most, and the chair's "Mm." (0.66, no partial) must stay dropped after "Any questions?". The real "Hello." (0.81) would pass as unclear.

### Measuring the room

The energy gate's floor starts at −60 dBFS and climbs at most 3 dB/s, so in a −48 dBFS room the first ~5 s of an interview are "loud" and every sound is an onset candidate for Silero to judge. The first 2 s of listening (after 0.25 s for voice processing to settle) are measured before the interviewer speaks. The ears start after the intro request is sent; at least 0.75 s must have been measured when the interviewer starts or the defaults stand.

- **The intro waits for it.** Rejected: measuring while the intro is prepared, on the assumption that its audio comes 1.5–3 s after listening begins, because in test voice interviews it came 0.9–1.8 s after the start and every measurement ended `tooShort` with 0 s measured: capture hadn't delivered its first 0.25 s by then. The engine holds the first line until `roomMeasured` arrives (at most 3 s after the microphone starts). How much later the intro starts is unmeasured (it depends on how long voice processing takes to start). The same wait applies to `bench e2e`, whose real-time file ears measure the room.

- **Floor** = the 10th percentile of 20 ms frame levels; the tracker's floor history is filled with it, so the gate is right from the next frame. **Margin** = max(the setting's margin, 95th − 10th percentile + 4 dB), at most 20 dB: a room whose own level swings keeps its swings under the gate.
- **Speech while measuring** (a confirmed onset, or any Silero window at the speech threshold) leaves the defaults: the person talking is not the room.
- Measured on the bench: digital silence → floor −100 dBFS, gate at the −55 absolute floor (unchanged); −62 dBFS room → floor −64.7, noise peaks −58.8, gate −54.7 (margin 10); −48 dBFS fan → floor −50.7, gate −40.7 (Normal) or −36.7 (Noisy room, 14 dB). Under Quiet room (8 dB) the −62 room's own 5.9 dB spread raised the margin to 9.9.
- It is an event (`roomMeasured`), logged and shown in the debug drawer's Hearing tab. A room that changes during the interview is followed by the floor tracking.

### Room sensitivity

Settings → Voice → Room: Quiet room · Normal · Noisy room (`RoomSensitivity`). Normal is the default gate.

| | Quiet room | Normal | Noisy room |
|---|---|---|---|
| Energy margin above the floor | 8 dB | 10 dB | 14 dB |
| Silero to confirm an onset | 0.5 | 0.5 | 0.6 |
| Silero alone (soft speech under the gate) | 0.8 | 0.85 | 0.92 |
| Loud frames to start / keep speech | 3 / 3 | 3 / 3 | 4 / 4 |
| Noise filter: under this much Silero speech | 0.2 s | 0.3 s | 0.3 s |
| Noise filter: weak voice below | 0.8 | 0.8 | 0.7 |

On the bench Noisy room heard 119 of 150 short answers under the fan (Normal 124) and 150 of 150 in the −62 room; the quiet and very quiet takes under the fan are where both lose words. Not measured with real voices in a real noisy room.

### Push-to-talk

`SpeechInput.endSpeech()` (the talk key released, or the microphone muted mid-turn) makes the tracker pause at the current sample (`forcePause`) and the pipeline analyse that pause as any other: score, evidence, re-decode. The 200 ms of silence a pause normally needs isn't waited for; the audio after it isn't heard (the gate shuts). The re-decode then covers the speech up to the release, ~50–150 ms after it.

Until the next commit the turn stays ended (`turnEnded`): an onset only moves `stretchStart` and is emitted as `speechStarted`, which opens nothing. A resumption would have bumped the generation and discarded the pause's score and transcript, which is what happened to someone who muted mid-sentence and kept talking. The `speechStarted` is safe because only the microphone gate calls `endSpeech` and it stays shut until it commits; it drops the event and, when muted, reports it so the room can say "You're muted". A commit while they are still talking opens the next turn at `stretchStart`, as any commit mid-speech does.

### Degraded modes

Only Silero is required. Without Smart Turn the score is a neutral 0.5 (still raised by EOU). Without TDT the transcript is the streaming text. Without the streaming recogniser there are no partials. Model failures emit `.problem` once per distinct message.

### Level meter

−60…−10 dBFS maps to 0…1; speech into a laptop mic after VPIO's AGC typically sits around −35…−20 dBFS.

## Smart Turn and the log-mel front end

### Preprocessing, exactly

From pipecat-ai/smart-turn `inference.py` and `audio_utils.py`:

1. Keep the last 8 s of 16 kHz audio; if shorter, pad with zeros **at the front**.
2. `WhisperFeatureExtractor(chunk_length=8)` with `padding="max_length", max_length=128000, truncation=True, do_normalize=True`. Because the audio is already exactly 8 s, the attention mask is all ones and the zero-mean/unit-variance normalisation is computed over the whole window **including the zero padding** (`(x − mean) / sqrt(var + 1e-7)`, population variance).
3. Whisper log-mel: 80 Slaney mel bands over 0–8 kHz, `n_fft` 400, periodic Hann (`np.hanning(401)[:-1]`), hop 160, centred frames with reflect padding (801 frames), power spectrum, `log10(max(mel, 1e-10))`, drop the last frame (800), floor at max − 8, `(x + 4) / 4`. No dither.
4. Input `input_features [1, 80, 800]` float32; output `logits [1, 1]`, which despite its name is already a sigmoid probability.

### The extractor in Accelerate

vDSP can't do a 400-point FFT (its FFT needs a power of two, its DFT 2ⁿ × {1, 3, 5, 15}; 400 = 2⁴ × 25), and zero-padding to 512 would change the bins and break parity. So the DFT is a matrix product against precomputed cosine and sine tables (Hann folded in), two `vDSP_mmul` calls that run on the AMX units: 0.4 ms for 8 s of audio in a release build (1.3–1.5 ms in debug). Angles are reduced modulo 400 in integers before `cos`/`sin`, so large `t·k` products lose no precision.

Verified against the Python reference (numpy 2.5.4, transformers 5.21.1): on a deterministic synthetic signal the Swift test regenerates sample for sample, 12 spot frames and the mean of all 800 frames agree to < 1e-4, and the filter sums to < 1e-6. The fixture carries only outputs (22 KB), not audio.

### fp32, not int8

*Measured on ONNX Runtime. The Core ML model the app ships is the fp32 one, converted; fp16 and int8 weights on Core ML also change decisions.*

Smart Turn is published as `smart-turn-v3.2-cpu.onnx` (int8, 8.7 MB) and `smart-turn-v3.2-gpu.onnx` (fp32, 32 MB):

| | int8 ("cpu") | fp32 ("gpu") |
|---|---|---|
| Inference, 1 thread (Python ORT 1.31) | 32.1 ms | 20.5 ms |
| Inference, all cores (Python ORT 1.31) | 8.5 ms | 7.8 ms |
| Inference, 4 threads (Swift ORT 1.24, two runs) | 10.8–14.2 ms | 9.4–11.5 ms |
| Output under Gaussian feature noise σ = 1e-6 | 0.65 … 0.93 for one input | 0.3090 ± 0.0000 |
| Output under σ = 1e-3 | 0.79 … 0.93 | 0.3077 … 0.3090 |
| Swift vs Python on the fixture | 0.772 vs 0.817 | 0.3089905 vs 0.3089932 |
| Published accuracy | baseline | ~1% better |

The int8 model's dynamic activation quantisation makes its output chaotic: noise a thousand times below anything audible moves the score across the turn policy's thresholds. On Apple silicon there is no int8 speed-up to pay for it.

**On ONNX Runtime** (the app uses Core ML): 4 intra-op threads (within 0.2 ms of all cores) and `session.intra_op.allow_spinning = 0`: with spinning on, ORT's workers busy-wait after each run, burning a core per thread for the whole interview to save well under a millisecond per pause.

## Recognition

**Parakeet TDT v2 for the re-decode**, chosen over v3 on the interview bench below. v3 measured 44 ms for a 5.4 s turn, 139 ms for 16 s, 124 ms for 33 s, 214 ms for 65 s (release; longer turns are chunked into ~15 s windows, hence the sub-linear growth); v2 is the same architecture and speed (43 ms for a 5 s turn on the bench, v3 44 ms). FluidAudio rejects turns under 0.3 s; they are padded with silence.

### The interview bench

`opengrind bench accuracy` runs every recogniser over the same files: 114 lines a candidate says (mac/tools/stt-bench/utterances.json: 26 complexities, 26 techniques, 23 identifiers from the bundled problems' code, 15 lines of numbers, 24 ordinary lines, three of them traps: "I often forget", "log in again", "the teacher in my college"), 192 key terms, rendered by seven synthetic voices: macOS Rishi, Aman and Tara (en-IN), Rishi at 220 words a minute, Samantha (en-US), Daniel (en-GB) and PocketTTS alba, 798 utterances in all. It scores corpus WER, WER on the ordinary lines alone (the damage a vocabulary does elsewhere), and key terms: whether a term's words appear in order after a normaliser that treats "O(n log n)", "O of n log n", "maxProfit", "max_profit", "27" and "twenty-seven" as equal but leaves "often", "OFN" and "teacher" wrong. Latency is per utterance (median 3.0 s of audio) and per 5 s turn made of consecutive utterances. Release build, warm models.

| Recogniser | WER | WER, ordinary lines | Key terms | Key terms, en-IN voices | Complexities | 5 s turn |
|---|---|---|---|---|---|---|
| TDT v3 | 4.3% | 1.3% | 89.9% | 87.9% | 91.3% | 44 ms |
| **TDT v2 (the default)** | **4.0%** | 1.6% | **90.7%** | **89.5%** | **93.1%** | 43 ms |
| TDT Ultra | 4.0% | 1.3% | 90.4% | 89.1% | 92.3% | 45 ms |
| TDT Bark 3.0 | 6.8% | 1.9% | 80.7% | 78.8% | 83.4% | 42 ms |
| TDT v3 + CTC boost, FluidAudio's defaults, 60 terms | 14.7% | 9.1% | 78.1% | | | 124 ms |
| TDT v2 + CTC boost, the best setting found (similarity ≥ 0.85, the dossier's first 20 terms) | 4.1% | 1.6% | 91.8% | | | 46 ms (p90 per utterance 104 ms) |
| Apple SpeechTranscriber, en-US, with or without contextual strings | 10.9% | 3.2% | 70.4% | | | 96 ms |
| Apple DictationTranscriber + contextual strings | 14.7% | 7.7% | 69.6% | | | 330 ms |
| Nemotron 3.5 streaming, 1120 ms (whole turn streamed through) | 10.0% | 3.8% | 78.9% | | | 57 ms |
| the same with its decode-time vocabulary bias | 12.4% | 4.2% | 84.3% | | | 61 ms |

What decided it:
- **v2 over v3** is a small margin overall (paired, 41 terms right only in v2 against 30 only in v3) but it is where recorded interviews failed: complexities (93.1% against 91.3%) and the Indian-English voices (Tara 80.7% against 75.5%, Aman 90.6% against 88.0%). Same speed, same size; v2 is English-only, which an English interview doesn't miss. Ultra sits between them; Bark 3.0 is worse everywhere.
- **TDT's misses are mostly not English words** ("Hepify", "Dykstra", "Font Tools", "keta largest", "OFN", "O01"), which the talker reads through. The ones a reader can't are ordinary words ("often", "Oven", "over n"), and no recogniser setting fixed those without breaking the same words used normally.

**Vocabulary boosting: measured, off.** FluidAudio boosts TDT through a separate CTC model (Parakeet CTC 110M) that scores each candidate term against the audio. Rebuilt for the bench with what FluidAudio's guide recommends for short terms that collide with English (acoustic rescue off, its preflight to skip the CTC pass when no word is near a term, the CTC encoder run alongside the TDT decode), the spoken form as the term ("O of n", "max profit") since the CTC model scores the canonical text and aliases are only matched as text, and known mishearings as aliases. Every setting lost to plain TDT, tied it, or gained by luck:

| Setting (TDT v3) | WER | WER, ordinary | Key terms | Per utterance (median / p90) |
|---|---|---|---|---|
| none | 4.3% | 1.3% | 89.9% | 36 / 41 ms |
| FluidAudio defaults (similarity 0.55 at 60 terms) | 14.7% | 9.1% | 78.1% | 118 / 124 ms |
| similarity 0.85 | 6.3% | 3.2% | 88.3% | 44 / 125 ms |
| similarity 0.85, weight 2 | 6.1% | 2.5% | 89.0% | 44 / 126 ms |
| similarity 0.95 | 5.7% | 3.2% | 88.9% | 63 / 187 ms |
| similarity 0.85, no mishearing aliases | 4.7% | 1.3% | 89.4% | 49 / 136 ms |
| similarity 0.85, general interview terms only | 6.3% | 3.2% | 88.1% | 60 / 185 ms |
| similarity 0.85, the dossier's first 20 terms | 4.3% | 1.3% | 90.9% | 50 / 71 ms |
| the same, the general list's first 20 terms instead (spoken complexities lead it) | 6.1% | 2.9% | 88.2% | 42 / 124 ms |
| TDT v2, similarity 0.85, the dossier's first 20 terms (v2 alone: 4.0%, 1.6%, 90.7%, 39 / 43 ms) | 4.1% | 1.6% | 91.8% | 50 / 104 ms |
| TDT v2, a user dictionary of eight words TDT gets wrong (Dijkstra, Kadane, functools, heapq, heapify, deque, popleft, insort) | 4.1% | 1.6% | 90.4% (v2 alone 90.7%) | 48 / 104 ms |

The only setting that gained (+1.0 point of terms on v3, +1.1 on v2, at 0.1 point of WER and ~10 ms) did so because none of the bundled dossiers lists a collision-prone term in its first 20; with the general list's first 20 instead, the same setting rewrote "O of k log n" to "O of n log n" and "O of log k" to "O of log n", which change what the candidate claimed. Which terms come first is data (a dossier written by the generator, the user's dictionary), so the gain is luck the code can't keep, and its failure turns a garble the talker reads through into a confident wrong claim. Its fixes on v2 were mostly garbles anyway ("heat push" → heappush, "K T largest" → kth largest, "outer loot" → outer loop), and it cost a dropped "is" or "an" in front of "dynamic programming" and "unbounded knapsack" in every voice. The CTC pass cannot tell the trap words apart at all: at similarity 0.85 with all 60 terms it rewrote "log in" → "log n" in all seven voices, "teacher" → "integer" and "I often forget" → "I o of n forget" in five and six of them, and "n log k" → "n log n" (the boost outweighs one letter). The rescorer also swallows a neighbouring word into a multi-word term ("brute force is" → "brute force", "an unbounded knapsack" → "unbounded knapsack"), drops a plural or a full stop when it rebuilds the text from word timings, and turns TDT's "O of n" into "O o of n" because it replaces only the "of n" span. Even a user's own words collide: with that eight-word dictionary it fixed "Digstra", "Funk Tools", "Kadana's" and "heap if I", and broke "heap" → "heapq", "insertion" → "insort" and "function" → "functools" just as often.

So the vocabulary is still assembled and sent (`SpeechVocabulary.terms`: the user's dictionary, the dossier's vocabulary, `SpeechVocabulary.general`, identifiers from the code), because a recogniser that takes keyterms will want it, and TDT keeps it unused. Where it does work today is the prompts: the measured slips are in `TalkerPrompt.likelyMishearings`, and the user's dictionary is named in voice mode's speech notes, since the models reading the transcript can use context and the recogniser can't.

**Apple's SpeechAnalyzer** (macOS 26) needs no download beyond a system asset, but `SpeechTranscriber` misses a third of the terms ("of end log and" for "O of n log n", "a modized" for "amortized") and ignores `AnalysisContext.contextualStrings` entirely: byte-identical transcripts with and without them, and en-IN scored the same as en-US on Rishi's complexity lines. `DictationTranscriber` honours them (Rishi's complexity lines: terms 44.6% → 57.1%) but starts lower and takes 275 ms per utterance. `AppleSpeechTranscriber` stays so the bench can re-check as Apple's models change.

**Nemotron's decode-time bias** (FluidAudio biases the multilingual Nemotron 3.5 inside its greedy decode rather than rescoring) was the only boost that left the trap words alone, since a term must already be half-emitted to gain, and it lifted terms by 5.4 points; but it starts 11 points of terms below TDT and splits or merges words ("My laptop" → "Milaptop").

**A deterministic fix-up** of unambiguous notation ("OFN" → O(n), "O1"/"O01" → O(1), "0 of n" → O of n) changed five of 1,344 terms on v3 and one on v2, and it was written from the same data it was scored on. Not shipped; the slips went into the prompts' list instead.

### The choice in Settings

The re-decode is the user's pick: v2 (recommended), v3, Ultra, or Apple's `SpeechTranscriber`. Bark 3.0, Nemotron, `DictationTranscriber` and boosting aren't offered: worse than v2 on every count above, with nothing to trade for it. Things the code relies on that it can't say:

- **Settings downloads don't load.** FluidAudio's `downloadAndLoad` loads and warms as well, and a loaded TDT model holds ~0.5 GB until the models are let go between sessions (docs/mac/modules/session.md § Speech); pressing Download on two alternatives would have kept three in memory. `AsrModels.download` fetches alone (`ModelManager.download`). The interview loads its recogniser like any other model, and `releaseTurnModels(keeping:)` then lets go of the others: switching recognisers between interviews doesn't pile them up.
- **On disk:** v2 443 MB, v3 461 MB, Ultra 614 MB (FluidAudio's docs say ~630 MB). The rows show these.
- **Apple's model is a macOS asset**, not a download of ours: `AssetInventory.status(forModules:)` says whether it is installed without installing it, and the Install button is `assetInstallationRequest(…).downloadAndInstall()`, whose progress is a Foundation `Progress`. US English, as benched (en-IN scored the same). An interview uses it only if installed, warmed with a second of silence first (`modelRetention: .processLifetime` keeps it loaded); preparation never installs it, for the same reason it never downloads. Whether `SpeechAnalyzer` asks for speech-recognition permission inside an app is unknown (the bench ran it from the CLI, unprompted); the app's Info.plist carries `NSSpeechRecognitionUsageDescription` so that, if it does, the prompt appears instead of the app being stopped for a missing description.
- **Stand-ins, in the bench's order: v2, Ultra, v3.** A chosen model that isn't on disk is replaced by the best one that is, with a warning on the setup screen. Apple's is never a stand-in; with no Parakeet model on disk the start is blocked on the chosen one.
- **Unknown names read as v2.** The settings overlay fills missing keys, but a value it doesn't know (a later build's recogniser, one dropped) would fail the whole file, so `TurnRecognizer` decodes leniently, the one enum in the settings that does.

## The mouth

### Engines

PocketTTS stays the default: 24–31 ms to first audio, 4.2–4.9× real time, and it is the only fast engine that can clone a voice. Phonon's numbers are better on paper (8–10 ms to first audio, 19–23×), but it starts with 120–170 ms of silence, its first load took ~50 s (download and ANE compile), it can't clone, and its naturalness needs a listening test that hasn't happened. All four engines were perfectly intelligible to Parakeet TDT on the bench sentences (WER 0.000 each), which rules out mumbling but says nothing about how human they sound.

Every engine is warmed up with one throwaway sentence: the first PocketTTS synthesis after loading took 2.3 s (CoreML specialisation), Kokoro's 1.1 s.

**Per sentence, not per session.** FluidAudio's `PocketTtsSession` keeps the voice prefill and the Mimi decoder state across sentences. Measured: session creation 4–6 ms and first frame ~35 ms, the same as a one-shot call. It would make sentence joins smoother, but frames carry the session's utterance index, which complicates mixing cached sentences into a live line. Worth revisiting if joins sound clicky.

### When a voice fails

Rejected: logging a sentence whose synthesis threw and reporting it as heard, because the line then ends `completed` with every sentence's text, so the transcript, the talker's history and the report say the interviewer said things the candidate never heard, and the interviewer just goes silent. Real causes are mid-interview runtime errors: CoreML/ANE failures, PocketTTS "generation exhausted the KV cache" (possible after some audio), models disappearing. So:

- **The system voice says the sentence again, whole.** It needs no download and doesn't throw. If the first voice failed partway, a few repeated words in another voice beat a sentence that stops. The user is told once (`AudioIO`'s problems, which the ears forward as a notice). Its audio isn't cached under the first voice's key.
- **A line ends `completed` only if every sentence made a sound.** Otherwise its heard text is what actually played: a sentence with no audio is skipped, and a sentence that stopped partway counts only the words its audio could have covered at the voices' pace (0.065 s per character).
- **`started` comes from the first sentence that has audio.** Rejected: taking it from the first sentence only, because a silent first sentence then hides the whole line: no `started`, no progress, and a barge-in during sentence two reports nothing heard, which makes the engine treat it as an unheard reply and drop a line the candidate heard.

### Phrase cache

Stock lines (backchannels, "Take your time", time warnings, every dossier hint and clarification) are rendered once at interview start and played with zero synthesis. Keys keep case and punctuation, because "Okay." and "Okay?" are spoken differently. Disk writes go to a temporary name and are renamed into place, so a crash never leaves a truncated file. The memory tier is 32 MB (≈ 6 minutes of 24 kHz audio). Live sentences go into memory only: the talker repeats "Okay." a lot, but the disk shouldn't fill with one-off lines.

### Playback

Every buffer is scheduled at an explicit sample time, never earlier than 30 ms past the render position. Then "how far has playback got" maps exactly onto (line, sentence, offset), including gaps where synthesis fell behind. `started` is back-dated to when the first audible sample played, not the tick that noticed it.

**Leading silence is trimmed while streaming.** The first sentence of a line keeps 30 ms before its first sound, later sentences up to 150 ms (a natural gap). Kokoro pads every sentence with ~400 ms of silence and Phonon with 120–170 ms; at the start of a line all of that is latency.

**Heard text** is estimated, not measured: TTS speaks at an even pace and the engine only needs roughly where a line was cut. `stop` counts half the 50 ms fade as heard; the fade's volume steps are quadratic so most of the drop is early and the cut sounds intentional.

**A line whose audio the player isn't moving through ends after 1 s.** While the engine is down (a restart that failed), the player's position is nil and no line ever reaches its end: no `finished` arrives, so the engine would hold the line open forever, and for the intro the problem statement would never be shown. Such a line ends `completed` with its full text: it is on screen, and reported unheard it would drop out of the transcript and the talker's history, and so would every line after it.

### Speaking speed and pauses

PocketTTS has no speed control. So the mouth changes the pace itself, in one place for every engine and for cached phrases: `LocalSpeechOutput` keeps each sentence's audio as it arrives and stretches it (`TimeStretcher`), resamples it and schedules it only as the speaker nears it, then flushes the stretcher and the resampler at the sentence's end.

- **Settings → Voice → Interview speaking speed**: Slower, Normal, Faster (0.85, 1, 1.15), for interviews and help, with no added pause. The voice sample plays at it.
- **A lesson has its own speed, in the room** (`LessonSpeed`, 0.75× to 2×, like a video player's; docs/mac/ui.md). It is a slider in steps of 0.05; the keys move it by a quarter, landing on whole quarters. 1× is the voice's own pace, about 185 words a minute with 0.32 s more between the sentences of a line; 0.8×, about 150, is a classroom pace. At speed s the rate is s and the pause 0.32/s (`SpeakingPace.lesson`), and the teacher's beats scale too (docs/mac/modules/core.md). The speed is kept in the settings for the next lesson. The interview setting plays no part in a lesson.
- **A change is heard within 0.3 s, mid-sentence, as in a video player** (`setPace`). Synthesis runs well ahead of the speaker, so audio stretched as it arrived would already be scheduled at the old pace for the rest of the reply. So the engine's audio waits, and every tick stretches and schedules it 20 ms at a time until it reaches `aheadSeconds` (0.3 s, ten ticks, so a late tick never runs the player dry) past the render position. Only the monitor does this once a line has begun (a line's first audio is scheduled as it arrives, so the line starts at once), and it runs at high priority, on Windows on a thread of its own: on a Windows VM held to two cores, a thread-pool tick ran up to 262 ms late and a producer preempted while holding the output's lock stalled the monitor for 0.6 s, and both cut gaps of 40–240 ms into a lesson. On Windows the voice's synthesis has a thread of its own too and the app raises the thread pool's floor: with two cores the pool ran short and finished audio waited up to a second for a thread to hand it on. Each piece is stretched at the pace of the moment: a sentence at the voice's own pace passes through until the pace changes, then gets a changeable stretcher that follows every change from its next frame. Heard text spreads a sentence's words evenly over its scheduled audio, so in the one sentence a change lands in it may be a word or two off; the next sentence is exact. A line whose player stopped rendering ends once its sentences are made, whether or not they were scheduled.
- **WSOLA, not a resampler and not `AVAudioUnitTimePitch`.** Playing faster or slower by resampling moves the pitch. `AVAudioUnitTimePitch` sits after the player, so the player's sample times (heard text, the level meter, `started`, barge-in) would no longer be the speaker's. Stretching before scheduling keeps all of that exact: the timeline only ever holds stretched audio. WSOLA is plain arithmetic, so the Windows twin is line for line, and on speech it keeps the voice's pitch with no phasey sound (30 ms Hann frames every 15 ms, each shifted up to 7.5 ms to where it best continues the last).
- **A sentence starts only with a cushion it can play through.** The voice is made while it plays, so the speaker breaks up wherever it catches up with the engine. A sentence's first audio waits until what is already scheduled ahead of it, its lead-in and pause, and the sound already made (at the pace) cover the longest wait between its pieces, plus what the speaker would gain on the engine over the rest of the sentence, plus the scheduling lead and two ticks. How fast the engine makes speech is learned from every sentence it made (`SynthesisSpeed`, kept by the speech stack across sessions; before any, the longest wait is guessed at 0.15 s) and checked against the sentence's own pieces so far. A fast computer starts at once. A slow one starts a line a little later. One that makes speech more slowly than the pace plays each sentence once it is all made, so it pauses between sentences and never breaks inside one, and says once that a slower speed would play without the pauses. Started on Pocket TTS's 160 ms first piece with 320 ms to wait for, a line broke 15 to 20 ms after its first syllables on a Windows VM held to two cores, which made speech about three times faster than it played; at a lesson's 1.5× or 2× a PC needs more than that. Windows hands Pocket TTS's audio on two frames at a time, which halves the wait; the Mac's comes every frame. A line the voice broke up in, or whose start waited for its cushion, is logged with the breaks, how fast the voice was made and the speed.
- **Stretched at the engine's rate**, before the resampler: PocketTTS's 24 kHz is half the samples to search of the player's 48 kHz. About 40 ms per second of speech in a debug build, so it never holds synthesis back.
- **The pause is a gap on the timeline** (`PlaybackTimeline.reserve(gap:)`), before a sentence's first audio, so the silence is scheduled, not padded audio: heard text and the level meter see it as silence.
- **Heard text needs nothing new**, since chunk offsets are in stretched samples; only the length guessed for a sentence still being synthesised is divided by the speed.

Measured with `opengrind say --save --speed normal` and `--learn` at 1× (the mouth on an offline engine rendered in real time), eight lesson lines (206 words) with PocketTTS (Alba), release build: 197 words a minute at Normal in an interview, 150 in Learn (0.85 gave 160, hence 0.8). Single lines range 154–236 at Normal: PocketTTS's own pauses vary with the sentence. The pitch track's median (autocorrelation, 4 Hz steps) stayed at 174–190 Hz at both paces, and no sample-to-sample step is larger than in the unstretched audio. The room's speed on the same lines (`say --learn --speed`): 152 words a minute at 1×, 305 at 2× (the voice at 1.6 of its own pace, WSOLA compressing), with the pitch median at 167–195 Hz at both.

### Voice level

Sam's orb moves with the voice (docs/mac/ui.md § Sam's orb). `VoiceLevelMeter` measures it:

- **Recorded at scheduling, read at playing.** `AudioIO.schedule` hands every buffer to the meter with the player sample time it will play at, and the meter keeps the energy in 5 ms frames on that timeline (an 82 s ring). The reading looks up a 30 ms window centred on where the speaker is: the render position, moved on by host time since that render, less `outputPresentationLatency`. Synthesis is no guide to timing: PocketTTS runs ~5× real time and Kokoro renders a sentence whole, so audio is scheduled up to seconds before it is heard.
- **Reads 60 ms ahead of the speaker.** A frame drawn now is on screen ~20 ms later, and the 60 ms attack takes ~40 ms to reach half of a step; the audio for both is already scheduled, so looking ahead puts the smoothed rise on the sound. A test pins the half-rise on screen within 25 ms of the onset. The orb's own spring adds roughly another 20 ms, left in for the feel of mass.
- **Attack 60 ms, release 240 ms** (the design's numbers), −42…−12 dBFS onto 0…1. A PocketTTS line (Alba) averages 0.6 while playing and peaks at 0.93–0.99; −50…−14 is rejected: it averaged 0.68 and left too little headroom for stressed syllables.
- **A lead-in**: over the 250 ms before sound that follows silence, `anticipation` rises to 1; once the sound starts it hands over to the level. Only the scheduled audio makes this possible.
- **Published at 60 Hz on its own queue**, not through the engine: the reading sits behind a lock that the orb's render thread reads each frame. A 60 Hz value in `EngineSnapshot` would have redrawn the room's SwiftUI views 60 times a second. The timer runs only while audio is scheduled or the level is still falling, then stops itself.
- **One meter per interview**, owned by the session so the room can hold it before the audio engine exists; `AudioIO` makes its own when given none (voice samples, the CLI).
- **Every voice is covered.** PocketTTS, Kokoro and the system voice all reach the speaker through `AudioIO.schedule` (the system voice renders with `AVSpeechSynthesizer.write` into buffers, for the echo canceller's sake), and so does the fallback voice for a failed sentence. The no-level case the orb handles (speaking without a level) only happens with supplied speech ports: the tests and the demo.
- **The timeline restarting** (a stop, a device change, voice processing switched on) clears what was recorded; the level falls away from where it was rather than snapping to zero.

**Latency, measured and not.** On the offline engine the meter's position tracks the player's render position exactly (tested). On a device it depends on `outputPresentationLatency`. A CoreAudio property probe (no audio started) of the MacBook Pro speakers reads a device latency of 1.25 ms, a safety offset of 1 ms, a stream latency of 14.4 ms and a 10.7 ms IO buffer. The prepare-only probe in § AudioIO read 1.25 ms for `outputPresentationLatency`, which suggests the stream latency isn't in it: if so, the level (and `started`, and heard text) run about 15 ms early on the built-in speakers. Under a 60 Hz frame and smaller than the smoothing, so it was left. Bluetooth, where latencies are 150–250 ms, has never been measured; whether `outputPresentationLatency` covers it is the open question for the orb's sync there.

### Voice samples

"Play sample" (Settings → Voice, the setup screen) plays the interviewer's opening line through an interview's own mouth: `SpeechStack.voice(for:)` picks and warms the engine, falling back to the system voice exactly as an interview would, and `makeSampleOutput` puts a `LocalSpeechOutput` on a fresh `AudioIO`. The same engine instance is kept for interviews, so a sample also warms the voice for the next one.

- **A second audio engine is fine here.** The one-engine rule is for the echo canceller's reference, and nothing is listening during a sample: the app refuses samples while an interview is open, and setup stops one before starting.
- **It can't open the microphone.** `AVAudioEngine` creates its input node only when `inputNode` is first read, and `AudioIO` reads it only in `startCapture` and `stopCapture` (behind `capturing`), which a sample never calls. So no microphone prompt and no VPIO.
- **The line is the engine's `introFallback`** with the interviewer's name: the real intro is written by the talker each time, so this is the only opening Sam actually says word for word. Its sentences aren't kept in the phrase cache (one-offs).

### Cloned voices

Settings → Voice → Add a voice makes a PocketTTS voice from a recording: `VoiceClip` checks and cuts the clip, `SpeechStack.cloneVoice` fetches the encoder once and encodes it, and `PocketTTSEngine.cloned(from:)` speaks with it.

- **Ten seconds, whatever the docs say.** FluidAudio's docs give 1–30 s; `mimi_encoderv2` takes exactly 240,000 samples at 24 kHz and truncates the rest without a word. Handing it a long upload would clone from its first 10 s, often an intro, a jingle or someone else. So recordings stop at 10 s, and a longer upload gets a 10 s window the user moves along a waveform and previews before cloning.
- **Under 3 s of speech is refused** (FluidAudio accepts 1 s): there is too little voice to copy. "Silent" and "too quiet" are judged on 20 ms frames: speech is a frame above −45 dBFS, too quiet is the 95th-percentile frame under −38 dBFS (a quiet room sits near −60, speech a hand's width from a laptop's microphone at −30 to −15). These thresholds came from reasoning and synthetic speech, not real recordings.
- **Trimmed and levelled before it is saved.** Silence off both ends (0.15 s kept), because a recording starts with the click of the button and every silent second is a second of voice the encoder doesn't hear. Peaks raised to −1 dBFS by at most 20 dB, never lowered. Whether loudness carries into the clone wasn't measured; levelling is the cheap way not to find out from a quiet clone.
- **Recorded through a plain input tap,** like the level meter, not `AudioIO`: voice processing's noise suppression and automatic gain would be cloned along with the voice, and VPIO would duck other audio for nothing. The microphone opens on Record and closes at Stop, Cancel or the 10 s mark.
- **The clip is saved as 24 kHz mono WAV under `voices/clones/<id>.wav`**, and the embedding cached beside the other voices as `voices/clone-<fingerprint>.bin`, keyed by the clip's bytes. The phrase cache is keyed the same way, so stock lines are rendered once per clone and a re-recorded voice never plays the old one's cached lines. Deleting a voice deletes its clip and embedding; its phrase renders stay (the cache's files are named by a hash, with no index by voice), a few MB at most.
- **An interview never downloads the encoder.** It is fetched with progress when a voice is made; at interview time a clone loads its cached embedding. If that is gone and the encoder isn't on disk, the interview speaks in Alba and says the voice needs re-making, by the same rule that keeps interviews from starting a 500 MB download.
- **The encoder is fetched by `ModelManager` (`.voiceEncoder`), not by FluidAudio's `cloneVoice`**, which downloads it on first use with no progress. Same place on disk, so FluidAudio finds it and loads it lazily.
- **Measured** (M5 Pro, debug build, `opengrind say --clone`): encoder download 44.4 MB in 4.3 s; PocketTTS load 0.9–2.9 s; first clone 0.4–1.4 s including loading the encoder, then 0.01 s; cached embedding plus warm-up line 0.13–0.31 s; first audio 32–44 ms, 4.8–5.0× real time. Clones of `say`'s Samantha and Rishi (en-IN) kept their median pitch (174 → 174 Hz, 116 → 119 Hz, where Alba is 136 Hz) and Parakeet TDT transcribed the cloned line with no errors. That proves the pipeline carries a voice, not that it sounds like the person: nobody has listened.

### Voices

The app offers 16 of PocketTTS's own voices, in a chosen order: **Michael** (the default) and **Eve** first, as the default male and female voice, then Jane, Alba, Bill Boerst, Caro Davy, Peter Yearsley, Stuart Bell, Anna, Azelma, Charles, Eponine, Fantine, George, Paul and Vera. Jean is not offered: its corpus is non-commercial only.

- **The settings value is PocketTTS's own file name** ("bill_boerst"). `PocketTTSEngine.Voice.named` maps a name in `PocketVoices.retired` (Jean) to Michael, so a saved setting keeps speaking. A name PocketTTS has but the list doesn't offer (Marius, …) still works, and the picker shows it as "Default".
- **Nothing is bundled.** Each voice file (~0.5 MB) downloads on first use, as Kokoro's do, so a first interview needs the network once. If the voice can't load, an interview falls back to the system voice, as for any engine that fails.
- **The Female and Male labels come from the voices' names**; nobody has checked them by ear.
- **Kokoro's list was picked** after hearing all 32 v1.0 voices that speak English (`build/kokoro-samples`, gitignored): Heart (default), Alloy, Nova, Sky; Adam, Echo, Fenrir, Onyx, Puck; Alice, Lily (British); Daniel, George (British); Beta, Omega (Hindi voices reading English with an Indian accent). Bella, Nicole, Sarah, Michael, Emma and Lewis were dropped. Each pack (~0.5 MB) downloads on first use; a first interview in a voice not yet fetched needs the network.

### "Hmm" is shown, not said

Listeners heard "Hmm" said as "H-M", "him" or "ammm". Eighteen spellings ("Hm.", "Hmmm…", "Mm.", "Mmm.", "Mmmm.", "Mm-hm."…) were rendered with every voice the app lists and run back through Parakeet TDT v2 (`opengrind bench pronounce --raw`): none came out as a hum for every voice, nor for every PocketTTS voice alone. The best, "Mmmm.", was heard as a hum in 8 of 24 PocketTTS takes and by 2 of 15 Kokoro voices; any spelling with an H was read as the letters "H M" in about half the PocketTTS takes, and Kokoro made words of them all ("Emerald", "Tell me"). So `SpokenTextNormalizer` leaves "Hmm" out of what is said, wherever it stands and whoever wrote it (the talker, the opener rotation); the caption and the history keep it, and a line that is only "Hmm." makes no sound and ends at once.

### "Mm-hm" is said "Okay"

"Mm-hm." has the same problem (it is heard as "men men"), and a stock line is worse off than a live one: its one take is cached and replayed for good. So nothing the engine says is "Mm-hm": the backchannel takes turns between "Okay." and "I see.", and the prompts suggest plain words. `SpokenTextNormalizer` says a "Mm-hm", "Mhm", "Uh-huh" or capitalised "Mm" a model still writes as "Okay" (the caption keeps it; a lower-case "mm" may be millimetres, so it stays). The plain words were recognised in 20–24 of 24 PocketTTS takes and 36–45 of 45 Kokoro takes. The cache needs no clearing: the keys are the new text, so the old renders are never asked for.

## AudioIO

- **One engine, VPIO on**, so the player's audio is the echo canceller's reference. Voice processing can only change with the engine stopped; enabling it on the input node also turns the output node into VPIO.
- **Ducking**: VPIO ducks other apps' audio by default. `(enableAdvancedDucking: false, duckingLevel: .min)` is the least the API allows; it can't be turned off.
- **Channel 0**: with voice processing on, macOS can report more than one input channel; channel 0 is the processed voice.
- **Tap, not `AVAudioSinkNode`.** A sink node would deliver smaller buffers on the real-time thread, shaving up to one tap buffer (~10 ms) off onset latency. The tap is the path Apple's voice-processing samples use, and the sink node's behaviour with VPIO couldn't be verified without opening the microphone.
- **Resampling** to 16 kHz at mastering quality: a 12 kHz tone at 48 kHz comes out below −46 dBFS RMS (no aliasing), streaming in odd block sizes matches one-shot conversion to 1e-5, and it costs ~5 ms per second of 48 kHz audio fed in 10 ms blocks (0.5% of one core).
- **Output route**: the headphone jack switches the built-in device's *data source* (`'hdpn'`) rather than adding a device. Bluetooth counts as headphones (AirPods are the likely case); a Bluetooth speaker misclassified as headphones only costs some barge-in caution, VPIO still runs.
- **Output latency** is the player's `outputPresentationLatency`: everything downstream of it, device included. Rejected: adding the output node's `presentationLatency` to that, because it is the device latency again (Apple's header says so; a prepare-only probe read 1.25 ms for each on the built-in speakers). Harmless there, but on Bluetooth, the route where barge-in is quickest, it puts `started` and progress one device latency late and under-credits the heard text at a barge-in.
- **Device changes.** On `AVAudioEngineConfigurationChange` the graph is rebuilt: tap removed, engine restarted, tap reinstalled with the new format. The player restarts on a new timeline, so a line playing then is reported finished with what was heard so far. What the caller asked for (running, capturing) is kept apart from what the engine is doing, because clearing both on a failed restart would ignore every later change, and the microphone would never come back. A restart that fails is retried after 0.3, 1, 3, then every 10 s, and on every later change. A microphone that won't come back while the engine runs waits for the next change instead, since each attempt stops the engine to switch voice processing on. If switching voice processing on fails, the engine is restarted without it before the error is reported, so the interviewer isn't silenced along with the microphone.

## Models: where they come from and where they live

| Model | Source | On disk | Size | First load |
|---|---|---|---|---|
| Silero VAD 256 ms v6.2.1 | FluidAudio | `~/Library/Application Support/FluidAudio/Models/silero-vad/` | 1 MB | 5 s incl. download |
| Parakeet EOU 120M, 160 ms | FluidAudio | `…/FluidAudio/Models/parakeet-eou-streaming/parakeet-eou-streaming/160ms/` | ~220 MB | 31 s incl. download |
| Parakeet TDT 0.6B v2 (v3 is a choice) | FluidAudio | `…/FluidAudio/Models/parakeet-tdt-0.6b-v2/` (v3: `…-v3/`) | 443 MB (v3 461 MB) | v3: 47 s incl. download |
| Parakeet Ultra (a choice in Settings) | FluidAudio | `…/FluidAudio/Models/parakeet-ultra/` | 614 MB | not timed |
| Parakeet CTC 110M (boosting, off; bench only) | FluidAudio | `…/FluidAudio/Models/parakeet-ctc-110m-coreml/` | 98 MB | 27 s incl. download |
| Smart Turn v3.2 fp32, Core ML | in the app, converted by `tools/smart-turn-coreml` | `OpenGrind_OpenGrindAudio.bundle/SmartTurn/` | 31 MB | 52–128 ms, nothing to download |
| PocketTTS 100M (v2.1, Kyutai's `english_2026-10` pack) | FluidAudio | `~/.cache/fluidaudio/Models/pocket-tts/` | 530 MB | 38 s incl. download |
| Kokoro 82M (ANE) | FluidAudio | `~/.cache/fluidaudio/Models/kokoro-82m-coreml/` + `kokoro/` | 91 MB | 62 s incl. download |
| Phonon 31M (optional) | FluidAudio | `~/.cache/fluidaudio/Models/pocket-tts/phonon/` | 175 MB | ~50 s incl. download and ANE compile |
| Mimi encoder (voice cloning only) | FluidAudio's repo, fetched by `ModelManager` | `~/.cache/fluidaudio/Models/pocket-tts/mimi_encoderv2.mlmodelc` | 44.4 MB | 4.3 s download; 0.4–1.4 s to load on the first clone |

FluidAudio reports download progress for Silero, EOU and TDT; its TTS and CTC loaders don't, so those show indeterminate progress. Streaming recognisers are stateful, so each input gets its own; batch models are shared.

## Measured numbers

Release build (`swift test -c release -Xswiftc -enable-testing`), warm models, M5 Pro; debug-build figures in brackets where they differ meaningfully. CoreML and ONNX Runtime do the heavy lifting, so most numbers barely move between builds; our own Swift (the log-mel extractor) does. Reproduce with `OPENGRIND_AUDIO_MODELS=1` and the `BenchmarkTests` suite, which prints these tables.

**TTS** (four bench sentences of 0.75–4.9 s of audio; "first audible" assumes playback starts with the first piece):

| Engine | First audio | First audible | Real-time factor | Intelligibility (TDT WER) |
|---|---|---|---|---|
| PocketTTS 100M (alba) | 24–31 ms | 24–31 ms | 4.2–4.9× | 0.000 |
| Phonon 31M (default voice) | 8–10 ms | 128–168 ms | 19–23× | 0.000 |
| Kokoro 82M (af_heart) | 76–210 ms | 463–540 ms | 18–21× | 0.000 |
| System (Samantha, compact) | 243–312 ms | 245–312 ms | 2.9–12× | 0.000 |

Real-time factor is audio seconds per compute second: PocketTTS at 4–5× synthesises a 3 s sentence in ~0.65 s, well ahead of playback.

**Recognition** (one PocketTTS-rendered sentence of 22 words, repeated for the longer rows):

| | Audio | Time | WER |
|---|---|---|---|
| Parakeet EOU 160 ms, compute per 80 ms hop | 5.1 s | median 4 ms, max 20 ms | 0.000–0.091 |
| Parakeet EOU 320 ms, compute per 320 ms hop | 5.1 s | median 5 ms, max 29 ms | 0.000–0.045 |
| Parakeet TDT v3 re-decode | 5.4 s | 44 ms [55] | 0.000 |
| Parakeet TDT v3 re-decode | 16.3 s | 139 ms [153] | 0.000 |
| Parakeet TDT v3 re-decode | 32.5 s | 124 ms [192] | 0.000 |
| Parakeet TDT v3 re-decode | 65.0 s | 214 ms [290] | 0.000 |
| TDT v3 + CTC vocabulary boost | 5.4 s | 155 ms [336] | 0.091 |
| TDT v3 + CTC vocabulary boost | 16.3 s | 334 ms [804] | 0.091 |

(The streaming WER varies between runs because PocketTTS samples at temperature 0.7; both chunk sizes misheard one word in some runs.)

**Turn detection:**

| | Time |
|---|---|
| Silero VAD, one 256 ms window | 0.20 ms |
| Whisper log-mel for 8 s | 0.4 ms [1.3–1.5] |
| Smart Turn fp32, 1 / 2 / 4 / all threads | 16.6 / 13.0 / 11.5 / 9.2 ms |
| Smart Turn int8, 1 / 2 / 4 / all threads | 31.5 / 15.7 / 14.2 / 12.4 ms |
| Smart Turn fp32 on Core ML (what the app ships): all / CPU | 2.3 / 6.1 ms |

**The ears in real time** (speech fed at wall-clock pace, concurrent analysis as on the microphone, "Can I assume the input fits in memory?"):

| Stage | Release |
|---|---|
| speech onset → `speechStarted` delivered | 142 ms |
| speech onset → first `partial` | 352 ms |
| end of speech → `paused` delivered | 233 ms |
| `paused` → `turnScore` (Smart Turn) | 15 ms |
| `paused` → `transcript` (TDT) | 47 ms |
| `paused` → raised `turnScore` (end of utterance) | 105 ms |

Onset delivery varies run to run between ~100 and ~150 ms with where the onset falls against the 64 ms Silero hop and the 20 ms feeding blocks. So from the candidate's last word, the engine has the pause after ~0.23 s, Smart Turn's verdict ~15 ms later and the accurate transcript ~50 ms after the pause: the "candidate stops → pause detected 100–250 ms" and "re-decode ~50–150 ms" rows of the architecture's latency budget hold.

## Quirks we hit

- **Silero lets go late.** FluidAudio's unified 256 ms model scores a window 1.0 when only its first 80 ms is speech, and 0.90 when its last 70 ms is.
- **Silero on digital zeros scores 0.10–0.21**, not 0.
- **Smart Turn int8 is chaotic**; its output is named `logits` but is a probability; the reference normalises over the zero padding (normalising only the real audio would change every score for turns under 8 s).
- **vDSP can't do a 400-point FFT.**
- **FluidAudio's end-of-utterance flag is sticky** until `reset()`, and with the default 1280 ms debounce it arrives far too late for turn-taking; we use debounce 0 and our own timing.
- **"320 ms" EOU chunks are 630 ms windows** with a 320 ms hop; the first partial needs 630 ms of audio.
- **The streaming recogniser's partials are lower-case and unpunctuated**; TDT's are cased and punctuated.
- **FluidAudio's TDT rejects audio under 0.3 s.**
- **FluidAudio stores TTS models in `~/.cache/fluidaudio`** on macOS, not Application Support (deliberately, per its source), and the EOU models end up under a doubled `parakeet-eou-streaming/parakeet-eou-streaming/`.
- **First inference is slow** for every CoreML model (PocketTTS 2.3 s, Kokoro 1.1 s).
- **Kokoro pads each sentence with ~400 ms of silence**; Phonon ~120–170 ms; PocketTTS's first frame already has sound.
- **Kokoro throws on text with no phonemes** ("produced no phonemes for input '-'"); PocketTTS renders anything. The talker's output filter already drops sentences without a letter or digit.
- **PocketTTS one-shot streaming pads short texts**: "Okay." was 1.36 s through `synthesizeStreaming` on the first measurement (0.80–0.88 s later) and 0.80 s through a session.
- **The system voice renders the whole utterance before the first buffer** (200–320 ms), so it streams in name only. `AVSpeechSynthesizer.write` always ends with a zero-length buffer, even for '.', '—' and '?'.
- **After `engine.stop()`, `player.lastRenderTime` is nil**, so a stopped engine looks like a player that never started; `player.play()` on it doesn't crash.
- **The output node's `outputPresentationLatency` equals its `presentationLatency`** (nothing is downstream of it), which is why adding both counts the device latency twice.
- **Vocabulary boosting deletes words** next to matched terms, drops plurals and full stops when it rebuilds the text from word timings, and turns TDT's "O of n" into "O o of n".
- **CTC aliases are text only.** The CTC model scores a term's canonical text; aliases only widen the string match. A term whose canonical text is notation ("O(n)") or an identifier (`maxProfit`) is scored as something nobody says.
- **Apple's `SpeechTranscriber` ignores contextual strings**; `DictationTranscriber` uses them. en-IN and en-US gave identical `SpeechTranscriber` text.
- **macOS's Aman and Tara voices are listed twice by `say -v '?'`**; `say -v Aman` picks one, and the bench uses whatever it picks.
- **One `AVAudioFile.read(into:)` of a file's whole length can stop short.** A 141,840-frame float WAV read back as 141,312 frames, its last partial 2048-frame block missing (found by the clip's round-trip test). `AudioFileReader.readMono` reads in chunks until the end; a single read loses up to ~40 ms of a file's end (the bench's files, uploads).
- **The voice encoder's input is fixed at 10 s** (see § Cloned voices); FluidAudio's docs say 1–30 s.

## Roads not taken

| Option | Why not |
|---|---|
| Silero alone for voice activity | Pauses land 256–320 ms after the last word even with four streams. |
| Energy alone | Typing and room noise start turns. |
| One Silero stream | Onset confirmation up to 200 ms slower; four streams cost ~1 ms of ANE per 256 ms. |
| Waiting for EOU before emitting the score | Adds ~300 ms to every turn; emitting twice costs nothing. |
| A tap on the player node for the voice level | Its blocks are tens of milliseconds long and run ahead of the speaker by the output latency; measuring at scheduling keeps 5 ms resolution on the timeline that playback position already maps exactly. |
| The voice level in `EngineSnapshot` | A 60 Hz value through the engine's snapshots redraws the room's SwiftUI views 60 times a second, for one view that draws on its own thread. |
| Levels computed at synthesis time and replayed by wall clock | Synthesis runs seconds ahead and stalls unpredictably; only the player's position says what is being heard. |
| Smart Turn int8 (the "CPU" model) | Chaotic output, and slower on Apple silicon. |
| FFT by zero-padding 400 → 512 | Different bins; parity with the trained front end lost. |
| Vocabulary boosting on the critical path | +110–280 ms per 5 s turn and dropped words; on the interview bench no setting beat plain TDT without rewriting ordinary words into terms. |
| Fluid Speech Pro or Mini as the re-decode | Pro tied v2 on the bench (88.3% of key terms against 88.4%) and Mini lost. Worth re-running on recorded answers, where its claimed gain on noisy speech would show. |
| Parakeet TDT v3, Ultra or Bark 3.0 as the default re-decode | v2 was as good or better on the interview bench, best on complexities and the Indian-English voices. v3 and Ultra are choices in Settings; Bark 3.0, worst everywhere, isn't. |
| Apple SpeechAnalyzer as the default | 70% of key terms against TDT's 90%, contextual strings ignored by `SpeechTranscriber`; `DictationTranscriber` uses them but is slower and no better. `SpeechTranscriber` is a choice in Settings, its row saying how far behind it is. |
| A text fix-up for notation ("OFN" → O(n)) | Five terms in 1,344, tuned on the data it was scored on; the slips went into the prompts' list. |
| Parakeet EOU at 320 ms chunks | Partials 0.3 s later, end-of-utterance 0.8 s later. |
| A second `AVAudioEngine` for playback | The echo canceller would lose its reference. |
| `AVAudioSourceNode` for TTS instead of a player node | Sample-exact fades and positions from our own render callback, but real-time-safe Swift is fragile and the player node with explicit-time scheduling measured exact enough in offline tests. Kept as the fix if fades ever click. |
| PocketTTS sessions per line | No first-audio gain measured; complicates mixing cached sentences. |
| Re-decode only the new audio at every pause | Loses cross-pause context and punctuation; whole-turn re-decode is ≤ 200 ms up to 30 s. Used only beyond the window (30 s, or less on a slow machine). |
| Stopping a re-decode as soon as the speaker goes on | Its text is the next decode's anchor; without it a long turn's decodes start from far back on a slow PC and miss the wait. |
| Measuring the decoder's speed at warm-up | A decode of silence at load, under the load's own contention, says less than the turn's own decodes, and the window matters only after one of those has finished. |
| Yielding `[Float]` from the tap into an `AsyncStream` | A lock and an allocation per callback on a CoreAudio thread. |
| Phonon as the default voice | Faster, but no cloning and unheard by a human here. |
| Re-anchoring the clock on `graphRebuilt` | Not ordered with the audio: it goes out on another queue after capture has restarted. |
| Detecting a capture gap inside `SampleClock` (all recent bounds above the minimum) | Stamps early until enough recent bounds pile up; the restart is known exactly where capture starts. |
| Retrying only the rest of a sentence after a voice fails partway | Which words the audio covered is only an estimate; repeating a few is safer than dropping some. |
| A stalled line reported unheard (`""`, not completed) | The engine drops an unheard line from the transcript and history; with the engine down that would be every line. |
| Recording a voice to clone through `AudioIO` (VPIO on) | Noise suppression and automatic gain would be cloned with the voice; the level meter's plain tap is enough. |
| Cloning an upload whole (`cloneVoice(from: URL)`) | The encoder silently keeps the first 10 s. |
| A clone that won't load falling back to the system voice | PocketTTS is fine; only the recording is missing. Alba keeps the interview on the fast engine. |

## Notes for the engine and app (contract semantics)

Not contract changes (the port types are unchanged), but what the engine and its tests should know:

1. **More than one `turnScore` per pause.** The first is Smart Turn's; a second, higher one may follow 80–90 ms later when Parakeet's end-of-utterance arrives. Both carry the pause's time. Treat the latest score for the latest pause as current.
2. **`turnScore.at` and `transcript.end` are the pause's time** (when the silence began), so they can be matched to `paused(at:)`.
3. **No score or transcript for a pause that ended** (speech resumed, or `commitTurn`).
4. **`commitTurn` while the candidate is speaking** starts the new turn at the onset of the current stretch and emits a fresh `speechStarted`.
5. **`speak` returns once the line is queued**; lines play in order; completion comes as events.
6. **`started` is the first audible sample of the line**, from whichever sentence has one, back-dated to when it played.
7. **`stop(id: nil)` stops the current line and discards queued ones**; `finished` for the stopped line comes before the fade.
8. **`finished(completed: false)` can arrive without a `stop`**: a sentence no voice could say. Its heard text is what played, and may skip that sentence, which a prefix of the display text can't express ([limitations](#limitations-and-next-steps)).
9. **`finished(completed: true)` can arrive without a `started`**: the engine isn't rendering and the line was delivered as text.
10. **Voice failures and engine restarts that fail are reported as `AudioIO` problems**, which only the ears forward to the engine. In text-in, voice-out mode nothing observes them yet.
11. **Route:** `AudioIO.route` and its `.routeChanged` events, not part of `SpeechInput`.
12. **`setInterviewerSpeaking`** only raises thresholds; the ears never stop listening (barge-in needs them). The engine calls it only when echo can reach the microphone, so never on headphones.
13. **Questions:** Smart Turn under-scores yes/no questions (rising end). A transcript ending in "?" deserves its own weight in `TurnPolicy`.

## Testing

Unit tests need no models and no devices: playback runs on the offline engine rendered in pseudo real time, and the ears are fed from files or injected samples. `OPENGRIND_AUDIO_MODELS=1` adds the integration and bench tests on the real models, never the microphone; PocketTTS renders at temperature 0 there, because at 0.7 its prosody is sampled and turn scores moved between runs.

Never covered by tests, because tests must not open the microphone or a device: the live microphone path, VPIO, route listeners firing, device-change rebuilds on real hardware, and output latency (every node reports 0 on the offline engine), so the voice level's alignment with a real speaker. The restart retries and the capture-gap marker are tested through test hooks and the capture loop on its own.

## Limitations and next steps

- **Verify the live path by hand**: VPIO's channel layout, actual tap buffer sizes, residual echo on speakers, the ducking setting, a device change mid-line, a restart that fails and recovers, the latency on AirPods. None of it has run against a real microphone.
- **A restart that keeps failing because VPIO wants an input device that's gone** is retried forever without trying the engine without VPIO; unseen so far, so not handled.
- **Heard text is a prefix model.** The engine maps heard words onto a prefix of the line's display text, so "sentence 1, sentence 3" after an unspeakable sentence 2 maps onto sentence 1 and the start of sentence 2. Rare, since the system voice stands in.
- **Port changes worth making** (not made yet): a `PlaybackEvent` for a voice failure or a playback outage, so the engine can say "the voice failed" or "showing lines as text" itself instead of the ears' problem notice; and `SpeechIO` forwarding `AudioIO` problems in every mode.
- **Tune on real recordings.** Every threshold (energy margin, Silero thresholds, 200 ms pause, EOU weight) was set from TTS speech and synthetic timelines. Record a few practice sessions (with consent, locally) and replay them through `FileSpeechInput` and `TurnPolicy`.
- **Re-run the bench on real speech.** The bench is synthetic voices reading clean text: no room, no microphone, no hesitation. Record a few answers (with consent, locally), add them as a voice under mac/tools/stt-bench/audio/ with the same ids, and the ranking can be checked where it matters.
- **A cloud recogniser with keyterms**, when keys exist (speech is local for now; that may change): Deepgram Nova-3 (`keyterm`), Gemini `gemini-3.5-transcribe-live` (custom vocabulary) and OpenAI `gpt-live-transcribe` all take a term list. The ears pass `SpeechVocabulary.terms` to both recognisers through `setVocabulary`, most important first, so a cloud recogniser keeps the first N it allows; the bench can score it as one more engine.
- **TTS listening test**: PocketTTS vs Phonon vs Kokoro voices, and a cloned premium voice for the phrase cache. Clones too: whether one sounds like its person, and whether the silent, too-quiet and 3 s limits suit real recordings (they were set on synthetic speech).
- **Echo guard on speakers**: the behaviour spec wants barge-in on speakers to require recognised words that aren't the interviewer's own. The ears supply partials; the engine compares them with the line's heard text. If residual echo turns out to be common, the ears could do that comparison themselves.
- **The noise filter, the room measurement and push-to-talk have never heard a microphone**. Their numbers are from synthetic speech and synthetic noise; the evidence events now in every session log are what to tune them on. Unverified in particular: what VPIO leaves of a real fan or keyboard, whether a real quiet "yes" scores like a quiet `say` voice, and whether 0.5 s of interviewer tail is enough on speakers (or too much for a fast reply).
