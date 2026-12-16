# Writing a solution

How every explanation reads, whatever its kind; then how to add a system design (HLD or ML) solution or a Build solution to a question that has only a statement, how to move a written one to the figure format, and how to write an app task, in the order that works. Follow the steps in order: each one is checked before the next leans on it.

What each file holds, and the bar each part must meet, are in `catalog-format.md`; this page doesn't repeat them. Read it next to the section for your kind:

- HLD: "System design questions" and "A design question's figures.yaml".
- ML: the same, plus "An ML round".
- Build: "Build questions", "A Build chapter", "A Build dossier" and the figures.yaml section.

The figures' own rules are in `formats/question-figures.json` (this file's rules) and `formats/figure.json` (the format's rules); their shapes are `formats/question-figures.schema.json` and `formats/figure.schema.json`. When this page and those files disagree, the files win, and this page is fixed.

**The examples to follow.** Three questions are written in the figure format: URL Shortener for HLD, Video Recommendation for ML, Parking Lot for Build. Read the one for your kind in full before writing: `figures.yaml`, `chapter.html` and `dossier.yaml`. Copy their files' shape, not their order: they open on the whole system, and "How an explanation reads" below says where an explanation starts. News Feed, Chat System, Ride Sharing, Payment System and Stock Exchange, and the Build questions LRU cache, rate limiter, bank and Splitwise, are fuller examples of the files, but their figures are still in the older format: don't copy their figures.

**Rules that hold for every kind.** Written fresh in plain words, never copied. No outside site named or linked. No number, cost or result written by hand: HLD and ML numbers are formulas, a figure's numbers are bound by name, and Build answers come from running the reference. The check enforces what it can count; the rest is a reader's judgement, so every solution gets a second reader ("Review" below).

## How an explanation reads

This holds for every explanation of every kind: a design solution, a Build chapter, a coding solution, Sam's lessons, the interviewer's notes and practice. The aim is a page a person follows on the first read, which sounds like a good teacher at a whiteboard. The sections after this one say how today's files hold an explanation. A design question still in `chapter.html` keeps its five steps, which the check requires: tell the story inside them.

### One story per question

There is no template for the middle of an explanation. Each question gets the story that makes it click.

**Write the outline first,** from the question alone, before any other file. It answers five things:

1. What's hard about this question, in a sentence or two.
2. The way in (below), and why it suits this question.
3. The running example: one concrete thing followed through the whole story, with the few values it uses. One viewer and one video, one message, or two buyers and one seat.
4. The steps, a line each: the reason to move, the idea, what it costs, and what it leaves open.
5. The pictures, each with its kind and the step that shows it.

Someone else reads the outline before any prose exists. Does each step have a reason you can see? Is there one idea per step? Could a newcomer follow the first step? Would another way in make it click faster? Is every number the reason for something? Fixing a story here is cheap; fixing it after 3,000 words isn't. Until a question's folder holds its outline, put the outline in the pull request description.

**A step** is what every use shares. It has:

- one reason to move: a number that breaks the last design, an example that fails, or a requirement not met yet;
- one idea that answers it;
- one picture of that idea;
- what the idea costs;
- what it leaves open, which leads to the next step.

Each step has a short id, such as `split-by-item`, so a lesson, the interviewer and practice can point at it.

**What every explanation keeps,** so a reader never feels lost:

- It opens with the question, and one picture of it.
- It says what we're building, and what we're not, before designing.
- Numbers appear only where they decide something, when they decide it.
- The core ends with the final design, or the final code, in one picture. A design's main flows are numbered.
- Optional deep dives come after the core, never inside it.
- "In the interview" says how to spend the time, and what mid, senior and staff should each show.
- A recap: one summary picture, and a "check yourself" question for each step.

Between the scope and the final design, the story is the question's own.

**Ways in.** Pick one main way in, and mix in others where they help.

| Way in | How it moves | Suits questions like |
|---|---|---|
| Grow by requirement | The simplest design for each thing users do, one at a time | a news feed, file sync, a coding judge |
| Grow by pressure | Start naive, let each number break it, and fix one bottleneck at a time | top K, ad clicks, metrics, a web crawler |
| Follow one thing through | Trace one message, ride or file from start to end, adding a part wherever it gets stuck | chat, ride hailing, video upload |
| One hard idea, slowly | Build one concept with small pictures before any system | consistent hashing, collaborative editing, geo search |
| Compare on one input | Run each candidate on the same tiny input, side by side | a rate limiter, an ID generator, feed fan-out |
| Break every step | Walk the happy path, then crash, retry and duplicate each step, and fix it | payments, a job scheduler, notifications |
| Two people, one thing | Start from a conflict, such as two buyers clicking seat 12A, then build up locks and queues | ticket booking, auctions, flash sales |
| Background first | A short primer on the domain before any design | video streaming, stock trading |

So stories start in very different places. Consistent hashing starts with three cache servers and `hash mod 3`: add a fourth, and 3 keys in every 4 move. Ticket booking starts with two buyers clicking seat 12A in the same second. A rate limiter runs the same ten requests through four algorithms.

**Moves inside a step:**

- the number that breaks the last design;
- a tiny worked example: five videos, two counters;
- options side by side, each with a one-line verdict: breaks, works at a cost, or our pick;
- a short list of what a first design gets wrong, each fixed by a later step;
- an algorithm's cost split into parts, then each part cut down;
- a numbered flow;
- the wrong answer people give, shown failing;
- real SQL or an API call, where it makes the idea concrete;
- a "know first" box for a concept the step leans on.

### Numbers

Every number is computed from stated assumptions, never typed. What matters for the reader is how many they see. A number appears only if it changes a decision: if taking it out changes nothing, it goes. At most two in a paragraph. A counting question may need fifteen, and a question about correctness may need none. The rest stay in the estimates, for the interviewer and for anyone who opens them.

### Pictures

A picture for every idea, about one every 150 to 250 words of the core. Use whatever kind and style explains it best:

- a hand-drawn map or sketch, for systems and ideas;
- a clean chart, for sizes and rates;
- an animation, for things that move: a heap taking a value, minutes sliding past, messages in flight;
- a timeline, a table or a code trace;
- a mock screen, when the question is about what a user sees.

The rules:

- One idea per picture, built in stages, each stage adding one thing.
- Real values from the running example, never `x` and `y`.
- Number the arrows of any flow, and give each number a line in the text.
- The title names what's shown, never the conclusion: "Two counters, split at random", not "A random split loses C".
- A design question has one growing map: a stage for each step, new parts lit, replaced parts crossed out and then gone. The final design is its last stage.
- Pick the kind that fits the idea, not what the engine draws today. If the engine can't draw it yet, the engine is extended. A picture only one question needs may be drawn by hand, as long as it can still be shown a stage at a time.

### Words

**Order.** Start where a newcomer can follow: the simplest design that works, or the smallest example. Every change has a reason you can see. Concrete comes before abstract: show the count going wrong before naming the rule.

**Density.** One idea per paragraph, and one new term per step. Edge cases go to deep dives.

**Names.**

- Use the standard name, the one people search for and say in an interview, with a plain meaning the first time: "a Count-Min Sketch, a small grid of counters that can only overcount".
- One name per thing, in every file.
- Name a well-known tool once, as an example: "a log, such as Kafka". The design never depends on one product.
- No invented jargon, and no noun stacks such as "the minute top-list candidate merge stage".

**Sentences.**

- About 14 words on average, most between 8 and 20, none over 30.
- One clause where you can. Active voice. "We" for the design, "you" for the reader.
- Paragraphs of at most four sentences, or 70 words.

**Cut what makes text sound machine-written:**

- openers and closers such as "It's worth noting", "In summary" and "Let's dive in";
- puffed-up words: robust, seamless, crucial, leverage, delve, powerful;
- "not just X, but Y", lists of three for rhythm, and questions asked only to be answered;
- a bold label on every bullet, em dashes, and hedges such as "typically" where we know the number.

**Before and after.** An opening that asks the reader to hold too much at once:

> Counting one item is easy, and ranking a few million players is a sorted list. This question is neither. The stream holds billions of different items a day, so no machine can keep an exact count of every one for every window, and yet the people reading the dashboard want the right items at the top, with counts they can trust, a few seconds after each minute ends.

The same opening, rewritten:

> A video app has a trending page. It shows the 100 most-watched videos of the last hour, and it changes every minute. Behind it, 2 million views arrive every second.

### One story, four uses

The same steps, numbers and pictures serve reading, learning, interviews and practice, so the four never disagree. Each use is shaped for its job.

- **Reading:** the steps in order, the final design, the deep dives, then how to present it in an interview.
- **Learning with Sam:** the same steps, written ahead for speech. Each step has:
  - a short frame;
  - the one question that decides it;
  - the right answer, and the wrong answers people give, each with the picture where it breaks;
  - short spoken beats, with what goes on the board;
  - at most one new term;
  - the exit: what the learner can say at the end.

  Don't write an opening overview. The map grows from the first step, and the recap shows it whole.
- **Interview:** a real interview's order, whatever the way in. Each phase points at the steps a strong answer reaches, the deep dives become the pushes, and what each level should reach is written down.
- **Practice:** checkpoints, small cases the learner's own design must survive ("C is third on both counters: does it still come out first?"). Each has three hints, from a nudge to the answer, and opens the step that answers it.

### Every kind

The same rules hold for every kind. Each kind has its usual ways in, and each question's outline still picks its own.

- **System design:** usually grow by requirement or by pressure.
- **ML:** a baseline that needs no training first, then grow by pressure. The data flow, from logs to labels to a model to serving, is the growing map.
- **GenAI:** one model call that does the task first, then grow by what breaks it: grounding, tools, evaluation, safety, cost.
- **AI infrastructure:** grow by pressure from one accelerator serving or training one model, or break every step of a long job.
- **Build:** grow by requirement, the class picture growing a class at a time.
- **Coding:** the brute force first, then the insight, each on a tiny input with a traced run you can step through ("A coding question" below). Show the wrong answer people try, failing a real test. Always include the answer most interviewers expect.
- **SQL:** the tables with a few rows first, then the query a clause at a time, each clause's result shown on those rows.

### How it's checked

In order: someone reads the outline before any prose. The files are checked: they parse, their ids match, and every number resolves. A readability pass lists the worst lines: long sentences, big paragraphs, crowded numbers, more than one new term in a step, and the phrases above. A second reader checks correctness, as a senior engineer would. A fresh reader with no notes reads one step at a time, answers its exit question, and marks the first sentence where they got lost. Then a pass for voice rewrites what sounds machine-made, and the meaning is checked again. Simulated sessions run the lesson and the interview. A maintainer reads the first question of each kind in full, then one in ten.

### What reviews keep catching

The first question written this way went through every check above. These are what the readers caught, and they hold for any question.

**The argument.**

- Check every "this breaks" against the question's own numbers. If the simpler design still fits, the next idea is a trade, not a necessity: say what it buys. A senior reader catches an overclaim at once.
- A bound that holds with some probability says the probability ("for more than 99 videos in 100").
- One idea per step. A step that carries two is split.
- A well-known trick the question barely needs goes in a "know first" box, not a step of its own.
- A wrong answer fails for a reason present at that step, never one a later step brings in. In a lesson, its "breaks" opens with the no (what fails, or what it brings back), never "it works", or the teacher confirms it before correcting.
- Plant the payoff early: one problem to keep in mind, set in the question section and answered in a later step. Call it a problem, not a puzzle.
- Cover the pushes interviewers really ask for the question, in a step or a deep dive.

**The data.**

- Data flows the same way through every step. If a later step drops something (ids, after summing), name where it can still be found, early.
- When a step changes what the data is keyed by (the time it happened, not the time it arrived), go back over every earlier mechanism.
- Saved state, and work handed to another machine, carry everything later steps let change.
- A measured error names everything else in the gap.
- The final flow's example is a normal case, not the one that went wrong earlier.

**Names and words.**

- Standard role names, the ones said in interviews. An invented one clashes with a nearby word ("counter" against "count").
- Names in the running example are capitalised, so no sentence starts in lower case.
- Gloss every tool or term a newcomer may not know, and define a name before reusing it.
- Open each step from the last one's open problem. Vary the words that close a choice ("at a cost", "instead", "our pick").

**Lessons and interviews.**

- A beat is one spoken stretch with one idea. A cost that leads to the next step goes in that step's frame.
- When the reading holds an idea back ("for now, any machine may get any view"), the lesson says so too, or the teacher fills the gap with the next step.
- Write down the small practical answers learners ask (who runs this job, how the cached lists are swapped), or the teacher says the design leaves them open.
- An interviewer's push never names the design it tests.
- Nothing gives the answer away: no hint that points at it, no number or tolerance offered in a clarification before the candidate chose a method, no name (a customer, a person) used before it's introduced.
- Write a scripted wrong answer for every common wrong turn. Without one the teacher may defer to the learner's misconception, or confirm it.
- A beginner who doesn't reach every step, or doesn't finish a hard one, isn't a failure of the file. Judge only the steps reached.

**Pictures.**

- No digits typed in labels, titles or details; values come from the figure's givens.
- Figure, group and part ids are never words a learner could read as a term. The board shows titles, labels and values, never ids.
- A grid with more than one stage gets a header stage (its columns) first, or its first stage is blank.
- Every stage shows or changes something.
- A part whose words change between stages keeps its first stage's box, so keep the line count the same.
- Look at every page in the app's reader before anyone reviews it. A figure that passes the checks can still open at the wrong size or under the side map.

## The files

A design question's folder holds these.

| File | What it holds |
|---|---|
| `solution.yaml` (HLD, ML) | The estimates (`assumptions` and `formulas`), `rubric`, `commonMistakes` and `vocabulary`. No `highLevel` and no `figures`: they are in `figures.yaml` |
| `build.yaml` (Build) | The blueprint, with no `figures` |
| `figures.yaml` | Every picture of the question, the whole system and its flows included, written in figure format 1 |
| `chapter.html` | The solution as people read it. It puts each figure in place by id |
| `dossier.yaml` | What Learn and Interview know beyond the chapter. It names figures by id, says which go up for a clarification, a wrong design or a deep dive, and holds the lesson's order |

## figures.yaml

### The file

Start the file the way URL Shortener's starts: the comment line, `format: 1`, then `given`, then `figures`. A figure is an `id`, a `form`, a `title`, an optional `caption`, `reveal`, its body under the key named by its form (`network:`, `sequence:`, `row:`, `chart:`), and, only when it works values out, `data` holding `derive`. Nothing else goes at the top of a figure: `format`, `made`, `numbers` and `illustration` are the build's, and the check refuses them.

Ids are lower case words joined by hyphens, starting with a letter (`count-path`). No id ends in `-map`: the build makes those. The words `as`, `to`, `all` and `named` can't be ids.

**Which forms to use.** The reading page draws the whole system (`diagram`), every grid, every tree, every ring of places and the question picture with the board's own engine, as a lesson does. Every other figure it still draws through its older drawers, so a figure must be one of these until it draws format 1 itself. The check's chapter messages use the older names, so they are given here too.

| Form, and style | Older name in messages | Use it for |
|---|---|---|
| `network`, style `system` | the whole system | only the figure `diagram` |
| `network`, style `flow` | `graph` | a flowchart, a pipeline, a split of stages (`decision`, `state`, `end` and `step` kinds) |
| `network`, style `tables` | `schema` | tables with columns and example rows (the lesson and interview boards draw the columns only, two tables to a row, so keep each table's names short) |
| `network`, style `states` | `states` | a lifecycle |
| `network`, style `classes` | `classes` | a Build class diagram |
| `network`, style `ring`, nodes of kind `place` and `key` | `graph` | a hash ring: servers' places and keys clockwise in the order written, a place of a server `group` with no label as one of its many places, and `lands`, `moves`, `copy` and `arc` lines (`formats/figure.json` layout.ring). Write a joining place in its slot with the stage that brings it, and its `moves` lines with it |
| `network`, style `flow`, one node of kind `unknown` | `graph` | the question picture, `question` (below) |
| `tree` | `tree` | a prefix tree or any hierarchy: each node names its `parent`, `end: true` for a node a word ends at |
| `sequence` | `sequence`, or a flow | calls between parts, in order |
| `row` | `cells` | a case laid out in strips: inputs, then outcomes; a strip's `then` is a caption under that strip, not an arrow to the next |
| `grid` | `grid` | a table of answers, rows against columns (which call is taken in which state), or a board of cells |
| `chart` of `bars` whose every value is one estimate | `bars` | sizes to scale |
| `chart` of `bands` on an x axis of kind `number` or `time` | `bands` | things laid along one axis: a request's steps in time, work that overlaps, a budget's parts end to end |

A number the engine writes from a value of 10,000 or more is grouped (82,890) unless it is an id, a year or a code, so write such a value as a number, never as text with its own commas.

A card, a picture, a ring of plain nodes or a free network passes the format but the reading page can't draw it, and the check says so ("no reading-page drawing for…"). A chart is bars or bands, not both; series of kind `line`, `columns` or `points` have no drawing on the reading page yet. An HLD chapter's step 2 needs a `bars` (or `bands`) and a `schema` figure; each deep dive needs a `graph`, `sequence`, `cells`, `bars` or `bands` figure; an ML chapter's step 2 needs a `schema` and a `graph`.

**Bands** lay spans along one axis, a row of spans to a band (at most four bands), and the reading page and the board draw them alike: a band's name on the left, each span with its words over it, the axis under every band. Use them where a thing has a place in time or in a total, and bars only compare sizes: a request's steps against its deadline, three lookups that run side by side and the step that waits for the slowest, how long a delete can still be read against how long an edit takes, a prompt's parts end to end against the window. Each end of a span is an estimate by id, a `given` value, or `null` for an end that runs off the axis; a sum of estimates (where a part ends) is a formula with `aside: true`, never typed, and a start at nothing is a `given` value of 0. Every estimate on one axis has the same unit, and `x.label` names it ("ms after the last keystroke"): the ticks are bare numbers, on the page and the board. Spans that overlap stack in the order written. Give a band `ends: half` when its spans are stretches of time or of a total: a span that starts where the one before it ended then shares its row, so the parts read as one bar with a mark at each joint; with the default closed ends two spans that share an end meet, and stack (right for intervals, where `[1,3]` and `[3,5]` share 3). A span that starts and ends at one value is a dot. A row case with cells holding numbers in place of positions ("pause, context, read, first line") is the sign a figure wants to be bands. Spans on one axis must be of a size to see: seconds of work against a target of an hour draw as a sliver whose words sit on the next span, and the layout gate refuses it; put the small part in the band's name and draw only what is comparable.

**Three shapes with no form of their own.** Draw them with the forms above; a lesson's teacher marks them with cues.
- *A numbered log* is a `row` with `index: true`: one strip to a partition, its name the strip's label, one cell to an entry, and an empty cell in tone `accent` last for the next write. Readers' places are the teacher's pointers, one to a reader, each with its own words.
- *A time window* is a `chart` of `bands` on a `number` axis: a band of requests as dots, the refused one in tone `bad`; a band of fixed windows with `ends: half` and each window's count as its words; a band in tone `accent` for the sliding window.
- *A map split in cells* is a `grid` of short cells: `•` for a point, a letter for the one searched from, given tone `accent` in the grid's `tones`. The teacher lights the eight neighbours. A cell split finer is a second small grid in the same scene; one grid can't split a cell inside itself.

**The question picture** is the figure `question`, the first a lesson shows: who uses the system, the system as an unknown, what it serves, what changes, and the key numbers. Never a part of the answer: no box of the design, no store, no technique. Write it as a `network` of style `flow` with one node of kind `unknown`, and the board draws it in the system look (`formats/figure.json` layout.question). Step by step:
1. *The unknown*: one node, `kind: unknown`, `label: '?'`, and a `note` of a few words for what it must answer ("which server holds it?"). It is drawn as a big ? in a dashed box.
2. *Who uses it*, on the left: a node for each, with a line from it to the unknown. `kind: person` for people (a figure, its label and note under it), `kind: many` for many of one thing ("Calling services", a stack of cards); any other kind is one card. The `note` is a short line ("{{clients}} of them"); the line's `label` is what they send ("a key", "opens the link").
3. *What it serves*, on the right: a node for each, with a line from the unknown to it. `many` again for a fleet ("Cache servers"), `link` for a short result shown as a pill, its label in the accent, `page` for a page the user lands on. With as many on each side, the sides pair off row by row, so write them in the same order.
4. *What changes*, at most two: a node of `kind: event` with a line to what it changes, tone `good` for a change that must go well ("+{{batch}} join at a busy hour"), `bad` for a failure ("one dies"). It stands under that node with a short arrow up into it, so point an event at a side's last node or at the unknown.
5. *The key numbers*, three or four: a node of `kind: chip` each, `label` the number (an estimate or a `given` value, alone) and `note` its words ("lookups a second"). They stand in a row under everything, in the order written. An estimate prints with its unit ("10M lookups/s"), so a note never says the unit again.
6. *Stages*: a `setup` group `ask` for the unknown, the sides, their lines and the chips the question starts with, and a `setup` group `change` for the events and their chips. Every part keeps its place before it is shown, so nothing moves when `change` comes. Every part has an id the teacher can light: write short ones (`callers`, `servers`, `lookups`).
7. *Size*: it must fit the page's 680. Names over about 150 px, line words over about 120 and chip words over about 150 wrap; the engine tries narrower wraps before it gives up. Keep labels to two or three words and notes to four, and run the check.


**The whole system is the figure `diagram`.** An HLD or ML question has exactly one: a `network` of style `system`. Every other figure that draws one of its boxes names it with `of: diagram` and the same id, and gives it no label of its own, so a box has one name everywhere. A node id shared with another figure's node (through `of` or by the same id) can borrow its hover text on the reading page, so check the built text. A line between two such boxes, in any figure, must run along an edge of `diagram`, one way or the other. URL Shortener's counting figure first joined the browser to the redirect service, which the whole system doesn't, and the check caught it. A case figure that skips a hop on purpose (a phone straight to a service, the gateway left out) gives those parts actors or nodes of its own, with their own labels, not `of: diagram`, as URL Shortener's `merge` does. `diagram` reads left to right on the page and the board alike, laid out by the board (`docs/mac/modules/board.md`, "The system look"): clients on the left, then the entry, then what each calls. So the prose reads it from a client or "from the left", and names paths by what they do ("the serving path answers…, the learning path learns…") rather than by where they sit: the layout places them and may move them. Never drop a true edge of the design to clean the picture. Split the figure in two, or move the edge into a flow (a health check is a message in a flow, still true of the design).

**Lanes and notes on `diagram`.** Every `service` and `worker` says `lane: write` or `lane: read`: `write` when it changes data (saves, inserts, updates, deletes, publishes, or builds and keeps something from the events it takes in), `read` when it only looks things up or serves them, `write` when it does both. A part that sends only a record of its own work (a click, a metric) to a queue isn't writing for that. A part that only passes calls on is judged by the calls it passes. Stores, queues, clients, edges and external parts have no lane. Add a `note` to a part only where a reader would wonder what it does or holds and its label doesn't say: at most 24 characters, plain words ("kept for days", "one copy per follower"), and a number only if the solution states it. Most parts have none. The check refuses a service or worker without a lane, a lane on any other kind, and a longer note. `jobs/verify/figures_lanes.py` proposes both for a figure that lacks them, from the edge labels and hover texts and then the Claude Code CLI; read what it writes against the chapter.

**A flow** is a `sequence` with `numbered: true`, a `detail` on every message, and every actor `of: diagram`. The details become the numbered list under it on the page; the board never shows them. A message that only sometimes happens sits in a `frame`. Keep a flow to six lifelines or fewer, with short actor and message labels (both count toward the width): seven lifelines drew 868 wide against the page's 680, and six with long labels, 686 to 701. Say the rest in the text. A flow or graph network fits about three boxes in a row in 680, and separate parts of a graph are drawn side by side, their widths adding up. Back edges (loops) widen a flowchart, so use end nodes. A numbered sequence counts as a flow, and every flow must be in step 3, so a deep dive's sequence is un-numbered. Step 3 of the chapter shows `diagram` and at least one flow. A Build question has no `diagram` and no flows: its sequences are plain sequences with their own labelled actors.

### Titles and captions

The `title` is required, at most 60 characters. It names the figure's subject, or the question it poses, never its result: "Two owners shorten one address", not "Hashing makes clashes"; "Opens against creates, to scale", not "Reads dominate". The board draws the title and the teacher's sheet names the figure by it from the start of a lesson, so a title that states the result gives the answer away before the learner has it.

A `caption` is optional, at most 120 characters, and only for the reading page, which shows the title when there is none. The same rule holds: it says what is shown, never what follows. The chapter's prose says what to notice.

### Reveal groups and their roles

Every figure has `reveal`, a list of groups. Each group has an `id` and a `role`; with two groups or more, each also has a `label`, a few words saying what it adds ("a cache for opens"). A group id may not be `as`, `to`, `all` or `named` (`all` is the address of the whole figure). A part names its group with `reveal: <group id>`; a part with none is in the first group. A part never shows before what it hangs on: an edge comes with the later of its two ends, a line with its box, a message with the later of its actors (`formats/figure.json` reveal.hangs). So an edge needs no `reveal` of its own, unless it is to come later still. A chart's points (bars) and a table's lines can carry their own `reveal`, so one figure can serve two lesson steps. A group that no part belongs to is refused, so the first group must keep at least one part without a `reveal`.

The roles say what showing a group gives away, and they run in this order, never back:

- `example`: a concrete case, an input, a request or sample rows, with no part of the design in it and no outcome. A lesson shows it at any time, and an interviewer may put it up.
- `setup`: what a question to the learner starts from. It may hold parts of the design they have already reached. A lesson shows it before it asks.
- `answer`: what the learner is to work out, a part of the design or the outcome of a case. A lesson shows it once they have said it or asked.

Most figures are one of these patterns. Find yours before writing the figure:

| The figure is… | Its groups | In the examples |
|---|---|---|
| A design built up a step at a time (the whole system, a pipeline, a model's parts) | a `setup` of what the question starts from, then one `answer` group for each step, each labelled with what that step adds | `diagram`, `funnel`, `heads` |
| A case | an `example` group with the case, then an `answer` group with its outcome | `hash`, `dedupe`, `session`, `scan` |
| A walk through one request or one call | one `answer` group with `each: true`, so the teacher adds a message at a time | `open`, `create`, `serve`, `arrival` |
| Estimates, a chart of sizes | one `answer` group: the learner works them out | `load` |
| A situation, then what the design does | a `setup` with the situation, then an `answer` | `allocator`, `merge` |
| A Build class diagram | see "The class diagram" under Build | `classes` |

A figure whose setup and answer are two steps of talk apart (a setup, a question, more setup) is two figures.

**An example group holds no design.** No box of the system, no class, no outcome, no hint of the fix: only what the question or the interviewer could say. "Who shortens which address" is an example; "the hash each one gets" is not. The check can't tell, so the reviewer checks it.

### Binding every number

No number is typed in a figure. A number is one of three things:

1. **An estimate** of `solution.yaml`, by its id: `'{{code_length}}'`. Anything that follows from the question's sizes is an estimate: a rate, a size, a count of servers, a code's length. Never put one in `given`. A Build question has no estimates.
2. **A value of the file's `given` block**, shown with `'{{given.name}}'`, or `'{{given.name[0]}}'` for one item of a list. This is every value you chose: example rows, ids, times, dates, a status code, the size of an alphabet, a block of numbers. One block for the whole file, at most 64 names, each a word of letters, digits and underscores. A value is a single value (a number or a text) or a list of them, never a mapping: the check can't read a path into one yet. Every value in it must be shown by some figure.
3. **A formula over given values**, in the figure's `data.derive`: `name` and `formula`, in the solution's formula language (Parking Lot's `hours` figure: `ceil(stay_1 / per_hour)`). The result is shown like a given value, `'{{given.hours_1}}'`. A formula holds no number of its own, and its name is never a given name. Use it wherever a value follows from others: a writer who works out a value and types it into `given` has hidden a sum where no code checks it.

**What counts as a number.** Any run of letters and digits that starts with a digit, outside a placeholder: `10`, `429`, `9h`, `250ms`, `2026-11-05`, the `1` in `S-1`, the `81` in `r-81f2`, the `2` in `HTTP/2`, the `62` in "base 62", the `7` in the code `7DzytLm`. A run that starts with a letter is a name and needs nothing: `p99`, `e1`, `v2`, `n9hrnPy`. So a name or an id that starts with a digit, or holds one after a hyphen or a slash, is a given value: Parking Lot keeps its spots `S-1` and `M-2` there, and Video Recommendation its request id `r-81f2`. When unsure, bind it; the check lists every typed number it finds.

An estimate's value is built with its unit (`1K`, `500K updates/s`), so the text round the placeholder must not say it again: "{{candidates}} pages" read "1K pages pages". This holds in a figure's words too: the board shows `{{wait}}` as the page does, "10 min", so write "{{wait}} at most", never "{{wait}} minutes". Only a chart's value and other bound values take the bare number. The check fails a placeholder whose next one or two words repeat a word of its unit, singular or plural ("{{flagged}} severe items" read "4 items/day severe items"), in the chapter, the figures and the dossier. Say the unit once, in the assumption's `unit`, and never write a unit after a placeholder. No suffix either: "{{candidates}}th" read "2K itemsth", and the check doesn't catch it. Pick a unit word that can't be read as a part of the design: "counters" as the unit of a summary's entries read as machines. Labels of assumptions and formulas are at most 80 characters.

`numbers: typed` is refused in this file. There is no other way past the rule.

### YAML

The check reads the file with the strict YAML reader, which fails a mistake loudly where the fast one would guess. Write it so the traps can't bite:

- **Parts may be inline mappings,** as the examples write them: a node, an edge, a group, a message, a line, a cell (`{id: lb, label: Load balancer, kind: edge, reveal: paths}`). One part a line keeps a figure easy to read.
- **Prose goes in block style:** a figure's `title` and `caption`, and every sentence of the dossier, one key a line. A part's `detail` or `note` may stay in its inline mapping, quoted.
- **Quote, in single quotes, any text that holds** `:`, `?`, `,`, `#`, `{`, `[` or `{{`. Inside an inline mapping a bare `,` ends the value, a `: ` starts a new key and a `?` can be read as a key; a text that starts with `{` or `{{` is read as a mapping, so every placeholder is quoted: `label: '{{given.found}}'`, `value: '{{write_qps}}'`, `{text: 'garage: Garage'}`, `{label: 'free? fits(small)?'}`. Parking Lot's last one passed the fast reader unquoted and failed the strict one.
- **Quote a word YAML reads as something else:** `yes`, `no`, `on`, `off` (as booleans, even as ids: never use them as ids or values unquoted), `true`, `false`, `null`, and a status code or other number you mean as text (`found: '302'` in `given`).
- Inside single quotes an apostrophe is written twice: `'Only if this server''s numbers have run out'`. Don't use double quotes: a backslash in them starts an escape.
- Inline lists (`[a, b]`) are for ids and plain words: `columns: [code, day, opens]`, `figures: [hash, retry]`. An item with any of the characters above is quoted, as the example rows are.

The same traps bite `solution.yaml`: quote every formula (`formula: 'max(a, b)'`, the comma ends it otherwise), and every inline label and note. What the mistakes look like in the check's output, since the messages don't name the cause:

| The message | The cause |
|---|---|
| A YAML traceback ending `expected ',' or '}', but got ':'`, with a line and column | an unquoted `: ` in an inline mapping |
| `Additional properties are not allowed ('…' was unexpected)`, quoting some words | an unquoted `,` split the text; the words quoted are what came after it. Look in a formula's `max(a, b)`, a label or a note |
| `'(' was never closed`, or a formula that fails to parse | the same comma, inside a formula |
| A value that reads as a mapping | an unquoted text starting with `{{` or `{` |
| `exponent too large` | a power above 64 in a formula. Split it: `((1 - p) ** (shards / 2)) ** 2` for 100 shards |
| A cue or a part that won't resolve | a part named `all`, which a cue reads as the whole figure. Never use `all` as an id |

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

  Don't write a question step, a whole-system step first, or a recap. A design walkthrough opens with "The question" of its own: the problem in plain words, with the figure `question` up, else `load`. Then, when its steps show `diagram`, comes "The big picture": on the map as far as your first step's group of it, or on `diagram:all` when your first step names no group. It ends with a recap of its own on `diagram:all`. A Build lesson whose steps show `classes` opens on the classes' map, `classes-map:all`, with no question step. Your first step comes after these.
- **The question's picture** (`question` in `figures.yaml`, optional): draw the question, not the answer. Put in the people and outside systems that use it, what they do, and the three or four numbers that shape it, as labels from `given` or estimates. Name no part of the solution: no store, queue, cache or service of the design. A network of the actors around one plain node for the system, or a picture, both work. The lesson's first step shows it; without it, that step shows `load`.
- **Numbers in the dossier** are estimates, `{{id}}`. The dossier can't name a given value, so a push or a probe that uses a figure's case says its values in words that match the figure ("eighty-four last minute, thirty so far"), and the reviewer checks they agree.
- **`neverReveal` and `safeWords`**: hold back the names of the strong answer's ideas. A held-back phrase may not appear in a figure's title, in a group label, or in any text of an example or setup group, since the sheet gives those to the voice from the start (a figure whose groups all name a stage waits for that stage). The check matches a phrase where a word starts, so "exploration" also catches "explorations". Give each phrase of `neverReveal` a `safeWords` entry, in block style: `for`, the phrase, and `say`, words that name the thing without giving it away ("the numbers a server holds" for "blocks of numbers"). Those words must hold no held-back phrase.

## A design question written as a story

A design question can be written as a story instead of a chapter: an outline first, then the files that tell it. A folder with `outline.yaml` is one, and its checks are its own. What each file holds is in `catalog-format.md`; the schemas are `catalog/schema/system-design-*.schema.json`. A chapter question keeps its files until it is rewritten; the two never mix in one folder.

1. **Write `outline.yaml` first,** from the question alone, and have it read before any prose. It owns the step ids every other file names. Each step says its reason, its idea, its cost, what it leaves open, the numbers and pictures it uses, the one term it teaches (or null), the question that decides it (`ask`) and its exit, which becomes the step's check-yourself question.
2. **Write `numbers.yaml`:** the values given, then the sums worked out from them, as an estimation block is written today. Only the numbers that decide something are shown; the rest may stay `aside`. Write units as words ("views a second"): the story says a number in words ("2 million views a second"), and the board writes it short ("2M views a second").
3. **Write `figures.yaml`.** The growing map is the figure `diagram`. Its groups are named after the steps that add them, in the outline's order, plus `final` if the last stage adds a part. A step with no group of its own shows the latest earlier stage. Every other picture of the outline is a figure here, with the look the outline gives it.
4. **Write `terms.yaml`:** each term's standard name, a plain meaning of a few words, and the step that teaches it. Mark `held_back` what a candidate should name first, with `say_instead`.
5. **Write `solution.md`.** Its headings are fixed: `## The question {#question}`, `## What we're building {#scope}`, `## The numbers that matter {#numbers}` (only when the outline lists `numbers_that_matter`), then `## Step N: <the outline's title> {#<step id>}` for each step in order, `## The final design {#final}`, `## In the interview {#interview}`, `## Recap {#recap}`, and `## Go deeper {#go-deeper}` with a `### <title> {#<id>}` for each deep dive. What it may hold:

   | Write | What the build puts there |
   |---|---|
   | `{{peak_events}}` | the number in words, with its unit |
   | `{{fig:merge}}` | "Figure 4", the number of that figure's placement |
   | a line `{{figure: merge}}` | the figure, drawn, numbered, with its caption |
   | a line `{{figure: merge@random}}`, `{{figure: map@heap}}` | the figure as it stands at that group; the map at that step's stage |
   | `> Think first: <question>` | the step's think-first question; the rest of the step opens behind it when the reader's switch is on. One per step |
   | `> Know first: <text>` | a box for a concept the step leans on |
   | a line `{{levels}}`, in the interview section | what mid, senior and staff reach, from `interview.yaml` |
   | a line `{{check-yourself}}`, in the recap | one question per step, from the outline's exits |
   | `[heaps](pattern:heap)` | a link to a pattern page; no other link |

   Also paragraphs, `-` and `1.` lists of one level, pipe tables, fenced code (`sql`, `json` or `text`), `**bold**` for a term's first use, `*italic*` and `` `code` ``. No raw HTML. The reader puts the map beside every step at its stage, so you needn't place it.
6. **Run the checks** (`local.sh check <id>`, or `python jobs/verify/system_design.py <id>` while you write), then build the question and read `q/<id>.json`: `story.sections` is the page, `chapter` the same page for today's readers.
7. **Run the readability list,** `jobs/local/local.sh readability <id>`, and rewrite what it lists: long sentences, big paragraphs, crowded numbers, more than one new term in a step, the cut phrases, em dashes and noun stacks. It lists lines; it never scores.
8. **Write `lesson.yaml`, `interview.yaml` and `practice.yaml`** from the same steps (catalog-format.md says what each holds). Hints live only in practice's checkpoints, three each, from a nudge to the answer.
9. **Run the checks again,** then review and land (below).

What the check refuses, beyond the schemas:

- headings that aren't the fixed ones, or steps not the outline's, in its order, with its titles;
- a `{{id}}` that is no number, a given used nowhere, a step that doesn't show a number its outline line lists, and a number's computed text typed by hand (a worked example's own value, a `given` of figures.yaml, may be typed);
- an outline picture never placed, a placement or a picture reference (`shows`, `board`) that names no figure or group, and a figure never shown;
- a term said before the step that teaches it, and a held-back term in the interviewer's spoken lines (opening, answers, probes and pushes), a figure's title or caption, or an example or setup group's label;
- a lesson without every step in order, an interview path that misses a step or runs outside 35 to 60 minutes, and a rubric without its track's six rows;
- a figure that doesn't say its look, sketch or clean;
- an outside site, math markup, and a figure that can't be drawn at the page's width.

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

1. **Write the outline, then decide the design,** before any file: the story ("One story per question", above), the requirements, the scale, the final system and the two or three deep dives. Most rewrites came from finding the design halfway through the writing.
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
   - Ids, times and counts in example rows are given values (`r-81f2`, `2026-11-12 19:04`, `412`).
   - Each stage of a cascade or funnel needs its input count and its cost on that count, and what cuts the candidates before each model. Units must hold: core-days are not days, and a cost "split over cores" must need splitting.
4. **Write `chapter.html`.** Steps 2 to 4 hold the deep dives, each under an `h3`; anything else in those steps goes under an `h4` and comes before them. Step 1 has two written tables (goal to label, metrics). Step 3 says how the deadline is shared between stages. Step 4 opens with a table of the offline gates and the experiment.
5. **Run the checks** 1 to 3 until they pass. The check applies the ML standard because of the track.
6. **Look at it** (below), every figure, light and dark.
7. **Write `dossier.yaml`.** The rubric has one row for each of `framing`, `dataAndFeatures`, `modelChoice`, `evaluation`, `servingAndMonitoring` and `communication`, and each row must match what the chapter teaches: what the logs can't show belongs to evaluation; drift and fallbacks to serving. The interviewer's notes must agree with the round's minutes (6 for framing, 9 for data, 10 for the model, 11 for the deep dive, 6 for evaluation and monitoring). Hold back the names of the techniques the strong answer reaches (in the pilot: two towers, position bias, exploration, long watch), never a word the statement uses, and keep them out of titles and labels: the pilot's embedding figure is titled "Finding videos close to a viewer's taste". Figures, pushes, the lesson and safe words as for HLD.
8. **Run the checks, all five. Review, then land.**

**What the review of the pilot found,** so look for it before a reader has to:

- The model's outputs didn't include the main label, and a label had no column in the example. Check that every output has a label column and every label an output, and that the score formula is said once and used the same everywhere.
- Watch time was added to probabilities as it stood. Say how a quantity is scaled before it is combined.
- Training-serving skew was covered only as "don't look features up later". The fix to state is logging the features the model served and building examples from them, with a check that compares them with a fresh computation.
- Exploration called "unbiased" without saying it is randomized and its chances logged and used as weights.
- Only position bias named. Labels also exist only for what the old system showed (selection bias); the fixes are exploration and labels independent of the old order.
- One gate for everything. A routine refresh is gated by offline checks, a shadow run and guardrails; a new design by interleaving and a week-long experiment. Say both, and how offline metrics on unjudged results are graded or reported.
- A cold-start reason that contradicted the chapter's own figure (a content tower, yet "learned from watches it doesn't have").
- Two numbers that doubled their unit in a sentence ("2M videos/day arrive daily"), which the check misses when the repeat is further than two words on or in other words.

**What the next ten found,** on top of the pilot's list:

- A score added two chances where one was conditional on the other (an interview given an application, added to the application chance). Multiply them, and say which population each head trains on.
- A label that settles late (a return window, a refund, a retention window) held back every prediction. Split it: the fast part trains once it is final, and only the slow part waits.
- A threshold figure whose "worst group" took the lowest cutoff. When a match is accepted above the threshold, the group that needs the highest threshold is the worst, and one threshold for everyone is the maximum.
- A cost sum read as time ("scoring would take 200 core-seconds, however many cores we add"). Core-seconds split over cores; say how many cores the deadline would need.
- A hard contact cap that also stopped security alerts. Rule-bound messages count toward a cap but are never held by it.
- A figure of the model's outputs fanned five boxes into one row and drew 964 wide. At most three outputs side by side; fold the minor ones into one box.

**What the senior interviewer's read of the next sixteen found,** on top of both lists:

- A training set sized with labels for rows nobody ever looks at (sampled clears, unanswered candidates). Only reviewed, confirmed or randomly sampled rows have a label; size the set from them and weight the random ones by their chance.
- A holdout redrawn every week, so one person sat in both arms. Draw arms once, by a stable hash of the unit.
- A test split by time when the unit (a person's series, a store) spans the split. Hold out units, not weeks.
- Retraining on rows the model's own action changed (an offer, a block). Leave the treated rows out, or train on the untreated arm with weights.
- Quantiles added across stores as if they were means. A total is a sum of expected units, never of medians.
- Coverage or recall read from data the system censors (sales capped by a stockout, labels only for approved loans). Count the censored rows as misses, or say how the gap is estimated.
- An experiment whose main metric came from a sample too small to move it, or a slow label it cannot see in its length. Size the sample in an estimate, or move the slow metric to a replay or a later read.
- A model trained on every window but run only on the windows a cheap pass flagged. Train each stage on what reaches it.
- A zero-miss test that the stated recall would fail most of the time. A rule-of-three bound holds only if the true miss rate is well under the target; say what happens on the first miss.
- Most pushes copied the chapter's own interviewer follow-ups word for word. A push must test something the chapter does not answer in the same words, and its answer goes in `goodAnswer`.

## Starting a new kind of question

Every kind moves to the story way in the same order the first one did. Most of it is already decided in "How an explanation reads"; the work is finding what this kind does differently.

1. **Study how the kind is taught.** Read across many open explanations of it, not one: for each, note its way in, its length, how often it shows a picture, what it shows first, and whether it says what each level should reach. Measure this kind's current solutions the same way, and a lesson or two. Put the findings in the pull request description, in our own words. Never copy text, pictures or examples.
2. **Decide what's different,** and say why in the pull request:
   - the ways in it uses most ("Every kind" above is a first guess);
   - which anchors change: a coding question ends on the final code, a Build question on its class picture, a SQL question on its final query;
   - its growing picture: the map for a design, the data flow for ML, the class picture for Build, the data structure on a tiny input for coding, the tables and the result for SQL;
   - which of today's files it keeps: tests, runnable solutions and wrong ones, a Build blueprint and its reference stay;
   - its interview phases, minutes and rubric;
   - the picture kinds its first question needs that the engine can't draw yet.
3. **Build alongside one pilot question:** the file formats and their checks, the pictures, the reader on the site and in both apps, and the teacher's rooms. Fix the built JSON's shape first and post a sample, so the reader and the rooms can start before the pilot's files exist. Both apps change together.
4. **Write the pilot through every check** in "How it's checked", in order, starting from the outline. Look at every page in the reader before anyone reviews it. A maintainer reads it in full, takes the lesson and tries practice before more are written.
5. **Then five more, each a different way in,** so the kind doesn't drift into one template. Add what the reviews catch to "What reviews keep catching", then lock the kind's section on this page and roll out.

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

## A coding question

A DSA question is short to explain and easy to get wrong on the page: the idea lives in what one loop pass, one call or one table cell does, and words alone make the reader run the code in their head. So a coding solution is told on pictures that step: the code really runs on a small example, and the reader steps through what each pass did, in the same hand-drawn look as the design stories. Learn's board shows the same pictures, step by step, with Sam talking over them.

### Where is your question now?

Find the row that matches the question's folder, and do what it says.

| What the folder has | What to do |
|---|---|
| Only the question: `question.yaml`, `statement.md`, tests, solutions and wrong ideas, no `editorial.md`, `learn.md` or `interview.yaml` | Write everything below |
| An older solution: `editorial.md`, `learn.md` and `interview.yaml` but no `figures.yaml` in the figure format | Keep the question, the tests, the solutions' code and the wrong ideas. Write `figures.yaml`, then rewrite `editorial.md`, `learn.md` and `interview.yaml` on those pictures |
| A new solution: `figures.yaml` in the figure format, placed in `editorial.md`, but no `learn.md` or `interview.yaml` | Write `learn.md` and `interview.yaml` on the same pictures |
| Everything above | Run the checks (`jobs/local/local.sh check <id>`) and read it once as a learner |

A question's code and tests are never rewritten to fit a picture. Pick the example the picture needs from the tests, or add a small example test (with its expected output from running the solutions, never typed).

### The files

| File | What it holds |
|---|---|
| `statement.md` | The question. A question picture is placed on a line of its own, `<figure data-figure="question"></figure>`, where the reader should look at it |
| `figures.yaml` | Every picture, in the figure format (`format: 1`, the file a design question keeps). The question picture, and a picture for each idea worth seeing run |
| `solutions/editorial.md` | The explanation, one `##` part for each approach in `solutions.yaml`'s order, each placing its pictures as `<figure data-figure="id"></figure>` lines |
| `learn.md` | Sam's lesson plan: its headings are checked (Pattern, Key insight, Questions that lead there, Traps, Prerequisites) |
| `interview.yaml` | Clarifications, follow-ups, the rubric and the interviewer's notes |

Say where a picture is in words ("the picture below walks the first example"); a DSA text never writes `{{fig:id}}`.

### The pictures

Each picture is a figure of the format, drawn by the board's own engine at build time, so the page, both apps and Learn's board show the same thing. Give every picture `look: sketch`.

- **The question picture** (`id: question`) shows an example's input, bound to a test: `data: {test: example-1}` and `{{in.nums}}`. It shows the input and what is asked, never the technique. One group, role `example`. A scene (`figures`, `rows`) puts the list beside the target, or a grid beside its legend.
- **A run picture** shows one approach running on one small example. `data: {test: example-1, run: {solution: one-pass-lookup, steps: loop, loop: 0}}` names the approach and the test; the build records the run, and the reader steps through it: Start, then one step per loop pass (`steps: loop`), per call (`steps: call`, for recursion), or per write to a variable (`steps: change, watch: [dp]`, for a table filling). Every value comes from the run with `{{run.name}}`: nothing is typed.
- **Marks** make each step readable. A `pointer` at `"nums.{{run.i}}"` with the variable's name; a `highlight` at `["$wrote"]` for what this step changed, and at `["$read"]` (tone `muted`) for what it looked at; a `bracket` from `"s.{{run.left}}"` to `"s.{{run.right}}"` for a window; a `cross` on what was ruled out; an `arrow` from a cell to the cell it was computed from; `keep: true` to leave a trace of earlier steps. A `callout` with run values says what the step decided ("need {{run.need}}"), with `when` so it only shows when it holds.
- **What to draw for each kind:** a list or a string as a row with pointers; a hash map as a row of `key → value` entries (`label: "{{.$key}} → {{.}}"`); a 2D table or grid as a `grid` (`style: matrix`); a tree as a `tree` from the parameter; a linked list as a row of style `linked`; a stack as a row of style `stack`; recursion as the calls so far (`{{run.$calls}}`, the `calls` alias), one step per call; a graph as a `network` with the visited nodes highlighted.
- **A wrong idea** may get its own run picture, on the test it fails: the reader watches it go wrong.
- **Size.** An example of 4 to 8 items and a run of 3 to 12 steps. A run longer than that, or a picture that won't fit 680 wide, needs a smaller example.

`formats/examples/figures/` has run pictures to copy: `run-view-two-sum.json`, `edit-distance.json`, `daily-temperatures.json`, `islands.json`, `level-order.json`.

### How the explanation reads

The rules of "How an explanation reads" hold; for a coding question they come to this:

1. **Open on what's hard,** in a sentence, from the question: "Every number has a partner, but you don't know where it is."
2. **The brute force first,** short, with its cost in plain words, and what makes it slow.
3. **The insight,** one sentence, said as the reason the better approach works. Then its picture, stepped on the example. The text says what to watch for ("watch the table: the answer appears the moment 1 finds 8 in it").
4. **Why it's correct,** in two or three sentences, and the trap that breaks a near-miss, on the test that catches it.
5. **The cost,** time and space, with where each comes from.

Short sentences, about 14 words on average and none over 30. One idea per paragraph. Name a technique by the name people search for, once you have shown why it works. No outside site or book named. An editorial is usually 300 to 700 words; a picture replaces a paragraph of trace, never adds to one.

### Learn and Interview

`learn.md` follows the same story: the questions that lead there are the steps of the editorial, and each trap names its test. Name the pictures Sam should put up by id in the lesson's questions ("show lookup, then step through it"). `interview.yaml` keeps its shape; its follow-ups are the pushes an interviewer makes after the expected answer.

### Checks

`jobs/local/local.sh check <id>` runs the question's own checks, the figures (schema, every value bound, every placed id known), records every run and shows every picture on a live board. Look at the pictures the build drew before you call it done: build the question (`python3 jobs/build/build.py --ids=<id> /tmp/q`) and open its `figures[].svg`, or read the page on a local site build.

## A Build solution

A Build solution has two halves: the blueprint, which makes the question a Build question, and the chapter, which is the solution people read. The question folder is `catalog/questions/system-design/lld/<id>/`. Do the blueprint first: the chapter and the class diagram are checked against its code.

### The blueprint

1. **Write `build.yaml`:** formats, summary, scenario, signature, requirements, stages, twists, `design.overview` and hints. Pick only the formats that suit the problem. It has no `figures`.
2. **Write the reference twice,** in `solutions/python/` and `solutions/java/`, as real projects split into files the way a strong candidate would. Use the same class, field and method names in both, with Python in snake case. The diagram is checked against both, and every difference becomes a rename later.
3. **Write the tests** in `tests/<stage>/examples.json` and `hidden.json`, every `expected` left `null`. Run `python jobs/verify/lld_build.py <id> --fill`. It fills them from Python once Java agrees. Never type an expected value.
4. **Run `python jobs/verify/lld_build.py <id>` until it passes.** A later stage only adds, and time, ties and bad input are arguments and rules, never chance.

### The class diagram

It is one figure in `figures.yaml`, a `network` of style `classes`, checked against the reference code. Parking Lot's `classes` is the example.

- **A box per class** that teaches. Leave out helpers that don't. `label` is the class's name as the Java reference has it; `layer` sets its column, so ownership reads left to right, with the parts a twist adds below; `kind: interface` for an interface.
- **Its job,** as `kind` on a class that isn't an interface, picks its fill: `front` for the class the tests call, `logic` for one that runs the rules, `data` for one that only holds values, `rule` for a rule or strategy that can be swapped. Leave it out and the board guesses (an interface or what implements one is a rule, the one class nothing holds is the front, a class with fields and no methods is data, the rest logic); write it where the guess is wrong. A sequence actor with the class's label wears the same fill.
- **Its job in words,** as `note` on every class: two to four plain words, drawn in its box under its name, on the map too ("keeps the marks", "says who won", "what the tests call"). It is what the learner reads on the map before any member, so say what the class is for, never how.
- **Members** go in compartments titled exactly `fields` and `methods`, one `text` a line. Keep them short (`pick(spots, size)`, `Map<plate, Ticket>`), because three boxes in a row must fit in 680. Write every field the code has: the board leaves out a field whose type is a class the box has a line to, and spells a method an interface already shows as `name(…)`. Every member with a colon or a comma is quoted: `text: 'garage: Garage'`.
- **Relations** are edges with a `kind`: `owns`, `uses`, `implements`, `holds` or `knows`, and `many: '*'` where one holds many.
- **One group per stage.** The first group is the design before any stage, role `answer`, labelled. Then one group for each stage that adds a class or a member, role `answer`, with `stage:` naming the stage's id in `build.yaml`. A class or a member a stage adds carries `reveal:` with that group. A stage that adds nothing has no group.
- **The map.** The build adds `<id>-map` after each class diagram: the same classes, relations and groups, without members (most class diagrams don't fit the board whole at a readable zoom, and 60 of 69 did without members). Never write one. A lesson teaches on the map, not on the class diagram: it stays up beside the notes, lights the class a step is about, opens one class in place with the members taught so far, and shows what a stage touched (the classes lit, `+ method` on each, `new` on a new class). The full class diagram goes up only when the learner asks for it.

### The chapter

1. **Draw the class diagram first** (above).
2. **Add the other figures:** a `sequence` of the main call (one `answer` group with `each`), a `states` network where something has a lifecycle, and the figure of each stage's idea. A Build question has no estimates, so every number in these, a time, a spot `S-1`, a fee, is a given value or a formula over them.
   - **Draw the idea in the form that fits it:** a `grid` for which call is taken in which state, a list of steps as a `sequence`, a timeline as `bands`, rows of data as `tables`.
   - **A `row` is only an example, then its outcome:** an `example` group of the input, then the `answer`. A row whose strips are not a case is the wrong form.
   - **State arrows carry plain words,** what happens ("a mark on the line", "last stop"), never a return value (`move: false`) or a call.
3. **Write `chapter.html`,** every part your formats need, in the fixed order, each figure in place with `data-figure`. Take code from the reference with `<pre data-code="Class.method">`, never retyped. Cut `design` in `build.yaml` down to `overview`.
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
7. **Write the lesson** in this shape: the map, one call through it, then each step opens the class it is about, its life (the states figure), what each stage touched, short stops for the edge cases, the code, and a recap on the map. A step names the class diagram's groups (`classes:boards`), which the lesson shows on the map. For the whole shape name `classes-map`; never the whole `classes`, which goes up only when the learner asks. Don't write the recap: the app ends every lesson on the map.
8. **Run the checks, all five.** `lld_build.py` also refuses a class that isn't in the Java reference, a joined-up name the code and the chapter don't have, a clarification that repeats a requirement, and a held-back word said too early: in a clarification, a wrong design's case or probe, or a first-stage deep dive, and a later stage's word in a hint.
9. **Run mocks,** an interview and a Learn session for a strong, an average and a struggling candidate, and read the transcripts (the command is check 5, with `--build-format`). Look for a later stage or a twist named early, a design graded while it is made, hints out of order, a claim the code doesn't support, and the interviewer reading its instructions aloud. A dossier fix is usually a sharper probe or hint; a prompt fix goes in its own pull request, with the transcript that showed the need.

**What the review of the first five found,** so look for it before a reader has to:

- A stage said to leave earlier code alone when the method's signature had in fact widened.
- A twist answered with the opposite of a choice the chapter had just argued for.
- A guarantee the code only keeps by agreement, stated as if the code enforced it.
- In a format without stages, wording that leans on stages ("what the second stage added").
- A class the text relies on missing from the diagram.

### A concurrency question

About ten Build questions are about threads: a blocking queue, a thread pool, a concurrent map, a cache with a time to live, a job scheduler, a durable writer. The runner calls the thin class from one thread, one call at a time, and a test must have one right answer. So threads become data, and the format stays as it is.

1. **A thread is an argument.** A call that a thread makes names it (`put("p1", 7)`), so a test is a script of who does what, in order. That script is the interleaving the test is about.
2. **A wait is state, not a block.** A call that would block returns at once and says so (`"waiting"`), and the class keeps that thread in a waiting list. A later call that frees room or brings an item wakes waiters in an order a requirement states (first come, first served), and its answer, or a method like `woken()`, says who. Nothing in the reference ever blocks, sleeps or starts a thread.
3. **Time is an argument too.** Timeouts, a time to live and due times come in as whole numbers on the calls, or through an `advance(now)` method, never from a clock.
4. **A race is two calls that overlap, written as halves.** Where the lesson is a race (two threads load the same missing key), split the operation into the steps a thread takes (`begin_load` and `finish_load`) so a test can put another thread's call in between. The answer shows the lost update, or that the design prevents it.
5. **An invariant method checks what must always hold** (every item out once, in order; no key half-written), and the tests call it after each step that could break it.
6. **Locks that never wait stay real.** A lock taken and released inside one call can't block a single thread, so the reference keeps the real locks there (`ReentrantLock`, `threading.Lock`), and the diagram shows them. The chapter's concurrency part then shows where they sit, and the real blocking version (a condition variable, `wait` and `notify`) in a `<pre data-lang>` pair, as code to read; the reference's waiting list is the same logic made visible.
7. **Formats.** Classic and machine coding suit them all. Offer implementation only when each stage adds behaviour a test can see; its `stages` part then says where the locks go in each stage, since the concurrency part is for classic and machine coding.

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
   - **Split the groups by role.** The draft makes one `answer` group where a figure had none. Find the figure's pattern ("Reveal groups and their roles") and split it: `diagram` into a setup and a group per step, a case into an example and an answer, a walk into one group with `each`. Label each group of a figure with two or more.
   - **Fix the title.** The draft takes the old caption, which often states the result, and is often over 60 characters. Write a title by the rule; keep the old caption as `caption` only if it says what is shown.
   - **Bind every number** the list names: into `given` as text or a list, or as an estimate where one exists, or as a formula in `derive` where it follows from other values. The six questions with dossiers needed 9 to 21 given names each.
   - **Quote what you add.** The draft's inline mappings are quoted safely by the script; a hand edit inside one is where the traps bite ("YAML" above).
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
