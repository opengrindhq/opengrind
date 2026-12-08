"""Runs the harness fixtures in mac/Tests/HarnessKinds through runner.py: each kind the harnesses build
(graphs, random-pointer lists, node references, provided APIs, codecs ...), in every
language that has a solution there.

    python jobs/verify/kinds.py [--lang=python,cpp] [fixture ...]

A fixture is a folder with fixture.json ({"signature", "tests", optional "mustFail"}) and one solution
per language. Every test must pass; with "mustFail", every test must fail, and when "mustFail" is a
non-empty string the failure's message must contain it. The app runs the same folders
(KindCoverageTests.swift).
"""
import json, sys
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import runner  # noqa: E402

FIXTURES = Path(__file__).resolve().parents[2] / "mac/Tests/HarnessKinds"
FILES = {"python": "solution.py", "javascript": "solution.js", "cpp": "solution.cpp", "java": "*.java"}


def solution(folder, lang):
    found = sorted(folder.glob(FILES[lang]))
    return found[0].read_text() if found else None


def check(folder, lang):
    """Returns (ok, lines)."""
    fixture = json.loads((folder / "fixture.json").read_text())
    code = solution(folder, lang)
    if code is None:
        return None, []
    results = runner.run(lang, code, fixture["signature"], fixture["tests"], per_test_s=10)
    must_fail = fixture.get("mustFail")
    ok, lines = True, []
    for test in fixture["tests"]:
        r = results.get(test["id"], {"error": "no result", "kind": "internal"})
        passed = "error" not in r and runner.matches(test["expected"], r["value"], {"mode": "exact"})
        got = r.get("error") or json.dumps(r.get("value"))
        if must_fail is None and not passed:
            ok = False
            lines.append(f"  {test['id']}: expected {json.dumps(test['expected'])}, got {got}")
        elif must_fail is not None and (passed or must_fail not in (r.get("error") or "")):
            ok = False
            lines.append(f"  {test['id']}: should fail{' with ' + repr(must_fail) if must_fail else ''}, got {got}")
    return ok, lines


def main():
    langs = next((a.split("=", 1)[1].split(",") for a in sys.argv[1:] if a.startswith("--lang=")), list(FILES))
    names = [a for a in sys.argv[1:] if not a.startswith("--")]
    folders = [FIXTURES / n for n in names] if names else sorted(d for d in FIXTURES.iterdir() if (d / "fixture.json").exists())
    jobs = [(f, lang) for f in folders for lang in langs]
    with ThreadPoolExecutor(max_workers=6) as pool:
        outcomes = list(pool.map(lambda job: check(*job), jobs))
    failed = 0
    for (folder, lang), (ok, lines) in zip(jobs, outcomes):
        if ok is None:
            continue
        print(f"{'PASS' if ok else 'FAIL'}  {folder.name} ({lang})")
        for line in lines:
            print(line)
        failed += not ok
    missing = [f"{f.name} ({lang})" for (f, lang), (ok, _) in zip(jobs, outcomes) if ok is None]
    if missing:
        print(f"no solution: {', '.join(missing)}")
    sys.exit(1 if failed or missing else 0)


if __name__ == "__main__":
    main()
