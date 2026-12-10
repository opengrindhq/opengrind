"""What CI runs for a change, so a pull request runs only what it could break (.github/workflows/ci.yml).

    python3 jobs/local/ci_plan.py BASE    BASE is a commit, or "all" for everything (the weekly run, a manual run, a base CI can't find)

Prints key=value lines, which CI appends to $GITHUB_OUTPUT:
    base       the commit the checks compare against, or "" for everything
    questions  the questions whose folders changed, as a JSON list of space-separated groups: each group is one `local.sh check <ids>`
    verify     a JSON list of shard numbers when every DSA question must be verified (a harness, schema or verifier change), else []
    catalog    "true" when the whole catalog must be built and its pages benched (`local.sh catalog`): something every page is made from,
               or the board and the teacher's instructions the bench reads, changed. A question's own change is `check <ids>`'s.
    mac        "true" when the Swift suite must run: the Mac app, what it embeds or reads, or a Codebase question changed
    windows    "true" when the Windows tests must run: the paths `local.sh check` runs them for
    linux      "true" when the Linux suite and headless shell tour must run: `linux/` or the shared .NET/asset paths
"""
import json
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
QUESTIONS = ROOT / "catalog" / "questions"
GROUP = 25        # questions per `check <ids>` job
MAX_GROUPS = 8
VERIFY_SHARDS = 8
MAC = ("mac/", "shared/", "formats/", "catalog/questions/codebase/", "catalog/apps/", "jobs/build/", ".github/workflows/ci.yml")
# Besides these, any catalog file outside a question's folder (the schema, topics, lists, ladders, companies, apps).
CATALOG = ("formats/", "jobs/build/", "jobs/verify/", "mac/Sources/OpenGrindRunner/Resources/Harness/", "shared/harness/", "mac/board/", "shared/web/board/",
           "mac/Sources/OpenGrindCore/Resources/Prompts/", "jobs/local/local.sh", ".github/workflows/ci.yml")
WINDOWS = ("windows/", "shared/", "formats/", "mac/Sources/OpenGrindCore/Resources/Prompts/", ".github/workflows/ci.yml")
LINUX = ("linux/", "windows/", "shared/", "formats/", "mac/Sources/OpenGrindCore/Resources/Prompts/", ".github/workflows/ci.yml")


def git(*args):
    return subprocess.run(["git", *args], cwd=ROOT, capture_output=True, text=True, check=True).stdout


def question_of(path):
    """The id of the question folder a changed file is in, or None. A question folder is the one with question.yaml."""
    parts = Path(path).parts
    if parts[:2] != ("catalog", "questions"):
        return None
    for n in range(3, len(parts)):
        folder = ROOT.joinpath(*parts[:n])
        if (folder / "question.yaml").is_file():
            return folder.name
    return None


def plan(base):
    if base == "all":
        return {"base": "", "questions": [], "verify": list(range(VERIFY_SHARDS)), "catalog": True, "mac": True, "windows": True, "linux": True}
    files = git("diff", "--name-only", f"{base}...HEAD").split()
    ids = sorted({q for q in map(question_of, files) if q})
    groups = [" ".join(ids[i:i + GROUP]) for i in range(0, len(ids), GROUP)]
    if len(groups) > MAX_GROUPS:  # a very large wave: fewer, bigger groups
        size = -(-len(ids) // MAX_GROUPS)
        groups = [" ".join(ids[i:i + size]) for i in range(0, len(ids), size)]
    dsa = subprocess.run([sys.executable, "jobs/verify/changed.py", base], cwd=ROOT, capture_output=True, text=True, check=True).stdout.split()
    return {
        "base": base,
        "questions": groups,
        "verify": list(range(VERIFY_SHARDS)) if dsa == ["all"] else [],
        "catalog": any(f.startswith(CATALOG) or (f.startswith("catalog/") and not f.startswith("catalog/questions/")) for f in files),
        "mac": any(f.startswith(MAC) for f in files),
        "windows": any(f.startswith(WINDOWS) for f in files),
        "linux": any(f.startswith(LINUX) for f in files),
    }


def main():
    base = sys.argv[1] if len(sys.argv) > 1 else "all"
    if base != "all" and subprocess.run(["git", "cat-file", "-e", f"{base}^{{commit}}"], cwd=ROOT, capture_output=True).returncode:
        base = "all"
    for key, value in plan(base).items():
        print(f"{key}={json.dumps(value) if isinstance(value, (list, bool)) else value}")


if __name__ == "__main__":
    main()
