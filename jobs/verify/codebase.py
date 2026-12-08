"""Checks Codebase questions: every folder of questions/codebase.

    python codebase.py [question-id ...] [--fill] [--catalog=DIR]

Needs PyYAML, jsonschema, a JDK and `patch`. It checks the files against their schemas and the rules a schema can't state,
then runs every project through the app's harnesses (runner.py), the path Build's multi-file references take:

  3. the reference passes every phase in every language, and the languages agree on every test;
  1. the starting project fails the tests its planted bugs name, and no others;
  2. each bug's patch turns its own tests green and no others, and all the patches together pass every fix phase test;
  4. each version in wrong/ fails or runs out of time on every test it names, one of them is caught on the last phase,
     and the reference finishes every large test in under a third of its limit, and runs them all in one process, as the
     app does, in under 80% of the memory the app allows the language.

--fill writes expected values that are still null, from the Python reference once the others agree. A large
test's long answer is written as its fingerprint. `jobs/build/build.py` imports this file, so what is checked is what is built.
"""
import ast, importlib.util, io, json, os, re, shutil, subprocess, sys, tempfile, tokenize
from pathlib import Path

import jsonschema, yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import codebase_chapter  # noqa: E402
import codebase_names  # noqa: E402
import lld_build as lld  # noqa: E402
import question_figures as qf  # noqa: E402
import runner  # noqa: E402
import system_design as sd  # noqa: E402

ROOT = HERE.parents[1]
CAT = sd.CAT
RNG = ROOT / "catalog/schema/rng.py"
FILL = "--fill" in sys.argv

CATEGORY = "debug-review"
FORMATS = codebase_chapter.FORMATS
KINDS = ("fix", "build", "scale", "explain", "speed-up")
LANGUAGES = lld.LANGUAGES
REQUIRED_LANGUAGES = lld.REQUIRED_LANGUAGES
LARGE_KINDS = ("scale", "speed-up")             # the phases whose tests may be large, and must have one
LENGTH = 60                                     # minutes of a round with a clock; a format's phases fit it
FOLDER = {"question.yaml", "statement.md", "codebase.yaml", "start", "fixes", "solutions", "wrong", "tests", "dossier.yaml", "chapter.html"}
# OPENGRIND_NO_MACHINE_CHECKS=1 (CI): the checks calibrated on a maintainer's Mac, which a slower shared machine or another compiler
# fails though nothing is wrong, are left to that Mac: a reference under a third of a large test's limit, and a wrong version caught
# by a large test (by its time or its stack). Everything else still runs.
MACHINE_CHECKS = not os.environ.get("OPENGRIND_NO_MACHINE_CHECKS")
ONE_RUN_MS = lld.ONE_RUN_MS                     # every written test in one run, as the app runs a phase
MAX_TESTS, MAX_CALLS, MAX_EXPECTED = 80, 40, 2000
FINGERPRINT_OVER = 2000                         # a large test's answer longer than this is stored as its fingerprint (docs/catalog-format.md)
MAX_LARGE_BYTES = 8 * 1024 * 1024               # one large test's calls and inputs as JSON: the harness reads them whole from spec.json
MAX_LARGE_TOTAL = 24 * 1024 * 1024              # all of a question's large tests
MEMORY_SHARE = 0.8                              # of the app's memory for a run: what the reference may use on the large tests


def question_dirs(cat=None, apps=False):
    """The Codebase question folders. App tasks (a question.yaml naming an app) are apps.py's, so they're left out unless `apps`."""
    folder = Path(cat or CAT) / "questions/codebase"
    found = sorted(p for p in folder.iterdir() if p.is_dir() and (p / "question.yaml").exists()) if folder.is_dir() else []
    return found if apps else [p for p in found if "app" not in (yaml.safe_load((p / "question.yaml").read_text()) or {})]


def load_schemas():
    return lld.load_schemas()


def load_module(path, name):
    spec = importlib.util.spec_from_file_location(name, path)
    mod = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(mod)
    return mod


_rng = load_module(RNG, "opengrind_rng")


def project(folder, class_name):
    """{language: (entry file, {relative path: text})}, entry first, for each language folder under `folder`."""
    out = {}
    for lang in LANGUAGES:
        d = folder / lang
        if not d.is_dir():
            continue
        entry = runner.entry_file(lang, {"kind": "design", "design": {"className": class_name}})
        found = {str(f.relative_to(d)): f.read_text() for f in sorted(d.rglob("*"))
                 if f.is_file() and "__pycache__" not in f.parts and not f.name.startswith(".")}
        out[lang] = (entry, {**({entry: found.pop(entry)} if entry in found else {}), **found})
    return out


def apply_patch(files, patch_text):
    """The project's files after `patch -p1` applies the unified diff exactly, with no fuzz. Raises ValueError when it doesn't."""
    work = Path(tempfile.mkdtemp(prefix="opengrind-patch-"))
    try:
        tree = work / "p"
        for path, text in files.items():
            (tree / path).parent.mkdir(parents=True, exist_ok=True)
            (tree / path).write_text(text)
        (work / "fix.patch").write_text(patch_text)
        done = subprocess.run(["patch", "-p1", "-s", "-t", "-N", "-F", "0", "-V", "none", "-r", "-", "-d", str(tree), "-i", str(work / "fix.patch")],
                              capture_output=True, text=True)
        if done.returncode:
            raise ValueError(f"patch -p1 refuses it: {(done.stdout + done.stderr).strip()[:300]}")
        # GNU patch (Linux) still leaves a numbered backup, README.md.~1~, when a hunk lands at an offset, whatever -V says.
        return {str(f.relative_to(tree)): f.read_text() for f in sorted(tree.rglob("*")) if f.is_file() and not f.name.endswith((".orig", ".rej", "~"))}
    finally:
        shutil.rmtree(work, ignore_errors=True)


def merged(ours, base, theirs):
    """Two patched projects made one, as `diff3 -m` merges each file against the starting project. Two patches may share
    context lines but never change the same ones; then this raises ValueError."""
    out = dict(ours)
    work = Path(tempfile.mkdtemp(prefix="opengrind-merge-"))
    try:
        for path in sorted(set(base) | set(theirs)):
            mine, old, new = ours.get(path), base.get(path), theirs.get(path)
            if new == old or new == mine:
                continue
            if mine == old:
                if new is None:
                    out.pop(path, None)
                else:
                    out[path] = new
                continue
            if None in (mine, old, new):
                raise ValueError(f"{path}: two patches add or remove it")
            for name, text in (("a", mine), ("o", old), ("b", new)):
                (work / name).write_text(text)
            done = subprocess.run(["diff3", "-m", str(work / "a"), str(work / "o"), str(work / "b")], capture_output=True, text=True)
            if done.returncode:
                raise ValueError(f"{path}: two patches change the same lines")
            out[path] = done.stdout
        return out
    finally:
        shutil.rmtree(work, ignore_errors=True)


def expand(q_dir, phase, test, cache):
    """A large test's calls and inputs, from tests/<phase>/large.py."""
    if phase not in cache:
        path = q_dir / "tests" / phase / "large.py"
        cache[phase] = load_module(path, f"large_{q_dir.name}_{phase}".replace("-", "_")) if path.exists() else None
    gen = cache[phase]
    if gen is None or not hasattr(gen, test["generator"]):
        raise ValueError(f"test {test['id']}: tests/{phase}/large.py has no function {test['generator']}")
    return getattr(gen, test["generator"])(_rng.Rng(test["seed"]))


def is_large(t):
    return "generator" in t


def time_limit(t, lang):
    """A large test's limit in ms for this language."""
    return t["timeMs"] if isinstance(t["timeMs"], int) else t["timeMs"][lang]


def kind_of(phase):
    return phase.get("kind", phase["id"])


class Question:
    """One folder, read once: what the checks, --fill and the build share."""

    def __init__(self, q_dir):
        self.dir = Path(q_dir)
        self.q = yaml.safe_load((self.dir / "question.yaml").read_text())
        self.b = yaml.safe_load((self.dir / "codebase.yaml").read_text())
        statement = self.dir / "statement.md"
        self.statement = statement.read_text() if statement.exists() else None

    def read(self):
        """After the schema and blueprint rules pass: the phases, the tests, the projects, the patches."""
        b = self.b
        self.phases = [p["id"] for p in b["phases"]]
        self.kind = {p["id"]: kind_of(p) for p in b["phases"]}
        self.stack = {p["id"]: p.get("stackMb") for p in b["phases"]}
        self.test_phases = [p for p in self.phases if self.kind[p] != "explain"]
        self.position = {p: i for i, p in enumerate(self.phases)}
        fix_phases = [p for p in self.phases if self.kind[p] == "fix"]
        self.through_fix = self.phases[:self.position[fix_phases[-1]] + 1]
        self.method_phase = {m["name"]: m.get("phase", self.test_phases[0]) for m in b["signature"]["methods"]}
        self.bug_phase = {bug["id"]: bug.get("phase", fix_phases[0]) for bug in b["bugs"]}
        self.tests = {}
        for p in self.test_phases:
            folder = self.dir / "tests" / p
            self.tests[p] = (json.loads((folder / "examples.json").read_text()), json.loads((folder / "hidden.json").read_text()))
        self.explain = {p: json.loads((self.dir / "tests" / p / "questions.json").read_text()) for p in self.phases if self.kind[p] == "explain"}
        self.every = [(p, t) for p in self.test_phases for part in self.tests[p] for t in part]
        self.phase_of = {t["id"]: p for p, t in self.every}
        self.start = project(self.dir / "start", b["signature"]["name"])
        self.reference = project(self.dir / "solutions", b["signature"]["name"])
        self.wrong = {w["id"]: project(self.dir / "wrong" / w["id"], b["signature"]["name"]) for w in b["wrong"]}
        self.patches = {bug["id"]: {lang: (self.dir / "fixes" / bug["id"] / f"{lang}.patch").read_text()
                                    for lang in LANGUAGES if (self.dir / "fixes" / bug["id"] / f"{lang}.patch").exists()} for bug in b["bugs"]}

    def signature(self, through=None):
        """The thin class with the methods of these phases only (all of them by default), each naming its phase."""
        sig = self.b["signature"]
        methods = [{**m, "phase": self.method_phase[m["name"]]} for m in sig["methods"]]
        return {**sig, "methods": [m for m in methods if through is None or m["phase"] in through]}

    def expanded(self):
        """Every test as the harness runs it: {id, phase, args, expected, timeMs?}. A large test's args are built here."""
        cache, out = {}, []
        for p, t in self.every:
            args = expand(self.dir, p, t, cache) if is_large(t) else t["args"]
            out.append({"id": t["id"], "phase": p, "args": args, "expected": t["expected"], **({"timeMs": t["timeMs"]} if is_large(t) else {})})
        return out


# --------------------------------------------------------------------------------------------- rules without running

def comments_of(path, text):
    """A source file's comments and docstrings, not its code: what a reader takes as the author's word."""
    if path.endswith(".py"):
        out = []
        try:
            out += [tok.string for tok in tokenize.generate_tokens(io.StringIO(text).readline) if tok.type == tokenize.COMMENT]
            out += [ast.get_docstring(n) or "" for n in ast.walk(ast.parse(text)) if isinstance(n, (ast.Module, ast.ClassDef, ast.FunctionDef, ast.AsyncFunctionDef))]
        except (SyntaxError, tokenize.TokenError):
            pass
        return "\n".join(out)
    return "\n".join(m.group(0) for m in re.finditer(r'//[^\n]*|/\*.*?\*/', re.sub(r'"(?:\\.|[^"\\])*"', '""', text), re.S))


def text_problems(where, text):
    return lld.text_problems(where, text)


def question_texts(c):
    """Every text of the question a person, the assistant or the interviewer reads, as (where, text): the statement, the briefs,
    the explain questions and keys, the bugs, the wrong versions, the notes of the tests, the dossier and the chapter's prose."""
    out = [("statement.md", c.statement or ""), ("summary", c.q["summary"])]
    out += [(f"codebase.yaml {w}", t) for w, t in codebase_names.strings({k: c.b[k] for k in ("phases", "bugs", "wrong")})]
    out += [(f"tests/{p}/questions.json {w}", t) for p, qs in c.explain.items() for w, t in codebase_names.strings(qs)]
    out += [(f"test {t['id']} {f}", t[f]) for _, t in c.every for f in ("explain", "note") if f in t]
    dossier = c.dir / "dossier.yaml"
    if dossier.exists():
        out += [(f"dossier.yaml {w}", t) for w, t in codebase_names.strings(yaml.safe_load(dossier.read_text()) or {})]
    chapter = c.dir / "chapter.html"
    if chapter.exists():
        # The code blocks come from the references, each in its own language, and are shown for that language only.
        html = re.sub(r"<pre\b.*?</pre>", " ", chapter.read_text(), flags=re.S)
        out.append(("chapter.html", re.sub(r"<[^>]+>", " ", html).replace("&lt;", "<").replace("&gt;", ">").replace("&amp;", "&")))
    return out


def names_problems(c):
    """Every file or method a text names exists in the project of each language it is read in (note of 27 Nov
    2026): the texts are filled in for the language, and what is left names something that language's project doesn't have, or
    a marker the question's `names` doesn't cover."""
    texts = question_texts(c)
    methods = c.b["signature"]["methods"]
    found = {}
    for lang, (_, files) in c.start.items():
        known = dict(files)
        # A file the reference changes still has the words it started with: a text may name either.
        for path, text in c.reference.get(lang, (None, {}))[1].items():
            known[path] = known.get(path, "") + "\n" + text
        for where, text in texts:
            filled = codebase_names.render(text, c.b["names"], lang, methods)
            for marker in codebase_names.leftovers(filled):
                found.setdefault((where, f"the marker {marker}, which has no name"), []).append(lang)
            for name in codebase_names.unknown(filled, known):
                found.setdefault((where, f"{name}, which isn't in the project"), []).append(lang)
    return [f"{where}: names {what} in {', '.join(langs)}" for (where, what), langs in sorted(found.items())]


# ------------------------------------------------------------------------------------ held-back words in the dossier

# How the app's voice filter reads text (mac/Sources/OpenGrindCore/Text/LeakWords.swift), so a word that would be blocked when
# the interviewer says it is caught here when it is written: identifiers split into words (camelCase, snake_case, dots),
# lowercased, a light fold of plural and verb endings (s, ies, ing, ed, a final e), articles dropped, and whole-word runs
# compared. One addition for entries that are not whole words, such as "truncat": a single-word entry of seven letters or more
# that ends in a consonant also matches every word that starts with it ("truncated", "truncation").
_ARTICLES = {"a", "an", "the", "this", "that", "these", "those", "my", "your", "our", "their", "its", "his", "her"}
_SHORT_FORMS = {"dp": ["dynamic", "programming"], "bfs": ["breadth", "first", "search"], "dfs": ["depth", "first", "search"],
                "bst": ["binary", "search", "tree"], "min": ["minimum"], "minima": ["minimum"], "max": ["maximum"], "maxima": ["maximum"],
                "memo": ["memoize"]}
_ONES = "zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen".split()
_TENS = "_ _ twenty thirty forty fifty sixty seventy eighty ninety".split()


def _identifier_words(text):
    text = re.sub(r"(?<=[A-Za-z0-9])\.(?=[A-Za-z])", " dot ", text)
    text = text.replace("_", " ")
    return re.sub(r"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", " ", text)


def _tokens(text):
    out, cur = [], ""
    for ch in _identifier_words(text).lower() + " ":
        if ch.isalnum():
            cur += ch
        elif ch in "'’" and cur:
            cur += "'"
        else:
            word = cur[:-2] if cur.endswith("'s") else cur
            word = word.replace("'", "")
            if word:
                out.append(word)
            cur = ""
    return out


def _fold(word):
    if len(word) < 4 or not (word.isalpha() and word.isascii()):
        return word
    w = word
    for british, american in (("isation", "ization"), ("ising", "izing"), ("ised", "ized"), ("ises", "izes"), ("ise", "ize")):
        if w.endswith(british) and len(w) > len(british) + 2:
            w = w[:-len(british)] + american
            break
    if w.endswith("ization"):
        w = w[:-7] + "ize"
    if w.endswith("ies") and len(w) >= 5:
        w = w[:-3] + "y"
    elif w.endswith("s") and not w.endswith(("ss", "us", "is")):
        w = w[:-1]
    for suffix in ("ing", "ed"):
        if w.endswith(suffix):
            stem = w[:-len(suffix)]
            if len(stem) >= 3 and any(c in "aeiouy" for c in stem):
                w = stem[:-1] if len(stem) >= 4 and stem[-1] == stem[-2] and stem[-1] in "bgmnprt" else stem
            break
    if len(w) >= 4 and w.endswith("e"):
        w = w[:-1]
    return w


def _expand(token):
    if token.isdigit() and int(token) < 100:
        n = int(token)
        return [_ONES[n]] if n < 20 else [_TENS[n // 10]] + ([_ONES[n % 10]] if n % 10 else [])
    return _SHORT_FORMS.get(_fold(token), [token])


def leak_words(text):
    """The folded words a listener hears in `text`."""
    return [_fold(w) for t in _tokens(text) if t not in _ARTICLES for w in _expand(t)]


def held_back_in(text, held):
    """The held-back entries (words or phrases) that `text` says."""
    heard = leak_words(text)
    found = []
    for entry in held:
        phrase = leak_words(entry)
        raw = re.sub(r"[^a-z]", "", entry.lower())
        if len(phrase) == 1 and len(raw) >= 7 and raw[-1] not in "aeiouy":
            hit = any(w.startswith(phrase[0]) for w in heard)
        else:
            hit = bool(phrase) and any(heard[i:i + len(phrase)] == phrase for i in range(len(heard) - len(phrase) + 1))
        if hit:
            found.append(entry)
    return found


def dossier_problems(c, dossier, schema_errors):
    """dossier.yaml (catalog/schema/codebase-dossier.schema.json) and the rules a schema can't state."""
    fails = []
    ok = lambda cond, msg: cond or fails.append(msg)
    schema_errors("dossier.yaml", dossier, "codebase-dossier.schema.json")
    if fails:
        return fails
    b, kind = c.b, {p["id"]: kind_of(p) for p in c.b["phases"]}
    interviewed = [f for f in b["formats"] if f != "assessment"]
    ok(set(dossier["minutes"]) == set(interviewed),
       f"dossier.yaml minutes: one entry for each format with an interviewer ({', '.join(interviewed)}), and no other; have {', '.join(dossier['minutes'])}")
    for fmt, given in dossier["minutes"].items():
        if fmt not in interviewed:
            continue
        runs = [p["id"] for p in b["phases"] if codebase_chapter.runs(b, fmt, {**p, "kind": kind_of(p)})]
        ok(set(given) == {"intro", "wrap-up", *runs},
           f"dossier.yaml minutes {fmt}: the keys are intro, wrap-up and {', '.join(runs)}; have {', '.join(given)}")
        ok(sum(given.values()) == LENGTH, f"dossier.yaml minutes {fmt}: add up to {sum(given.values())}, not {LENGTH}")
        for p in b["phases"]:
            said = p.get("minutes", {}).get(fmt)
            ok(said is None or given.get(p["id"]) == said, f"dossier.yaml minutes {fmt}: {p['id']} is {given.get(p['id'])}, but codebase.yaml says {said}")
    for phase in dossier["probes"]:
        ok(phase in kind, f"dossier.yaml probes: {phase} is not a phase of this question")
    ok(lld.unique([w["id"] for w in dossier["watch"]]), "dossier.yaml watch: ids are unique")
    wrong = {w["id"] for w in b["wrong"]}
    for w in dossier["watch"]:
        ok(w["phase"] in kind, f"dossier.yaml watch {w['id']}: {w['phase']} is not a phase of this question")
        for x in w.get("wrong", []):
            ok(x in wrong, f"dossier.yaml watch {w['id']}: wrong {x} is not in codebase.yaml wrong:")
    held = [(f"bug {bug['id']}", word) for bug in b["bugs"] for word in bug["neverReveal"]] + [("the dossier", word) for word in dossier.get("neverReveal", [])]
    said = {"orientation": dossier["orientation"], "wrapUp": dossier["wrapUp"]}
    for phase, probes in dossier["probes"].items():
        for i, x in enumerate(probes):
            said[f"probes.{phase}[{i}].ask"], said[f"probes.{phase}[{i}].listen"] = x["ask"], x["listen"]
    for w in dossier["watch"]:
        said[f"watch {w['id']} trap"], said[f"watch {w['id']} probe"] = w["trap"], w["probe"]
    for where, text in said.items():
        for owner, word in held:
            ok(not held_back_in(text, [word]), f"{owner}: neverReveal {word!r} is in dossier.yaml {where}, which the interviewer's voice may say before the bug is found")
    for where, text in sd.strings(dossier):
        fails.extend(text_problems(f"dossier.yaml {where}", text))
    # What the voice gets while a phase is open, before any bug is found, must not point at a bug: a probe or a trap that names a
    # bug's file, function or input waits for that bug (after:) or for a signal (when:). A trap reaches the voice only once it
    # shows, so one tied to wrong versions waits for a run that shows it.
    bugs = {bug["id"] for bug in b["bugs"]}
    pointers = bug_pointers(c)
    gated = [(f"probes.{phase}[{i}]", x, [x["ask"]]) for phase, probes in dossier["probes"].items() for i, x in enumerate(probes)]
    gated += [(f"watch {w['id']}", w, [w["trap"], w["probe"]]) for w in dossier["watch"]]
    for where, x, texts in gated:
        ok(x.get("after") is None or x["after"] in bugs, f"dossier.yaml {where}: after {x.get('after')} is not a bug in codebase.yaml")
        if x.get("after") or x.get("when") or x.get("wrong"):
            continue
        for bug, words in pointers.items():
            hit = sorted({w for w in words for t in texts if points_at(t, w)})
            ok(not hit, f"dossier.yaml {where}: names {', '.join(hit)} of bug {bug} (its file, function or input); add after: {bug}, or when: a signal")
    return fails


def bug_pointers(c):
    """Per bug, the words that point at it, as a simple guess: the stems of the files its fix changes, the Python functions its
    hunks fall in, and the capital letter runs of two or more in its tests' string inputs (cell names like AZ). Anything the brief
    itself says is left out: pointing at what the person was told is no leak."""
    import re
    brief = (c.statement or "").lower() + " " + " ".join(p.get("brief", "") + " " + p.get("title", "") for p in c.b["phases"]).lower()
    tests = {t["id"]: t for _, t in c.every}
    out = {}
    for bug in c.b["bugs"]:
        words = set()
        patch_text = c.patches[bug["id"]].get("python", "")
        start = c.start.get("python", (None, {}))[1]
        current = None
        for line in patch_text.splitlines():
            m = re.match(r"\+\+\+ b/(.+)", line)
            if m:
                current = m.group(1)
                words.add(Path(current).stem)
                continue
            h = re.match(r"@@ -(\d+)", line)
            if h and current in start:
                above = start[current].splitlines()[: int(h.group(1)) + 3]
                defs = [d for d in (re.match(r"\s*def (\w+)", l) for l in above) if d]
                if defs:
                    words.add(defs[-1].group(1))
        for tid in bug["tests"]:
            for s in re.findall(r'"([^"]*)"', json.dumps(tests.get(tid, {}).get("args", {}))):
                words.update(re.findall(r"[A-Z]{2,}", s))
        out[bug["id"]] = {w for w in words if not w.startswith("_") and w.lower() not in brief and len(w) >= 2}
    return out


def points_at(text, word):
    """Whole word: case kept for capital runs (AZ is a cell, az is not), ignored for names."""
    import re
    flags = 0 if word.isupper() else re.IGNORECASE
    return re.search(rf"(?<![A-Za-z0-9_]){re.escape(word)}(?![A-Za-z0-9_])", text, flags) is not None


def question_problems(q, folder_name, taxonomy):
    out = []
    if q["id"] != folder_name:
        out.append(f"question.yaml id {q['id']} is not the folder's name {folder_name}")
    tracks = {t["id"]: t for c in taxonomy["categories"] if c["id"] == CATEGORY for t in c["tracks"]}
    if q["track"] not in tracks:
        out.append(f"track {q['track']} is not a track of the {CATEGORY} category")
    elif q["topic"] not in tracks[q["track"]]["topics"]:
        out.append(f"topic {q['topic']} is not a topic of track {q['track']}")
    return out


def blueprint_problems(b, statement, summary):
    """The rules of codebase.yaml that a schema can't state."""
    out = []

    def ok(cond, msg):
        if not cond:
            out.append(msg)

    for p in b["phases"]:
        ok("kind" in p or p["id"] in KINDS, f"phase {p['id']}: name its kind, or call it {', '.join(KINDS)}")
    if out:
        return out
    phases = [p["id"] for p in b["phases"]]
    kinds = [kind_of(p) for p in b["phases"]]
    kind = dict(zip(phases, kinds))
    ok(lld.unique(phases), "phase ids are unique")
    ok(b["formats"] == [f for f in FORMATS if f in b["formats"]], f"formats must be in the order {', '.join(FORMATS)}")
    ok("fix" in kinds, "at least one phase is a fix phase: the planted bugs live there")
    if "fix" not in kinds:
        return out
    ok(kinds.count("explain") <= 1 and (kinds.count("explain") == 0 or kinds[0] == "explain"), "an explain phase comes first, and there is at most one")
    ok(kinds[-1] != "explain", "the last phase has tests")
    if "code-reading" in b["formats"]:
        ok(kinds[0] == "explain", "code-reading opens with an explain phase")
    if "inherited-project" in b["formats"]:
        ok("explain" not in kinds, "inherited-project has no explain phase")
    for f in b["formats"]:
        timed = [p.get("minutes", {}).get(f, 0) for p in b["phases"]]
        ok(sum(timed) <= LENGTH, f"{f}: the phases add up to {sum(timed)} minutes, more than {LENGTH}")
    for p in b["phases"]:
        for f in p.get("minutes", {}):
            ok(f in b["formats"] and codebase_chapter.runs(b, f, {**p, "kind": kind_of(p)}), f"phase {p['id']}: minutes for {f}, which doesn't run it")

    sig = b["signature"]
    first = next(p for p in phases if kind[p] != "explain")
    ok(sig["name"] not in lld.TAKEN_CLASSES, f"class name {sig['name']} is taken")
    ok(lld.unique([m["name"] for m in sig["methods"]]), "two methods share a name")
    for m in sig["methods"]:
        ph = m.get("phase", first)
        ok(ph in kind and kind.get(ph) != "explain", f"method {m['name']}: phase {ph} is not a phase with tests")
        ok(m["name"] not in lld._RESERVED_WORDS and runner.camel(m["name"]) not in lld._RESERVED_WORDS, f"method name {m['name']} is reserved in one of the languages")
    for p in [*sig["constructor"], *(p for m in sig["methods"] for p in m["params"])]:
        ok(p["name"] not in lld._RESERVED_WORDS and runner.camel(p["name"]) not in lld._RESERVED_WORDS, f"parameter name {p['name']} is reserved in one of the languages")
    fix_phases = [p for p in phases if kind[p] == "fix"]
    through = phases[:phases.index(fix_phases[-1]) + 1]
    ok(any(m.get("phase", first) in through for m in sig["methods"]), "the starting project has no method: none arrives by the last fix phase")

    ok(lld.unique([bug["id"] for bug in b["bugs"]]), "bug ids are unique")
    ok(lld.unique([t for bug in b["bugs"] for t in bug["tests"]]), "a test is named by two bugs: each test shows one bug, so its fix can turn it green")
    for bug in b["bugs"]:
        if "phase" in bug:
            ok(kind.get(bug["phase"]) == "fix", f"bug {bug['id']}: phase {bug['phase']} is not a fix phase")
        else:
            ok(len(fix_phases) == 1, f"bug {bug['id']}: name its phase, since there are {len(fix_phases)} fix phases")
    ok(lld.unique([w["id"] for w in b["wrong"]]), "wrong ids are unique")

    # What the candidate reads before a bug is found: the statement, the summary, and every brief and method up to the bug's
    # phase. A held-back word there can't be held back.
    for bug in b["bugs"]:
        upto = phases[:phases.index(bug.get("phase", fix_phases[0])) + 1] if bug.get("phase", fix_phases[0]) in phases else phases
        seen = " ".join([statement or "", summary] + [p["brief"] + " " + p["title"] for p in b["phases"] if p["id"] in upto]
                        + [m["about"] for m in sig["methods"] if m.get("phase", first) in upto]).lower()
        for word in bug["neverReveal"]:
            ok(word.lower() not in seen, f"bug {bug['id']}: neverReveal {word!r} is in what the candidate reads before the bug is found")
    return out


def test_problems(c):
    """The rules of the tests that a schema can't state. Builds the large tests into c.built."""
    out = []

    def ok(cond, msg):
        if not cond:
            out.append(msg)

    b, sig = c.b, c.b["signature"]
    methods = {m["name"]: m for m in sig["methods"]}
    written = [(p, t) for p, t in c.every if not is_large(t)]
    ok(len(written) <= MAX_TESTS, f"{len(written)} written tests: at most {MAX_TESTS} in a question")
    ok(lld.unique([t["id"] for _, t in c.every]), "test ids are unique in the question")
    for p, t in c.every:
        if is_large(t):
            ok(c.kind[p] in LARGE_KINDS, f"test {t['id']}: a large test belongs to a {' or '.join(LARGE_KINDS)} phase")
            if isinstance(t["timeMs"], dict):
                ok(set(t["timeMs"]) >= set(c.start), f"test {t['id']}: timeMs names no limit for {sorted(set(c.start) - set(t['timeMs']))}")
    for p in c.test_phases:
        if c.kind[p] in LARGE_KINDS:
            ok(any(is_large(t) for t in c.tests[p][1]), f"phase {p}: a {c.kind[p]} phase needs a large test")
    if out:
        return out
    try:
        built = c.expanded()
    except Exception as e:  # noqa: BLE001 - a generator that fails is the question's problem
        return out + [f"a large test can't be built: {e}"]
    c.built = built
    called, seen, total_large = set(), {}, 0
    for t in built:
        where, p = f"test {t['id']}", t["phase"]
        args = t["args"]
        if not (isinstance(args, dict) and set(args) == {"calls", "inputs"} and isinstance(args["calls"], list) and isinstance(args["inputs"], list)):
            ok(False, f"{where}: args must be {{calls, inputs}}")
            continue
        calls, inputs = args["calls"], args["inputs"]
        if "timeMs" in t:
            size = len(json.dumps(args, separators=(",", ":")))
            total_large += size
            ok(size <= MAX_LARGE_BYTES, f"{where}: its calls and inputs come to {size:,} bytes, more than {MAX_LARGE_BYTES:,}")
        else:
            ok(len(calls) <= MAX_CALLS, f"{where}: more than {MAX_CALLS} calls")
        ok(len(calls) == len(inputs) and len(calls) >= 2, f"{where}: calls and inputs differ in length, or there is no call after the constructor")
        ok(calls[:1] == [sig["name"]], f"{where}: the first call must be {sig['name']}")
        if len(calls) != len(inputs) or calls[:1] != [sig["name"]]:
            continue
        ok(len(inputs[0]) == len(sig["constructor"]), f"{where}: the constructor takes {len(sig['constructor'])} arguments")
        for name, given in zip(calls[1:], inputs[1:]):
            m = methods.get(name)
            if m is None:
                ok(False, f"{where}: calls {name}, which is no method")
                break
            called.add(name)
            if c.position[c.method_phase[name]] > c.position[p]:
                ok(False, f"{where}: calls {name}, which arrives in the later phase {c.method_phase[name]}")
                break
            if len(given) != len(m["params"]):
                ok(False, f"{where}: {name} takes {len(m['params'])} arguments")
                break
        repeat = seen.setdefault(json.dumps(args, sort_keys=True), t["id"])
        ok(repeat == t["id"], f"{where}: the same calls as {repeat}")
        e = t["expected"]
        if e is None or ("timeMs" in t and runner.is_fingerprint(e)):
            continue
        ok(isinstance(e, list) and len(e) == len(calls), f"{where}: expected must have one value for each call")
        ok(isinstance(e, list) and e[:1] == [None], f"{where}: the constructor's expected value is null")
        if "timeMs" in t:
            ok(len(runner.canonical(e)) <= FINGERPRINT_OVER, f"{where}: an answer over {FINGERPRINT_OVER} characters is stored as its fingerprint (run with --fill)")
        else:
            ok(len(runner.canonical(e)) < MAX_EXPECTED, f"{where}: expected is {MAX_EXPECTED} characters or more")
    ok(total_large <= MAX_LARGE_TOTAL, f"the large tests come to {total_large:,} bytes, more than {MAX_LARGE_TOTAL:,}")
    for name in methods:
        ok(name in called, f"method {name} is called by no test, so its phase is not judged")
    for bug in b["bugs"]:
        for i in bug["tests"]:
            ok(c.phase_of.get(i) == c.bug_phase[bug["id"]], f"bug {bug['id']}: names {i}, which is not a test of phase {c.bug_phase[bug['id']]}")
    for w in b["wrong"]:
        if isinstance(w["caughtBy"], dict):
            ok(set(w["caughtBy"]) == set(c.start), f"wrong {w['id']}: caughtBy names {sorted(w['caughtBy'])}; a wrong version is caught in every language, {sorted(c.start)}")
        for lang in c.start:
            for i in caught_by(w, lang):
                ok(i in c.phase_of, f"wrong {w['id']}: caughtBy {i}, which is no test")
    return out


def project_problems(c):
    """Every project's languages and files: start, the reference, each wrong version, and each patched project."""
    out = []

    def ok(cond, msg):
        if not cond:
            out.append(msg)

    langs = set(c.start)
    for lang in REQUIRED_LANGUAGES:
        ok(lang in langs, f"no {lang} starting project: start/{lang}/")
    ok(set(c.reference) == langs, f"solutions/ has {sorted(c.reference)}, start/ has {sorted(langs)}: the same languages")
    for wid, proj in c.wrong.items():
        ok(set(proj) == langs, f"wrong/{wid}/ has {sorted(proj)}, start/ has {sorted(langs)}: the same languages")
    listed = lambda d: sorted(p.name for p in d.iterdir() if not p.name.startswith(".")) if d.is_dir() else []
    for f in sorted(set(listed(c.dir / "wrong")) - set(c.wrong)):
        ok(False, f"wrong/{f} is not in codebase.yaml wrong")
    for f in sorted(set(listed(c.dir / "fixes")) - set(c.patches)):
        ok(False, f"fixes/{f} is no bug's fix")
    for bug in c.patches:
        for f in sorted(set(listed(c.dir / "fixes" / bug)) - {f"{lang}.patch" for lang in langs}):
            ok(False, f"fixes/{bug}/{f}: a fix is <language>.patch for a language of start/")
    for where, proj in [("start", c.start), ("solutions", c.reference)] + [(f"wrong/{w}", p) for w, p in c.wrong.items()]:
        for lang, (entry, files) in proj.items():
            problem = runner.project_problem(lang, files, entry)
            ok(problem is None, f"{where}/{lang}: {problem}")
            for path, text in files.items():
                out.extend(text_problems(f"{where}/{lang}/{path}", text))
    c.patched = {}
    for lang in langs & set(c.start):
        entry, every = c.start[lang]
        for bug, by_lang in c.patches.items():
            if lang not in by_lang:
                ok(False, f"bug {bug} has no {lang} fix: fixes/{bug}/{lang}.patch")
                continue
            out.extend(text_problems(f"fixes/{bug}/{lang}.patch", by_lang[lang]))
            try:
                fixed = apply_patch(c.start[lang][1], by_lang[lang])
            except ValueError as e:
                ok(False, f"fixes/{bug}/{lang}.patch: {e} (a patch applies exactly to start/{lang}/)")
                continue
            try:
                every = merged(every, c.start[lang][1], fixed)
            except ValueError as e:
                ok(False, f"fixes/{bug}/{lang}.patch: it can't be made with the patches before it: {e}")
                continue
            c.patched[(bug, lang)] = fixed
            problem = runner.project_problem(lang, fixed, entry)
            ok(problem is None, f"fixes/{bug}/{lang}.patch: the patched project: {problem}")
        c.patched[(None, lang)] = every
    return out


def static_problems(c, schemas, registry, taxonomy):
    """Everything that is checked without running code. Leaves c read on success."""
    fails = []
    ok = lambda cond, msg: cond or fails.append(msg)

    def schema_errors(where, doc, ref):
        validator = jsonschema.Draft202012Validator({"$ref": ref}, registry=registry)
        for e in sorted(validator.iter_errors(doc), key=lambda e: list(e.path))[:6]:
            while e.context:
                e = max(e.context, key=lambda x: len(list(x.absolute_path)))
            ok(False, f"{where} {'.'.join(map(str, e.absolute_path))}: {qf.schema_message(e, 140)}")

    schema_errors("question.yaml", c.q, "codebase-question.schema.json")
    schema_errors("codebase.yaml", c.b, "codebase.schema.json")
    if fails:
        return fails
    fails.extend(question_problems(c.q, c.dir.name, taxonomy))
    ok(c.statement is not None and c.statement.strip(), "statement.md is missing or empty: the brief, as the room shows it")
    for extra in sorted({p.name for p in c.dir.iterdir() if not p.name.startswith(".")} - FOLDER):
        ok(False, f"{extra}: nothing reads this file")
    fails.extend(blueprint_problems(c.b, c.statement, c.q["summary"]))
    if fails:
        return fails
    phases = {p["id"]: kind_of(p) for p in c.b["phases"]}
    folders = sorted(p.name for p in (c.dir / "tests").iterdir() if not p.name.startswith(".")) if (c.dir / "tests").is_dir() else []
    for f in sorted(set(folders) - set(phases)):
        ok(False, f"tests/{f} is not a phase")
    for p, kind in phases.items():
        want = {"questions.json"} if kind == "explain" else {"examples.json", "hidden.json"}
        ok(all((c.dir / "tests" / p / n).exists() for n in want), f"phase {p} needs tests/{p}/{' and '.join(sorted(want))}")
    if fails:
        return fails
    c.read()
    for p, parts in c.tests.items():
        for label, part in zip(("phaseExamples", "phaseHidden"), parts):
            schema_errors(f"tests/{p}/{'examples' if label == 'phaseExamples' else 'hidden'}.json", part, f"build-tests.schema.json#/$defs/{label}")
        extra = {x.name for x in (c.dir / "tests" / p).iterdir() if not x.name.startswith(".") and x.name != "__pycache__"} - {"examples.json", "hidden.json", "large.py"}
        for x in sorted(extra):
            ok(False, f"tests/{p}/{x}: nothing reads this file")
        if (c.dir / "tests" / p / "large.py").exists():
            ok(any(is_large(t) for t in parts[1]), f"tests/{p}/large.py: no test of the phase is large")
    for p, questions in c.explain.items():
        schema_errors(f"tests/{p}/questions.json", questions, "codebase.schema.json#/$defs/explainQuestions")
        extra = {x.name for x in (c.dir / "tests" / p).iterdir() if not x.name.startswith(".")} - {"questions.json"}
        for x in sorted(extra):
            ok(False, f"tests/{p}/{x}: an explain phase has only questions.json")
    if fails:
        return fails
    for p, questions in c.explain.items():
        ok(lld.unique([q["id"] for q in questions]), f"tests/{p}/questions.json: ids are unique")
        for bug in c.b["bugs"]:
            for word in bug["neverReveal"]:
                for q in questions:
                    ok(word.lower() not in q["question"].lower(), f"bug {bug['id']}: neverReveal {word!r} is in the explain question {q['id']}, which is asked aloud")
                    ok(word.lower() not in q["key"].lower(), f"bug {bug['id']}: neverReveal {word!r} is in the key of explain question {q['id']}, which On your own shows before the fix phase opens")
        for q in questions:
            fails.extend(text_problems(f"tests/{p}/questions.json {q['id']}", q["question"] + " " + q["key"]))
    comments = {f"start/{lang}/{path}": comments_of(path, text) for lang, (_, files) in c.start.items() for path, text in files.items()}
    for bug in c.b["bugs"]:
        words = [w.lower() for w in bug["neverReveal"]]
        for p, t in c.every:
            if p in c.through_fix and t in c.tests[p][0]:
                shown = " ".join([t["id"], t["id"].replace("-", " "), t.get("explain", ""), t.get("note", "")]).lower()
                for word in words:
                    ok(word not in shown, f"bug {bug['id']}: neverReveal {word!r} is in example {t['id']} (its id, explanation or note), shown from the start")
        for where, text in comments.items():
            for word in words:
                ok(word not in text.lower(), f"bug {bug['id']}: neverReveal {word!r} is in a comment of {where}")
    fails.extend(test_problems(c))
    fails.extend(project_problems(c))
    for where, text in sd.strings(c.b):
        fails.extend(text_problems(f"codebase.yaml {where}", text))
    fails.extend(text_problems("statement.md", c.statement))
    fails.extend(names_problems(c))
    for _, t in c.every:
        for field in ("explain", "note"):
            if field in t:
                fails.extend(text_problems(f"test {t['id']} {field}", t[field]))
    chapter = c.dir / "chapter.html"
    if chapter.exists():
        fails.extend(codebase_chapter.problems(chapter.read_text(), c.b | {"phases": [{**p, "kind": kind_of(p)} for p in c.b["phases"]]},
                                               {lang: code for lang, (_, code) in c.reference.items()}, sd.OUTSIDE, sd.MATH))
    if (c.dir / "dossier.yaml").exists():
        try:
            dossier = yaml.safe_load((c.dir / "dossier.yaml").read_text())
        except yaml.YAMLError as e:
            return fails + [qf.yaml_message(c.dir / "dossier.yaml", e)]
        if isinstance(dossier, dict):
            fails.extend(dossier_problems(c, dossier, schema_errors))
        else:
            fails.append("dossier.yaml is a mapping")
    return fails


# --------------------------------------------------------------------------------------------- running

def run(c, lang, proj, sig, tests, memory=None):
    """{test id: result} of a project on these tests: one runner run per Java stack size the tests' phases ask for.
    `memory`, a dict, gets "mb": the largest peak of those runs."""
    entry, files = proj
    others = {p: x for p, x in files.items() if p != entry}
    groups = {}
    for t in tests:
        groups.setdefault(c.stack[t["phase"]] if lang == "java" else None, []).append(t)
    out = {}
    for stack, group in groups.items():
        limit = max([c.b["limits"]["timeMs"]] + [time_limit(t, lang) for t in group if "timeMs" in t]) / 1000
        out.update(runner.run(lang, files[entry], sig, [{"id": t["id"], "args": t["args"]} for t in group], per_test_s=max(limit, 2),
                              files=others, stack_mb=stack, memory=memory))
    return out


HARD = ("compile", "load", "internal")   # a project that doesn't load or run proves nothing about any test


def hard_errors(where, results):
    """The first run failure that isn't a test's own, said once: a project that doesn't compile or load, or a harness fault."""
    bad = [r for r in results.values() if r.get("kind") in HARD]
    return [f"{where}: doesn't load or run ({bad[0]['kind']}): {bad[0]['error'].strip()[:300]}"] if bad else []


def failures(c, lang, results, tests, measured=False):
    """{test id: why} for every test that a run failed: an error in the test, a wrong answer, or a large test over its limit.
    measured: judge the time as measured, not scaled for a slower machine, as for a wrong version, which a slower machine only slows."""
    out = {}
    for t in tests:
        r = results[t["id"]]
        ms = r.get("rawMs", r.get("ms")) if measured else r.get("ms")
        if "error" in r:
            last = r["error"].strip().splitlines()[-1][:160] if r["error"].strip() else r.get("kind", "failed")
            out[t["id"]] = "ran out of time" if r.get("kind") == "timeout" else last
        elif "timeMs" in t and ms > time_limit(t, lang):
            out[t["id"]] = f"took {ms:.0f} ms, over its {time_limit(t, lang)} ms"
        elif not runner.matches(t["expected"], r["value"], c.b["compare"]):
            out[t["id"]] = "a wrong answer"
    return out


def stored_answer(value):
    """What --fill stores for a large test: the whole answer, or its fingerprint when it is long."""
    return runner.fingerprint(value, "exact") if len(runner.canonical(value)) > FINGERPRINT_OVER else value


def reference_problems(c, langs, fill=False):
    """Check 3, and --fill. The reference on every test in each language, then phase by phase with later methods taken out."""
    fails = []
    ok = lambda cond, msg: cond or fails.append(msg)
    compare, limit = c.b["compare"], c.b["limits"]["timeMs"]
    tests = c.built
    results = {lang: run(c, lang, c.reference[lang], c.signature(), tests) for lang in langs}
    for lang, got in results.items():
        for i, r in [(i, r) for i, r in got.items() if "error" in r][:3]:
            ok(False, f"solutions/{lang}: {i}: {r['error'][:400]}")
    if fails:
        return fails
    by_id = {t["id"]: t for t in tests}
    for lang, got in results.items():
        written = [got[t["id"]]["ms"] for t in tests if "timeMs" not in t]
        ok(sum(written) <= ONE_RUN_MS, f"solutions/{lang}: one run of every written test takes {sum(written):.0f} ms, more than {ONE_RUN_MS}")
        ok(max(written, default=0) <= limit / 4, f"solutions/{lang}: the slowest written test takes {max(written, default=0):.0f} ms, more than a quarter of the limit")
        for t in tests:
            if "timeMs" in t:
                ms = got[t["id"]]["ms"]
                if ms * 3 >= time_limit(t, lang):  # a busy machine may be the cause: the reference alone gets one more run of this test
                    again = run(c, lang, c.reference[lang], c.signature(), [t]).get(t["id"], {})
                    ms = min(ms, again.get("ms", ms))
                if MACHINE_CHECKS:
                    ok(ms * 3 < time_limit(t, lang), f"solutions/{lang}: {t['id']} takes {ms:.0f} ms, not under a third of its {time_limit(t, lang)} ms")
        # The app runs a phase's tests in one process and stops it past its memory: the C++ Leaderboard's reference needed
        # 1 GB for its large tests (a deque per player) before this was checked, so no C++ answer could pass (23 Nov).
        large = [t for t in tests if "timeMs" in t]
        if large:
            memory = {}
            run(c, lang, c.reference[lang], c.signature(), large, memory=memory)
            allowed = runner.APP_MEMORY_MB[lang]
            ok(memory.get("mb", 0) < allowed * MEMORY_SHARE,
               f"solutions/{lang}: the large tests in one run take {memory.get('mb', 0)} MB, not under {MEMORY_SHARE:.0%} of the {allowed} MB the app allows")
        if lang != "python":
            for i, r in got.items():
                ok(runner.matches(results["python"][i]["value"], r["value"], compare),
                   f"{lang} and python disagree on {i}: {runner.canonical(r['value'])[:200]} and {runner.canonical(results['python'][i]['value'])[:200]}")
    if fails:
        return fails
    reference = results["python"]
    if fill:
        for p, parts in c.tests.items():
            for label, part in zip(("examples", "hidden"), parts):
                if any(t["expected"] is None for t in part):
                    for t in part:
                        if t["expected"] is None:
                            value = reference[t["id"]]["value"]
                            t["expected"] = stored_answer(value) if is_large(t) else value
                            by_id[t["id"]]["expected"] = t["expected"]
                    (c.dir / "tests" / p / f"{label}.json").write_text(lld.jdump(part))
                    print(f"     filled tests/{p}/{label}.json from the python reference")
        fails.extend(test_problems(c))
        if fails:
            return fails
    for t in tests:
        got = reference[t["id"]]["value"]
        if t["expected"] is None:
            ok(False, f"test {t['id']}: no expected value (run with --fill)")
        else:
            ok(runner.matches(t["expected"], got, compare), f"test {t['id']}: expected {runner.canonical(runner.unpack(t['expected']))[:200]}, got {runner.canonical(got)[:200]}")
    if fails:
        return fails
    # Phase by phase: a candidate's class has only the methods of the phases open so far.
    for k in range(1, len(c.test_phases)):
        through = c.phases[:c.position[c.test_phases[k - 1]] + 1]
        subset = [t for t in tests if t["phase"] in through]
        for lang in langs:
            got = run(c, lang, c.reference[lang], c.signature(through), subset)
            for t in subset:
                if "error" in got[t["id"]]:
                    ok(False, f"solutions/{lang} through phase {through[-1]}: {t['id']}: {got[t['id']]['error'][:300]}")
                    break
                ok(runner.matches(results[lang][t["id"]]["value"], got[t["id"]]["value"], compare), f"solutions/{lang} through phase {through[-1]}: {t['id']} gives a different result")
    return fails


def caught_by(w, lang):
    """The tests that catch a wrong version in this language: one list for every language, or one per language."""
    return w["caughtBy"] if isinstance(w["caughtBy"], list) else w["caughtBy"].get(lang, [])


def fix_phase_tests(c):
    return [t for t in c.built if t["phase"] in c.through_fix]


def start_problems(c, langs):
    """Check 1: the starting project fails exactly the tests its bugs name, through the last fix phase."""
    fails = []
    tests, sig = fix_phase_tests(c), c.signature(c.through_fix)
    named = {i: bug["id"] for bug in c.b["bugs"] for i in bug["tests"]}
    for lang in langs:
        results = run(c, lang, c.start[lang], sig, tests)
        if hard_errors(f"start/{lang}", results):
            fails += hard_errors(f"start/{lang}", results)
            continue
        failed = failures(c, lang, results, tests)
        for i in sorted(set(named) - set(failed)):
            fails.append(f"start/{lang}: {i} passes, but bug {named[i]} should break it")
        for i in sorted(set(failed) - set(named)):
            fails.append(f"start/{lang}: {i} fails ({failed[i]}), and no bug names it")
    return fails


def fix_problems(c, langs):
    """Check 2: each bug's patch turns its own tests green and no others; all the patches together pass every fix phase test."""
    fails = []
    tests, sig = fix_phase_tests(c), c.signature(c.through_fix)
    named = {i for bug in c.b["bugs"] for i in bug["tests"]}
    for lang in langs:
        entry = c.start[lang][0]
        for bug in c.b["bugs"]:
            results = run(c, lang, (entry, c.patched[(bug["id"], lang)]), sig, tests)
            where = f"fixes/{bug['id']}/{lang}.patch"
            if hard_errors(where, results):
                fails += hard_errors(where, results)
                continue
            failed = failures(c, lang, results, tests)
            own = set(bug["tests"])
            fails += [f"{where}: {i} still fails ({failed[i]})" for i in sorted(own & set(failed))]
            fails += [f"{where}: {i} fails after the fix ({failed[i]}), and it passed before" for i in sorted(set(failed) - named)]
            fails += [f"{where}: {i} passes after this fix, but another bug names it" for i in sorted(named - own - set(failed))]
        failed = failures(c, lang, run(c, lang, (entry, c.patched[(None, lang)]), sig, tests), tests)
        fails += [f"fixes/ {lang}: with every patch applied, {i} still fails ({failed[i]})" for i in sorted(failed)]
    return fails


def wrong_problems(c, langs):
    """Check 4: each wrong version loads and runs, and fails or runs out of time on every test it names for each language; the last
    phase catches one of them. A wrong version that doesn't compile or load catches nothing."""
    fails = []
    last = c.test_phases[-1]
    by_id = {t["id"]: t for t in c.built}
    for w in c.b["wrong"]:
        for lang in langs:
            named = caught_by(w, lang)
            tests = [by_id[i] for i in named]
            results = run(c, lang, c.wrong[w["id"]][lang], c.signature(), tests)
            if hard_errors(f"wrong/{w['id']}/{lang}", results):
                fails += hard_errors(f"wrong/{w['id']}/{lang}", results)
                continue
            failed = failures(c, lang, results, tests, measured=True)
            fails += [f"wrong/{w['id']}/{lang}: passes {i}, which caughtBy names" for i in named
                      if i not in failed and (MACHINE_CHECKS or "timeMs" not in by_id[i])]
    if not any(c.phase_of[i] == last for w in c.b["wrong"] for lang in c.start for i in caught_by(w, lang)):
        fails.append(f"no wrong version is caught by a test of the last phase, {last}: the last phase must bite")
    return fails


def check(q_dir, schemas=None, registry=None, taxonomy=None, fill=False, langs=None):
    """The failures of one folder. An empty list means it passes. `langs` narrows the runs (the unit tests use Python alone)."""
    if schemas is None:
        schemas, registry = load_schemas()
    taxonomy = taxonomy or yaml.safe_load((ROOT / "catalog/taxonomy.yaml").read_text())
    try:
        c = Question(q_dir)
    except (OSError, yaml.YAMLError) as e:
        return [f"cannot read: {e}"]
    try:
        fails = static_problems(c, schemas, registry, taxonomy)
    except (OSError, ValueError) as e:  # a file the schema can't see is missing or unreadable
        return [f"cannot read: {e}"]
    if fails:
        return fails
    langs = [lang for lang in (langs or LANGUAGES) if lang in c.start]
    for step in (lambda: reference_problems(c, langs, fill), lambda: start_problems(c, langs), lambda: fix_problems(c, langs), lambda: wrong_problems(c, langs)):
        fails = step()
        if fails:
            return fails
    return []


def main():
    schemas, registry = load_schemas()
    taxonomy = yaml.safe_load((CAT / "taxonomy.yaml").read_text())
    want = [a for a in sys.argv[1:] if not a.startswith("--")]
    # App tasks are apps.py's; one named here is checked through it, so a list of ids from the folder works.
    dirs = [d for d in question_dirs(apps=bool(want)) if not want or d.name in want]
    missing = sorted(set(want) - {d.name for d in dirs})
    if missing:
        sys.exit(f"no Codebase question with the id {', '.join(missing)}")
    import apps  # it imports this file
    failing = 0
    for d in dirs:
        fails = apps.check(d, schemas, registry, taxonomy) if apps.is_app_task(d) else check(d, schemas, registry, taxonomy, fill=FILL)
        print(f"{'FAIL' if fails else 'ok  '} codebase/{d.name}")
        for f in fails:
            print(f"     - {f}")
        failing += bool(fails)
    print(f"\ncodebase: {len(dirs)} questions, {failing} failing")
    if not MACHINE_CHECKS:
        print("codebase: the large tests' timing and the wrong versions they catch were left to a maintainer's Mac (OPENGRIND_NO_MACHINE_CHECKS)")
    sys.exit(1 if failing else 0)


if __name__ == "__main__":
    main()
