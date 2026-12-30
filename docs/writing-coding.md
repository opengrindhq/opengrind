# Writing a coding (DSA) question

Read [writing-stories.md](writing-stories.md), "Words", first: it says how every explanation reads. This page adds what a coding question needs.

**The example:** `catalog/questions/dsa/two-sum/`. **Your folder:** `catalog/questions/dsa/<id>/`.

A DSA question is short to explain and easy to get wrong on the page: the idea lives in what one loop pass, one call or one table cell does, and words alone make the reader run the code in their head. So a coding solution is told on pictures that step: the code really runs on a small example, and the reader steps through what each pass did, in the same hand-drawn look as the design stories. Learn's board shows the same pictures, step by step, with Sam talking over them.

## Where is your question now?

Find the row that matches the question's folder, and do what it says.

| What the folder has | What to do |
|---|---|
| Only the question: `question.yaml`, `statement.md`, tests, solutions and wrong ideas, no `editorial.md`, `learn.md` or `interview.yaml` | Write everything below |
| An older solution: `editorial.md`, `learn.md` and `interview.yaml` but no `figures.yaml` in the figure format | Keep the question, the tests, the solutions' code and the wrong ideas. Write `figures.yaml`, then rewrite `editorial.md`, `learn.md` and `interview.yaml` on those pictures |
| A new solution: `figures.yaml` in the figure format, placed in `editorial.md`, but no `learn.md` or `interview.yaml` | Write `learn.md` and `interview.yaml` on the same pictures |
| Everything above | Run the checks (`jobs/local/local.sh check <id>`) and read it once as a learner |

A question's tests are never rewritten to fit a picture, and neither is what its code does. When a one-line expression hides the steps a picture must show, the solution may be written out as a plain loop, if it gives the same results at the same cost, passes every test and reads as easily. Otherwise pick the example the picture needs from the tests, or add a small example test (with its expected output from running the solutions, never typed).

## The files

| File | What it holds |
|---|---|
| `statement.md` | The question. A question picture is placed on a line of its own, `<figure data-figure="question"></figure>`, where the reader should look at it |
| `figures.yaml` | Every picture, in the figure format (`format: 1`, the file a design question keeps). The question picture, and a picture for each idea worth seeing run |
| `solutions/editorial.md` | The explanation, one `##` part for each approach in `solutions.yaml`'s order, each placing its pictures as `<figure data-figure="id"></figure>` lines |
| `learn.md` | Sam's lesson plan: its headings are checked (Pattern, Key insight, Questions that lead there, Traps, Prerequisites) |
| `interview.yaml` | Clarifications, follow-ups, the rubric and the interviewer's notes |

Every approach in `solutions.yaml` has code in all four languages (python, cpp, java, javascript); the check fails otherwise.

Say where a picture is in words ("the picture below walks the first example"); a DSA text never writes `{{fig:id}}`.

## The statement

The statement is rewritten with the explanation. It must be correct, plain and no longer than the task needs.

- **True to the tests and the signature.** Check every claim against `question.yaml` (signature, constraints) and the tests' inputs. Integers that can be negative are integers, not whole numbers. Say whether values repeat, whether an input can be empty, what to return when there is no answer, and any tie the tests decide.
- **Plain.** Short sentences and everyday words, as in [writing-stories.md](writing-stories.md), "Words". A story frame only where it makes the rule easier to picture, never where it hides the task. No word chosen to sound hard.
- **Short.** One sentence per rule; nothing repeated; no background the task doesn't use.
- **The task stays the task.** Never change what is asked, the tests or the expected outputs. Where the statement and the tests disagree, the tests win: fix the words.

## The pictures

Each picture is a figure of the format, drawn by the board's own engine at build time, so the page, both apps and Learn's board show the same thing. Give every picture `look: sketch`.

- **The question picture** (`id: question`) shows an example's input, bound to a test: `data: {test: example-1}` and `{{in.nums}}`. It shows the input and what is asked, never the technique. One group, role `example`, or `setup` when it can only be drawn from a run. A scene (`figures`, `rows`) puts the list beside the target, or a grid beside its legend.
- **A run picture** shows one approach running on one small example. `data: {test: example-1, run: {solution: one-pass-lookup, steps: loop, loop: 0}}` names the approach and the test; the build records the run, and the reader steps through it: Start, then one step per loop pass (`steps: loop`), per call (`steps: call`, for recursion), or per write to a variable (`steps: change, watch: [dp]`, for a table filling). Every value comes from the run with `{{run.name}}`: nothing is typed. Its group has role `answer`, never `example`: it shows the solution at work, and an interview offers every example.
- **Marks** make each step readable. A `pointer` at `"nums.{{run.i}}"` with the variable's name; a `highlight` at `["$wrote"]` for what this step changed, and at `["$read"]` (tone `muted`) for what it looked at; a `bracket` from `"s.{{run.left}}"` to `"s.{{run.right}}"` for a window; a `cross` on what was ruled out; an `arrow` from a cell to the cell it was computed from; `keep: true` to leave a trace of earlier steps. A `callout` with run values says what the step decided ("need {{run.need}}"), with `when` so it only shows when it holds.
- **What to draw for each kind:** a list or a string as a row with pointers; a hash map as a row of `key → value` entries (`label: "{{.$key}} → {{.}}"`); a 2D table or grid as a `grid` (`style: matrix`); a tree as a `tree` from the parameter; a linked list as a row of style `linked`; a stack as a row of style `stack`; recursion as the calls so far (`{{run.$calls}}`, the `calls` alias), one step per call; a graph as a `network` with the visited nodes highlighted.
- **A wrong idea** may get its own run picture, on the test it fails: the reader watches it go wrong.
- **A class question** (a series of calls, like a trie or a running median) runs one whole test: the constructor and every call it makes. `steps: call` with no `fn` gives one step per call the test makes. The object is `{{run.self.<field>}}`, as the Python solution names it. `{{run.$calls}}` lists the calls so far, each with `.$call` (its text) and `.$out` (what it returned), and the call just made is `{{run.$call}}` and `{{run.$out}}`. At a call step a helper's variables are gone, since its call has ended: to show them, step the helper with `fn`. Write the four languages with the same field names, so the pictures read every one.
- **Size.** An example of 4 to 8 items and a run of 3 to 12 steps. A run longer than that, or a picture that won't fit 680 wide, needs a smaller example.

`formats/examples/figures/` has run pictures to copy: `run-view-two-sum.json`, `edit-distance.json`, `daily-temperatures.json`, `islands.json`, `level-order.json`.

## How the explanation reads

The rules of "How an explanation reads" hold; for a coding question they come to this:

1. **Open on what's hard,** in a sentence, from the question: "Every number has a partner, but you don't know where it is."
2. **The brute force first,** short, with its cost in plain words, and what makes it slow.
3. **The insight,** one sentence, said as the reason the better approach works. Then its picture, stepped on the example. The text says what to watch for ("watch the table: the answer appears the moment 1 finds 8 in it").
4. **Why it's correct,** in two or three sentences, and the trap that breaks a near-miss, on the test that catches it.
5. **The cost,** time and space, with where each comes from.

Short sentences, about 14 words on average and none over 30. One idea per paragraph. Name a technique by the name people search for, once you have shown why it works. No outside site or book named. An editorial is usually 300 to 700 words; a picture replaces a paragraph of trace, never adds to one.

## Learn and Interview

`learn.md` follows the same story: the questions that lead there are the steps of the editorial, and each trap names its test. Name the pictures Sam should put up by id in the lesson's questions ("show lookup, then step through it"). `interview.yaml` keeps its shape; its follow-ups are the pushes an interviewer makes after the expected answer.

**Give nothing away early.** A follow-up, a probe, an example's `explain` and the question picture's alt text never say a `neverReveal` phrase or name a technique, even an everyday word for what is drawn: say grid or rows, marker and pile, not table, pointer and stack.

## Make every step teach

A run picture is the explanation, not a trace of it. A reader who steps through it, without the text, should be able to say what the approach does and why it is right. Design each one for its own question; these rules hold for all of them:

1. **Draw the thing being worked out, with its sum.** Not only the variables: the water between two walls, the window over the string, the reach along the jumps, the island being flooded, the cell of the table and the cells it came from. Name every quantity the picture shows in the code (`width`, `level`, `water`), so the picture reads it: a placeholder holds no sum.
2. **Say each step in a sentence.** `say` writes one under the picture at each step: what this step did and why it was allowed, with the run's numbers ("Walls 0 and 4 hold 4 wide × 3 high = 12. Wall 0 is shorter: any partner closer in is narrower, still 3 high at most, so none beats 12. Drop wall 0 and its row of pairs."). Give `start` too. An entry with `when` covers one case; the last, without, covers the rest. Two or three short sentences, never a restatement of the picture.
3. **What is ruled out stays ruled out.** A `cross` or `highlight` with `keep: true`, so the shrinking range is there to see at every step.
4. **When the trick is skipping work, show the work skipped.** Two pointers, binary search, greedy and pruning are right because of what they never look at. Draw the whole space beside the walk and strike out what each step rules out: Container's grid of every pair, a sorted list's halves, a choice tree's cut branches. The brute force's picture fills the same space, so the two can be compared.
5. **The variables card only when a variable is the point.** Most of what a card held is better as a sentence or a mark on the picture itself.
6. **One idea per picture.** The key insight, then the walk. A picture that has to be explained by the text around it is the wrong picture.
7. **Every line of a tree names the choice that made it.** A tree of calls labels each line with what the caller chose (`from.edge: "−{{.$by.coin}}"`: `$by` is the caller's variables when it made the call), not only each node with its arguments. A node with nothing under it because its answer was already worked out says so: give it a tone of its own and a sentence naming where that answer came from.

The format pieces for these: `say` (`formats/figure.json` steps.say); a highlight at `x={{was.left}}..{{was.right}}` and `y={{given.ground}}..{{run.level}}` together, for water up to a level; a run of cells in a grid's row, `{{was.left}}/{{was.left}}+1..{{was.right}}-1`, or column, for a run the step rules out. `container-with-most-water` uses all three.

## Look at every step

A run picture can pass every check and still teach the wrong thing. Before you call a question done, draw every picture at every step and read each step against the code:

```
python3 jobs/build/build.py /tmp/q --ids=<id>
node mac/board/tools/sheets.mjs /tmp/q/q/<id>.json /tmp/sheets
```

It writes one sheet per picture, every step side by side. For each step, ask:

- **Is every pointer on the item this step works on?** Say the cell out loud, then find it in the code's variables at that moment.
- **Do the marks read this pass's values?** A loop that moves its cursor at the end of a pass shows the next item when the step ends. Read the pass's own values with `{{was.name}}`, or step by `change` on what the pass computes.
- **Is every step a real step?** Stepping by `change` on a variable the code sets before its loop (`best = 0`) makes that first write a step of its own. Step by the loop then, with `was` for what the pass measured.
- **Does the last step show the answer?** If the code returns positions, mark them, as Two Sum marks the partner it finds.
- **Does a callout sit on the cell it talks about, and say something no pointer already says?** A callout beside the wrong cell reads as being about that cell.
- **For SQL, does a table drawn under a table's name use that table's own column names?** The check fails otherwise.
- **Does the sentence say why, not only what?** And is it true at this step: read its numbers against the picture.
- **In a tree, does every line say what was chosen, and does every node without children say why it has none?**

Then **give only the sheets to a first reader**, a cheap model that has not seen the text or the code:

```
claude -p "Read every PNG in /tmp/sheets. They step through one approach to a coding question. Without guessing from the question's name: what does the approach do at each step, and why does it never miss the answer? Then list any step you couldn't follow." --model haiku --allowedTools Read
```

Put the prompt first: `--allowedTools` takes every word after it as a tool name. Copy the sheets in as `01.png`, `02.png` and so on first, so their file names don't give the question away.

It must name the trick and why it is safe, in its own words. If it can't, or a step confuses it, redo the picture, not the text, and ask again.

## Writing it with agents

`jobs/local/local.sh write dsa <id>...` runs the whole pipeline below on your Claude plan, in your checkout: one writer per question, in one session, then readers that never saw the writer's notes. Each stage saves its output, so a run cut off by a usage limit resumes when you run the same command again. It commits nothing: look at the sheets it names yourself, then open the pull request.

| | Stage | Model | What it does |
|---|---|---|---|
| 1 | The writer | Opus, high effort | Follows "The writer's steps" below. Sonnet fell short of the bar on harder questions, so it doesn't write coding questions |
| 2 | First reader | Haiku | Sees only the renamed sheets, as "Look at every step" says. A miss goes back to the writer's session, which redraws the picture |
| 3 | Step reviewer | Sonnet, medium effort | Reads every sheet against the code with the questions of "Look at every step", and the statement against the tests, and lists each step that's wrong. The writer's session fixes them |
| 4 | First reader again | Haiku | On the fixed sheets |
| 5 | Checks | a script | `jobs/local/local.sh check <id>`; a failure goes back to the writer's session once |

The fixes go back to the writer's own session: it already knows the question, so a fix costs a fraction of a fresh reader. A question isn't done until both readers pass it and you have looked at every sheet.

### The writer's steps

One session writes the whole question: pictures, editorial, lesson, interview, code in four languages, the statement, and its own step check. Touch only the question's folder.

**Read, in this order, and nothing else.** Every page you read is paid for again on every later turn.

1. This page, all of it. "Make every step teach" and "Look at every step" are the bar.
2. [writing-stories.md](writing-stories.md), "Words" only.
3. `catalog/questions/dsa/container-with-most-water/`: `figures.yaml`, `solutions/editorial.md`, `learn.md`, `interview.yaml` and one solution file. Then one more finished question whose shape is nearest yours: `coin-change` for a table or a tree of calls, `two-sum` for a lookup, or the nearest by technique.
4. `formats/figure.json`, only the parts you use (`say`, marks, `keep`, `when`, cell runs).
5. The question's own files. Find its row in "Where is your question now?". An older editorial or lesson is read for facts only (the approaches, the traps, the follow-ups), never for its order or wording.

Look up `docs/catalog-format.md` or `docs/figures.md` one section at a time, only when a check names something.

**Write.**

1. Decide, before any file, what a learner must see to get this question: the quantity worked out and where it comes from, why each step is allowed, what is ruled out or reused. One sentence each.
2. `figures.yaml`: the question picture, then a run picture for each idea worth watching, designed for this question. `say` on every run picture, `start` too. What is ruled out stays with `keep: true`. Draw every case the code meets, including the ones it rules out (an amount no coin mix can pay, a cell already visited), and let each step's sentence give the sum it computes ("1 + this coin = 2"), with values from the run. Every run picture is a recorded run; only the question picture is a still. Never type a value the run gives, and never tie a sentence to a step number. One example across all of an approach's pictures. A tree of calls names each line's choice (`from.edge` with `$by`) and marks reused answers.
3. Every approach in `solutions.yaml` in python, cpp, java and javascript, with the same variable names, naming every quantity a picture shows. Never change the logic or the tests.
4. `solutions/editorial.md`: one `##` part per approach, in `solutions.yaml`'s order, each placing its pictures. 300 to 700 words; a picture replaces a paragraph of trace.
5. `learn.md` and `interview.yaml` on the same steps and pictures, now, while the story is fresh.
6. `statement.md`, by "The statement".

**Check it yourself** before anyone else does: draw the sheets and read every step against every question of "Look at every step", fixing and redrawing until each is right. Then `jobs/local/local.sh check <id>`. A C++ compile failure that also fails on `main` is the machine: say so.

**Report** in under 200 words: each picture and what it teaches, the steps per run, what the statement lost or gained, anything the engine couldn't draw, anything you were unsure of.

**Stop and say what's missing** when the engine can't draw what the question needs; never fake it. One the engine can't draw yet: a heap drawn as a tree from its array. Don't name a mark, picture or group with a word `formats/pronunciation.json` lists: the pre-push check refuses it.

## Checks

`jobs/local/local.sh check <id>` runs the question's own checks, the figures (schema, every value bound, every placed id known), records every run and shows every picture on a live board. The checks can't tell whether a step teaches the right thing: that is what "Make every step teach" and "Look at every step" are for.
