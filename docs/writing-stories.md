# Writing a question as a story

How to write a design question from nothing to a pull request: its solution, Sam's lesson, the interview and practice, together. Read this page, then the short page for your kind:

- [System design (HLD)](writing-hld.md)
- [Low-level design (LLD, the app's Build)](writing-lld.md)
- [ML design](writing-ml.md)
- [GenAI design](writing-genai.md)
- [AI infrastructure](writing-aiinfra.md)
- [Coding (DSA)](writing-coding.md)

Keep two more open while you write: [catalog-format.md](catalog-format.md), "System design questions", for what each file holds, and [figures.md](figures.md) for how to write a picture. The voice rules here ("Words") hold for every explanation of every kind, coding and SQL included.

**Write all the files in one go.** The solution, the lesson, the interview and practice tell the same steps with the same numbers and pictures. Written together they agree; written later, someone has to learn the story again. The check refuses a story that lacks one.

## Start here

1. `jobs/local/local.sh setup`, once, and `npm ci` in `mac/board`.
2. Read your kind's example in full, every file. It shows the shape of the files and the voice. Your question needs its own story and its own pictures: don't copy the example's order of steps.
3. Look in your question's folder and find its row in your kind's guide, "Where is your question now?". It says what to keep and what to write. An older form is read for facts only: the task, the scale, what is asked. Never follow its order.

## The files, in the order to write them

| | File | What you do | Before you go on |
|---|---|---|---|
| 1 | `question.yaml`, `statement.md` | The task in a few plain sentences, 25 to 220 words. `question.yaml` also has a one-line `task` and `technique` | |
| 2 | `outline.yaml` | The story's spine: the steps, and why each comes ("The outline", below). The example shows every key it needs | Someone else reads it. Fixing a story here is cheap; after 3,000 words it isn't |
| 3 | `numbers.yaml` | The values given, and the sums worked out from them | Every number is there because a decision turns on it |
| 4 | `figures.yaml` | Every picture, the growing map first | |
| 5 | `terms.yaml` | Each term's standard name, plain meaning and the step that teaches it | |
| 6 | `solution.md` | The pages people read | The check names nothing but the three files still to come. Then `jobs/local/local.sh look <id> <new folder>`, and look at every picture |
| 7 | `lesson.yaml`, `interview.yaml`, `practice.yaml` | The same steps, shaped for speech, for an interview and for hints ("The three rooms", below) | `jobs/local/local.sh check <id>` passes |
| 8 | all | `jobs/local/local.sh readability <id>`, then rewrite the lines it lists that you agree with | |
| 9 | all | Two readers, then fix what they find ("Review", below) | The check passes again |

An LLD question has its blueprint, reference code and tests before all of these.

While you write, `python jobs/verify/system_design.py <id>` (HLD, ML) or `python jobs/verify/lld_build.py <id>` (LLD) is the quick check. Use the project's Python, `.venv/bin/python`.

## The outline

There is no template for the middle of an explanation. Each question gets the story that makes it click. Write the outline from the question alone. It answers five things, and its schema (`catalog/schema/system-design-outline.schema.json`) lists the rest:

1. What's hard about this question, in a sentence or two.
2. The way in (below), and why it suits this question.
3. The running example: one concrete thing followed through the whole story, with the few values it uses. One viewer and one video, or two buyers and one seat.
4. The steps: for each, the reason to move, the idea, what it costs, and what it leaves open.
5. The pictures, each with its kind and the step that shows it.

**A step** has one reason to move, one idea that answers it, one picture of that idea, what the idea costs, and what it leaves open, which leads to the next step. The reason is a number that breaks the last design, an example that fails, or a requirement not met yet. 8 to 11 steps is usual. A step that carries two ideas is split.

**Whoever reads the outline asks:** does each step have a reason you can see? Is there one idea per step? Could a newcomer follow the first step? Would another way in click faster? Is every number the reason for something?

**Ways in.** Pick one main way in, and mix in others where they help.

| Way in | How it moves | Suits questions like |
|---|---|---|
| Grow by requirement | The simplest design for each thing users do, one at a time | a news feed, file sync, most LLD questions |
| Grow by pressure | Start naive, let each number break it, and fix one bottleneck at a time | top K, ad clicks, metrics, a web crawler, most ML questions |
| Follow one thing through | Trace one message, ride or file from start to end, adding a part wherever it gets stuck | chat, ride hailing, video upload |
| One hard idea, slowly | Build one concept with small pictures before any system | consistent hashing, collaborative editing, geo search |
| Compare on one input | Run each candidate on the same tiny input, side by side | a rate limiter, an ID generator, feed fan-out |
| Break every step | Walk the happy path, then crash, retry and duplicate each step, and fix it | payments, a job scheduler, notifications |
| Two people, one thing | Start from a conflict, such as two buyers clicking seat 12A, then build up locks and queues | ticket booking, auctions, flash sales |
| Background first | A short primer on the domain before any design | video streaming, stock trading |

**Moves inside a step:** the number that breaks the last design; a tiny worked example; options side by side, each with a one-line verdict; a cost split into parts, then each part cut down; a numbered flow; the wrong answer people give, shown failing; real SQL or an API call where it makes the idea concrete; a "know first" box for a concept the step leans on.

**What every story keeps,** so a reader never feels lost: it opens with the question and one picture of it. It says what we're building, and what we're not, before designing. The core ends with the final design in one picture. Optional deep dives come after the core, never inside it. "In the interview" says how to spend the time. A recap asks one question for each step.

## Numbers

Every number is computed from stated assumptions, never typed. What matters for the reader is how few they see. A number appears only if it changes a decision: if taking it out changes nothing, it goes. At most two in a paragraph. A question about correctness may need none.

When a choice turns on a sum, work it through in plain words ("each photo is compared with every product, so..."). Give every sum a `how`, and put `{{all-numbers}}` at the end of the numbers section: a reader who wants the rest can open them.

Write units as words ("views a second"), and never write a unit after a placeholder: `{{id}}` brings its own.

## Pictures

A picture for every idea, about one every 150 to 250 words of the core. Prefer one drawn by hand (`look: sketch`). Keep a clean chart for sizes and rates. A stiff table or a row of boxes is the last choice, when nothing else says it better.

- One idea per picture, built in stages, each stage adding one thing.
- Real values from the running example, never `x` and `y`.
- The title names what's shown, never the conclusion: "Two counters, split at random", not "A random split loses C". At most 60 characters.
- Number the arrows of any flow, and give each number a line in the text. At most five columns.
- The question has one growing map. It has a stage for each step, named after the step. The reader shows it beside every page with the new part lit, so don't place it yourself.
- Short labels: two or three words on a box, four on its note, so nothing wraps or is cut.

**Look at every one.** `jobs/local/local.sh look <id> <a new folder>` draws the pages and puts every picture on them on sheets. (A picture only the lesson or the interview shows isn't there: keep those few, and simple.) Look for words on a line, an arrow through a label, text outside its box, tiny text, a large empty area, and raw `{{...}}`. A picture that passes every check can have all of these.

## Words

A good teacher at a whiteboard. A reader who is new to the subject follows it on the first read.

- **Start where a newcomer can follow:** the simplest design that works, or the smallest example. Show the count going wrong before naming the rule.
- **Say what goes wrong in a step's first two sentences.** Tell each decision once, not again in the final design and the recap.
- **Sentences** of about 14 words, none over 30. One clause where you can. "We" for the design, "you" for the reader. Paragraphs of at most four sentences.
- **One idea per paragraph, and one new term per step.** Edge cases go to deep dives.
- **Use the standard name,** the one said in interviews, with a plain meaning the first time: "a Count-Min Sketch, a small grid of counters that can only overcount". One name per thing, in every file. No invented jargon, and no noun stacks such as "the minute top-list candidate merge stage".
- **Gloss everyday engineering words the first time,** in the pages and in the lesson: load balancer, cache, shard, queue, replica, key (and which key), window. A few words each. First-time readers got lost on exactly these in every question.
- **A product is an example only:** "a log, such as Kafka". The design never depends on one. Never name or link another website, book or course.
- **Names in the running example** are capitalised, and introduced before they are used.
- **Cut what makes text sound machine-written:** "It's worth noting", "In summary", "Let's dive in"; robust, seamless, crucial, leverage, delve, powerful; "not just X, but Y"; lists of three for rhythm; questions asked only to be answered; a bold label on every bullet; em dashes; hedges where we know the number.

An opening that asks the reader to hold too much at once:

> Counting one item is easy, and ranking a few million players is a sorted list. This question is neither. The stream holds billions of different items a day, so no machine can keep an exact count of every one for every window, and yet the people reading the dashboard want the right items at the top, with counts they can trust, a few seconds after each minute ends.

The same opening, rewritten:

> A video app has a trending page. It shows the 100 most-watched videos of the last hour, and it changes every minute. Behind it, 2 million views arrive every second.

Length: 4,500 to 6,500 words of `solution.md`. Reviews keep adding detail; put it in Go deeper, not in the core.

## solution.md

Its headings are fixed, in this order: `## The question {#question}`, `## What we're building {#scope}`, `## The numbers that matter {#numbers}` (only when the outline lists `numbers_that_matter`), then `## Step N: <the outline's title> {#<step id>}` for each step, `## The final design {#final}`, `## In the interview {#interview}`, `## Recap {#recap}`, and `## Go deeper {#go-deeper}` with a `### <title> {#<id>}` for each deep dive.

| Write | What the build puts there |
|---|---|
| `{{peak_events}}` | the number in words, with its unit |
| `{{fig:merge}}` | "Figure 4", the number of that figure's placement |
| a line `{{figure: merge}}` | the figure, drawn, numbered, with its caption |
| a line `{{figure: merge@random}}`, `{{figure: map@heap}}` | the figure as it stands at that group; the map at that step's stage |
| `> Think first: <question>` | the step's think-first question, one per step. The rest of the step opens behind it when the reader's switch is on |
| `> Know first: <text>` | a box for a concept the step leans on |
| a line `{{all-numbers}}`, the last of the numbers section | "All the numbers", closed until it is opened |
| a line `{{levels}}`, in the interview section | what mid, senior and staff reach, from `interview.yaml` |
| a line `{{check-yourself}}`, in the recap | one question per step, from the outline's exits |
| `[heaps](pattern:heap)` | a link to a pattern page; no other link |

Also paragraphs, `-` and `1.` lists of one level, pipe tables, fenced code (`sql`, `json` or `text`; LLD also `java` and `python`), `**bold**` for a term's first use, `*italic*` and `` `code` ``. No raw HTML.

## The three rooms

**`lesson.yaml`: Sam teaches.** Every step, in order. Each has a short `frame`, the one `ask` that decides it, the right answer, the wrong answers people give, short spoken `beats` with what goes on the board, and at most one term. No opening overview: the map grows from the first step, and the recap shows it whole.

- A beat is one spoken stretch with one idea. A cost that leads to the next step goes in that step's frame.
- **Script a reply for every idea a learner may offer early.** If they may propose a later step's idea, put it in this step's wrong answers with why it doesn't fit yet. Without one the teacher defers to them, or promises to come back and never does.
- A wrong answer's `breaks` opens with what fails, never with "it works".
- Write down the small practical answers learners ask: who runs this job, where these ids live, what survives a restart.
- Work every number out in a beat before it is used.
- When the pages hold an idea back ("for now, any server may get any view"), the lesson says so too.

**`interview.yaml`: Sam interviews.** The phases in a real interview's order, whatever the way in, 35 to 60 minutes. Each points at the steps a strong answer reaches.

- Every fact Sam may need is written down. A value the good answer depends on goes in that probe's `good`, or Sam invents one.
- A push never names the design it tests, and tests something the pages don't already answer in the same words.
- The opening, the clarifications and the hints never state the flaw the candidate is to find.
- If two candidate ideas both fail, `wrong_roads` or `notes` says so, or Sam may say "either could work".

**`practice.yaml`: checkpoints.** Small cases the learner's own design must survive ("C is third on both counters: does it still come out first?"). 12 to 15 is usual. Each has three hints, from a nudge to the answer, and opens the step that answers it.

**Keep them in sync.** When a fix changes a fact, a number or a picture in `solution.md`, search the three files for it before you finish. The check catches a step, a number, a term or a picture that doesn't match. It can't catch two sentences that disagree.

## What the check refuses

Beyond the schemas:

- a story without its `lesson.yaml`, `interview.yaml` or `practice.yaml`;
- headings that aren't the fixed ones, or steps not the outline's, in its order, with its titles;
- a `{{id}}` that is no number, a given used nowhere, a step that doesn't show a number its outline line lists, and a number's computed text typed by hand (a worked example's own value, a `given` of figures.yaml, may be typed);
- an outline picture never placed, a placement or a picture reference (`shows`, `board`) that names no figure or group, and a figure never shown;
- `{{all-numbers}}` anywhere but the end of the numbers section, or with a sum that has no `how`;
- a term said before the step that teaches it, and a held-back term in the interviewer's spoken lines, a figure's title or caption, or an example or setup group's label;
- a lesson without every step in order, an interview path that misses a step or runs outside 35 to 60 minutes, and a rubric without its track's six rows;
- a figure that doesn't say its look, sketch or clean, or that can't be drawn at the page's width;
- an outside site, and math markup.

## What reviews keep catching

Every question so far passed the check and still had three to six of these. Read your own question against them before anyone else does.

**Claims that say too much.** This is the most common fault.

- Check every "this breaks" against the question's own numbers. If the simpler design still fits, the next idea is a trade: say what it buys.
- "Never", "nothing is lost", "only this class changes", "enough to tell": try to find the case where it's false.
- A bound that holds with some probability says the probability.
- A sample, a test or a count that decides something is big enough to decide it, or the text says it isn't.
- A wrong answer fails for a reason present at that step, never one a later step brings in.

**The data.**

- Data flows the same way through every step. If a later step drops something, name early where it can still be found.
- When a step changes what the data is keyed by, go back over every earlier mechanism.
- The same case has the same values in the prose, the pictures and the three rooms: a time, a count, a name.
- A number typed by hand that the question also computes. Use the placeholder.
- The final flow's example is a normal case, not the one that went wrong earlier.

**Failures.**

- Every degraded path says what the user sees: a stale list, a dropped event. "It fails" is never the end.
- Check-then-act on shared state is one atomic step. Say which.
- A timeout has a value inside the budget. Unbounded state gets a bound.
- What survives a restart is said out loud.
- A problem the story shows also gets its fix. "With that fixed" says nothing if no fix was named.

**Coverage.** The pushes interviewers really ask for this question each have an answer, in a step or a deep dive.

**Pictures.**

- No digits typed in labels, titles or details; values come from the figure's givens.
- Figure, group and part ids are plain words that give nothing away (`one-post`, not `token-bucket`).
- Every stage shows or changes something. A grid's first stage is its header.

## Review

Two readers, neither of them the writer, and without the writer's notes:

1. **A senior engineer** reads for correctness: wrong claims, costs that are off, pictures that mislead, pushes without an answer. They recompute the sums and run the reference code for every traced value.
2. **A newcomer** reads one step at a time, answers its exit question, and marks the first sentence where they got lost.

Both may be models. Give them the files and "What reviews keep catching", and ask for a short list: the file, the problem, the fix, and whether it blocks. Fix the blocking ones, look at every picture you changed, and run the check again.

A practice run of the lesson and the interview (`opengrind simulate`, in [writing-solutions.md](writing-solutions.md), "The checks") is for a new kind of question or a change to the app, not for each question. A beginner who doesn't reach every step isn't a failure of the file.

## Writing it with agents

Most stories are written by coding agents and read by people. This is the run that holds the bar at the lowest cost. Each stage is a fresh session that reads only what the table says, and saves its output to a file, so a run cut off by a usage limit resumes at the stage it stopped in.

| | Stage | Model | Reads | Writes |
|---|---|---|---|---|
| 1 | Outline | Opus, high effort | this page, your kind's page, the example's `outline.yaml`, the question's old files | `outline.yaml` |
| 2 | Outline review | Sonnet | "The outline", your kind's "What senior readers caught", the outline | a short list of fixes, each marked blocking or not |
| 3 | The story | Opus, high effort, one session | this page, your kind's page, the review, the example's folder | every other file, pages first, then the three rooms while the story is fresh; then `check` and `readability` |
| 4 | Two readers | Sonnet for the senior reader; Haiku for the newcomer (Sonnet for LLD and ML) | the files and "What reviews keep catching", never the writer's notes | two short lists, as "Review" asks |
| 5 | Fixes | Opus, high effort | the two lists, "Words" | the blocking fixes; `check` passes again |

Write in the voice from the start: there is no separate pass for it. Don't give a stage more than it needs to read: a long page read by every stage is most of a run's cost. Stop and look when a stage returns nothing, or when stage 5's fixes touch more than a third of the story.

## Landing

1. `jobs/local/local.sh check <id>` passes. Never run it without ids.
2. Open a pull request with the question's folder and nothing else, and link the issue that claimed it ([CONTRIBUTING](../.github/CONTRIBUTING.md)). Say what the story's way in is and why.
3. A merged question reaches the apps with the next publish; a maintainer does that.

## A new kind of question

Every kind moves to stories in the same order the first one did.

1. **Study how the kind is taught.** Read across many open explanations of it, not one: its way in, its length, how often it shows a picture, what it shows first. Put the findings in the pull request, in your own words. Never copy text, pictures or examples.
2. **Decide what's different,** and say why in the pull request: its usual ways in, its growing picture, how its core ends, which files it keeps, its interview's phases, minutes and rubric, and the pictures the engine can't draw yet. A first guess:
   - *GenAI:* one model call that does the task, then grow by what breaks it: grounding, tools, evaluation, safety, cost.
   - *AI infrastructure:* grow by pressure from one accelerator, or break every step of a long job.
   - *Coding:* the brute force, then the insight, each on a tiny input with a traced run. Always include the answer most interviewers expect. It ends on the final code.
   - *SQL:* the tables with a few rows, then the query a clause at a time, each clause's result shown on those rows.
3. **Build alongside one pilot question:** the formats and their checks, the pictures, the reader in both apps, and the rooms. Fix the built JSON's shape first.
4. **Take the pilot through every step on this page,** then practice runs. A maintainer reads it in full before more are written.
5. **Then five more, each a different way in,** so the kind doesn't drift into one template. Write its short page next to the others, and roll out.
