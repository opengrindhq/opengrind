"""Which questions a change needs verified, so a check covers those instead of the whole catalog.

    python jobs/verify/changed.py BASE_REF           prints "all", or DSA question ids one per line (none: only lists)
    python jobs/verify/changed.py --kinds BASE_REF   one line per checker of the other kinds: the kind, then "all" or its ids (none: nothing to check)

Everything is checked again when something every question depends on changed: the schemas, the
taxonomy, the verifier, or the app's harnesses. With --kinds, a kind is checked in full when its checker or a module it
imports changed, or what every kind reads (the schemas, topics, taxonomy, formats, harnesses, the board engine); otherwise
only its questions that changed. `jobs/local/local.sh check` uses --kinds when CHECK_BASE is set.
"""
import ast, subprocess, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
EVERYTHING = ("catalog/schema/", "catalog/topics/", "jobs/verify/", "mac/Sources/OpenGrindRunner/Resources/Harness/")
# What every kind's checker reads besides its own modules.
SHARED = ("catalog/schema/", "catalog/topics/", "catalog/taxonomy.yaml", "formats/", "jobs/build/", "mac/Sources/OpenGrindRunner/Resources/Harness/",
          "mac/board/src/", "shared/web/board/")
# kind: its checker in jobs/verify, which takes question ids
CHECKERS = {"system-design": "system_design", "build": "lld_build", "codebase": "codebase", "apps": "apps"}


def files_since(base):
    return subprocess.run(["git", "diff", "--name-only", f"{base}...HEAD"], cwd=ROOT, capture_output=True, text=True, check=True).stdout.split()


def imports(module, seen=None):
    """The jobs/verify modules a checker runs: itself and every one it imports, however deep."""
    seen = set() if seen is None else seen
    path = ROOT / "jobs/verify" / f"{module}.py"
    if module in seen or not path.exists():
        return seen
    seen.add(module)
    for node in ast.walk(ast.parse(path.read_text())):
        names = [a.name for a in node.names] if isinstance(node, ast.Import) else [node.module] if isinstance(node, ast.ImportFrom) and node.module else []
        for name in names:
            imports(name.split(".")[0], seen)
    return seen


def kinds(changed, root=ROOT):
    """{kind: "all" or [ids]} for the checkers of CHECKERS, from the paths that changed."""
    import yaml   # here, so the plain DSA list needs no packages

    def is_app_task(i):
        q = root / "catalog/questions/codebase" / i / "question.yaml"
        return q.exists() and "app" in (yaml.safe_load(q.read_text()) or {})
    shared = any(f.startswith(SHARED) for f in changed)
    sd = sorted({f.split("/")[4] for f in changed if f.startswith("catalog/questions/system-design/") and len(f.split("/")) > 5})
    sd = [i for i in sd if list(root.glob(f"catalog/questions/system-design/*/{i}/question.yaml"))]
    cb = sorted({f.split("/")[3] for f in changed if f.startswith("catalog/questions/codebase/") and len(f.split("/")) > 4})
    cb = [i for i in cb if (root / "catalog/questions/codebase" / i / "question.yaml").exists()]
    ids = {"system-design": sd,
           "build": [i for i in sd if list(root.glob(f"catalog/questions/system-design/*/{i}/build.yaml"))],
           "codebase": [i for i in cb if not is_app_task(i)],
           "apps": [i for i in cb if is_app_task(i)]}
    out = {}
    for kind, checker in CHECKERS.items():
        own = {f"jobs/verify/{m}.py" for m in imports(checker)}
        full = shared or any(f in own for f in changed) or (kind == "apps" and any(f.startswith("catalog/apps/") for f in changed))
        out[kind] = "all" if full else ids[kind]
    return out


def main():
    if sys.argv[1] == "--kinds":
        for kind, got in kinds(files_since(sys.argv[2])).items():
            print(kind, got if got == "all" else " ".join(got))
        return

    base = sys.argv[1]
    changed = files_since(base)
    # System Design is checked by its own script, which is quick and always runs (jobs/local/local.sh); it needs no DSA re-check.
    # The board engine's reference, converter and conformance set are checked by their own tests and by local.sh check.
    # SQL is checked by jobs/verify/sql.py in the same way, and is always run in full (it takes seconds). So are Build questions, by jobs/verify/lld_build.py,
    # and Codebase questions, by jobs/verify/codebase.py, apps and app tasks by jobs/verify/apps.py. early_leaks.py runs on every question by itself.
    changed = [f for f in changed if "system-design" not in f and "system_design" not in f and "/sd_" not in f
               and not f.startswith(("catalog/questions/sql/", "catalog/topics/sql.yaml", "catalog/schema/sql-", "jobs/verify/sql.py", "catalog/schema/build", "jobs/verify/lld_build.py",
                                     "catalog/questions/codebase/", "catalog/schema/codebase", "jobs/verify/codebase", "jobs/verify/test_codebase.py", "jobs/verify/fixtures/codebase-", "catalog/apps/", "catalog/schema/app.schema.json", "jobs/verify/apps", "jobs/verify/test_apps.py", "jobs/verify/fixtures/apps/",
                                     "jobs/verify/lld_chapter.py", "jobs/verify/test_lld_chapter.py", "jobs/verify/lld_story.py", "jobs/verify/test_lld_story.py", "catalog/topics/build-formats.yaml",
                                     "jobs/verify/figure_", "jobs/verify/test_figure_", "jobs/verify/conformance"))
               and f not in ("jobs/verify/changed.py", "jobs/verify/test_changed.py", "jobs/verify/early_leaks.py", "jobs/verify/test_early_leaks.py", "jobs/verify/formats.py", "catalog/schema/taxonomy.schema.json", "catalog/schema/ladder.schema.json", "catalog/schema/loop.schema.json")]
    if any(f.startswith(EVERYTHING) for f in changed):
        print("all")
        return
    ids = sorted({f.split("/")[3] for f in changed if f.startswith("catalog/questions/dsa/") and len(f.split("/")) > 4})
    print("\n".join(i for i in ids if (ROOT / "catalog/questions/dsa" / i).is_dir()))


if __name__ == "__main__":
    main()
