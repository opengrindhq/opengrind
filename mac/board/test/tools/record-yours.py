"""Records a run of "the learner's code" from a built question page, for run-walk.mjs --yours: no model, no app.

    python record-yours.py PAGE.json [--slip OLD=>NEW] [--limit 4] [--python-solution ID]

PAGE.json is a build's q/<id>.json. The page's own Python solution is copied and given one slip of the kind a learner makes: a
boundary one off, a comparison one short or one over, a loop that stops a step early. Each slip is run through the Mac app's own
recorder (OpenGrindRunner/Resources/Harness/recorder.py, one process) on the page's tests that carry their arguments, and kept
when a test the learner would see (an example, else a hidden one) gives another answer than the expected one, or stops at an
error. --slip names the one slip to make instead (the text is replaced where it first occurs).

Prints a list of cases as JSON, each in the shape of jobs/verify/conformance/live/trace.json: {id, what, session, run, slip}.
The session is the open of a lesson on the page's board data; the run is the trace call's run, with no walk, as the app brings
it. The first case is the shortest failing example of the first slip that fails one; later cases are the other slips'. A page
that is not a function question with Python code, or that compares in any way but exactly, gives none.
"""
import json
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
RECORDER = ROOT / "mac/Sources/OpenGrindRunner/Resources/Harness/recorder.py"
sys.path.insert(0, str(ROOT / "jobs/verify"))
from runner import runner_signature  # noqa: E402

# A slip: a pattern and what replaces it. Each occurrence of each pattern is one slip, in the order of the code.
SLIPS = [
    (r"(?<![<=\-])<=(?!=)", "<", "a comparison one short"),
    (r"(?<![<>=\-])<(?![<=])", "<=", "a comparison one over"),
    (r">=", ">", "a comparison one short"),
    (r"(?<![\-<>=])>(?![>=])", ">=", "a comparison one over"),
    (r"range\(len\((\w+)\)\)", r"range(len(\1) - 1)", "a loop that stops a step early"),
    (r"range\((\w+)\)", r"range(\1 - 1)", "a loop that stops a step early"),
    (r" - 1\b", "", "a boundary one over"),
    (r" \+ 1\b", "", "a boundary one short"),
]


def candidates(source, limit):
    """Every distinct source with one slip, as (source, what)."""
    seen, out = {source}, []
    for pattern, replacement, what in SLIPS:
        for match in re.finditer(pattern, source):
            changed = source[: match.start()] + match.expand(replacement) + source[match.end():]
            if changed not in seen:
                seen.add(changed)
                out.append((changed, f"{what}: {match.group(0).strip()} became {match.expand(replacement).strip() or 'nothing'}"))
    return out


def record_batch(specs):
    if not specs:
        return []
    with tempfile.TemporaryDirectory(prefix="opengrind-yours-") as d:
        d = Path(d)
        (d / "in.json").write_text(json.dumps(specs))
        env = {**os.environ, "PYTHONHASHSEED": "0", "PYTHONDONTWRITEBYTECODE": "1"}
        try:
            p = subprocess.run([sys.executable, "-B", str(RECORDER), str(d / "in.json"), str(d / "out.json")], env=env, cwd=d,
                               capture_output=True, text=True, timeout=30 + 6 * len(specs))
        except subprocess.TimeoutExpired:
            return [{"refused": {"code": "too-slow"}} for _ in specs]
        if p.returncode:
            raise SystemExit("the recorder failed: " + p.stderr[-1500:])
        return json.loads((d / "out.json").read_text())


def main(argv):
    if not argv or argv[0].startswith("--"):
        raise SystemExit(__doc__)
    page = json.loads(Path(argv[0]).read_text())
    take = lambda flag: argv[argv.index(flag) + 1] if flag in argv else None  # noqa: E731
    limit = int(take("--limit") or 4)
    sig = page.get("signature") or {}
    if sig.get("kind") != "function" or (page.get("compare") or {"mode": "exact"}).get("mode", "exact") != "exact":
        print("[]")
        return
    approaches = [a for a in (page.get("solutions") or {}).get("approaches", []) if isinstance(a.get("code"), dict) and a["code"].get("python")]
    wanted = take("--python-solution")
    approach = next((a for a in approaches if a["id"] == wanted), None) or next((a for a in approaches if a.get("optimal")), None) or (approaches[0] if approaches else None)
    tests = [(t, True) for t in (page.get("tests") or {}).get("examples", []) if "args" in t]
    tests += [(t, False) for t in (page.get("tests") or {}).get("hidden", []) if "args" in t]
    if not approach or not tests:
        print("[]")
        return
    source = approach["code"]["python"]
    slip = take("--slip")
    if slip:
        old, _, new = slip.partition("=>")
        mutated = [(source.replace(old, new, 1), f"{old} became {new or 'nothing'}")] if old in source else []
    else:
        mutated = candidates(source, limit)
    signature = runner_signature(sig)
    positional = lambda t: [t["args"][p["name"]] for p in sig["params"]]  # noqa: E731
    specs, index = [], []
    for m, (code, what) in enumerate(mutated):
        for t, public in tests:
            specs.append({"source": code, "signature": signature, "args": positional(t), "solution": "yours", "test": t["id"],
                          "stops": True, "limits": {"seconds": 0.8}})
            index.append((m, t, public))
    answers = record_batch(specs)
    cases = []
    for m, (code, what) in enumerate(mutated):
        failed = [(t, public, a) for (mm, t, public), a in zip(index, answers) if mm == m and "trace" in a and a.get("actual") != t["expected"]]
        shown = [f for f in failed if f[1]] or failed[:1]
        if not shown:
            continue
        t, public, a = min(shown, key=lambda f: len(json.dumps(f[0]["args"], separators=(",", ":"))))
        board = page.get("board") or {}
        cases.append({
            "id": f"{page['id']}-slip-{m + 1}",
            "what": f"{page['id']}: the page's {approach['id']} with {what}, on {t['id']}",
            "slip": what,
            "session": {"room": "lesson", "facts": board.get("facts", {}), "figures": board.get("figures", []), "values": board.get("values", {}),
                        "runs": board.get("runs", [])},
            "run": {"solution": "yours", "test": t["id"], "args": t["args"], "expected": t["expected"], "trace": a["trace"]},
            "code": code,
        })
        if len(cases) >= limit:
            break
    print(json.dumps(cases))


if __name__ == "__main__":
    main(sys.argv[1:])
