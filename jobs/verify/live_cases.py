"""Live try for the conformance set: runs the app records in a session, the learner's own code among them, and the
cases a client that performs try is held to.

The learner's code here is small code written for the set, walked line by line by run_cases' recorder by rule, so every value comes
from running it: a sum that stops one pass short, one that reads past the end and raises, one with nothing to step, a call that
divides at its bottom. None is a question of the catalog. Every expected answer comes from the reference's own Board (the trace
call, forget, args and the try cue are figure_reading.Board's), so a case is what the reference does. conformance.py writes the
files; this module only makes them. They are listed in the index's files, since formats/client.json names try (client 3).
"""
import copy

import figure_format as ff
import figure_reading as fr
import run_cases as rc
import run_reading as rr


# ---------------------------------------------------------------------------------------------------------------------------
# The learner's code, and the solutions it is tried beside, walked by rule.

def walk_learner_sum(nums, stop, test, solution="yours", error="IndexError: list index out of range"):
    """The learner's total(nums), whose loop runs stop passes: fewer than len(nums) misses the last items, more reads past the end
    and raises there (formats/figure.json steps.stops)."""
    r = rc.Rec(solution, test, "total", {"total": {"index": {"i": ["nums"]}}})
    o1 = r.new("list", items=nums)
    r.line(2, enter={"fn": "total", "text": rc.call_text("total", nums), "args": [["nums", o1]]}, set={"s": 0})
    s = 0
    for i in range(stop):
        r.line(3, loop=i, set={"i": i})
        if i >= len(nums):
            r.frames.append({"line": 4, "read": ["s"], "error": error})
            out = r.trace(None)
            out.pop("result")
            return out, None
        s += nums[i]
        r.line(4, set={"s": s}, read=[f"o1[{i}]", "s"])
    r.line(3)
    r.ret(5, s)
    return r.trace(s), s


def walk_learner_closed(nums, test):
    """The learner's total(nums) as one call of a builtin: no loop and no call made twice, so nothing to step."""
    r = rc.Rec("yours", test, "total")
    o1 = r.new("list", items=nums)
    r.line(2, enter={"fn": "total", "text": rc.call_text("total", nums), "args": [["nums", o1]]}, read=["nums"])
    r.ret(2, sum(nums))
    return r.trace(sum(nums)), sum(nums)


def walk_learner_loop(k, stop, test):
    """The learner's down(k), a loop that adds 1 to stop: with stop one less than k it is one pass short."""
    r = rc.Rec("yours", test, "down")
    r.line(2, enter={"fn": "down", "text": rc.call_text("down", k), "args": [["k", k]]}, set={"s": 0})
    s = 0
    for i in range(stop):
        r.line(3, loop=i, set={"i": i})
        s += i + 1
        r.line(4, set={"s": s}, read=["i", "s"])
    r.line(3)
    r.ret(5, s)
    return r.trace(s), s


def walk_learner_rec(k, test):
    """The learner's down(k) that calls itself and, at k 0, divides by k: the run stops with the error, three calls deep or more."""
    r = rc.Rec("yours", test, "down")

    def down(n):
        r.line(2, enter={"fn": "down", "text": rc.call_text("down", n), "args": [["k", n]]}, read=["k"])
        if n == 0:
            r.frames.append({"line": 3, "read": ["k"], "error": "ZeroDivisionError: division by zero"})
            raise ZeroDivisionError
        down(n - 1)

    try:
        down(k)
    except ZeroDivisionError:
        pass
    out = r.trace(None)
    out.pop("result")
    return out, None


def walk_find(nums, target, solution, test):
    """A search by index: find(nums, target) is the first place target stands, or -1."""
    r = rc.Rec(solution, test, "find", {"find": {"index": {"i": ["nums"]}}})
    o1 = r.new("list", items=nums)
    r.line(2, enter={"fn": "find", "text": rc.call_text("find", nums, target), "args": [["nums", o1], ["target", target]]})
    for i in range(len(nums)):
        r.line(3, loop=i, set={"i": i}, read=[f"o1[{i}]", "target"])
        if nums[i] == target:
            r.ret(4, i)
            return r.trace(i), i
    r.line(3)
    r.ret(5, -1)
    return r.trace(-1), -1


def recorded(trace, args, expected):
    """A run as the trace call brings it: no walk (formats/board.schema.json run)."""
    return {"solution": trace["solution"], "test": trace["test"], "args": args, "expected": expected, "trace": trace}


# ---------------------------------------------------------------------------------------------------------------------------
# The questions: each a small one written for the set, with the runs its page holds when it opens.

def question():
    """A sum over a list, with two examples, whose stored run is the right solution on the first."""
    tests = {"example-1": {"args": {"nums": [2, 7, 1]}, "expected": 10}, "example-2": {"args": {"nums": [5, 1, 4]}, "expected": 10}}
    q = rc.question({"nums": "list<int>"}, tests, ["sum-by-index"])
    trace, s = rc.walk_sum(tests["example-1"]["args"]["nums"])
    return q, rc.stored_run(trace, tests["example-1"]["args"], s)


def question_wrong():
    """A sum with a wrong idea that stops one pass short, walked on its counterexample, and the right solution on an example. The wrong
    idea's run is listed first, so the first run that is no wrong idea is the second."""
    nums = [5, 1, 4]
    tests = {"wrong-trap": {"args": {"nums": nums}, "expected": 10}, "example-1": {"args": {"nums": [2, 7, 1]}, "expected": 10}}
    q = rc.question({"nums": "list<int>"}, tests, ["sum-by-index"], ["stops-short"])
    wrong, _ = walk_learner_sum(nums, len(nums) - 1, "wrong-trap", "stops-short")
    right, s = rc.walk_sum(tests["example-1"]["args"]["nums"])
    return q, [rc.stored_run(wrong, {"nums": nums}, 10), rc.stored_run(right, tests["example-1"]["args"], s)]


def question_down():
    """A function that calls itself, summing 3 + 2 + 1, whose stored run is stepped a call each."""
    q = rc.question({"k": "int"}, {"example-1": {"args": {"k": 3}, "expected": 6}}, ["calls-itself"])
    trace, s = rc.walk_count_down(3)
    return q, rc.stored_run(trace, {"k": 3}, s)


def question_find():
    """A search with two parameters and two examples, both with a stored run, so a try can name one and take the other from the test."""
    tests = {"example-1": {"args": {"nums": [2, 7, 1, 8], "target": 7}, "expected": 1},
             "example-2": {"args": {"nums": [4, 9, 3], "target": 3}, "expected": 2}}
    q = rc.question({"nums": "list<int>", "target": "int"}, tests, ["find-first"])
    runs = []
    for test, t in tests.items():
        trace, out = walk_find(t["args"]["nums"], t["args"]["target"], "find-first", test)
        runs.append(rc.stored_run(trace, t["args"], out))
    return q, runs


def can_of(c):
    """The verbs of a client that performs run, step and try."""
    return list(c.CLIENT["verbs"]) + [v for v in ("run", "step", "try") if v not in c.CLIENT["verbs"]]


def opened(c, q, stored, before=(), room="lesson"):
    """A board opened on the question with the runs its page holds, and the runs the trace call brought earlier, each held."""
    session = rc.session(c, q, list(stored), room)
    board = fr.Board(session, can=can_of(c))
    for run in before:
        assert "held" in board.trace(run), "a run before the case is held"
    return session, board


def held_of(c, q, stored, run):
    """A recorded run as the page holds it, with the walk its trace call gave it."""
    _, board = opened(c, q, stored)
    assert "held" in board.trace(run)
    return board.session["runs"][-1]


# ---------------------------------------------------------------------------------------------------------------------------
# The trace call.

COMPARE = ("A runner holds a client that performs try (formats/client.json with it). session opens the board as runs/ has it; before is "
           "the runs the trace call brought earlier, each held; then the case's own call: run, a trace call bringing that run, or "
           "forget. out is {held, holds}: the page's held answer, the run it now holds as facts.runs lists one with its walk, and the "
           "runs it holds after, as [solution, test] in order; or {refuse}, compared by code and at, when it holds nothing new; or "
           "{error}, compared by code, when the run does not pass the schema, or {holds} after a forget. A run replaces the held run of "
           "its solution and test and no other, the learner's runs on two tests included; the host sends forget before the runs of a new "
           "code run, so a run of yours with no walk is chosen afresh then (board.json). Nothing is drawn.")


def trace_file(c):
    q, stored = question()
    nums = q["tests"]["example-2"]["args"]["nums"]
    short, _ = walk_learner_sum(nums, len(nums) - 1, "example-2")
    raises, _ = walk_learner_sum(nums, len(nums) + 1, "example-2")
    closed, _ = walk_learner_closed(nums, "example-2")
    long_nums = [(i * 3) % 10 for i in range(ff.LIMITS["strip-cells"]["lesson"] + 1)]
    long_trace, _ = walk_learner_sum(long_nums, len(long_nums) - 1, "example-2")
    given, given_out = rc.walk_sum([7], test="given")
    yours_given, _ = walk_learner_sum([4, 4], 1, "given")
    yours_short = recorded(short, {"nums": nums}, 10)
    held_short = dict(yours_short, walk=ff.choose_steps(short))
    cases = []

    def case(what, run=None, before=(), forget=None, question_=None):
        q_, stored_ = question_ or (q, stored)
        s, board = opened(c, q_, [stored_] if isinstance(stored_, dict) else stored_, before)
        body = {"id": f"trace-{len(cases) + 1}", "what": what, "session": s, "before": [copy.deepcopy(r) for r in before]}
        if forget:
            board.forget()
            body.update({"forget": forget, "out": {"holds": board.holds()}})
        else:
            got = board.trace(run)
            body.update({"run": run, "out": {**c.trace_out(got), **({"holds": board.holds()} if "held" in got else {})}})
        cases.append(body)

    case("the learner's code, one pass short, on the test it failed: the page chooses its walk", yours_short)
    case("the learner's code reads past the end and stops with an error on its last pass", recorded(raises, {"nums": nums}, 10))
    case("the learner's code has no loop and no call made twice: nothing to step, so nothing is held", recorded(closed, {"nums": nums}, 10))
    case("the learner's code on a list one past the strip limit: its run view is refused, so nothing is held",
         recorded(long_trace, {"nums": long_nums}, sum(long_nums)))
    case("a solution's run on values given takes the walk of its stored run, though it has one pass", recorded(given, {"nums": [7]}, given_out))
    case("the learner's code on values given takes the walk of its run on the failing test, and both are held",
         recorded(yours_given, {"nums": [4, 4]}, 8), before=[held_short])
    case("forget lets go of every run of yours; the stored runs stay", before=[held_short], forget="yours")
    # Where a walk comes from, and what a run replaces.
    again, again_out = rc.walk_sum(nums, test="example-2")
    case("a run that comes with its walk is held with it, and the page does not choose", rc.stored_run(again, {"nums": nums}, again_out))
    other, other_out = rc.walk_sum(nums, test="example-2")
    case("a run of the same solution and test as one held replaces it, and comes last",
         recorded(rc.walk_sum(q["tests"]["example-1"]["args"]["nums"])[0], q["tests"]["example-1"]["args"], 10),
         before=[rc.stored_run(other, {"nums": nums}, other_out)])
    case("a run whose trace is of another test than the run's is no run: the call is bad-request",
         dict(yours_short, trace=dict(short, test="example-1")))
    two, _ = walk_learner_sum([4, 4, 4], 2, "given")
    case("the learner's code on values given, with no run of yours held: the page chooses its walk, and two passes are enough",
         recorded(two, {"nums": [4, 4, 4]}, 12))
    case("the learner's code on values given, with no run of yours held, one pass: the learner's code may be stepped through one",
         recorded(yours_given, {"nums": [4, 4]}, 8))
    never, _ = walk_learner_sum([3], 0, "example-3")
    case("the learner's code whose loop never runs on the test it failed: no pass to step, so nothing is held",
         recorded(never, {"nums": [3]}, 3))
    many, many_out = rc.walk_sum([0] * (ff.LIMITS["steps"]["lesson"] + 1), test="given")
    case("a run on values given with more steps than a run offers is refused, whatever its view would be",
         recorded(many, {"nums": [0] * (ff.LIMITS["steps"]["lesson"] + 1)}, many_out))
    none, none_out = rc.walk_sum([], test="given")
    case("a run on values given that has no pass is held with 0 steps, the walk of the stored run", recorded(none, {"nums": []}, none_out))
    again_short, _ = walk_learner_sum(nums, len(nums) + 1, "example-2")
    held_given = dict(recorded(yours_given, {"nums": [4, 4]}, 8), walk=ff.choose_steps(short))
    case("a run of yours on the test of a held run of yours replaces that one and not the run on given: the other keeps its place",
         recorded(again_short, {"nums": nums}, 10), before=[held_short, held_given])
    qd, down_stored = question_down()
    rec, _ = walk_learner_rec(3, "example-1")
    case("the learner's code calls itself and stops with an error at the bottom: the page chooses to step by call",
         recorded(rec, {"k": 3}, 6), question_=(qd, down_stored))
    return {"about": "The trace call (formats/figure.json engine.trace, formats/board.schema.json request trace and response held). " + COMPARE,
            "cases": cases}


# ---------------------------------------------------------------------------------------------------------------------------
# The runs that need a view, a line, steps: the learner's, and runs on values given.

def live_runs(c):
    """(what, question, runs the page holds when it opens, the run the trace call brings, runs brought before it) for each kind of run
    the app records."""
    q, stored = question()
    nums = q["tests"]["example-2"]["args"]["nums"]
    short, _ = walk_learner_sum(nums, len(nums) - 1, "example-2")
    raises, _ = walk_learner_sum(nums, len(nums) + 1, "example-2")
    wordy, _ = walk_learner_sum(nums, len(nums) + 1, "example-2", error="ValueError: invalid literal for int() with base 10: 'abc'")
    yours_given, _ = walk_learner_sum([4, 4], 1, "given")
    given, given_out = rc.walk_sum([7], test="given")
    qw, wrong_stored = question_wrong()
    wrong_given, _ = walk_learner_sum([4, 4, 4], 2, "given", "stops-short")
    qd, down_stored = question_down()
    rec, _ = walk_learner_rec(3, "example-1")
    loop, _ = walk_learner_loop(3, 2, "example-1")
    return [
        ("the learner's code one pass short: the line says what it returns and what the test expects", q, [stored],
         recorded(short, {"nums": nums}, 10), []),
        ("the learner's code that raises: it stops at the step it raised in, with the error", q, [stored],
         recorded(raises, {"nums": nums}, 10), []),
        ("the learner's code that raises with a long message: the line cuts the error as it cuts a value", q, [stored],
         recorded(wordy, {"nums": nums}, 10), []),
        ("the learner's code on values given, after its run on the failing test: the line says the right answer", q, [stored],
         recorded(yours_given, {"nums": [4, 4]}, 8), [recorded(short, {"nums": nums}, 10)]),
        ("a solution on values given: the line says what it returns and no answer beside it", q, [stored],
         recorded(given, {"nums": [7]}, given_out), []),
        ("a wrong idea on values given: the line says the right answer", qw, wrong_stored,
         recorded(wrong_given, {"nums": [4, 4, 4]}, 12), []),
        ("the learner's code that calls itself and raises at the bottom, stepped a call each", qd, [down_stored],
         recorded(rec, {"k": 3}, 6), []),
        ("the learner's code, a loop one pass short, on a question whose stored run is stepped by call", qd, [down_stored],
         recorded(loop, {"k": 3}, 6), []),
    ]


def with_held(c, items):
    """[(what, q, session, run)]: each recorded run held by a board opened on its question, the page's runs after it."""
    out = []
    for what, q, stored, run, before in items:
        s, board = opened(c, q, stored, before)
        assert "held" in board.trace(run), what
        s["runs"] = list(board.session["runs"])
        out.append((what, q, s, board.session["runs"][-1]))
    return out


def views_file(c):
    cases = []
    for n, (what, q, s, run) in enumerate(with_held(c, live_runs(c)), 1):
        made = rr.view(run, s["facts"], s["room"])
        out = rc.resolved_out(made) if "refuse" in made else {"figure": made["figure"], "dropped": made["dropped"], "shows": made["shows"]}
        cases.append({"id": f"view-{n}", "what": what, "session": s, "run": {"solution": run["solution"], "test": run["test"]}, "out": out})
    return {"about": "The run view (formats/figure.json steps.view) of a run the app recorded, held by the page after the trace call: the "
                     "learner's code and runs on values given (data.given). Compared as runs/views.json is. " + rc.COMPARE_RUNS, "cases": cases}


def steps_file(c):
    cases = []
    for n, (what, q, s, run) in enumerate(with_held(c, live_runs(c)), 1):
        made = rr.view(run, s["facts"], s["room"])
        if "refuse" not in made:
            cases.append(rc.step_case(n, f"the run view of {what}", made["figure"], s))
    return {"about": "A figure bound to a run the app recorded, resolved at every step (formats/figure.json steps, steps.stops, steps.view "
                     "scene): the run view of the learner's code and of runs on values given, whose in. reads data.given. A run that "
                     "stops with an error is read at its last step as the state when the line raised. Compared as runs/steps.json is. "
                     + rc.COMPARE_RUNS, "cases": cases}


def lines_file(c):
    cases = []
    for what, q, s, run in with_held(c, live_runs(c)):
        made = rr.view(run, s["facts"], s["room"])
        if "refuse" in made:
            continue
        lines = [rr.report_run({"run": run, "step": k, "made": made}, s["facts"], s["room"]) for k in range(made["walked"].last + 1)]
        cases.append({"id": f"line-{len(cases) + 1}", "what": what, "session": s, "run": {"solution": run["solution"], "test": run["test"]}, "out": lines})
    return {"about": "The board's run line (formats/sheet.json report.run) of a run the app recorded: the learner's code says what the test "
                     "expects beside what it returns, a run on values given says the right answer, and a run that raised stops with the "
                     "error at its last step. out holds report.run for step 0 and on to the last. A runner puts the run up (run s on t, "
                     "or run yours with no test), steps through it and compares report.run whole after each. A run of earlier code is in "
                     "board.json. " + rc.COMPARE_RUNS, "cases": cases}


# ---------------------------------------------------------------------------------------------------------------------------
# Board sequences: trace, forget, args and try among the cues.

STEP_FORMS = ("Each step holds what it was given and out. A tag step is {seq, tag, out} as in board/. A trace step brings a run to the page "
              "(op trace) and out is {held} or {refuse} or {error}, as trace.json compares them, and the report whole. A forget step "
              "(op trace with forget) has out {report}. An args step (op args with a try cue's text) has out {args}, the answer with its hint "
              "left out. A reply step is as in board/. A tag the reader dropped is not in the case; a try with values was read with the "
              "learner's last turn the case's turn names, so the tag in the step is already kept.")


def board_file(c):
    ids = c.Ids()
    can = can_of(c)
    cases = []

    def add(what, q, stored, steps, kind="live"):
        s = rc.session(c, q, list(stored))
        case = c.board_case(ids, what, s, steps, can=can, kind=kind)
        assert len(case["steps"]) == len(steps), what   # no tag was dropped by the reader
        cases.append(case)

    q, stored = question()
    nums = q["tests"]["example-2"]["args"]["nums"]
    short, _ = walk_learner_sum(nums, len(nums) - 1, "example-2")
    raises, _ = walk_learner_sum(nums, len(nums) + 1, "example-2")
    yours_short, yours_raises = recorded(short, {"nums": nums}, 10), recorded(raises, {"nums": nums}, 10)
    add("the learner's run is brought, put up with run yours and no test, and stepped; a newer code run sends forget and then its run: "
        "forget takes the run on the board off, so a step is refused; the next run cue puts up the newer one, which raised, and "
        "stops at its last step with the error", q, [stored],
        [{"trace": yours_short}, "run yours", "step", "step", {"forget": "yours"}, {"trace": yours_raises}, "step back", "step", "run yours",
         "step end", "step"])
    add("a code run that gave no run sends forget: the run of yours on the board comes off and a step is refused; with no run "
        "of yours held, run yours is refused; a run of a solution put up after it stays through a later forget",
        q, [stored],
        [{"trace": yours_short}, "run yours on example-2", "step", {"forget": "yours"}, "step", "run yours", "run yours on example-2",
         "run sum-by-index on example-1", {"forget": "yours"}, "step end"])
    add("forget takes off what see drew of the learner's run with its run view, and leaves the teacher's other drawings",
        q, [stored],
        [{"trace": yours_short}, 'note "try a short row"', "run yours", "step", "see run.s", {"forget": "yours"}, "step"])
    qd, down_stored = question_down()
    loop, _ = walk_learner_loop(3, 2, "example-1")
    rec, _ = walk_learner_rec(3, "example-1")
    add("after forget the page chooses the walk of the learner's code again: a loop first, then a code that calls itself, stepped a call "
        "each and stopped by its error in the last call", qd, [down_stored],
        [{"trace": recorded(loop, {"k": 3}, 6)}, "run yours", "step end", {"forget": "yours"}, {"trace": recorded(rec, {"k": 3}, 6)},
         "run yours", "step", "step end"])
    given, _ = rc.walk_sum([3, 3], test="given")
    given_run = recorded(given, {"nums": [3, 3]}, 6)
    sum_two, two_out = rc.walk_sum(nums, test="example-2")
    add("try on values the learner said: the page holds no such run until the trace call brings it, so the cue is refused; then it puts up "
        "the run on the board's solution at its end and says what it returned, and a try on a test opens that run at its end",
        q, [stored],
        ["run sum-by-index on example-1", {"args": "try nums = 3 3"}, {"tag": "try nums = 3 3", "turn": "what if it is 3 and 3?"},
         {"trace": given_run}, {"args": "try nums = 3 3"}, {"tag": "try nums = 3 3", "turn": "what if it is 3 and 3?"}, "step back",
         "try example-2", {"trace": rc.stored_run(sum_two, {"nums": nums}, two_out)}, "try example-2", "try example-1", "try example-3"])
    yours_four, _ = walk_learner_sum([4, 4], 1, "given")
    four = recorded(yours_four, {"nums": [4, 4]}, 8)
    add("try on the learner's code: the cue runs the solution of the run on the board, yours; its run on given values is of the same code, "
        "so the run on the failing test is still held and the one on the board is not earlier code; the try puts up the new run at its end, "
        "with the right answer beside what it returned; run yours on the recorded test is still held, and run yours with no test names it "
        "while both are held",
        q, [stored],
        [{"trace": yours_short}, "run yours", {"args": "try nums = 4 4"}, {"trace": four}, {"tag": "try nums = 4 4", "turn": "try 4 and 4"},
         "step 0", "run yours on example-2", "step", "run yours", "run yours on given", "run yours"])
    two_nums, _ = walk_learner_sum([4, 4, 4], 2, "given")
    add("a code run whose recording gave no run sends forget, and a try on values then brings the learner's run on given alone, its walk "
        "chosen afresh: run yours with no test names it, and run yours on the failing test is refused",
        q, [stored],
        [{"trace": yours_short}, {"forget": "yours"}, {"trace": recorded(two_nums, {"nums": [4, 4, 4]}, 12)}, "run yours",
         "run yours on example-2"])
    qw, wrong_stored = question_wrong()
    wrong_given, _ = walk_learner_sum([4, 4, 4], 2, "given", "stops-short")
    add("try with no run on the board runs the first run of the sheet that is no wrong idea; with a wrong idea on the board it runs that "
        "one, and the line says the right answer beside what it returned",
        qw, wrong_stored,
        [{"args": "try nums = 4 4 4"}, "run stops-short on wrong-trap", {"args": "try nums = 4 4 4"},
         {"trace": recorded(wrong_given, {"nums": [4, 4, 4]}, 12)}, {"tag": "try nums = 4 4 4", "turn": "four, four, four"}])
    return {"about": "Board sequences with the learner's run and try (formats/figure.json engine.trace and engine.try, steps.yours), read as "
                     "runs/board.json reads them. session opens the board, its runs being the runs the page holds when it opens; each "
                     "step is a kept tag, a reply, or a call of the host. " + STEP_FORMS, "cases": cases}


def args_file(c):
    ids = c.Ids()
    can = can_of(c)
    cases = []

    def add(what, q, stored, steps):
        s = rc.session(c, q, list(stored))
        case = c.board_case(ids, what, s, steps, can=can, kind="args")
        assert len(case["steps"]) == len(steps), what
        cases.append(case)

    q, stored = question_find()
    one, two = stored
    first_nums = q["tests"]["example-1"]["args"]["nums"]
    said = "nums are 1 3 5 and the target is 4"
    add("try with values of both names: each is read by its parameter's type, and the answer holds every argument", q, stored,
        [{"args": "try nums = 1 3 5, target = 4"}])
    add("a parameter no name gives takes the argument of the test in view, when no run is on the board", q, stored, [{"args": "try target = 3"}])
    add("a parameter no name gives takes the argument of the run on the board, which is not the test in view", q, stored,
        ["run find-first on example-2", {"args": "try target = 9"}])
    add("try on a test the page holds a run of: held is true, and nothing is recorded", q, stored, [{"args": "try example-2"}])
    add("try on a test the page holds no run of: the page can't tell a hidden test, so the answer is ok and held is false", q, stored,
        [{"args": "try hidden-1"}])
    given, _ = walk_find([1, 3, 5], 4, "find-first", "given")
    held_given = recorded(given, {"nums": [1, 3, 5], "target": 4}, -1)
    add("values the page already holds a run of: held is true; other values with the same names: held is false", q, stored,
        [{"trace": held_given}, {"args": "try nums = 1 3 5, target = 4"}, {"args": "try nums = 1 3 5, target = 5"}])
    add("a name that is no argument of the function is refused with bad-target, in the answer and in the cue", q, stored,
        [{"args": "try size = 3"}, {"tag": "try size = 3", "turn": "what if the size is 3?"}])
    add("a name given twice is refused with bad-target", q, stored,
        [{"args": "try nums = 1 2, nums = 3 4"}, {"tag": "try nums = 1 2, nums = 3 4", "turn": "1 2 and then 3 4"}])
    add("values the type can't read as put refuses them: bad-body, in the answer and in the cue", q, stored,
        [{"args": "try nums = 1 2 / 3"}, {"tag": "try nums = 1 2 / 3", "turn": "1 2 and 3"}])
    qw = rc.question({"nums": "list<int>"}, {"wrong-trap": {"args": {"nums": [5, 1, 4]}, "expected": 10}}, ["sum-by-index"], ["stops-short"])
    wrong, _ = walk_learner_sum([5, 1, 4], 2, "wrong-trap", "stops-short")
    add("no run on the board and the sheet lists only wrong ideas: there is no run to try on, so bad-target", qw,
        [rc.stored_run(wrong, {"nums": [5, 1, 4]}, 10)], [{"args": "try nums = 4 4"}, {"tag": "try nums = 4 4", "turn": "4 and 4"}])
    add("a try cue whose run the page does not hold is refused with bad-target, the run named in the hint", q, stored,
        [{"tag": "try nums = 1 3 5, target = 4", "turn": said}, {"tag": "try example-3", "turn": "why does it fail?"}])
    return {"about": "The args call (formats/board.schema.json request args and response args, formats/figure.json engine.try): what a try "
                     "cue will run, answered before the cue's word. out.args is {cue, ok, solution, test, held, args?} or the cue's refusal "
                     "as a result gives it, by code and at. A case is a short sequence on a board opened as board.json's are. "
                     + STEP_FORMS, "cases": cases}


# ---------------------------------------------------------------------------------------------------------------------------
# try and the learner's run, read by the reader.

def cue_file(c):
    can = can_of(c)
    every = c.EVERY
    estimates = dict(c.NOTHING, estimates=True)
    tags = [
        ("try on two values the learner just said", "[BOARD try nums = 3 3]", "lesson", every, {"turn": "what if it's 3 and 3?"}),
        ("try on values of two names, between commas", "[BOARD try nums = 1 3 5, target = 4]", "lesson", every,
         {"turn": "say nums is 1 3 5 and the target is 4"}),
        ("a number the learner spelt out counts as said", "[BOARD try nums = 3 3]", "lesson", every, {"turn": "what about three and three"}),
        ("a number not in the learner's last turn is typed", "[BOARD try nums = 3 4]", "lesson", every, {"turn": "what if it's 3 and 3?"}),
        ("a number the learner said before their last turn is not in it", "[BOARD try nums = 9 9]", "lesson", every,
         {"turn": "what about that one", "said": ["try 9 and 9"]}),
        ("with no last turn given, a try with values is dropped", "[BOARD try nums = 3 3]", "lesson", every, {}),
        ("a text in a try is not read for numbers", "[BOARD try s = \"abc1\"]", "lesson", every, {"turn": "what about that word"}),
        ("try on a test needs no values said", "[BOARD try example-2]", "lesson", every, {"turn": "why does it fail?"}),
        ("the learner's run, put up on the test it failed, and a step", "[BOARD run yours on example-2; step]", "lesson", every, {}),
        ("one try takes all its names: a second name after a ; has no verb", "[BOARD try a = 1 2; b = 3]", "lesson", every,
         {"turn": "a is 1 2 and b is 3"}),
        ("try is not an interview's yet", "[BOARD try nums = 3 3]", "interview", every, {"turn": "what if it's 3 and 3?"}),
        ("try is not for estimates yet", "[BOARD try t]", "lesson", estimates, {}),
        ("a client that performs no try drops it as newer, before its values are read", "[BOARD try nums = 3 4]", "lesson", every,
         {"turn": "3 and 3", "can": list(c.CLIENT["verbs"])}),
        ("the learner's run with no test: the test the app recorded it on", "[BOARD run yours]", "lesson", every, {}),
        ("a name given twice is kept by the reader: the page refuses it", "[BOARD try nums = 1 2, nums = 3 4]", "lesson", every,
         {"turn": "1 2 and then 3 4"}),
        ("a number with a decimal point is read in the turn as any number is", "[BOARD try x = 2.5]", "lesson", every, {"turn": "what about 2.5"}),
        ("the second name's number is not in the turn: the whole try is dropped", "[BOARD try nums = 1 3 5, target = 4]", "lesson", every,
         {"turn": "nums is 1 3 5"}),
        ("a try in a debrief is kept: it has the right of the tests", "[BOARD try nums = 3 3]", "debrief", every, {"turn": "what about 3 and 3"}),
        ("a try on a test and a try with values in one tag: the first needs no turn, the second its numbers", "[BOARD try example-1; try nums = 3 3]",
         "lesson", every, {"turn": "what about 3 and 3"}),
    ]
    cases = []
    for n, (what, tag, room, has, extra) in enumerate(tags, 1):
        case = c.cue_case(n, tag, room, has, extra.get("said", ()), (), None, kind="trycue", can=extra.get("can", can), turn=extra.get("turn"))
        cases.append({"what": what, **case})
    return {"about": "Tags with try and the learner's run, read by a reader whose client performs run, step and try (now.can), given the "
                     "learner's last turn (now.turn) where the case has one. " + c.COMPARE_CUES, "cases": cases}


def files(c):
    """The live files, by path under the set."""
    return {"live/trace.json": trace_file(c), "live/cues.json": cue_file(c), "live/views.json": views_file(c),
            "live/steps.json": steps_file(c), "live/lines.json": lines_file(c), "live/board.json": board_file(c),
            "live/args.json": args_file(c)}
