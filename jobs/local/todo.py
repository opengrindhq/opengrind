#!/usr/bin/env python3
"""Which questions of a kind still need writing, and where each one stands.

    jobs/local/local.sh todo <kind> [--all] [--claims] [--limit N]

kind: dsa, sql, hld, lld, ml, genai, aiinfra. Stages come from each question's
files, as the kind's guide reads them ("Where is your question now?"); most-asked
lists come first, then the rest by id. --all lists finished questions too.
--claims reads the open "Write a question" issues on GitHub and marks the ids
someone is already writing (no token needed).
"""
import argparse
import json
import re
import sys
import urllib.request
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
Q = ROOT / "catalog/questions"
RULES = ROOT / "catalog/list-rules"
REPO = "opengrindhq/opengrind"

FOLDERS = {
    "dsa": Q / "dsa", "sql": Q / "sql",
    "hld": Q / "system-design/hld", "lld": Q / "system-design/lld", "ml": Q / "system-design/ml",
    "genai": Q / "system-design/genai", "aiinfra": Q / "system-design/aiinfra",
}
GUIDES = {
    "dsa": "docs/writing-coding.md", "sql": "docs/writing-sql.md",
    "hld": "docs/writing-hld.md", "lld": "docs/writing-lld.md", "ml": "docs/writing-ml.md",
    "genai": "docs/writing-genai.md", "aiinfra": "docs/writing-aiinfra.md",
}
DONE = "done"


def coding_stage(d: Path) -> str:
    editorial = d / "solutions/editorial.md"
    if not editorial.exists():
        return "write everything"
    placed = "<figure data-figure=" in editorial.read_text()
    if not (placed and (d / "figures.yaml").exists()):
        return "rewrite on pictures"
    if not ((d / "learn.md").exists() and (d / "interview.yaml").exists()):
        return "lesson and interview"
    return DONE


def story_stage(d: Path) -> str:
    if (d / "outline.yaml").exists() and (d / "solution.md").exists():
        rooms = [f for f in ("lesson.yaml", "interview.yaml", "practice.yaml") if not (d / f).exists()]
        return f"rooms ({', '.join(rooms)})" if rooms else DONE
    if (d / "chapter.html").exists():
        return "rewrite old chapter"
    return "write everything"


def order(ids: set) -> dict:
    """id -> (place, list name): the shortest list holding the id first, as the shortest lists are the most asked."""
    lists = []
    for f in RULES.glob("*.yaml"):
        text = f.read_text()
        members = [q for q in re.findall(r"\{id:\s*([\w-]+)\}", text) if q in ids]
        if members:
            lists.append((len(members), yaml.safe_load(text).get("name", f.stem), members))
    rank = {}
    for i, (_, name, members) in enumerate(sorted(lists, key=lambda l: l[0])):
        for q in members:
            rank.setdefault(q, (i, name))
    return rank


def claims() -> dict:
    """Open issues from the "Write a question" template: id -> issue number."""
    url = f"https://api.github.com/repos/{REPO}/issues?labels=writing&state=open&per_page=100"
    req = urllib.request.Request(url, headers={"Accept": "application/vnd.github+json", "User-Agent": "opengrind-todo"})
    with urllib.request.urlopen(req, timeout=20) as r:
        issues = json.load(r)
    out = {}
    for issue in issues:
        m = re.match(r"\s*Write\s+([\w-]+)", issue.get("title", ""))
        if m:
            out[m.group(1)] = issue["number"]
    return out


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("kind", choices=sorted(FOLDERS))
    ap.add_argument("--all", action="store_true", help="list finished questions too")
    ap.add_argument("--claims", action="store_true", help="mark questions with an open claim issue")
    ap.add_argument("--limit", type=int, default=0, help="show at most N")
    a = ap.parse_args()

    stage_of = coding_stage if a.kind in ("dsa", "sql") else story_stage
    folders = sorted(p for p in FOLDERS[a.kind].iterdir() if (p / "question.yaml").exists())
    rank = order({d.name for d in folders})
    claimed = claims() if a.claims else {}
    rows, counts = [], {}
    for d in folders:
        stage = stage_of(d)
        counts[stage] = counts.get(stage, 0) + 1
        if stage == DONE and not a.all:
            continue
        r = rank.get(d.name, (len(rank) + 1, ""))
        rows.append((r[0], d.name, stage, r[1], claimed.get(d.name)))
    rows.sort()
    shown = rows[: a.limit] if a.limit else rows
    width = max((len(r[1]) for r in shown), default=10)
    for _, qid, stage, list_name, issue in shown:
        note = f"claimed in #{issue}" if issue else ""
        print(f"{qid:<{width}}  {stage:<24}  {list_name:<32}  {note}".rstrip())
    summary = ", ".join(f"{n} {s}" for s, n in sorted(counts.items(), key=lambda kv: -kv[1]))
    print(f"\n{a.kind}: {summary}. Guide: {GUIDES[a.kind]}", file=sys.stderr)
    return 0


if __name__ == "__main__":
    sys.exit(main())
