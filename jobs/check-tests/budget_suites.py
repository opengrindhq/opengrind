"""Prints the Swift test suites that hold a speed budget (`withinBudget(`), as a `swift test --filter` pattern.

A suite is the type a call sits in, read from the source (the nearest type declared above the call at its own depth of braces),
not the file's name: one file can hold several suites, named otherwise. Each name is anchored on its target, `Target.Type/`, so a
suite whose name contains another's doesn't run by accident. `jobs/local/local.sh budgets` runs them one test at a time.

  python3 jobs/check-tests/budget_suites.py [ROOT]
"""
import re
import sys
from pathlib import Path

TYPE = re.compile(r"^\s*(?:@\w+(?:\([^)]*\))?\s+)*(?:(?:public|private|fileprivate|internal|final)\s+)*(?:struct|class|enum|actor|extension)\s+(\w+)")


def enclosing_types(text):
    """For each line, the type it sits in at the top level of the file (nil outside any)."""
    out, stack, depth = [], [], 0
    for line in text.split("\n"):
        code = re.sub(r'"(?:[^"\\]|\\.)*"', '""', line.split("//", 1)[0])
        m = TYPE.match(code)
        if m and "{" in code:
            stack.append((m.group(1), depth))
        out.append(stack[0][0] if stack else None)
        depth += code.count("{") - code.count("}")
        while stack and depth <= stack[-1][1]:
            stack.pop()
    return out


def budget_suites(root):
    tests = root / "mac" / "Tests"
    found = set()
    for path in sorted(tests.rglob("*.swift")):
        text = path.read_text(encoding="utf-8")
        if "withinBudget(" not in text or path.name == "Budgets.swift":
            continue
        target = path.relative_to(tests).parts[0]
        for line, owner in zip(text.split("\n"), enclosing_types(text)):
            if "withinBudget(" in line and owner:
                found.add(f"{target}.{owner}/")
    return sorted(found)


def main(argv):
    root = Path(argv[1]) if len(argv) > 1 else Path(__file__).resolve().parents[2]
    suites = budget_suites(root)
    if not suites:
        print("no budget suites found", file=sys.stderr)
        return 1
    print("|".join(re.escape(s) for s in suites))
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
