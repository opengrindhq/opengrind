# Writing figures.yaml

How to write a design question's pictures, in both formats: a story ([writing-stories.md](writing-stories.md)) and a chapter ([writing-solutions.md](writing-solutions.md)). What makes a good picture is in writing-stories.md, "Pictures"; this page is the reference for the file.

The rules themselves are in `formats/question-figures.json` (this file's rules) and `formats/figure.json` (the format's rules); their shapes are `formats/question-figures.schema.json` and `formats/figure.schema.json`. When this page and those files disagree, the files win, and this page is fixed.

Copy from a finished one: `hld-top-k` for HLD, `lld-elevator-system` for LLD, `ml-payment-fraud-detection` for ML. In a story every figure says `look: sketch` or `look: clean`.

## The file

Start the file the way the examples start: the comment line, `format: 1`, then `given`, then `figures`. A figure is an `id`, a `form`, a `title`, an optional `caption`, `reveal`, its body under the key named by its form (`network:`, `sequence:`, `row:`, `chart:`), and, only when it works values out, `data` holding `derive`. Nothing else goes at the top of a figure: `format`, `made`, `numbers` and `illustration` are the build's, and the check refuses them.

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

A figure of any form that names `look: sketch` is drawn by that engine too, by hand, and so is a picture (below). A card, a picture or a free network with no look, or a ring of plain nodes, passes the format but the reading page can't draw it, and the check says so ("no reading-page drawing for…"). A chart is bars or bands, not both; series of kind `line`, `columns` or `points` have no drawing on the reading page yet. In a question written as a chapter, an HLD chapter's step 2 needs a `bars` (or `bands`) and a `schema` figure; each deep dive needs a `graph`, `sequence`, `cells`, `bars` or `bands` figure, or a `picture`; an ML chapter's step 2 needs a `schema` and a `graph` or a `picture`.

**A picture drawn by hand** is `form: picture` with `look: sketch` and its parts in `picture.sketch`, one line of text a shape (`formats/figure.json` sketch). Use it when a table or a row of boxes would only list what a drawing can show: lift shafts with their cars, a payment on its way, a label that arrives late, a loop. Elevator and Payment Fraud Detection, the story examples of their kinds, show how.
- **Parts.** Each names its `id`, its `name` in words (a lesson points at it by them) and its `reveal` group. At most 24 parts and 80 shapes; words hold 40 characters, a placeholder counted as written, so a long line goes in two pieces. Number values come from `given` and estimates as everywhere; only positions are typed.
- **Size.** Keep it under 680 wide, words at 13 or more. Read it at the page's width.
- **Colour.** A part's `tone` tints its filled shapes and colours its lines and words; words that start inside its own filled box stay dark. Most parts need none: ink for what stands, `muted` for the frame, one tone for the point, `good` and `bad` only for better and worse. `dashed` at the end of a shape is for what waits, is left out or is not there yet.
- **Library pictures** (`pic x y h name`) join a name's words with hyphens: `credit-card`, `stick-figure`.
- **Look at every one,** light and dark. The gate reads boxes and lines, not whether an arrow's head lands on a word.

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

**A flow** is a `sequence` with `numbered: true`, a `detail` on every message, and every actor `of: diagram`. The details become the numbered list under it on the page; the board never shows them. A message that only sometimes happens sits in a `frame`. Keep a flow to six lifelines or fewer, with short actor and message labels (both count toward the width): seven lifelines drew 868 wide against the page's 680, and six with long labels, 686 to 701. Say the rest in the text. A flow or graph network fits about three boxes in a row in 680, and separate parts of a graph are drawn side by side, their widths adding up. Back edges (loops) widen a flowchart, so use end nodes. In a chapter, a numbered sequence counts as a flow, and every flow must be in step 3, so a deep dive's sequence is un-numbered; step 3 shows `diagram` and at least one flow. A Build question has no `diagram` and no flows: its sequences are plain sequences with their own labelled actors. An actor takes the box's name as the last stage has it.

## Titles and captions

The `title` is required, at most 60 characters. It names the figure's subject, or the question it poses, never its result: "Two owners shorten one address", not "Hashing makes clashes"; "Opens against creates, to scale", not "Reads dominate". The board draws the title and the teacher's sheet names the figure by it from the start of a lesson, so a title that states the result gives the answer away before the learner has it.

A `caption` is optional, at most 120 characters, and only for the reading page, which shows the title when there is none. The same rule holds: it says what is shown, never what follows. The chapter's prose says what to notice.

A figure of a run may also carry `say`: a sentence written under it at each step, saying what the step did and why. `docs/writing-coding.md` says how to write it. In a class question the run's steps are the calls the test makes, and the object is `run.self` (`docs/writing-coding.md`, "A class question").

## Reveal groups and their roles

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
| A Build class diagram | see [writing-lld.md](writing-lld.md), "The class map" | `classes` |

A figure whose setup and answer are two steps of talk apart (a setup, a question, more setup) is two figures.

**A picture that replays a run has no example group.** A coding question's picture with `data: {run: …}` shows the solution at work, so its group is an `answer`, a wrong idea's too. When later groups hold the steps, the group it starts from is a `setup`. An interview offers every `example` and holds no run to draw one from, so the check refuses it. A picture made of several (`figures`, `rows`) may keep its input an `example`.

**An example group holds no design.** No box of the system, no class, no outcome, no hint of the fix: only what the question or the interviewer could say. "Who shortens which address" is an example; "the hash each one gets" is not. The check can't tell, so the reviewer checks it.

## Binding every number

No number is typed in a figure. A number is one of three things:

1. **An estimate,** from `numbers.yaml` in a story or `solution.yaml` in a chapter, by its id: `'{{code_length}}'`. Anything that follows from the question's sizes is an estimate: a rate, a size, a count of servers, a code's length. Never put one in `given`. A Build question has no estimates.
2. **A value of the file's `given` block**, shown with `'{{given.name}}'`, or `'{{given.name[0]}}'` for one item of a list. This is every value you chose: example rows, ids, times, dates, a status code, the size of an alphabet, a block of numbers. One block for the whole file, at most 64 names, each a word of letters, digits and underscores. A value is a single value (a number or a text) or a list of them, never a mapping: the check can't read a path into one yet. Every value in it must be shown by some figure.
3. **A formula over given values**, in the figure's `data.derive`: `name` and `formula`, in the solution's formula language (such as `ceil(stay_1 / per_hour)` for the hours a car pays for). The result is shown like a given value, `'{{given.hours_1}}'`. A formula holds no number of its own, and its name is never a given name. Use it wherever a value follows from others: a writer who works out a value and types it into `given` has hidden a sum where no code checks it.

**What counts as a number.** Any run of letters and digits that starts with a digit, outside a placeholder: `10`, `429`, `9h`, `250ms`, `2026-11-05`, the `1` in `S-1`, the `81` in `r-81f2`, the `2` in `HTTP/2`, the `62` in "base 62", the `7` in the code `7DzytLm`. A run that starts with a letter is a name and needs nothing: `p99`, `e1`, `v2`, `n9hrnPy`. So a name or an id that starts with a digit, or holds one after a hyphen or a slash, is a given value: a parking lot keeps its spots `S-1` and `M-2` there, and Video Recommendation its request id `r-81f2`. When unsure, bind it; the check lists every typed number it finds.

An estimate's value is built with its unit (`1K`, `500K updates/s`), so the text round the placeholder must not say it again: "{{candidates}} pages" read "1K pages pages". This holds in a figure's words too: the board shows `{{wait}}` as the page does, "10 min", so write "{{wait}} at most", never "{{wait}} minutes". Only a chart's value and other bound values take the bare number. The check fails a placeholder whose next one or two words repeat a word of its unit, singular or plural ("{{flagged}} severe items" read "4 items/day severe items"), in the chapter, the figures and the dossier. Say the unit once, in the assumption's `unit`, and never write a unit after a placeholder. No suffix either: "{{candidates}}th" read "2K itemsth", and the check doesn't catch it. Pick a unit word that can't be read as a part of the design: "counters" as the unit of a summary's entries read as machines. Labels of assumptions and formulas are at most 80 characters.

`numbers: typed` is refused in this file. There is no other way past the rule.

## YAML

The check reads the file with the strict YAML reader, which fails a mistake loudly where the fast one would guess. Write it so the traps can't bite:

- **Parts may be inline mappings,** as the examples write them: a node, an edge, a group, a message, a line, a cell (`{id: lb, label: Load balancer, kind: edge, reveal: paths}`). One part a line keeps a figure easy to read.
- **Prose goes in block style:** a figure's `title` and `caption`, and every sentence of the dossier, one key a line. A part's `detail` or `note` may stay in its inline mapping, quoted.
- **Quote, in single quotes, any text that holds** `:`, `?`, `,`, `#`, `{`, `[` or `{{`. Inside an inline mapping a bare `,` ends the value, a `: ` starts a new key and a `?` can be read as a key; a text that starts with `{` or `{{` is read as a mapping, so every placeholder is quoted: `label: '{{given.found}}'`, `value: '{{write_qps}}'`, `{text: 'garage: Garage'}`, `{label: 'free? fits(small)?'}`. The last one passed the fast reader unquoted and failed the strict one.
- **Quote a word YAML reads as something else:** `yes`, `no`, `on`, `off` (as booleans, even as ids: never use them as ids or values unquoted), `true`, `false`, `null`, and a status code or other number you mean as text (`found: '302'` in `given`).
- Inside single quotes an apostrophe is written twice: `'Only if this server''s numbers have run out'`. Don't use double quotes: a backslash in them starts an escape.
- Inline lists (`[a, b]`) are for ids and plain words: `columns: [code, day, opens]`, `figures: [hash, retry]`. An item with any of the characters above is quoted, as the example rows are.

The same traps bite `numbers.yaml` and `solution.yaml`: quote every formula (`formula: 'max(a, b)'`, the comma ends it otherwise), and every inline label and note. What the mistakes look like in the check's output, since the messages don't name the cause:

| The message | The cause |
|---|---|
| A YAML traceback ending `expected ',' or '}', but got ':'`, with a line and column | an unquoted `: ` in an inline mapping |
| `Additional properties are not allowed ('…' was unexpected)`, quoting some words | an unquoted `,` split the text; the words quoted are what came after it. Look in a formula's `max(a, b)`, a label or a note |
| `'(' was never closed`, or a formula that fails to parse | the same comma, inside a formula |
| A value that reads as a mapping | an unquoted text starting with `{{` or `{` |
| `exponent too large` | a power above 64 in a formula. Split it: `((1 - p) ** (shards / 2)) ** 2` for 100 shards |
| A cue or a part that won't resolve | a part named `all`, which a cue reads as the whole figure. Never use `all` as an id |
