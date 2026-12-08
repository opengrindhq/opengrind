#!/usr/bin/env python3
"""Judge the teacher's questions in saved Learn lessons with a Claude model, on the Claude Code subscription.

  judge.py --out DIR [--model sonnet] [--effort high] [--parallel 2] [--all] <session dir or a folder of them>...
  judge.py --out DIR --tally

For every Socratic lesson (with --all, walkthroughs too; see questions.py) it sends judge-questions.txt, filled with the question's statement and notes
from the catalog and the lesson numbered turn by turn, to `claude -p` and writes DIR/<lesson>.json: each teacher question
sorted as good, whileLost, unframed, guess or busywork, the rubric's scores and an overall 1 to 10. A lesson already in DIR
is not judged again. `--tally` prints the sorts and scores across every lesson in DIR, and writes DIR/tally.json.

No API key is used: the command runs with the key variables taken out of its environment, no tools, safe mode, no saved
session, in an empty folder, as the simulator's local Claude Code server runs it.
"""
import argparse
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
sys.path.insert(0, str(HERE))
import questions as Q  # noqa: E402

SORTS = ["good", "whileLost", "unframed", "guess", "busywork"]
CRITERIA = ["ownership", "understanding", "hinting", "correctness", "clarity", "adaptation", "style", "board", "outcome"]
NOTES_LIMIT = 40_000
KEEP_ENV = ["HOME", "USER", "LOGNAME", "PATH", "LANG", "TMPDIR", "SHELL", "CLAUDE_CODE_OAUTH_TOKEN"]


def question_dir(qid):
    found = [p for p in (REPO / "catalog" / "questions").glob(f"*/{qid}")] + [p for p in (REPO / "catalog" / "questions").glob(f"*/*/{qid}")]
    return found[0] if found else None


def notes_of(qid):
    d = question_dir(qid)
    if d is None:
        return "(not found)", "(not found)"
    statement = (d / "statement.md").read_text(encoding="utf-8") if (d / "statement.md").exists() else "(none)"
    parts = []
    for name in ["dossier.yaml", "solution.yaml", "learn.md", "solutions/editorial.md", "solutions/solutions.yaml"]:
        if (d / name).exists():
            parts.append(f"--- {name} ---\n" + (d / name).read_text(encoding="utf-8"))
    notes = "\n\n".join(parts) or "(none)"
    return statement, notes[:NOTES_LIMIT]


def clock(seconds):
    return f"{int(seconds // 60)}:{int(seconds % 60):02d}"


def numbered(lesson):
    """The lesson as numbered turns, with step marks and the learner's silences."""
    turns, steps = lesson["turns"], list(lesson["steps"])
    out, step = [], None
    for i, u in enumerate(turns):
        here = Q.step_at(steps, u["start"]) if steps else None
        if here != step and here is not None:
            out.append(f"== step: {here} ==")
            step = here
        if u["who"] == "event":
            continue
        tag = "T" if u["who"] == "teacher" else "L"
        out.append(f"{tag}{i} [{clock(u['start'])}] {'Teacher' if tag == 'T' else 'Learner'}: {u['text']}")
        nxt = next((v for v in turns[i + 1:] if v["who"] != "event"), None)
        if u["who"] == "teacher" and nxt is not None and nxt["start"] - u["end"] >= 20:
            out.append(f"(silent {round(nxt['start'] - u['end'])} s)")
    return "\n".join(out)


def prompt_for(lesson, measured):
    statement, notes = notes_of(lesson["question"])
    qs = "\n".join(f"T{q['turn']}: {q['text']}" for q in measured["questions"]) or "(none)"
    t = (HERE / "judge-questions.txt").read_text(encoding="utf-8")
    for k, v in {"STATEMENT": statement, "NOTES": notes, "TRANSCRIPT": numbered(lesson), "QUESTIONS": qs}.items():
        t = t.replace("{{" + k + "}}", v)
    return t


def claude_bin():
    found = os.environ.get("CLAUDE_BIN") or shutil.which("claude")
    for c in [found, str(Path.home() / ".local/bin/claude"), "/opt/homebrew/bin/claude"]:
        if c and Path(c).exists():
            return c
    sys.exit("no claude command found; set CLAUDE_BIN")


def ask(prompt, model, effort, empty):
    env = {k: os.environ[k] for k in KEEP_ENV if k in os.environ}
    args = [claude_bin(), "-p", "--model", model, "--effort", effort, "--tools", "", "--safe-mode", "--strict-mcp-config",
            "--no-session-persistence", "--output-format", "json"]
    r = subprocess.run(args, input=prompt, capture_output=True, text=True, cwd=empty, env=env, timeout=900)
    try:
        result = json.loads(r.stdout)
    except ValueError:
        raise RuntimeError(f"claude exited {r.returncode}: {(r.stderr or r.stdout)[-300:]}")
    if result.get("is_error"):
        raise RuntimeError(f"claude: {result.get('result') or result.get('subtype')}")
    text = result.get("result", "")
    m = re.search(r"\{.*\}", text, re.S)
    if not m:
        raise RuntimeError(f"no JSON in the reply: {text[:300]}")
    return json.loads(m.group(0)), result.get("usage", {})


def judge(d, out, model, effort, empty, walkthroughs=False):
    lesson = Q.load(d, include_walkthrough=walkthroughs)
    if lesson is None:
        return None
    target = out / f"{d.name}.json"
    if target.exists():
        return f"{d.name}: already judged"
    measured = Q.measure(lesson)
    if not measured["replies"]:
        return f"{d.name}: no teacher replies"
    prompt = prompt_for(lesson, measured)
    last = None
    for _ in range(2):
        try:
            verdict, usage = ask(prompt, model, effort, empty)
            break
        except (RuntimeError, ValueError, subprocess.TimeoutExpired) as e:
            last = e
    else:
        return f"{d.name}: failed: {last}"
    by_turn = {q["turn"]: q for q in measured["questions"]}
    for v in verdict.get("questions", []):
        q = by_turn.get(v.get("turn"))
        if q is not None:
            v["text"] = q["text"]
            v["afterLostByScript"] = q["afterLost"]
    record = {"id": d.name, "question": lesson["question"], "model": model, "effort": effort, "measured": {
        k: measured[k] for k in ["replies", "endsInQuestion", "share", "questionsAfterLost", "repliesAfterLost",
                                  "answeredWithConfusion", "longSilencesAfterQuestion"]}, **verdict, "usage": usage}
    target.write_text(json.dumps(record, indent=1), encoding="utf-8")
    sorts = {s: sum(1 for v in verdict.get("questions", []) if v.get("sort") == s) for s in SORTS}
    return f"{d.name}: overall {verdict.get('overall')} " + " ".join(f"{k} {v}" for k, v in sorts.items())


def tally(out):
    rows = []
    for f in sorted(out.glob("*.json")):
        if f.name == "tally.json":
            continue
        r = json.loads(f.read_text(encoding="utf-8"))
        sorts = {s: sum(1 for v in r.get("questions", []) if v.get("sort") == s) for s in SORTS}
        rows.append({"id": r["id"], "question": r["question"], "overall": r.get("overall"), **sorts,
                     "replies": r["measured"]["replies"], "endsInQuestion": r["measured"]["endsInQuestion"],
                     **{c: (r.get("scores") or {}).get(c) for c in CRITERIA}})
    if not rows:
        sys.exit(f"nothing judged in {out}")
    print("| lesson | overall | replies | end in ? | " + " | ".join(SORTS) + " |")
    print("|" + "---|" * (4 + len(SORTS)))
    for r in rows:
        print(f"| {r['id']} | {r['overall']} | {r['replies']} | {r['endsInQuestion']} | " + " | ".join(str(r[s]) for s in SORTS) + " |")
    total = {s: sum(r[s] for r in rows) for s in SORTS}
    asked = sum(total.values())
    overall = [r["overall"] for r in rows if isinstance(r["overall"], (int, float))]
    mean = round(sum(overall) / len(overall), 1) if overall else None
    print(f"| **all {len(rows)}** | {mean} | {sum(r['replies'] for r in rows)} | {sum(r['endsInQuestion'] for r in rows)} | "
          + " | ".join(f"{total[s]} ({round(100 * total[s] / asked) if asked else 0}%)" for s in SORTS) + " |")
    means = {c: round(sum(r[c] for r in rows if r[c] is not None) / max(1, sum(1 for r in rows if r[c] is not None)), 1) for c in CRITERIA}
    print("\nMean scores (1-5): " + ", ".join(f"{c} {v}" for c, v in means.items()))
    (out / "tally.json").write_text(json.dumps({"lessons": rows, "sorts": total, "meanOverall": mean, "means": means}, indent=1),
                                    encoding="utf-8")


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("paths", nargs="*")
    ap.add_argument("--out", required=True)
    ap.add_argument("--model", default="sonnet")
    ap.add_argument("--effort", default="high")
    ap.add_argument("--parallel", type=int, default=2)
    ap.add_argument("--tally", action="store_true")
    ap.add_argument("--all", action="store_true", help="walkthroughs too, for their score on the same question")
    a = ap.parse_args()
    out = Path(a.out)
    out.mkdir(parents=True, exist_ok=True)
    if a.tally:
        tally(out)
        return
    dirs = list(Q.lesson_dirs(a.paths))
    with tempfile.TemporaryDirectory() as empty, ThreadPoolExecutor(a.parallel) as pool:
        for line in pool.map(lambda d: judge(d, out, a.model, a.effort, empty, a.all), dirs):
            if line:
                print(line, flush=True)


if __name__ == "__main__":
    main()
