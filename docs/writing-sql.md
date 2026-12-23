# Writing an SQL question

Read [writing-stories.md](writing-stories.md), "Words", first: its voice rules hold here too. This page adds what is particular to SQL: pictures drawn from real rows, and an editorial with one part per approach. [figures.md](figures.md) says how to write a picture.

An SQL question teaches by showing rows. Every picture is a small table, and every row in it comes from running a query on one of the question's datasets, so no value is typed. The question folder is `catalog/questions/sql/<id>/`; what each file holds is in `catalog-format.md`, "SQL questions".

## Where is your question now?

Find the first line that matches your folder, and do what it says. Every SQL question has its statement, schema, datasets, solutions and wrong ideas, which are Practice; most also have an older `learn.md` and `interview.yaml`.

| Your folder has | Keep | Write |
|---|---|---|
| No `figures.yaml` or `editorial.md` (most questions today) | `schema.sql`, the datasets, `solutions/`, `wrong/`; the old `learn.md` and `interview.yaml` as notes only | The outline, `figures.yaml`, `solutions/editorial.md`; then `learn.md`, `interview.yaml` and the hints again, so they follow the editorial's steps |
| `figures.yaml` and `editorial.md`, but `learn.md`, `interview.yaml` or the hints still in the old shape | Those two files | `learn.md`, `interview.yaml` and the hints, from the editorial |
| A common wrong turn with no wrong idea in `solutions.yaml` | Everything | The wrong query in `wrong/` and a hidden dataset it fails, first: the story shows it failing |
| Everything above, written this way | Everything | Run the checks below |

Never change a dataset's rows to suit a picture: the expected tables follow them. Add a hidden dataset instead, with a `covers` label, and run `jobs/verify/sql.py <id>` to fill its expected table.

## The statement

The statement is rewritten with the explanation. It must be correct, plain and no longer than the task needs.

- **True to the tests and the signature.** Check every claim against `schema.sql` and the datasets: column types, which columns can be NULL, whether values repeat, the order the result must have (or that any order passes), and any tie the reference query decides.
- **Plain.** Short sentences and everyday words, as in [writing-stories.md](writing-stories.md), "Words". A story frame only where it makes the rule easier to picture, never where it hides the task. No word chosen to sound hard.
- **Short.** One sentence per rule; nothing repeated; no background the task doesn't use.
- **The task stays the task.** Never change what is asked, the tests or the expected outputs. Where the statement and the tests disagree, the tests win: fix the words.

## The outline

Write it first, in the pull request description, from [writing-stories.md](writing-stories.md). For SQL:

- **What's hard:** usually one decision, such as which table decides the rows, what counts as a tie, or where a NULL goes.
- **The running example:** one dataset with two to five rows a table, holding every case the story needs: the singer with no address and the address with no singer, or two people on the same pay. A hidden dataset often fits; otherwise add one. Use the same dataset in every picture of the main story.
- **The way in:** the tables with their few rows first. Then the query a clause at a time, in the order the database applies them: `FROM` and the joins, `WHERE`, `GROUP BY`, `HAVING`, the window functions, `SELECT`, `DISTINCT`, `ORDER BY`, `LIMIT`. A step for each clause that changes the rows; none for one that doesn't. Where two choices compete (an inner or a left join; `ROW_NUMBER`, `RANK` or `DENSE_RANK`), run each on the same rows side by side.
- **The steps,** each with its reason, the clause, the rows it gives, and what's still wrong.

## figures.yaml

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
        grid: {style: table, columns: [singer_id, full_name], from: {each: "{{given.singers}}", pick: ["[0]", "[1]"]}}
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
- Keep a picture narrow: the reading page and the lesson board are about 480 wide. Two tables side by side need two or three short columns each: drop a column rather than rename one, since a table drawn under a table's name shows that table's own column names (the check fails otherwise). A scene that's too wide stacks its tables, and a join's arrows then run down the side, which reads badly.
- One idea a picture, built in stages: the tables (`setup`), then what the clause does (`answer`). A grid's group with `each: true` shows its rows one at a time on the lesson board, but has one sentence for all of them, so stage by idea, not by row.
- YAML reads a bare `on`, `yes`, `no`, `off` and `null` as something else: write `"on":` as a key, and quote such a word as a value or a heading.
- Figure and group ids are plain words that are not SQL keywords or column names, since the board shows titles, not ids.
- Give every mark an `id`: two marks of the same kind and tone with none are taken for one, and only one is drawn.
- A grid's `tones` that read a placeholder go inside `from`. The board refuses one text in two tones in the same column, so tint a row by a column whose values differ.

## Make every step teach

A picture is the explanation, not an illustration of it. A reader who steps through the pictures alone, without the text, should be able to say what the query does and why it gives the right rows. Design each one for its own question; these hold for all of them:

1. **Draw the result beside what it comes from.** Each clause's output is a table of its own, from a query of its own. A new column (a rank, a count, a share) stands next to the rows it is computed from; a group shows its rows and its total together. A reader should see the sum, not only its answer.
2. **Say each stage in a sentence.** `say: {stages: {<group id>: "..."}}` writes one under the picture while that group is the last one shown: what this clause did and why, with the rows' own values ("Ben Ayala earns 30,000, the fourth amount in Riverside, so Ben is cut."). A value in a sentence comes from a query marked `value: true`, which gives one cell (`cut_name: {value: true, sql: "SELECT ..."}`, then `{{given.cut_name}}`), never typed. Two short sentences at most, never a restatement of the picture. In a scene, the members' group ids.
3. **What a clause throws away stays in view.** The rows `WHERE` drops, the rows an inner join loses, the ranks past the cut: keep them, greyed with a `muted` tone or marked with a `bad` highlight, so the reader sees what went and why. Never just leave them out of the next table.
4. **Show the wrong turn on the rows it gets wrong.** The tempting query (an inner join, `ROW_NUMBER` for ties, a count of the wrong column) runs on the dataset it fails, beside the right one, and the sentence says which row is wrong.
5. **Stage by idea, not by row.** One stage for each thing the reader should notice, each with its sentence. A row at a time only when every row teaches something new.

Then look at every stage and give only the pictures to a first reader:

```
python3 jobs/build/build.py /tmp/q --ids=<id>
node mac/board/tools/sheets.mjs /tmp/q/q/<id>.json /tmp/sheets
claude -p --model haiku --allowedTools Read "Read every PNG in /tmp/sheets. They step through the answer to an SQL question. Without guessing from the question's name: what does the query do at each step, and why does it give exactly the right rows? Then list any step you couldn't follow."
```

It must name the key idea and why it is right, in its own words. If it can't, or a step confuses it, redo the picture, not the text.

## Writing it with agents

`jobs/local/local.sh write sql <id>...` runs the whole pipeline below on your Claude plan, in your checkout: one writer per question, in one session, then a reader that never saw the writer's notes. Each stage saves its output, so a run cut off by a usage limit resumes when you run the same command again. It commits nothing: look at the sheets it names yourself, then open the pull request.

| | Stage | Model | What it does |
|---|---|---|---|
| 1 | The writer | Sonnet, high effort | Follows "The writer's steps" below |
| 2 | First reader | Haiku | Sees only the sheets, renamed `01.png`, `02.png` in the editorial's order so no name gives the answer away. It must name the key idea and why it gives exactly the right rows |
| 3 | Fixes | the writer's own session | Redraws what the reader missed or got wrong |
| 4 | First reader again | Haiku | On the fixed sheets |
| 5 | Checks | a script | `jobs/local/local.sh check <id>`; a failure goes back to the writer's session once |

The fixes go back to the writer's own session: it already knows the question, so a fix costs a fraction of a fresh writer. A question isn't done until the reader passes it and you have read every sheet: is each sentence under its stage, true at that stage, saying why; does each stage change something; does anything overlap.

### The writer's steps

One session writes the pictures, the editorial, the lesson, the interview, the hints and the statement, and checks its own work. Touch only the question's folder.

**Read, in this order, and nothing else.**

1. This page, all of it. "Make every step teach" is the bar.
2. [writing-stories.md](writing-stories.md), "Words" only.
3. The finished question nearest yours: a join (`sql-combine-two-tables`), a group and a rate (`sql-confirmation-rate`), a window (`sql-department-top-three-salaries`) or a recursive query (`sql-all-people-report-to-the-given-manager`). Its `figures.yaml`, `solutions/editorial.md` and `learn.md`.
4. Your folder: `statement.md`, `schema.sql`, `tests/datasets.yaml`, `solutions/`, `wrong/`, and the old `learn.md` and `interview.yaml`, for facts only.

Look up `formats/question-figures.json` or `docs/figures.md` one section at a time, only when a check names something.

**Write.**

1. The outline, as "The outline" says, in a scratch file: it goes in the pull request's description.
2. `figures.yaml`: `tables` queries on the running dataset, each result beside what it comes from, a `say` sentence for every stage with values from `value: true` queries, and what a clause throws away kept in view. The wrong idea runs on the dataset it fails, beside the right result. Fewer, richer pictures, and a rate explained before it is shown.
3. `solutions/editorial.md`, then `learn.md`, `interview.yaml` and the hints, on the editorial's steps.
4. `statement.md`, by "The statement".
5. A case no dataset holds: add one hidden dataset and run `python3 jobs/verify/sql.py <id> --fill`. Never edit a dataset's rows or an expected table by hand.

**Check it yourself:** "The checks" below, and draw the sheets (`python3 jobs/build/build.py /tmp/q --ids=<id>`, then `node mac/board/tools/sheets.mjs /tmp/q/q/<id>.json /tmp/sheets`) and read every one as above. No digits or names typed into sentences, titles or labels: values come from the data. Use the made-up people's names, never he or she.

**Report** in under 200 words: each figure and what it teaches, any dataset added, what the statement lost or gained, anything unsure.

## solutions/editorial.md

The solution people read. The app cuts it at its `##` headings and reads each part with its approach, so it has **one `##` part per approach of `solutions.yaml`, with the approach's name, in the same order**, and the text before the first heading is the lead. Use `###` inside a part.

- **The lead:** the running example's tables, in one picture, and one or two sentences on what makes the question hard.
- **The main approach's part:** the story. Each step a short paragraph and the picture of the rows it gives. Show the common wrong turn failing on the rows, then the fix. End with the whole query in an `sql` block, then `### In the interview` (what to say first, what to test: NULLs, ties, empty groups; how it scales: scans, joins, indexes; a level line for mid and senior) and `### Check yourself` (a question for each step).
- **Each other approach's part:** a short paragraph and its query, and when it beats the main one.

Place a picture with `<figure data-figure="id"></figure>` on its own line, introduced by a sentence. Every figure of `figures.yaml` is placed in `editorial.md` or `statement.md`. Write the words as "How an explanation reads" says: about 14 words a sentence, a picture every 150 to 250 words, no outside site or book named.

## Learn, Interview and Practice

They teach the same steps with the same pictures.

- **`learn.md`** keeps its headings. "Questions that lead there" follows the editorial's steps in order, and names the picture the teacher puts up for each, by id. Every trap is a wrong idea with its hidden dataset.
- **`interview.yaml`:** clarifications for the cases the running example holds, with `volunteer: false` for any that would give the method away; follow-ups for what the interview section raises; the rubric's `testing` is NULLs, ties and empty groups on small tables, and `complexity` is scans, joins and indexes.
- **Practice:** the three hints in `question.yaml` follow the steps, from a nudge to the clause. Each wrong idea's `say` and `probe` describe its dataset in words.
- **Give nothing away early:** a `neverReveal` phrase also matches its everyday forms, so write `HAVING COUNT` or `running total`, not `HAVING` (it matches "have") or `running`. The interviewer's notes never count minutes: the plan scales with the interview.

## The checks

1. `python jobs/verify/sql.py <id>`: the datasets, the reference and the wrong ideas, then `figures.yaml` (each query runs, the answer is the reference's, every figure through the format's rules), then the editorial's parts and placed figures.
2. `python jobs/build/build.py <scratch>/out --ids=<id>`, then from `mac/board`: `node test/tools/layout-all.mjs --pages <scratch>/out/q --svg <scratch>/svg`, and open each figure's page and lesson SVG.
3. `jobs/local/local.sh check <id>`.
4. A second reader, as "How it's checked" says.

