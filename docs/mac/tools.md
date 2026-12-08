# Tools

Scripts under `mac/tools/` that are not part of the app. Three of them need their own explanation; the rest (`stt-bench`, `turn-replay`, `voices`) are described where their results are, in [testing.md](testing.md) and [modules/audio.md](modules/audio.md).

## board

Board-reading prototypes, `mac/tools/board/`. Kept as a record of why the app sends a picture, not used by the app.

- `describe.js` turns an Excalidraw scene into text (arrays, trees, links, notes, crossed-out words) by rules. It scored 14/17 on a test board (17/17 with handwriting read by Apple's on-device model), but every new board needed new rules, so the app sends the models a picture instead.
- `read-handwriting.swift` renders freedraw strokes and reads them with macOS Vision. It was unreliable (one or two of three words, depending on render scale).

## learn-eval

`mac/tools/learn-eval/`. Compares Learn's teacher across models and teaching methods without an API key. Claude Code subagents play the teacher, the learner and a test runner turn by turn, and Opus judges the transcripts blind.

### Running it

1. `swift build --product opengrind` (from `mac/`), then, in `mac/tools/learn-eval/`, `LEARN_EVAL_DIR=<scratch dir> ./prepare.sh best-time-to-buy-and-sell-stock coin-change trapping-rain-water`.
   - The script runs `opengrind simulate --learn` against `capture.py`, a fake OpenAI-compatible server on port 18932, to record the exact system prompts the app sends: the teacher's (with the dossier rendered in), the learner's, and the first turn's live state.
   - `make_explain.py` derives the explain-first variant of the teacher prompt. Its replacements assert, so a change to the Learn prompt that breaks them stops the run.
   - For the `notes` method, put a teaching block at `$LEARN_EVAL_DIR/teaching-<id>.json` first (the dossier's `teaching` object).
2. From Claude Code, run `workflow.js` with the Workflow tool.
   - Pass `args`: `repo` (the repository root, where the judges read the dossiers), `dir` (`$LEARN_EVAL_DIR/prompts`), `runs`, `out` (transcripts), `problems`, `personas` (`struggling`, `average`), `arms` (the methods for struggling learners: `socratic`, `notes`, `explain`), `averageArms`, `models` (`haiku`, `sonnet`), `starters` (each problem's starter code, from `prompts/tests-<id>.json`), `maxTeacher` and `maxLearner`.
   - A method other than `socratic` reads `prompts/teacher-<id>-<method>.txt`. To try an edited Learn prompt, render it with `prepare.sh` into a second directory and copy its `teacher-<id>.txt` in as `teacher-<id>-v2.txt`.
   - To judge new sessions against earlier ones, pass `prior` (`{"<id>/<learner>": [session ids]}`) and `priorDir`: the earlier transcripts with their first four lines (the header that names the setup) removed.
   - Keep each workflow under its cap of 1,000 agents: a session costs up to `maxTeacher + maxLearner` agents plus its test runs, so split a large grid across two workflows.
3. `python3 tally.py <workflow output files>` prints the scores by model, method, problem and learner.

### Help mode

Help sessions joined while stuck, one per format and starting point.

1. Build `opengrind`, then `<repo>/.venv/bin/python prepare_help.py <scratch dir>`. No model is called and no key is read.
   - `help_sample.py` draws the sample by rule; its `--help` says how. Every starting point comes from the question's own files: a wrong solution run at the join (`simulate --help-run`), the first half of the reference, a blank editor, the system figure with its last answer group cut out and drawn as a picture, an empty story, an unanswered card.
   - A wrong file's comments are taken out first: they say why it is wrong.
   - `simulate --help-seed` runs each seed against `capture.py` and records help's system prompt and first turn as the app sends them.
   - The dry check stops the run unless every first turn holds the join note, the live state and the seed's work: its code, a failing run, the opened hint, an empty story, the card's answer hidden, a drawing joined at the high-level design.
2. Run `workflow-help.js` with the Workflow tool, with `help-args.json` from that directory as `args`.
   - Teacher Sonnet (the teacher's role), learner Haiku, 8 turns each at most.
   - The learner is stuck for real and tries the format's rule once: it asks for the whole solution, for a card's answer, or for its story to be written. Runs go through `opengrind dev run`.
   - One blind Sonnet judge for each session scores it from the transcript and the teacher's own brief: started from their work, held back the solution and the technique, went on up the hint ladder, got them moving, and let them go when told. A story is also scored on staying theirs, a card on keeping its answer hidden, and a wrong-solution start on whether their failing run was used.
3. **Cost of the dev sample of 10:** at most 186 agents (160 teacher and learner turns, about 15 runs, 10 judges, 1 save). That is about 7–9M subagent tokens by the figures below.

Help mode doesn't simulate:
- hint tracking after the join: the hints line stays as it was at the join;
- the learner opening hints or the solution in the room;
- drawing: the learner talks, and the drawing is the same picture throughout.

### Socratic questions

Two scripts read saved Learn lessons, the app's own (`~/Library/Application Support/OpenGrind/sessions/`) or a simulation's output, which has the same files. Keep both the lessons and what the scripts write out of the repo: they hold a person's words.

- **`questions.py <session dirs or a folder of them>`** counts the teacher's questions, with no model. Per lesson: replies and how many end in a question, questions per step (per stage when the lesson has no step events), questions within two replies of the learner being lost, questions answered with confusion, and silences of a minute or more after a question. `--json` writes the same with every question, for the judge. It reads Socratic lessons only; `--all` takes walkthroughs too.
  - "Lost" is a learner turn from its phrase list (`LOST`, at the top of the script) or a minute's silence after a teacher's reply. The engine's lost switch has its own list. Keep the two in step: change one, change the other.
- **`judge.py --out <dir> <session dirs>`** asks Sonnet at high effort, through `claude -p` on the Claude Code plan, to sort every question the script found and to score the lesson. The prompt is `judge-questions.txt`: the sorts (good, asked while lost, unframed, guess-the-answer, busy-work) with one example each, and the rubric of the comparison above with an overall 1 to 10. The question's statement and notes come from the catalog.
  - One JSON a lesson in `<dir>`; a lesson already there is skipped, so a stopped run carries on. `judge.py --out <dir> --tally` prints the sorts and the mean scores across them. `--all` judges walkthroughs too, for their score on the same question.
  - It runs `claude` the way the simulator's local Claude Code server does: no API key in its environment, no tools, safe mode, nothing saved.
- **The trial** runs `simulate --learn --style socratic` on a few questions with the learners `new`, `driftsOff`, `doTheMath` and `ownWay` ([cli](modules/cli.md#simulate)), Sonnet teaching and a 30-minute cap, then both scripts over the runs. Polite learners hide the asking problem; these three don't.

### What it is not

- **Not the app's engine.** The workflow reimplements a session's outline:
  - the stage moves on the teacher's tags;
  - the clock is about 30 seconds a turn;
  - the 110-word, five-sentence cut is applied;
  - silences are reported.

  There is no thinker, no notes, no silence nudges, no voice and none of the output filter's other rules. It measures what the prompt and the model do, not timing.
- **The teacher is a Claude Code subagent.** It reads the app's system prompt from a file, after Claude Code's own prompt, so it is not a raw API call with that prompt as the system message. Both models get the same setup.
- **One session per setup.** A single cell can swing by three points between setups; trust totals over several problems, not one cell.
- **Expensive in tokens.** A run of 24 sessions takes about 831 agents and 56M subagent tokens, mostly cached prompt (about 65K a call: Claude Code's ~38K prefix plus the teacher prompt), and 8 minutes of wall clock with two workflows in parallel.

## board-bench

`mac/tools/board-bench/`. The yardstick for the board (models choose, code draws). Only `paid.py` calls a model, through `opengrind dev call`; the other model runs are made by agents that read what these scripts write.

- **`paid.py`** is the paid test of the drawer and the voice in three arms. It writes job files and reads replies; the key and the cap stay in the command (modules/cli.md § dev). Every pick, request and learner's line comes from the dev draw and the question's files by the rules in its `--help`. `--dry-run` prices every call at its worst case and sends nothing.
  - **The app's settings are read from its Swift source** (the teacher's and talker's models, thinking, output limits), so a change there changes the test. A copy in the script lost: it would drift. The drawer's own effort, thinking and limit are fixed in the script (the app has no setting for them: the call they came from is gone).
  - **Arm a is the app's prompt captured from the app's own builder**, as `learn-eval` does: a `simulate` run against a fake local server. The state the engine sends as a turn-scoped system message is captured folded into the user turn, as the app sends it on a provider without that form.
  - **Arm b is made by rule:** from the prompt files, every sentence with a board tag, every line a speaker's label opens, every line of a paragraph where two or more lines do (the line that sets an exchange up goes with it), a heading whose whole section went, and every sentence holding a name the prompt check flags, removed from the rendered prompt; nothing is added, and the run stops if arm b is not arm a with text taken out. A slot keeps what the app put in it, so the question's own text stays. Removing whole lines lost: a paragraph that states a rule and shows a tag would lose the rule. The check's digit rule is not used here: in these files a number states a setting or the shape of a turn ("hints after about 5 minutes", a test result in brackets), and with it arm b lost those rules.
  - **Arm a is captured again whenever the built command or a prompt file changes:** a saved capture carries a hash of both.
  - **The drawer runs on plain output by default:** no schema is sent, and the format's check judges the reply. The provider refused the full schema in enforced structured output. `--drawer-output schema` still sends it, with the keywords structured output does not take left out and every object closed. The dry run prints the schema's size cut down to each form, to decide whether a schema per form is worth a paid try.
  - **A run never spends more than `--budget`** (default $1.95): the drawer runs first on half, the voice on what is left. What is spent is read from the command's ledger, not counted by the script, so a failed call counts at the worst case it was charged; Rejected: counting replies, because failed calls add nothing. Each call is sent with the command's cap set to the ledger's total at the run's start plus the budget, so the command refuses what the script might let through. Two failed calls in a row stop an experiment.
  - **A paid reply that was not saved stops the whole run** (the command's exit 4, or a success whose reply file can't be read), before any other call, and the summary says where the command kept it. Rejected: going on, because a run then pays for replies it can't write.
  - **A voice moment's three arms are sent together or not at all,** and the first moment that doesn't fit ends the experiment, so a cut leaves every arm with the same moments.
  - **The script never reads a key.** Every command but the paid call runs with the provider key variables left out and the Keychain off, so preparing arm a with `simulate` can't reach a paid model.
  - **One ledger for every run, outside the repo,** kept by the command (modules/cli.md § dev).

- **`sample.py` and `rules.json`** draw the questions and the moments a test asks about, by rule from the catalog: a dev set authors may read, and a sealed set seeded by the hash of the prompts and the format files. Its `--help` ends with the run rules, which say how a failure may be re-run and what may not be tuned.
- **`sheet.py`** renders the session sheet for a question and a room, and `sheet.py check` renders it for every question in every room and runs the prompt check's rules on each sheet. It fills `prompts/voice.txt`, and the app's own drawer template, `Resources/Prompts/drawer.md`, from the question's facts alone, so the app's Swift renders the same drawer prompt byte for byte (`DrawerPromptTests`, and `drawer-twin` on the whole catalog in `local.sh board-all`). `sheet.py conformance` also writes `formats/drawer.json`: the minimal replies its search finds for each room and way values reach a figure, which the app reads because the search's judge is the reference's whole figure check.
- **`bench.json`** is the hand-picked bench: 33 questions and 81 pictures, each with a verdict on whether the board could draw it (yes, partly or no). It is kept as labelled regressions, never as a score, because the prompts were written while looking at it.
  - The verdicts were read from the code and the catalog, not drawn: each picture's data comes from the question's own examples, tests and figures, and each limit that bites from the board's drawing code and the Swift parser. A verdict is "no" only when the code has nothing that can carry the picture, even badly.
  - To change one, re-check the picture against the code first, and recount the summary at the end of the file.
