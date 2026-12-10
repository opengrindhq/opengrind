# OpenGrindRunner

`LocalCodeRunner` runs a candidate's code against a dossier's tests on the Mac, in Python 3, C++17, Java and JavaScript. This document holds what the code can't say: why it is built this way, what was measured, what surprised us, what was rejected and what is still missing.

Measurements are from the development Mac: Apple M5 Pro, 24 GB, macOS 27.0.1, Xcode 27.1 (Apple clang 21.0.0), Python 3.14.7 (Homebrew), Node 26.7.0 (Homebrew), OpenJDK 26.0.2.1 (Homebrew).

## Contents

- [Shape of a run](#shape-of-a-run)
- [Results the runner can't read](#results-the-runner-cant-read)
- [Starter code and what the harnesses accept](#starter-code-and-what-the-harnesses-accept)
- [The four harnesses](#the-four-harnesses)
- [Projects of several files](#projects-of-several-files)
- [Apps: tests in a real framework](#apps-tests-in-a-real-framework)
- [Errors the candidate reads](#errors-the-candidate-reads)
- [Comparison](#comparison)
- [Processes, limits and the watchdog](#processes-limits-and-the-watchdog)
- [The sandbox](#the-sandbox)
- [C++ build cache](#c-build-cache)
- [Toolchain detection](#toolchain-detection)
- [Measured numbers](#measured-numbers)
- [Surprises and dead ends](#surprises-and-dead-ends)
- [Rejected alternatives](#rejected-alternatives)
- [Limitations and next steps](#limitations-and-next-steps)
- [Debugging a harness](#debugging-a-harness)
- [Tests](#tests)

## Shape of a run

- **One process runs all the tests**, because a fresh JVM per test costs ~0.1–0.2 s each. When it dies mid-test, the runner knows which test from the last `start` record, explains the death and starts the harness again from the next test (the `START` argument). That gives a complete picture ("crashes on the empty input, passes the rest") for C++, where crashes are common and input-specific. After a timeout, a memory kill or an output kill it stops instead and marks the rest not run: those are usually systematic, and waiting 2 s for each of ten infinite loops helps nobody.
- **One result per test, with its outcome:** passed, wrong, error, timeout, memory, output or not run. Whatever happens, a run returns a result for every test it was given: a compile error, a refused project, an empty query, a missing toolchain or a cancel gives every test "not run", and a SQL timeout gives that test its timeout and the rest "not run" (Rejected: returning only the tests a SQL timeout reached, because its total is then wrong). Readers go by the outcome; the "Not run: …" text stays only to say why. A harness that reported nothing for a test gives it "not run": there was no verdict. Why a compile error came before any compiler saw the code (a project rule, nothing to run) is recorded with it, so the words shown are right for every language.
- **The `start` record makes per-test timeouts and crash attribution language-independent**: the supervisor knows which test was running when the process died without any timer inside the harness.
- **A test may carry its own limit** (a Codebase large test's `timeMs`). It replaces the per-test limit, with 2 s more for writing a long answer, and adds to the run's limit; a call the harness timed over it fails as timed out. Every other test keeps the runner's 2 s, and a run its 10 s.
- **Results go to a file, never to stdout**, so nothing the candidate prints can be mistaken for a result. The file is in the writable run directory, so code *could* write to it on purpose; the runner isn't a security boundary against the user's own code, and hiding it wasn't judged worth it.
- **Expected values never reach the candidate's process**; comparison happens in Swift.
- **Names are converted only in Swift** (`add_num` → `addNum`), so the four harnesses can't disagree. Design tests may spell operations either way, as judges commonly do; Swift rewrites them to the signature's spelling first.
- **Every harness exits at once after `done`** (`os._exit`, `process.exit`, `Runtime.halt`, `_Exit`), so threads, timers or static destructors the candidate left behind can't hold the run open or crash it.
- `starterCode(for:language:)` is static because the dossier module and the app need it without a runner, and it depends only on the signature.

## Results the runner can't read

Rejected: dropping a result line that `JSONDecoder` rejects, because its test then has no result, which makes the whole run `internalError` with no message: the app says "The runner failed" and the interviewer and the report are told the tool broke, for what was a wrong answer or even a correct one. What `JSONDecoder` rejects, measured:

- **Invalid UTF-8.** C++ writes the candidate's bytes as they are: a stray byte from char arithmetic, or debug output with `→` cut mid-character at the 8 KB capture limit (2 chances in 3 for pure 3-byte output).
- **Unpaired UTF-16 surrogates**, as `\udXXX` escapes. JavaScript's capture cut by code units, and a `split('').reverse()` of `"a😀"` produces them; Java's `charAt` reversal too. Python slices by code point and never does.
- **Numbers past `Double`'s range.** 309-digit integers decode (as doubles) while `2e320` doesn't. Python ints have no size limit: the classic wrong Coin Change II (loops swapped, counting orderings) returns a 1425-digit int on a bundled hidden test.
- **Arrays nested more than 512 deep** ("Too many nested arrays"), which fails the whole line before any key is read.

What happens now, at the one place every harness's output passes through (`ResultsLog`): invalid bytes and lone surrogate escapes become U+FFFD and the line is decoded again, which is what Java's byte-based capture already showed. A `case` line that still won't decode fails only its own test, with the reason. Every harness writes `event` and `index` first, which is how the index survives a body the parser gave up on. A run that ends `internalError` now always carries the first internal error as its message.

The harnesses also avoid producing such lines: Python turns an int outside int64 into a double while it fits and into `"<an integer with N digits>"` past that (json.dumps refuses ints over 4300 digits on 3.11+, which crashed the harness and discarded every result already collected); a Python value that still can't be written fails its own test instead of the run; JavaScript says the same for a BigInt past `Double`, uses `toWellFormed` (Node 20+) and doesn't keep half a surrogate pair at the capture cut; Java writes U+FFFD for a lone surrogate. C++ is left to Swift: fixing it there would mean UTF-8 validation in the runtime and a new cache key, for the same result.

## Starter code and what the harnesses accept

The starter follows the usual judge conventions, because that is what candidates have practised:

- **C++** takes lists by non-const reference (the usual convention; it also lets in-place problems work) and everything else by value. `long` is `long long` because that is `int64_t` on Darwin and what candidates write.
- **Java parameters** are arrays all the way down. **Java returns** are an array for a flat list of a primitive and a `List<…>` of boxed types otherwise. That matches the usual judges most of the time (`twoSum` → `int[]`, `groupAnagrams` → `List<List<String>>`, `letterCombinations` → `List<String>`), and a variable-length nested result is natural to build as `List`s.
- **Python** annotations use `typing.List`/`Optional`, imported only when used; **JavaScript** uses the usual JSDoc words, `character` included.
- Bodies are empty. Python gets `pass` so it parses; C++ and Java starters fail to compile until they return something (`-Werror=return-type`), as on the usual judges.
- `ListNode`/`TreeNode` definitions appear as comments; the harness provides the real types.

The starter is only a suggestion. Java (reflection on the generic parameter types) and C++ (template deduction on the member-function pointer) convert arguments to whatever types the candidate declared, so `List<Integer>` for `int[]`, `const vector<int>&`, `vector<long long>`, `unsigned` and so on all work. **Exception:** C++ design-problem *constructors* get the dossier's types, because a constructor can't be named as a member pointer.

## The four harnesses

Common choices:

- **A new instance per test** for function problems (`Solution` in Java and C++), as the usual judges do. Python and JavaScript module globals persist between tests in one launch; that matches them too.
- **Deep recursion is allowed**: about 100,000 frames pass in every language (tested). Infinite recursion becomes a readable error (`RecursionError`, `StackOverflowError`, `RangeError`, UBSan's "stack-overflow").
- **Non-finite doubles** travel as the strings `"NaN"`, `"Infinity"`, `"-Infinity"`, because JSON can't carry them and the actual value should still be visible.

### Python

- Executed in a namespace whose `__name__` is `"solution"`, so an `if __name__ == "__main__":` block of local test code doesn't run. Output printed at the top level is attached to the first test.
- Pre-loaded like a typical judge environment, but not with `from math import *`: that replaces the builtin three-argument `pow` with `math.pow` and breaks `pow(a, b, mod)`.
- Tests run on a worker thread with a 512 MB stack and a recursion limit of 200,000. Python 3.11+ doesn't use the C stack for Python-to-Python calls, but older Pythons (the Command Line Tools ship 3.9) do and would segfault before raising `RecursionError` on the default 8 MB.
- `sys.stdout`/`sys.stderr` are a capped in-memory writer with `buffer`, `encoding` and `errors` like a real text stdout: fast-output habits from competitive programming (`sys.stdout.buffer.write`) made a correct solution fail every test with `AttributeError`. Writes past the cap are dropped and flagged, so a print loop doesn't grow memory.
- `PYTHONHASHSEED=0`: set iteration order is the same on every run, so a run is reproducible.

### JavaScript

- The code runs as a classic script (`vm.Script.runInThisContext`), not a module: then `function`, `var`, `let`, `const` and `class` declarations are all reachable by name (`let`/`const`/`class` live in the script scope, not on `globalThis`, so the name is looked up by evaluating it), line numbers stay the candidate's, and `var twoSum = function…` (the usual judge starter form) works.
- Output is captured by patching `console.*` and `process.stdout/stderr.write`, not by redirecting file descriptors: Node's writes to a pipe are asynchronous on macOS and can arrive after the harness has moved on.
- `--stack-size` must stay below the real stack or deep recursion segfaults instead of throwing. Measured: `--stack-size=60000` without raising the OS stack segfaults (exit 139); with the 64 MB stack it throws `RangeError` at a depth of ~548,000. The harness uses the stack minus 6 MB.
- Numbers are doubles: a `long` above 2^53 loses precision on the way in, as on the usual judges.
- **Priority queues, as on the usual judges.** Their JavaScript environments preload `@datastructures-js/priority-queue` (v6) as globals, and candidates trained on them reach for `new MinPriorityQueue()` without thinking; without it, Kth Largest in JavaScript meant writing a heap by hand. The harness defines `PriorityQueue`, `MinPriorityQueue` and `MaxPriorityQueue` with the package's v6 API, written from its source (MIT; nothing copied). Lessons and choices:
  - **The package's ordering rule is "move `b` ahead only when `compare(a, b) > 0`"**, never "negative means first". Rejected: sifting on `>= 0` / `< 0`, because it breaks the boolean comparators that candidates' code often passes (`(a, b) => a > b`): 5 1 9 3 7 2 8 dequeued as 5 8 2 7 3 9 1.
  - `back()` is O(1) (tracked on enqueue/dequeue) because a solution reading it every step would otherwise time out here and pass on a judge. The package itself forgets the tracked element when everything left ties with it; ours doesn't, since no solution should depend on that bug.
  - v5's `enqueue(element, priority)` is not supported, as on the judges today; a v5 options object throws a `TypeError` saying so.
  - Every JavaScript starter names the classes in one comment line, because OpenGrind has no "environment" page. It names only the class names: the editor text counts as something the candidate said for the output filter, and a package path would read as "priority queue" and unlocked Kth Largest's locked phrase from the first keystroke.
  - Measured (Node 26.7, median of 7): 200,000 enqueues then a full drain take 24 ms with `MinPriorityQueue`, 50 ms with a compare function.
  - Rejected: a separate resource file (`require('./priority-queue.js')`), which would need a second file copied into every run directory for no gain; `@datastructures-js/queue` and `deque`, which nothing in the problem set needs yet.

### Java

- **Reflection, not generated code**: the method's *generic* parameter types decide each conversion, which is how both `int[]` and `List<Integer>` work. Return values are converted by runtime class.
- The candidate's file is named after the class the tests use, so `public class LRUCache` compiles. The usual judges' implicit imports go **on the same first line, without a newline**, so every line number stays the candidate's; duplicate imports are legal.
- The harness's `ListNode.java`/`TreeNode.java` are left out only when the candidate declares that class **at the top level**. The first check matched it anywhere: the starter's commented `class ListNode` skipped the harness's own and nothing compiled; then a nested `ListNode` inside an LRU cache (a common name there, `LRUCache.ListNode` to javac) did the same, with errors about harness code the candidate never saw.
- The harness is Java 11 source, so any JDK 11+ works.
- Tests run on a thread with a 64 MB stack ([measurement](#measured-numbers)); the heap is capped exactly with `-Xmx`.
- A Codebase phase may ask for a smaller stack (`stackMb`), so recursion that Python's limit stops fails in Java too. Tests of phases with different stacks are separate launches, merged back in order.
- javac runs with `-J-XX:TieredStopAtLevel=1 -J-XX:+UseSerialGC` (it is short-lived; C1 and the serial GC start it faster) and `-g` (local variable names in `NullPointerException` messages: "because `node` is null"). The run JVM keeps C2, because "large" tests are where it pays off; `-XX:-UsePerfData` skips the `hsperfdata` file nothing needs.

### C++

- `main.cpp` is `#include "solution.cpp"` plus a few generated lines, so every diagnostic keeps the candidate's file name and line numbers without mapping.
- **Types come from the candidate's declarations**: the generated code names only the member function, and template deduction does the rest. Arguments are built with a braced initialiser, which guarantees left-to-right order. Overloaded methods can't be deduced ("no matching function"), which is rare in interview code.
- No `<bits/stdc++.h>` in libc++, so the header lists the standard headers; POSIX headers are left out so they don't leak into the candidate's scope.
- Output is captured at the descriptor level (`dup2` onto a file per test), which catches `cout`, `printf` and `cerr` alike; stdout is unbuffered during tests so prints just before a crash survive it.
- Flags that change what the candidate sees:
  - `-D_LIBCPP_HARDENING_MODE=_LIBCPP_HARDENING_MODE_EXTENSIVE`, plus `opengrind_hardening.hpp` first in every compilation: `v[i]` out of range becomes an abort with libc++'s message. On its own, `EXTENSIVE` traps with `SIGTRAP` and *no message*; the header points its trap at the verbose abort. `DEBUG` prints the message without help, but it also checks the whole red-black tree on every `map` or `set` erase: 100,000 `set` erases took 10.6 s in `DEBUG` and 3 ms in `EXTENSIVE`, so a correct solution failed its 2 s limit.
  - The header leans on two libc++ internals (the include guard of `<__verbose_trap>` and the macro it defines). If they change, a failed check is a bare trap again: the app then says only that a library check failed, and a runner test (`aFailedLibraryCheckPrintsItsMessage`) fails. `_LIBCPP_ASSERTION_SEMANTIC` would be the proper switch, but Apple's libc++ rejects it as experimental.
  - `-fsanitize=undefined -fno-sanitize-recover=all`: signed overflow, division by zero, null member access are reported with the candidate's line. On arm64 integer division by zero doesn't trap at all (`sdiv` returns 0), so without UBSan it is silently wrong.
  - `-Werror=return-type`: a missing `return` is undefined behaviour that `-O2` turns into a crash or worse; judges report it as a compile error too.
- UBSan writes to its own log, not stderr (the candidate's output). It installs a SEGV handler, so a null dereference becomes a precise report and an *abort*, never a `SIGSEGV`; the runner reads the log.

## Projects of several files

A Build question is answered in several files. A project goes through the same run as one string: same harness, same limits, same sandbox, no new judge. Candidates design whatever they like behind one thin class, and the tests only ever talk to that class.

- **One string stays exactly what it was.** It becomes a project of one file, but the project rules aren't applied to it, `files` stays out of the spec and C++ gets no extra flag. A test holds the specs and run directories as they were before projects existed.
- **The path rules run twice.** Once before anything is written, so a bad project reads as the candidate's to fix. Again on every write, because a path can come from a draft on disk. The run directory also refuses any path that resolves outside itself.
- **Names the runner uses are reserved**, ignoring case. A project's `spec.json` would replace the tests, and the C++ crash reader deletes every `ubsan.*`. In Python no top-level file may share a standard library module's name: the workspace is first on `sys.path`, so a candidate's `json.py` would replace the harness's own import.
- **Errors name the file only when it isn't the entry**: "Line 4" stays "Line 4", and another file reads "models/spot.cpp line 4". Compilers print `./a.hpp` and `b/../a.hpp`, so paths are normalised before they are looked up.
- **A stage is a narrowed signature.** Every harness refuses to start when a method the signature names is missing, and C++ can't even compile the method table, so a method the candidate hasn't reached must not be in it. Running only one stage's tests needs nothing new: the run already takes a list of tests.

Per language:

- **Python.** The entry is still run as a script, because that is what gives it the prelude, its own line numbers and a `__main__` block that doesn't run. It is now also registered as the module `solution`: without that, a dataclass with `from __future__ import annotations` raises `AttributeError` when it looks itself up. Other files are plain imports and don't get the prelude. A file that fails to parse is reported as a compile error naming that file, not as a load error at the import line.
- **JavaScript.** The entry stays a classic script so its top-level classes are reachable by name; other files are CommonJS. `module.exports` in the entry is ignored rather than an error, when the project has more than one file.
- **Java.** All files sit in one folder and the default package. The harness finds the thin class by its plain name, `javac` is given one folder, and a stack frame only has a base name, so flat files need no mapping at all. The implicit imports go on the first line of every file.
- **C++.** The entry is included by `main.cpp`; every other `.cpp` is its own unit and is linked in. `-iquote .` lets a header be included by its project path from any folder, and doesn't upset the precompiled runtime (tested: the cache entry survives a project build).

## Apps: tests in a real framework

An Apps question is a task on a backend app in Spring Boot, Django or Express, and its tests are the framework's own test files. `LocalCodeRunner.run(app:stack:tests:)` runs them and returns one `AppReport` (compiled or not with each error's file and line; each test's id, outcome, message, file, line and time; how the run ended). It is a separate path from the harness runs above: no spec, no comparator, no relaunch past a crash. `AppReport` lives in Core so a Codebase session can read it: the session calls `run(app:framework:tests:)`, the `CodeRunner` port's own entry, which names the stack by its word in `formats/stacks.json`.

- **The stacks are a format**, `formats/stacks.json`: each framework's language, oldest runtime, limits and packages. To move to a newer release, change its line in `jobs/apps/lock.py` (`LINES`), run `python3 jobs/apps/lock.py <stack>` (Gradle for Spring Boot, npm for Express, the network for all), then `jobs/verify/formats.py` and `jobs/local/local.sh sync` for the Mac's bundled copy.
- **Packages are downloaded once** by `PackageStore` into `~/Library/Application Support/OpenGrind/packages` (Windows: `DataHome`'s `packages`), checked by size and SHA-256, and unpacked: jars as they are, every wheel into one `site` folder, every npm tarball at its `node_modules` path. A folder is read only when its `ready` file holds the list's hash. `jobs/verify/apps_run.py` keeps the same layout in `~/.cache/opengrind-packages`, and the Mac tests use that folder too, so a Mac downloads them once.
- **Nothing runs a build tool.** Java: `javac --release <minimum> -parameters -proc:none` over `src/main/java` and `src/test/java` with an @argfile (the classpath is too long for a command line on Windows), the resources copied beside the classes, then JUnit's console launcher with `--select-class` for each test file and `--reports-dir`, whose XML is read. Django: `shared/harness/apps/django_runner.py`, copied into the run's `.opengrind` folder, sets Django up with the project's settings (an in-memory SQLite database; MD5 passwords when the settings name no hasher) and runs the test modules in its own process. Express: `node_runner.mjs` imports the test files into its own process and `node_reporter.mjs`, given as `--test-reporter`, collects the outcomes; `node_modules` in the run folder links to the package folder (a junction on Windows).
- **What the sandbox needed.** Java on macOS ignores `TMPDIR`, so `-Djava.io.tmpdir` points into the run folder; without it Mockito can't write its agent jar and every Spring test fails. Mockito's inline mocks attach an agent at their first use, which starts a process; `-javaagent:mockito-core.jar` gives it one at start-up instead. A JDK newer than Byte Buddy knows needs `-Dnet.bytebuddy.experimental=true`. `node --test` starts a process per file, which the test sandbox forbids, hence the in-process runner. Tests call the app with `light-my-request`, so no test opens a port; a test that tries to listen, or to start a process, fails (`AppRunTests`). Spring's startup host lookup did no harm under `deny network*`: nothing more was needed. Every run gets `user.timezone=UTC` (Java) or `TZ=UTC`, and Java `en-US`, so dates read the same on every machine.
- **What the code prints comes back** (`AppReport`'s `output`, on each test and on the run). Java: JUnit's console launcher captures each test's stdout and stderr into its XML report (`junit.platform.output.capture.*`) and still prints them, so `run.log` is the run's whole output. The project's own packages (two names deep, from `src/main/java`) log at INFO, as a Spring Boot app does by default; the rest stays at WARN, and Spring's start-up summary is off. Django: our runner keeps what is written while each test runs (logging's handlers on stdout or stderr included) and writes it through too. Express: node:test's `test` and `it` are wrapped before any test file loads, so each test's function runs in an `AsyncLocalStorage` store named for it (its `fullName`, Node 22.3 and later); tests that run at once and late callbacks keep their own output, and a write outside every test is the run's only. Java runs with stdout and stderr in UTF-8, which Windows' console default isn't. `FrameworkRun.withoutNoise` drops what the runtime prints on its own (the JVM's warnings about libraries, Spring's test set-up before logging starts, JUnit's closing summary, Django's "System check identified no issues", Node's experimental-feature notes) and turns MockMvc's dump of a failed request, which `@AutoConfigureMockMvc` prints, into one line with the response's status and body, and a test's output is cut at 200 lines or 16 KB, the run's at 2,000 lines or 128 KB, with a last line saying how many lines were cut. `jobs/verify/apps_run.py` does the same. A report from before has no output and reads as one with none. A run that held hidden tests (Finish, Submit) keeps only the first line of what stopped it (`CodebaseAppRun.withHiddenTests`): the rest is the end of the run's output.
- **Running an app's tests by hand.** `python3 jobs/verify/apps_run.py <stack> <project folder> <test file>...` prints the report; `OPENGRIND_KEEP=1` keeps the run folder. Through the app's own code: `OPENGRIND_APP_PROJECT=<folder> OPENGRIND_APP_STACK=<stack> swift test --filter AppRunTests/anAppProject` runs every test file in the folder.
- **An app project's own rules**: up to 150 files, 2 MB and 12 folders deep, and no `.opengrind` or `node_modules` of its own.

Measured on the development Mac (in the sandbox, packages already here): the Spring Boot sample compiles in 0.5–0.6 s and its four MockMvc tests run in 1.7–2.2 s; the first Spring Boot app's 12 tests compile in 0.9 s and run in 2.9 s; the Django sample runs in 0.5 s, the Express sample in 0.1 s. A first fetch of the packages takes about 4 s for Spring Boot (90 jars, 66 MB), 1.5 s for Django (4 wheels, 8.7 MB) and 1 s for Express (70 tarballs, 0.8 MB) on a fast line.

The Spring Boot list is the first app's own lock (`lock.py spring-boot --from <lock.json>`): Spring Boot 3.4.5 with JUnit's standalone console launcher, and the JUnit jars the launcher already carries left out. `lock.py spring-boot` alone resolves the newest of its line with Gradle instead.

On the Windows build VM (Arm64, in the AppContainer, JDK 25, Python 3.15, Node 26) every sample test passes; the Spring Boot sample compiles in 1.1–2.5 s and runs in 3–6 s, the first Spring Boot app's 12 tests run in 4 s, Django's sample in 0.8 s and Express's in 0.5 s. What differs there is in `docs/two-apps.md`.

Rejected: `NODE_PATH`, which ES modules ignore; `node:test`'s `run()`, which runs in-process only from Node 22.8 (`isolation: 'none'`) while the minimum is 20.

## Errors the candidate reads

These strings reach the interviewer models as well as the candidate, so they are short, start with what happened, and use the candidate's line numbers; errors in harness or generated code lose their location rather than point at code the candidate never saw. A crash is explained from the exit status, the sanitizer log, the test's output and the last 64 KB of stderr: Node prints ~7 KB of native stack trace *after* its "JavaScript heap out of memory" line, and an 8 KB tail missed it.

## Comparison

- Integers and doubles compare by value with a relative tolerance of 1e-9, so `2` equals `2.0` and `0.1 + 0.2` equals `0.3`. Nothing else is coerced: a Python function returning `1` for a `bool` problem fails, honestly. `[]` ≠ `null`.
- Unordered results are compared by sorting both sides on a canonical key, not by element matching: 200,000 elements compare in well under a second (tested).
- A custom test's answer is judged after the run, against the reference solution's answer on the same input, by the same comparison (`accepts`): the reference's answer isn't known when the person's run starts, since both run at once (`CustomTestRun`).
- A custom checker runs in one sandboxed `python3` for all cases: a dossier can be model-generated, and a checker that loops mustn't hang the app (20 s limit). A checker that doesn't load makes the run `internalError`, because that's the dossier's problem, not the candidate's.

## Processes, limits and the watchdog

`posix_spawn` directly, because Foundation's `Process` can't create a process group, close inherited descriptors or set limits:

- The child leads a new process group and every kill is `killpg(SIGKILL)`, which takes anything it started along with it (tested without the sandbox: a `sleep 30` the code started is gone after a timeout).
- `POSIX_SPAWN_CLOEXEC_DEFAULT`: the app's other descriptors, including its connections to the Claude API, must not reach the candidate's code.
- `POSIX_SPAWN_SETSIGDEF` for every signal: ignored signals survive `exec`, and apps commonly ignore `SIGPIPE`.
- A clean environment, so nothing from the app's (API keys, `NODE_OPTIONS`, `JAVA_TOOL_OPTIONS`, `PYTHONPATH`) reaches the candidate.

Resource limits can't be set through `posix_spawn`, and Swift can't `fork`, so a constant `/bin/sh -c 'ulimit …; exec nice -n 10 "$@"'` script sets them, with the values as positional arguments (nothing interpolated into shell text). Every step `exec`s, so the pid and the process group stay the same from the shell to the harness.

**The run is below the app.** The script nices it by 10, which everything it starts inherits: a compile or a busy test at the app's own priority can starve the voice's playback on a slow Mac. The Windows app does the same with a below-normal Job Object. Rejected: starting the child at utility QoS. On a busy Mac it starved the runs themselves (measured on a loaded Mac: the runner's timing tests failed every round with it, 23 to 27 failures or a hang, and passed every round with `nice` alone).

Limits and why:

- **CPU time** (`ulimit -t`) is 2 × the run limit + 5 s: a backstop so an orphaned infinite loop dies even if the app does. Java's JIT and GC threads use more CPU than wall time, hence the factor 2.
- **Stack** is 64 MB (the hard limit here is 65,520 KB). macOS sizes the main thread's stack from `RLIMIT_STACK` at `exec`; 300,000-deep C++ recursion works with it.
- **The first test gets 5 s extra** for JVM start-up on a busy machine.
- **Memory is polled**, every 5 ms, as the process group's physical footprint (`proc_pid_rusage` `ri_phys_footprint`, what Activity Monitor shows). macOS 27 doesn't just ignore `RLIMIT_AS`: `setrlimit` for `RLIMIT_AS`, `RLIMIT_DATA` and `RLIMIT_RSS` fails with `EINVAL`. Between polls a fast allocator overshoots: measured 343–371 MB at the kill for Python allocating 10 MB chunks against 320 MB, 294–323 MB for C++ against 288 MB.
- **Runtime allowances** on top of the candidate's limit, from measured empty-program peaks (Python 7–10 MB, Node 12 MB, JVM 20 MB, UBSan C++ 11 MB): Python 64 MB, C++ 32 MB, Node 160 MB (V8's young generation and the native stack deep recursion touches), Java 512 MB, because unwinding runaway recursion out of JIT-compiled frames is memory-hungry ([below](#measured-numbers)) and `-Xmx` already caps the heap exactly.

**Two runs at once.** The runner queues nothing: the caller decides. An interview's quiet checks are the one caller that could overlap a run the candidate cares about, so the engine cancels a quiet run when they press Run and starts none while theirs is going. Cancelling the calling task kills the child's process group within a few ms. A SQL question runs in this process, not a child: the judge has a stop flag that its progress handler reads, so cancelling interrupts the query in progress and skips the tests after it. Before, a cancelled SQL run went on for up to 2 s a test beside the candidate's own run. A cancelled run of either kind returns `internalError` with the message `cancelled`.

## The sandbox

`sandbox-exec -p` with a profile that starts from `allow default` and denies network, file writes outside the run directory, and process creation (allowed for compilers, which start the linker). A deny-by-default profile would have to enumerate everything each runtime touches at start-up (dyld, frameworks, Mach services, the JVM's CDS archive, ICU data for Node, the SDK for clang) and would break on the next OS or toolchain update. The threat model is the user's own code: infinite loops, memory blowups, accidental writes, code that phones home; not malware.

The profile is passed inline rather than as a file in the run directory, because the candidate's code may write there and a profile it rewrote would apply to the next relaunch. The run directory's path goes through `realpath(3)`: the sandbox matches real paths (see surprises).

Measured, sandboxed, on this Mac:

| Attempt | Python 3.14 | Node 26 | Java 26 | C++ (run) |
|---|---|---|---|---|
| TCP connect to 1.1.1.1:80 | `PermissionError` (EPERM) | `EPERM` | `SocketException: Operation not permitted` | `connect` → EPERM |
| DNS lookup | fails (`gaierror` 8) | — | — | — |
| `bind`/`listen` on 127.0.0.1 | EPERM | — | — | — |
| Write to `~` or `/tmp` | EPERM | EPERM | `FileNotFoundException (Operation not permitted)` | `fopen` → EPERM |
| Write in the run directory | works | works | works | works |
| Start a process | `fork` and `subprocess` → EPERM | `spawnSync` → EPERM | `ProcessBuilder.start` fails | `fork` → EPERM |
| Read `/etc/hosts` | works | — | — | — |
| JIT | — | works | works (C1 and C2) | — |
| Threads | works | `worker_threads` work | works | — |

Without the sandbox the same probe connects, writes to `~` and `/tmp`, and forks. The sandbox test counts only EPERM as "denied", so an offline Mac can't make it pass. If `sandbox-exec` is missing or can't apply a profile (it can't inside an App Sandbox container), runs go ahead with the limits only, by design. `sandbox-exec` has been deprecated for years and still works on macOS 27.

## C++ build cache

A C++ run was ~1.4–1.6 s, nearly all compilation. Measured with `-ftime-trace` and by elimination (best of 3–4 runs, two-sum):

| Build | Time |
|---|---|
| Full: `-O2` + UBSan + hardening, compile and link | 1.35 s |
| Without UBSan | 1.01 s |
| `-O0` + UBSan | 0.80 s |
| Parse only (`-fsyntax-only`) | 0.90 s |
| Link only | 0.07 s |
| With the runtime header precompiled, compile and link | 0.81 s |
| With PCH, compile only | 0.47 s (backend 0.41 s, of which optimisation 0.27 s) |
| With PCH, `-O0`, compile only | 0.19 s |

Parsing the standard headers is two thirds of the time, and most of the rest is optimising the runtime's own non-template code, identical in every build. So the runtime is split into a precompiled header and an object file compiled once. A warm C++ run went from a median of 1.59 s to 0.42 s; building the cache costs ~1.07 s once, and `warmUp(.cpp)` lets the app do it when the candidate picks C++.

What matters:

- **One set of flags** for the PCH, the object and the solution: a PCH only loads into a compilation with the same language options.
- **The header is written once and never overwritten**: clang records its path, size and mtime in the PCH and refuses the PCH if they change, so even rewriting identical content invalidates it. It is created with `link(2)` (atomic, never replaces); PCH and object are built under unique names and `rename(2)`d into place, object first.
- **Concurrent first runs share one build**, keyed by the entry's path (keyed by toolchain alone, runners with different cache directories shared a build, which a test caught).
- **A damaged cache never shows up as the candidate's compile error**: if a compile with the cache fails and clang names the `.pch` or `.o` ("input is not a PCH file", "has been modified since the precompiled header was built"), the entry is deleted and the solution is compiled from source (tested by overwriting the PCH with garbage).
- `-include`, not `#include "opengrind_runtime.hpp"`: with an explicit include, the PCH's header and the include are different files, and `#pragma once` doesn't deduplicate across files.

Java didn't get the same treatment: javac's ~0.35 s is JVM start-up and warm-up, not proportional to source size.

## Toolchain detection

An app started from the Dock gets `PATH=/usr/bin:/bin:/usr/sbin:/sbin`, with neither Homebrew's tools nor a real Java, so detection searches itself (44–89 ms for all four in parallel). Quirks it works around:

- `/usr/bin/python3` and `/usr/bin/clang++` are stubs that open an installer dialog when the Command Line Tools are missing, so they're tried only when `xcode-select -p` reports a developer directory that exists. System directories come last so the CLT's Python 3.9 never shadows a newer one.
- `/usr/bin/java` exists on every Mac and is a stub ("Unable to locate a Java Runtime"; this Mac has no system-wide JDK). Homebrew's JDK home is `…/libexec/openjdk.jdk/Contents/Home`; the shorter `…/libexec/openjdk` is not one. A JRE won't do: `javac` is needed.
- The real `clang++` (`xcrun --find`) is called directly, so `xcrun` doesn't run on every compile.
- A probe that doesn't answer is not a missing tool. Each probe gets 15 s, then 45 s more; one that still hasn't answered marks its language "not checked", and the sandbox "unknown". Such a look isn't kept, so the next caller looks again.

## Measured numbers

Sequential runs, two-sum with three small tests, warm (median of 5 after one discarded):

| Language | Run | Notes |
|---|---|---|
| Python | 50 ms | |
| JavaScript | 51 ms | |
| Java | 416 ms | javac is most of it (~0.35 s) |
| C++ | 417 ms | with the build cache; 1.59 s median without; first `warmUp` 1.07 s |

A run with 50 trivial tests costs about the same as one with one test (Python 44 vs 45 ms, Java 470 vs 432 ms).

UBSan slows a tight, vectorisable loop a lot (16 ms → 225 ms for 200 passes over 1M ints) because overflow checks block vectorisation. It doesn't change which complexity class a "large" test separates (O(n log n) vs O(n²) at n = 10⁵ differ by 10⁴, not 14×), but per-test times shown for C++ are inflated by it.

**Java runaway recursion** (peak footprint, `/usr/bin/time -l`, 1 to 4 `StackOverflowError`s on one thread):

| Thread stack | Peak footprint | Time to `StackOverflowError` |
|---|---|---|
| 128 MB | 889–898 MB | ~0.4 s |
| 64 MB | 460 MB | 0.1–0.18 s |
| 32 MB | 240 MB | 0.04–0.09 s |
| 128 MB, `-Xint` | 155 MB | ~0.09 s |
| no recursion | 21 MB | — |

Unwinding a stack overflow out of JIT-compiled frames costs about seven times the stack size; interpreted, about 1.2 times. With 128 MB (the first choice) the second runaway recursion in a run tripped the memory watchdog (785 MB). 64 MB holds several hundred thousand frames and stays under the Java allowance.

## Surprises and dead ends

- **`setrlimit(RLIMIT_AS / RLIMIT_DATA / RLIMIT_RSS)` fails with `EINVAL` on macOS 27**, not just "is ignored".
- **`URL.resolvingSymlinksInPath()` strips `/private`**: `/private/var/folders/…` comes back as `/var/folders/…`, which the sandbox (matching real paths) wouldn't match. `realpath(3)` is used instead.
- **UBSan turns a `SIGSEGV` into an abort**, so "exit by SIGSEGV" never happens for C++; the sanitizer log has to be read.
- **On Windows a stack overflow can end as an access violation.** UBSan has no handler there; the runner reads the exit code, `STATUS_STACK_OVERFLOW`. Only a few KB of stack are left when it is raised, and the dispatch, the unhandled-exception filter and error reporting run on them: a handler that needs 12 KB after the overflow ends the program with `STATUS_ACCESS_VIOLATION` (measured on the build VM), and CI's x64 runners did so now and then on their own (3 of the last 100 CI runs). So the harness keeps 64 KB back (`SetThreadStackGuarantee`) and its first vectored handler ends the program with the overflow's code at once.
- **libc++ hardening `EXTENSIVE` traps silently**; only `DEBUG` prints the failed check.
- **Node's out-of-memory report** is followed by ~7 KB of native stack trace and ends with `SIGABRT`.
- **`posix_spawn_file_actions_addchdir_np`** is deprecated in macOS 26 for the POSIX 2024 `posix_spawn_file_actions_addchdir`, which doesn't exist before 26; the new one is used when available.
- **A clang PCH can't survive its header being rewritten**, even with identical content, and can't be built in a temporary directory and moved (it records the absolute path).
- **"Does the candidate define `ListNode`?" failed twice in Java**: on the starter's commented `class ListNode`, then on a nested one. A test now fills every starter with default returns and runs it.
- **An early version timed the Java constructor with the method**; `ms` now covers only the candidate's code.
- **`JSONDecoder` is stricter than every harness's JSON writer** ([above](#results-the-runner-cant-read)), and a decode failure must never be invisible: C++ bytes, JavaScript/Java surrogates and Python big ints were each the same silent drop.
- **`io.TextIOBase` has no `buffer`, and its `encoding` is `None`**, so a replacement `sys.stdout` built on it isn't a full stand-in.
- **`json.dumps` raises past 4300 digits** (Python 3.11+'s int-to-string limit), and so does `str()`.
- **`JSONEncoder`'s key order changes from run to run**, so a stored spec.json can only be compared after parsing it.
- **A traceback can be 200,000 frames long.** Resolving a path for each frame of a runaway recursion in another file would outlast the test's time limit, so the harness remembers each path it has resolved.

## Rejected alternatives

| Option | Why not |
|---|---|
| Docker, Apple `container`, a cloud judge | Start-up time, extra dependencies, network. |
| Foundation `Process` | Can't create a process group, can't close inherited descriptors, no hook for rlimits. |
| `fork` + `setrlimit` in Swift | `fork` is unavailable in Swift and unsafe in a multithreaded process anyway. |
| Limits set by each harness | Java and Node can't set their own limits; one shell wrapper covers all four. |
| `RLIMIT_AS` / `RLIMIT_DATA` for memory | Rejected by the kernel (`EINVAL`). |
| Timers inside each harness for per-test timeouts | Java can't stop a thread safely, synchronous JavaScript can't be interrupted, and Python's `signal.alarm` only works on the main thread. |
| One process per test | ~0.1–0.2 s of JVM start-up per test; relaunch-on-crash gives the same isolation where it's needed. |
| Results on stdout with markers | The candidate's prints could corrupt them; Node's pipe writes are asynchronous. |
| Expected values inside the harness | The candidate's process could read them, and four comparison implementations would have to agree. |
| Generated, statically typed Java and C++ harnesses | One fixed native type per `ValueType` would reject `List<Integer>` when the starter says `int[]`, `const vector<int>&`, `vector<long long>`, and so on. |
| AddressSanitizer for C++ | Slower compiles and runs and a much larger footprint that would need its own watchdog rules; what it catches beyond libc++ hardening is rarer in interview code. Judges commonly use ASan; this is the main gap. |
| `-O0` for faster C++ compiles | With the cache, `-O2` costs ~0.3 s more; "large" tests exist to tell complexity classes apart and `-O0` blurs that. |
| A precompiled header without the runtime object | 0.81 s instead of 0.42 s. |
| A persistent javac or compile server | A long-lived JVM in the app for ~0.3 s per Java run; not worth the lifecycle management yet. |
| Java's single-file source launcher | Saves one JVM start (~0.1 s) but mixes compile errors into runtime output and still pays javac's warm-up. |
| JavaScript as a CommonJS module with an appended `module.exports` line | An unterminated comment at the end of the code would swallow the line. |
| `node --check` before running | An extra process; `vm.Script` reports the same `SyntaxError`. |
| Python `-I` (isolated mode) | Drops user site-packages a candidate might import; the clean environment already removes `PYTHONPATH`. |
| A deny-by-default sandbox profile | Fragile across OS and toolchain updates, for little gain under this threat model. |
| Stopping at the first failing test (as judges do) | For an interview the shape of the failure ("only the empty input crashes") is the useful part. |
| Coercing return values to the declared type (`1` → `true`) | Hides real mistakes. |
| `sys.set_int_max_str_digits(0)` for huge Python ints | Changes the candidate's environment, and `JSONDecoder` still rejects numbers past `Double`. |
| `\u00XX` escapes for C++'s non-UTF-8 bytes | Turns a stray byte into a Latin-1 character, which could make a buggy return compare equal to an expected `"é"`. |
| Marking an unreadable result as an internal failure | It's almost always the candidate's value (too big, too deep), so it fails that test like an exception would. |
| Skipping the harness's `ListNode.java` and retrying the compile on "duplicate class" | A second javac (~0.35 s) on every such run, to fix what a brace-depth check fixes for free. |
| Joining a project's files into one before compiling | Line numbers need mapping back, Java allows one public class per file, and C++ headers stop meaning anything. |
| A separate judge for design questions | The class signature and its list of operations already cover it, and a second judge would have to agree with the first in four languages. |
| Importing the Python entry as a module | It would lose the prelude unless text were added to it, which moves every line number. |
| Java packages and subfolders | The harness loads the class by its plain name and frames carry only a base name. A package line in an interview answer buys nothing. |
| `-I .` for C++ headers | A project's own `math.h` would replace the C header. `-iquote` only affects `#include "..."`. |
| ES modules in JavaScript | The entry has to stay a classic script for its classes to be reachable by name, and a script can't `import`. |

## Limitations and next steps

- **Reads are not sandboxed**: the candidate's code can read any file the user can. Acceptable for the user's own code; a profile denying reads of `~` (except the toolchains) is possible if the runner ever runs code the user didn't write.
- **DNS** fails under the sandbox as a side effect, but Mach lookups in general aren't denied, and neither are signals: deliberate code can kill the app (`os.kill(os.getppid(), 9)`), leave the process group to escape the timeout kill, or replace its own log with a FIFO to hang the runner. All need intent, which is outside the threat model; `(deny signal (target others))` and non-blocking log reads are the cheap hardening if that changes (review 30 Oct 2026, judged not defects).
- **The memory limit is approximate**: 5 ms polling overshoots by tens of MB on fast allocation.
- **C++ overloads** can't be called; Java picks the first method with the right number of arguments.
- **JavaScript numbers** lose precision above 2^53.
- **`ListNode`/`TreeNode` values are integers**; string-valued nodes would need a type parameter.
- **C++ `char`** is one byte: a non-ASCII character in a `char` test fails conversion with a clear message.
- **Python output through `os.write(1, …)`** bypasses the per-test capture and lands in the process's stdout file, which only counts towards the 16 MB limit.
- **A huge Python int is shown as its digit count**, not its value: past `Double`'s range there is nothing the comparator could use, and the candidate needs to see that it was huge, not which digits.
- **Java runs cost ~0.4 s**, mostly javac. Options: a warm javac in a long-lived JVM, or compiling the harness classes once (smaller gain).
- **The first C++ run** on a machine (or after an Xcode update) costs ~1 s extra unless the app calls `warmUp(.cpp)`.
- **App Sandbox**: if the app is ever App-Sandboxed, `sandbox-exec` stops working and toolchains outside the container are hard to reach; the runner would need an XPC helper.
- **Contract suggestions** (this module works around them):
  - `RunResult.Status.cancelled`: a cancelled run is `internalError` with message `cancelled` today.
  - A per-case failure kind on `CaseResult` (exception, crash, timeout, memory, notRun): today it's only in the wording of `error`.
  - `starterCode(for:language:)` on the `CodeRunner` protocol, if anything other than `LocalCodeRunner` ever runs code.

## Debugging a harness

Set `keepWorkDirectories: true` (and a known `workDirectory`): the run directory holds the spec, the results file and per-launch stdout/stderr logs, so a run can be replayed by hand from there (`python3 harness.py spec.json results.jsonl 0`, `node harness.js …`, `java -cp classes OpenGrindHarness …`, `./solution …`).

## Tests

A language whose toolchain isn't installed is skipped with `Test.cancel`, not failed, so a Mac without a JDK still passes. Test runners keep the C++ cache in `$TMPDIR/opengrind-test-cpp-runtime`, not in `~/Library/Caches`, so tests never touch the app's cache.
