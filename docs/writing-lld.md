# Writing a low-level design (LLD) question

Read [writing-stories.md](writing-stories.md) first. This page adds what is particular to LLD, which the app calls Build.

**The example:** `catalog/questions/system-design/lld/lld-elevator-system/`. **Your folder:** `catalog/questions/system-design/lld/<id>/`. What each blueprint file holds is in [catalog-format.md](catalog-format.md), "Build questions".

## Where is your question now?

| Its folder has | Keep | Write |
|---|---|---|
| Nothing yet |  | The blueprint, then every file from row 1 of the shared page's table |
| Only `question.yaml` and `statement.md` | The id and the title. The statement too, if it passes the check | The blueprint, then every other file, from row 2 on |
| The blueprint, with `chapter.html` and `dossier.yaml` (the old solution) | `question.yaml`, `statement.md`, `build.yaml`, `solutions/` and `tests/`. People may have work saved against these, so change them only to fix a mistake | Every other file, from row 2 on, with a new `figures.yaml`. Then delete the two old files |
| `outline.yaml` and `solution.md`, but not all of `lesson.yaml`, `interview.yaml` and `practice.yaml` | The story as it is | The missing ones, from the outline, from row 7 of the shared page's table on |
| All of them | Everything | Nothing. Run `jobs/local/local.sh check <id>` and read it once. Change only what is wrong, and keep every file in step with the change |

The blueprint is `build.yaml`, `solutions/` and `tests/`: "First, the blueprint", below.

## What this kind does

- **Usual way in:** grow by requirement. Open on the plainest class that works, and let a requirement the reader can feel bring the next one.
- **The growing map** is the class diagram, the figure `classes`, a class at a time.
- **Code is shown where its class is finished,** from a reference that runs. Nothing is retyped.
- **Few numbers.** Most LLD questions need no `numbers.yaml` at all.

## First, the blueprint

These come before the outline, because everything after is checked against the code. You need a Java JDK on your machine. The difficulty is `easy`, `medium` or `hard`, never `expert`.

1. **`build.yaml`:** formats, summary, scenario, signature, requirements, stages, twists, `design.overview`, hints, and how outputs are compared. The example and the schema show every key. Pick only the formats that suit the problem. It holds no `figures`.
2. **The reference, twice,** in `solutions/python/` and `solutions/java/`, as real projects split into files the way a strong candidate would. The same classes, fields and methods in both, with Python in snake case.
3. **The tests,** `tests/<stage>/examples.json` and `hidden.json`, every `expected` left `null`. Then `python jobs/verify/lld_build.py <id> --fill`, which fills them from Python once Java agrees. Never type an expected value. Every hidden test has a `covers` label, and each stage's include `typical` and `trap`.
4. **`python jobs/verify/lld_build.py <id>`** until it passes; it asks for the story's files once there is an `outline.yaml`. A later stage only adds. Time, ties and bad input are arguments and rules, never chance.

## The story

- **A step adds a class or a rule.** A step that finishes one of `build.yaml`'s stages, or is part of one, names it with `stage:`. The stages keep the blueprint's order, and each has a step.
- **Trace one case by hand before the code says it.** Follow the running example through the rule in a small table or drawing, a row a call. Run the reference for every traced value; never work one out in your head.
- **Show only the lines the step is about.** `{{code: Car.order}}` puts in a method from the reference, `{{code: Car}}` the whole class, in the reader's own language. Name a method the Java way; the build finds its Python twin. For code the reference doesn't hold, write a `java` block and a `python` block straight after it.
- **A twist says what changes and what doesn't.** One that becomes a stage is a step with `twist:` and `stage:`. Any other is a `go_deeper` section with `twist:`. Every twist has one or the other.
- **Two callers at once** is a deep dive whenever state is shared: draw the two calls that go wrong, then the one lock or rule that stops it. If the reference has no lock, say plainly why the tested code leaves it out.
- **The other formats get a deep dive.** `formats: [machine-coding]` on a `go_deeper` entry shows it in that format only. It says what to build first and what to leave. A line `{{timeplan}}` in it draws the time plan from the stages' minutes.

## The class map

`classes` is a `network` of style `classes` with `look: sketch`. Compare it with the reference yourself, line by line: in a story no check does.

- **A box per class that teaches.** `label` is its Java name. `layer` sets its place, so ownership reads one way. `kind` says its job: `interface`, or `front` (what the tests call), `logic`, `data`, `rule` (can be swapped).
- **A `note` on every class,** two to four plain words: "keeps the marks", "says who won".
- **Members** go in compartments titled exactly `fields` and `methods`, one `text` a line, short, quoted when they hold a colon or a comma. Write every field the code has.
- **Relations** are edges with a `kind`: `owns`, `uses`, `implements`, `holds` or `knows`, and `many: '*'` where one holds many.
- **A group per step,** named after it, with `role: answer` and the `stage:` that brings it.
- **Beside the page the map shows no members,** so a step that adds only members would change nothing there. Write that class's note as `{{given.car_note}}`, and let each step's group give it new words (`given: {car_note: up, down or idle}`).
- Put `{{figure: map}}`, the whole diagram with its members, in the final design.

Don't write a figure that ends in `-map`: the build makes those.

## The interview and practice

- `entities` lists each class with its one job.
- A probe says the `stage` it waits for, or the `twist` it asks about.
- A wrong road also has the `case` that breaks it, and what to `ask` so the candidate finds it.
- The rubric's rows are modelling, extensibility, correctness, codeQuality, testing and communication.
- A checkpoint's hints are the interviewer's ladder too, except a checkpoint of a twist's step. The hints of a Practice room stay in `build.yaml`.

## A question about threads

A blocking queue, a thread pool, a concurrent map, a cache with a time to live, a job scheduler, a durable writer: the runner calls the thin class from one thread, one call at a time, and a test must have one right answer. So threads become data, and the format stays as it is.

1. **A thread is an argument.** A call that a thread makes names it (`put("p1", 7)`), so a test is a script of who does what, in order. That script is the interleaving the test is about.
2. **A wait is state, not a block.** A call that would block returns at once and says so (`"waiting"`), and the class keeps that thread in a waiting list. A later call that frees room or brings an item wakes waiters in an order a requirement states (first come, first served), and its answer, or a method like `woken()`, says who. Nothing in the reference ever blocks, sleeps or starts a thread.
3. **Time is an argument too.** Timeouts, a time to live and due times come in as whole numbers on the calls, or through an `advance(now)` method, never from a clock.
4. **A race is two calls that overlap, written as halves.** Where the lesson is a race (two threads load the same missing key), split the operation into the steps a thread takes (`begin_load` and `finish_load`) so a test can put another thread's call in between. The answer shows the lost update, or that the design prevents it.
5. **An invariant method checks what must always hold** (every item out once, in order; no key half-written), and the tests call it after each step that could break it.
6. **Locks that never wait stay real.** A lock taken and released inside one call can't block a single thread, so the reference keeps the real locks there (`ReentrantLock`, `threading.Lock`), and the diagram shows them. A deep dive then shows where they sit, and the real blocking version (a condition variable, `wait` and `notify`) in a `java` and a `python` block, as code to read; the reference's waiting list is the same logic made visible.
7. **Formats.** Classic and machine coding suit them all. Offer implementation only when each stage adds behaviour a test can see.

## What the check adds

It refuses a stage or a twist nobody answers, a class or a method the reference lacks, a `java` block with no `python` twin, an entity that is no Java class, a joined name (`PriceBook`) found neither in the reference nor on the page, and a hint that names a later stage's or a twist's held-back word.

## What senior readers caught

- **"Only one class changes", "just add a class".** Try the new rule in the reference. Often the interface doesn't pass it what it needs: a rule that gets a size can't tell a motorcycle from a small car. Or the list of rules has to change too, in a different file in each language.
- **A lock that doesn't cover every read,** or that a second method takes again and waits for ever.
- **"Nothing is lost in a restart"** when everything is in memory. Say what a database version saves, every list of it.
- **"The order of the two rules doesn't matter."** Work one case through both ways.
- **Money in floating point,** with no word on why whole cents, or on where the last cent goes.
- **A question the interviewer always asks, unanswered:** the ninth mark, a bus that needs several spots, two tills changing one price.
- **Advice for the coding round that edits an existing rule** where a new class beside it is the point.
- **Counting slips in a traced game or day:** who moved, which turn it is. Run it.
