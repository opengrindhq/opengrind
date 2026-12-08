"""Fails when a Swift test waits on the clock instead of on the thing it waits for (docs/mac/testing.md, "How a test waits").

On a Mac with every core busy, a short deadline or a sleep before a check is how a correct test fails. The rules, each a line:
  timelimit  `.timeLimit(.minutes(N))` under 10: a time limit is a hang catcher, not a budget.
  waitlimit  a wait given its own short deadline (`eventually(timeout: .seconds(10))`, any wait-like call): its target's helper
             waits up to its hang limit only.
  deadline   a deadline under 60 s that a test computes to wait by (`let deadline = .now + ...`, `Date().addingTimeInterval`).
  poll       a loop that sleeps between looks (`for _ in 0..<N`, `while ... sleep`): use the target's `eventually`.
  sleep      a sleep, or a fixed settle (`settle()`, `settleAfterAsyncWork()`), a few lines before a check. Wait for the thing
             (`eventually`, `settle(until:)`, a gate, the code's own signal). A check that nothing happened may sleep: say so on the
             sleep's line or the line above, `// quiet: <what must not happen>`.
  elapsed    a check that something took under 60 s of real time (`now - start < .seconds(N)`, `seconds < 2`, `perCall < 0.05`):
             a speed budget goes in `withinBudget`, a "doesn't wait for X" check gets a ceiling far below a far longer X.
Support/ files and a target's Fixtures.swift (the helpers and fakes) are not read; nor is a loop bounded by `hangLimit`. A line can be let through with `// waits: <reason>`, for the rare real case.

  python3 jobs/check-tests/check_waits.py [ROOT]     exit 1 and one line per finding when anything is found
"""
import re
import sys
from pathlib import Path

SLEEP = re.compile(r"\b(Task\.sleep|Thread\.sleep|usleep\(|RunLoop\.(current|main)\.run\(until)")
# A fixed settle: the Core and Session helpers' `settle()` and the hosted page's `settleAfterAsyncWork()` (not `settle(until:)`).
SETTLE = re.compile(r"(^|[^\w.])(settle\((\d*|_\s*\d+)\)|\w+\.settleAfterAsyncWork\(\))")
WAITLIMIT = re.compile(r"\b(eventually|waitFor|waitUntil|wait|poll)\w*\([^)]*\btimeout:\s*(.*)")
NUMBER_ELAPSED = re.compile(r"#expect\(\s*\w*(seconds|elapsed|took|perCall|perSecond|wall)\w*\s*<=?\s*(\d+(?:\.\d+)?)\b", re.I)
CHECK = re.compile(r"#expect|#require|XCTAssert|XCTFail")
TIMELIMIT = re.compile(r"\.timeLimit\(\.minutes\((\d+)\)\)")
DEADLINE = re.compile(r"(let|var)\s+\w*[dD]eadline\w*\s*=\s*(.*)")
SHORT = re.compile(r"\.(milliseconds|seconds)\(\s*(\d+(?:\.\d+)?)\s*\)|addingTimeInterval\(\s*(\d+(?:\.\d+)?)\s*\)|timeIntervalSinceNow:\s*(\d+(?:\.\d+)?)")
LOOP = re.compile(r"^\s*(for\s+_\s+in\s+0\.\.<|while\b|repeat\b)")
ELAPSED = re.compile(r"#expect\(.*(ContinuousClock\.now|clock\.now|Date\(\))\s*-\s*\w+.*<\s*\.(milliseconds|seconds)\(\s*(\d+(?:\.\d+)?)\s*\)")
SECONDS = {"milliseconds": 0.001, "seconds": 1.0}


def seconds_in(text):
    """The shortest duration written in `text`, in seconds, or None."""
    found = []
    for m in SHORT.finditer(text):
        if m.group(1):
            found.append(float(m.group(2)) * SECONDS[m.group(1)])
        else:
            found.append(float(m.group(3) or m.group(4)))
    return min(found) if found else None


def loop_body(lines, i):
    """The text of the loop that starts on line `i`, to its closing brace (at most 8 lines)."""
    depth, taken = 0, []
    for line in lines[i:i + 8]:
        code = line.split("//", 1)[0]
        taken.append(code)
        depth += code.count("{") - code.count("}")
        if depth <= 0 and "{" in "".join(taken):
            break
    return "\n".join(taken)


def allowed(lines, i, marker):
    return any(marker in lines[j] for j in (i - 1, i) if 0 <= j < len(lines))


def findings(path, text):
    lines = text.split("\n")
    out = []
    for i, line in enumerate(lines):
        code = line.split("//", 1)[0]
        if allowed(lines, i, "// waits:"):
            continue
        m = TIMELIMIT.search(code)
        if m and int(m.group(1)) < 10:
            out.append((i, "timelimit", f".timeLimit(.minutes({m.group(1)})) is a budget: use .minutes(10), a hang catcher"))
        m = WAITLIMIT.search(code)
        if m:
            s = seconds_in(m.group(2))
            if s is not None and s < 60:
                out.append((i, "waitlimit", f"a wait with its own {s:g} s deadline: the target's helper waits up to its hang limit only"))
        m = DEADLINE.search(code)
        if m:
            s = seconds_in(m.group(2))
            if s is not None and s < 60:
                out.append((i, "deadline", f"a {s:g} s deadline: wait with the target's eventually, whose limit only catches a hang"))
        if LOOP.search(code):
            body = loop_body(lines, i)
            if SLEEP.search(body) and "hangLimit" not in "\n".join(lines[max(0, i - 2):i + 1]):
                out.append((i, "poll", "a loop that sleeps between looks: use the target's eventually"))
                continue
        if (SLEEP.search(code) or SETTLE.search(code)) and not allowed(lines, i, "// quiet:"):
            # The next few statements, comments left out: a check among them reads what the sleep was waiting for.
            after = [l for l in lines[i + 1:i + 8] if l.strip() and not l.strip().startswith("//")][:4]
            if any(CHECK.search(l) for l in after):
                out.append((i, "sleep", "a sleep or a fixed settle before a check: wait for the thing itself; for a check that "
                                        "nothing happened, mark the sleep `// quiet: <what must not happen>`"))
        m = NUMBER_ELAPSED.search(code)
        if m and "withinBudget" not in code and float(m.group(2)) < 60:
            out.append((i, "elapsed", "a real-time limit under 60 s: a speed budget goes in withinBudget; a 'doesn't wait for X' "
                                      "check needs a ceiling far below a far longer X"))
        m = ELAPSED.search(code)
        if m and float(m.group(3)) * SECONDS[m.group(2)] < 60:
            out.append((i, "elapsed", "a real-time limit under 60 s: a speed budget goes in withinBudget; a 'doesn't wait for X' "
                                      "check needs a ceiling far below a far longer X"))
    return [(path, i + 1, rule, why) for i, rule, why in out]


def main(argv):
    root = Path(argv[1]) if len(argv) > 1 else Path(__file__).resolve().parents[2]
    tests = root / "mac" / "Tests"
    found = []
    for path in sorted(tests.rglob("*.swift")):
        if "Support" in path.relative_to(tests).parts or path.name in ("Fixtures.swift", "Budgets.swift", "TestInputs.swift"):
            continue
        found += findings(path.relative_to(root), path.read_text(encoding="utf-8"))
    for path, line, rule, why in found:
        print(f"{path}:{line}: {rule}: {why}")
    if found:
        print(f"{len(found)} test waits on the clock; see docs/mac/testing.md, 'How a test waits'", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
