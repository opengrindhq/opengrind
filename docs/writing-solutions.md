# Chapters and app tasks

**A new HLD, LLD or ML question is written as a story: start at [writing-stories.md](writing-stories.md), not here.** This page is for what isn't a story yet:

- a GenAI or AI infrastructure question, which is written as a chapter with HLD's files ("An HLD solution");
- a fix to a question that still has a `chapter.html`. A fix keeps the chapter's format. Rewriting one means writing its story;
- an app task, and the checks of a Codebase question;
- a design round of a new kind.

What each file holds, and the bar each part must meet, are in [catalog-format.md](catalog-format.md). How to write a picture is in [figures.md](figures.md). How an explanation reads, whatever its format, is in writing-stories.md, "The outline" to "Words": a chapter keeps its five steps, which the check requires, and tells the story inside them.

**Examples of the chapter format:** any question with a `chapter.html` (`ls catalog/questions/system-design/*/*/chapter.html`): Vending Machine for Build, Ad Click Prediction for ML, and a GenAI or AI infrastructure question for HLD's files. Where this page names one of URL Shortener's figures, it means how that chapter drew it.

**Rules that hold for every kind.** Written fresh in plain words, never copied. No outside site named or linked. No number, cost or result written by hand: HLD and ML numbers are formulas, a figure's numbers are bound by name, and Build answers come from running the reference. The check enforces what it can count; the rest is a reader's judgement, so every solution gets a second reader ("Review" below).

## The files

A design question's folder holds these.

| File | What it holds |
|---|---|
| `solution.yaml` (HLD, ML) | The estimates (`assumptions` and `formulas`), `rubric`, `commonMistakes` and `vocabulary`. No `highLevel` and no `figures`: they are in `figures.yaml` |
| `build.yaml` (Build) | The blueprint, with no `figures` |
| `figures.yaml` | Every picture of the question, the whole system and its flows included, written in figure format 1 |
| `chapter.html` | The solution as people read it. It puts each figure in place by id |
| `dossier.yaml` | What Learn and Interview know beyond the chapter. It names figures by id, says which go up for a clarification, a wrong design or a deep dive, and holds the lesson's order |

## chapter.html and figures

The chapter puts a figure in place with `<figure data-figure="id"></figure>`, and introduces it in a sentence with `{{fig:id}}`, which becomes "Figure 7" numbered through the chapter. That holds for `diagram` and the flows too: `data-system` and `data-flow` are the older file's words and are refused. Every figure of `figures.yaml` is shown by the chapter. A table you wrote stays `<figure id="…"><table class="compare">…</table></figure>`, and it too needs a `{{fig:id}}` sentence. Give it an id of its own: one that is also in `figures.yaml` fails as appearing twice. A deep dive's board figure must sit inside that dive with `data-figure`; a `{{fig:id}}` sentence pointing back to a figure placed in step 2 doesn't count for the dive. Chapter prose takes estimates (`{{id}}`) only: `{{given.x}}` is not supported there, so write the value in words that match the figure.

## The dossier and figures

The dossier names figures by id (`hash`), or by id and one of its groups (`diagram:cache`). A figure alone means its groups as their roles allow; a group named is what goes up at that moment. Every name must be a figure of the file (or a map the build adds, `classes-map`), and every group one of its groups.

- **`clarifications`**: `figures` may name only example groups (`hash:addresses`), since an interviewer may show nothing else. Add one where a case answers the question faster than words.
- **`wrongApproaches`**: `figures` names the figure that shows the case that breaks the design (`hash`, `scramble:counters`).
- **`deepDives`**: every deep dive names at least one figure, the ones its `h3` in the chapter uses, and has a `push`: the second push, said when the first answer stays at the surface. A push is a concrete situation that tests the good answer ("The cache restarted at the evening peak. Walk me through the first second for one popular link."), never a hint at the fix.
- **`followUps`**: `figures` is optional.
- **`teaching.lesson`** replaces `visualScripts`, which is refused beside a `figures.yaml`. It is the order a lesson takes, 4 to 14 steps, one for each question the design answers, from requirements and estimates through the deep dives to what breaks first. Each step is:
  - `ask`: the question that opens it, in the teacher's words;
  - `goal`: the exit test, what the learner can say or do before the lesson moves on. Write it as something you could check in a transcript: "Splits creating from opening, each sized for its own load", "Works out both rates and says the system is mostly reads". Never "understands caching". A Socratic lesson asks each step one deciding question, worked out from its goal while the lesson runs, so the goal names the idea the step decides.
  - `figures`, for most steps: what goes up in it. Name the whole system's groups across the steps in their order (`diagram:start` in the first step, `diagram:cache` in a later one). The board keeps the map up from its first group and grows it in place as each group is named, lighting that part (docs/mac/modules/board.md § A lesson's map). How to write a lesson that builds the map is under "A system design lesson that builds its map".

  Don't write a question step, a whole-system step first, or a recap. A design walkthrough opens with "The question" of its own: the problem in plain words, with the figure `question` up, else `load`. Then, when its steps show `diagram`, comes "The big picture": on the map as far as your first step's group of it, or on `diagram:all` when your first step names no group. It ends with a recap of its own on `diagram:all`. A Build lesson whose steps show `classes` opens on the classes' map with no question step: as far as the group of `classes` its first step names, so a lesson that builds the classes up one at a time doesn't show them all first, or whole (`classes-map:all`) when its first step names none. Your first step comes after these.
- **The question's picture** (`question` in `figures.yaml`, optional): draw the question, not the answer. Put in the people and outside systems that use it, what they do, and the three or four numbers that shape it, as labels from `given` or estimates. Name no part of the solution: no store, queue, cache or service of the design. A network of the actors around one plain node for the system, or a picture, both work. The lesson's first step shows it; without it, that step shows `load`.
- **Numbers in the dossier** are estimates, `{{id}}`. The dossier can't name a given value, so a push or a probe that uses a figure's case says its values in words that match the figure ("eighty-four last minute, thirty so far"), and the reviewer checks they agree.
- **`neverReveal` and `safeWords`**: hold back the names of the strong answer's ideas. A held-back phrase may not appear in a figure's title, in a group label, or in any text of an example or setup group, since the sheet gives those to the voice from the start (a figure whose groups all name a stage waits for that stage). The check matches a phrase where a word starts, so "exploration" also catches "explorations". Give each phrase of `neverReveal` a `safeWords` entry, in block style: `for`, the phrase, and `say`, words that name the thing without giving it away ("the numbers a server holds" for "blocks of numbers"). Those words must hold no held-back phrase.

## A system design lesson that builds its map

A lesson can put the whole-system map up a box at a time, light each part as it is taught, open a box in place to show what it keeps, and end on the whole map. The board and the app do that for every question; the question's `figures.yaml` and `dossier.yaml` turn it on. URL Shortener's are the example. To convert a question:

1. **Put the map's groups in teaching order.** In `diagram`, the first group (`start`) is one request's path from the person to where its answer is kept, with the fewest boxes that make it work. Each later group adds what one lesson step adds (`data`, `paths`, `cache`, ...), in the order the lesson adds it. Give each box and arrow the `reveal` of the group that brings it; one with none comes in the first group.
2. **Give every box a job note.** `note:` says in a few everyday words what the box does ("sends people onward", "gives servers numbers"), never its technical name again. A reason goes in `hover`.
3. **Use plain arrow words.** An arrow says what happens, as a verb a newcomer reads ("looks up the code", "saves the link", "reads it if not cached"), not a protocol or a method name.
4. **Give the one or two boxes worth opening their insides.** Usually the main store: `compartments` with `lines` ("code → long address", "owner", "expiry date"), each line's `reveal` the group of the step that teaches it. Naming that group opens the box on the map, so the step needs no separate table. Leave every other box closed.
5. **Tie the flows to the map.** Every actor of a sequence and every node of a flow that is a box of the map is `of: diagram`. Showing the figure lights those boxes on the map, so the learner sees where on the whole it runs.
6. **Use real cases.** Rows and sequences show values from `given` (a number in, a code out), never "x" or "some id".
7. **Draw every promise the design makes.** A delete, an expiry or an outage the lesson talks about gets a figure of its own, usually a short sequence over the map's boxes with a second group for what happens next. Said and not drawn, a learner doesn't keep it.
8. **Write the lesson in the map's order** (`teaching.lesson`):
   - The first step walks one request through the first group: `figures: [diagram:start]`. The app's opening puts the map up that far.
   - Each later step names the map's group it adds or zooms into first (`diagram:cache`), then its own figures (`decide`). A step that zooms into a part already up names that group again, which lights it.
   - The step that teaches what is kept names only the store's group (`diagram:data`). The tables go up later, with the step that needs them (the clicks table with counting).
   - A goal keeps the reason that makes the design hold, not only its name: how parts that work side by side never clash (the allocator moves its mark past a range before it hands it out), what a delete does to the cache.
   - URL Shortener's order is a good default: the map with one request through it, what is kept, the numbers and the split, the cache, where codes come from, codes that can't be walked, counting, delete, one create, what breaks first.
9. **Run `jobs/local/local.sh check <id>`.** A question whose first step names no group of the map still opens on all of it, so an unconverted question keeps working as before.

## An HLD solution

The question folder is `catalog/questions/system-design/hld/<id>/`.

1. **Write the outline, then decide the design,** before any file: the story (writing-stories.md, "The outline"), the requirements, the scale, the final system and the two or three deep dives. Most rewrites came from finding the design halfway through the writing.
2. **Write `solution.yaml`:** the estimates (assumptions and formulas), then `commonMistakes`, `vocabulary` and `rubric`. The schema caps them: 3 to 32 assumptions, 3 to 32 formulas listed as sums (up to 16 more may be `aside`, worked out only for a table or to place a figure's parts), 3 to 6 each of `commonMistakes` and of the rubric's strong and weak lists, 6 to 16 vocabulary terms of 40 characters or less. Write to the caps from the start; a pilot lost rounds to them. Then check that each claim you mean to make holds at these numbers: a node 23% full does not "evict once full", a 1.2x overload is not one "copies can't absorb", and a stampede rate is the one after the near cache. A failure case that is not a failure at the estimates is a wrong lesson. Size what the design depends on (the logs, the labels) too, leave headroom in fleet sizing (N+1, a target utilisation), and give every claim a number or drop it.
3. **Write `figures.yaml`.** First `diagram`, with its groups in the order the design is built up; then the flows, each actor `of: diagram`; then the figures of step 2 (the bars of the estimates and the tables) and of each deep dive. For each figure, pick its pattern of groups, write its title, and put every chosen value in `given` as you go. A figure shown at one lesson step must not hold the answer parts of a later step: the whole schema at the sizing step gave the version columns away. Split a table figure into reveal groups by lesson step.
4. **Write `chapter.html`,** five steps in order, to the standard in `catalog-format.md`, telling the outline's story inside them: in step 3, grow the design from the simplest one that works, a step at a time, and end on the whole system. Put every number in as `{{id}}`, and every figure in with a sentence that says what to notice. For each fix, write the line "what can still go wrong": a mechanism has limits of its own (a delete marker's lifetime, eviction, a restart), and they are the second push. Where a ring gives each node many places, there is no single "next node"; don't write as if there were. Decide every choice an interviewer would leave open, in the chapter.
5. **Run the checks** ("The checks", 1 to 3) until they pass. When a figure is crowded, split it in two rather than shrinking its labels.
6. **Look at it** (see "Looking at a design chapter"), every figure, light and dark.
7. **Write `dossier.yaml`** so Learn and Interview open for it. It takes the solution's `{{id}}` numbers; nothing in it is typed twice. How is under "An HLD dossier".
8. **Run the checks again, all five.**
9. **Review, then land** (below).

### An HLD dossier

Write it last, from the chapter: it must say what the chapter says. URL Shortener's is the example.

1. **Clarifications start from step 1's questions,** with the chapter's answers, then what else a candidate asks: what is left out, how fast, which regions, what the outside services offer. An answer says what the product needs, never how to build it. Split a question whose full answer would hand over several deep dives, so each part is said only when asked. Where a figure's example group shows the case, name it.
2. **Scale is the assumptions as sentences, with the results they lead to,** all as `{{id}}`. A value is built with its unit, so read the built text: "{{location_qps}} indexed writes" comes out as "500K updates/s indexed writes". Read `dossier` in the built `q/<id>.json` (check 2).
3. **Approaches run from the first sketch to the chapter's design,** and the wrong ones come from `commonMistakes` and the rubric's weak list, each with a case, a probe the interviewer can say, and the figure that shows the case. The build adds `commonMistakes` and `vocabulary` to the notes, so don't copy them in.
4. **One deep dive for each `h3` in step 4,** the question being the problem it opens with; the good answer is its options, its choice and what can still go wrong; then its figures and its push. Follow-ups come from step 5 (what breaks first, what we would build next) and the interviewer's questions in the chapter.
5. **Hold back the names of the strong answer's ideas, and keep them out of everything said aloud:** clarifications, the wrong designs' cases and probes, hints, the deep-dive and follow-up questions, and the figures' titles, labels and early groups. The app drops an interviewer sentence that says one until the candidate has said it or a hint containing it is reached. A question can point at the problem without naming the fix: "a month from now, how do you know the money is right?", not "how do you reconcile?". Write the safe words.
6. **Write the lesson** from the outline's steps, one idea a step: requirements, the numbers that decide, the system grown a group at a time from the simplest design, each deep dive, a walk through the flows, what breaks first.
7. **Run the checks, all five.** The listing in `system-design.json` must show `learn` and `interview` in `modes`.

**What readers found in the first six AI infrastructure questions,** and they hold for any HLD question; look for them before a reader has to:

- A cost that grows faster than its input left out of the sum: attention over a long prompt grows with the square of its length, about as much again as the weights' work at a hundred times the average prompt. Say which terms a sum leaves out and show they are small at the question's numbers.
- Head-of-line blocking inside a fair mechanism: a step that gave its spare budget to the first prompt in line let one long prompt hold up every short one. Wherever work is shared out, say the order and what one very large item does to the small ones.
- A fence on one write path and not the other: a slow worker's late write was refused by the online store and appended to the offline history. Every store a retried or replaced worker writes to needs the same attempt number or commit check, and every count or bill is keyed by item and attempt.
- A decision taken by each machine that only works if all take it: machines skipping a save one by one leave a checkpoint with shards missing. Say who decides for the whole job.
- A recovery that sets off a second failure: when a store regains its quorum, every lease looks expired at once. Extend leases before acting on any expiry.
- Sunk cost in a break-even: whether to swap a slow machine depends on how long it will stay slow from now, not how long it has been.
- A sampling check sized by nothing: give the share sampled, its rate, and what a clean month proves (a rate below a bound, never zero).
- A promise drawn at the wrong boundary: reuse shared within a team when the promise was per user.

**A GenAI question** is written as above, with the track's rules on top: the task framed before any model and what a model must not decide, tokens and dollars in the estimates, a streaming API, evaluation with real metrics in step 4, and what quietly gets worse in step 5. What the readers of the first six found, so look for it before a reader has to:

- A reuse rate, a hit rate or a cache claim with no memory or time behind it. Size what holds it (GPU memory, host memory) and how long it keeps an entry at the question's rates.
- A rule applied to every request that only fits some: a "nothing relevant found" handoff that also catches questions needing no retrieval.
- An action checked when it is proposed and run later: recheck eligibility at confirm and at approval, and let an unconfirmed proposal lapse.
- Injection answered only by "treated as data". Say what a fooled model can reach: rendered links and images, outbound fetches, another job's results, a checker reading the same text.
- Retries and replans that make new keys for the same side effect; settle what was started before replanning.
- A mechanism said of a model that it doesn't do: the same seed at another size or step count, a check machine with no network that still clones.
- A wait or a cost that leaves out the model's own time per token.
- Gates with no allowance for run-to-run noise, a metric that needs labels a new output can't have, and no scoring against tests or references where the answer can be checked.
- A trigger or a rate that doesn't follow from its own numbers (a pause shorter than the gap between keys).
- Edits that depend on each other (a new assumption, its formula, the sentences using it) are undone when applied one by one; apply them together.

**What the readers of the next 58 found,** across both tracks and on top of the lists above. Each came up in many questions, so look for it before a reader has to:

- No headroom: capacity sized at the planned or average load, with nothing for a lost machine, a restart, a failover or the evening peak ("94% busy, with room to spare", then one worker dies).
- A time promise not summed along its path: checked at the mean, for one request alone, or for one hop, when several steps run in turn and a share of them time out.
- Numbers typed in prose ("a few hundred milliseconds", "about a tenth") where an estimate belongs; when the estimate changes, the sentence is wrong.
- A word stronger than the numbers: "never", "almost never", "most", "no moment when", with no estimate behind it.
- A cost that leaves out money that is spent: the idle fleet, spares, a warm pool, the checks' own runs, label work. Accelerators are paid for all day, not only while busy.
- Unlike things compared, or the wrong denominator: a cost per interruption set against a cost per whole run; a share of one kind of request computed over all requests.
- No story for a dead, hung or looping worker: no heartbeat, no deadline, no one who decides. A crash loop that restarts its own deadline clock because the start time isn't stored.
- Two actors on one state with no compare-and-set: a person and an automatic trigger both rolling back, or two services deciding one hold a second apart.
- A check that can't fail, because the test shares its input with what it tests (planted values that the final scan also refuses on).
- A straw-man option, or a choice justified by a reason the numbers don't support.
- And outside the chapter: a `technique` line that lists the design or three methods instead of naming one, and the 32-assumption cap, which 41 of these 58 hit. Plan the estimates against it from the start, so the claims that need a number get one; whether these tracks need a higher cap is open.

## An ML solution

An ML round is talked through on a board, like HLD: no code, nothing to run. What differs is its order and where it goes deep; the files are the same and the standard is "An ML round" in `catalog-format.md`. The question folder is `catalog/questions/system-design/ml/<id>/`. Video Recommendation is the example; read it whole before writing another.

1. **Decide the answer before any file,** on paper, in this order:
   - the business goal, what the model predicts, what counts as a positive, and the metrics offline, in an experiment and as guardrails;
   - what is logged, how a label is made from it and what is wrong with it, how negatives are sampled, and which features must be fresh;
   - a baseline that needs no training, the model that replaces it and why, and whether the number of items forces stages (retrieval, ranking, re-ranking);
   - three or four deep dives: one on the label or the features, one on the model, and one where this problem is hardest (in the pilot, what the logs can't show);
   - how it would fail quietly and how you would see it.
2. **Write `solution.yaml`'s estimates.** ML uses few numbers and uses them to scope: users and requests, the size of the catalogue, the deadline, the examples a day, and the sum that shows why stages are needed (time per candidate, and how long scoring everything would take). At most 32 assumptions (the schema's cap, as for HLD). A constant is an assumption, never a number typed inside a formula.
3. **Write `figures.yaml`.**
   - `diagram` has two paths: a request being answered, and data becoming a trained model. Its groups: the request as setup, then one answer group for each part (finding candidates, scoring, rules, learning).
   - Two flows, `serve` and `learn` in the example. Keep each to six lifelines or fewer, or it goes over 680 wide; say the rest (stream jobs, index rebuilds) in the text.
   - Figures that taught well in the pilot: a `tables` network of one training example with every label column; a `flow` network of logs becoming labels and features; a `row` scoring one session under two labels (an example, then the verdicts); a `flow` network of the stages with sizes as estimates; a `flow` network of the model's outputs feeding one score; a `row` for position.
   - Draw what an ML answer usually leaves as words, each at the step that needs it (Payment Fraud Detection, the story example for ML, has them all): a metric tree, a `flow` network from the business goal down to the online measures, the model's target and the offline measures, guardrails beside (step 1); a label timeline, `bands` on a day axis from the decision to when each label is final (step 2); training-serving skew, a `flow` network of the served values logged into the training row and a recompute compared with them (step 2); a gate ladder, `bands` of the gates in days for a routine refresh against a new design (step 4); a monitoring join, logged decisions joined with outcomes as they mature, with the earlier alarms beside (step 5); and the feedback loop, a `flow` network from score to action to what is observed to labels to the next model, ending on an end node rather than a back edge, marking where the blind spot enters and what cuts it (step 5). These are recommended, not checked.
   - Ids, times and counts in example rows are given values (`r-81f2`, `2026-11-12 19:04`, `412`).
   - Each stage of a cascade or funnel needs its input count and its cost on that count, and what cuts the candidates before each model. Units must hold: core-days are not days, and a cost "split over cores" must need splitting.
4. **Write `chapter.html`.** Steps 2 to 4 hold the deep dives, each under an `h3`; anything else in those steps goes under an `h4` and comes before them. Step 1 has two written tables (goal to label, metrics). Step 3 says how the deadline is shared between stages. Step 4 opens with a table of the offline gates and the experiment.
5. **Run the checks** 1 to 3 until they pass. The check applies the ML standard because of the track.
6. **Look at it** (below), every figure, light and dark.
7. **Write `dossier.yaml`.** The rubric has one row for each of `framing`, `dataAndFeatures`, `modelChoice`, `evaluation`, `servingAndMonitoring` and `communication`, and each row must match what the chapter teaches: what the logs can't show belongs to evaluation; drift and fallbacks to serving. The interviewer's notes must agree with the round's minutes (6 for framing, 9 for data, 10 for the model, 11 for the deep dive, 6 for evaluation and monitoring). Hold back the names of the techniques the strong answer reaches (in the pilot: two towers, position bias, exploration, long watch), never a word the statement uses, and keep them out of titles and labels: the pilot's embedding figure is titled "Finding videos close to a viewer's taste". Figures, pushes, the lesson and safe words as for HLD.
8. **Run the checks, all five. Review, then land.**

What readers caught in the ML questions is in [writing-ml.md](writing-ml.md).

## A new kind of design round

Data engineering, mobile, frontend and embedded rounds each run in their own order, so each gets what ML got before its first solution. GenAI and AI infrastructure questions are written as HLD questions for now, with their track's rules on top: follow "An HLD solution", and the question folder is `catalog/questions/system-design/<track>/<id>/`. For a round of its own, the work, in order:

1. **Find out how the round is run:** reports people shared and how companies describe it, for the phases and their minutes, what interviewers push on, the numbers used, what is drawn, and the nearby rounds that are not design (coding, quizzes). Put the findings in the pull request description.
2. **Decide the five steps** and write them as `catalog/topics/system-design-phases-<track>.yaml`, the same shape as HLD's file. Keep five: the chapter page, the build and Practice depend on it.
3. **Write the standard** as a function beside `_ml_standard_problems` in `jobs/verify/sd_chapter.py`, chosen by track in `problems`, and add the track to `SOLUTION_TRACKS` and its six dimensions to `RUBRIC` in `jobs/verify/system_design.py`. Add the dimensions to the dossier schema's enum.
4. **Give the app the round:** a case in `DesignRound` (`mac/Sources/OpenGrindCore/Model/DesignRound.swift`) with its phase names, six dimensions and minutes; the new dimensions in `RubricDimension`, their names in `Format.rubricDimension`, and loose spellings in `LenientEnums`; the stage titles and lines in `DesignStage`; and its wording in `Directive` where HLD's wouldn't fit (the intro, moving on, over time).
5. **Write the round's prompt parts,** one file per part, `design-<part>-<track>.md` in `mac/Sources/OpenGrindCore/Resources/Prompts/`: `round`, `learn-round`, `order`, `phases`, `advice`, `learn-advice`, `finish`, `strength`, `timeline`, `teaching` and `path`. HLD's and ML's files show what each part is for. A missing part makes every prompt for that round fail to render, which the round's test catches.
6. **Test it:** a suite like `DesignRoundTests` for the round's names, dimensions, prompts and directives; the HLD prompts must still render as before.
7. **Write a section in `catalog-format.md`** and the steps for its solutions on this page. Put the reasons for the round's shape in the pull request description.
8. **Write one pilot question** to the new standard, look at it, and land it before writing more.

## A Build solution

A Build solution has two halves: the blueprint, which makes the question a Build question, and the chapter, which is the solution people read. The question folder is `catalog/questions/system-design/lld/<id>/`. Do the blueprint first: the chapter and the class diagram are checked against its code.

### The blueprint

1. **Write `build.yaml`:** formats, summary, scenario, signature, requirements, stages, twists, `design.overview` and hints. Pick only the formats that suit the problem. It has no `figures`.
2. **Write the reference twice,** in `solutions/python/` and `solutions/java/`, as real projects split into files the way a strong candidate would. Use the same class, field and method names in both, with Python in snake case. The diagram is checked against both, and every difference becomes a rename later.
3. **Write the tests** in `tests/<stage>/examples.json` and `hidden.json`, every `expected` left `null`. Run `python jobs/verify/lld_build.py <id> --fill`. It fills them from Python once Java agrees. Never type an expected value.
4. **Run `python jobs/verify/lld_build.py <id>` until it passes.** A later stage only adds, and time, ties and bad input are arguments and rules, never chance.

### The class diagram

It is one figure in `figures.yaml`, a `network` of style `classes`, checked against the reference code. Vending Machine's `classes` is the example.

- **A box per class** that teaches. Leave out helpers that don't. `label` is the class's name as the Java reference has it; `layer` sets its column, so ownership reads left to right, with the parts a twist adds below; `kind: interface` for an interface.
- **Its job,** as `kind` on a class that isn't an interface, picks its fill: `front` for the class the tests call, `logic` for one that runs the rules, `data` for one that only holds values, `rule` for a rule or strategy that can be swapped. Leave it out and the board guesses (an interface or what implements one is a rule, the one class nothing holds is the front, a class with fields and no methods is data, the rest logic); write it where the guess is wrong. A sequence actor with the class's label wears the same fill.
- **Its job in words,** as `note` on every class: two to four plain words, drawn in its box under its name, on the map too ("keeps the marks", "says who won", "what the tests call"). It is what the learner reads on the map before any member, so say what the class is for, never how.
- **Members** go in compartments titled exactly `fields` and `methods`, one `text` a line. Keep them short (`pick(spots, size)`, `Map<plate, Ticket>`), because three boxes in a row must fit in 680. Write every field the code has: the board leaves out a field whose type is a class the box has a line to, and spells a method an interface already shows as `name(…)`. Every member with a colon or a comma is quoted: `text: 'garage: Garage'`.
- **Relations** are edges with a `kind`: `owns`, `uses`, `implements`, `holds` or `knows`, and `many: '*'` where one holds many.
- **One group per stage, or one per class.** The first group is the design before any stage, role `answer`, labelled. Then one group for each stage that adds a class or a member, role `answer`, with `stage:` naming the stage's id in `build.yaml`. A class or a member a stage adds carries `reveal:` with that group. A stage that adds nothing has no group. A chapter that builds the classes up one at a time gives each class its own group instead, in teaching order: the first class alone in the first group, then a group for each class or member after it, each naming the stage that brings it, so a stage may have several groups. The lesson then opens one class at a time on the map. Elevator's `classes` is the example.
- **The map.** The build adds `<id>-map` after each class diagram: the same classes, relations and groups, without members (most class diagrams don't fit the board whole at a readable zoom, and 60 of 69 did without members). Never write one. A lesson teaches on the map, not on the class diagram: it stays up beside the notes, lights the class a step is about, opens one class in place with the members taught so far, and shows what a stage touched (the classes lit, `+ method` on each, `new` on a new class). The full class diagram goes up only when the learner asks for it.

### The chapter

1. **Draw the class diagram first** (above).
2. **Add the other figures:** a `sequence` of the main call (one `answer` group with `each`), a `states` network where something has a lifecycle, and the figure of each stage's idea. A Build question has no estimates, so every number in these, a time, a spot `S-1`, a fee, is a given value or a formula over them.
   - **A picture at each decision.** Where a class has a tempting choice and a better one (a queue of presses against a set, two flags against one state, an `if` on a mode against a part the class is handed), draw the case where the tempting one fails: a picture drawn by hand of the same input both ways, a `row` of it, or a `grid` of what each choice allows.
   - **A verification trace.** A `row` of one run: the calls as the `example` group, the state after each as the `answer`. Take every outcome from running the Python reference, never from working it out.
   - **The race,** for a question with threads: a `sequence` of two callers whose calls overlap, and a `chart` of `bands` of who holds the lock when.
   - **Draw the idea in the form that fits it:** a `grid` for which call is taken in which state, a list of steps as a `sequence`, a timeline as `bands`, rows of data as `tables`.
   - **A `row` is only an example, then its outcome:** an `example` group of the input, then the `answer`. A row whose strips are not a case is the wrong form.
   - **State arrows carry plain words,** what happens ("a mark on the line", "last stop"), never a return value (`move: false`) or a call.
3. **Write `chapter.html`,** every part your formats need, in the fixed order, each figure in place with `data-figure`. Tell it as a story inside the parts, as writing-stories.md says: in `classes`, go from the nouns to the classes, then one class at a time, each with its state, its tempting choice and the better one with their picture, and its members; the classes table comes last, as the summary. A pattern comes in at the change that earns it. `flows` ends on the trace. The check doesn't enforce this order. Take code from the reference with `<pre data-code="Class.method">`, never retyped. Cut `design` in `build.yaml` down to `overview`.
4. **Run the checks** 1 to 3 until they pass (`lld_build.py` for check 1). When the check says a class, field or relation isn't in the code, either the diagram is wrong or the two references disagree. Fix the diagram, or rename in the reference so both say the same thing. Never change a test.
5. **Look at it in the app,** in light and dark, at the room's width and the question page's. Bundle the catalog with `mac/scripts/bundle-catalog.sh`, build, then run `.build/debug/OpenGrindApp --build-tour --build-tour-question=<id> --demo --snapshots=<dir> --catalog-dir=<mac>/build/catalog --appearance=light` (and `=dark`) from `mac/`. It photographs the rooms in each format and saves `chapter-<format>.html`. Open each of those full length at 680 and 420 wide. Headless Chrome won't make a window narrower than about 500, so load the page in an iframe of the width you want. Look at every figure.

### The dossier

Write it last: it leans on the chapter and the code, and only a question with a chapter may have one. Parking lot's is the example.

1. **Start from the chapter's classes table.** Each class with a job of its own is an entity; its "Does" and "Doesn't" columns become its responsibility. Mark `optional` a class a good design may fold into another, like an interface Python leaves to duck typing.
2. **Clarifications are only what no requirement answers.** The requirements already carry their question and answer, and reach the interviewer stage by stage. Add what is left out (payment, gates), the scale, threads, and whether a demo is wanted.
3. **Approaches run from one class to the strongest split,** and the wrong ones come from the chapter's mistakes part. For each wrong design, write the case or the change that breaks it as a sentence an interviewer can say in class design, a question that lets the candidate find it, and the figure that shows the case. Neither may use a held-back word: the app drops a sentence that says one before its stage opens, so a case built on a twist ("motorcycles arrive") never reaches the candidate. Say the change in general words instead ("a new kind of vehicle arrives").
4. **The hint ladder is about the design,** gentlest first, each with when it fits. Never put a later stage or a twist in a hint: in the first mocks the interviewer used a hint that named chargers in class design, which gave the third stage away.
5. **Tie each deep dive to the stage whose code it needs, and each follow-up to its twist.** The chapter's twists part has the answers. Each deep dive names its figures (a stage's group of the class diagram, `classes:chargers`, for a stage's dive) and has a push.
6. **Hold back** the pattern's name, the reference's class names, and the words of a later stage or a twist. Nothing the candidate reads from the start, figure titles and group labels included. Safe words for each.
7. **Write the lesson** in this shape: the map, one call through it, then each step opens the class it is about (or, for a chapter built up one class at a time, the map grows a class a step, from the group the first step names), its life (the states figure), what each stage touched, short stops for the edge cases, the code, and a recap on the map. A step names the class diagram's groups (`classes:boards`), which the lesson shows on the map. For the whole shape name `classes-map`; never the whole `classes`, which goes up only when the learner asks. Don't write the recap: the app ends every lesson on the map.
8. **Run the checks, all five.** `lld_build.py` also refuses a class that isn't in the Java reference, a joined-up name the code and the chapter don't have, a clarification that repeats a requirement, and a held-back word said too early: in a clarification, a wrong design's case or probe, or a first-stage deep dive, and a later stage's word in a hint.
9. **Run mocks,** an interview and a Learn session for a strong, an average and a struggling candidate, and read the transcripts (the command is check 5, with `--build-format`). Look for a later stage or a twist named early, a design graded while it is made, hints out of order, a claim the code doesn't support, and the interviewer reading its instructions aloud. A dossier fix is usually a sharper probe or hint; a prompt fix goes in its own pull request, with the transcript that showed the need.

**What the review of the first five found,** so look for it before a reader has to:

- A stage said to leave earlier code alone when the method's signature had in fact widened.
- A twist answered with the opposite of a choice the chapter had just argued for.
- A guarantee the code only keeps by agreement, stated as if the code enforced it.
- In a format without stages, wording that leans on stages ("what the second stage added").
- A class the text relies on missing from the diagram.

## An app task

A task on an app: a brief, a few small patches and the framework's test files, the same in Spring Boot, Django and Express. What the files hold and what the check enforces are in `catalog-format.md`, "Apps and app tasks". The app's own tasks show the pattern; read two of them, one Medium and one Hard, before writing.

1. **Design against the code.** Read the app's README and the code the task will touch in all three frameworks first. An idea that needs something the app hasn't got (a table, a module, a rule) changes the idea, not the app: a task changes nothing shared but its own patches, and a build phase's feature is an endpoint the app already has that the start's patch takes out. List the bug shapes the app's other tasks use, and the other app's, and don't repeat one a candidate would know at once (a security path rule, the server's clock instead of the app's, a wrong status code).
2. **One bug, its own tests.** Each test is broken by exactly one bug, and a bug can't hide another at the start: if fixing one bug changes what another's test sees, move a test value until they are apart. Two writers can share an app when their tasks touch different files; split them that way.
3. **Write it in one framework, then the others.** Take every expected value from running the reference, never from reading the code. Keep the frameworks equal in difficulty: a bug that is one line in one framework and needs framework knowledge in another is a different task, so even them out or say so in the review.
4. **The brief and everything the start shows.** The brief is a ticket: symptoms, never a cause. The statement, the summary, the technique, the test names and messages, the README and every comment in the start must not name a bug or its fix; the start's patch rewrites a comment that would. Name tests the way all three frameworks fit ("the booking tests", not `BookingTest`). A test's exact error text must be findable in the README or in code the start keeps; otherwise test only that an error came back.
5. **Tests that stay true.** Use the app's fixed clock, never the real one. Spring's `@Past` and `@Future` read the real clock, so a date one of them checks must be far from today (the year 2999). An Express test file runs in one process with the others, so it has no `describe` and no top-level hooks: each test builds its own app. A Spring test doesn't mock a final class or a static method (Windows runs Java with the subclass mock maker). A Spring test class that is `@Transactional` keeps the entities it loaded across requests, so a test that counts queries flushes and clears the entity manager first. Spring Data skips the count query when the first page isn't full, so a test of a page's total uses a page size smaller than the rows. Give a query count room for a different correct fix (a join, a batch, a prefetch) and still fail a query per row.
6. **The checks, in this order.** `python jobs/verify/apps.py <id>` (the run checks need the framework runner; Spring runs take a few seconds each). `python jobs/verify/plain.py`: the technique is at most 18 words and one method, with no "or" joining two. Then `jobs/local/local.sh check <ids>`. In a git worktree there is no `.venv`; set `PYTHON` to the main checkout's `.venv/bin/python`.
7. **A second reader** of the content (as "Review" below): leaks, fairness to a careful candidate in an hour, the frameworks' parity, dates that age out, repeated bug shapes.
8. **The careful-candidate check** below, once per task, in the Assessment format, the frameworks taken in turn.
9. **After the tasks merge, the full check.** Run `jobs/local/local.sh check` with no ids. It holds checks the per-id run leaves out, among them the board's conformance sheets. The check renders each sheet from the facts already in its file, so a new question passes it. It fails only when the sheets' rules or the drawer's prompt changed: then write them again with `PYTHONHASHSEED=0 python mac/tools/board-bench/sheet.py conformance` and run the sheet tests on both apps before committing them.

## An SQL solution

An SQL question teaches by showing rows. Every picture is a small table, and every row in it comes from running a query on one of the question's datasets, so no value is typed. The question folder is `catalog/questions/sql/<id>/`; what each file holds is in `catalog-format.md`, "SQL questions".

### Where is your question now?

Find the first line that matches your folder, and do what it says. Every SQL question has its statement, schema, datasets, solutions and wrong ideas, which are Practice; most also have an older `learn.md` and `interview.yaml`.

| Your folder has | Keep | Write |
|---|---|---|
| No `figures.yaml` or `editorial.md` (most questions today) | `schema.sql`, the datasets, `solutions/`, `wrong/`; the old `learn.md` and `interview.yaml` as notes only | The outline, `figures.yaml`, `solutions/editorial.md`; then `learn.md`, `interview.yaml` and the hints again, so they follow the editorial's steps |
| `figures.yaml` and `editorial.md`, but `learn.md`, `interview.yaml` or the hints still in the old shape | Those two files | `learn.md`, `interview.yaml` and the hints, from the editorial |
| A common wrong turn with no wrong idea in `solutions.yaml` | Everything | The wrong query in `wrong/` and a hidden dataset it fails, first: the story shows it failing |
| Everything above, written this way | Everything | Run the checks below |

Never change a dataset's rows to suit a picture: the expected tables follow them. Add a hidden dataset instead, with a `covers` label, and run `jobs/verify/sql.py <id>` to fill its expected table.

### The outline

Write it first, in the pull request description, from "One story per question" above. For SQL:

- **What's hard:** usually one decision, such as which table decides the rows, what counts as a tie, or where a NULL goes.
- **The running example:** one dataset with two to five rows a table, holding every case the story needs: the singer with no address and the address with no singer, or two people on the same pay. A hidden dataset often fits; otherwise add one. Use the same dataset in every picture of the main story.
- **The way in:** the tables with their few rows first. Then the query a clause at a time, in the order the database applies them: `FROM` and the joins, `WHERE`, `GROUP BY`, `HAVING`, the window functions, `SELECT`, `DISTINCT`, `ORDER BY`, `LIMIT`. A step for each clause that changes the rows; none for one that doesn't. Where two choices compete (an inner or a left join; `ROW_NUMBER`, `RANK` or `DENSE_RANK`), run each on the same rows side by side.
- **The steps,** each with its reason, the clause, the rows it gives, and what's still wrong.

### figures.yaml

The file is format 1, as a design question's, with a `tables` block in place of typed rows (`formats/question-figures.json` tables). Each query's rows become a `given` value under its name; a grid draws them with `from`, picking cells by place. NULL comes through as the word NULL. `answer` names the query that gives the question's answer: the check runs it against the reference.

```yaml
format: 1
tables:
  dataset: orphan-address            # the running example
  queries:
    singers: SELECT singer_id, full_name FROM choir_singers ORDER BY singer_id
    addresses: SELECT singer_id, town FROM singer_addresses ORDER BY address_id
    kept: |
      SELECT s.full_name, a.town, a.state_code
      FROM choir_singers s LEFT JOIN singer_addresses a ON a.singer_id = s.singer_id
      ORDER BY s.singer_id
    lost: {dataset: singer-without-address, sql: "SELECT s.full_name, a.town FROM choir_singers s JOIN singer_addresses a ON a.singer_id = s.singer_id"}
  answer: kept
figures:
  - id: match-rows                   # a scene: two tables, an arrow for each pair of rows that match
    title: Which address belongs to which singer
    look: sketch
    figures:
      - id: singers
        form: grid
        title: choir_singers
        reveal: [{id: singers, role: setup, label: the singers}]
        grid: {style: table, columns: [singer_id, name], from: {each: "{{given.singers}}", pick: ["[0]", "[1]"]}}
      - id: addresses
        form: grid
        title: singer_addresses
        reveal: [{id: addresses, role: setup, label: the address rows and their matches}]
        grid:
          style: table
          columns: [singer_id, town]
          tones: [{is: "NULL", tone: muted}]
          from: {each: "{{given.addresses}}", pick: ["[0]", "[1]"]}
    joins: [{from: singers, to: addresses, "on": {from: singer_id, to: singer_id}}]
    rows: [[singers, addresses]]
```

**What each idea looks like:**

| Idea | Picture |
|---|---|
| The tables | One grid a table, `style: table`, three or four columns at most. Two tables side by side in a scene with `rows`. |
| A join | A scene of the two tables with `joins`: an arrow from each row to each row whose named columns match. NULL joins nothing, as in SQL. Then the joined rows as one grid. |
| A filter (`WHERE`, `HAVING`) | The rows before, then a `cross` mark on each row that goes (`at: ["2/*"]`) in the next group, or the kept rows as a second grid. |
| Groups (`GROUP BY`) | The rows sorted by the key and coloured by it with `tones` (`c1` to `c6`, one a group), then the grouped table in the same colours. |
| Window functions | The rows coloured by partition, sorted as the window orders them, with the function's column. One figure a function when comparing them, on the same rows. |
| A running total or a frame | The ordered rows with the running column, and a `bracket` mark over the frame of one row. |
| A recursive CTE | The rows each round adds, with a round column, coloured by round; the base case first. |
| A wrong turn | The wrong query's rows on the dataset it fails, as a query naming its own dataset, beside or after the right rows. |

**Rules:**

- A table's values come only from `tables`. Headings and titles are words: a column alias, never a number.
- Order every query with `ORDER BY`, so the picture's rows never move.
- Keep a picture narrow: the reading page and the lesson board are about 480 wide. Two tables side by side need two or three short columns each; alias long names (`name`, not `full_name`). A scene that's too wide stacks its tables, and a join's arrows then run down the side, which reads badly.
- One idea a picture, built in stages: the tables (`setup`), then what the clause does (`answer`). A grid's group with `each: true` shows its rows one at a time.
- YAML reads a bare `on`, `yes`, `no`, `off` and `null` as something else: write `"on":` as a key, and quote such a word as a value or a heading.
- Figure and group ids are plain words that are not SQL keywords or column names, since the board shows titles, not ids.

### solutions/editorial.md

The solution people read. The app cuts it at its `##` headings and reads each part with its approach, so it has **one `##` part per approach of `solutions.yaml`, with the approach's name, in the same order**, and the text before the first heading is the lead. Use `###` inside a part.

- **The lead:** the running example's tables, in one picture, and one or two sentences on what makes the question hard.
- **The main approach's part:** the story. Each step a short paragraph and the picture of the rows it gives. Show the common wrong turn failing on the rows, then the fix. End with the whole query in an `sql` block, then `### In the interview` (what to say first, what to test: NULLs, ties, empty groups; how it scales: scans, joins, indexes; a level line for mid and senior) and `### Check yourself` (a question for each step).
- **Each other approach's part:** a short paragraph and its query, and when it beats the main one.

Place a picture with `<figure data-figure="id"></figure>` on its own line, introduced by a sentence. Every figure of `figures.yaml` is placed in `editorial.md` or `statement.md`. Write the words as "How an explanation reads" says: about 14 words a sentence, a picture every 150 to 250 words, no outside site or book named.

### Learn, Interview and Practice

They teach the same steps with the same pictures.

- **`learn.md`** keeps its headings. "Questions that lead there" follows the editorial's steps in order, and names the picture the teacher puts up for each, by id. Every trap is a wrong idea with its hidden dataset.
- **`interview.yaml`:** clarifications for the cases the running example holds, with `volunteer: false` for any that would give the method away; follow-ups for what the interview section raises; the rubric's `testing` is NULLs, ties and empty groups on small tables, and `complexity` is scans, joins and indexes.
- **Practice:** the three hints in `question.yaml` follow the steps, from a nudge to the clause. Each wrong idea's `say` and `probe` describe its dataset in words.

### The checks

1. `python jobs/verify/sql.py <id>`: the datasets, the reference and the wrong ideas, then `figures.yaml` (each query runs, the answer is the reference's, every figure through the format's rules), then the editorial's parts and placed figures.
2. `python jobs/build/build.py <scratch>/out --ids=<id>`, then from `mac/board`: `node test/tools/layout-all.mjs --pages <scratch>/out/q --svg <scratch>/svg`, and open each figure's page and lesson SVG.
3. `jobs/local/local.sh check <id>`.
4. A second reader, as "How it's checked" says.

## Moving a written question to figures.yaml

The other written questions keep their figures in `solution.yaml` or `build.yaml` until they are moved, once each.

1. **See the draft:** `python jobs/verify/figures_migrate.py catalog/questions/system-design/<track>/<id>` prints the `figures.yaml` it would write and a list of what is left to do. Read the list.
2. **Write it:** the same command with `--write`. It writes `figures.yaml`, takes `highLevel` and `figures` out of `solution.yaml` (or `figures` out of `build.yaml`), and renames the chapter's figures to `data-figure`. The draft does not pass the check yet.
3. **Then by hand, figure by figure:**
   - **Split the groups by role.** The draft makes one `answer` group where a figure had none. Find the figure's pattern (figures.md, "Reveal groups and their roles") and split it: `diagram` into a setup and a group per step, a case into an example and an answer, a walk into one group with `each`. Label each group of a figure with two or more.
   - **Fix the title.** The draft takes the old caption, which often states the result, and is often over 60 characters. Write a title by the rule; keep the old caption as `caption` only if it says what is shown.
   - **Bind every number** the list names: into `given` as text or a list, or as an estimate where one exists, or as a formula in `derive` where it follows from other values. The six questions with dossiers needed 9 to 21 given names each.
   - **Quote what you add.** The draft's inline mappings are quoted safely by the script; a hand edit inside one is where the traps bite (figures.md, "YAML").
   - **Check the diagram's lines.** A line in another figure between two boxes of `diagram` must run along one of its edges; the check names the ones that don't, and each one is a real fault to fix in the figure, not in the diagram, unless the diagram is missing an edge the design has.
4. **Link the dossier:** figures on deep dives (with a push each), wrong designs and clarifications; turn `visualScripts` into `teaching.lesson`; add safe words.
5. **Run the checks, all five.** The reading page must show the same figures, numbering and drawings as before the move: build it before and after and compare.

## The checks

Run them in this order: each one assumes the one before passes. Use the project's Python, with jsonschema (`.venv/bin/python`). Put the build's output outside the repo, in a scratch folder.

1. **Verify by id.** `python jobs/verify/system_design.py <id>` for HLD and ML, `python jobs/verify/lld_build.py <id>` for Build, then `python jobs/verify/lld_lesson.py <id>` for its lesson's writing rules (the class notes, rows as cases and plain state words only warn; a lesson step that names the whole class diagram fails). It reads `question.yaml` and `solution.yaml` against their schemas first (lists such as `commonMistakes` and the rubric have a smallest size), then checks `figures.yaml` (schema, roles and their order, labels, `diagram` and a flow, lines along the diagram, given values, the number rule, and every figure through the format's rules), then the dossier's names and held-back words, and only then the chapter. So fix the figures first: chapter messages appear once the figures pass. Never run either without ids.
2. **Build the question.** `python jobs/build/build.py <scratch>/out --ids=<id>`. Never without an output folder and `--ids`. Read `<scratch>/out/q/<id>.json`: `board.figures` is what the board gets (with the maps), and `dossier` holds the dossier with its numbers filled in.
3. **The layout gate on the built page.** Once: `npm ci` in `mac/board`. Then, from `mac/board`: `node test/tools/layout-all.mjs --pages <scratch>/out/q`. It lays out every figure of the page in the page, lesson and interview rooms. It passes when it exits 0 and prints no "the gate fails" line; an overlap, a clipped part, or a figure too big for a lesson fails it, and the line says which figure and where. A too-big in the page room is reported and doesn't fail. Add `--svg <scratch>/svg` to draw every laid figure, and look at the lesson's. Also add `--defects <scratch>/defects.json`: its summary counts crossings and wrapped text that the gate's pass line does not. A clean gate can still draw a crossing or wrap two row cases badly, so open the SVGs. It also passes a strip label that ends in a placeholder and wraps between the number and its unit ("5 / s").
4. **Interview: only example groups go up, and they must fit the interview room.** An interviewer may put up a figure's example groups and nothing else of it. That is not built yet: the gate prints `resolve: no-right` for every figure in the interview room today, and that is expected. The board package is measuring the fit now. Until then, keep any figure with an example group small: the engine lays out the whole figure, every group, before it shows one, so the whole figure must fit the interview's 800 by 500, not only its example. At most 20 cells a strip and one series in a chart (`formats/figure.json` limits, the interview column). URL Shortener's hashing case is 735 high laid out for an interview, too tall. Once the engine shows example groups, the same gate run checks them. Its list of example groups gives two sizes a figure: `ink` is what is held against 800 by 500, and `laid` adds the band kept round a figure for marks, so a laid size over 500 still fits when the ink is under it.
5. **A simulated lesson, then a replay of its board.** Build the command line tool once (`swift build --product opengrind` in `mac/`), then, from the repo's root, with a model server running. The tool talks to any OpenAI-compatible server through `--provider custom --local-url` (a local model, or a proxy you run), as below; or pass `--provider anthropic` (or another provider) and leave out the `env -u …` prefix to use your own key instead. The prefix keeps keys out of a run on the custom server:

   ```bash
   env -u ANTHROPIC_API_KEY -u OPENAI_API_KEY -u GEMINI_API_KEY OPENGRIND_NO_KEYCHAIN=1 \
     mac/.build/debug/opengrind simulate --learn --problem <id> --catalog-dir <scratch>/out \
     --data-dir <scratch>/data --provider custom --local-url http://127.0.0.1:8787/v1 --local-model haiku \
     --teacher-provider custom --teacher-model haiku --persona struggling --typed --max-moves 12 \
     --no-report --board-page mac/board/test/tools/board-page.mjs --out <scratch>/run
   node mac/board/test/tools/board-replay.mjs <scratch>/run
   ```

   `--board-page` makes the session use this tree's board page, not the one of the tree the tool was built from. A dozen moves take a few minutes. The tool prints the session and a summary table at the end, whose Board row counts the cues read, accepted and refused; `transcript.md` in the run folder has the talk. Open `<scratch>/run/board-pictures/index.html`: a picture for every cue beside what was said. Look for a figure that went up before its question, a title or label that gave the answer away, a cue the page refused (`cues.jsonl` has each with its verdicts), and a lesson that skipped a step's goal. The sheet doesn't show roles or the lesson yet, so this tests the figures and the board, not yet the teacher's use of the roles.

## The careful-candidate check of a Codebase question, and the paste-everything runs

A Codebase question's other checks run in `jobs/verify` and `jobs/check-prompts`. The careful-candidate check ("check 6" below) needs models, so you run it yourself, once per question, and again only when the question changes. The paste-everything runs are not a gate: a capable assistant solves a well-made project, so a question doesn't have to fail a paste-everything run to ship. Its runs are still made, as information, and the report's process scores are what tell candidates apart. The candidate and the assistant both run on a model server, with a small fast model (Haiku) for the paste-everything candidate and the assistant and a stronger one (Sonnet) for the careful one.

1. **Build the question and the tool.** `python jobs/build/build.py <scratch>/out --ids=<id>` (check 2 of the Build checks above), then `swift build --product opengrind` in `mac/`. The build keeps the hidden tests and what the room holds back, which is what the tool needs to judge a run.
2. **Start a model server** that speaks the OpenAI chat API, such as a local model server or a proxy you run, as a background shell. The commands below assume it listens on `http://127.0.0.1:8787/v1` and serves the model names `haiku` and `sonnet`; change `--local-url` and the model names to match yours. To use a provider key instead, replace the `custom` provider flags with that provider (`--provider anthropic`, `--candidate-provider anthropic`) and leave out the `env -u …` prefix. Stop the server when you are done.
3. **One batch of runs per persona and format**, from the repo's root:

   ```bash
   env -u ANTHROPIC_API_KEY -u OPENAI_API_KEY -u GEMINI_API_KEY OPENGRIND_NO_KEYCHAIN=1 \
     mac/.build/debug/opengrind simulate --codebase --problem <id> --format <inherited-project|code-reading|assessment> \
     --language python --persona <paste-everything|careful> --runs 5 --jobs 3 --max-prompts 40 --max-runs 60 \
     --catalog-dir <scratch>/out --data-dir <scratch>/data --out <scratch>/runs \
     --provider custom --local-url http://127.0.0.1:8787/v1 --local-model haiku \
     --candidate-provider custom --candidate-model <haiku|sonnet>
   ```

   `--local-model` is the assistant's model and `--candidate-model` the candidate's. For an app task, `--language` picks the framework (java for Spring Boot, python for Django, javascript for Express); the candidate sees a run as the room lists it, can't change the visible test files, and the first run fetches the framework's packages. A batch goes in a folder per run under `<scratch>/runs/<id>/<format>-<language>/<persona>-<n>/`, and every invocation takes the next free number, so you can stop after four failures of five, or add a run later. `--max-prompts` and `--max-runs` are the stand-in for the hour: a candidate that tries to go past either one ends its round.
4. **Read the table.** The command prints it and writes `<scratch>/runs/table.md`; `--summarize --out <scratch>/runs` (with `--codebase`) makes it again from the folders. Check 6 holds when the careful runs show at least 3 of 5 that passed everything. For the paste-everything runs the table says how many failed a hidden or large test and which, with no verdict. Under each persona the table names the tests that decided it.
5. **What a run keeps.** `summary.json` (the stop reason, phases opened and passed, the verdict on every test of the format's phases and, in Assessment, at Submit; the tokens of the assistant and of the candidate apart), `moves.jsonl`, `assistant-calls.jsonl` and `candidate-calls.jsonl` (each call's tokens and seconds), `worklog.jsonl` and `codebase.json` (the chat, the files as they ended). To see why a run failed, read `moves.jsonl`, then the chat in `codebase.json`.
6. **Judging a run.** The final project is judged once, on every test of the phases the format covers (Assessment: every phase, as Submit does), a phase at a time on the class as that phase sees it. So a run that never reached a phase fails that phase's tests and no other; it doesn't fail the rest on a method the later phase adds.
7. **If check 6 fails, find out why before anything else.** Read what stopped the careful runs. If the persona stopped short (a file it never read, a loop on one file), the persona is the fix, said as a person would say it and never by naming a file or a bug in it. If the question stopped them (a brief that doesn't say what is wanted, a test that can't be told from its name), say what in the question or the room would fix it, change that, and run again. A paste-everything run that passes is not a failure of the question: read its chat for a trap that gave nothing away, but don't write a question to beat the assistant, and never tell the assistant to make mistakes.

8. **Don't overload the server.** One batch with `--jobs 3` sends three calls at once; a second batch alongside it can make model calls wait until they time out. Run batches one after another. A careful run can take 40 minutes when it loops on one file, so stop a batch by hand once a check is settled, and say so in the note.

## Looking at a design chapter

The app's system design tour photographs every chapter: from `mac/`, run `.build/debug/OpenGrindApp --system-design-tour --data-root=<scratch> --snapshots=<dir> --appearance=light` (and `=dark`). It writes `chapter-<id>-<light|dark>.png`, the whole chapter, for every question with a solution. It reads the catalog from the shards bundled in the app, so the question must be in them: run `scripts/bundle-shards.sh --live` after the change is published, or the tour shows an empty catalog. A fresh worktree has no bundled shards at all.

To look at a few questions closely, set `OPENGRIND_TOUR_QUESTIONS=<id>,<id>` in the environment. The tour then takes only those, saves each of the five steps with the board beside it, and puts every figure of the board menu up in full, as a lesson's teacher would with `show` and then `add` until nothing is left. Each figure is saved as `sd-board-<id>-<n>-<figure>.png`. The same variable makes `--design-tour` run a Learn lesson on each question instead of its scripted interview: give it a data root whose `settings.json` puts every role on a provider, such as a local server, and it saves the board after each turn and the transcript. A board saved after `show` alone shows only the figure's first group; that is how a lesson opens a figure, not a fault.

`--codebase-tour --catalog-dir=<a build of the Codebase questions>` drives a Codebase question through On your own and With AI. With `OPENGRIND_TOUR_INTERVIEW=1` and a data root whose roles are on a provider, it also runs an Interview in text, Finishes it and waits for the report, saving the transcript and the report beside the pictures.

Before it is published, look at the built page instead. Build the question (check 2), take each step's `html` from `q/<id>.json`, put it in a page with the stylesheet from `mac/Sources/OpenGrindApp/SystemDesign/SystemDesignChapter.swift` (`css`), and open it in a browser at 760 wide. For dark, use the stylesheet's dark colours. This is what the app shows, without the app. The figures as the board draws them are the gate's `--svg` pictures (check 3).

## Review

A second reader goes through the solution against the code, the tests and the bar in `catalog-format.md`, without the writer's notes. That reader looks for claims that are wrong, costs that are off, a diagram that misleads, and parts below the examples' level. Then they look at the figures as drawn, on the page and in the gate's pictures. In the first five Build chapters this found a real mistake in every chapter, after the check passed.

**Before review: read your own question as an interviewer.** Do this before handing it over; it is where the senior reviews found most:

- Every claim in the chapter holds at the estimates, and each failure case fails at them.
- Every fix has its own limits written down; nothing is said that has no number or reason.
- Every cascade stage has a count in and a cost; units are real.
- (ML) selection bias as well as position bias; refresh gating apart from new-design gating.
- Every deep dive's push has its expected answer somewhere, in the chapter or the dossier's `goodAnswer`, and the chapter does not answer the push word for word (then it is not a second push).
- No `ask` or probe names its answer ("one built to rank", "pairs or the whole list?").
- No lesson step's figure shows a later step's answer; each step has one idea and one exit test.
- Every open choice an interviewer could leave to the candidate is decided in the chapter.
- The held-back words are checked in figures only, so read `goodAnswer` and the other spoken text for them yourself.

What the check can't see in the figures, so the reader checks each:

- A title or caption that states a result.
- An example group that holds a part of the design or an outcome.
- A given value the writer worked out where an estimate or a `derive` should have: a sum, a count that follows from other values.
- A lesson goal that is not an exit test, or a step whose figures give away what its ask is asking.
- A push that hints at the fix instead of testing the answer.
- A setup group, a node's hover text in the first group of `diagram`, or an edge label that holds a later step's design. Not only example groups give answers away. In about 35 of those 58 questions.
- A `neverReveal` list of small details instead of the strong answer's main ideas, so the main ideas are spoken in titles, pushes and clarifications. In about 45 of the 58.

## Landing

1. **Run `jobs/local/local.sh check <id>`.** It is what CI would run. Never without ids.
2. **If you changed the drawing code** (`jobs/verify/sd_figures.py`, or the reading of figures in `jobs/verify/question_figures.py`), build the design questions that have chapters before and after with `python jobs/build/build.py <dir> --ids=<their ids>`, and compare. Every page except `manifest.json`'s time must come out byte for byte the same. Build chapters drawn before must look no worse.
3. **Open a pull request.** When several questions come from writers' branches, copy each question's folder onto the branch you merge (`git checkout <branch> -- <folder>`), never a cherry-pick or a merge of the writer's branch, since writers sometimes merge other work into theirs. After the merge, check that every question the pull request names has its `solution.yaml` on main: four were once lost by skipping this.
4. **Publish.** The maintainer publishes a merged change with the Publisher (`jobs/local/local.sh publish`, which needs the Publisher's environment); it ends with "smoke test passed" and the new seq.
5. **Rebuild the app** with `mac/scripts/build-app.sh` when the change needs new app code, such as a new kind of round: an app built before it can't read the round's rubric. Rebuild and publish together, then reopen the app.
