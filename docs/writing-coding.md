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

A question's code and tests are never rewritten to fit a picture. Pick the example the picture needs from the tests, or add a small example test (with its expected output from running the solutions, never typed).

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

## The pictures

Each picture is a figure of the format, drawn by the board's own engine at build time, so the page, both apps and Learn's board show the same thing. Give every picture `look: sketch`.

- **The question picture** (`id: question`) shows an example's input, bound to a test: `data: {test: example-1}` and `{{in.nums}}`. It shows the input and what is asked, never the technique. One group, role `example`. A scene (`figures`, `rows`) puts the list beside the target, or a grid beside its legend.
- **A run picture** shows one approach running on one small example. `data: {test: example-1, run: {solution: one-pass-lookup, steps: loop, loop: 0}}` names the approach and the test; the build records the run, and the reader steps through it: Start, then one step per loop pass (`steps: loop`), per call (`steps: call`, for recursion), or per write to a variable (`steps: change, watch: [dp]`, for a table filling). Every value comes from the run with `{{run.name}}`: nothing is typed.
- **Marks** make each step readable. A `pointer` at `"nums.{{run.i}}"` with the variable's name; a `highlight` at `["$wrote"]` for what this step changed, and at `["$read"]` (tone `muted`) for what it looked at; a `bracket` from `"s.{{run.left}}"` to `"s.{{run.right}}"` for a window; a `cross` on what was ruled out; an `arrow` from a cell to the cell it was computed from; `keep: true` to leave a trace of earlier steps. A `callout` with run values says what the step decided ("need {{run.need}}"), with `when` so it only shows when it holds.
- **What to draw for each kind:** a list or a string as a row with pointers; a hash map as a row of `key → value` entries (`label: "{{.$key}} → {{.}}"`); a 2D table or grid as a `grid` (`style: matrix`); a tree as a `tree` from the parameter; a linked list as a row of style `linked`; a stack as a row of style `stack`; recursion as the calls so far (`{{run.$calls}}`, the `calls` alias), one step per call; a graph as a `network` with the visited nodes highlighted.
- **A wrong idea** may get its own run picture, on the test it fails: the reader watches it go wrong.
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

## Checks

`jobs/local/local.sh check <id>` runs the question's own checks, the figures (schema, every value bound, every placed id known), records every run and shows every picture on a live board. The checks can't tell whether a step teaches the right thing: that is what "Look at every step" is for.
