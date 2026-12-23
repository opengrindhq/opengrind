# What we store for each question

Schema version 2. One folder per question. The six in `questions/dsa/` are the reference set.
The machine-readable rules are the `*.schema.json` files in `catalog/schema/`. This page says what each field is for and who reads it.

**Readers:** **Explore** (the question table and search) · **Page** (the question page) · **Practice** · **Learn** (the mentor) · **Interview** (the interviewer) · **CI** (the verifier) · **Share** (the question search when someone shares an interview in the app).

```
questions/dsa/<id>/
  question.yaml        identity, tags, signature, rules, hints
  statement.md         the task and its constraints
  figures.yaml         diagrams: drawn by the app from an example, or an SVG file
  figures/<id>.svg     only for figures no data kind can draw
  learn.md             for the mentor (optional)
  interview.yaml       for the interviewer (optional)
  tests/
    examples.json      2–4 visible tests, with explanations
    hidden.json        12+ hidden tests, each labelled with what it covers
    large.py           generators for the big inputs
  solutions/
    solutions.yaml     the approaches and the wrong approaches
    editorial.md       the written solution users read (optional)
    <approach-id>.py   every approach in Python
    <approach-id>.cpp .java .js   one optimal approach in the other three languages
  wrong/
    <id>.py            each wrong approach, which must fail its counterexample
```

## question.yaml

| Field | What it holds | Readers |
|---|---|---|
| `schema` | Always `2` | CI |
| `id` | Permanent slug, made from the title. Never renamed or reused; progress and evidence hang off it | all |
| `title` | The name people know the problem by; a plain title of our own when few know it by name | Explore, Page, rooms |
| `summary` | One sentence saying what is asked, not how to solve it. The page and the rooms show it as the Overview, above the statement, for DSA, SQL and Codebase questions; it is read before everything else, so it never gives the technique away | Explore, Page, rooms |
| `task` | What is given and exactly what must be produced, with every rule that changes the answer, and no story. Our own words | repeat check |
| `technique` | The one standard method that solves it, in a few words | repeat check, taxonomy |
| `formerIds` | Optional: ids of questions merged into this one, removed from the catalog. A former id never has a folder, is on one question only, and nothing else names it; counts, tags and old links that carry it land here | counts, tags, old links |
| `knownAs` | Optional: other names people use for the same problem. Search only | Explore, Share |
| `domain` | `dsa`. System design and SQL questions have their own folder and format, at the end of this page | all |
| `difficulty` | `easy`, `medium`, `hard` | Explore, Page, rooms |
| `topics.primary` | One topic from `topics/dsa.yaml`, as `group/subtopic` | Explore, lists, Learn |
| `topics.also` | Up to 4 more | Explore |
| `signature` | A function (name, typed parameters, return type), or a class (name, constructor, methods). Starter code in every language is generated from this | rooms, CI |
| `compare` | How output is checked: `exact`, `unordered`, `unordered-nested`, `float` (with `tolerance`), or `checker` (a Python file) | CI, rooms |
| `inputSpace` | Only for a question with too few valid inputs for 12 hidden tests: how many there are. Its tests then cover every one | CI |
| `limits` | Time (ms) and memory (MB) per test | CI, rooms |
| `requiredCovers` | Edge-case labels the hidden tests must include. CI fails the question if one is missing | CI |
| `hints` | 3 or 4, from a nudge to nearly the answer, each with when to offer it | Practice, Learn, Interview |
| `related` | Other question ids: `same-pattern`, `easier`, `harder`, `follow-up`, `variant` | Page, Learn |
| `neverReveal` | Phrases that give the technique away. The interviewer must not say them; the statement must not contain them | Interview, CI |
| `provenance` | `by` (generated, hand, contributor), `model` or `author`, date in quotes (YAML reads a bare date as a date object, not text), `reviewer` | Page badge, credit |
| `stub` | `true` for a Reported question: seen in interviews, no content yet. Only the identity fields are then required | Explore, Page |

## statement.md

The task in our own words, then `## Constraints`. No examples here: they render from `tests/examples.json`, so the numbers shown are always ones the code really produces. CI checks it contains no `neverReveal` phrase.

Name values for what they can be. A value that may go below zero is an **integer**. **Whole number** means zero or more, so it is for values the constraints keep there, and for counts. CI fails a statement that says "whole number" of values its constraints let go below zero.

## figures.yaml (optional, up to 3)

Each figure has an `id`, a `kind`, a `caption` and `alt` text for screen readers.

- **Data kinds** (`array`, `columns`, `grid`, `tree`, `linked`, `intervals`, `string`, `graph`, `calls`) name the example `test` whose input they draw, which parameter to draw (`value`; left out, the first parameter whose type fits), and optional `marks`. The app draws them in its own style, in light and dark.
- **`svg`** points at `figures/<id>.svg`, a hand-drawn picture that uses only the app's figure classes. It's for pictures no data kind can draw yet; the five ported problems use it.

Marks point at things by position, so a figure and its example can't drift apart:

| mark | what it points at |
|---|---|
| `span` (`from`, `to`, `label`) | `columns`: the water held between two columns |
| `cell` (`at`) | `[i]` in an array, string, intervals or linked list; `[row, column]` in a grid |
| `node` (`at`) | `[i]`: a position in the tree's level-order list, a linked list, or a graph's vertex number |
| `range` (`from`, `to`, `label`) | items `from` to `to`, inclusive (rows, in a grid); the label sits above it in an array or string |
| `path` (`at`) | a tree or graph: node positions in order, drawn as highlighted edges; a grid: `[row, column]` pairs flattened, drawn as highlighted cells |
| `edge` (`from`, `to`) | tree or graph: one edge |

What each kind reads: `tree` a level-order list; `linked` a plain list (a loop is not drawn); `grid` a list of lists of values, and for a function that returns a grid, the answer is drawn beside it; `intervals` `[start, end]` pairs, bars in the order given; `graph` `[u, v]` pairs, or the provided graph's `[value, [neighbour positions]]` list, with `directed: true` for arrows; `calls` a class example's calls and what each returned. A plain adjacency list isn't drawn: it can't be told from a list of edges.

A figure the app can't read at a readable size is left out, never drawn small: a tree over 31 nodes or 7 levels, a grid over 16 by 16, 36 array items, 12 intervals, 12 graph vertices. An example that is too big for the figure should be another example.

**A question with no `figures.yaml` gets one anyway**. The app derives it from the signature and Example 1: a tree, a linked list, a grid, a plain list of values (5 to 24) or a string (5 to 24 characters) parameter drawn as that, or a class's calls. A bare `list<list<int>>` and a lone number get nothing. It stores nothing and has no marks. Its caption and alt text come from the data and never name a technique. A `figures.yaml` of any kind turns the default off.

Figures show the input and the answer, never the technique.

### A coding question's figures

A DSA question may keep its `figures.yaml` in the figure format instead, as a design question does (`format: 1`, `given`, `figures`): `jobs/verify/question_figures.py` tells the two apart. Its figures may bind a test (`data.test`) and a run of one of its solutions (`data.run`), which the build records. A figure shows only where its text places it: `<figure data-figure="id"></figure>` on a line of its own in `statement.md` (shown with the question) or `solutions/editorial.md` (shown in the solution). The build draws each placed figure in the board's own engine (`jobs/verify/sketch.mjs`), a run's figure at every step of the run, and ships it as kind `drawn`, with `at` (statement or solution), `steps` and `opens`. Every drawn figure goes in `placedFigures`, and the editorial with its figure lines in `editorialPlaced`, while `editorial` keeps the text without them. An app released before the pictures reads only `figures` and `editorial`, so it never shows a figure tag as text, a solution's picture above the question, or a drawn picture stripped of its letters and colours; above the question it draws its own default. Learn's board gets every figure of the file and steps a run's figure on the run. [writing-coding.md](writing-coding.md) says how to write them.

## The figure format

One format will hold every picture: the figures above, a system design or Build solution's figures, and what the board draws in a session. It is fixed in `formats/figure.schema.json` and `formats/figure.json`, with worked examples in `formats/examples/figures.yaml`. Figures are still written as this file describes, and the build still draws them for pages as it does today.

**Built** into `q/<id>.json` as `board`, for DSA, SQL, system design and Build questions (not behavioural or fundamentals rooms): the question's facts for the session sheet, every stored figure converted to the format by `jobs/verify/figure_convert.py`, and the computed estimates by id, to three significant digits as the page's sums show them, so a bar never reads sixteen digits; a whole number up to 9,999 stays exact, on the board and the page, since 1,024 bits read wrong as 1020. The build stops if the format refuses a converted figure. A figure drawn from a test other than the first example is left off, because the board holds only that example's values. Only the app's whiteboard engine reads it, the only board; an old app ignores the key.

**Stored runs**. For a DSA question of kind function or class, the board key also holds `runs`: its solutions walked on its own tests, recorded by running the Python code when the catalog is built. Each run is the trace (`formats/trace.schema.json`), the test's arguments and expected answer, and how it is stepped. The first solution is walked on every public example, each other solution on the first one, each wrong idea on its counterexample, and each run a written figure steps (`data.run`) on its test. A figure's run is recorded right after the first one, so the cap never takes it. Verify fails a run whose result is not the expected answer, or, for a wrong idea, one that is. Why stored and not run in the session: they are checked before anyone sees them, they need no Python on the user's machine, and a lesson's first step is instant. Why the test's values sit beside the trace: the page carries only the first example otherwise, and a wrong idea's counterexample is a hidden test. That makes it the one place a hidden test's input and answer appear on a page; the wrong idea's own explanation already says that input aloud. Pictures are not stored: the page draws a run by rule (`formats/figure.json` steps.view). A run is kept only when a lesson can step it, and a page's runs stay under 32 KB, about 12 KB on average. A run is also left out when its test gives it fewer than two steps, or when an id of it is longer than the board's 32 characters. A class question's run is one test, the constructor and every call it makes, stepped a call at a time. A solution the recorder can't walk gets no run: a generator, a value it has no kind for held in a list or a map, an input of more than 256 items, a run of more than 2,000 lines or 200 calls deep, or a question that hands over objects with state of their own (a provided API). A variable of such a kind (an iterator, a range) is left out of the trace instead, and a module's own variables are not recorded, so a global dictionary a solution fills is not drawn. Nothing is written by hand: a writer only keeps the solutions and wrong ideas runnable.

Three things in it are new to a writer. A figure may list `reveal` groups, the order its parts appear in a lesson, and a `use` line saying what a teacher would reach for it to show. A number in a new figure is bound, with `{{name}}`, to an estimate, to the example or to a run of a solution. A fixed fact that no code produces, such as a status code, goes under the figure's `given` values and is bound the same way. Only converted figures may keep numbers typed by hand. And a part has an id that starts with a letter, so a lesson can point at it.

### A design question's figures.yaml

A system design, ML or Build question keeps every picture in `figures.yaml` beside its chapter, written in the format itself; nothing converts them. Its shape is `formats/question-figures.schema.json` and its rules `formats/question-figures.json`. A Build question keeps no figure in `build.yaml`. What a figure there carries, and why:

- **A title**, at most 60 characters: its subject or the question it poses, never its result. The board draws it and the teacher's sheet names the figure by it, so a title that states the result gives the answer away. A `caption` is optional, for the reading page.
- **Reveal groups, each with a role**: `example` (a case that holds no part of the design: an interviewer may show it), `setup` (what a question starts from) or `answer` (what the learner is to work out), in that order. So the teacher can show the setup, ask, and add the answer once the learner has said it.
- **No typed number.** A size is an estimate of `solution.yaml`; every other number, and every name with a digit (a spot `S-1`, a timestamp, a status code), is a value of the file's one `given` block, shown with `{{given.name}}`. One block, so a review reads every chosen value at once. A figure may work values out with `derive`.
- **The whole system is the figure `diagram`**, and a flow is a numbered sequence whose every message has a `detail`. A line between two parts of the diagram runs along one of its edges.
- **The question's picture is the figure `question`** (optional): the question alone, its actors (the people and outside systems that use it) and its key numbers as labels, in whatever form fits. It holds no part of the solution, since a design lesson shows it in its first step, "The question", before the solution starts. Without it that step shows `load`, the chart of the question's numbers, when there is one.
- **A ring is a ring of places** when its nodes are of kind `place` and `key`: a network of style `ring`, the nodes clockwise in the order written, every place and key at a slot of its own whether shown yet or not. A place of a server's `group` with no label is one of that server's many places. Lines of kind `lands`, `moves`, `copy` and `arc` say where a key lands, where it moves when a place joins, which places keep its copies, and which stretch of the ring a change touches. A key's owner is written, not worked out, so the figure says it and a review reads it.
- **The question is the figure `question`**: a `network` of style `flow` with one node of kind `unknown`, the system to build. It shows only what the question says: who uses it (`person`, `many` or any kind, on the left), what it serves (`many`, `link`, `page` or any kind, on the right), at most two `event`s with a line to what they change, and the key numbers as `chip`s (the number its label, its words its note). So a lesson can open on the question and the learner sees no part of the answer.
- **A `lane` on every service and worker of `diagram`**: `write` when it changes data (saves, inserts, updates, publishes), `read` when it only reads or serves, `write` when it does both. The board draws the diagram left to right, from the clients to the stores, and puts the writing callers' rows above the reading ones. No other kind has one. An optional `note` on any part, at most 24 characters, says what it does or holds where its name doesn't.

The build adds a map of each class diagram (`<id>-map`, the classes and relations without members), since a full class diagram doesn't fit a lesson board at a readable size and the map does. A Build lesson teaches on the map: it opens one class at a time and shows what each stage touched (docs/writing-solutions.md § A Build solution). The dossier names figures by id or `id:group`: `figures` on a clarification (example groups only), a wrong design, a deep dive or a follow-up, and on each step of `teaching.lesson`.

## Core questions

`learn.md`, `interview.yaml` and `solutions/editorial.md` are optional. A question without them is a **core** question: statement, tests, hints and solutions, enough to Practice. Which rooms a question has is not stored anywhere: the build lists them in `index.json` as `modes` (`practice`, plus `learn` when `learn.md` exists and `interview` when `interview.yaml` exists), and the app offers only those. Adding the files later, through a verified change, is all it takes to turn a room on. CI checks each file that is present.

## learn.md (for the mentor)

Fixed headings, checked by CI:

- `## Pattern`
- `## Key insight`
- `## Questions that lead there`: what to ask, in order.
- `## Traps`: each names the test that exposes it (CI checks the test exists).
- `## Prerequisites`

Kept short on purpose: long scripted teaching notes slow the mentor down.

## interview.yaml (for the interviewer)

| Field | What it holds |
|---|---|
| `clarifications` | Questions a candidate may ask, the answer, and whether to volunteer it |
| `followUps` | Questions for after the main solution, with what a good answer says |
| `timePlan` | Minutes per phase for a 45-minute interview |
| `rubric` | Strong and weak signals for problem solving, coding, communication, testing, complexity |
| `interviewerNotes` | How candidates usually go wrong and what to save time for |
| `vocabulary` | Words to bias speech recognition towards |

## tests/

- **examples.json**: 2–4 tests shown with the statement, each with `explain`.
- **hidden.json**: 12 or more, and no test anywhere repeats another's input. A question with fewer possible inputs (n-queens has 9 boards) says how many in `inputSpace` instead, and its examples and hidden tests cover each exactly once. Each has `covers` labels (`min-size`, `zero`, `overflow`, `trap`, …; the full list is in `question.schema.json`) and an optional `note`. A large test has `generator` and `seed` instead of `args`.
- **large.py**: one function per large test, taking the shared seeded `rng` (`catalog/schema/rng.py`) so the inputs are identical on every machine. The inputs are built at release, not stored.
- **Arguments are stored by parameter name**, so a test reads like the statement. A class test stores `{"calls": [...], "inputs": [...]}`, and its expected output has `null` for the constructor.
- **Expected outputs are never written by hand or by a model.** They're computed by running the four-language optimal approach, every other approach must agree on every test it isn't excused from, and CI recomputes them every time.
- **A large test's long answer is stored as its fingerprint**, `{"sha256", "bytes"}`, when it is over 2,000 characters of JSON, in every compare mode except `float`. The app hashes what the code returns the same way: sorted first when order doesn't matter, decimals written to 12 significant digits (the same precision exact mode compares to). It keeps a question a few KB in git instead of megabytes. In `float` mode a tolerance can't survive hashing, so a long answer is stored compressed instead, `{"deflate", "bytes"}` (raw DEFLATE of its JSON, in base64), and the app unpacks it when it loads the question. CI fails any stored answer over 20,000 characters, or 200,000 compressed.

## solutions/

- **solutions.yaml** lists the `approaches`, slowest first. Each has a name, idea, time, space, key insight, common bugs and its code files. `tooSlowFor` lists the tests where it exceeds the time limit; the verifier measures this with `--fill` where the question is written, nobody guesses it. At least one optimal approach has code in all four languages. Every approach should: the reader picks a language once, and an approach without it shows in Python with a note. A question told on pictures (its editorial places `<figure data-figure>` lines) must have every approach in all four, and new or rewritten questions are written that way.
- **wrongApproaches** each have the idea, why it fails, the hidden test it fails (`counterexample`), how to say that test out loud (`say`), a question that leads the candidate to see it (`probe`), and code in `wrong/`.
- No approach or wrong idea is called `yours` or `given`: on the board those name the learner's own code and values said in a session.
- **editorial.md** is what users read from Solution on the question's page: each approach explained, with a walkthrough of one example.

## Types

The board reads these types from `formats/types.json`: how a stored value of each is read, drawn and cut short. A new type needs a row there too, and the formats check fails until it has one.

| Type | Python | C++ | Java | JavaScript | Stored in tests as |
|---|---|---|---|---|---|
| `int` | `int` | `int` | `int` | `number` | number |
| `long` | `int` | `long long` | `long` | `number` | number |
| `double` | `float` | `double` | `double` | `number` | number |
| `bool` | `bool` | `bool` | `boolean` | `boolean` | true/false |
| `char` | `str` | `char` | `char` | `string` | one-letter string |
| `string` | `str` | `string` | `String` | `string` | string |
| `list<T>` | `list[T]` | `vector<T>` | `T[]` | `T[]` | array |
| `grid<T>` | `list[list[T]]` | `vector<vector<T>>` | `T[][]` | `T[][]` | array of arrays |
| `tree<int>` | `TreeNode` | `TreeNode*` | `TreeNode` | `TreeNode` | level order, `null` for gaps |
| `linked<int>` | `ListNode` | `ListNode*` | `ListNode` | `ListNode` | array |
| `list<tree<int>>`, `list<linked<int>>` | lists of nodes | `vector<TreeNode*>` … | `TreeNode[]` … | arrays of nodes | array of arrays |

Names: Python uses the signature's `snake_case`; C++, Java and JavaScript use `camelCase`. C++ and Java wrap a function in `class Solution` (a public method), as the app's starter code does. Most graphs are plain parameters (`n` and an edge list); `graph` below is for questions that hand over node objects. Constraints keep `long` values under 2^53 so JavaScript numbers are exact.

### Kinds

Built into every harness, with the class names interviews use. Python spells members in `snake_case` (`is_leaf`, `get_list`, `has_next`), the others in `camelCase`. A *position* is a record's index, a list value's index, or a tree value's index in the level-order array (gaps count).

| Type | Class (fields or methods) | Stored in tests as |
|---|---|---|
| `graph` | `Node` (val, neighbors) | `[[val, [positions of neighbours]], …]`; position 0 is the node passed; `[]` for none |
| `narytree` | `Node` (val, children) | `[[val, [positions of children]], …]`; position 0 is the root |
| `randomlist` | `Node` (val, next, random) | `[[val, position of random or null], …]` in list order |
| `nexttree` | `Node` (val, left, right, next) | in: level order; out: each depth's values, read by following `next` from its leftmost node |
| `multilevel` | `Node` (val, prev, next, child) | `[[val, next, child], …]` as positions; position 0 is the head; prev is set from next |
| `dlist` | `Node` (val, prev, next) | the values in order; prev and next are set from them; an answer's every prev must point back |
| `treelist` | `Node` (val, left, right) | in: level order; out: the values read by following `right` from the returned node, with every `left` pointing back |
| `quadtree` | `Node` (val, isLeaf, topLeft, topRight, bottomLeft, bottomRight) | a leaf is `0` or `1`; an inner node is `[topLeft, topRight, bottomLeft, bottomRight]` |
| `nested` | `NestedInteger` | an integer, or a list of nested values (under 400 deep) |
| `employee` | `Employee` (id, importance, subordinates) | `[id, importance, [subordinate ids]]` |
| `mountain` | `MountainArray` (get, length) | the array; `maxCalls` limits calls to `get` |
| `master` | `Master` (guess) | `{"secret", "guesses"}`; as an answer, whether the secret was guessed in time |
| `formula` | `CustomFunction` (f) | a formula id, 1 to 9 (in the harnesses; each increases in x and y) |
| `iterator` | `Iterator` (hasNext, next; Java's own) | the values |
| `badversion`, `guessgame`, `rand7` | the globals `isBadVersion`, `guess`, `rand7` (Java: a class the solution extends) | the first bad version, the picked number, a seed |
| `matrix` | `BinaryMatrix` (get(row, col), dimensions() → [rows, columns]) | the rows; `maxCalls` limits calls to `get` |
| `pages` | `HtmlParser` (getUrls(url)) | `{"url": [links]}`; a page not listed has no links; `maxCalls` limits calls |
| `reader` | `ArrayReader` (length, query(a, b, c, d), compareSub(l, r, x, y)) | the array; `query` needs 0/1 values; `maxCalls` counts `query` and `compareSub` together |
| `sea` | `Sea` (hasShips(topRight, bottomLeft)), points are `[x, y]` lists | the ships' `[x, y]` points; `maxCalls` limits calls |
| `gridmaster` | `GridMaster` (canMove(d), move(d), isTarget()), d is `U`, `D`, `L` or `R` | `{"grid", "start", "target"}`; a cell is the cost of entering it, 0 is a wall; `move` returns that cost, or -1 and stays; `maxCalls` counts every call |
| `robot` | `Robot` (move, turnLeft, turnRight, clean) | `{"grid", "row", "col"}`; 1 is open, 0 a wall; it faces up. As an answer: whether every cell it could reach was cleaned. `maxCalls` counts every call |
| `read4` | the global `read4(buf4)` (Java: `Reader4`, which the solution extends) | the file's text; `maxCalls` limits calls |
| `readbuf` | a `char` buffer (`char*`, `char[]`, a list of one-character strings) | its size. Only as a parameter of a class method: the method's answer is then the text in the first `returned` places of the buffer, so write `read(buf, n)` as `"returns": "int"` and expect a string |

A provided object is built from the test's hidden state; the code sees only its methods. The harness counts the calls and fails the test past `maxCalls`, even if the code catches the error. Python spells methods in `snake_case` (`get_urls`, `compare_sub`, `can_move`, `turn_left`).

Answers are stored the same way, numbered depth-first from the returned node; write inputs in that order so examples read the same. Signature attributes:

- `passed: false` on a parameter: built from the test but not passed. The four globals are always this, and so is the list behind a given node (`delete(node)` with `head` not passed and `mutated`).
- `maxCalls` on an API or global parameter. For a robot the answer is checked by the harness: make the parameter `mutated` and the function `void`, and the expected value is `true`.
- `read4` goes in a class's constructor as `{"type": "read4", "passed": false}`; each `Solution` made in a test starts reading the file again from its start.
- `returnsNode: true`: the code returns one node of an argument, and the expected value says where it is: `"root[1]"`, or null. The same string as a test argument passes that node (`"p": "root[3]"`). A linked list whose last node links into a list is `{"values": [3, 2, 0, -4], "tailTo": "head[1]"}` (a cycle, or a shared tail with an earlier list).
- `returnsCopy: true`: the returned structure must be new nodes.

In class tests, a call named after the class makes a new instance, and an input `{"from": 2}` passes call 2's output; outputs passed on are stored as null, since correct solutions return different ones (a codec's text).

## Not stored per question

- **Status** (Reported, Draft, Verified, Reviewed) is computed: CI passing makes it Verified; a `reviewer` makes it Reviewed.
- **Company counts and last asked** come from interviews people share in the app. The Publisher counts them and publishes them as separate files, by question id.
- **Starter code** comes from `signature`.
- **Links to other sites** are never stored.

## Lists, companies and topics

Beside the questions, `catalog/` holds what the app groups them by:

- `taxonomy.yaml`, `ladders/<company>.yaml`, `role-map.yaml`, `level-rules.yaml` and `tests/rules.yaml`: the closed word lists, what each company calls its levels, and how a written role or level becomes a family and a band. The three topic lists below stay until the cutover.
- `topics/dsa.yaml`: every topic group and its subtopics. A question's `topics` must name one of them; ids are permanent, names can change.
- `companies.yaml`: the companies shared interviews and lists can name, with other names people use (`aliases`) and ids that were folded into them (`formerIds`). Names only: who asked what is counted from shared interviews and published separately, by the Publisher. A company is added by PR when interviews there start being shared; the API accepts posts only for companies listed here.
- `lists/<id>.yaml`: a curated list as a tree of at most two levels with Core and Stretch items, or a company list as a rule whose members the Publisher computes from the counts. CI checks that every question and company a list names exists and that no question appears twice.

## The app's dossier (schema 1) and where its fields come from

Questions were once stored as one dossier file, schema 1. The app still reads a question as that dossier: it converts each schema 2 page into it when the question is opened. So the app's code uses the schema 1 names. This is where each comes from.

| Schema 1 (the app's dossier) | Schema 2 (the catalog) |
|---|---|
| `id`, `title`, `difficulty` | Same fields in `question.yaml` |
| `topics` (free text) | `topics` from the taxonomy |
| `statement`, `constraints` | `statement.md` |
| `examples` (input and output as text, explanation) | `tests/examples.json`, with `explain`; the text is rendered from the arguments |
| `figures` (svg, caption, alt) | `figures.yaml` + `figures/<id>.svg`, same caption and alt |
| `signature` (function or design) | `signature` (`function` or `class`); `inPlaceArgument` becomes `mutated` on the parameter |
| `compare` | `compare` |
| `clarifications`, `followUps`, `timePlan`, `rubric`, `interviewerNotes`, `vocabulary` | `interview.yaml`, unchanged |
| `hints`, `neverReveal` | `question.yaml`, unchanged |
| `solutionLadder` (with `referencePython`) | `solutions.yaml` `approaches`, code in `solutions/<id>.py`, plus C++, Java and JavaScript for one optimal approach |
| `referenceCode` on a ladder step (language to code) | the approach's `code`, every language it has; a walkthrough's code step shows the optimal one's |
| `editorial` | `solutions/editorial.md`, which a walkthrough's teacher explains from |
| `wrongApproaches` (counterexample as words) | `wrongApproaches`: the words become `say`, and `counterexample` is now the test id |
| `wrongApproachChecks` (naive code) | `wrong/<id>.py` |
| `tests` (`category`, `visible`, `note`) | `visible` → examples.json; `category` → `covers` labels; `note` kept |
| `largeTests` (`generatorPython`) | `tests/large.py`, on the shared seeded generator |
| `provenance` (one string) | `provenance` with fields |
| `teaching` (intuition, prerequisites, practice variants) | `learn.md`: intuition → Key insight and Questions that lead there; prerequisites → Prerequisites; practice variants → `followUps` and `related` |

## What CI checks

1. Every file matches its schema; topic and related ids exist.
2. The four-language approach passes every test in every language, within `limits`.
3. Every other approach gives the same answers on every test it isn't excused from, in every language it has, and raises no error on any of them; a question told on pictures has every approach in all four languages. Being slower than `tooSlowFor` says is only a note: CI's machines are slower than the ones the times were measured on.
4. Every wrong approach fails its counterexample.
5. Hidden tests include every `requiredCovers` label.
6. The statement contains no `neverReveal` phrase and has its constraints, and does not say "whole number" of values its constraints let go below zero; `learn.md`, when there is one, has its headings and its traps name real tests. The title has no stray spaces, and no text file uses math markup (`$x$`, `\le`, `\text{}`): write numbers and variables in backticks, because the app shows the text as written.
7. Figures point at example tests or SVG files that exist.
8. Nothing said or shown before a hint gives the answer away, and no hint trigger or interviewer note counts minutes (`jobs/verify/early_leaks.py`, for SQL questions too).

## System design questions

The question file also carries `task` and `technique`, as DSA questions do.

Their own folder, not a variant of the above: there is nothing to run, so no tests, signature or solutions folder.

```
questions/system-design/<track>/<id>/
  question.yaml    id, title, knownAs (optional), track, category, difficulty
  statement.md     the question as an interviewer says it
  solution.yaml    optional, with chapter.html; hld, ml, genai and aiinfra tracks only for now: estimates, rubric, and the older figures
  chapter.html     the solution as written
  figures.yaml     its figures in the figure format, in place of solution.yaml's highLevel and figures
  dossier.yaml     optional, with a solution: what Interview and Learn read
```

`id` starts with the track (`hld-url-shortener`) and never matches a DSA id. `difficulty` is `easy`, `medium`, `hard` or `expert`. Tracks and their categories are in `topics/system-design.yaml`; the schemas are `system-design-*.schema.json` in `catalog/schema/`. A question without `solution.yaml` is a statement only, which is enough to show in Explore and for Practice to start from.

A question can instead be **written as a story** (`docs/writing-stories.md`). Its folder holds `outline.yaml` in place of `solution.yaml`, `chapter.html` and `dossier.yaml`:

```
questions/system-design/<track>/<id>/
  question.yaml, statement.md   as above
  outline.yaml     the story's spine: what's hard, the way in, the running example, the steps, the pictures; it owns the step ids
  numbers.yaml     the values given and the sums worked out from them; a text shows one with {{id}}; a sum's how says it in words,
                   for the page's {{all-numbers}}
  figures.yaml     every picture; diagram is the growing map, its groups named by the steps that add them
  terms.yaml       each term's standard name, plain meaning and the step that teaches it; what the interviewer holds back
  solution.md      the written solution, in fixed sections around the steps
  lesson.yaml      Sam's lesson, one entry per step
  interview.yaml   the interviewer's opening, clarifications, path, probes, wrong roads, levels and rubric
  practice.yaml    the plan, checkpoints with three hints each, a self-check per level, variants
```

The schemas are `catalog/schema/system-design-{outline,numbers,terms,lesson,story-interview,practice}.schema.json`; `jobs/verify/story.py` checks what they can't say. The build puts `story` in `q/<id>.json` (its shape is `formats/story.schema.json`): the page's sections as HTML with the figures drawn, the map drawn once, the levels and check-yourself questions, the numbers, the terms, and the lesson, interview and practice with their numbers in words. It also makes `chapter` from the same sections, one step each, so a reader that knows only chapters shows a story question too. A number reads in words in the story ("2 million views a second") and short on the board ("2M views a second").

**A Build question written as a story** keeps `build.yaml`, `tests/` and `solutions/` ("Build questions", below) beside the same story files, with no `chapter.html` and no `dossier.yaml`; `numbers.yaml` is there only when a number is shown. Its map is the figure `classes`. `outline.yaml` adds `stage` and `twist` to a step, and `twist` and `formats` to a `go_deeper` entry; `interview.yaml` adds `entities`, `stage` and `twist` on a probe, and `case` and `ask` on a wrong road. `jobs/verify/lld_story.py` holds its checks. `q/<id>.json` gets the `story` (its `map.figure` is `classes-map`, and a section names its `formats` when it isn't for all), and the build makes the same `chapter` and `dossier` a Build question has today from it: each format's parts, and the rooms' questions, hints, rubric and written lesson.

**chapter.html** is the solution as you read it: five `<section step="n">`, in the order of a 45-minute interview, holding the writing and any plain tables. The timings and general advice for each step are not here: they are the same for every question and live in `topics/system-design-phases.yaml`. Only a short list of tags, attributes and class names is allowed, and `jobs/verify/sd_chapter.py` has the list.

What goes in it besides the writing:

| Write | What the build puts there |
|---|---|
| `{{write_qps}}` | The computed value, with its unit |
| `{{fig:hash}}` | "Figure 7", numbered through the chapter. Every figure needs a sentence that says this |
| `<figure data-figure="hash"></figure>` | That figure, drawn from `figures.yaml` (or the older `solution.yaml`), with its number and caption; `diagram` is the whole system, and a flow comes with its numbered list |
| `<figure data-system></figure>`, `<figure data-flow="open"></figure>` | The older file's words for the whole system and a flow, refused beside a `figures.yaml` |
| `<div data-estimates="assumptions"></div>`, `"sums"` | The assumptions, or the worked sums |
| `<figure id="length"><table>…</table><figcaption>…</figcaption></figure>` | A table you wrote, numbered like a figure |

**The standard for a solution.** URL Shortener, News Feed, Chat System, Ride Sharing, Payment System and Stock Exchange are the examples to follow. `jobs/verify/sd_chapter.py` fails a chapter that misses what can be counted; the rest is judgement.

- **Explain, in connected sentences.** Lists are for lists. Say why before what, and walk through an idea before naming the conclusion. At least 1,500 words and 12 figures and tables.
- **A diagram wherever one explains something faster than words, and never for decoration.** Small figures that each show one idea, not one figure that shows everything. A sentence introduces each figure, and the text then says what to notice.
- **Real values in examples.** Work them out by running something, and never invent a result. Estimates are always `{{id}}`.
- **Every table of data:** every column has a type and what it is, keys are marked, and there are at least two rows of what it really holds.
- **Step 1:** at least three questions to the interviewer, then what the system must do, what it must also meet, and what is left out.
- **Step 2:** assumptions and worked sums, a `bars` (or `bands`) figure of what stands out, the API as code, and a `schema` figure.
- **Step 3:** the whole system, then every flow as messages, each with a short label on the arrow and its text in the list.
- **Step 4:** at least two deep dives, each under an `h3`. Each has the problem, a diagram, the options (usually one `h4` each), a table comparing them, "We choose" with the reason, a follow-up from the interviewer, and what can still go wrong.
- **Step 5:** a table of what breaks first, how you would see it and what you would do, then "The trade-offs we made", "What we would watch" and "What we would build next".
- **Drawings stay legible.** Under 680 wide, so short labels and few columns. If a figure is crowded, it is two figures.
- **Plain words, written fresh.** Short sentences, from the reader's side, never copied from anywhere.

**solution.yaml** holds what is checked or used elsewhere.

| Section | What it holds |
|---|---|
| `estimation` | `assumptions` and `formulas`. `aside: true` keeps a formula out of the list of sums, for one the chapter uses in a table or a figure's bands use as a position; at most 32 formulas are listed sums, and up to 16 more may be aside |
| `highLevel` | Until the question has a `figures.yaml`: `diagram` (nodes and edges), then `flows`: one to four paths, each with an `id`, a title and `messages` (`from`, `to`, `label`, `text`, and `reply`, `async` or a `group` for an optional part) |
| `figures` | Until the question has a `figures.yaml`: each named, with a `caption` and a `kind`: `graph` (`nodes`, `edges`, `direction`; a node can be just the id of a component, and `decision`, `state` and `end` make a flowchart), `sequence` (`actors`, `messages`), `cells` (`rows` of `cells`, with `then` between rows), `bars` (`bars` naming computed values), `schema` (`tables` with `columns`: `name`, `type`, `key`, `ref`, `note`; and example `rows`) |
| for Interview and Learn | `commonMistakes` and `vocabulary`, which `dossier.yaml` builds on, and `rubric`, kept for reading |

**dossier.yaml** is what the interviewer and the mentor know beyond the solution, and having one is what opens Learn and Interview. It takes the solution's `{{id}}` numbers, so no figure is written by hand.

| Field | What it holds |
|---|---|
| `scale` | The figures to answer with when asked |
| `clarifications` | Questions a candidate may ask, and the answer; `figures` names example groups that may go up with it |
| `approaches` | From the simplest design to the strongest (one marked `strong`), each with the idea behind it |
| `wrongApproaches` | Tempting designs: why each fails, the case that shows it, a question that lets them find it, and the `figures` that show the case |
| `hints` | A ladder, gentlest first |
| `deepDives`, `followUps` | Where to push, and what a good answer says; with a `figures.yaml`, each deep dive also has its `figures` and a second `push` |
| `rubric` | Strong and weak, for each of `requirements`, `estimation`, `architecture`, `deepDive`, `tradeoffs` and `communication` |
| `neverReveal` | Words held back until they say them. Not words in the statement, nor in a figure's title or anything shown before the answer |
| `safeWords` | For a held-back phrase, words that name the thing without giving it away |
| `interviewerNotes` | What to save time for, and how candidates go wrong |
| `teaching` | For Learn: the path to the idea, prerequisites, analogies and variants, and `lesson`: the order a lesson takes, each step a question, what the learner can say before moving on, and its figures. `visualScripts`, steps to draw by hand, is the older field, refused beside a `figures.yaml` |

The build adds the chapter as plain text, `referenceDesign`, for the second interviewer and the report. The voices never get it.

**Numbers.** A result is a formula over assumptions and earlier results (`write_qps: new_per_day / DAY`), with the constants `KB MB GB TB PB HOUR DAY MONTH YEAR` and `ceil floor min max sqrt log2 round`. The result is never typed. A sentence puts one in with `{{write_qps}}`; the build replaces it with the computed text ("1.16K writes/s") and also stores each result with its value in `solution.estimation.results`.

**Diagram.** `kind` says how a component is drawn: `client`, `edge`, `service`, `worker`, `queue`, `cache`, `database`, `storage`, `search` or `external`. An edge may be `async`. The build lays it out; nothing is positioned in the file. A flow's message uses components by their ids; the same component may appear again after a detour to another one.

**What the check does** (`jobs/verify/system_design.py`, quick, runs in `local.sh check`): the files match their schemas; the track and category exist; every formula computes to a positive number and every `{{id}}` names a result; no assumption goes unused; every component in an edge or flow is in the diagram, has an edge, and each message of a flow follows an edge; no text links to or names an outside site or uses math markup; a track other than `hld`, `ml`, `genai` or `aiinfra` has no `solution.yaml` yet (a `genai` or `aiinfra` question is held to HLD's chapter standard and rubric); and a dossier matches its schema, belongs to a question with a solution, names only real estimates, has one rubric row for each of its track's six dimensions and hints numbered from 1, and holds back no word the statement already uses. For a chapter, it also checks the tags, attributes and class names against the allowed list, the five sections in order, that every figure is used and introduced by a sentence, and that no estimate repeats its unit. It draws every figure and fails a box over a box, a label over a box or a label, and a drawing over 680 wide.

**Built** into `system-design.json` (tracks and a listing, with each question's `modes`) and `q/<id>.json`, apart from DSA's `index.json`. A question's file has `chapter.steps`: for each step its number, title, minutes and finished HTML. The only thing a client adds is the stylesheet. With a dossier it also has `dossier`.

### An ML round

An `ml` question has the same files. What differs is what its five steps are for (`topics/system-design-phases-ml.yaml`), where its deep dives go, and what its dossier's rubric scores. Video recommendation is the example to follow.

- **Step 1, framing and metrics:** at least three questions to the interviewer, a table that turns the business goal into what the model predicts and what counts as a positive, a table of the metrics offline and in an experiment with the guardrails, and the assumptions and worked sums. ML rounds use few numbers, and use them to scope.
- **Step 2, data and features:** a `schema` figure of one training example and a `graph` (or a `picture`) of how logs become labels and features, in batch and at request time. At least one deep dive, on the label or the features.
- **Step 3, model and system:** a baseline first, the whole system with the request path and the training path as flows, and at least one deep dive on the model.
- **Step 4, evaluation:** a table of the offline gates and the experiment, before any deep dive.
- **Step 5:** as HLD's, with what drifts as well as what breaks.

Every `h3` in steps 2 to 4 is a deep dive and has HLD's five parts; there are at least three. Anything else in those steps goes under an `h4` before them. The same reading bar holds: 1,500 words and 12 figures and tables. Draw what ML answers usually leave as words (a metric tree, a label timeline, training-serving skew, a gate ladder, a monitoring join and the feedback loop; docs/writing-solutions.md, "An ML solution"); this is recommended, not checked. The dossier's rubric has one row for each of `framing`, `dataAndFeatures`, `modelChoice`, `evaluation`, `servingAndMonitoring` and `communication`.

## SQL questions

The question file also carries `task` and `technique`, as DSA questions do.

Their own folder: the answer is a query, and a test is a set of rows, not a call.

```
questions/sql/<id>/
  question.yaml    id, title, topic, difficulty, the result's columns and whether its order is fixed, hints, requiredCovers
  statement.md     the task, then "## Output": the columns, the rounding and the row order
  schema.sql       CREATE TABLE statements, the tables the candidate sees
  tests/
    datasets.yaml  one to three examples and six or more hidden datasets, each only INSERT statements
    expected.json  the table the reference returns on each dataset; filled by verify, never written
  solutions/
    solutions.yaml the approaches (exactly one optimal: the reference) and the wrong approaches
    <approach>.sql one SELECT or WITH … SELECT each
  wrong/<id>.sql   each wrong approach
  figures.yaml     its pictures in figure format 1, the rows run from queries (optional)
  solutions/editorial.md  the solution people read: a lead, then one ## part per approach (optional)
  learn.md         for the mentor, as for DSA (optional)
  interview.yaml   for the interviewer, as for DSA (optional)
```

`id` starts with `sql-`, so it never matches a DSA or system design id. The schemas are `sql-*.schema.json` in `catalog/schema/`, the topics `topics/sql.yaml`. `learn.md` and `interview.yaml` have the shapes described above for DSA and the same schema (which rooms a question has follows from which files it ships). For SQL, a learn.md trap names a hidden dataset, a rubric's `testing` is trying NULLs, ties and empty groups on small tables, and `complexity` is how the query would scale (scans, joins, indexes).

- **Hidden datasets are small and each is aimed at one mistake.** Its `covers` label says which: a NULL that breaks `NOT IN`, a tie at the cut-off, an empty group, a date on a boundary, a gap in a run. The question lists the labels it needs in `requiredCovers`, and verify fails it if one is missing.
- **A wrong approach should pass every example and fail only a hidden dataset.** That is what hidden datasets are for. Verify requires that it gets its named dataset wrong; it only notes one that also fails an example.
- **Order is part of the question.** `output.ordered: true` means the statement fixes a total order, and the rows must come in it. Verify reinserts the rows reversed and rotated and fails an answer whose order moves. Otherwise rows are a bag.
- **Rounding is the statement's job.** Where a number is rounded the statement says to, so a candidate is never judged on a digit nobody asked for.
- **Labels are plain words joined by hyphens.** YAML reads a bare `null`, `yes` or `no` as a value, not text: write `null-value`.
- **Pictures show real rows.** `figures.yaml`'s `tables` block runs queries on a dataset and gives their rows to the figures (`formats/question-figures.json` tables), so no table value is typed. `docs/writing-sql.md` says how to write them and the editorial.
- **Sample data and scenarios are invented for each question,** so tables from different questions do not share a story or a name.

**What the check does** (`jobs/verify/sql.py`, runs in `local.sh check`): the files match their schemas (the interview file against the same schema as DSA's); the topics exist; `schema.sql` holds only `CREATE TABLE` and each dataset only `INSERT`; every approach is one read-only statement that returns exactly the declared columns; the reference's tables are the stored ones, and every other approach agrees on every dataset; every wrong approach gets its dataset wrong; the system `sqlite3` returns the same tables as Python's; an ordered answer survives reinserting the rows; no more than half of the datasets return nothing; the hidden datasets carry every `requiredCovers` label; a learn.md has its headings and its traps name hidden datasets that exist; a figures.yaml passes its checks; an editorial.md has one `##` part per approach, in order, and places only figures that exist, each of them; the interviewer's answers give away nothing from `neverReveal`; and no text uses math markup or names an outside site.

**Built** into `sql.json` (a listing, with each question's `modes`: `practice`, plus `learn` and `interview` when the files exist) and `q/<id>.json`, which carries the statement, the schema, every dataset with its expected table, and the solutions.

## Behavioural stories and Fundamentals cards

```
questions/behavioural/<id>/     questions/fundamentals/<id>/
  question.yaml                   question.yaml
  statement.md                    statement.md
```

Nothing else is in a folder; `jobs/verify/rooms.py` fails a file it does not read. The schemas are `story-question.schema.json` and `card-question.schema.json`. `id` starts with `story-` or `card-`. Both carry `task` and `technique`, `topics.primary` as `track/topic` from the taxonomy, a `difficulty`, and `status`: `draft` (written by a model and read again by a second one) or `reviewed` (a person read it). Neither has tests, signatures or a hidden part.

**statement.md** is the question as asked, one or two sentences, in plain words with no company or product name.

**A story's own fields**

| Field | What it holds | Readers |
|---|---|---|
| `themes` | One to three theme ids (taxonomy, category behavioural): what the question tests. A saved story is suggested on questions that share one | rooms |
| `followUps` | 3 to 5 questions for after the first answer, each with `listenFor`: what a strong answer to it contains | Story page |
| `rubric` | 3 to 5 rows of `skill`, `strong`, `weak`, specific to this question, not to behavioural answers in general | Story page |
| `level` | `senior` when only a senior engineer can answer it; left out otherwise | Explore |

**A card's own fields**

| Field | What it holds | Readers |
|---|---|---|
| `theme` | One theme id (taxonomy, category fundamentals); it equals the track | rooms |
| `answer` | The model answer, 60 to 1,400 characters: the direct answer first, then the reason, then an example if it helps | Card page, after Reveal only |
| `points` | 2 to 6 short statements a full answer contains, so you can mark yourself | Card page, after Reveal only |

**What a model wrote is read again.** A card's answer is checked by a second model that first writes its own answer without seeing the card's, then compares; a card it cannot repair is dropped, and one it repairs is fixed before it is stored. `provenance.checkedBy` names that model. Every card and story was then read again by two more models, which fixed what they found. `status` still says `draft` until a person reads it.

**Built** into `rooms.json` (a listing with `themes` and `modes`) and `q/<id>.json`, which is `question.yaml` plus `statement`. The user's own data for the rooms is in `formats/user.sql` (`story`, `story_theme`, `story_use`, `card_mark`, `story_draft`), and the tests a person adds to a coding question in Practice in `custom_test`. `story_draft` holds what is typed on the story page and not yet saved: one row for a new story's answers to a question, one for a change to a saved story; a row goes when the story is saved or the words are emptied.

## Build questions

A low-level design question stays in `questions/system-design/lld/<id>/` with its `question.yaml` and `statement.md`. It becomes a Build question when it gains a blueprint. A question without one stays a statement to talk through.

```
questions/system-design/lld/<id>/
  question.yaml        the same as any question's
  statement.md         what the question page says before a format is picked
  build.yaml           the blueprint
  tests/<stage>/
    examples.json      the visible tests of this stage
    hidden.json        its hidden tests
  solutions/
    python/            the reference design; the entry file is solution.py
    java/              the same design; the entry file is named after the thin class
    editorial.md       the written solution (optional)
  chapter.html         the solution as written
  dossier.yaml         optional, with a chapter: what Interview and Learn read
```

| In `build.yaml` | What it holds | Readers |
|---|---|---|
| `formats` | The formats that suit this question | Explore, Page, rooms |
| `summary` | One sentence on what is asked | Explore |
| `scenario` | The vague opener classic starts from, and the fuller brief the other two start from | rooms |
| `signature` | The thin class, in the usual class form; each method says the stage it arrives in | rooms, CI |
| `requirements` | What must be true, the question that reveals it and the answer to that question | rooms |
| `stages` | The order the work comes in | rooms, CI |
| `twists` | What changes afterwards, and what a strong answer touches; one may name a stage that builds it | rooms |
| `design` | `overview`: the reference design in one paragraph, and nothing else. The solution is the chapter; a question without one has no solution yet | Solution, report |
| `hints` | A ladder, like a DSA question's, about the approach or the first stage only: a hint isn't tied to a stage, so a later stage's content would give it away | Practice |

**Why tests are in folders per stage:** a stage's tests are what make it a stage. They have the same two files as a DSA question, and the build joins them into one list with each test naming its stage, so hidden tests are served the way every other question's are.

**A later stage only adds.** It can bring new methods and new inputs. It never changes what an earlier test expects, and the thin class's constructor stays the same from the first stage. The reference passes every stage at once, and that is the proof.

**A test must have one right answer,** so time comes in as an argument, nothing is random, and the requirements say how ties break. Nothing returned depends on the order of a hash map or a set, because the languages disagree on it. A method never throws on purpose: the harness can't express an expected exception, so a requirement names the value a bad request returns.

**A requirement is the promise a test keeps.** A candidate who has read only this stage's requirements and the earlier ones must be able to pass. The checker can't read for that; a reviewer does. The same goes for a later stage leaving earlier answers alone, which the checker can only test on the calls an earlier test makes.

**The tests were never written by hand.** A new test has `"expected": null`, and `jobs/verify/lld_build.py --fill` writes it from the Python reference, once Java agrees. Inside a filled list, null is the right value for the constructor and for a void method.

**The reference is a real project.** It can span files, and it obeys the same path rules a candidate's project will. A reader sees it, so it has no outside names in it, and the link check reads it too: an attribute called `.info` or an import of `java.io` looks like an address and fails it, so choose another name.

**What the check does** (`jobs/verify/lld_build.py`, runs in `local.sh check`, a few seconds a question): the files match `build.schema.json` and `build-tests.schema.json`; every stage, requirement and twist fits together, twist stages come last, and a coding format's minutes fit its length; every method is called by a test, and no test calls a method from a later stage; the names can be written in all four languages; no text links to or names an outside site. Then it runs Python and Java on every test, and fails if they disagree, if a stored answer differs, or if a run is too slow for the app's limit. It runs each stage again with the later methods taken out of the signature, which is how a candidate's unfinished class is run.

**Built** into `system-design.json` (a listing with `formats` and `summary`) and `q/<id>.json`, whose `domain` is `build`. The page's tests are one list, each test naming its `stage`. The reference design is `solutions.approaches[0]`: `code` is each language's entry file, `files` is the whole project. The Publisher gives the question the answer `build`, and hidden tests go where every other question's do.

### A Build chapter

`chapter.html` is the solution as you read it, written like a system design chapter: connected sentences, a figure wherever one explains faster than words, and plain tables. Parking lot is the example to follow. The figures are data in `figures.yaml`, and the build draws them. `build.yaml` keeps none.

**Parts.** The chapter is a run of `<section part="…" formats="…">`, in this order. `formats` is a space-separated list of `classic`, `machine-coding` and `implementation`. A part can't name a format the question doesn't offer, and a part required for a format the question offers must be there for it.

| Part | For | What it must have |
|---|---|---|
| `clarify` | all | At least three questions and answers (`div.talk`), what will be built, and what is left out |
| `classes` | all | A table with the columns Class, Owns, Does, Doesn't, one row for each class in the diagram |
| `diagram` | all | One class diagram of the whole reference design |
| `flows` | all | At least one `sequence` figure of the main path. A states figure where something has a lifecycle |
| `patterns` | classic, machine-coding | A table of Pattern, Where, What it makes cheap, with at least one pattern left out and why |
| `choices` | all | A table of Choice, Why, Instead and why not |
| `concurrency` | classic, machine-coding | What breaks when two calls race, and where the lock goes |
| `layout` | machine-coding | The project as a tree in a `pre` (one for each language when they differ), the time plan (`<figure data-timeplan></figure>`), what the reviewer will ask |
| `stages` | implementation | One `<h4 data-stage="id">` for each stage, in the blueprint's order, each with its data structures, their costs, at least one `data-code` block and the tests that catch people |
| `twists` | all | One `<h4 data-twist="id">` for each twist, in the blueprint's order, each followed by the classes it changes and the ones it leaves alone: a `picture` figure that draws them, or a `div.strip` of `div.cls` (`changed`, `new`, or plain for unchanged) |
| `mistakes` | all | At least four, as a list |

Any element inside a part may carry `formats` too, for a sentence only one room needs ("The spec answers most of these"). A part has no heading of its own: the build gives it a fixed `title`, and the app shows that.

**What the round checks** is the same for every question of a format, so it is in `topics/build-formats.yaml` and the build puts it first. A chapter doesn't repeat it.

| Write | What the build puts there |
|---|---|
| `{{fig:classes}}` | "Figure 1", numbered through what that format shows |
| `<figure data-figure="classes"></figure>` | That figure, drawn from `figures.yaml`, with its number and caption |
| `<pre data-code="SmallestFit.pick"></pre>` | That method from the reference, once in Java and once in Python; the app shows the reader's language. `data-code="Spot"` takes the whole class. The Python name is the same in snake case |
| `<pre data-lang="python">` | The block as written, shown only to a reader of that language. A part with one has its twin in the other language |
| `<figure data-timeplan></figure>` | The machine coding time plan, from the stages' minutes, as a numbered figure. Minutes left after the stages become a last bar, "Test and tidy". A stage title wraps to fit its bar, so it needs no short form. It needs no `{{fig:…}}` sentence. With `data-look="sketch"` after `data-timeplan` it is drawn by hand, a row for each stage, for a chapter whose figures are |
| `<h4 data-stage="fees">` | The stage's title and its minutes in implementation |

**Figure kinds.** A Build question's figures are written in `figures.yaml` in the same format as a system design question's: the same forms and the same rules for titles, reveal groups, `given` values and the board (`formats/question-figures.json`). Two kinds matter most to a Build chapter, both a `network` figure:

- **The class diagram** (`style: classes`) is the whole reference design: a node for each class, its `fields` and `methods` as the compartments, and an edge for each relation, with a `kind` (owns, holds, implements, extends, uses, knows) and, where it helps, a `label` and a multiplicity. A node may be an `interface` or plain `data`. The groups run from the design of the first stages, then one for each stage that adds something, each naming the stage it belongs to: so a Build lesson can show what each stage added, in colour, and open one class at a time. A stage may have several groups, one per class it brings, for a chapter that builds the classes up one at a time; a lesson whose first step names a group opens on the map that far. The build adds a map of it without members, which is what a lesson draws.
- **The life of one thing** (`style: states`) is a `network` of states and the transitions between them, with one state marked `start`.

The other forms (`sequence`, `row`, `chart`) work as they do for system design; a main path is a `sequence`. The shape is `formats/question-figures.schema.json`, and docs/writing-solutions.md § A Build solution walks through writing them.

**The diagram must be true.** Every class in the class diagram is a class in both references, except an `interface`, which Python may leave to duck typing, and every class of the Java reference is in it, so nothing the reader meets in the code is missing from the diagram. Every field and method drawn exists on that class in Java, and in Python under its snake-case name. A relation says what the Java code does: `implements` and `extends` are the class's own header, `owns` means the class makes it with `new`, `holds` means it is handed one and never makes it, `knows` is a field of the other class's type, and `uses` needs the other class named somewhere in the class's code. Every stage a group names is a real stage, in the blueprint's order, and each stage that adds a method to a class has a group. The check covers the groups, the drawing and its readability; whether the diagram matches the code is for the reviewer to read, so read it against the reference.

**What the check adds** (in `jobs/verify/lld_build.py`): the parts, their order and their formats, and what each part must have; every figure is used and introduced by a sentence; every `data-code`, `data-stage` and `data-twist` resolves; the class diagram's groups name real stages in order; the drawing rules of system design figures (nothing overlaps, nothing over 680 wide); the tags, attributes and class names of a system design chapter, plus the few a Build chapter needs; at least 1,000 words; no outside names.

**Built** into `q/<id>.json` as `chapter`: for each format the question offers, its `parts` in order, each with `part`, `title` and finished `html`, figures numbered within that format. A client adds only the stylesheet and which code language to show.

### A Build dossier

**dossier.yaml** is what the interviewer and the mentor know beyond the blueprint and the chapter, and having one is what opens Learn and Interview. The schema is `build-dossier.schema.json`. It keeps the system design dossier's shape where the two rounds are alike, and takes from the blueprint everything the blueprint already says: the requirements with their questions and answers, the stages, the twists and what to listen for.

| Field | What it holds |
|---|---|
| `clarifications` | Questions a candidate may ask that no requirement answers: what is left out, the usual worries. Never a requirement's own question |
| `entities` | The classes a strong design has, each a `class` of the reference with the `responsibility` that makes it one; `optional` for one a good design may fold into another |
| `approaches` | From the simplest design to the strongest (one marked `strong`), each with the idea behind it and its common mistakes |
| `wrongApproaches` | Tempting designs: why each fails, the case or change that shows it, said aloud in class design, and a question that lets them find it |
| `hints` | The interview's ladder, about the design, gentlest first. `build.yaml`'s hints stay Practice's, about getting started |
| `deepDives` | Questions to push on the code they have, each with a good answer, and the `stage` whose code it needs |
| `followUps` | Questions for the twists phase, each with a good answer, and the `twist` it belongs to when it does |
| `rubric` | Strong and weak, for each of `modelling`, `extensibility`, `correctness`, `codeQuality`, `testing` and `communication` |
| `neverReveal` | Words held back until they say them: the pattern's name, the reference's class names, and a later stage's or a twist's words, which unlock when the room shows that stage or the twists begin. Not words the candidate reads from the start |
| `interviewerNotes` | Where the marks are, what to save time for, and how candidates go wrong |
| `teaching` | For Learn: the path to the design, prerequisites, analogies, variants, and `lesson`: the order a walkthrough takes, in the shape docs/writing-solutions.md gives. A question with `figures.yaml` has a lesson in place of `visualScripts`, the older steps to draw by hand |

**What the check adds** (in `jobs/verify/lld_build.py`): the dossier matches its schema and needs a chapter; one rubric row per dimension; hints numbered from 1; one approach marked strong, ids unique; every entity is a class of the Java reference; every name of two joined capitalised words is a class of the reference or a name the chapter uses; every `stage` and `twist` is real; no clarification repeats a requirement's question; no held-back word is in the statement, the scenario or a first-stage requirement, nor in what is said before anything opens (clarifications, a wrong design's case and probe, a first-stage deep dive); a hint names no later stage's or twist's word; no outside names.

**Built** into `q/<id>.json` as `dossier`, with `referenceDesign`: for each format, that format's chapter as plain text, for the second interviewer and the report. The voices never get it. The question's listing gains `learn` and `interview` in `modes`.

## Codebase questions

A Codebase question is a small project someone else wrote, with bugs planted in it. The candidate works on it in phases: fix, build, make it scale, or explain, fix, speed up. The category's id stays `debug-review`; its shown name is Codebase. The schemas are `codebase-question.schema.json`, `codebase.schema.json` and the phase definitions in `build-tests.schema.json`.

```
questions/codebase/<id>/
  question.yaml          id, title, summary, track (projects), topic, difficulty, task and technique
  statement.md           the brief, as the room shows it
  codebase.yaml          the thin class, the formats, the phases, the planted bugs, the wrong versions
  start/python/          the project the candidate gets, bugs included
  start/java/
  fixes/<bug>/<language>.patch   each bug's fix, a unified diff (the verifier's only; never shipped)
  solutions/python/      the reference after the last phase
  solutions/java/
  wrong/<id>/python/     a naive version, as a whole project (the verifier's only; never shipped)
  wrong/<id>/java/
  tests/<phase>/
    examples.json        shown in the tests view once the phase opens
    hidden.json          judged, never shown; a large test has a generator and a seed instead of args
    large.py             the generators of the phase's large tests
  tests/<explain phase>/questions.json   the explain questions and their keys
  dossier.yaml           optional: for the interviewer; having one opens Interview
  chapter.html           optional: how a strong run goes
```

**The project follows the runner's rules,** the same ones a Build reference and a candidate's project follow. Python: `solution.py` sits at the root and may only import the thin class from a package (`from sheet.sheet import Sheet`); packages up to four folders deep, names that import, none that shadow the standard library. Java: every file in one flat folder, no `package` line, the thin class in `<Name>.java`, the usual imports added by the runner. At most 20 files and 1 MB. `start/` holds no Markdown and no notes; the brief is `statement.md`.

**The formats and the phases.** Every format runs every phase, except that assessment runs only the fix and build phases, and an explain phase runs only in code-reading and on-your-own. Assessment's Submit still judges every hidden test of the question, the large tests of the scale or speed-up phase included, though it shows no such phase or brief: real assessments hide performance tests too, and its brief may say in general that hidden tests include large inputs.

**Why a phase keeps its tests in its own folder:** a phase's tests are what open the next one, as a Build stage's are. A phase named `fix`, `build`, `scale`, `speed-up` or `explain` needs no `kind`; any other id names it. A method arrives in the first phase with tests unless it says otherwise, and the starting project has every method up to its last fix phase.

**Texts name the project only through markers.** Python, Java, C++ and JavaScript projects of one question differ: Java keeps every class in its own file in one flat folder, and C++ and JavaScript name things in camelCase as Java does. A statement, a brief, an explain question or key, a bug, a wrong version, a dossier or a chapter that wrote `zone_at` or `registry.py` would be wrong in three of the four rooms, and the assistant and the interviewer read the same text. So a text names a file or a method through a marker, `{{file:key}}` (the file's name), `{{path:key}}` (its path), `{{id:snake_name}}` (a method, a parameter or a helper) or `{{sig:method}}` (a method of the class with its parameters, `zone_at(x, y)`), and the room fills it in for the language it runs in. `codebase.yaml` defines the names once, in `names`: the folder the Python, C++ and JavaScript projects keep their files in, and the Java file of each key (a key is a file's Python name without its extension; a key that any language names differently gives its path for that language). A method or parameter is its snake_case word in Python and camelCase in the others, as the runner names them; `names.ids` lists the rare one that is not. Where no name is needed, the text uses plain words (a loop, the first corner) rather than a language's own construct. The build copies `names`, with each method's parameters, to the page (`codebase.names`) and to the held-back file, which holds the chapter, the dossier and the keys. A marker the names don't cover is left as written, and the check fails on it. `jobs/verify/codebase.py` fills every text in every language the question has and fails on a file, a name written like code, or a member after a class or before a call that the language's starting or reference project doesn't have; a test in the Mac app does the same on the built pages. A chapter's code blocks are not checked: each is in one language and is shown for that language only.

**A bug names every test it breaks,** examples and hidden. That list is what checks 1 and 2 hold the project to: the starting project fails exactly the tests the bugs name, and every other fix test is a guard that passes from the start. A test is named by one bug only, so its fix can turn it green alone. `reported` is how users describe it when they do; the brief may quote it. `neverReveal` holds the words the interviewer's voice keeps back until the bug is found, so none may appear in the statement, the summary, a brief or method up to the bug's phase, an example's explanation or an explain question or its key (On your own shows a key before the fix phase opens). Example ids count, read with their hyphens as spaces, and so do the comments and docstrings of the starting project; hidden test ids don't.

**A fix is a unified diff,** made with `diff -u` from `a/` to `b/` and applied inside `start/<language>/` with `patch -p1`, exactly, with no fuzz. It is the smallest true fix, so the report can show it. Two bugs' patches may share context lines; the check makes the project with every fix by merging each patched copy against the start (`diff3 -m`), and fails two patches that change the same lines.

**A wrong version is a whole project,** in every language, with the tests that catch it (`caughtBy`): one list for every language, or one per language for a version caught differently in each, such as recursion that only Java's smaller stack stops. Either way it is caught in every language it has: it fails, raises or runs out of time on each test named for that language. A version that doesn't compile or load catches nothing and fails the check, and so does a starting project or a patched one that doesn't. At least one wrong version is caught by the last phase: the last phase must bite. A wrong version may also stand for a narrow fix caught by a hidden fix test.

**Large tests are built, not stored,** as a DSA question's are: `large.py` has one function per test taking the shared seeded `rng`, and `jobs/build/build.py` builds the calls and inputs into the hidden tests when the catalog is built, stored as `{"deflate", "bytes"}` (raw DEFLATE of their JSON, in base64, the form a float answer already takes). They reach the Mac with the question's other hidden tests, and the app inflates them before a run. A large test's whole answer, every call's value, is judged; over 2,000 characters it is stored as its fingerprint. One test's calls and inputs may come to 8 MB of JSON and a question's to 24 MB, because the harness reads them whole from `spec.json`; a 200,000-call test is about 6.5 MB, 115 KB compressed.

**A large test carries its own time limit,** `timeMs`, one for every language or one per language, measured as the harness measures a test: the calls only, not reading the input. The reference finishes in under a third of it in each language, so a slower Mac still passes. It also runs all its large tests in one process, as the app does, in under 80% of the memory the app allows that language (512 MB and the language's own allowance). That limit is the same for the candidate's code, so a project that starts with a heavy structure, such as one C++ deque per player, leaves no room to pass. The app's runner gives every test 2 s and a whole run 10 s, so a Codebase run must pass each large test's limit as its deadline and raise the run's.

**A phase may shrink Java's stack** with `stackMb`. The Java harness runs tests on a 64 MB stack, where a recursive answer survives a 200,000-cell chain that Python's recursion limit of 200,000 stops. `stackMb: 8`, a usual thread stack, makes recursion fail in Java too. The runner passes it in `spec.json`, tests of phases with different stacks run apart, and the app's runner must do the same.

**Expected outputs come from running the reference**: `jobs/verify/codebase.py --fill` writes the ones still null, from Python once Java agrees.

**The chapter** keeps a Build chapter's rules for tags, `formats` marks, `{{fig:…}}` and `<pre data-code="Class.method">`, with Codebase's formats. Its parts are `orient` (what to read first, optional), one per phase each format runs, then `traps`: the assistant's usual mistakes and the test that catches each. Figures are tables in a `<figure id=…>`. Real projects mix classes and functions, so `Queries.criticalPath` finds, in Python, a method of the class, or else the function `critical_path` in `queries.py`, or else in the one module that has a function of that name.

**The dossier** is what an interviewer knows that the candidate must not read: how to open the round, what to ask in each phase and what a good answer says, which traps to look for, and how to close. Its schema is `codebase-dossier.schema.json`. Having one opens Interview, and the build lists the question's modes from that.

Who reads what: the talking interviewer gets the orientation, the wrap-up and the probes of the phase that is open, and a watch item only once it has shown. The thinking interviewer and the report get all of it. It ships beside the bugs, never in the page.

- **Minutes** are written for each format that has an interviewer, and add up to the hour. The assessment has none.
- **A probe or trap that points at a bug waits for it.** One that names a bug's file, function or input (a cell name its tests use) carries `after:` the bug's id, and reaches the voice only once a run passes that bug's tests; `when:` a signal holds one until the signal shows. The pilots' first probes were written around the bugs, and the voice would have asked them the moment the phase opened. Verify refuses an untagged one, finding the bug's words from its fix's files and functions and its tests' inputs, less what the brief says; it is a rough guess, so it can only catch the plain cases.
- **A watch item is a trap that showed,** in a simulated run's work log or as one of the question's wrong versions. It is never a guess about what an assistant might do. Each ties to a signal the work log can show, to a wrong version, or both.
- **Its words are held to the same rule as the bugs'.** The voice never says a bug's held-back words before its tests pass, so no text in the dossier uses one, spoken or not: the check reads them the way the app's output filter does. The dossier may add held-back words of its own, such as the name of the approach a later phase needs. A held word that is itself a common word blocks the voice from it everywhere, so pick phrases.

**What the check does** (`jobs/verify/codebase.py`, in `local.sh check`): the files match their schemas; phases, methods, bugs, tests and wrong versions fit together; minutes fit the hour; held-back words stay held back; a dossier fits its schema, its minutes and its phases, and says no held-back word; every project obeys the runner's rules and names no outside site. Then it runs, in Python and Java: the reference on every test, the languages agreeing and the large tests in a third of their limits, and again phase by phase with later methods taken out (check 3); the start (check 1); each patch, and all of them together (check 2); each wrong version (check 4).

**Built** into `codebase.json` (a listing) and `q/<id>.json`, whose `domain` is `codebase`. `formats/page.schema.json` says what each part is for, and the build fails a Build or Codebase page that breaks it once hidden tests and held-back material are out. The page is what the room and the assistant may read: the brief, the phases and their briefs, the starting project, the explain questions without their keys, and the tests. What the room holds back goes under `heldBack`: the bugs, the explain keys, the reference, the chapter and the dossier. The Publisher serves it as its own file, `t/<held_hash>`, as it serves the hidden tests, and only the code that needs it loads it, never the room's views or the assistant. The patches and the wrong versions never ship. The Publisher gives the question the answer `fix` and its formats as bits.

## Apps and app tasks

An app is a backend someone else wrote, in a real framework, with no frontend. A task on it is a Codebase question in the track `apps` (shown as Apps, topic `backend`): a few bugs planted in the app, and sometimes a small feature to add. Writing an app is the expensive part, so one app serves many tasks. The schemas are `app.schema.json`, and the app task's parts of `codebase-question.schema.json` and `codebase.schema.json`; `jobs/verify/apps.py` checks both and builds the page.

```
apps/<app>/
  app.yaml                 id, title, summary, the frameworks it comes in, its decoys
  spring-boot/             the whole app in each framework, correct, with
    README.md              the API contract, as the real round's README is (data, like a statement)
  django/
  express/
  decoys/<id>/<stack>.patch  optional: a decoy fixed, for the decoy check

questions/codebase/<task>/
  question.yaml            as any Codebase question, with track apps, app and stacks
  statement.md             the brief
  codebase.yaml            formats, phases (each listing its test ids), bugs; no class, no names, no wrong versions
  start/<stack>.patch      the app -> the task's start: the bugs planted, a feature to add taken out
  fixes/<bug>/<stack>.patch  the start -> that bug fixed
  tests/<stack>/visible/<path in the project>   the framework's test files the candidate reads
  tests/<stack>/hidden/<path in the project>    more test files, sent at Finish or Submit
```

**The same app in each framework.** Spring Boot (Java), Django (Python) and Express (JavaScript) have the same API, the same seed data, and the same tasks and tests, the way a project comes in several languages. A task may come in fewer frameworks than its app.

**The reference is the app.** The start is made from it by a patch, so a task is a brief, a few small patches and some test files, and a fix to the app reaches every task. A patch applies with `patch -p1` inside the framework's folder, exactly, as a Codebase fix does.

**Tests are the framework's own.** JUnit's `@Test` methods, Django's `test_` methods, and the node test runner's `test()` and `it()` titles. A test's id is its name in kebab case (`createsANote`, `test_creates_a_note` and `'creates a note'` are all `creates-a-note`), so the frameworks agree, and the runner reports by the same rule. The test file is the contract: no expected output is written down anywhere else. Every test is in one phase, which `codebase.yaml` lists; a phase is fix or build and has a visible test. A bug names every test it breaks. A build phase has a test that fails at the start because the feature isn't there; another of its tests may pass already (an unknown note is not found before the endpoint exists either).

**The page** carries, for each framework, the start with the visible test files in it, marked read-only, and `README.md` as the file the room opens first; the phases with their visible test ids; the app's name and summary. The hidden test files go where hidden tests go, and the bugs and the app as the reference are held back. An app's project follows its own rules: up to 150 files, 2 MB and 12 folders deep, Java in packages, Python files that needn't import by name (a migration), and data files (settings, seed data, the README) beside the code.

**Decoys** are flaws off every task's path, which no test checks, as the real round's repository had. The brief may say the repository has issues unrelated to the task. A decoy with a patch is checked: the app with it fixed still passes every task's tests.

**What the check does** (`jobs/verify/apps.py`, in `local.sh check`): the schemas; the frameworks are the app's folders, each with a README; every start, fix and decoy patch applies exactly in every framework, and the fixes merge; the frameworks have the same tests, visible and hidden alike; the tests the phases and bugs name exist; no bug's held-back words are in the statement, the briefs, the visible tests' names or the comments the candidate reads; every project obeys the app rules; no outside site. In code only a web address counts, since `logger.info` reads like one. Then, with the framework runner, it runs: the reference passes every test, the start fails exactly the bugs' tests outside the build phases and some test of each build phase, each fix turns its own tests green and no others, and each decoy fixed breaks nothing. Without the runner those are skipped, and it says so.
