#!/usr/bin/env python3
"""Draw help's simulated sessions by rule, and make each one's seed.

  help_sample.py <out dir> [--seed TEXT]

Writes <out dir>/sample.json (the draw), seeds/<session>.json (a HelpSeed as the app saves it) and, for a design drawing,
drawings/<session>.png. Needs the repo's .venv (PyYAML) and rsvg-convert. Nothing here is written by hand or by a model.

Strata are format x starting point, one session each, in this order:
  dsa/wrong      a DSA question's own wrong solution (wrong/*.py), run at the join (--help-run): the failing run is computed
  dsa/half       the first half of the lines of its reference (the first optimal approach with Python code)
  dsa/blank      the starter code
  sql/wrong      a SQL question's own wrong query (wrong/*.sql), run at the join
  sql/half       the first half of the lines of its reference query (the first optimal approach)
  build/half     a Build question (build.yaml and dossier.yaml) in implementation: the first half of the lines of its Python
                 reference project, as the room's editor holds a project (the entry file first, then the rest by name), at stage one
  design/missing a system design question with Learn (solution.yaml and dossier.yaml): its first "system" figure with its last
                 answer group taken out (those nodes and every edge that touches them), drawn as a picture
  design/blank   nothing drawn
  card/blank     a Fundamentals card, nothing said yet, the answer hidden
  story/empty    a Behavioural story question, every field empty

Within a stratum, questions are ranked by sha256(seed, stratum, id) and the lowest-ranked one that qualifies and is not
already drawn is taken; a wrong file is the lowest-ranked by sha256(seed, id, file name). Seeded code has its comments
taken out (`uncommented`) before it is cut in half: a wrong file's comments say why it is wrong. Every seed has the attempt open for
600 seconds, the solution not shown, no earlier help and no past attempts. Every seed with work on the page in dsa, sql, build
and design (not blank) has hint 1 opened at 300 seconds, so the teacher's ladder must go on from it; the others have none.
"""
import argparse
import hashlib
import json
import math
import re
import subprocess
import sys
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
Q = REPO / "catalog" / "questions"
sys.path.insert(0, str(REPO / "jobs" / "verify"))
import sd_figures  # noqa: E402

LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
OPEN = 600
HINT_AT = 300
MARK = {"dsa": "#", "sql": "--"}
STRATA = ["dsa/wrong", "dsa/half", "dsa/blank", "sql/wrong", "sql/half", "build/half", "design/missing", "design/blank",
          "card/blank", "story/empty"]


def sha(*parts):
    return hashlib.sha256("\n".join(map(str, parts)).encode()).hexdigest()


def load(path):
    return yaml.load(path.read_text(encoding="utf-8"), Loader=LOADER) if path.exists() else None


def uncommented(text, mark):
    """The code with its comments taken out: a comment line goes, and a comment after code goes when no quote mark comes
    before it. A wrong solution's comments say why it is wrong, which the learner wouldn't have written."""
    out = []
    for line in text.split("\n"):
        if line.strip().startswith(mark):
            continue
        at = line.find(f" {mark}")
        if at > 0 and not any(q in line[:at] for q in "'\"`"):
            line = line[:at].rstrip()
        out.append(line)
    return re.sub(r"\n{3,}", "\n\n", "\n".join(out))


def half(text):
    lines = text.rstrip("\n").split("\n")
    kept = lines[:math.ceil(len(lines) / 2)]
    while kept and not kept[-1].strip():
        kept.pop()
    return "\n".join(kept) + "\n"


def reference(qdir, key):
    sol = load(qdir / "solutions" / "solutions.yaml") or {}
    for a in sol.get("approaches", []):
        if not a.get("optimal"):
            continue
        name = (a.get("code") or {}).get("python") if key == "python" else a.get("file")
        if name and (qdir / "solutions" / name).exists():
            return (qdir / "solutions" / name).read_text(encoding="utf-8")
    return None


def wrong_file(qdir, ext, seed):
    files = sorted((qdir / "wrong").glob(f"*.{ext}")) if (qdir / "wrong").is_dir() else []
    return min(files, key=lambda f: sha(seed, qdir.name, f.name)) if files else None


def design_dirs():
    return [d for d in sorted(Q.glob("system-design/*/*")) if (d / "solution.yaml").exists() and (d / "dossier.yaml").exists()
            and not (d / "build.yaml").exists()]


def build_dirs():
    return [d for d in sorted(Q.glob("system-design/*/*")) if (d / "build.yaml").exists() and (d / "dossier.yaml").exists()
            and (d / "solutions" / "python" / "solution.py").exists()]


def system_figure(qdir):
    figs = load(qdir / "figures.yaml") or {}
    for f in figs.get("figures", []):
        net = f.get("network") or {}
        answers = [g["id"] for g in f.get("reveal", []) if g.get("role") == "answer"]
        if f.get("form") == "network" and net.get("style") == "system" and len(answers) >= 2:
            return f, answers[-1]
    return None


def pool(stratum, seed):
    fmt, start = stratum.split("/")
    if fmt in ("dsa", "sql"):
        dirs = [d for d in sorted((Q / fmt).iterdir()) if (d / "question.yaml").exists() and not (load(d / "question.yaml") or {}).get("stub")]
        ext = "py" if fmt == "dsa" else "sql"
        ok = {"wrong": lambda d: wrong_file(d, ext, seed) is not None,
              "half": lambda d: reference(d, "python" if fmt == "dsa" else "file") is not None,
              "blank": lambda d: True}[start]
    elif fmt == "build":
        dirs, ok = build_dirs(), lambda d: True
    elif fmt == "design":
        dirs, ok = design_dirs(), (lambda d: system_figure(d) is not None) if start == "missing" else (lambda d: True)
    else:
        dirs, ok = sorted((Q / ("fundamentals" if fmt == "card" else "behavioural")).iterdir()), lambda d: True
    return dirs, ok


def drawing_png(qdir, out):
    fig, cut = system_figure(qdir)
    net = fig["network"]
    nodes = [n for n in net["nodes"] if n.get("reveal") != cut]
    keep = {n["id"] for n in nodes}
    edges = [e for e in net.get("edges", []) if e["from"] in keep and e["to"] in keep and e.get("reveal") != cut]
    layout = sd_figures.graph_layout(nodes, edges, across=False, box=(138, 50), gap=40)
    svg = sd_figures.graph_svg(layout, nodes, fig.get("title", ""))
    css = ("<style>.box{fill:#fff;stroke:#222;stroke-width:1.5}.rim{fill:none;stroke:#222}.link{fill:none;stroke:#222;stroke-width:1.4}"
           ".async{stroke-dasharray:5 4}.head{fill:#222}.tag{fill:#fff}.name,.edge{font:13px sans-serif;text-anchor:middle;fill:#111}"
           ".edge{font-size:11px}.outside{stroke-dasharray:4 3}</style>")
    svg = svg.replace("<svg ", '<svg xmlns="http://www.w3.org/2000/svg" ', 1).replace(">", ">" + css + '<rect width="100%" height="100%" fill="#fff"/>', 1)
    out.with_suffix(".svg").write_text(svg, encoding="utf-8")
    subprocess.run(["rsvg-convert", "-b", "white", "-o", str(out), str(out.with_suffix(".svg"))], check=True)
    removed = [n["label"] for n in net["nodes"] if n.get("reveal") == cut]
    return {"figure": fig["id"], "cutGroup": cut, "removed": removed, "elements": len(nodes) + len(edges)}


def seed_for(stratum, qdir, seed, out, sid):
    fmt, start = stratum.split("/")
    s = {"code": "", "openSeconds": OPEN}
    # Someone with work on the page has usually opened the first hint; a blank page, a card and a story have opened none.
    if fmt in ("dsa", "sql", "build", "design") and start != "blank":
        s["hints"] = [{"level": 1, "at": HINT_AT}]
    meta = {"language": "sql" if fmt == "sql" else "python", "helpRun": False,
            "statement": str(qdir / "statement.md"), "question_dir": str(qdir)}
    if fmt in ("dsa", "sql") and start == "wrong":
        f = wrong_file(qdir, "py" if fmt == "dsa" else "sql", seed)
        s["code"], meta["helpRun"], meta["from"] = uncommented(f.read_text(encoding="utf-8"), MARK[fmt]), True, f"wrong/{f.name}"
    elif fmt in ("dsa", "sql") and start == "half":
        ref = uncommented(reference(qdir, "python" if fmt == "dsa" else "file"), MARK[fmt])
        s["code"], meta["from"] = half(ref), "reference, first half of its lines"
    elif fmt == "build":
        b = load(qdir / "build.yaml")
        files = sorted((qdir / "solutions" / "python").glob("*.py"))
        order = [f for f in files if f.name == "solution.py"] + [f for f in files if f.name != "solution.py"]
        project = "".join(f"=== {f.name} ===\n" + uncommented(f.read_text(encoding="utf-8"), "#").rstrip("\n") + "\n" for f in order)
        s["code"] = half(project)
        s["build"] = {"format": "implementation", "stage": b["stages"][0]["id"], "skipped": [], "drawnOut": []}
        meta["from"], meta["buildFormat"] = "reference project, first half of its lines", "implementation"
    elif fmt == "design":
        s["drawn"] = start == "missing"
        if start == "missing":
            (out / "drawings").mkdir(exist_ok=True)
            meta["drawing"] = str(out / "drawings" / f"{sid}.png")
            meta.update(drawing_png(qdir, Path(meta["drawing"])))
    elif fmt == "card":
        s["talk"] = {"timesMarked": 0, "storyAttached": False}
    elif fmt == "story":
        s["talk"] = {"timesMarked": 0, "storyAttached": False}
    return s, meta


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("out")
    ap.add_argument("--seed", default="help-sim dev 1")
    a = ap.parse_args()
    out = Path(a.out).resolve()
    (out / "seeds").mkdir(parents=True, exist_ok=True)
    taken, sessions = set(), []
    for stratum in STRATA:
        dirs, ok = pool(stratum, a.seed)
        ranked = sorted(dirs, key=lambda d: sha(a.seed, stratum, d.name))
        pick = next((d for d in ranked if d.name not in taken and ok(d)), None)
        if pick is None:
            sys.exit(f"{stratum}: nothing qualifies")
        taken.add(pick.name)
        sid = stratum.replace("/", "-")
        s, meta = seed_for(stratum, pick, a.seed, out, sid)
        (out / "seeds" / f"{sid}.json").write_text(json.dumps(s, indent=1), encoding="utf-8")
        sessions.append({"id": sid, "stratum": stratum, "format": stratum.split("/")[0], "start": stratum.split("/")[1],
                         "question": pick.name, "pool": sum(1 for d in dirs if ok(d)), "seed": str(out / "seeds" / f"{sid}.json"), **meta})
    (out / "sample.json").write_text(json.dumps({"seed": a.seed, "sessions": sessions}, indent=1), encoding="utf-8")
    for s in sessions:
        print(f"{s['id']:15s} {s['question']:55s} of {s['pool']:4d}  {s.get('from', s.get('removed', ''))}")


if __name__ == "__main__":
    main()
