"""Two checks. Markdown appears only where AGENTS.md allows it. No tracked text file refers to numbered documents that aren't in this repo."""
import re, subprocess, sys
from collections import Counter
from fnmatch import fnmatch

ALLOWED = [
    "README.md", "AGENTS.md", "CLAUDE.md",
    ".github/CONTRIBUTING.md", ".github/SECURITY.md", ".github/PULL_REQUEST_TEMPLATE.md",
    "docs/*.md", "docs/mac/*.md", "docs/mac/modules/*.md",
    "catalog/questions/*/*/statement.md", "catalog/questions/*/*/learn.md", "catalog/questions/*/*/solutions/editorial.md",
    "catalog/questions/system-design/*/*/solution.md", "jobs/verify/fixtures/story/*/solution.md", "jobs/verify/fixtures/story/*/statement.md", "jobs/verify/fixtures/build-dossier/statement.md",
    "catalog/apps/*/*/README.md",
    "mac/Sources/OpenGrindCore/Resources/Prompts/*.md",
]
# What no file may say: a numbered decision (also when the number wraps onto the next comment line), a bare decision number in
# prose (a number in brackets, or after "by", "per", "see" or "in"; 0010 to 0199 only, so years, ports, hex and test data
# pass), a path to a docs folder this repo doesn't have, or a mention of a journal.
_PATHS = ["decisions", "journal", "mac/decisions", "mac/journal", "mockups"]
_GAP = r"[\s/#*]+"
_NUMBER = r"0[01]\d\d"
REFERENCE = re.compile(
    r"\b(?:decisions?|adr)" + _GAP + r"\d{4}\b|" + "|".join("docs/" + p for p in _PATHS), re.I)
# Question and app content may say "journal" and write numbers in brackets; these two apply to everything else.
LOOSE = re.compile(
    r"\(\s*" + _NUMBER + r"(?:\s*[,;]\s*" + _NUMBER + r")*\s*\)|"
    + r"\b(?:by|per|see|in)\s+" + _NUMBER + r"\b(?![.,]\d)|"
    + r"\(the journal\b|\(journal[,)]|\bthe journal\b|\bjournal's",
    re.I,
)
SHOW = 20


def git_files(*args):
    return subprocess.run(["git", "ls-files", "-z", *args], capture_output=True, check=True).stdout.decode().split("\0")[:-1]


def check_markdown():
    tracked = git_files("*.md")
    stray = [f for f in tracked if not any(fnmatch(f, pattern) for pattern in ALLOWED)]
    if stray:
        print("Markdown outside README.md and docs/ (see AGENTS.md):\n  " + "\n  ".join(stray))
        return False
    print(f"docs rule ok ({len(tracked)} Markdown files)")
    return True


def check_references():
    hits = []
    for path in git_files():
        if path == "jobs/check-docs/check_docs.py":
            continue  # it spells out the patterns it looks for
        try:
            with open(path, "rb") as f:
                data = f.read()
        except OSError:
            continue
        if b"\0" in data:
            continue
        text = data.decode("utf-8", errors="ignore")
        patterns = [REFERENCE] if path.startswith(("catalog/questions/", "catalog/apps/")) else [REFERENCE, LOOSE]
        for match in (m for pattern in patterns for m in pattern.finditer(text)):
            number = text.count("\n", 0, match.start()) + 1
            line = text.splitlines()[number - 1] if text else ""
            hits.append((path, number, line.strip()[:100]))
    if not hits:
        print("references ok (no references to numbered documents that aren't in this repo)")
        return True
    folders = Counter(path.split("/")[0] if "/" in path else "(top level)" for path, _, _ in hits)
    print(f"{len(hits)} references to numbered documents that aren't in this repo, in {len({h[0] for h in hits})} files (see AGENTS.md):")
    for folder, count in folders.most_common():
        print(f"  {count:6}  {folder}")
    print(f"first {min(SHOW, len(hits))}:")
    for path, number, line in hits[:SHOW]:
        print(f"  {path}:{number}: {line}")
    return False


ok_markdown = check_markdown()
ok_references = check_references()
sys.exit(0 if ok_markdown and ok_references else 1)
