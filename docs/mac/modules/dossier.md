# OpenGrindDossier

Proves and reads problem dossiers, the interviewer's preparation. The format OpenGrind uses for questions is in [catalog-format.md](../../catalog-format.md); the dossier is the Mac app's older, single-file form of it. This page keeps why the module is built this way, what was rejected, what was measured, and what is open.

## Schema

The schema was shaped for the in-app generator's structured output. The generator is gone (below); the schema stays, and the verifier and the tests still read drafts and dossiers against it.

Claude structured outputs compile the schema into a grammar. The rules (from the structured-outputs docs): `additionalProperties: false` everywhere; no `minimum`/`maximum`/`minLength`/`maxLength`; `minItems` only 0 or 1; no recursion; scalar enums; at most 24 optional properties and 16 union-typed properties per request. Grammar state resets between thinking and output, so adaptive thinking is unaffected.

How the awkward parts of `ProblemDossier` fit those rules, and why:

| Part | Expressed as | Why |
|---|---|---|
| Every property | required | Each optional property "roughly doubles a portion of the grammar's state space" and counts toward the 24. We have 0. Optionals are required-but-nullable, the documented way. |
| `Signature`, `CompareMode` | `anyOf` of closed objects, each with a `const` discriminator | Matches the encoding exactly. One object with every field nullable would also decode, but lets the model write inconsistent shapes. |
| Value types (`list<T>`, a recursive grammar) | an enum of the 23 canonical strings | A recursive grammar can't be a schema, and `pattern` support is partial and still admits strings that don't parse. Cost: generated signatures stop at `list<list<T>>`; hand-written dossiers can nest deeper. |
| Test `args` / `expected` (any JSON) | `jsonValue0…jsonValue3`: scalars plus arrays of the level below | Test values never contain objects (`ListNode`/`TreeNode`/design tests are arrays), and depth 3 covers `list<list<T>>` and design ops whose methods take a list. |

The draft schema has 11 `anyOf` nodes, or 15 counting each `$ref` use again (10 and 14 before the nullable `figures`) (the docs don't say which way they count, so tests require both ≤ 16). An earlier design carried each counterexample's arguments inside its wrong-approach check, a third use of `jsonValue3` that made 18. Making the counterexample a test id fixed that and turned out better anyway: the counterexample is then verified like any test and stays in the suite.

**Enum casing.** Structured outputs don't guarantee the capitalisation of enum and const strings, and one `"Medium"` would fail the whole decode, so case-insensitive matches are mapped back to the schema's spelling before decoding.

**Property order is lost.** Structured outputs generate properties in schema order, which would be a cheap way to make the model write solutions before tests. But `JSONValue.object` is a dictionary and serialisation sorts keys, so the model writes `clarifications`, `compare`, … `tests`, … `wrongApproaches`. With adaptive thinking (always on for Opus 5.5) the model plans first, so it matters less, but it is a loss. Fixing it needs an ordered object in `JSONValue` or a pre-serialised schema string in `ChatRequest`, both Core contract changes, so it is a proposal, not done.

**Why a draft, not a bare dossier.** The verifier needs two things that have no home in a dossier: large test inputs (tens of KB the model would have to write out token by token, and get wrong) and runnable implementations of the wrong approaches. The draft carries them as Python generators and naive implementations; neither is saved.

Rejected:

| Option | Why not |
|---|---|
| `args` as JSON in a string | Zero unions, but the output no longer decodes into `ProblemDossier`, and escaped JSON inside JSON is where models make mistakes. |
| A strict tool with forced `tool_choice` | Forced `tool_choice` is a 400 on Opus 5.5; structured output is the documented replacement. |
| Prefill `{` | A 400 on Opus 5.5, and incompatible with structured outputs. |
| Free-text types | The model writes `List[int]` or `int[]`, and nothing stops it. |
| The dossier over several requests | Each part needs the others (tests need the solutions, hints need the wrong approaches); one request with thinking is simpler and cheaper. |

## Verification

Tests are corrected from the optimal reference or dropped. Each detail of how is a choice:

1. **Tidy first.** Time plans that don't add up to 45 are rescaled; duplicate ids are renamed (ids are internal, so renaming is always safe); tests that don't fit the signature, or are over 256 KB, are dropped before anything runs.
2. **Generators return a JSON string** (`json.dumps(generate())`), because a string passes through every harness unchanged whatever the argument types; declaring the real types would make the harness convert `TreeNode`s and lists in ways that differ by type.
3. **Truth from the optimal references.** The first optimal reference that runs is the baseline: where it disagrees with a written value, its answer wins and the old value is kept in the report. Every other optimal reference must then agree with it, or the test is dropped as disputed (one of two "optimal" solutions is wrong and we can't tell which). A baseline timeout's warning names the reference and says it is the one that sets the expected values; the warning doesn't say "too big for the runner's limits", because that sends readers to shrink the test when the usual cause is an "optimal" reference that is really quadratic.
4. **Brute force as the independent check.** If a brute force disagrees on a corrected test, it is run against the model's original value too: if it agrees with that, two independent sources (the model's hand-traced value and a second implementation) contradict the optimal reference, and the test is dropped. This is the one place the verifier doesn't simply trust the optimal reference. A brute force that times out says how much it cross-checked ("17 of 20"), because the runner stops a batch at its first timeout.
5. **Wrong approaches.** A wrong answer on the counterexample confirms one. A right answer refutes it, and it is removed: a counterexample that turns out to work for the candidate is worse than none. A crash or timeout is inconclusive and keeps it with a warning, since the naive code may just be badly written. A finished dossier has no naive implementations, so its approaches are "unchecked" with no warning, because warnings on a bundled file would teach people to ignore warnings.
6. **Invariants** run last, on the result.

**Every comparison goes through the runner**, not a Swift comparator, so each follows the dossier's compare mode exactly as the candidate's code will be judged (float tolerance, unordered modes, custom checkers), and there is one implementation of comparison instead of two.

**Large tests run one per call** so one slow input can't time out the batch and hide the rest, and **runs are sequential**: parallel Python processes compete for CPU and turn a borderline large test into a spurious timeout, and verification takes only seconds.

**Slow references.** An optimal reference that needs more than half the per-test limit gets a warning: it passed, but a busy machine can push it over. Half, because the slowest optimal reference among the bundled problems takes 12 ms, so anything near a second is a mistake rather than a tight but honest test.

**Tests the runner never ran.** After a timeout the runner reports the rest of the batch as not run. Rejected: reading them as crashes by the words of their error (only "timed out" is recognised), because one small-test timeout then turns every later test into an error. The verifier reads each test's outcome rather than the words of its error (the runner gives every test one result), and a test missing from a run is not run, never a crash.

**The bar for shipping** (`--strict`) is stricter than "no errors": nothing corrected or dropped, every wrong approach of a draft confirmed, and no warnings except the load-dependent ones (slow or timed-out reference). Before, a refuted wrong approach (a warning, removed from the output) passed `--strict` with exit 0, and every problem agent had to prove the checks were live with deliberately broken drafts. Rejected: failing on every warning, because a reference at 1.1 s of a 2 s limit would then pass or fail with the machine's load, and a gate that flips with load gets ignored. The CLI prints the evidence (each reference's agreement and slowest test, each wrong approach's verdict), so "every wrong approach proven" is read off the output rather than inferred from the absence of warnings.

Rejected policies:

| Option | Why not |
|---|---|
| Trust the model's expected values | Models mis-trace tricky cases; that is why expected values come from running the reference. |
| Majority vote among references and the written value | Brute forces are written less carefully and time out on edge tests, so votes would be noisy. The optimal reference is the most-checked code in the dossier. |
| Brute force as the truth on small tests | Same reason, and it can't speak for large tests. |
| Drop every test the optimal reference disagrees with | Throws away coverage whenever the model mis-traced by one. |
| Drop wrong approaches whose check is inconclusive | A naive implementation that crashes says nothing about the idea. |

## Figures

Optional diagrams with the statement (format and rules: [catalog-format.md](../../catalog-format.md)).

- **In the schema as nullable** (`anyOf [array, null]`), not a plain required array: a hand-written dossier without the key must still validate, and `Codable` omits a nil optional. That made 11 `anyOf` nodes in the document and 15 with references expanded, one under the limit of 16. The next nullable field needs one taken away.
- **The verifier drops a figure that fails**, as it drops a test that can't run, rather than fail the dossier: a figure is optional and the statement reads without it. The drop is a warning, so `--strict` refuses the dossier.
- **Two word checks, not one.** The neverReveal phrases are the problem's own words for its insight. A figure can give the approach away in words nobody thought to lock ("left max", "the stack after step 3", "dp table"), so its words are also held to a fixed list of technique words, which statements aren't: a statement may need "sorted" or "table" in their plain sense, and the problem's own words are exempt.
- **The sanitiser lives in OpenGrindCore**, beside the model, so the invariants and the app's renderer share one allowlist; the renderer draws only the sanitiser's output.
- **The interviewer's prompt gets each figure's caption and alt text**, not its SVG: enough to answer "as the picture shows…", and a few dozen tokens instead of a few thousand.
- **The bundled builders check figure words with `leak_words`**, the Python mirror of the filter, and the Swift tests check them with the real one (`NeverRevealTests`), as for the rest of what the candidate sees.
## A story question's rooms

A system design question written as a story carries its lesson, interview and practice files in its page's `story` (format: `formats/story.schema.json`). `SystemDesignStory+Rooms` turns them into what the rooms already read, so the engine has one path: `interviewDossier` returns `story.dossier` when the story has both a lesson and an interview, and the chapter's dossier otherwise.

- **A Build question's story** is on `CatalogQuestion.buildStory`, for the solution reader only: the build already made its `chapter` and `dossier`. `shown(in:)` leaves out the sections other formats keep to themselves. A story this version can't read leaves the chapter.
- **Snake case kept.** The page keeps the files' own keys (`wrong_roads`, `held_back`, `say_instead`); the decoders name them. Numbers arrive filled in.
- **Figures by group.** A story names a picture as `fig@step`; the rooms name it as `fig:group`, the stage the map has reached at that step (`mapGroup`). The final stage is `diagram:all`'s last.
- **Not read:** a rubric dimension the dossier has no row for is skipped rather than guessed; a checkpoint's level is its place in the list.

## Library

- The library reads only built catalog folders (`--catalog-dir`, and the tests' fixtures). Ids must be slugs before any path is built, which also rules out `../`.
- No state: every call reads the directories, so a file dropped in by hand appears without a reload.
- **Every bundled problem runs in all four languages** (`BundledLanguagesTests`): the editor's language can change mid-interview, and a dossier's only reference is Python, so the test holds a hand-written correct solution per problem in C++, Java and JavaScript, against each starter's signature, and runs every test in each (about 8 s with the C++ runtime cached). A new bundled problem fails it until its three solutions are added. Kth Largest's JavaScript uses the preloaded `MinPriorityQueue`, as the starter promises.
- `NeverRevealTests` runs the real output filter over every bundled dossier: nothing said before a hint (clarification answers, probes, counterexamples, follow-ups) says a locked phrase as it will be heard, a `ListNode` starter's comment unlocks nothing once the starter is taken away, and no hint trigger or note counts minutes. The builders check the same with a Python mirror of the filter, so a bad draft is refused before the Swift tests run; the mirror can drift, the tests can't.

## File layout

Dossier files are written in declaration order with arrays of scalars on one line, so a test reads `"args": [[2, 7, 11, 15], 20]` and a 20,000-element test is one line. `JSONEncoder` alone can't: without `.sortedKeys` its key order changes between runs of the same process (one struct encoded three times came out `alpha, arr, zeta`, then `zeta, arr, alpha` twice), which would make every save a noisy diff; with `.prettyPrinted`, every array element gets its own line. A key missing from the order list sorts last, so a test checks every key the model can write is listed.

Quirk: `JSONEncoder` writes `2.0` as `2`, and `JSONValue` decodes `3.0` as an integer (Foundation decodes an integral number as `Int64`). A whole `double` argument round-trips as an integer, so harnesses convert by the declared type and comparisons are numeric.

## Loading speed

`JSONValue.init(from:)` can't ask a decoder what comes next, so it tried each kind in turn with `try?`, and each failed probe throws a `DecodingError` (a few µs, with its coding path and message). In the original order every integer cost one throw and every array four, so a dossier with a 20,000-value test took tens of milliseconds and the design problem (ops as arrays of one-element arrays) well over a hundred.

Two changes: dossier files are parsed once with `JSONSerialization` and that parse is handed to the decoder through `userInfo`, so each `JSONValue` reads its value by coding path instead of probing; and the probes elsewhere run in the order data needs (nil, Int64, String, array, Bool, Double, object; safe as long as Int64 stays before Double).

The traps in the conversion, each covered by a differential test against the original probe order:

| Trap | Handling |
|---|---|
| A boolean is an `NSNumber`, and `as? Int` reads `true` as 1 | Told apart by `CFBoolean` type, never by value |
| A number with a fraction or exponent arrives as a rounded `Double`, but `JSONDecoder` reads `9007199254740993.0` as that exact `Int64` | The `Double` is trusted only below 2^53. Converting any whole `Double` gets this wrong; the differential test catches it |
| Numbers too long for `Double`/`Int64` arrive as `NSDecimalNumber`, and `-1e400` as `-inf` | Handed to `JSONDecoder` |
| `JSONSerialization` accepts nesting deeper than `JSONDecoder`'s 512 | Nesting over 256 is handed to `JSONDecoder` |

Measured on the M5 Pro, median of 15 runs:

| File | `JSONSerialization` alone | Before (release / debug) | After (release / debug) |
|---|---|---|---|
| kth-largest-element-in-a-stream (417 KB, design) | 2.4 ms | 145 / 180 ms | 7.9 / 15 ms |
| best-time-to-buy-and-sell-stock (351 KB) | 2.1 ms | 73 / 77 ms | 8.0 / 13 ms |
| trapping-rain-water (358 KB) | 1.9 ms | 62 / 75 ms | 6.4 / 11 ms |
| coin-change (28 KB) | 0.1 ms | 0.37 / 0.38 ms | 0.41 / 0.31 ms |
| 20,000 integers (95 KB), `JSONValue.parse` | 0.6 ms | 13 / 23 ms | 1.3 / 3.1 ms |
| the same through plain `JSONDecoder` (reordered probes only) | | 13 / 21 ms | 2.8 / 2.7 ms |

A large dossier loads 9–18× faster in release. Most of what remains is `JSONDecoder` parsing the file a second time for the model's own fields; small files gain nothing.

Rejected:

| Option | Why not |
|---|---|
| Only reorder the probes | Enough for integer arrays (21 → 3 ms), not for the design problem's nested arrays (51 ms in debug) |
| A hand-written JSON parser | Has to reproduce `JSONDecoder`'s number rules exactly, a lot of code to get exactly right for a few milliseconds |
| Decode the model from a `JSONValue` with a custom `Decoder` | Several hundred lines for one call site; `userInfo` gets the same with the real decoder |
| Keep large test arguments out of the dossier file | They are the tests; the runner needs them, and the prompt renderer already leaves them out or abbreviates them |

## Measured

| What | Value |
|---|---|
| Draft / dossier schema (compact JSON) | 7.8 KB / 7.1 KB |
| `anyOf` nodes: in the document / with refs expanded / limit | 11 / 15 / 16 (10 / 14 before figures) |
| 20,000 integers as compact JSON | 108,895 bytes for `range(20000)`; ~110 KB for random values up to 10^4 |
| `opengrind dossier verify` on a bundled draft | ~1 s; slowest optimal reference 12 ms (coin-change-ii, `large-300-coins`) |

The test fixture's Python references were run under real Python 3.14 to confirm the Swift twins the fake runner uses match them (3,000 random cases for the optimal-versus-brute pair, the counterexamples and the generator wrapper); the same was done for the format's worked example.

## Limitations and next steps

- **Schema order is alphabetical** until `JSONValue` or `ChatRequest` can carry key order.
- **Type depth**: generated signatures stop at `list<list<T>>`; design methods can't take `list<list<T>>`.
- **Custom checkers** are only checked for a `def check(` line; their correctness is exercised indirectly, since every reference is judged through them.
- **An exponential brute force** times out on bigger edge tests; those count as inconclusive, so it can't false-alarm, but it checks less. `--strict` doesn't fail on it, so read the "cross-checked N of M".
- **Saved verification reports** need all their fields when decoded; nothing reads one back today (`--report` writes one for people). A reader would need defaults.
- **Duplicate tests** (the same arguments under two ids) aren't detected.
- **Topics name the technique.** They are hidden in the library by default and never shown in the room (docs/mac/ui.md).
- **The invariants match `neverReveal` literally; the output filter doesn't.** The filter folds inflections and short forms, so a statement that says "two pointers" for the phrase "two pointer" passes the invariant, and the interviewer then can't repeat that sentence. `NeverRevealTests` catches it for bundled dossiers only; checking with the filter's own matching in the invariants would close it.
