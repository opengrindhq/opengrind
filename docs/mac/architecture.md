# Architecture

The question format is in [catalog-format.md](../catalog-format.md).

This page is why the app is shaped the way it is, and the numbers that shaped it. What each module holds is in `mac/Package.swift`, the code and [modules/](modules/core.md).

The app is between two designs. Each part below is marked:
- **Built**: in the app or in the repo's checks today.
- **Decided**: chosen, and not built.
- **Waiting**: waits on the maintainer's choice or on a paid test.

## The idea in one paragraph

Speech runs on the Mac and only the language models are in the cloud, so a turn has exactly one network hop. No single model call can be both fast enough to answer in about a second and deep enough to notice a wrong approach, so the work is split by time scale: plain code reacts in milliseconds and owns everything that must be guaranteed; a fast model says each line; a slower model reviews in the background and leaves the fast one notes and ready lines; and the strongest model works only before and after a session, preparing a verified dossier and writing the report. The board design keeps that split and changes who draws: **models choose what to show and say, and code works out every value, every position and the moment a mark lands**. And every part is held to one rule: **a template holds form, code holds names, the question holds content**, so the teacher and the interviewer work on every question and are tuned to none.

## The roles and their clocks

| Role | Clock | What it does | State |
|---|---|---|---|
| Engine, plain code | milliseconds | Turn-taking, phases or stages, the clock, the rules on what a model may ask for. Runs the candidate's code quietly and writes the report's fact sheet. | **Built.** Laying out and checking every figure and putting ink down as its word is spoken: **Built**, and the board whenever a question's page has board data. Walking a solution, or the learner's own failing code, step by step: **Built**, in lessons. |
| Voice, the fast model (the talker) | about 1 s | Says the next line. Sonnet with thinking off in a lesson, Haiku in an interview. | **Built.** By default it writes its drawings as tags. Cueing the board in a few words instead (`show`, `add`, `see`, `put`, `point`, a mark, `note`, `picture`): **Built**, used whenever the page has board data. `run`, `step` and `try`: **Built**, in lessons. `draw "…"`: **Built**, in lessons and debriefs. |
| Second interviewer, the slow model (the thinker; the director to be) | tens of seconds | Tracks understanding or gathers evidence, writes notes and ready lines for the voice. | **Built**, running after turns no sooner than 20 s apart, and woken by a quiet check that changes the picture. Waking on events while someone works alone, writing only changed lines, a lesson notebook of its own and tools (run code, a calculator, see the board, make a figure): **Decided**. |
| Drawer, the slow model in one short call | 3.3 s and 2.4 cents a figure, measured | Turns a request in words into a figure when nothing prepared fits; code checks it and asks once more. | **Built.** The `draw` verb, the page's `figure` call that checks, stamps and puts up its reply, the prompt in the app (`DrawerPrompt`, `drawer.md`), a `drawerModel` setting, and the app's call: asked when the reader keeps the cue, one at a time and at most 6 a session, never waited for by the voice. |
| Strong model | once before, once after | Writes each question's dossier and solution, and the report or lesson summary. | **Built.** Solutions writing their figures in the one format: **Decided**. |

In every kind of interview the interviewer may put a small example on the board (a sample input, a tiny table), but never the design or the answer.

Why the board is not a tool call for the voice: a tool call cost 69 to 196 tokens a mark against 12 to 26 for a tag, and 3 of 10 tool replies never made the call. The slow side gets tools because it is not speaking.

## The speech path (built)

```
            ┌──────────────── Mac ────────────────────────────────────────────────┐
 mic ──▶ VPIO (AEC) ──▶ 16 kHz ──▶ Silero VAD ──┬──▶ Parakeet EOU (stream) ──┐   │
                                                ├──▶ Smart Turn (at pauses) ──┤   │
                                                └──▶ turn buffer ─▶ TDT v2 ───┤   │
                                                                              ▼   │
 editor (CodeMirror in WKWebView) ──code──▶ InterviewEngine ◀── runner (subprocess)
                                         │      ▲   │
                            turn ready   │      │   │ notebook + playbook
                                         ▼      │   │
                                      Talker ───┘  Thinker ──────────────┐        │
                                         │ text stream                    │        │
 speaker ◀── VPIO ◀── player ◀── TTS / phrase cache ◀── segmenter+filter │        │
            └─────────────────────────────────────────────────────────────┼────────┘
                                         ▲                                │
                              Claude Haiku 5.5 (talker)      Claude Sonnet 5.5 (thinker)
                              Claude Opus 5.5 (report, after)
```

`OpenGrindSession` exists because the app and the CLI both need to assemble an interview from the same parts (settings, keys, model and speech factories, storage); before it, the CLI would have had to copy the app's wiring.

## The path of a turn on the new board

```
 learner stops talking
        │  (engine, ms: end of turn)
        ▼
 voice ── line + cues ──▶ engine: is the cue allowed in this room, for this question?
        │                    │ yes: ask the page what the tag would do, before its sentence is spoken
        │                    │      (trial); a refused cue becomes the page's sure fix, or one short
        │                    │      repair call to the voice's model, or is dropped and told
        │                    │      at the word: lay the figure out whole, check it, reveal the next
        │                    │      part, land the ink (a repair lands after its word)
        │                    │ no:  drop the cue; the words are still said
        │
        └─ draw "…" ──▶ drawer (one call, as the cue is read) ──▶ page's trial ──▶ one retry ──▶ up after its word,
                │              in place of a placeholder card that went up at the word if it hadn't come
                │              └─ needs-run, a second refusal or 15 s: told on the next turn
                └─ cues on its figure wait for it; the voice and other cues never do

 meanwhile: director wakes on a real question, a test run, a changed board, a new stage
            (today's 20 s pace wherever someone is talking) and patches its notes
```

Time runs from the moment the learner stops. First sound was a median 1.68 s and a slow run 6.3 s, measured on one real interview with the fast interview model. A reply's text is written faster than it is spoken, so a drawer called for it starts ahead of the voice. With the setting off, the voice writes its drawing tags itself, and the engine checks and draws them. With it on, and a question page that has `board`, the app's cue reader judges each cue against the room's rights and the policy, and the page's engine draws it when its word is reached; a refusal is told to the model on its next turn in a lesson. A `draw` cue is answered at once and puts nothing up; the drawer's figure follows when it comes, and the teacher is told on its next turn that it is up, or why not.

## Where pictures come from (decided)

Every picture has one of five sources. Which may put a value on the board follows from what the question has, never from its track:

| Source | When | Cost a session | Values from |
|---|---|---|---|
| Written with the solution, checked by the build | before release | none | estimates bound by name; converted figures that type numbers carry a flag |
| Computed by running code | before release, or on the Mac in the session | none | the tests and the reference solutions, walked step by step |
| Made by a model in the session (director ahead of need, drawer on request) | live | a few cents, kept on the Mac | none where the question has tests or estimates; example values stamped an illustration where it has neither |
| The learner's own input and code | live, on the Mac, in the learner's language | none | their values put up (`put`), a run on values they said (`try`), their failing code walked on the test it failed (`run yours`) |
| The learner's drawing | live | none | read as a picture, with the typed words and attached arrows as an exact list |

Coding questions get nothing drawn ahead: their pictures are computed. System design and Build questions get their figure sets, written once with the solution; a figure gains the order its parts appear and a `use` line, so the teacher has a menu, not a script. Today the teacher never sees those figures: it reads a note and draws from memory. Only 2 of the 472 system design questions have a written solution, so only they can be taught this way; writing the rest is content work.

## The rooms and what each may do

A room's rights are a function of the room (lesson, debrief, interview) and of what the question has (tests, estimates, figures, stages), written in `formats/cues.json` and checked by the formats job. **Built.** On a question whose page has board data, the app's cue reader enforces them; on one without, the app checks the drawing tags the voice writes.

- **Lesson.** Every verb the question's content allows.
- **Debrief** (after an interview). A lesson's rights; the drawer only on request. **Decided**: their final code's breaking input beside the right answer, their final design beside the reference, and a lesson opened from the report's focus areas.
- **Interview.** An input only, only in the form the statement uses, never a view that hints at the method. No `try` yet: its silent form, which tells the interviewer the true answer, waits for its own package. No prepared figure, no solution run, no drawer. A question with no tests and no estimates has no verb at all (1,104 do).
- **The laser on the candidate's own drawing** in design and Build interviews: **Waiting**.

## The figure format and its tools (built)

One format will hold every picture: statement figures, solution figures and what the board draws. It lives in `formats/`, which is changed first.

- **Eight forms** (row, grid, chart, tree, network, sequence, picture, card) with one set of marks, built from data by one builder of paths, and a type table read from the catalog's signatures.
- **A trace** is one solution walked on one input: what each line wrote and read. A figure bound to it is written once and read at each step.
- **Cues** are the few words the voice writes inside today's `[BOARD …]` tag.
- **The number rule is checked from the data:** a writer's typed number needs a flag (376 of the 539 converted figures carry it), code's figures type none, and a drawer's text holds no digit.
- **Checks:** `jobs/verify/figure_format.py` is the reference reading, and `jobs/verify/formats.py` runs it on the worked examples with a broken case for every rule.
- **The board engine** in the page (`mac/board/src/engine/`) resolves, lays out, checks, inks and reveals figures, places marks and the laser, and reports what is on the board; `jobs/verify/figure_convert.py` turns every stored figure into the format, and the build puts them on each question page as `board`. The app carries copies of the format files its cue reader and sheet read. A conformance set made by the reference is run by the engine and the app's reader. **Built**, and the app's only board.
- **Not built:** the clean skin for pages, and a general layout library: a free graph is laid out by the engine's own layered layout (not ELK).

## The checks that run quietly in an interview (built)

In a coding, SQL or staged Build interview the app runs the candidate's code on every test their own Run covers, hidden ones included, once it has stood still for 6 s and once at the end, and shows them nothing. Their own Run always wins. The second interviewer sees the latest result as a fact the candidate has not seen; the voice sees nothing of it; the report gets all of it. Every run gives one result per test, and a failing case is written by its type. Rules: [modules/core.md](modules/core.md) § Quiet checks.

**Decided, not built:** the second interviewer's two tools (run their code on an input it picks, and a calculator), how running time grows, and a silent `try` of a number they said.

## The report's fact sheet and cited quotes (built)

Code writes a fact sheet from the session: the final run, each quiet check in brief, each bug with when it appeared and went, its smallest input, and whether a run of theirs showed it. The report model cites the candidate's sentences and code lines by id, and the app copies the words, so a quote is exact by construction. Neither has met a real report model yet. **Decided:** each score naming its rubric line. **Waiting:** the calibration set of scripted interviews with agreed scores.

## How a prompt is put together

- **Form in a template.** A static prompt states behaviour and teaching judgment with meta-names, never a question's names, values or worked example. A model copies what it is shown.
- **Grammar and names from code.** A session sheet, rendered by code from the formats and the question's own data, holds the board's grammar for the verbs the room allows (each verb's form written from its pattern in `formats/cues.json`, the values and address rules, the number, echo, ageing and replacing rules), this session's names, names of the teacher's own with every view they take, and worked cue lines. A template that states the grammar by hand fails the prompt check (`grammar`), since a hand copy drifts from the engine.
- **Content from the question.** Every value comes from the question's files, a run, or the learner.

**Built:** the two bench templates and the sheet, for the bench only; the app's prompt text moved out of Swift into resource files, unchanged; the standing check that fails when a prompt holds a question, with a baseline that only shrinks; the bench's questions drawn by rule.

**Not yet:** the app's prompts still hold worked examples from single questions (stock prices, a link shortener, an invented kennel). The check's baseline and `jobs/check-prompts/audit-2026-11-13.json` list what is left. Replacing them waits on a paid three-arm test (**Waiting**), because concrete lines may be what lets a model with thinking off write tags that parse.

## Engine

The engine is ordinary code on a virtual clock, and that is the point of it: every timing rule (when a turn ends, when silence earns a nudge, when a cut-in is allowed, when a phase must end) is a unit test rather than something a model is asked to do. Models are poor clocks and can't act between turns.

Choices that cut across modules:

- **Speculative start.** When the turn score is high at a pause, the talker request starts before end of turn is declared; if the candidate resumes, it is cancelled and nothing plays. It saves the end-of-turn wait on most turns. The cost is billed input for cancelled requests, which the cost estimate can't see (usage never arrives on a cancelled stream).
- **History keeps only what was heard.** A line cut off by a barge-in goes into the talker's history truncated at the last heard word, before it is ever sent, so the history stays append-only and the prompt cache stays valid.
- **The model asks, the engine decides.** The talker's control tags (`[TO_CODING]`, `[END]`, …) are requests the engine judges against the clock and the work done; the thinker's flags are advice the engine ignores when they are older than the latest edit or run. Both came from watching models get it wrong.
- **The talker's prompt is a frozen prefix plus one turn-scoped state message.** The prefix (persona, rules, the dossier) is cached once; the live state (clock, phase, code, last run, notebook, directive) renders for one turn and then costs nothing. The talker's copy of the dossier leaves out reference code (code in its context invites reading code aloud) and the hidden tests; the thinker's summarises long test values, because a 20,000-value test is tens of thousands of tokens on every call.
- **Each thinker run is a request of its own**, not a growing conversation: the cached system prompt, an append-only interview log (cached, one block per run), and the latest notebook with the current code in an uncached state message. Replaying every earlier notebook with its thinking made cost grow with the square of the runs (81K cached tokens a run by the end of the first real interview); the log grows only with what was said.

## Latency budget

Voice mode, end of the candidate's speech to the interviewer's first audio. The plan was written before anything ran; the other columns are measured.

| Stage | Planned | Local 4B talker | Claude Haiku, real interview |
|---|---|---|---|
| Candidate stops → pause detected | 100–250 ms | 201 ms | 287 ms |
| Pause → end of turn | 0–400 ms | +54 ms | +88 ms |
| Talker first byte | 300–600 ms | +196 ms | **+915 ms** |
| First sentence complete | +100–300 ms | +107 ms | +186 ms |
| First audio | 80–250 ms | +79 ms | +87 ms |
| **Total (median)** | **0.7–1.3 s** | **0.65 s** | **1.68 s** (p90 3.47 s) |

Everything on the Mac came in at or under plan. The miss is the talker's first byte: 0.92 s median against a 0.3 s network round trip, with ~7.3K cached and ~0.9K uncached input tokens per call. The way to close it is to play a cached acknowledgement the moment the turn ends and tell the talker it was said.

## Persistence

Everything stays on the Mac; API keys live only in the Keychain. The layout is in `OpenGrindPaths` and `SessionDirectory`. The reasons behind it:

- **The session log (`events.jsonl`) is append-only and written as things happen**, so a crash loses at most the last event, and every number in this documentation can be recomputed from it.
- **`report-input.json` holds everything the report writer reads**, so a report can be written again later (History's Write Report) without the interview in memory.
- **`outcome.json` marks how the session ended.** A directory without one was interrupted. It is written as "report pending" before the slow report call and again when the report is done, so quitting during the report still leaves a complete session; writing it only at the very end produced a class of quit races.
- **Readers fill in defaults for missing keys.** The first real session disappeared from History on a branch where decoding was strict and the store skipped unreadable sessions silently.

## Threading

- Audio callbacks only copy samples into ring buffers; anything heavier on the audio thread glitches playback.
- The engine actor is the only writer of interview state; the UI observes snapshots. One writer is what makes the timing tests deterministic.
- Model streams run in tasks the engine owns, so a barge-in or a cancelled speculative start is one `cancel()`, and the HTTP request stops in the same callback ([modules/llm.md](modules/llm.md)).
