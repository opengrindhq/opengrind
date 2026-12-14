# The `opengrind` command

`opengrind` is the headless side of OpenGrind: browse the library, verify dossiers, manage API keys, run whole interviews unattended against a simulated candidate, take a real interview in the terminal with your own editor, and measure every stage of the latency budget. It is built on the same layer as the app (`OpenGrindSession`: settings, keys, model factory, catalog, session store, `InterviewSession`), so what works here works there.

This page records what the code can't: how simulations drive time, the design choices and the alternatives that lost, the quirks found, what end-to-end runs with a real (local) model showed, and what is still missing. The commands and their options are in `opengrind help <command>`. The target builds in Swift 5 language mode, like the other targets that touch audio.

## Building and running

```bash
swift build --product opengrind
.build/debug/opengrind --help
.build/debug/opengrind help simulate
```

Every command reads the app's data directory (`~/Library/Application Support/OpenGrind`: settings, your problems, sessions, models) unless `--data-dir <dir>` points elsewhere. Settings are read, never written: command-line options override them for one run. A corrupt `settings.json` is reported and left alone (the app renames it aside; a command-line tool shouldn't touch the user's files).

## Options worth knowing about

- **`--data-dir` moves OpenGrind's own models too** (`<data-dir>/models`; FluidAudio's models stay in their global cache). Smart Turn ships in the app, so a run needs no model folder for it.
- **`--local-model` is required for a local provider**: the engine's requests carry Claude model ids, which a local server would try to load.
- **`--server-json`** turns off the settings' `localSchemaInPrompt` for one run, for a server that really constrains decoding to `response_format`. By default the local client puts the schema in the prompt as well, because `mlx_lm.server` ignores the field (see Quirks).

Keys come from the Keychain or `ANTHROPIC_API_KEY` (which wins), exactly as in the app; the CLI never takes a key as an argument.

## Commands

### `problems list|show`

```bash
opengrind problems list                                   # title, difficulty, status, id
opengrind problems list --difficulty medium --difficulty hard
opengrind problems list --search coin --json
opengrind problems show trapping-rain-water               # summary, topics, tests, time plan
opengrind problems show coin-change --statement --language java   # + statement and starter code
opengrind problems show coin-change --dossier             # the whole dossier (spoilers)
```

`list` is `ProblemCatalog` with `ProblemFilter` (search words must all match; `--practiced` from `SessionStore`). `show` keeps the statement hidden unless asked: in the app the interviewer presents it, and the CLI shouldn't make spoiling easier than the app does.

### `dossier verify`

```bash
opengrind dossier verify draft.json --out verified.json --strict
```

`verify` prints the evidence, not only the issues: the counts, each reference with what it agreed on and its slowest test, and each wrong approach's verdict with the counterexample it failed on. Rejected: printing only issues, because "every wrong approach proven" could then only be read from the absence of warnings, and `--strict` passed a refuted wrong approach (a warning). `--strict` fails unless the dossier is ready to ship (nothing corrected or dropped, every wrong approach of a draft confirmed, no warnings beyond slow references). A clean draft verifies in about a second.

### `check-questions`

```bash
opengrind check-questions min-stack leap-year      # "id: issue" lines; exits 1 if there are any
opengrind check-questions --all
opengrind check-questions --all --catalog mac/build/catalog
```

The catalog tests read the whole built catalog, which is 4.5 GB and takes about 3.5 minutes to build, so a run takes minutes. This command runs the same per-question rules (`CatalogSafety`) on just the questions named, built with `jobs/build/build.py --ids` into a temporary folder: about half a second for a few, about five minutes for `--all`, most of it the build. A line two rules find alike is printed once, so it can print fewer lines than the tests record.

### `keys set|check|delete`

```bash
opengrind keys set                  # prompts; nothing is echoed while you paste
pbpaste | opengrind keys set        # from the clipboard
opengrind keys check                # source (environment or Keychain), masked, and whether the API accepts it
opengrind keys check --offline
opengrind keys delete
```

- **The key is read from stdin, never from an argument**: arguments land in shell history and are visible in `ps`. On a terminal, echo is turned off with `termios` for the one read; on a pipe the first line is read.
- **Verified before storing** with `APIKeyVerifier`: a free model listing for Claude, Gemini, OpenAI and Groq, and OpenRouter's `GET /api/v1/key` (its model list is public, so it proves nothing). Gemini answers a bad key with 400 "API key not valid", not 401, so that counts as rejected too. A rejected key is not stored; an inconclusive check (offline) stores it with a warning. `--no-verify` skips the check. `opengrind keys set gemini` (or `openai`, `openrouter`, `groq`, `custom`) stores the others.
- **Only `APIKeyStore.masked` ever prints** (`sk-ant-…9f2a`).
- The items are the app's (`com.dev.opengrind` / `anthropic`). A key stored by the CLI is owned by the CLI binary in the login keychain's access list, so the app may ask once for access, and vice versa (docs/mac/modules/session.md § Keys). `ANTHROPIC_API_KEY` avoids that during development.
- `check` warns when the environment variable shadows the Keychain item.

Not run on this Mac with a real key (there is none; by rule none was created). `keys check` was run: it reports both accounts as not set.

### `dev call|key|tags|run`

```bash
opengrind dev call job.json --dry-run                           # the worst case and what the ledger holds; sends nothing
opengrind dev call job.json --out reply.json
opengrind dev key                                                # "anthropic: yes (Keychain)", never the key
opengrind dev run --catalog-dir build/catalog --problem coin-change code.py   # one Run, as the models read it
```

`run` is for harnesses that play a session outside the app (learn-eval's help mode): their runs are the practice room's runs, through `LocalCodeRunner`, and the line they show the teacher is the run's own summary.

For measuring prompts with a real model at a known, small cost. `call` sends one job (system prompt, user turn or turns, model, effort, thinking, output limit, an optional schema, the cache breakpoint) through `ChatModelFactory`, so the request is the app's own and the key never leaves it. Scripts such as `mac/tools/board-bench/paid.py` write job files and read the replies; they never see a key.

- **The cap lives in the command, kept in one append-only ledger,** `dev-ledger.jsonl` in the app's data folder, which no option changes. Before a call, what the ledger already holds plus the call's worst case must stay within `--cap` (default $2.50), or nothing is sent. A cap above $3.00, the limit for all paid testing, is refused. The ledger is locked from the check until the call is settled, so two runs at once can't both pass one check. A cap kept by the calling script lost: a script that forgot it, or two scripts, would spend past it. A ledger chosen per run lost too: a fresh file reads as nothing spent.
- **The worst case is written down before the request goes out, and settled after.** A call that is killed, cut or never settled stays charged at its worst case, and nothing is sent unless that line can be written. Charging after the call lost: a run stopped mid-call left a paid call in no ledger.
- **A reply is never paid for without somewhere to go.** Before sending, the command makes `--out`'s folder and writes the call's reservation there, and makes `dev-replies/` beside the ledger; if either fails, nothing is sent or charged. If the reply still can't be written to `--out` after the call, it is kept as `dev-replies/<call id>.json`, the error says where, and the command exits 4 (if that fails too, the reply is printed). Leaving the folder to the caller lost: the first paid run's replies went to folders never made, and four paid replies were lost.
- **One attempt, no retries.** The factory's client for an extra role retries up to three times, after text too, so one call could have billed four attempts and been charged one. The command asks for no retries (`makeExtraModel(retryPolicy: .none)`).
- **A settled call that cost more than its worst case stops every later call** until the rule is fixed: the bound itself is then wrong. A reply naming another model is priced at the higher of the two prices.
- **Only a ledger file that does not exist reads as nothing spent.** One that can't be seen, read or written, or has a line that can't be read, stops every call.
- **The worst case is the input at 2 characters a token plus 500, every input token priced as a cache write, and the whole output limit, at list prices** (`Pricing`). The densest prompts the app has measured, report requests, came to 2.72 characters a token (modules/session.md); 2 leaves a third for denser text. Counting tokens with the API's free endpoint lost: the dry run must work with no key, and it would be a second request path. A model with no price can't be bounded and is refused.
- **A call that fails after it was sent is charged its worst case.** What it cost is unknown. Its error goes to the ledger and the terminal with anything shaped like a key cut out; the clients send keys in headers, which errors don't print, so this is a second guard.
- **`key` reads only where a key is,** with no Keychain read of the value, so it never prompts and never prints the key.
- Tested with a scripted model (`DevCallTests`): a call over the cap is never built, no key means no call, the ledger adds up, a reservation never settled counts its worst case, a call over its worst case stops the next, a ledger that can't be seen or written stops the call, keys are cut from error text, a schema job sends the schema and returns its JSON, a missing output folder is made, an output that can't be written refuses before sending and charges nothing, and a reply that can't be written after the call is kept beside the ledger (all in folders whose paths have spaces).

### `simulate`

```bash
opengrind simulate --problem coin-change --persona average \
    --provider local --local-url http://127.0.0.1:8091/v1 --local-model mlx-community/Qwen3-4B-Instruct-2507-4bit \
    --out runs/coin-change-average
opengrind simulate --dossier draft.json --persona misreadsProblem --minutes 30 --strictness demanding
opengrind simulate --problem best-time-to-buy-and-sell-stock --typed --speed real
opengrind simulate --problem best-time-to-buy-and-sell-stock --audio --out runs/audio          # real speech stack, real time, conversation.wav
```

The interview prints as it happens (interviewer lines when finished, candidate lines when said, phase changes, thinker summaries, nudges, cut-ins, waits, notices), then a summary table. With `--audio` the interviewer keeps the settings' voice and the candidate gets a second PocketTTS voice, so the two can be told apart in `conversation.wav`.

Ctrl-C stops at the next step and still writes everything (the report is skipped; `report-input.json` has what it needs); a second Ctrl-C quits at once. The candidate's model call is retried twice (5 s, then 10 s) before a run gives up, because a busy local server times out requests that a second attempt gets through.

It is described in detail in [How a simulation works](#how-a-simulation-works).

**`--codebase --ask <questions.json>`** times the Codebase room's assistant with no candidate: each question in the file is asked in a fresh room of `--problem`, with the room's own request, rights and lookups, and the command prints, per question, the time to the first text the chat shows and to the end of the answer, the model calls, the lookups and the tokens, then the median and the worst. A question can name the file open in the editor (`open`, by the ending of its path, per language; `--attach-open` attaches it) and a failing test of the start (`failure`), which is attached as the room's output lists it: the start's tests run once per language and their failures are kept in `--out` as `failures-<language>.json`, so a later bench attaches the same ones. `CodebaseAskBench.swift` has the file's shape. Each answer is a line of `ask-<format>-<language>[-open].jsonl` in `--out`. Use the same file and model server before and after a change to the assistant, and keep the results out of the repo.

**`--plan <https address>`** runs every app role through the OpenGrind plan, as a session on the plan does in the app: the plan's own table is asked for at the start, applied the way `AppModel.sessionSettings` applies it, and the clients come from the same `ChatModelFactory` plan path, so the role headers, the talker's reply cap and a `wrong_model` recovery are the app's. The signed-in session comes from `--plan-session-file <path>` or `OPENGRIND_PLAN_SESSION`; it is never printed or written to the run's files. The simulated candidate is chosen before the plan fills the roles, so it keeps its own `--candidate-*` flags and keys and never spends the plan. A Claude talker on the plan gets its cache primed, as in the app; there is no connection to warm.

**`--learn`** runs a Learn session instead: the teacher's prompts and engine rules, the Teacher role's model talking (`--teacher-model` / `--teacher-provider`, like the other roles' flags; it is copied into the talker's place before the models are built, as the app's session does), a learner played from `learner.md` with the same personas, and a summary (`summary.json`, `summary.md`) instead of the report. There is no clock, so `--minutes` only caps the run (the candidate loop still stops at the cap plus two minutes). This is how to compare Haiku and Sonnet as the teacher. Against a scripted OpenAI-compatible server (`--provider local --teacher-model fake-teacher`) the teacher's requests carry `learn.md` and the teacher's model id, the learner's `learner.md`, the thinker's `learn-thinker.md` and the summary's `learn-summary.md`, and the run writes `summary.json`, `summary.md` and a `config.json` of kind `learn`. With `--no-run` a scripted teacher's `[END]` is refused over and over (no working code, no stop request): that is Learn's rule, not a bug.

**`--style walkthrough|socratic`** (with `--learn`; default socratic) picks Learn's teaching style, as the start sheet does. A walkthrough runs on a question that has a lesson plan; any other question is taught Socratic, with a warning, and the persona falls back to `average`. In a walkthrough the teacher runs the lesson and carries on by itself, so the learner is a listener (`walkthrough-learner.md`, personas `quiet`, `curious` (the default), `lost` and `new`, which `--persona` names). `new` meets the topic for the first time: it stops the teacher at every word that wasn't explained and says plainly when it is lost, so it is the persona for judging whether a lesson is plain enough. A Socratic lesson takes `--persona new` too, the same learner answering questions. Three more Socratic learners test whether the teacher stops asking: `driftsOff` goes silent for two minutes or more twice and misses a question once; `doTheMath` asks the teacher to do every sum and once says "just teach me"; `ownWay` gives right answers that aren't the usual way. Like every persona, they never name a question or a technique. The runner asks the listener once for each line of the teacher's, as the line begins, with the whole line and its length in front of them, and never waits for the line to end. The move is what they say and `interruptAfterSeconds`: how far into the line they start speaking, or null to speak once it has ended. Speaking over a line goes through the path real speech takes (the simulated ears, or the audio rig), so the engine decides what the words are: a barge-in that takes over, or a backchannel that doesn't stop the teacher. The listener is told what became of it at its next turn: the words it heard before the teacher stopped, or that the teacher kept talking. A typed run has no line to speak over: the learner reads the line, speaks or stays silent, and presses Go on when the lesson waits for it. `--reply-patience` and `--silent-move` are the runner's own waits in seconds: in a walkthrough, how long the teacher may stay quiet before the listener is asked again, after the learner spoke and after they did not. Pass `--minutes` to cap a run; there is no clock.

**`--help-seed <file>`** runs a help session joined on the attempt in a `HelpSeed` file, the way the app's start sheet joins one: the setup is of kind help, so the engine joins at the stage the work shows. `--help-run` runs the seed's code once before the join and adds it as the attempt's last run, so a failing run is computed, never written into the seed. A card or story question runs only this way, read from its page as the rooms read it. learn-eval's help mode ([tools](../tools.md#learn-eval)) uses it to record help's prompts.

A session runs on the new board whenever the question has board data, as the app does; there is no switch . That is how the board gets tested without anyone sitting through a lesson or an interview. The question's board data is looked up as `interview` looks it up (so with `--catalog-dir`, the board of the built page), and the engine gets it through the app's own `InterviewSetup`, so the session sheet, the prompts and the cue reader are the app's. A question without board data runs with nothing drawn, and the summary says so.

- **The page is the app's bundle in headless Chrome** (`mac/board/test/tools/board-page.mjs`, node 22 or later). The simulator opens it on the question's data and sends it each tag of cues as its word is said, and the page's answers reach the engine through `BoardPageAnswer`, the room's own path. Without a page the engine never hears a report, so the models' board line lists every cue ever drawn as "not drawn yet" and the session drifts from the app's; `--no-board-page` allows it, for when there is no browser, and the summary says so. Virtual time stands still while a call is with the page, as the app's page answers within milliseconds.
- **Chrome, not WebKit.** The app hosts the board in WebKit, and `test/webkit-smoke.sh` already drives it there. A page that answers line by line to another process was simpler in Chrome, which node drives with nothing installed. Fonts and antialiasing differ a little; what is drawn and refused does not depend on the browser.
- **The summary's Board row** counts the cues read, those the reader refused (by code), those that reached their word and those the page refused (by code).
- **Pictures**: `node mac/board/test/tools/board-replay.mjs <out dir>` plays `board-calls.jsonl` on the bundle on disk, through the same `board.call`, at the board's usual size (900 × 640), and writes a picture for every cue and an `index.html` that puts each beside the sentence being said, the cue, both verdicts and the learner's last message. A cue that never reached the page gets the board as it stood when it was read; a tag that points also gets a frame with the laser on it. It also says when the replayed page answers differently from the page in the session, which happens after the engine changes. With a run on the board, each picture has the run line beside it.
- **Runs without a model**: `node mac/board/test/tools/run-walk.mjs <catalog dir>` writes, for each built page with runs, the calls a lesson would make to run every stored run and step it to its end, and replays them the same way; `opengrind simulate --learn` on such a page sends the page's runs at `open`, as the app does.
- **The persona that learns from cases** (`asksExamples`) asks for a concrete case at two or three separate moments, each phrased its own way. Rejected: asking once or never, because the interviewer then has one chance at most to show a case; and making up its own cases and asking only whether it read them right, because the interviewer is then never asked for one. It asks the interviewer outright, ends its turn on the question and works the case only once it has it.
- **Two personas that ask for a picture** (`asksToSeeWorking` in a lesson, `asksForInputDrawn` in an interview). `asksExamples` never says board or draw, on purpose: it tests whether the teacher shows a case unasked. These two say it outright, to test the other half: the teacher or interviewer drawing the learner's own working, or the input, when asked. The learner asks for tables, steps, trees and boxes in general words; the candidate asks only for the input, never the solution. Neither names a question or a technique.
- **The candidate sees what goes up.** A person sees the shared board, so before each move the candidate model is told what the board shows, as an event, whenever it has changed: the page's own report of it (`BoardSight`), taken once every drawing so far has been through the page. So it sees what a person would, menu figures, marks, runs and the drawer's sketches included, and figures that landed after the line. Hidden marks are taken out: they are the teacher's alone, and a learner told them answered about a mark nobody could see. So is a figure's next group ("Next: …"), which isn't drawn yet: told it, a learner read a later step's name aloud. So are figure and group ids (the focus line, each figure's id, its shown groups): the page draws titles, labels and values, never ids, and a learner read the group id "stub" as a word and took it for an empty list. Rejected: building the event from the cues' text, because it tells only inputs, notes and clears, so a simulated candidate answers "Take this one" with "I don't see a grid on my side" while the replay shows the board right. The drawer counts as no time on the virtual clock, so a sketch announced in a line has landed before the learner answers, as it does in the app while the line is spoken and read. With `--no-board-page` the cues' own text is still told.
- **Models without a key**: the roles can be split between providers, so `--provider custom --local-url … --local-model haiku --candidate-model sonnet` puts every role on a server you run, the candidate on another model there.

### `interview`

```bash
opengrind interview --problem trapping-rain-water --language cpp                    # voice: microphone and speakers
opengrind interview --random --difficulty medium  # mystery problem, revealed in the report
opengrind interview --problem coin-change --mode text --provider local --local-model mlx-community/Qwen3-4B-Instruct-2507-4bit
```

A real interview, for people who prefer their own editor. It is `InterviewSession` exactly as the app drives it (preparation checklist, voice and phrase cache, the microphone behind the mute gate, History, the report), with the editor replaced by a file:

- **Your code is a file** (`--code`, default `./opengrind-<problem>.<ext>`, `opengrind-interview.<ext>` for a random one so the name doesn't give it away), created with the starter code if missing or empty. It is polled every 300 ms (modification date, then contents) and every change goes to `session.codeChanged`. Polling rather than FSEvents/`DispatchSource`: editors save by writing a temporary file and renaming it over the original, which leaves a file-descriptor watch watching a deleted file; polling a path has no such failure and 300 ms is well under the engine's own debounce.
- **Commands on stdin**: `run` (runs the file's current contents, as ⌘↩ does, so a save the poller hasn't seen yet still counts), `mute`/`unmute`, `pause`/`resume`, `time`, `end`; anything else is a typed message (`session.send`), also accepted in voice mode. Ctrl-D ends too.
- **Output**: the statement when the interviewer presents it (`problemRevealed`), each interviewer line when finished, your turns, test results and phase changes. At the end: the result, the report's headline, the cost, and `transcript.md` and `report.md` written into the session directory next to the app's files.
- **Models**: a Claude talker goes through `SessionServices.Models.factory` so the session does its connection warm-up and cache priming; a local talker gets ready-made models (`.provided`). `ChatModels.mapped(_:)` and the public `talkerCache` allow wrapped, provided models for Claude too, which would give `interview` the same per-call record as `simulate` (docs/mac/modules/session.md § Contract notes).
- **Ending.** Typing `end`, closing stdin, or the interviewer ending the interview, whichever comes first. Rejected: racing them with a task group, because a group waits for every child and a child awaiting the "interview ended" task isn't stopped by cancellation, so `end` hangs until the interview runs out on its own. One continuation is resumed from whichever finishes first.

Voice mode opens the microphone; it is for a person at the Mac.

### `bench tts|stt|accuracy|turn|pronounce|llm|e2e`

```bash
opengrind bench tts --engines pocket kokoro system phonon
opengrind bench stt                                  # synthesised bench sentences, or --file f.wav --reference "…"
python3 mac/tools/stt-bench/render.py                 # once: the interview corpus in seven voices (~8 min)
opengrind bench accuracy --engines tdt-v2 tdt-v3 tdt-v2+ctc apple-speech-us+ctx --misses
opengrind bench turn --utterance "Can I assume the input fits in memory?"
opengrind bench pronounce --raw --line "Hmm." --line "Mm." --voice pocket:lumi --voice kokoro:af_heart --save-dir /tmp/hmm
opengrind bench llm --problem coin-change            # talker TTFT on the configured provider
opengrind bench llm --role thinker --calls 3 --provider local --local-model …
opengrind bench e2e --problem coin-change --turns 4 --out runs/e2e
```

| Subcommand | Measures | How |
|---|---|---|
| `tts` | first audio, first audible sample, real-time factor per engine | `AudioBench.tts` over four interviewer-like sentences, after a warm-up sentence. |
| `stt` | streaming chunk time (median/max), batch re-decode time, WER of both | `AudioBench.recognition`; with no `--file`, the bench sentences synthesised by PocketTTS at temperature 0 (deterministic), once and three times over (~16 s). |
| `accuracy` | corpus WER, WER on ordinary lines, key-term accuracy, decode time per utterance and per 5 s turn, per recogniser and voice | mac/tools/stt-bench: `utterances.json` rendered by `render.py` (macOS voices through `say`, PocketTTS through `--render`) to 16 kHz files; vocabulary per line's problem as a session would send it. `--misses` prints every line with a wrong term, `--out` keeps every transcript. Results in docs/mac/modules/audio.md § The interview bench. |
| `turn` | Smart Turn on the whole utterance vs its first 45%, and the ears in real time: onset → `speechStarted`, end of speech → `paused`, `paused` → `turnScore`, `paused` → `transcript` | Each utterance synthesised, fed through `FileSpeechInput` at wall-clock pace with the microphone's concurrent analysis; onset and end come from `SpeechTrimmer.speechSpan` on the same samples, event times are arrival times. |
| `pronounce` | what Parakeet TDT v2 hears when each voice says a line, and how long the speech lasts | Each line through the TTS normaliser (`--raw`: as written), rendered by each `--voice engine:name` (default: the eight bundled PocketTTS voices) `--takes` times (PocketTTS samples), padded with 0.5 s of silence and re-decoded. |
| `llm` | first byte, first token, total, output tokens/s, cache reads per call | Real talker requests: the frozen system prompt with the dossier, a conversation that grows by one clarifying question per call, the turn-scoped state message. `--role thinker` sends `ThinkerSession` updates and checks the notebook decodes. |
| `e2e` | the engine's own `TurnLatency` waterfall per reply | The real engine with the real ears and mouth on an offline audio engine (`AudioRig`), the configured talker and thinker; after the intro, the dossier's clarifying questions are spoken (TTS → ears) one at a time. |

Nothing in `bench` opens the microphone or plays sound.

Measured on the M5 Pro (debug build of the CLI; the models run in CoreML, ONNX Runtime and MLX, so the build barely matters), with nothing else using the model server:

| Bench | Result |
|---|---|
| `tts` | PocketTTS (alba) first audio 29–34 ms, 5.2–5.8× real time; Kokoro (af_heart) 73–231 ms to first audio but 231–500 ms to the first audible sample, 19–21×; system voice (compact Samantha) 210–298 ms, 3.4–14×. Same ranking as docs/mac/modules/audio.md. |
| `stt` | Parakeet EOU 160 ms chunks: 8 ms median, 10 ms max per chunk; TDT v3 re-decode 81 ms for 11.7 s and 194 ms for 35 s of speech; WER 0.071 streaming, 0.048 batch. |
| `turn` | Smart Turn 0.975 and 0.979 on the two whole utterances, 0.034 on the cut-off question but 0.816 on the cut-off statement ("…store the comp-"), 10–11 ms each. Ears in real time: onset → `speechStarted` 127–129 ms, end → `paused` 189–198 ms, `paused` → score 24–47 ms, `paused` → transcript 62–70 ms; both transcripts exact. |
| `llm`, local talker (Qwen3-4B, `mlx_lm.server`) | First call 2.7 s to first token (cold prefill of the ~5K-token prompt); then 168–173 ms to first token and 0.3–0.5 s total for 10–23-token replies at ~70 tokens/s, the server's prefix cache reading ~5K tokens per call. |
| `llm --role thinker`, local | 11.7–12.2 s per notebook (635–674 tokens at ~57 tokens/s), both decodable with the schema in the prompt. In the simulations, with growing prompts, longer notebooks and the server shared, 47–234 s. |
| `e2e --no-thinker`, local talker | Four clarifying questions spoken through the real ears: **end of speech → first audio 634–744 ms, median 653 ms** (pause detected 201 ms, end of turn +54 ms, first byte +196 ms, first token +46 ms, first sentence +61 ms, first audio +79 ms). |

The `e2e` total is the architecture's whole budget table measured at once, with a local model in place of the ~0.3 s network hop to Claude.

### `say`, `listen`

```bash
opengrind say "Okay. What happens if the array is empty?"
opengrind say --engine kokoro --voice af_heart "Take your time."
opengrind say --save line.wav "Let me stop you there."
opengrind say --clone me.m4a --clip-start 4 --save cloned.wav "Walk me through it."
opengrind listen --seconds 30
```

`say --clone` is the app's Add a voice from a file (the same 10 s window, trimming and levelling), timed step by step: PocketTTS's load, the encoder (`--measure-encoder-download` also times a fresh download into a temporary directory), the clone with the encoder cold and warm, the first audio. It is how the clone pipeline was proved without a microphone (docs/mac/modules/audio.md § Cloned voices).

`say` speaks through the interviewer's real path (TTS normaliser, sentence chunks into `LocalSpeechOutput` on the voice-processing `AudioIO`; the microphone is never opened) and prints when the first sound played. `listen` opens the live microphone and prints every `SpeechInputEvent` with its arrival time; it starts a new turn when a transcript arrives after a turn score ≥ 0.5 (a rough stand-in for the turn policy, so transcripts don't grow for ever). `listen` is for a person checking the microphone path (VPIO, voice activity, recognition, turn scores); by rule it was never run here.

### `audio-check`

```bash
opengrind audio-check
opengrind audio-check --tap-only --seconds 6
```

For a Mac with several microphones or outputs connected (AirPods and a USB microphone, say). It switches the system's default input and output through every pairing while the interview's engine and then the level meter's microphone run, and fails a pairing where the microphone stops, playback stands still, or a call into the engine is slow. It puts the original devices back.

## How a simulation works

### Why the engine directly, not `InterviewSession`

`simulate` builds an `InterviewEngine` itself, with the session layer's pieces around it (`ChatModelFactory`, `OpenGrindSettings.engineSettings()`, `reportGenerator()`, `SessionDirectory`, `CostSummary`, `LatencySummary`). Three reasons:

1. **Ports.** The simulator needs its own `SpeechInput`/`SpeechOutput`: simulated ears and mouth on a virtual clock, or the real ears on synthesised audio and the real mouth on an offline audio engine. `SessionServices` takes a `SpeechStack`, whose `makeIO` opens the real devices, or caller-made ports (`SessionServices.speechPorts`), so this reason no longer holds on its own; `simulate` stays on its own engine for the other two.
2. **Exact observation.** The driver must know the moment a line finishes, a `[WAIT]`, a cut-in, the end. Its own `SessionEventSink` sees every event synchronously in engine order; through `InterviewSession` it would have a conflating snapshot stream (`Broadcast`) and a private recorder.
3. **Time.** It reads `engine.currentSnapshot()` (current, no hop through the session's snapshot task) to decide when time may move.

`InterviewSession` is exercised end to end by `opengrind interview`.

### The candidate's body

`SimulatedCandidate` (Core) builds the candidate model's requests; it sees only the statement, examples, constraints and the signature, never the dossier. The driver (`SimulationRunner`) is its body:

1. After the intro line finishes, ask the candidate for a move: what the interviewer said since the last move (finished lines only, from the engine transcript; a cut-off line gets " —"), events (the test results the candidate saw, that they were cut off, what they didn't get to say), the editor, the clock.
2. Perform it: `{say, code, runTests}`.
   - **Order depends on the phase.** Before coding the candidate talks first, then types ("let me write that out"). From coding on, they type and run first, then talk ("okay, I think that's it"), so the interviewer's answer sees the new code and the test results.
   - **Typing takes time**: the changed span (common prefix and suffix removed) at 2.2 characters a second, thinking included, between 3 s and 5 minutes; a 15-line solution takes about three minutes. The engine gets the growing text every ~10 s (`codeChanged`), because typing counts as activity for its silence rules in coding and testing, and the thinker sees work in progress. If the interviewer starts talking, the rest is "typed" at once and the candidate listens.
   - **Run** calls `engine.runTests()`; if the engine has never had code, the editor's text (the starter) is sent first, as `InterviewSession.runTests` does. Without this, Run before any edit ran an empty file and reported "No function named max_profit" (found in the first run).
   - **Speaking** goes through the channel (below). A turn stops at the first question when more follows it, and after 8 sentences (12 for the rambler); the candidate is told what it didn't say. People stop to hear the answer to a question; a 4B model asks and then answers itself ("do we assume coins are positive? Yes, the constraints say…"), which turned clarification into monologue in the first runs.
   - **Silence**: a move with nothing to say and nothing to type is 15 s of quiet, cut short if the interviewer speaks.
3. Wait for the interviewer: until a line has finished (plus a 0.6 s reaction gap), or 4 s pass with nothing started (a `[WAIT]`, or no reply needed). Then back to 1.

The interview ends when the engine ends it (`[END]`, time up + grace), or after 300 moves, or 2 minutes past its planned length. Then the report is written with the report role's model, and the files saved.

A small model's reply that isn't valid JSON is decoded a second time by `LenientJSON` (missing properties defaulted, raw newlines in strings escaped); if that fails too it is a silent beat, and five in a row end the run.

### Channels

| Channel | Ears | Mouth | Engine mode | Time |
|---|---|---|---|---|
| voice (default) | `SimulatedEars` | `SimulatedMouth` | voice | virtual or real |
| `--typed` | none: `engine.candidateTyped` | none (text mode) | text | virtual or real |
| `--audio` | `FileSpeechInput` on synthesised speech | `LocalSpeechOutput` on an offline `AudioIO` | voice | real only |

**Simulated ears.** For each sentence the driver lets time pass for the words (2.5 words a second, 150 a minute), then emits what real ears would: a partial, `paused`, a `turnScore`, a re-decoded `transcript` covering the pause, and after a 0.35 s breath, `resumed`. The last sentence's pause gets a high score (0.95 for a question, 0.9 for a full stop, 0.45 when it trails off); mid-turn breaths get 0.3, so the engine waits for its low-score threshold (1.6 s) and the turn holds. The engine's turn policy, speculative starts, transcript wait and breath-pause cut-ins then run for real. If the engine commits the turn mid-speech (a cut-in at a breath), the candidate stops, as a person would. Not simulated: recognition errors, real Smart Turn scores, echo. A candidate or learner never talks over the interviewer, except a walkthrough's listener (`--style walkthrough`), who starts speaking a chosen number of seconds into the teacher's line.

**Simulated mouth.** Each sentence "plays" for its words at 2.75 words a second, plus 0.15 s between sentences, on the interview clock; `started`, `progress` per sentence and `finished` as `LocalSpeechOutput` would send them; `stop` reports the sentences played plus the words of the current one whose time has passed.

**Typed.** The candidate's line is sent after the time it would take to type it (at speaking pace, which is generous); the interviewer's line appears at once, and the driver then lets the time it would take to read it pass.

**Audio.** `AudioRig`: the candidate's lines rendered with a second PocketTTS voice (`michael`), resampled to 16 kHz and injected into `FileSpeechInput` at wall-clock pace with the microphone's concurrent pause analysis. All sentences of a line are synthesised first, and each is queued 100 ms before the previous one ends, so only the voice's own silences separate them (the ears decide where the turn ends, as with a person); synthesising each sentence after the previous had played put the synthesis time into the speech as a pause (see the `--audio` runs). The interviewer's lines go through `LocalSpeechOutput` (TTS, phrase cache, explicit-time scheduling, heard text) on `AudioIO(mode: .offline)`, which a task renders 10 ms at a time in real time, standing in for the sound card. Both sides are recorded and mixed into `conversation.wav`. No device is opened. Between sentences the candidate stops if the interviewer is audibly speaking.

### How simulations drive time

`--speed virtual` (the default) runs the engine on a `ManualClock` that only the driver moves (`SimulationTime`):

- **Steps.** `advance(to:)` moves the clock to the next sleeper's deadline (the engine's 250 ms tick, its precise wake-ups for end of turn and breath pauses, the mouth's sentence ends) or 250 ms, whichever is sooner, so no deadline is skipped and nothing fires late.
- **Model calls take no interview time.** Before each step it waits, in real time, until no talker or thinker call is in flight (`ModelActivity`, which wraps every model) and the engine isn't "thinking" (a committed talker request). The talker therefore answers instantly and the thinker's notes are never stale. That is optimistic: Claude's talker takes ~0.5 s and the thinker 3–15 s, and a local 4B thinker took 30–95 s here. But it makes a run's shape independent of the model server's speed, which is the point of a simulation; the real latencies are recorded per call and printed. The candidate's own model call is awaited by the driver, so it takes no interview time either.
- **Settling.** After each step the driver yields, hops onto the engine actor and sleeps 1 ms, so a task woken by the step can start its model call (which then freezes time) before the next step. Event-for-event correctness doesn't depend on this (every event carries its own time), only how promptly time freezes.
- **Cost.** One step is ~1–3 ms of real time; a 45-minute interview is ~11,000 steps, ~30 s. Everything else is model time.

**`--thinker` sets how the thinker relates to virtual time:**

| Pace | Clock while the thinker works | Notes are | Use |
|---|---|---|---|
| `gated` (default) | stands still | never stale | Claude, or patience: a gated local 4B thinker (30–95 s a call) made a 45-minute interview take hours |
| `async` | keeps moving | as many turns late as the thinker's real latency (each call records its interview-clock start and end; the summary prints the median lag) | slow local models; measured 422 s of interview time late on the local 4B, i.e. useless |
| `off` | — | none | the talker alone, as a baseline |

`--thinker-debounce <s>` sets the engine's wait after a candidate turn before the thinker runs (1 s by default). Turns inside the window coalesce into one run, so 20 s roughly halved the thinker calls of a local run while keeping it gated.

`--speed real` uses the wall clock: a 45-minute interview takes 45 minutes and model latency is part of the interview, as in the app (the candidate's model latency becomes their thinking time). `--audio` is always real time: the ears process audio at wall-clock pace and the offline engine is rendered in real time.

Alternatives considered: advancing virtual time by the real time spent (a scaled `SystemClock`: model latency would count, but a 60 s local thinker call would become 60 s of interview); not waiting for the thinker (the interview would race through many turns while one thinker call runs, so the notebook would be several turns stale); simulated voice through typed turns only (the engine's voice path, which is what the product is, wouldn't run).

### Output (`--out <dir>`)

The same files an app session has, so `SessionStore` can read the directory: `config.json` (a `SessionRecord`; the candidate name says "simulated (persona)"), `events.jsonl` (the engine's log as it happened, a walkthrough's `lessonStep` events among it, plus the report call), `transcript.json`, `code/<t>.py` snapshots, `notebook.json`, `report-input.json`, `report.json`, `outcome.json` (end reason, time used, last phase, overall signal, last run, cost and latency summaries). Plus:

- `transcript.md`: a summary table (problem, models, channel, length, phases with times, turns, waits, cut-ins, nudges, test runs, hints, report headline, real time, model latency per role) and the interview in time order, with phase changes, test events, the code after each typing move (collapsed) and unreadable moves marked. A walkthrough's table adds a Lesson row (the steps in the order the lesson moved to them, a repeated one named, how many times the learner spoke, over a line, and stopped it, and who wrote the teaching replies' notes: teacher, fallback, none, repeat, failed or unheard, from the `lessonNote` events), and its transcript marks each step (`— step 3: … —`), each reply's note and who wrote it, each time the learner spoke over a line and what the teacher did (stopped after these words, or kept talking), the engine's verdict on it (barge-in outcome, backchannel), a pause and Go on, and every figure that went up on the board as its word was said. The lines show who spoke as Learner.
- `report.md`: the report as Markdown (docs/mac/ui.md asks for a Markdown export); `summary.md` and `summary.json` instead with `--learn`.
- `simulation.json`: the candidate's moves (what it heard, what it said and didn't, code, runs, cut-offs, model seconds, unreadable text; a walkthrough's also say how far into a line the learner spoke and what the teacher had said when it stopped) and every model call (purpose, provider, first byte, first token, total, outcome, usage, stop reason).
- `conversation.wav` with `--audio`.
- With board data: `cues.jsonl`, one line a cue in the order the reader read them (its time, tag, sentence, whole line, the learner's last message, the reader's verdict and why, the seq and time its word was said, the page's verdict, for a `run` or a `step` the run line the page gave after it, the pre-flight's verdict (`preflight`), and for a cue of a tag drawn in place of another, which (`from`)); `board-calls.jsonl`, every call the app would have made, in order, with the page's answer; `board-page.log`, the page's own messages. The reader's verdicts are also in `events.jsonl` as `cuesRead` lines, in app sessions too, beside `boardTrial`, `boardSwap`, `boardRepair` and `boardRefused` (a page refusal after the word). The summary's board line counts the page's refusals after their word and the trials' verdicts; `board-replay.mjs` prints both too.

## What runs against a local model showed

Talker, thinker and report against a real language model. The runs: `mlx_lm.server` 0.32 serving `mlx-community/Qwen3-4B-Instruct-2507-4bit` on port 8091 for every role (talker, thinker, simulated candidate, report), simulated voice channel, virtual time, standard strictness, Python.

| Run | Length | Thinker | Real time | Talker first token / total (median) | Thinker per call (median, max) | Notebooks decoded | Report |
|---|---|---|---|---|---|---|---|
| coin-change, average | stopped at 11:20 of 45 | async | 162 s | 5.1 s / 6.0 s | 47 s; notes 422 s of interview time late | 1 of 1 | skipped |
| trapping-rain-water, struggling | ended itself at 9:03 of 30 | gated, debounce 20 s | 1,330 s | 8.5 s / 8.8 s | 90 s, 234 s | 9 of 10 | 168 s, undecodable (an enum value) |
| coin-change-ii, misreadsProblem | ended itself at 10:34 of 30 | gated, debounce 20 s | 1,647 s | 7.0 s / 7.3 s | 96 s, 141 s | 13 of 13 | 66 s, "Strong hire" |

Talker prompts were ~7.6–8.3K tokens (the system prompt with the dossier, the history, the turn state) and replies a median 10–38 tokens; thinker prompts grew to ~16K tokens and notebooks were ~1.4–1.7K tokens of JSON. In the gated runs 85–88% of the real time was spent waiting for the interviewer's models, nearly all of it the thinker. The latencies are a shared, loaded local server (the candidate's calls and the thinker's prefills queue on the same GPU), so they say little about a local talker's best case; `bench llm` measures that.

What the runs showed, in order of consequence:

1. **The engine's guarantees held.** Phases only moved forward; nudges came at 40 s and 2:30 as specified; nothing interrupted the candidate while they typed; a reply with 27 control tags didn't confuse the phase machine; **the output filter's 3-sentence cap stopped two full solution leaks** (the talker dictated "start with dp[0] = 0, then loop…" and "add the minimum of the two maxima minus the column height"). The never-reveal phrase list caught neither, because the talker used its own words.
2. **The 4B talker's judgment didn't hold.** In every run it moved to coding on the candidate's first description of an approach (1:00–2:34), to follow-ups around 8 minutes and to wrap-up at 8½–10 minutes of a 30–45-minute interview, saying "we're about out of time" with 20 minutes left. It asked questions and answered them itself, ignored a direct question, told a candidate to "go ahead and write the code" with passing code on screen, and (greedy) repeated one line four times. Testing and follow-up questions taken from the dossier were good. A 4B talker isn't enough, playbook or not.
3. **Engine bugs found and fixed** (Core, each with a regression test or a one-line change): large hidden tests written into thinker prompts (256K and 218K tokens, two separate paths); an intro cut off mid-stream leaving the whole interview in the intro phase; the wrap-up nudge's example line being an instruction, which the talker spoke aloud ("If they have no questions, thank them and close with").
4. **Structured output without constrained decoding is fragile**: one invalid enum value lost a notebook and a report; `mlx_lm.server` ignores `response_format` entirely (schema-in-prompt fix in the CLI); a candidate reply missing a required property ended a run (lenient decoding in the CLI).
5. **A local thinker on this Mac is too slow to be live** when it shares the server: 47–234 s a call inside the simulations (prompts growing to 16K tokens, notebooks of 1.4–1.7K tokens, the talker's and candidate's requests interleaved), against 12 s alone on a short conversation (`bench llm --role thinker`). Gating on it makes a 30-minute interview take ~25 minutes of real time. Keep the thinker on Claude for the local-talker experiment.
6. **The simulated candidate needs a stronger model.** Qwen3-4B as "struggling" or "misreadsProblem" solved the problem correctly at once, so cut-ins, hints and `[NEED_THINKER]` were never exercised. The question-stop rule made its turns conversational; without it, its first turns were 60–110-second monologues answering its own questions.

### The `--audio` runs: the whole voice loop with a real model

Best Time to Buy and Sell Stock, average candidate, talker local (thinker off, so the server served only the talker and the candidate), the real ears and mouth on the offline audio engine, real time.

The rig synthesises every candidate sentence first and queues them back to back. Rejected: synthesising each sentence after the previous one has played, because the ears hear the synthesis time as a pause, end the turn, and the interviewer answers half-sentences and is talked over (eight barge-ins in five minutes, and a talker that repeats "Thanks for your time today." to each fragment). A short interview also shows why the engine's hard time limits scale with the interview's length: unscaled, in a 6-minute interview the 10-minutes-left warning fires at 0:22 and follow-ups are forced at 1:00 (docs/mac/modules/core.md § Time limits).

A 12-minute run measures the voice loop end to end with a real language model:

| Stage (engine's `TurnLatency`, median of 7 replies) | |
|---|---|
| end of speech → pause detected | 0.20 s |
| pause → end of turn | 0.07 s |
| request → first token (local 4B, idle server) | 0.32 s |
| first token → first sentence | 0.20 s |
| first sentence → first audio (PocketTTS) | 0.07 s |
| **end of speech → first audio** | **0.75 s median, 1.08 s p90** (one 4.6 s outlier) |

That is inside the architecture's 0.7–1.3 s budget with the network hop replaced by a local model; with Claude, add the ~0.3 s round trip and subtract a slower first token.

The same run showed the turn-taking cost of synthesised speech: Smart Turn scored sentence ends high (median 0.97; 47 of 69 scores ≥ 0.85), so the engine declared end of turn at almost every sentence boundary of a multi-sentence answer. Each time the candidate's next sentence arrived before the reply was audible, and the engine's premature-end-of-turn path cancelled the request and merged the text: 35 such `falseEndOfTurn` events, 37 talker requests cancelled for 11 completed, and 45 transcript entries for 7 spoken answers. Only 2 real barge-ins. The candidate experiences nothing (no reply is audible), but every cancelled request is billed input with Claude and the transcript is fragmented. Whether real speech does the same (people's sentence gaps and intonation differ from PocketTTS's) needs recordings; it is the first thing to check when tuning `TurnPolicy`.

`conversation.wav` (both voices mixed, 24 kHz) is in the run directory, not the repo.

### `interview --mode text`

A scripted typed interview (questions, the code file saved mid-interview, `run`, `time`, `end`, fed through a pipe with pauses) through `InterviewSession` with the local model goes through intro, clarify, approach and follow-ups; the saved file reaches the interviewer, `run` reports its results, `end` returns at once, and the session directory has the app's files plus `transcript.md`. Model errors are readable sentences, not "The operation couldn't be completed. (OpenGrindCore.StructuredReplyError error 0.)" (docs/mac/modules/session.md § Error text). Time warnings scale with the interview's length, so an 8-minute interview doesn't say "Five minutes left" five seconds in.

Not run, and why: Claude for any role (no API key on this Mac, by rule); `interview` in voice mode (needs a person at the microphone).

## Quirks found

- **`mlx_lm.server` ignores `response_format`** (0.32: the field isn't read), without an error, so `OpenAICompatibleClient` never falls back to its prompted-JSON mode. The thinker and report prompts say "following the schema" but don't spell out the fields (they rely on structured output), so a local model never saw the schema. The CLI first patched it with a wrapper that appended the schema to the system prompt; with it, the 4B thinker produced decodable notebooks most of the time. The client now does it itself (`schemaInPrompt`, on by default, the settings' `localSchemaInPrompt`), for the app too, and the wrapper is gone; `--server-json` turns it off.
- **Large hidden tests reached the thinker, twice over.** `ThinkerUpdate.render()` wrote every failing case's arguments in full; a brute-force solution timing out on the three 20,000-element hidden tests made a **256,115-token** thinker prompt, which crashed the local server (Metal out of memory) and with Claude would have cost ~$0.50 per thinker run and exceeded the standard-price context. Fixed in Core (`DossierRenderer.abbreviated` for args, expected and actual, as the dossier rendering already did). Then the typed kth-largest run sent a **217,905-token** thinker prompt: `abbreviated` summarised an array by its first five items *in full*, and a design test's first operation carries the constructor's 10,000-value array. That made the kth-largest thinker system prompt alone 145,582 characters (~50K tokens, on every thinker call) and a failing run's update 124,526. Fixed in Core (the shown items are abbreviated too): 25,600 and 4,544 characters; all five dossiers' thinker prompts are now 22–26K characters. Both with regression tests.
- **The local server's prompt cache can exhaust GPU memory.** By default `mlx_lm.server` keeps 10 KV caches; at ~150 KB per token for this model, ten 8K-token prompts are ~12 GB. With two or three simulations (and a report) sharing it, it hit Metal out-of-memory three times and its generation thread died: every later request gets HTTP 404 "generation thread died" while the process stays up and serves nothing, so it has to be restarted. Requests queued behind long prefills also hit the client's 120 s idle timeout. The completed runs used one simulation at a time and `--prompt-cache-size 4 --prompt-cache-bytes 2000000000 --prompt-concurrency 1 --decode-concurrency 3 --prefill-step-size 1024 --temp 0.7 --top-p 0.8 --top-k 20`. A dead server shows up in a simulation as "The candidate's model failed … Stopping."
- **`mlx_lm.server` samples greedily by default** (`--temp 0`), and `ChatRequest` has no temperature (Claude rejects sampling parameters). Greedy decoding gave the 4B talker a verbatim repetition loop; the runs above set the server's sampling flags. Every local client, the simulated candidate's included, now sends the settings' `localSampling` (Qwen3 Instruct's 0.7 / 0.8 / 20 by default), so neither the CLI nor the app depends on the server's flags.
- **Directive examples are copied verbatim by a small talker.** The wrap-up nudge offered "If they have no questions, thank them and close with [END]." as an example line; it was spoken. Fixed in Core: the example is now a closing line starting with `[END]`, as talker.md asks.
- **An intro cut off mid-stream left the interview in the intro phase for good** (found by `interview --mode text`: a typed question arrived while the slow local talker was still writing the intro). The intro's "done" action is attached when the talker's stream ends, and a cut-off line never gets it. Fixed in Core (`finalizeUtterance` finishes the intro for any intro line, as `abandonUnheardReply` already did) with a test that fails without it.
- **A 4B model omits required JSON properties** (`{"say": "…"}` without `runTests`), which `SimulatedCandidateReply`'s synthesised `Decodable` rejects; five such replies in a row ended the first trapping-rain-water run at 1:19. `LenientJSON` defaults them (Core now decodes the move leniently too, so it is a second line of defence). The same model wrote an evidence `dimension` outside the enum (`edgeCases`), and because `Notebook` decoding was all-or-nothing the whole notebook was discarded (a notice, not a crash); notebooks and reports are read leniently now (docs/mac/modules/core.md § Reading model replies).
- **The thinker's cut-in judgment can be stale.** In the typed kth-largest run (async thinker), a notebook computed before the candidate's code passed 23/23 flagged a misunderstanding at 0.95 confidence during coding, and the engine cut in on correct code. The engine's gate then checked confidence, phase and spacing, not whether the notebook had seen the latest code and test run; it now judges staleness by what the thinker saw (docs/mac/modules/core.md § Cut-ins). In the same run the quiet 4B candidate pressed Run on unchanged code every two seconds for three minutes, each run starting a thinker call; the driver now treats a repeated Run on unchanged code as a beat of silence.
- **The candidate's conversation grows with the whole editor on every move** (`SimulatedCandidate` appends the code each time): 1.3K tokens at the first move, 28K after 57. Cached with Claude; on the local server, part of the memory pressure.
- **Relinking a running binary is safe**: the linker writes a new inode, so `swift build` while simulations run from `.build/debug/opengrind` doesn't disturb them (checked with a test program before relying on it).
- `zsh` expands a line starting with `====` (`=cmd` expansion), so shell snippets in this repo's docs avoid it.

## Limitations and next steps

- **No unit tests for the CLI**: the package has no CLI test target and this task couldn't add one (mac/Package.swift). The simulator's logic was validated by running it; pure pieces (`SpeechTiming.sentences`, `spokenPart`, `commonEnds`, `LenientJSON`, `finalTurnScore`) would move to a small library target with tests if the CLI grows.
- **The simulated ears are kind**: no recognition errors, no real Smart Turn scores, no backchannels, no barge-in. `--audio` covers the first two for real; barge-in needs the candidate model to decide to interrupt, which `SimulatedCandidate` can't express.
- **Model latency is zero in virtual time.** A "Claude-like latency" option (freeze for the call, then add a modelled 0.5 s for the talker and let the thinker's result arrive 5–10 s of interview time later) would make silences and stale notes realistic without depending on the server's speed.
- **The candidate persona needs a stronger model.** Qwen3-4B as the candidate ignored most persona instructions (see the runs); `--candidate-claude` exists for when a key does.
- **`interview` in voice mode hasn't run** (it needs a person at the microphone); its pieces have (`InterviewSession` in text mode, the speech stack in `--audio` and `bench`).
- **`bench turn` doesn't replay recorded sessions.** Core's docs propose replaying `events.jsonl` speech events through `TurnPolicy` to tune thresholds; that needs recordings of real speech first (the session module's `keepRecordings` isn't implemented).
- **`keys set` and `keys delete` haven't run**: there is no key to store, and by rule none was created. `keys check` has.
- **`listen` and `say` through the speakers haven't run**: `say --save` has (6.2 s of audio for a three-sentence line with `O(n log n)` and `arr[i]` normalised), but playing sound unattended wasn't worth startling anyone; `listen` opens the microphone, so it is for a person.
- **The local server is fragile on this Mac** under simulation load (Metal out of memory five times in the session, each time leaving a server that answers 404 until restarted). One simulation at a time, with the flags above, held for the completed runs.
