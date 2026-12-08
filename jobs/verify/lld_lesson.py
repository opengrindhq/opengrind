"""The writing rules of a Build lesson (docs/writing-solutions.md, A Build solution), checked on every Build question.

    python jobs/verify/lld_lesson.py [ids] [--json PATH]

Each rule prints how many questions break it and lists them. Most rules only warn: the catalog was written before them, and
a question meets them when its figures are next written. A rule every question already meets fails the run when one
breaks it. --json writes every offence, rule by rule, to PATH.
"""
import json, re, sys
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
LLD = ROOT / "catalog/questions/system-design/lld"

# A state arrow's words that are a call's result or a call, not what happens: "move: false", "begin()", "returns -1".
RESULT = re.compile(r":\s*(true|false|null|none|-?\d+)\b|\w\(.*\)|\breturns?\b|=", re.I)


def figures_of(folder):
    path = folder / "figures.yaml"
    return (yaml.safe_load(path.read_text()) or {}).get("figures") or [] if path.exists() else []


def lesson_of(folder):
    path = folder / "dossier.yaml"
    if not path.exists():
        return []
    return ((yaml.safe_load(path.read_text()) or {}).get("teaching") or {}).get("lesson") or []


def job_words(figs, lesson):
    """Every class says its job in words: a note on each node of the class diagram."""
    return [f"{f['id']}: {n.get('label', n['id'])} has no note" for f in figs if f.get("form") == "network"
            and f["network"].get("style") == "classes" for n in f["network"].get("nodes", []) if not n.get("note")]


def rows_are_cases(figs, lesson):
    """A row is an example, then its outcome: an example group before an answer group."""
    out = []
    for f in figs:
        if f.get("form") != "row":
            continue
        roles = [g.get("role") for g in f.get("reveal", [])]
        if "example" not in roles or "answer" not in roles[roles.index("example"):]:
            out.append(f"{f['id']}: groups {', '.join(map(str, roles)) or 'none'}, no example then answer")
    return out


def state_words(figs, lesson):
    """A state arrow says what happens in plain words, never a return value or a call."""
    return [f"{f['id']}: '{e['label']}'" for f in figs if f.get("form") == "network" and f["network"].get("style") == "states"
            for e in f["network"].get("edges", []) if RESULT.search(str(e.get("label", "")))]


def map_not_diagram(figs, lesson):
    """A lesson shows the whole design on the map: no step names the whole class diagram, which goes up only when asked."""
    classes = {f["id"] for f in figs if f.get("form") == "network" and f["network"].get("style") == "classes"}
    return [f"step {i + 1}: {name}" for i, step in enumerate(lesson) for name in step.get("figures") or [] if name in classes]


# (name, check, fails the run)
RULES = (
    ("every class has its job in words (note)", job_words, False),
    ("a row is an example, then its outcome", rows_are_cases, False),
    ("state arrows in plain words, no return values", state_words, False),
    ("the lesson shows the map, not the whole class diagram", map_not_diagram, True),
)


def main():
    args = sys.argv[1:]
    out = None
    if "--json" in args:
        k = args.index("--json")
        out = Path(args[k + 1])
        del args[k:k + 2]
    folders = [d for d in sorted(LLD.iterdir()) if (d / "build.yaml").exists() and (not args or d.name in args)]
    missing = sorted(set(args) - {d.name for d in folders})
    if missing:
        sys.exit(f"no Build question with the id {', '.join(missing)}")
    found = {name: {} for name, _, _ in RULES}
    for d in folders:
        figs, lesson = figures_of(d), lesson_of(d)
        for name, rule, _ in RULES:
            hits = rule(figs, lesson)
            if hits:
                found[name][d.name] = hits
    failing = False
    for name, _, hard in RULES:
        hits = found[name]
        count = sum(len(v) for v in hits.values())
        word = "FAIL" if hard and hits else "warn" if hits else "ok  "
        print(f"{word} {name}: {len(hits)} of {len(folders)} questions, {count} in all")
        for q, lines in hits.items():
            print(f"     {q}: {'; '.join(lines[:3])}{f' (+{len(lines) - 3} more)' if len(lines) > 3 else ''}")
        failing |= hard and bool(hits)
    if out:
        out.write_text(json.dumps(found, indent=1) + "\n")
    sys.exit(1 if failing else 0)


if __name__ == "__main__":
    main()
