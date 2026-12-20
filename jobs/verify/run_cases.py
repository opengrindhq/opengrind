"""Runs for the conformance set: stored runs of the examples' traces and of small solutions recorded here by
rule, and the cases a client that performs run and step is held to.

The examples' traces (formats/examples/traces) were recorded from solutions. Where a form of the run view has no example, a
small solution written for the set is walked here, line by line, by a recorder that runs the solution's own steps in Python
and writes each frame as formats/trace.schema.json says; every value comes from running it. None is a question of the
catalog. conformance.py writes the cases; this module only makes them.
"""
import copy
import json
from pathlib import Path

import yaml

import figure_format as ff
import figure_reading as fr
import run_reading as rr

ROOT = Path(__file__).resolve().parents[2]
EXAMPLES = ROOT / "formats/examples"


# ---------------------------------------------------------------------------------------------------------------------------
# A recorder by rule: a solution's steps written as frames while they run.

class Rec:
    def __init__(self, solution, test, entry, roles=None):
        self.solution, self.test, self.entry, self.roles = solution, test, entry, roles
        self.frames, self.n, self.pending, self.heap = [], 0, {}, {}

    def new(self, kind, **body):
        self.n += 1
        oid = f"o{self.n}"
        self.pending[oid] = {"kind": kind, **copy.deepcopy(body)}
        self.heap[oid] = self.pending[oid]
        return {"$": oid}

    def line(self, line, enter=None, set=None, dels=None, read=None, loop=None, of=None):
        frame = {"line": line}
        if enter:
            frame["enter"] = enter
        if self.pending:
            frame["new"], self.pending = self.pending, {}
        if loop is not None:
            frame["loop"] = loop
            if of:
                frame["of"] = of
        if set:
            frame["set"] = set
        if dels:
            frame["del"] = dels
        if read:
            frame["read"] = read
        self.frames.append(frame)

    def ret(self, line, value):
        self.frames.append({"line": line, **({"new": self.pending} if self.pending else {}), "exit": value})
        self.pending = {}

    def trace(self, result):
        out = {"format": 1, "solution": self.solution, "test": self.test, "language": "python", "runtime": "python 3", "entry": self.entry}
        if self.roles:
            out["roles"] = self.roles
        out["frames"] = self.frames
        out["result"] = result
        return out


def call_text(fn, *values):
    """A call's text as steps.words writes it (formats/trace.schema.json enter.text)."""
    state = {"heap": {}}
    text = fn + "(" + ", ".join(rr.words(state, v) for v in values) + ")"
    return text if len(text) <= 120 else text[:119] + "…"


def walk_sum(nums, solution="sum-by-index", test="example-1"):
    """A loop over a list by its index, adding up: total(nums)."""
    r = Rec(solution, test, "total", {"total": {"index": {"i": ["nums"]}}})
    o1 = r.new("list", items=nums)
    r.line(2, enter={"fn": "total", "text": call_text("total", nums), "args": [["nums", o1]]}, set={"s": 0})
    s = 0
    for i in range(len(nums)):
        r.line(3, loop=i, set={"i": i})
        s += nums[i]
        r.line(4, set={"s": s}, read=[f"o1[{i}]", "s"])
    r.line(3)
    r.ret(5, s)
    return r.trace(s), s


def walk_count_down(n):
    """A function that calls itself: down(n) is n + down(n - 1), down(0) is 0."""
    r = Rec("calls-itself", "example-1", "down")
    out = []

    def down(k, depth):
        r.line(2, enter={"fn": "down", "text": call_text("down", k), "args": [["k", k]]}, read=["k"])
        if k == 0:
            r.ret(3, 0)
            return 0
        rest = down(k - 1, depth + 1)
        r.line(4, set={"rest": rest})
        r.ret(5, k + rest)
        return k + rest
    result = down(n, 0)
    return r.trace(result), result


def walk_linked(values):
    """A walk along a linked list with a cursor: length(head)."""
    r = Rec("walk-the-chain", "example-1", "length")
    nodes = [r.new("object", type="ListNode", fields={"val": v, "next": None}) for v in values]
    for a, b in zip(nodes, nodes[1:]):
        r.heap[a["$"]]["fields"]["next"] = b
    head = nodes[0] if nodes else None
    r.line(2, enter={"fn": "length", "text": call_text("length", values[0] if values else None), "args": [["head", head]]}, set={"count": 0})
    r.line(3, set={"cur": head})
    count, k = 0, 0
    cur = head
    while cur is not None:
        r.line(4, loop=k)
        count += 1
        r.line(5, set={"count": count})
        cur = r.heap[cur["$"]]["fields"]["next"]
        r.line(6, set={"cur": cur}, read=[f"{nodes[k]['$']}.next"])
        k += 1
    r.line(4)
    r.ret(7, count)
    return r.trace(count), count


def walk_firsts(nums):
    """A set of values seen and a set of the positions where each value first stands: firsts(nums)."""
    r = Rec("first-places", "example-1", "firsts", {"firsts": {"index": {"i": ["nums"]}, "positions": {"places": ["nums"]}}})
    o1 = r.new("list", items=nums)
    seen = r.new("set", items=[])
    r.line(2, enter={"fn": "firsts", "text": call_text("firsts", nums), "args": [["nums", o1]]}, set={"seen": seen})
    places = r.new("set", items=[])
    r.line(3, set={"places": places})
    got_seen, got_places = [], []
    for i, x in enumerate(nums):
        r.line(4, loop=i, set={"i": i, "x": x})
        if x not in got_seen:
            got_seen.append(x)
            r.line(5, set={f"{seen['$']}[{json.dumps(x)}]": True}, read=["x"])
            got_places.append(i)
            r.line(6, set={f"{places['$']}[{i}]": True}, read=["i"])
    r.line(4)
    r.ret(7, places)
    return r.trace(sorted(got_places)), sorted(got_places)


def walk_tally(words):
    """A map from each word to how often it comes, and an object that keeps the most so far: tally(words)."""
    r = Rec("tally-words", "example-1", "tally", {"tally": {"index": {"i": ["words"]}}})
    o1 = r.new("list", items=words)
    counts = r.new("map", entries=[])
    r.line(2, enter={"fn": "tally", "text": call_text("tally", words), "args": [["words", o1]]}, set={"counts": counts})
    top = r.new("object", type="Best", fields={"word": None, "times": 0})
    r.line(3, set={"top": top})
    have = {}
    best = (None, 0)
    for i, w in enumerate(words):
        r.line(4, loop=i, set={"i": i, "w": w})
        have[w] = have.get(w, 0) + 1
        r.line(5, set={f"{counts['$']}[{json.dumps(w)}]": have[w]}, read=["w"])
        if have[w] > best[1]:
            best = (w, have[w])
            r.line(6, set={f"{top['$']}.word": w, f"{top['$']}.times": have[w]})
    r.line(4)
    r.ret(7, best[0])
    return r.trace(best[0]), best[0]


def walk_table(a, b):
    """A table filled by position, row by row: grid of the lengths of common runs, table(a, b)."""
    r = Rec("fill-the-table", "example-1", "table", {"table": {"cell": [["i", "j", "dp"]]}})
    rows = [r.new("list", items=[0] * (len(b) + 1)) for _ in range(len(a) + 1)]
    dp = r.new("list", items=rows)
    r.line(2, enter={"fn": "table", "text": call_text("table", a, b), "args": [["a", a], ["b", b]]}, set={"dp": dp})
    got = [[0] * (len(b) + 1) for _ in range(len(a) + 1)]
    best = 0
    r.line(3, set={"best": 0})
    for i in range(1, len(a) + 1):
        r.line(4, loop=i - 1, set={"i": i})
        for j in range(1, len(b) + 1):
            r.line(5, loop=j - 1, of=1, set={"j": j})
            if a[i - 1] == b[j - 1]:
                got[i][j] = got[i - 1][j - 1] + 1
                r.line(6, set={f"{rows[i]['$']}[{j}]": got[i][j]}, read=[f"{rows[i - 1]['$']}[{j - 1}]"])
                if got[i][j] > best:
                    best = got[i][j]
                    r.line(7, set={"best": best})
        r.line(5)
    r.line(4)
    r.ret(8, best)
    return r.trace(best), best


def walk_pairs(nums):
    """Two loops one after the other: the first counts once, the second walks every pair: pairs(nums). Its walk is the
    loop the rule tries second."""
    r = Rec("count-then-pairs", "example-1", "pairs")
    o1 = r.new("list", items=nums)
    r.line(2, enter={"fn": "pairs", "text": call_text("pairs", nums), "args": [["nums", o1]]}, set={"n": len(nums)})
    r.line(3, loop=0, set={"start": 0})
    r.line(3)
    hits = 0
    r.line(4, set={"hits": 0})
    k = 0
    for i in range(len(nums)):
        r.line(5, loop=i, of=1, set={"i": i})
        for j in range(i + 1, len(nums)):
            r.line(6, loop=j - i - 1, of=2, set={"j": j})
            if nums[i] + nums[j] == 0:
                hits += 1
                r.line(7, set={"hits": hits})
            k += 1
        r.line(6)
    r.line(5)
    r.ret(8, hits)
    return r.trace(hits), hits


def walk_scan_ahead(temps):
    """A second solution of the examples' daily question, written for the set: for each day, look ahead for a warmer one."""
    r = Rec("scan-ahead", "example-1", "daily_temperatures", {"daily_temperatures": {"index": {"i": ["temperatures", "answer"], "j": ["temperatures"]}}})
    o1 = r.new("list", items=temps)
    r.line(2, enter={"fn": "daily_temperatures", "text": call_text("daily_temperatures", temps), "args": [["temperatures", o1]]}, set={"n": len(temps)})
    answer = r.new("list", items=[0] * len(temps))
    r.line(3, set={"answer": answer})
    got = [0] * len(temps)
    for i in range(len(temps)):
        r.line(4, loop=i, set={"i": i})
        for j in range(i + 1, len(temps)):
            r.line(5, loop=j - i - 1, of=1, set={"j": j})
            if temps[j] > temps[i]:
                got[i] = j - i
                r.line(6, set={f"{answer['$']}[{i}]": j - i}, read=[f"o1[{j}]", f"o1[{i}]"])
                r.line(7)
                break
        else:
            r.line(5)
    r.line(4)
    r.ret(8, answer)
    return r.trace(got), got


def walk_closed_form(n):
    """No loop and no call made twice: nothing to step."""
    r = Rec("closed-form", "example-1", "gauss")
    r.line(2, enter={"fn": "gauss", "text": call_text("gauss", n), "args": [["n", n]]}, read=["n"])
    r.ret(2, n * (n + 1) // 2)
    return r.trace(n * (n + 1) // 2), n * (n + 1) // 2


def walk_tally_class(values):
    """A class: a list of what was added and a count of the adds; the test makes it, adds each value, then asks the total.
    class Tally: __init__ sets seen = [] and count = 0; add(x) appends x and counts; total() adds up seen in a loop."""
    r = Rec("keep-a-list", "example-1", "Tally")
    me = r.new("object", type="Tally", fields={})
    r.line(3, enter={"fn": "__init__", "text": "Tally()", "args": [["self", me]]})
    seen = r.new("list", items=[])
    r.line(3, set={f"{me['$']}.seen": seen})
    r.line(4, set={f"{me['$']}.count": 0})
    r.ret(4, None)
    held, answers = [], [None]
    for x in values:
        r.line(7, enter={"fn": "add", "text": call_text("add", x), "args": [["self", me], ["x", x]]}, read=["x"])
        held.append(x)
        r.line(7, set={f"{seen['$']}[{len(held) - 1}]": x})
        r.line(8, set={f"{me['$']}.count": len(held)})
        r.ret(8, None)
        answers.append(None)
    r.line(11, enter={"fn": "total", "text": "total()", "args": [["self", me]]}, set={"s": 0})
    s = 0
    for i, x in enumerate(held):
        r.line(12, loop=i, set={"x": x}, read=[f"{me['$']}.seen"])
        s += x
        r.line(13, set={"s": s}, read=["x"])
    r.line(12, read=[f"{me['$']}.seen"])
    r.ret(14, s)
    answers.append(s)
    calls = ["Tally"] + ["add"] * len(values) + ["total"]
    return r.trace(answers), {"calls": calls, "inputs": [[]] + [[x] for x in values] + [[]]}, answers


def walk_lex(words, asked):
    """A class whose field is a node of its own class: each node keeps a map from a letter to the next node, and whether a word
    ends there. class Lex: __init__ sets root = Node(); insert(word) walks and makes nodes; has(word) walks and answers
    whether a word ends there. class Node: __init__ sets next = {} and end = False."""
    r = Rec("node-per-letter", "example-1", "Lex")
    me = r.new("object", type="Lex", fields={})
    r.line(3, enter={"fn": "__init__", "text": "Lex()", "args": [["self", me]]})
    heap = {}

    def node():
        n = r.new("object", type="Node", fields={})
        r.line(16, enter={"fn": "__init__", "text": "Node()", "args": [["self", n]]})
        nxt = r.new("map", entries=[])
        r.line(16, set={f"{n['$']}.next": nxt})
        r.line(17, set={f"{n['$']}.end": False})
        r.ret(17, None)
        heap[n["$"]] = {"next": nxt, "kids": {}, "end": False}
        return n
    root = node()
    r.line(3, set={f"{me['$']}.root": root})
    r.ret(3, None)
    answers = [None]
    for w in words:
        r.line(6, enter={"fn": "insert", "text": call_text("insert", w), "args": [["self", me], ["word", w]]}, set={"node": root}, read=[f"{me['$']}.root"])
        cur = root
        for i, ch in enumerate(w):
            r.line(7, loop=i, set={"ch": ch}, read=["word"])
            kids = heap[cur["$"]]["kids"]
            r.line(8, read=["ch"])
            if ch not in kids:
                made = node()
                kids[ch] = made
                r.line(9, set={f"{heap[cur['$']]['next']['$']}[{json.dumps(ch)}]": made})
            cur = kids[ch]
            r.line(10, set={"node": cur}, read=[f"{heap[[k for k in heap if heap[k]['kids'] is kids][0]]['next']['$']}[{json.dumps(ch)}]"])
        r.line(7, read=["word"])
        heap[cur["$"]]["end"] = True
        r.line(11, set={f"{cur['$']}.end": True})
        r.ret(11, None)
        answers.append(None)
    for w in asked:
        r.line(13, enter={"fn": "has", "text": call_text("has", w), "args": [["self", me], ["word", w]]}, set={"node": root}, read=[f"{me['$']}.root"])
        cur, found = root, True
        for i, ch in enumerate(w):
            r.line(14, loop=i, set={"ch": ch}, read=["word"])
            kids = heap[cur["$"]]["kids"]
            if ch not in kids:
                r.ret(15, False)
                found = False
                break
            cur = kids[ch]
            r.line(14, set={"node": cur})
        if found:
            r.ret(16, heap[cur["$"]]["end"])
        answers.append(found and heap[cur["$"]]["end"])
    calls = ["Lex"] + ["insert"] * len(words) + ["has"] * len(asked)
    return r.trace(answers), {"calls": calls, "inputs": [[]] + [[w] for w in words] + [[w] for w in asked]}, answers


def stored_run(trace, args, expected, walk=None):
    """A stored run (formats/board.schema.json run) of a trace, its walk chosen by the rule."""
    return {"solution": trace["solution"], "test": trace["test"], "args": args, "expected": expected,
            "walk": walk or ff.choose_steps(trace), "trace": trace}


def question(params, tests, solutions, wrong=()):
    """A question as formats/examples/figures.yaml writes one, for conformance's facts."""
    return {"params": params, "tests": tests, "solutions": list(solutions), "wrong": list(wrong)}


def synthetic():
    """Every run recorded here by rule, each with what it shows: (what, question, run)."""
    out = []
    limit = ff.LIMITS["strip-cells"]["lesson"]
    for what, size in (("a long list at the strip limit", limit), ("a long list one past the strip limit: the run is not offered", limit + 1)):
        nums = [(i * 7) % 10 for i in range(size)]
        trace, s = walk_sum(nums)
        out.append((what, question({"nums": "list<int>"}, {"example-1": {"args": {"nums": nums}, "expected": s}}, ["sum-by-index"]),
                    stored_run(trace, {"nums": nums}, s)))
    trace, s = walk_count_down(4)
    out.append(("a function that calls itself, walked a call each, with the tree of calls",
                question({"k": "int"}, {"example-1": {"args": {"k": 4}, "expected": s}}, ["calls-itself"]), stored_run(trace, {"k": 4}, s)))
    values = [3, 8, 1]
    trace, n = walk_linked(values)
    out.append(("a linked list walked with a cursor, a pointer on the node it holds",
                question({"head": "linked<int>"}, {"example-1": {"args": {"head": values}, "expected": n}}, ["walk-the-chain"]),
                stored_run(trace, {"head": values}, n)))
    nums = [4, 9, 4, 2, 9]
    trace, got = walk_firsts(nums)
    out.append(("two sets, one of them positions tinted on the list",
                question({"nums": "list<int>"}, {"example-1": {"args": {"nums": nums}, "expected": got}}, ["first-places"]),
                stored_run(trace, {"nums": nums}, got)))
    words = ["ab", "cd", "ab", "ef"]
    trace, top = walk_tally(words)
    out.append(("a map keyed by texts and an object drawn as a card",
                question({"words": "list<string>"}, {"example-1": {"args": {"words": words}, "expected": top}}, ["tally-words"]),
                stored_run(trace, {"words": words}, top)))
    trace, best = walk_table("abcab", "cab")
    out.append(("a table the run fills by position, a grid with the cell the code writes",
                question({"a": "string", "b": "string"}, {"example-1": {"args": {"a": "abcab", "b": "cab"}, "expected": best}}, ["fill-the-table"]),
                stored_run(trace, {"a": "abcab", "b": "cab"}, best)))
    nums = [2, -2, 5, -5, 3]
    trace, hits = walk_pairs(nums)
    out.append(("a first loop of one pass, so the loop written next is the walk",
                question({"nums": "list<int>"}, {"example-1": {"args": {"nums": nums}, "expected": hits}}, ["count-then-pairs"]),
                stored_run(trace, {"nums": nums}, hits)))
    trace, args, answers = walk_tally_class([2, 5])
    out.append(("a class: the constructor and the calls the test makes, a step each; a list field, a counted field and the calls",
                question({}, {"example-1": {"args": args, "expected": answers}}, ["keep-a-list"]), stored_run(trace, args, answers)))
    trace, args, answers = walk_lex(["to", "tea"], ["to", "te"])
    out.append(("a class whose field is a node of its own class: a tree of letters, the ends marked",
                question({}, {"example-1": {"args": args, "expected": answers}}, ["node-per-letter"]), stored_run(trace, args, answers)))
    # A wrong idea: the sum walked on a test it fails, so the run line says what the test expects.
    nums = [5, 1, 4]
    trace, s = walk_sum(nums, "sum-by-index", "wrong-trap")
    out.append(("a wrong idea walked on its counterexample: the run line says what the test expects",
                question({"nums": "list<int>"}, {"wrong-trap": {"args": {"nums": nums}, "expected": s + 1}}, ["right-sum"], ["sum-by-index"]),
                stored_run(trace, {"nums": nums}, s + 1)))
    return out


def examples():
    """The examples' traces as stored runs, with the entries whose figures are bound to them: [(entry, question, run)]."""
    index = yaml.safe_load((EXAMPLES / "figures.yaml").read_text())["figures"]
    out = []
    for entry in index:
        if "trace" not in entry:
            continue
        trace = json.loads((EXAMPLES / "traces" / entry["trace"]).read_text())
        q = entry["question"]
        test = q["tests"][trace["test"]]
        walk = ff.choose_steps(trace)
        if walk is None:
            continue
        out.append((entry, q, stored_run(trace, test["args"], test.get("expected"), walk)))
    return out


# ---------------------------------------------------------------------------------------------------------------------------
# The case files (conformance.py writes them under runs/).

COMPARE_RUNS = ("A runner holds a client that performs run and step (formats/client.json with both verbs); session is {room, facts, "
                "values, figures, runs}, runs being formats/board.schema.json runs the page holds. A refusal is compared by code and at; "
                "a hint only has to be there. A resolved figure is compared as resolve/ compares it.")


def facts_of(c, q, runs=()):
    """A question's facts with its wrong ideas and the runs the page offers (facts.runs), as the build writes them."""
    f = c.question_facts({k: v for k, v in q.items() if k != "wrong"})
    f["wrong"] = list(q.get("wrong", []))
    offered = []
    for run in runs:
        made = rr.view(run, f)
        if "refuse" in made:
            continue
        fact = {"solution": run["solution"], "test": run["test"], "steps": made["walked"].last, "by": run["walk"]["steps"],
                **({"fn": run["walk"]["fn"]} if "fn" in run["walk"] else {}), "shows": made["shows"]}
        if run["solution"] in f["wrong"]:
            fact["wrong"] = True
        offered.append(fact)
    if offered:
        f["runs"] = offered
    return f


def session(c, q, runs, room="lesson"):
    return {"room": room, "facts": facts_of(c, q, runs), "values": {"estimates": {}}, "figures": [], "runs": list(runs)}


def every_run(c):
    """(what, question, run) for each example trace once and each run recorded here."""
    out, seen = [], set()
    for entry, q, run in examples():
        key = (run["solution"], run["test"])
        if key not in seen:
            seen.add(key)
            out.append((f"an example's trace: {run['solution']} on {run['test']}", q, run))
    return out + synthetic()


def resolved_out(got):
    if "refuse" in got:
        out = {"refuse": {"code": got["refuse"]["code"], "at": got["refuse"]["at"]}}
        if "problems" in got:
            out["problems"] = got["problems"]
        return out
    return got


def choose_file(c):
    cases = []
    traces = [json.loads(p.read_text()) for p in sorted((EXAMPLES / "traces").glob("*.json"))]
    traces = [(f"an example's trace: {t['solution']} on {t['test']}", t) for t in traces]
    traces += [(what, run["trace"]) for what, _, run in synthetic()]
    traces.append(("no loop and no call made twice: not stepped", walk_closed_form(9)[0]))
    traces.append(("a second solution of the daily question: the outer loop", walk_scan_ahead([50, 52, 49, 55, 51])[0]))
    for n, (what, trace) in enumerate(traces, 1):
        cases.append({"id": f"choose-{n}", "what": what, "trace": trace, "out": ff.choose_steps(trace)})
    return {"about": "How a run is stepped when no figure says (formats/figure.json steps.choose): trace is the solution's trace on its first "
                     "public example; out is the walk, {steps, loop} or {steps, fn}, or null when the solution is not stepped. A runner "
                     "compares out exactly. The page never chooses (it reads each stored run's walk), so this file is the build's and "
                     "the reference's: a client that chooses holds to it.", "cases": cases}


def views_file(c):
    cases = []
    for n, (what, q, run) in enumerate(every_run(c), 1):
        s = session(c, q, [run])
        made = rr.view(run, s["facts"], s["room"])
        out = resolved_out(made) if "refuse" in made else {"figure": made["figure"], "dropped": made["dropped"], "shows": made["shows"]}
        cases.append({"id": f"view-{n}", "what": what, "session": s, "run": {"solution": run["solution"], "test": run["test"]}, "out": out})
    return {"about": "The run view (formats/figure.json steps.view): the scene the cue run puts up for one stored run of the session, made "
                     "by rule. out is {figure, dropped, shows}: the scene whole, the ids of figures dropped for the limits, and the ids "
                     "it shows (facts.runs shows); or the refusal that keeps the run from being offered. A runner compares figure "
                     "whole, dropped and shows in order. " + COMPARE_RUNS, "cases": cases}


def steps_file(c):
    """Every figure bound to a run, resolved at every step: the examples' figures with traces, and every run view."""
    cases = []
    index = yaml.safe_load((EXAMPLES / "figures.yaml").read_text())["figures"]
    docs = {e["file"]: json.loads((EXAMPLES / "figures" / e["file"]).read_text()) for e in index}
    runs = {(r["solution"], r["test"]): (q, r) for _, q, r in examples()}
    n = 0
    for entry in index:
        if "trace" not in entry or entry["file"].startswith("run-view-"):   # a run view example is the rule's own, made below
            continue
        doc = docs[entry["file"]]
        data = doc["data"]
        key = (data["run"]["solution"], data["run"].get("test") or data.get("test"))
        if key not in runs:
            continue
        q, run = runs[key]
        s = session(c, q, [run], entry.get("room", "lesson"))
        s["figures"] = [docs[o["file"]] for o in index if o.get("question") is entry.get("question") and o is not entry and not fr.needs_run(docs[o["file"]])]
        n += 1
        cases.append(step_case(n, "an example figure: " + entry["shows"], doc, s))
    for what, q, run in every_run(c):
        s = session(c, q, [run])
        made = rr.view(run, s["facts"], s["room"])
        if "refuse" in made:
            continue
        n += 1
        cases.append(step_case(n, f"the run view of {what}", made["figure"], s))
    return {"about": "A figure bound to a run, resolved at every step from the start (formats/figure.json steps): figure and session as "
                     "resolve/ has them, with the run's trace in session.runs; out holds one resolution for each step, step 0 first. "
                     "A runner reads the states the figure is shown at (one for each step) and compares each as resolve/ does. Values "
                     "are read where the run is at that step; $wrote and $read name what that step's frames set and read, and nothing "
                     "at the start; a mark with keep holds what it named at each earlier step under kept; a mark whose when fails, or "
                     "that names nothing, is hidden. A part made from a list, a map or an object of the run is keyed o: and the "
                     "object's id in the trace; any other made part, a call of the tree of calls included, by its position. With fill "
                     "dim a cell not yet written takes the tone muted (a grid's cell, which has no tone of its own, keeps its text); "
                     "with fill written it is empty and absent. " + COMPARE_RUNS, "cases": cases}


def step_case(n, what, doc, s):
    states = fr.run_states(doc, s)
    outs = [resolved_out(fr.resolve(doc, s, st)) for st in states]
    return {"id": f"steps-{n}", "what": what, "figure": doc, "session": s, "out": outs}


def lines_file(c):
    cases = []
    for n, (what, q, run) in enumerate(every_run(c), 1):
        s = session(c, q, [run])
        made = rr.view(run, s["facts"], s["room"])
        if "refuse" in made:
            continue
        lines = [rr.report_run({"run": run, "step": k, "made": made}, s["facts"], s["room"]) for k in range(made["walked"].last + 1)]
        cases.append({"id": f"line-{len(cases) + 1}", "what": what, "session": s, "run": {"solution": run["solution"], "test": run["test"]}, "out": lines})
    return {"about": "The board's run line (formats/sheet.json report.run) with the run at each step: out holds report.run for step 0, 1 "
                     "and on to the last, text included. A runner puts the run up (run s on t), steps through it and compares report.run "
                     "whole after each, byte for byte. Lengths count code points. " + COMPARE_RUNS, "cases": cases}


def cue_file(c):
    can = list(c.CLIENT["verbs"]) + [v for v in ("run", "step") if v not in c.CLIENT["verbs"]]
    every = c.EVERY
    cases = []
    line = ("Run monotonic-stack on example-1: step 2 of 5, a pass of a loop each. Now: stack [1], answer [1, 0, 0, 0, 0], i 1, t 52, j 0. "
            "This step: i 1, t 52, j 0, removed stack[0], answer[0] 1, stack[0] 1. Next: i 2, t 49, stack[1] 2.")
    tags = [
        ("a run of a solution on a test, and on the test in view", "[BOARD run monotonic-stack on example-1; run monotonic-stack]", "lesson", {}),
        ("a run's solution is a slug", "[BOARD run Monotonic_Stack]", "lesson", {}),
        ("every form of step", "[BOARD step; step 3; step back; step end]", "lesson", {}),
        ("a second step with no number in one reply is dropped", "[BOARD step; step]", "lesson", {}),
        ("a step with a number, back or end does not count as one", "[BOARD step back; step 2; step; step end]", "lesson", {}),
        ("the steps of a reply are counted across its tags", "[BOARD step]", "lesson", {"counts": {"cues": 1, "points": 0, "steps": 1}}),
        ("an interview has no run", "[BOARD run monotonic-stack; step]", "interview", {}),
        ("a step needs a number in digits", "[BOARD step two]", "lesson", {}),
        ("a value the run line gives counts as given", '[BOARD callout answer:0 "waits 1 day"; step]', "lesson", {"said": [line]}),
        ("a value the next step will give counts as given", '[BOARD step; callout stack:1 "day 2 waits"]', "lesson", {"said": [line]}),
        ("a value nothing gives is still typed", '[BOARD step; callout stack:1 "day 7 waits"]', "lesson", {"said": [line]}),
        ("a live address in a mark", '[BOARD pointer temperatures:@i "today"; highlight answer:@j as good; point @i]', "lesson", {}),
    ]
    for n, (what, tag, room, extra) in enumerate(tags, 1):
        case = c.cue_case(n, tag, room, every, extra.get("said", ()), (), extra.get("counts"), kind="runcue", can=can)
        cases.append({"what": what, **case})
    return {"about": "Tags with run and step, read by a reader whose client performs both verbs (now.can). " + c.COMPARE_CUES
                     + " counts.steps is left out when 0.", "cases": cases}


def board_file(c, ids):
    can = list(c.CLIENT["verbs"]) + [v for v in ("run", "step") if v not in c.CLIENT["verbs"]]
    by = {run["solution"]: (q, run) for _, q, run in every_run(c)}
    q, daily = by["monotonic-stack"]
    scan_trace, scan_out = walk_scan_ahead(q["tests"]["example-1"]["args"]["temperatures"])
    scan = stored_run(scan_trace, q["tests"]["example-1"]["args"], q["tests"]["example-1"]["expected"])
    q2 = dict(q, solutions=list(q.get("solutions", [])) + ["scan-ahead"])
    s = session(c, q2, [daily, scan])
    reply = lambda n: {"reply": n}
    cases = []
    tags = ["see temperatures", "put temperatures = 1 2 3", "run monotonic-stack", "step", "step", "pointer temperatures:@i \"today\"",
            "highlight answer:@j as good", "pointer temperatures:0 \"first\"", reply(1), "step", reply(2), "step", reply(3), "step", reply(4),
            "step", "step back", "step 0", "step end", "step 9", "step 1"]
    cases.append(c.board_case(ids, "a run goes up where the see and put figures of its inputs stood and takes them off; steps forward, back, by "
                                   "number and to the end, and past the end refused; a cue mark on @name follows the run and a step touches it, a "
                                   "mark on a fixed cell ages out", s, tags, can=can))
    tags = ["run monotonic-stack", "step", "highlight temperatures:1 as muted named step-stack", "pointer temperatures:2 \"step i\"",
            "highlight answer:0 as accent", "unmark monotonic-stack:step-wrote", "see run.j", "see run.stack named waiting", "step", "step",
            "run monotonic-stack", "step", "run scan-ahead", "step", "run nothing-here", "run scan-ahead on hidden-1", "clear scan-ahead", "step",
            "point @i", "see run.i"]
    cases.append(c.board_case(ids, "a cue never replaces a mark written with the run view: named is refused, a default id takes -2; see run.name "
                                   "draws a variable and steps with the run; run of the run on the board goes back to its start with its marks; "
                                   "another run takes the first off; an unknown run is refused; a clear of the run view takes the run off", s, tags, can=can))
    q, tree = by["bottom-up-best"]
    s = session(c, q, [tree])
    tags = ["run bottom-up-best on example-tree", "step", "step", "pointer root:@node \"here\"", "step", "step", "step end", "step"]
    cases.append(c.board_case(ids, "a run stepped a call each: a pointer on the node the call holds, the tree of calls with the call in progress", s, tags, can=can))
    q, down = by["calls-itself"]
    s = session(c, q, [down])
    tags = ["see k", "run calls-itself", "step", "clear calls-itself", "put k = 2", "run calls-itself", "step end"]
    cases.append(c.board_case(ids, "a parameter the run view shows only as an item of its variables card is shown: the run takes off its see and "
                                   "put figures, and nothing of it is left beside the run", s, tags, can=can))
    q, tally = by["keep-a-list"]
    s = session(c, q, [tally])
    tags = ["run keep-a-list", "step", "step", "step", "step back", "step end"]
    cases.append(c.board_case(ids, "a class run stepped a call the test makes each: the list field, the card of the count and the calls row with "
                                   "the call just made; the run line says each call and, at the end, every call's answer", s, tags, can=can))
    q, lex = by["node-per-letter"]
    s = session(c, q, [lex])
    tags = ["run node-per-letter", "step", "step", "pointer root:@node \"here\"", "step end"]
    cases.append(c.board_case(ids, "a class whose field is a node of its own class: the tree of letters grows a call at a time, the ends marked, "
                                   "and a cue mark follows the node the call holds", s, tags, can=can))
    q, wrong = next((q, r) for what, q, r in every_run(c) if r["test"] == "wrong-trap")
    s = session(c, q, [wrong])
    tags = ["run sum-by-index", "step", "step end"]
    cases.append(c.board_case(ids, "a wrong idea on its counterexample: the run line says what the test expects", s, tags, can=can))
    return {"about": "Board sequences with a run (formats/figure.json engine.run and engine.step), read as board/ reads them: session opens "
                     "the board, its runs being the runs the page holds; each step is a kept tag or a reply. A runner compares results and "
                     "the report whole, its run and members included. " + COMPARE_RUNS, "cases": cases}


def files(c, ids):
    """The run files, by path under the set."""
    return {
        "runs/choose.json": choose_file(c),
        "runs/views.json": views_file(c),
        "runs/steps.json": steps_file(c),
        "runs/lines.json": lines_file(c),
        "runs/cues.json": cue_file(c),
        "runs/board.json": board_file(c, ids),
    }
