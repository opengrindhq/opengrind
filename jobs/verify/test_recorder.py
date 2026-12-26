"""The step recorder, on small solutions written for these tests (none is a catalog question).

    python -m unittest discover -s jobs/verify -p 'test_*.py'

Every trace here must fit formats/trace.schema.json and replay, and its last frame, followed through the heap the frames built,
must be the answer the run was judged on (runs.trace_problem). Then each test says one thing about what the recorder writes.
"""
import json
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import figure_format as ff  # noqa: E402
import runs  # noqa: E402


def sig(name, params, returns):
    return {"kind": "function", "function": {"name": name, "params": [{"name": n, "type": t} for n, t in params], "returns": returns}}


def record(source, args, name="f", params=(("a", "list<int>"),), returns="list<int>", **more):
    """The recorder's answer, run as the build runs it (its own process, the hash seed fixed)."""
    spec = {"source": source, "signature": sig(name, params, returns), "args": args, "solution": "t-run", "test": "t", **more}
    return runs.record_batch([spec])[0]


TALLY = """class Tally:
    def __init__(self):
        self.seen = []
        self.count = 0

    def add(self, x):
        self.seen.append(x)
        self.count += 1

    def total(self):
        s = 0
        for x in self.seen:
            s += x
        return s
"""
TALLY_DESIGN = {"className": "Tally", "constructor": [],
                "methods": [{"name": "add", "params": [{"name": "x", "type": "int"}], "returns": "void"},
                            {"name": "total", "params": [], "returns": "int"}]}
TALLY_CALLS = (["Tally", "add", "add", "total"], [[], [2], [5], []])


def record_class(source, calls, inputs, design, **more):
    """The recorder's answer on one class test, run as the build runs it."""
    spec = {"source": source, "signature": {"kind": "design", "design": design}, "args": [calls, inputs], "solution": "t-run", "test": "t", **more}
    return runs.record_batch([spec])[0]


def bottom(trace):
    """The frames that enter a call the test makes: nothing is under them."""
    depth, leaving, out = 0, 0, []
    for f in trace["frames"]:
        depth -= leaving
        leaving = 0
        if "enter" in f:
            if depth == 0:
                out.append(f)
            depth += 1
        if "exit" in f and depth:
            leaving = 1
    return out


def traced(source, args, **kw):
    answer = record(source, args, **kw)
    assert "trace" in answer, answer
    problem = runs.trace_problem(answer["trace"])
    assert problem is None, problem
    return answer["trace"]


def sets(trace):
    """Every place written, line by line."""
    return [f.get("set", {}) for f in trace["frames"]]


class Classes(unittest.TestCase):
    """A class's test is one run: the constructor, then every call the test makes, through the harness's own class path."""

    def tally(self, **more):
        answer = record_class(TALLY, *TALLY_CALLS, TALLY_DESIGN, **more)
        self.assertIn("trace", answer, answer)
        self.assertIsNone(runs.trace_problem(answer["trace"]))
        return answer

    def test_the_run_is_the_whole_test_call_by_call(self):
        answer = self.tally()
        t = answer["trace"]
        self.assertEqual(t["entry"], "Tally")
        self.assertEqual([f["enter"]["text"] for f in bottom(t)], ["Tally()", "add(2)", "add(5)", "total()"])
        self.assertEqual(t["result"], answer["actual"])
        self.assertEqual(answer["actual"], [None, None, None, 7])
        self.assertTrue(ff.class_run(t))

    def test_the_object_comes_first_and_keeps_its_id(self):
        t = self.tally()["trace"]
        firsts = [f["enter"]["args"][0] for f in bottom(t)]
        self.assertEqual({name for name, _ in firsts}, {"self"})
        self.assertEqual(len({json.dumps(v) for _, v in firsts}), 1)

    def test_each_call_returns_what_it_returned(self):
        t = self.tally()["trace"]
        exits, depth, leaving = [], 0, 0
        for f in t["frames"]:
            depth -= leaving
            leaving = 0
            depth += "enter" in f
            if "exit" in f:
                if depth == 1:
                    exits.append(f["exit"])
                leaving = 1
        self.assertEqual(exits, [None, None, None, 7])
        self.assertEqual([f["loop"] for f in t["frames"] if "loop" in f], [0, 1])

    def test_a_class_with_no_constructor_of_its_own_has_no_frame_for_it(self):
        source = "class Box:\n    held = 0\n\n    def put(self, x):\n        self.held = x\n\n    def get(self):\n        return self.held\n"
        design = {"className": "Box", "constructor": [], "methods": [{"name": "put", "params": [{"name": "x", "type": "int"}], "returns": "void"},
                                                                    {"name": "get", "params": [], "returns": "int"}]}
        answer = record_class(source, ["Box", "put", "get"], [[], [4], []], design)
        t = answer["trace"]
        self.assertEqual([f["enter"]["text"] for f in bottom(t)], ["put(4)", "get()"])
        self.assertEqual(t["result"], [None, None, 4])
        self.assertIsNone(runs.trace_problem(t))   # the calls are paired with the answers from the end

    def test_a_method_that_raises_is_kept_with_stops(self):
        source = TALLY.replace("    def total(self):\n", "    def total(self):\n        raise ValueError('no total')\n")
        answer = record_class(source, *TALLY_CALLS, TALLY_DESIGN, stops=True)
        t = answer["trace"]
        self.assertTrue(t["frames"][-1]["error"].startswith("ValueError: no total"))
        self.assertNotIn("result", t)
        self.assertIsNone(answer["actual"])
        self.assertIsNone(runs.trace_problem(t))
        self.assertEqual(record_class(source, *TALLY_CALLS, TALLY_DESIGN)["refused"]["code"], "error")

    def test_a_long_test_is_cut_when_asked_and_refused_otherwise(self):
        calls = ["Tally"] + ["add"] * 40 + ["total"]
        inputs = [[]] + [[i] for i in range(40)] + [[]]
        answer = record_class(TALLY, calls, inputs, TALLY_DESIGN, limits={"frames": 30}, cut=True)
        self.assertTrue(answer["trace"]["cut"])
        self.assertEqual(len(answer["trace"]["frames"]), 30)
        self.assertNotIn("result", answer["trace"])
        self.assertIsNone(runs.trace_problem(answer["trace"]))
        self.assertEqual(record_class(TALLY, calls, inputs, TALLY_DESIGN, limits={"frames": 30})["refused"]["code"], "too-long")

    def test_an_object_with_state_of_its_own_in_a_method_is_refused(self):
        design = {**TALLY_DESIGN, "methods": TALLY_DESIGN["methods"] + [{"name": "climb", "params": [{"name": "m", "type": "mountain"}], "returns": "int"}]}
        got = record_class(TALLY, *TALLY_CALLS, design)["refused"]
        self.assertEqual(got["code"], "unsupported")
        self.assertEqual(got["why"], "mountain is an object with state of its own")

    def test_the_test_given_by_name_is_the_same_run(self):
        spec = {"source": TALLY, "signature": {"kind": "design", "design": TALLY_DESIGN}, "solution": "t-run", "test": "t"}
        by_list, by_name = runs.record_batch([{**spec, "args": list(TALLY_CALLS)}, {**spec, "args": {"calls": TALLY_CALLS[0], "inputs": TALLY_CALLS[1]}}])
        self.assertEqual(by_list, {**by_name, "seconds": by_list["seconds"]})

    def test_a_class_that_runs_no_line_of_its_own_is_refused(self):
        design = {"className": "C", "constructor": [], "methods": []}
        got = runs.record_batch([{"source": "class C: pass\n", "signature": {"kind": "design", "design": design}, "args": [["C"], [[]]]}])[0]
        self.assertEqual(got["refused"], {"code": "error", "why": "C ran no line of its own"})


class Loops(unittest.TestCase):
    def test_passes_are_numbered_and_start_again_each_time_a_loop_is_entered(self):
        t = traced("def f(a):\n    out = []\n    for i in range(len(a)):\n        for j in range(i):\n            out.append(i + j)\n    return out\n", [[5, 6, 7]])
        outer = [f["loop"] for f in t["frames"] if "loop" in f and "of" not in f]
        inner = [f["loop"] for f in t["frames"] if f.get("of") == 1]
        self.assertEqual(outer, [0, 1, 2])
        self.assertEqual(inner, [0, 0, 1])   # the inner loop counts from 0 each time the outer pass enters it
        self.assertEqual(t["result"], [1, 2, 3])

    def test_the_last_look_at_a_loops_header_is_no_pass(self):
        t = traced("def f(a):\n    n = 0\n    for x in a:\n        n += x\n    return n\n", [[1, 2]], returns="int")
        headers = [f for f in t["frames"] if f["line"] == 3]
        self.assertEqual([f.get("loop") for f in headers], [0, 1, None])

    def test_a_while_loop_has_its_passes(self):
        t = traced("def f(a):\n    i = 0\n    while i < len(a):\n        i += 1\n    return i\n", [[1, 2, 3]], returns="int")
        self.assertEqual([f["loop"] for f in t["frames"] if "loop" in f], [0, 1, 2])

    def test_a_comprehension_is_one_frame_with_its_writes(self):
        t = traced("def f(a):\n    b = [x * 2 for x in a if x > 1]\n    return sum(b)\n", [[1, 2, 3]], returns="int")
        self.assertEqual([f["line"] for f in t["frames"]], [2, 3])
        self.assertIn("set", t["frames"][0])

    def test_a_lambda_is_no_call(self):
        t = traced("def f(a):\n    a.sort(key=lambda x: -x)\n    return a\n", [[1, 3, 2]])
        self.assertEqual([f["line"] for f in t["frames"]], [2, 3])
        self.assertEqual(t["result"], [3, 2, 1])
        self.assertEqual(sets(t)[0], {"o1[0]": 3, "o1[1]": 2, "o1[2]": 1})


class Calls(unittest.TestCase):
    SOURCE = "def f(a):\n    def go(i, acc):\n        if i == len(a):\n            return acc\n        return go(i + 1, acc + a[i])\n    return go(0, 0)\n"

    def test_every_call_enters_with_its_values_and_leaves_with_its_answer(self):
        t = traced(self.SOURCE, [[4, 5]], returns="int")
        enters = [f["enter"]["text"] for f in t["frames"] if "enter" in f]
        self.assertEqual(enters, ["f([4, 5])", "go(0, 0)", "go(1, 4)", "go(2, 9)"])
        self.assertEqual([f["exit"] for f in t["frames"] if "exit" in f], [9, 9, 9, 9])
        self.assertEqual(next(f["enter"]["shares"] for f in t["frames"] if f.get("enter", {}).get("fn") == "go"), ["a"])

    def test_the_write_after_a_call_comes_back_is_a_frame_after_that_calls_frames(self):
        t = traced("def f(a):\n    def g(x):\n        return x + 1\n    y = g(a[0])\n    return y\n", [[4]], returns="int")
        lines = [f["line"] for f in t["frames"]]
        self.assertEqual(lines, [2, 4, 3, 4, 5])   # def g, the call, g's line, the call again with y written, return
        self.assertEqual(t["frames"][3]["set"], {"y": 5})

    def test_a_name_a_call_shares_is_written_by_the_call_that_writes_it(self):
        t = traced("def f(a):\n    total = 0\n\n    def add(x):\n        nonlocal total\n        total += x\n\n    for x in a:\n        add(x)\n    return total\n",
                   [[1, 2, 3]], returns="int")
        self.assertEqual(t["result"], 6)
        written = [f["set"]["total"] for f in t["frames"] if f["line"] == 6]
        self.assertEqual(written, [1, 3, 6])
        self.assertIn("total", next(f["enter"]["shares"] for f in t["frames"] if f.get("enter", {}).get("fn") == "add"))

    def test_an_object_made_on_the_return_line_is_written(self):
        t = traced("def f(a):\n    return [x + 1 for x in a]\n", [[1, 2]])
        last = t["frames"][-1]
        self.assertIn("new", last)
        self.assertEqual(last["exit"], {"$": "o2"})
        self.assertEqual(last["new"]["o2"]["items"], [2, 3])

    def test_a_method_leaves_out_the_object_it_is_called_on(self):
        t = traced("class Pair:\n    def __init__(self, x):\n        self.x = x\n\n    def twice(self):\n        return self.x * 2\n\n\ndef f(a):\n    return Pair(a[0]).twice()\n",
                   [[4]], returns="int")
        self.assertEqual([f["enter"]["text"] for f in t["frames"] if "enter" in f], ["f([4])", "Pair(4)", "twice()"])
        self.assertEqual(t["frames"][2]["enter"]["args"][0][0], "self")


class Writes(unittest.TestCase):
    def test_a_map_keyed_by_id_records_small_numbers_the_same_every_time(self):
        source = "def f(a):\n    seen = {}\n    for x in a:\n        seen[id(a)] = x\n    return a\n"
        once, twice = traced(source, [[1, 2]]), traced(source, [[1, 2]])
        self.assertEqual(once, twice)
        self.assertIn("o2[1]", sets(once)[-2] | sets(once)[-1] | sets(once)[-3])

    def test_a_place_that_holds_the_value_it_is_given_is_still_written(self):
        t = traced("def f(a):\n    a[0] = 0\n    x = 5\n    x = 5\n    return a\n", [[0, 1]])
        self.assertEqual(t["frames"][0]["set"], {"o1[0]": 0})
        self.assertEqual([f["set"] for f in t["frames"][1:3]], [{"x": 5}, {"x": 5}])

    def test_a_shorter_list_is_a_del_at_its_new_length_and_what_stays_is_set_again(self):
        t = traced("def f(a):\n    a.pop(0)\n    return a\n", [[7, 8, 9]])
        frame = t["frames"][0]
        self.assertEqual(frame["del"], ["o1[2]"])
        self.assertEqual(frame["set"], {"o1[0]": 8, "o1[1]": 9})

    def test_a_negative_read_is_written_from_the_front(self):
        t = traced("def f(a):\n    x = a[-1]\n    return x\n", [[4, 5, 6]], returns="int")
        self.assertIn("o1[2]", t["frames"][0]["read"])

    def test_a_name_that_is_only_passed_on_is_no_read_and_a_bare_variable_is(self):
        t = traced("def f(a):\n    n = len(a)\n    m = a[0] + n\n    return m\n", [[4, 5, 6]], returns="int")
        self.assertEqual(t["frames"][0]["read"], ["a"])
        self.assertEqual(t["frames"][1]["read"], ["o1[0]", "n"])

    def test_a_set_keeps_the_order_its_members_came_in(self):
        t = traced("def f(a):\n    seen = set()\n    for x in a:\n        seen.add(x)\n    return sorted(seen)\n", [[3, 1, 2]])
        adds = [f["set"] for f in t["frames"] if f["line"] == 4]
        self.assertEqual(adds, [{"o2[3]": True}, {"o2[1]": True}, {"o2[2]": True}])
        self.assertEqual(t["frames"][-1]["new"]["o3"]["items"], [1, 2, 3])

    def test_a_deque_and_a_counter_are_a_list_and_a_map(self):
        t = traced("from collections import deque, Counter\n\n\ndef f(a):\n    q = deque(a)\n    c = Counter(a)\n    q.popleft()\n    c['x'] += 1\n    return len(q)\n",
                   [["x", "y"]], params=(("a", "list<string>"),), returns="int")
        kinds = {o["kind"] for f in t["frames"] for o in f.get("new", {}).values()}
        self.assertEqual(kinds, {"list", "map"})
        self.assertEqual([f["del"] for f in t["frames"] if f["line"] == 7], [["o2[1]"]])
        self.assertEqual([f["set"] for f in t["frames"] if f["line"] == 8], [{'o3["x"]': 2}])

    def test_an_endless_number_is_written_as_one(self):
        t = traced("def f(a):\n    best = float('inf')\n    for x in a:\n        best = min(best, x)\n    return best\n", [[3, 2]], returns="int")
        self.assertEqual(t["frames"][0]["set"], {"best": {"$": "inf"}})

    def test_a_tree_is_objects_that_point_at_each_other(self):
        t = traced("def f(root):\n    cur = root\n    while cur.left:\n        cur = cur.left\n    return cur.val\n", [[2, 1, 3]],
                   params=(("root", "TreeNode"),), returns="int")
        objects = t["frames"][0]["new"]
        self.assertEqual({o["type"] for o in objects.values()}, {"TreeNode"})
        self.assertEqual(t["frames"][0]["enter"]["text"], "f(2)")   # an object with a val is written as its val
        self.assertEqual(t["result"], 1)

    def test_a_variable_that_is_not_a_value_of_the_trace_is_left_out_and_the_run_still_goes(self):
        t = traced("def f(a):\n    it = iter(a)\n    first = next(it)\n    return first\n", [[4, 5]], returns="int")
        self.assertNotIn("it", {k for s in sets(t) for k in s})
        self.assertEqual(t["result"], 4)

    def test_an_answer_given_by_changing_an_argument_is_what_is_judged(self):
        sg = {"kind": "function", "function": {"name": "f", "params": [{"name": "a", "type": "list<int>"}], "returns": "void", "inPlaceArgument": 0}}
        spec = {"source": "def f(a):\n    a.reverse()\n", "signature": sg, "args": [[1, 2, 3]], "solution": "t-run", "test": "t"}
        answer = runs.record_batch([spec])[0]
        self.assertEqual(answer["actual"], [3, 2, 1])
        self.assertIsNone(runs.trace_problem(answer["trace"]))


class Roles(unittest.TestCase):
    def test_what_the_code_says_about_indexes_cells_and_positions(self):
        t = traced("def f(g):\n    seen = set()\n    stack = [(0, 0)]\n    while stack:\n        r, c = stack.pop()\n        if g[r][c]:\n            seen.add((r, c))\n"
                   "    return len(seen)\n", [[[1]]], params=(("g", "list<list<int>>"),), returns="int")
        roles = t["roles"]["f"]
        self.assertEqual(roles["cell"], [["r", "c", "g"]])
        self.assertEqual(roles["positions"], {"stack": ["g"], "seen": ["g"]})

    def test_enumerate_and_range_of_len_name_the_list(self):
        t = traced("def f(a):\n    for i, x in enumerate(a):\n        pass\n    for j in range(len(a)):\n        pass\n    return a\n", [[1, 2]])
        self.assertEqual(t["roles"]["f"]["index"], {"i": ["a"], "j": ["a"]})

    def test_a_row_of_a_cell_is_not_an_index(self):
        t = traced("def f(g, r, c):\n    return g[r][c]\n", [[[1, 2]], 0, 1], params=(("g", "list<list<int>>"), ("r", "int"), ("c", "int")), returns="int")
        self.assertNotIn("index", t["roles"]["f"])


class Refusals(unittest.TestCase):
    def refused(self, source, args=None, **kw):
        answer = record(source, [[1, 2]] if args is None else args, **kw)
        self.assertIn("refused", answer, answer)
        return answer["refused"]["code"]

    def test_unsupported(self):
        self.assertEqual(self.refused("def f(a):\n    yield 1\n"), "unsupported")
        self.assertEqual(self.refused("def f(a):\n    return a\n", [[1]], params=(("a", "mountain"),), returns="int"), "unsupported")
        self.assertEqual(self.refused("def f(a):\n    return [float('nan')]\n"), "unsupported")

    def test_too_long(self):
        self.assertEqual(self.refused("def f(a):\n    i = 0\n    while i < 3000:\n        i += 1\n    return a\n"), "too-long")

    def test_too_big(self):
        self.assertEqual(self.refused("def f(a):\n    return a\n", [list(range(300))]), "too-big")

    def test_too_slow(self):
        self.assertEqual(self.refused("def f(a):\n    while True:\n        pass\n", limits={"seconds": 0.3, "frames": 10 ** 9}), "too-slow")

    def test_too_deep(self):
        self.assertEqual(self.refused("def f(a):\n    def g(n):\n        return g(n + 1) if n < 500 else n\n    return [g(0)]\n"), "too-deep")

    def test_error(self):
        self.assertEqual(self.refused("def f(a):\n    return a[5]\n"), "error")
        self.assertEqual(self.refused("def f(a):\n    return (\n"), "error")

    def test_a_cut_run_keeps_what_came_before(self):
        answer = record("def f(a):\n    i = 0\n    while i < 3000:\n        i += 1\n    return a\n", [[1]], limits={"frames": 40}, cut=True)
        trace = answer["trace"]
        self.assertTrue(trace["cut"])
        self.assertEqual(len(trace["frames"]), 40)
        self.assertNotIn("result", trace)
        self.assertEqual(next(iter(runs.TRACE_OK.iter_errors(trace)), None), None)


class Stops(unittest.TestCase):
    """A run of the learner's code that raises: kept as a trace that ends in an error frame when the request asks."""

    def stopped(self, source, args=None, **kw):
        answer = record(source, args or [[5, 1, 4]], stops=True, **kw)
        self.assertIn("trace", answer, answer)
        self.assertIsNone(next(iter(runs.TRACE_OK.iter_errors(answer["trace"])), None))
        return answer["trace"]

    def test_a_run_that_raises_ends_in_an_error_frame_and_has_no_result(self):
        t = self.stopped("def f(a):\n    s = 0\n    for i in range(len(a) + 1):\n        s += a[i]\n    return s\n", returns="int")
        self.assertNotIn("result", t)
        last = t["frames"][-1]
        self.assertEqual((last["line"], last["error"]), (4, "IndexError: list index out of range"))
        self.assertNotIn("exit", last)
        self.assertEqual(sum("error" in f for f in t["frames"]), 1)
        self.assertEqual((last["set"]["s"], t["frames"][-2]["set"]), (10, {"i": 3}))   # the state as the line raised

    def test_the_answer_of_a_stopped_run_is_null_and_a_request_without_stops_is_refused(self):
        source = "def f(a):\n    return a[7]\n"
        self.assertIsNone(record(source, [[1]], stops=True)["actual"])
        self.assertEqual(record(source, [[1]])["refused"]["code"], "error")
        self.assertEqual(record(source, [[1]], stops=False)["refused"]["code"], "error")

    def test_the_error_is_a_class_a_colon_and_one_line_with_no_path(self):
        def error_of(source, **kw):
            return self.stopped(source, [[1]], **kw)["frames"][-1]["error"]
        self.assertEqual(error_of("def f(a):\n    raise ValueError('bad\\n  File \"/Users/me/x.py\", line 3, in f\\nmore')\n"), "ValueError: bad")
        self.assertEqual(error_of("def f(a):\n    raise OSError('cannot open /Users/me/secret/notes.txt now')\n"), "OSError: cannot open a file now")
        self.assertEqual(error_of("def f(a):\n    return a[0] / 'x'\n", returns="int"), "TypeError: unsupported operand type(s) for /: 'int' and 'str'")
        self.assertEqual(error_of("def f(a):\n    raise KeyError()\n"), "KeyError")
        self.assertEqual(len(error_of("def f(a):\n    raise RuntimeError('x' * 500)\n")), 200)

    def test_an_error_inside_a_called_function_is_the_last_frame_and_no_call_exits_after_it(self):
        t = self.stopped("def g(n):\n    return 10 // n\n\ndef f(a):\n    out = []\n    for x in a:\n        out.append(g(x - 1))\n    return out\n", [[3, 1, 2]])
        frames = t["frames"]
        self.assertEqual(frames[-1]["line"], 2)
        self.assertTrue(frames[-1]["error"].startswith("ZeroDivisionError: "))
        self.assertEqual(sum("error" in f for f in frames), 1)
        self.assertEqual(sum("exit" in f for f in frames), 1)   # g(2) returned; g(0) and f did not

    def test_an_error_that_a_call_further_out_catches_leaves_no_error_frame(self):
        t = self.stopped("def g(n):\n    return 10 // n\n\ndef f(a):\n    out = []\n    for x in a:\n        try:\n            out.append(g(x - 1))\n"
                         "        except ZeroDivisionError:\n            out.append(-1)\n    return out\n", [[3, 1, 2]])
        self.assertEqual(t["result"], [5, -1, 10])
        self.assertFalse(any("error" in f for f in t["frames"]))

    def test_an_error_raised_again_stands_on_the_line_that_raised_it_last(self):
        t = self.stopped("def f(a):\n    try:\n        return a[9]\n    except IndexError:\n        raise ValueError('again')\n")
        self.assertEqual((t["frames"][-1]["line"], t["frames"][-1]["error"]), (5, "ValueError: again"))
        self.assertEqual(sum("error" in f for f in t["frames"]), 1)

    def test_a_refusal_wins_over_a_kept_error(self):
        answer = record("def f(a):\n    while True:\n        pass\n", [[1]], stops=True, limits={"seconds": 0.3, "frames": 10 ** 9})
        self.assertEqual(answer["refused"]["code"], "too-slow")

    def test_a_run_that_ends_in_an_error_replays_in_the_reference(self):
        t = self.stopped("def f(a):\n    s = 0\n    for i in range(len(a) + 1):\n        s += a[i]\n    return s\n", returns="int")
        self.assertIsNone(runs.trace_problem(t))


class Annotations(unittest.TestCase):
    """Compiled with postponed annotations, so a union written with | loads on a Python before 3.10 (the developer tools' 3.9)."""

    def test_a_union_in_an_annotation_loads_and_no_line_moves(self):
        t = traced("def f(a):\n    def g(n: int | None) -> list[int] | None:\n        return [n]\n    return g(a[0])\n", [[4]])
        self.assertEqual(t["result"], [4])
        self.assertIn(3, {f["line"] for f in t["frames"]})

    def test_the_catalogs_tree_annotation_loads(self):
        source = ("def f(root):\n    def depth(node: TreeNode | None) -> int:\n        if node is None:\n            return 0\n"
                  "        return 1 + max(depth(node.left), depth(node.right))\n    return depth(root)\n")
        t = traced(source, [[1, 2, 3]], params=(("root", "TreeNode"),), returns="int")
        self.assertEqual(t["result"], 2)


class Names(unittest.TestCase):
    def test_a_run_with_no_name_is_yours_on_given_values(self):
        spec = {"source": "def f(a):\n    return a\n", "signature": sig("f", (("a", "list<int>"),), "list<int>"), "args": [[1]]}
        trace = runs.record_batch([spec])[0]["trace"]
        self.assertEqual((trace["solution"], trace["test"]), ("yours", "given"))


class Deterministic(unittest.TestCase):
    def test_a_set_of_nodes_is_written_in_the_order_the_run_met_them_not_by_memory_address(self):
        source = ("def f(root):\n    nodes = [root]\n    for n in nodes:\n        nodes += [c for c in (n.left, n.right) if c]\n"
                  "    seen = set(nodes)\n    return len(seen)\n")
        t = traced(source, [[7] * 15], params=(("root", "TreeNode"),), returns="int")
        items = next(o["items"] for f in t["frames"] for o in f.get("new", {}).values() if o["kind"] == "set")
        ids = [int(x["$"][1:]) for x in items]
        self.assertEqual((len(ids), ids), (15, sorted(ids)))

    def test_the_same_input_gives_the_same_bytes(self):
        source = "def f(a):\n    seen = {}\n    for x in a:\n        seen[x] = len(seen)\n    return sorted(seen.values())\n"
        one, two = (json.dumps(record(source, [["b", "a", "c"]], params=(("a", "list<string>"),))["trace"]) for _ in range(2))
        self.assertEqual(one, two)

    def test_a_trace_replays_to_the_end_in_the_reference(self):
        t = traced("def f(a):\n    out = []\n    for x in a:\n        out.append(x)\n    return out\n", [[1, 2, 3]])
        self.assertEqual(len(ff.replay(t, {"steps": "loop", "loop": 0})) - 1, 3)


if __name__ == "__main__":
    unittest.main()
