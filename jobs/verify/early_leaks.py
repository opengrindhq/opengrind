"""Finds what a DSA or SQL question gives away too early, before the apps' catalog tests do.

    python early_leaks.py [question-id ...] [--catalog=DIR]

Reads the files only and runs no solution, so the whole catalog takes seconds. The rules are the apps' own, kept the same
as CatalogSafety, DossierInvariants, LeakWords and OutputFilter in mac/Sources; test_early_leaks.py compares the word lists.
For each question:
- spoken: what the interviewer may say before a hint (a clarification's answer, a wrong approach's probe and say, a follow-up)
  holds no neverReveal phrase. A phrase the answer's own question used is fine: the candidate said it first.
- seen: the statement, its constraints, the examples and the statement's figures hold no neverReveal phrase.
- figure: a statement figure's caption, alt text and letters name no technique the title or statement doesn't.
- pace: a hint's `when` and the interviewer notes count no minutes, since the plan scales with the interview.

A phrase is matched the way the filter hears it: whole words in a base form, so HAVING matches "have" and "running" matches "run".
"""
import html
import json
import re
import sqlite3
import sys
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
KINDS = ("dsa", "sql")
LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
PLACED = re.compile(r'^[ \t]*<figure data-figure="([a-z][a-z0-9-]*)"></figure>[ \t]*\n?', re.M)

# ---------------------------------------------------------------- the words a listener hears (LeakWords.swift)

IGNORED = {"a", "an", "the", "this", "that", "these", "those", "my", "your", "our", "their", "its", "his", "her"}
ABBREVIATIONS = {
    "dp": ["dynamic", "programming"], "bfs": ["breadth", "first", "search"], "dfs": ["depth", "first", "search"],
    "bst": ["binary", "search", "tree"], "min": ["minimum"], "minima": ["minimum"], "max": ["maximum"], "maxima": ["maximum"],
    "memo": ["memoize"],
}
ONES = ("zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen "
        "eighteen nineteen").split()
TENS = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
KEPT = {"JavaScript", "TypeScript", "GitHub", "YouTube", "PowerPoint", "iPhone", "iPad", "macOS", "iOS", "OpenAI", "ChatGPT",
        "PyTorch", "NumPy", "LinkedIn"}
DOTTED = re.compile(r"\b([a-z_][a-z0-9_]+)\.([a-z_][a-z0-9_]+)\b(?!\()")
CAMEL = re.compile(r"\b[A-Za-z][A-Za-z0-9]*(?:[a-z0-9][A-Z]|[A-Z][A-Z][a-z])[A-Za-z0-9]*\b")
BOUNDARY = re.compile(r"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])")
TOKEN = re.compile(r"[^\W_][^\W_'’]*(?:['’]+[^\W_]*)*")


def _split_name(m):
    """isValidBST as "is Valid BST"; a brand, a plural acronym (IDs) and iPhone-style casing stay whole."""
    name = m.group(0)
    if name in KEPT or re.fullmatch(r"[A-Z]{2,}s", name) or (name[0].islower() and name[1:2].isupper()):
        return name
    return BOUNDARY.sub(" ", name)


def identifiers(text):
    """Names in code as the voice says them (SpokenTextNormalizer.identifiers): node.next is "node dot next"."""
    for _ in range(3):
        after = DOTTED.sub(r"\1 dot \2", text)
        if after == text:
            break
        text = after
    # An underscore already ends a word below, so a snake_case name needs no pass of its own.
    return CAMEL.sub(_split_name, text)


def cardinal(n):
    if n < 20:
        return [ONES[n]]
    if n < 100:
        return [TENS[n // 10]] + ([ONES[n % 10]] if n % 10 else [])
    return [ONES[n // 100], "hundred"] + (cardinal(n % 100) if n % 100 else [])


def fold(word):
    """A word's base form: memoised, memoizes and memoization meet, and so do swaps and swapping."""
    if len(word) < 4 or not (word.isascii() and word.isalpha()):
        return word
    for british, american in (("isation", "ization"), ("ising", "izing"), ("ised", "ized"), ("ises", "izes"), ("ise", "ize")):
        if word.endswith(british) and len(word) > len(british) + 2:
            word = word[:-len(british)] + american
            break
    if word.endswith("ization"):
        word = word[:-7] + "ize"
    if word.endswith("ies") and len(word) >= 5:
        word = word[:-3] + "y"
    elif word.endswith("s") and not word.endswith(("ss", "us", "is")):
        word = word[:-1]
    for suffix in ("ing", "ed"):
        if word.endswith(suffix):
            stem = word[:-len(suffix)]
            if len(stem) >= 3 and re.search("[aeiouy]", stem):
                word = stem[:-1] if len(stem) >= 4 and stem[-1] == stem[-2] and stem[-1] in "bgmnprt" else stem
            break
    return word[:-1] if len(word) >= 4 and word.endswith("e") else word


def heard(text):
    """The folded words of a text, which is what a phrase is looked for in."""
    out = []
    for token in TOKEN.findall(identifiers(text).lower()):
        token = token.replace("’", "'")
        token = (token[:-2] if token.endswith("'s") else token).replace("'", "")
        if not token or token in IGNORED:
            continue
        if token.isdecimal() and int(token) < 1000:
            out += [fold(w) for w in cardinal(int(token))]
        else:
            out += [fold(w) for w in ABBREVIATIONS.get(fold(token), [token])]
    return out


def holds(words, phrase):
    n = len(phrase)
    return n > 0 and any(words[i:i + n] == phrase for i in range(len(words) - n + 1))


# ---------------------------------------------------------------- phrases as written (DossierInvariants.contains)

# Words that name a technique or a data structure (DossierInvariants.figureTechniqueWords).
TECHNIQUE_WORDS = [
    "heap", "min-heap", "max-heap", "priority queue", "stack", "monotonic", "pointer", "pointers",
    "prefix", "suffix", "running max", "running min", "running maximum", "running minimum", "max so far",
    "min so far", "left max", "right max", "dynamic programming", "dp", "memo", "memoize", "table",
    "greedy", "sliding window", "binary search", "bfs", "dfs", "breadth first", "depth first", "queue",
    "knapsack", "recursion", "backtracking", "sorted", "hash map", "hash set", "tree", "graph",
]


def written_in(text, phrase):
    """The phrase stands in the text as written, case and spacing aside, with no letter or digit touching it."""
    text, phrase = " ".join(text.lower().split()), " ".join(phrase.lower().split())
    return bool(phrase) and phrase in text and bool(re.search(rf"(?<![^\W_]){re.escape(phrase)}(?![^\W_])", text))


# ---------------------------------------------------------------- the question as its page shows it (CatalogQuestion.swift)

def render(value):
    if isinstance(value, float):
        return f"{value:.1f}" if value.is_integer() and abs(value) < 1e15 else repr(value)
    if isinstance(value, list):
        return "[" + ", ".join(map(render, value)) + "]"
    if isinstance(value, dict):
        return "{" + ", ".join(f"{json.dumps(k, ensure_ascii=False)}: {render(value[k])}" for k in sorted(value)) + "}"
    return json.dumps(value, ensure_ascii=False)


def split_statement(statement):
    """(what comes before ## Constraints, that section's bullets), the figure lines taken out."""
    body, _, rest = PLACED.sub("", statement).partition("## Constraints")
    return body.strip(), [line.strip()[2:].strip() for line in rest.split("\n## ")[0].splitlines() if line.strip().startswith(("- ", "* "))]


def dsa_examples(folder, q):
    out = []
    for t in json.loads((folder / "tests/examples.json").read_text()):
        args = t.get("args") or {}
        names = ["calls", "inputs"] if q["signature"]["kind"] == "class" else [p["name"] for p in q["signature"].get("params") or []]
        given = ", ".join(render(args.get(n)) if q["signature"]["kind"] == "class" else f"{n} = {render(args.get(n))}" for n in names)
        out.append(f"{given}\n{render(t.get('expected'))}\n{t.get('explain') or ''}")
    return out


def _rows(columns, rows):
    cell = lambda v: "NULL" if v is None else render(v) if isinstance(v, float) else str(v)
    return "\n".join(" | ".join(map(cell, r)) for r in [columns, *rows])


def sql_examples(folder, schema):
    expected = json.loads((folder / "tests/expected.json").read_text())
    out = []
    for d in yaml.load((folder / "tests/datasets.yaml").read_text(), LOADER):
        if d["kind"] != "example":
            continue
        conn = sqlite3.connect(":memory:")
        try:
            conn.executescript(schema + "\n;\n" + d["sql"])
            text = []
            for (name,) in conn.execute("select name from sqlite_master where type = 'table' and name not like 'sqlite_%' order by rowid").fetchall():
                got = conn.execute(f'select * from "{name}" order by rowid')
                text.append(f"{name}\n{_rows([c[0] for c in got.description], got.fetchall())}")
        finally:
            conn.close()
        want = expected[d["id"]]
        out.append("\n\n".join(text) + "\n" + _rows(want["columns"], want["rows"]) + "\n" + (d.get("explain") or ""))
    return out


def statement_figures(folder, statement):
    """[(id, caption, alt, [letters drawn])] of the figures shown with the statement: those it places, or an older list's."""
    path = folder / "figures.yaml"
    doc = yaml.load(path.read_text(), LOADER) if path.exists() else None
    if isinstance(doc, dict):
        placed = PLACED.findall(statement)
        return [(f["id"], f.get("caption") or "", f.get("alt") or "", []) for f in doc.get("figures") or [] if f["id"] in placed]
    out = []
    for f in doc or []:
        svg = (folder / f["file"]).read_text() if f.get("kind") == "svg" else ""
        letters = [html.unescape(re.sub(r"<[^>]*>", "", t)).strip() for t in re.findall(r"<text\b[^>]*>(.*?)</text>", svg, re.S)]
        out.append((f["id"], f.get("caption") or "", f.get("alt") or "", letters))
    return out


def load(folder):
    """What the rules read of one question, or None for one with no content yet (nothing to open, so nothing to give away)."""
    folder = Path(folder)
    q = yaml.load((folder / "question.yaml").read_text(), LOADER)
    if q.get("stub") or not (folder / "solutions/solutions.yaml").exists():
        return None
    statement = (folder / "statement.md").read_text()
    if (folder / "schema.sql").exists():
        schema = (folder / "schema.sql").read_text()
        before, output, after = PLACED.sub("", statement).partition("## Output")
        body, constraints = f"{before}\n\n## Tables\n\n{schema}\n\n{output}{after}", []
        examples = sql_examples(folder, schema)
    else:
        body, constraints = split_statement(statement)
        examples = dsa_examples(folder, q)
    path = folder / "interview.yaml"
    return {
        "title": q["title"], "phrases": [p.strip() for p in q.get("neverReveal") or [] if p.strip()], "hints": q.get("hints") or [],
        "statement": body, "constraints": constraints, "examples": examples, "figures": statement_figures(folder, statement),
        "interview": (yaml.load(path.read_text(), LOADER) if path.exists() else None) or {},
        "wrong": yaml.load((folder / "solutions/solutions.yaml").read_text(), LOADER).get("wrongApproaches") or [],
    }


# ---------------------------------------------------------------- the rules (CatalogSafety.swift)

def problems(d):
    """Every rule the question breaks, each as (rule, sentence). d is what load() gives."""
    phrases = [(p, heard(p)) for p in d["phrases"]]
    out = []

    def said(text, first=""):
        """The locked phrases a listener hears in the text, less those the candidate has just said."""
        words, theirs = heard(text), heard(first)
        return " and ".join(f'"{p}"' for p, w in phrases if holds(words, w) and not holds(theirs, w))

    iv = d["interview"]
    spoken = [(c["answer"], c["question"], f'the answer to "{c["question"]}"') for c in iv.get("clarifications") or []]
    for w in d["wrong"]:
        spoken += [(w["probe"], "", f"wrong approach {w['id']}'s probe"), (w["say"], "", f"wrong approach {w['id']}'s say")]
    spoken += [(f["question"], "", "a follow-up") for f in iv.get("followUps") or []]
    for text, first, what in spoken:
        if got := said(text, first):
            out.append(("spoken", f'{what} says {got} before any hint: "{text}"'))

    seen = [("the statement", d["statement"])]
    seen += [(f"constraint {i}", c) for i, c in enumerate(d["constraints"], 1)]
    seen += [(f"example {i}", e) for i, e in enumerate(d["examples"], 1)]
    for fid, caption, alt, letters in d["figures"]:
        seen += [(f"figure {fid}'s caption", caption), (f"figure {fid}'s alt text", alt)] + [(f"figure {fid}'s letters", t) for t in letters]
    for what, text in seen:
        # Heard, or written: a phrase with no word in it the filter keeps ("a b") is still there to read.
        got = said(text) or " and ".join(f'"{p}"' for p, _ in phrases if written_in(text, p))
        if got:
            out.append(("seen", f"{what} shows {got}"))

    known = d["title"] + "\n" + d["statement"]
    for fid, caption, alt, letters in d["figures"]:
        if not alt.strip():
            out.append(("figure", f"figure {fid} has no alt text"))
        texts = [("caption", caption), ("alt text", alt)] + [("letters", t) for t in letters]
        for word in TECHNIQUE_WORDS:
            place = next((what for what, text in texts if written_in(text, word)), None)
            if place and not written_in(known, word):
                out.append(("figure", f'figure {fid}\'s {place} says "{word}": it shows the input and the question, never the technique'))

    counted = [(f"hint {h['level']}'s when", h.get("when") or "") for h in d["hints"]] + [("interviewerNotes", iv.get("interviewerNotes") or "")]
    for what, text in counted:
        lines = [s for s in re.split(r"(?<=[.!?])\s+", text) if re.search(r"\bminutes?\b", s, re.I)]
        if lines:
            out.append(("pace", f'{what} counts minutes: "{" ".join(" ".join(lines).split())}"'))
    return out


def main(args):
    catalog = Path(next((a.split("=", 1)[1] for a in args if a.startswith("--catalog=")), ROOT / "catalog"))
    ids = [a for a in args if not a.startswith("--")]
    folders = {p.name: p for kind in KINDS for p in sorted((catalog / "questions" / kind).iterdir()) if p.is_dir()}
    if unknown := [i for i in ids if i not in folders]:
        sys.exit(f"no DSA or SQL question named {', '.join(unknown)}")
    read, bad = 0, 0
    for qid in ids or folders:
        d = load(folders[qid])
        if d is None:
            continue
        read += 1
        found = problems(d)
        bad += bool(found)
        for rule, sentence in found:
            print(f"  FAIL {qid}: {rule}: {sentence}")
    print(f"early leaks: {read} questions read, " + (f"{bad} give something away too early" if bad else "none gives anything away too early"))
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
