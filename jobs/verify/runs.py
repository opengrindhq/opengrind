"""Stored runs of a DSA function or class question: which solutions are walked on which tests, how each is stepped, what the
run view will show, and the checks every stored run must pass.

    python jobs/verify/runs.py check [question-id ...] [--every=N] [--twice]     the checks, and the numbers, over a set of questions
    python jobs/verify/runs.py one question-id solution test                    prints the record, for a look

The build calls runs_of(); verify.py calls check_question(). Nothing here is chosen for one question.
"""
import json
import os
import re
import subprocess
import sys
import tempfile
import time
from pathlib import Path

import jsonschema
import yaml
from referencing import Registry, Resource

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
sys.path.insert(0, str(HERE))
import figure_format as ff  # noqa: E402
import question_figures as qf  # noqa: E402
import run_reading as rr  # noqa: E402
import runner  # noqa: E402

FORMATS = ROOT / "formats"
RECORDER = ROOT / "mac/Sources/OpenGrindRunner/Resources/Harness/recorder.py"   # the app's own file: one recorder, no copy
BOARD = json.loads((FORMATS / "board.schema.json").read_text())
TRACE = json.loads((FORMATS / "trace.schema.json").read_text())
_registry = Registry().with_resources([("opengrind/trace.schema.json", Resource.from_contents(TRACE)), ("opengrind/board.schema.json", Resource.from_contents(BOARD))])
TRACE_OK = jsonschema.Draft202012Validator(TRACE)
RUN_OK = jsonschema.Draft202012Validator({"$ref": "opengrind/board.schema.json#/$defs/run"}, registry=_registry)
FACTS_RUN_OK = jsonschema.Draft202012Validator({"$ref": "opengrind/board.schema.json#/$defs/facts/properties/runs"}, registry=_registry)

CAP = 32768                                   # board.schema.json boardData.runs: bytes of JSON for all of a question's runs
TEACH = ff.LIMITS["teach"]["lesson"]          # formats/figure.json limits: steps a lesson takes one a reply
STEPS = ff.LIMITS["steps"]["lesson"]          # and the most it offers
_ID = BOARD["$defs"]["id"]
ID_OK = lambda text: bool(re.fullmatch(_ID["pattern"], text)) and len(text) <= _ID.get("maxLength", 1 << 30)   # noqa: E731


class Fault(Exception):
    """A stored run that breaks a rule of the formats: a fault of the recorder, never of a question."""


# ---------------------------------------------------------------- recording

def record_batch(specs):
    """The recorder's answers to these records, run in one process with the hash seed fixed."""
    if not specs:
        return []
    with tempfile.TemporaryDirectory(prefix="opengrind-rec-") as d:
        d = Path(d)
        (d / "in.json").write_text(json.dumps(specs))
        env = {**os.environ, "PYTHONHASHSEED": "0", "PYTHONDONTWRITEBYTECODE": "1"}
        try:
            p = subprocess.run([sys.executable, "-B", str(RECORDER), str(d / "in.json"), str(d / "out.json")], env=env, cwd=d,
                               capture_output=True, text=True, timeout=20 + 12 * len(specs))
        except subprocess.TimeoutExpired:
            return [{"refused": {"code": "too-slow", "why": "the recorder took too long"}} for _ in specs]
        if p.returncode:
            raise Fault("the recorder failed: " + p.stderr[-1500:])
        return json.loads((d / "out.json").read_text())


# ---------------------------------------------------------------- what to record

class Question:
    """The parts of a question folder that a run needs: its signature, its solutions' Python, its tests."""

    def __init__(self, folder):
        self.dir = Path(folder)
        self.q = yaml.safe_load((self.dir / "question.yaml").read_text())
        self.sig = self.q["signature"]
        self.solutions = yaml.safe_load((self.dir / "solutions/solutions.yaml").read_text())
        self.compare = self.q.get("compare") or {"mode": "exact"}
        self._tests = None
        self._checker = False

    def tests(self):
        """{id: {"args", "expected"}} for the public examples and the hidden tests (a generated one is made when asked for)."""
        if self._tests is None:
            tests = {}
            for name in ("examples", "hidden"):
                for t in json.loads((self.dir / f"tests/{name}.json").read_text()):
                    tests[t["id"]] = {**t, "public": name == "examples"}
            self._tests = tests
        return self._tests

    def args_of(self, test_id):
        t = self.tests()[test_id]
        if "args" in t:
            return t["args"]
        import importlib.util
        spec = importlib.util.spec_from_file_location("large", self.dir / "tests/large.py")
        gen = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(gen)
        rng_spec = importlib.util.spec_from_file_location("rng", self.dir.parents[2] / "schema/rng.py")
        rng = importlib.util.module_from_spec(rng_spec)
        rng_spec.loader.exec_module(rng)
        return getattr(gen, t["generator"])(rng.Rng(t["seed"]))

    def judge(self, test_id, actual, args):
        """Whether an answer is the test's expected one under the question's compare mode, as verify judges it."""
        if self.compare.get("mode") == "checker" and self._checker is False:
            ns = {"__name__": "checker"}
            exec(compile((self.dir / self.compare["checker"]).read_text(), "checker", "exec"), ns)
            self._checker = ns["check"]
        return runner.matches(self.tests()[test_id]["expected"], actual, self.compare, args, self._checker or None)

    def code_of(self, solution_id):
        for a in self.solutions.get("approaches") or []:
            if a.get("id") == solution_id and isinstance(a.get("code"), dict) and "python" in a["code"]:
                return (self.dir / "solutions" / a["code"]["python"]).read_text(), False
        for w in self.solutions.get("wrongApproaches") or []:
            if w.get("id") == solution_id and w.get("code"):
                return (self.dir / "wrong" / w["code"]).read_text(), True
        return None, False


def pairs(facts, named=()):
    """The runs to record, in order (formats/board.schema.json boardData.runs): one runnable solution on the first public
    example, the runs the question's figures step, each wrong idea on its counterexample, then the remaining solution runs.
    named is [(solution, test)] in the figures' order; a run named twice is recorded once, at its first place."""
    out = []
    solutions, tests = facts["solutions"], facts["tests"]
    if solutions and tests:
        out += [(solutions[0], tests[0], False)]
    out += [(s, t, None) for s, t in named]
    out += [(w, t, True) for w, t in facts["wrong"] if t]
    if solutions and tests:
        out += [(solutions[0], t, False) for t in tests[1:]]
        out += [(s, tests[0], False) for s in solutions[1:]]
    seen, kept = set(), []
    for s, t, wrong in out:
        if (s, t) not in seen:
            seen.add((s, t))
            kept.append((s, t, wrong))
    return kept


def named_runs(folder, facts):
    """The (solution, test) of each run a question's written figures step (data.run), in the order figures.yaml has them.
    A run without its own test steps the figure's test, else the question's example."""
    if not qf.written(folder):
        return []
    example = (facts.get("example") or {}).get("id") or (facts["tests"][0] if facts.get("tests") else None)
    out = []
    for fig in qf.figures(folder):
        data = fig.get("data") or {}
        run = data.get("run")
        if not isinstance(run, dict) or run.get("given") or not run.get("solution"):
            continue
        test = run.get("test") or data.get("test") or example
        if test:
            out.append((run["solution"], test))
    return out


# ---------------------------------------------------------------- how a run is stepped, and what its view shows

def choose_walk(trace):
    """formats/figure.json steps.choose: (walk, steps) from the trace of a solution on its first test, or None. The reference
    chooses (figure_format.choose_steps), so the build and the reference can't drift."""
    walk = ff.choose_steps(trace)
    return None if walk is None else (walk, len(ff.replay(trace, walk)) - 1)


def view_of(run, facts):
    """formats/figure.json steps.view: the run view the reference makes of a stored run in a lesson, checked at every step, as
    (ids of its figures in order, None), or (None, why) when the limits refuse even the parameters' figures and the run is not
    offered. The page's engine makes the same view from the same run; conformance holds the two equal."""
    got = rr.view(run, facts, "lesson")
    if "refuse" in got:
        return None, f"the run view is refused: {got['refuse']['code']} at {got['refuse']['at']}"
    return got["shows"], None


def view_ids(trace, walk, facts):
    """The ids of the run view's figures, in order (view_of, for a trace without a stored run around it)."""
    run = {"solution": trace["solution"], "test": trace["test"], "args": {}, "expected": None, "walk": walk, "trace": trace}
    return view_of(run, facts)[0]


# ---------------------------------------------------------------- the runs of one question

def run_of(spec_answer, solution, test, expected, args, walk):
    return {"solution": solution, "test": test, "args": args, "expected": expected, "walk": walk, "trace": spec_answer}


_cache = {}
_FACTS = None


def _work(folder):
    """One question's runs, made in a worker process. A fault of any kind is said and leaves the question without runs."""
    try:
        return str(Path(folder).resolve()), _runs_of(Path(folder), _FACTS(folder))
    except Exception as e:  # noqa: BLE001
        return str(Path(folder).resolve()), {"runs": [], "facts": [], "refused": [], "dropped": [], "faults": [f"{type(e).__name__}: {e}"[:300]], "recorded": 0}


def prefetch(folders, facts_of, processes=None):
    """Makes the runs of many questions at once, in processes that share what the caller has loaded, so runs_of finds them done.
    Choosing a walk and working out what the view shows is Python work, so threads would not help. facts_of(folder) is the
    question's facts, without runs. What a question's runs are depends on nothing but its own folder."""
    global _FACTS
    import multiprocessing
    _FACTS = facts_of
    todo = [f for f in folders if str(Path(f).resolve()) not in _cache]
    with multiprocessing.get_context("fork").Pool(processes or max(1, (os.cpu_count() or 2) - 1)) as pool:
        for key, got in pool.imap_unordered(_work, todo, chunksize=8):
            _cache[key] = got


def runs_of(folder, facts):
    """The runs a question's page holds, its facts' runs, and what was left out and why:
    {"runs": [...], "facts": [...], "refused": [(solution, test, code, why)], "dropped": [(solution, test, why)], "faults": [text]}."""
    key = str(Path(folder).resolve())
    if key not in _cache:
        _cache[key] = _runs_of(Path(folder), facts)
    return _cache[key]


def _runs_of(folder, facts):
    out = {"runs": [], "facts": [], "refused": [], "dropped": [], "faults": [], "recorded": 0}
    if facts.get("kind") not in ("function", "class"):
        return out
    # A DSA question holds its signature in question.yaml; a design question whose class is in its build (an LLD question) has no run.
    if "signature" not in (yaml.safe_load((folder / "question.yaml").read_text()) or {}):
        return out
    q = Question(folder)
    todo = []
    for solution, test, wrong in pairs(facts, named_runs(folder, facts)):
        if not (ID_OK(solution) and ID_OK(test)):
            out["dropped"].append((solution, test, "an id longer than the board's ids"))
            continue
        code, is_wrong = q.code_of(solution)
        wrong = is_wrong if wrong is None else wrong
        if code is None or test not in q.tests() or q.tests()[test].get("expected") is None:
            continue
        try:
            args = q.args_of(test)
        except Exception as e:  # noqa: BLE001 - a generator that fails is the question's own fault, found by verify
            out["dropped"].append((solution, test, f"its test could not be made: {e}"))
            continue
        todo.append((solution, test, wrong, code, args))
    specs = [{"source": code, "signature": runner.runner_signature(q.sig), "args": runner.positional(q.sig, args),
              "solution": solution, "test": test} for solution, test, _, code, args in todo]
    try:
        answers = record_batch(specs)
    except Fault as e:
        out["faults"].append(str(e))
        return out
    walks, held = {}, []
    for (solution, test, wrong, code, args), answer in zip(todo, answers):
        if "refused" in answer:
            out["refused"].append((solution, test, answer["refused"]["code"], answer["refused"]["why"]))
            continue
        out["recorded"] += 1
        trace, actual = answer["trace"], answer["actual"]
        problem = trace_problem(trace)
        if problem:
            out["faults"].append(f"{solution} on {test}: {problem}")
            continue
        right = q.judge(test, actual, args)
        if right == wrong:
            out["faults"].append(f"{solution} on {test}: " + ("a wrong idea gives the expected answer" if wrong else "the answer is not the expected one"))
            continue
        if solution not in walks:
            walks[solution] = choose_walk(trace)
        if walks[solution] is None:
            out["dropped"].append((solution, test, "no walk of 2 to 200 steps"))
            continue
        walk = walks[solution][0]
        steps = len(ff.replay(trace, walk)) - 1
        if not 2 <= steps <= STEPS:
            out["dropped"].append((solution, test, f"{steps} steps on this test"))
            continue
        run = run_of(trace, solution, test, q.tests()[test]["expected"], args, walk)
        shows, why = view_of(run, facts)
        if shows is None:
            out["dropped"].append((solution, test, why))
            continue
        held.append((run, wrong, steps, shows))
    size, kept = 0, []
    for run, wrong, steps, shows in held:
        add = len(json.dumps(run, separators=(",", ":"), ensure_ascii=False).encode()) + 1
        if size + add > CAP:
            out["dropped"].append((run["solution"], run["test"], f"over the {CAP} bytes a page's runs may take"))
            continue
        size += add
        kept.append((run, wrong, steps, shows))
    for run, wrong, steps, shows in kept:
        walk = run["walk"]
        entry = {"solution": run["solution"], "test": run["test"], "steps": steps, "by": walk["steps"], "shows": shows}
        if walk["steps"] == "call" and "fn" in walk:   # a class's calls the test makes have no fn
            entry["fn"] = walk["fn"]
        if wrong:
            entry["wrong"] = True
        out["facts"].append(entry)
        out["runs"].append(run)
    out["bytes"] = size
    return out


def trace_problem(trace):
    """What is wrong with a trace under the formats, or None: its schema, and a replay of the walks that read it."""
    err = next(iter(TRACE_OK.iter_errors(trace)), None)
    if err:
        return f"the trace breaks its schema at {err.json_path}: {err.message[:200]}"
    try:
        ff.replay(trace, {"steps": "line"})
    except Exception as e:  # noqa: BLE001
        return f"the trace does not replay: {e}"
    try:
        json.dumps(trace, ensure_ascii=False).encode("utf-8")
    except UnicodeEncodeError:
        return "the trace holds text that is not UTF-8"
    return replay_problem(trace)


def replay_problem(trace):
    """The value the last frame returns, followed through the heap the frames built, is the answer the run was judged on: the
    proof that the frames, taken together, say what the code did. Left alone where the two are written differently: a set,
    an object, an answer given by the argument changed in place. A class's run is checked call by call (class_problem)."""
    if ff.class_run(trace):
        return class_problem(trace)
    state = {"stack": [], "heap": {}, "calls": [], "leaving": 0, "written": set(), "wrote": set(), "read": set()}
    for frame in trace["frames"]:
        ff.apply_frame(state, frame)
    out = trace["frames"][-1].get("exit")
    if out is None or "result" not in trace:
        return None
    seen, queue = set(), [out]
    while queue:   # an answer that holds a set or an object is written differently by the harness
        v = queue.pop()
        if isinstance(v, dict) and v.get("$") in state["heap"] and v["$"] not in seen:
            seen.add(v["$"])
            obj = state["heap"][v["$"]]
            if obj["kind"] in ("set", "object"):
                return None
            queue += obj.get("items", []) + [x for _, x in obj.get("entries", [])]
    got = ff.plain(state, out)
    if json.dumps(got, sort_keys=True) != json.dumps(trace["result"], sort_keys=True) and runner.canonical(got) != runner.canonical(trace["result"]):
        return f"the frames end with {json.dumps(got)[:60]} and the run answered {json.dumps(trace['result'])[:60]}"
    return None


def unwritten(state, value):
    """Whether a value reaches a set or an object, which the harness writes differently from the frames."""
    seen, queue = set(), [value]
    while queue:
        v = queue.pop()
        if isinstance(v, dict) and v.get("$") in state["heap"] and v["$"] not in seen:
            seen.add(v["$"])
            obj = state["heap"][v["$"]]
            if obj["kind"] in ("set", "object"):
                return True
            queue += obj.get("items", []) + [x for _, x in obj.get("entries", [])]
    return False


def class_problem(trace):
    """replay_problem for a class's run: what each call the test makes returns, read when it returns, is that call's entry of
    the run's answers. They are paired from the end, as a call that runs no line of its own (a class with no constructor of
    its own) leaves no frame. An answer the harness writes as null (a method that returns nothing, an output piped into a
    later call) is not compared, nor one that reaches a set or an object."""
    state = {"stack": [], "heap": {}, "calls": [], "leaving": 0, "written": set(), "wrote": set(), "read": set()}
    returned = []   # (the call's text, what it returned as the answer reads, or None when it is not compared)
    for frame in trace["frames"]:
        ff.apply_frame(state, frame)
        if "enter" in frame and len(state["stack"]) == 1:
            returned.append([frame["enter"]["text"], None])
        if "exit" in frame and len(state["stack"]) == 1:
            out = frame["exit"]
            returned[-1][1] = None if unwritten(state, out) else [ff.plain(state, out)]
    if "result" not in trace:
        return None
    result = trace["result"]
    if not isinstance(result, list) or len(returned) > len(result):
        return f"the frames make {len(returned)} calls and the run answered {json.dumps(result)[:60]}"
    for (text, got), want in zip(returned, result[len(result) - len(returned):]):
        if got is None or want is None:
            continue
        got = got[0]
        if json.dumps(got, sort_keys=True) != json.dumps(want, sort_keys=True) and runner.canonical(got) != runner.canonical(want):
            return f"the frames end {text[:40]} with {json.dumps(got)[:40]} and the run answered {json.dumps(want)[:40]}"
    return None


# ---------------------------------------------------------------- the checks

def check_question(folder, facts, twice=False):
    """Everything a stored run must satisfy, for one question: a list of (ok, message). Results equal expected answers (a wrong
    idea's differs), every trace and run and facts entry fits its schema, the same input gives the same bytes."""
    got = runs_of(folder, facts)
    checks = [(not got["faults"], "every recorded run is the judged run" + (f"; {got['faults'][:2]}" if got["faults"] else ""))]
    bad = [f"{r['solution']} on {r['test']}: {e.message[:120]}" for r in got["runs"] for e in RUN_OK.iter_errors(r)]
    checks.append((not bad, "every stored run fits board.schema.json" + (f"; {bad[:2]}" if bad else "")))
    bad = [e.message[:160] for e in FACTS_RUN_OK.iter_errors(got["facts"])] if got["facts"] else []
    checks.append((not bad, "facts.runs fits board.schema.json" + (f"; {bad[:2]}" if bad else "")))
    problems = [f"{r['solution']} on {r['test']}: {p}" for r in got["runs"] if (p := trace_problem(r["trace"]))]
    checks.append((not problems, "every stored trace fits trace.schema.json and replays" + (f"; {problems[:2]}" if problems else "")))
    over = got.get("bytes", 0) > CAP
    checks.append((not over, f"a page's runs stay under {CAP} bytes ({got.get('bytes', 0)})"))
    if twice and got["runs"]:
        again = _runs_of(Path(folder), facts)
        same = json.dumps(again["runs"], sort_keys=True) == json.dumps(got["runs"], sort_keys=True)
        checks.append((same, "recorded twice, the runs are the same bytes"))
    return checks, got


def main():
    sys.path.insert(0, str(ROOT / "mac/tools/board-bench"))
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    flags = dict(a[2:].split("=", 1) if "=" in a else (a[2:], True) for a in sys.argv[1:] if a.startswith("--"))
    if not args:
        sys.exit(__doc__)
    import sheet
    cat = ROOT / "catalog/questions/dsa"
    if args[0] == "one":
        facts = sheet.facts(cat / args[1])
        q = Question(cat / args[1])
        code, _ = q.code_of(args[2])
        spec = {"source": code, "signature": runner.runner_signature(q.sig), "args": runner.positional(q.sig, q.args_of(args[3])),
                "solution": args[2], "test": args[3]}
        print(json.dumps(record_batch([spec])[0], indent=1))
        return
    if args[0] != "check":
        sys.exit(__doc__)
    ids = args[1:] or sorted(p.name for p in cat.iterdir() if p.is_dir())
    if flags.get("every"):
        ids = ids[::int(flags["every"])]
    library = sheet.load_library()
    started, failed, totals = time.monotonic(), 0, {"questions": 0, "with": 0, "runs": 0, "recorded": 0, "bytes": [], "steps": [], "refused": {}, "dropped": 0}
    for qid in ids:
        folder = cat / qid
        facts = sheet.facts(folder, library)
        if facts.get("kind") not in ("function", "class"):
            continue
        checks, got = check_question(folder, facts, twice=bool(flags.get("twice")))
        totals["questions"] += 1
        totals["with"] += bool(got["runs"])
        totals["runs"] += len(got["runs"])
        totals["recorded"] += got["recorded"]
        totals["dropped"] += len(got["dropped"])
        totals["bytes"].append(got.get("bytes", 0))
        totals["steps"] += [e["steps"] for e in got["facts"]]
        for _, _, code, _ in got["refused"]:
            totals["refused"][code] = totals["refused"].get(code, 0) + 1
        for ok, msg in checks:
            if not ok:
                failed += 1
                print(f"FAIL {qid}: {msg}")
    t = totals
    pct = lambda xs, p: sorted(xs)[int(len(xs) * p)] if xs else 0   # noqa: E731
    print(f"{t['questions']} function and class questions, {t['with']} with a run ({100 * t['with'] / max(1, t['questions']):.0f}%), {t['runs']} runs kept, "
          f"{t['recorded']} recorded, {t['dropped']} dropped, refused {t['refused']}")
    print(f"steps per run: median {pct(t['steps'], .5)}, 90th {pct(t['steps'], .9)}; bytes per question: median {pct(t['bytes'], .5)}, 90th {pct(t['bytes'], .9)}, "
          f"largest {max(t['bytes'], default=0)}; {time.monotonic() - started:.0f} s")
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
