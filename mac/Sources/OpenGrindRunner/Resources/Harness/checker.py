"""Runs a dossier's custom checker for CompareMode.custom.

    python3 checker.py check.py cases.json verdicts.json

check.py defines `check(args, expected, actual) -> bool`. Every value is plain JSON data:
linked lists and trees arrive in their array form. cases.json is a list of
{"args", "expected", "actual"} objects; verdicts.json receives one entry per case,
{"passed": bool} or {"error": "..."}, so a checker that raises on one case does not
hide the verdicts for the others.
"""

import json
import sys
import traceback


def main():
    checker_path, cases_path, verdicts_path = sys.argv[1:4]
    with open(checker_path, encoding="utf-8") as f:
        source = f.read()
    namespace = {"__name__": "checker"}
    verdicts = []
    with open(cases_path, encoding="utf-8") as f:
        cases = json.load(f)
    try:
        exec(compile(source, "checker", "exec"), namespace)
        check = namespace["check"]
    except Exception:  # noqa: BLE001
        error = "the custom checker failed to load: " + traceback.format_exc(limit=1).strip().splitlines()[-1]
        verdicts = [{"error": error} for _ in cases]
        check = None
    if check is not None:
        for case in cases:
            try:
                verdicts.append({"passed": bool(check(case["args"], case["expected"], case["actual"]))})
            except Exception as exc:  # noqa: BLE001
                verdicts.append({"error": f"the custom checker raised {type(exc).__name__}: {exc}"})
    with open(verdicts_path, "w", encoding="utf-8") as f:
        json.dump(verdicts, f)


if __name__ == "__main__":
    main()
