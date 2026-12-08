"""Checks apps and the Codebase questions that are tasks on them (app tasks), and builds an app task's page.

    python apps.py [app-or-question-id ...] [--catalog=DIR]

An app is catalog/apps/<app>/: app.yaml and one folder per framework (spring-boot, django, express), each the complete, correct app
with its README.md. An app task is a Codebase question whose question.yaml names the app: start/<stack>.patch turns the app into
the task's start, fixes/<bug>/<stack>.patch fixes one bug in that start, and tests/<stack>/visible/ and tests/<stack>/hidden/ hold
the framework's own test files at their paths in the project. docs/catalog-format.md says why.

The static checks need PyYAML, jsonschema, `patch` and `diff3`: the schemas, every patch applying exactly in every framework, the
test ids the phases and bugs name existing in the test files, the frameworks agreeing on their test ids, held-back words kept out
of what the candidate reads, the project rules for apps, and no outside site. The run checks need apps_run.run (the framework
runner) and are skipped, with a line saying so, while it can't be imported (jobs/verify/apps_run.py):

  1. the start fails exactly the tests its bugs name, outside the build phases, and a test of each build phase (check 4);
  2. each bug's patch turns its own tests green and no others, and all of them together pass every fix test;
  3. the reference (the app) passes every test, and the runner reports the same tests the files have;
  6. the app with each decoy fixed still passes every test, so no test leans on a decoy.

`jobs/build/build.py` imports this file for `page`, so what is checked is what is built.
"""
import json, re, shutil, sys, tempfile
from pathlib import Path

import jsonschema, yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import codebase as cb  # noqa: E402
import runner  # noqa: E402
import system_design as sd  # noqa: E402

ROOT = HERE.parents[1]
CAT = sd.CAT

# The frameworks, from formats/stacks.json: the name the start sheet shows and the language the room's editor and the assistant
# treat the code as.
STACKS = {s["id"]: {"title": s["name"], "language": s["language"]} for s in json.loads((ROOT / "formats/stacks.json").read_text())["stacks"]}
ENTRY = "README.md"                        # the file the room opens first: the API contract, as the real round's README is
FOLDER = {"question.yaml", "statement.md", "codebase.yaml", "start", "fixes", "tests"}
APP_FOLDER = {"app.yaml", "decoys"}

# The project rules for apps, the Python twin of BuildProject's (Rules.app). An app has packages 7 folders deep and 50-odd files,
# and files that are not code: its README, settings, seed data.
MAX_FILES, MAX_FILE_BYTES, MAX_PROJECT_BYTES, MAX_DEPTH = 150, 256 * 1024, 2 * 1024 * 1024, 12
SOURCE = {"python": (".py",), "java": (".java",), "javascript": (".js", ".mjs", ".cjs")}
DATA = (".md", ".properties", ".yml", ".yaml", ".json", ".sql", ".txt", ".html", ".xml", ".csv", ".cfg", ".toml", ".ini")
TEST_SUFFIX = {"spring-boot": ".java", "django": ".py", "express": ".js"}

# Code is full of `logger.info` and `req.app`, which read like web addresses to the prose check; in code only a real address counts.
_CODE_ADDRESS = re.compile(r"https?://|\bwww\.", re.I)


# --------------------------------------------------------------------------------------------- reading

def is_app_task(q_dir):
    """Whether a Codebase question folder is an app task: its question.yaml names an app."""
    try:
        q = yaml.safe_load((Path(q_dir) / "question.yaml").read_text())
    except (OSError, yaml.YAMLError):
        return False
    return isinstance(q, dict) and "app" in q


def catalog_of(q_dir):
    """The catalog folder a question folder sits in: catalog/questions/codebase/<id> -> catalog."""
    return Path(q_dir).resolve().parents[2]


def app_dirs(cat=None):
    folder = Path(cat or CAT) / "apps"
    return sorted(p for p in folder.iterdir() if p.is_dir() and (p / "app.yaml").exists()) if folder.is_dir() else []


def task_dirs(cat=None):
    return [d for d in cb.question_dirs(cat, apps=True) if is_app_task(d)]


def tree(folder):
    """{relative path: text} of every file under `folder`, sorted, without dotfiles and caches."""
    folder = Path(folder)
    if not folder.is_dir():
        return {}
    return {str(f.relative_to(folder)): f.read_text() for f in sorted(folder.rglob("*"))
            if f.is_file() and "__pycache__" not in f.parts and not any(p.startswith(".") for p in f.relative_to(folder).parts)}


def test_id(name):
    """A test's id from its name in any framework, so the three agree: createsANote, test_creates_a_note and 'creates a note' are
    all creates-a-note. Words split at anything not a letter or digit, at a lower-case letter before a capital, before the last
    capital of a run followed by a lower-case letter, and between letters and digits."""
    name = re.sub(r"^test_", "", name)
    name = re.sub(r"([a-z])([A-Z])", r"\1 \2", name)
    name = re.sub(r"([A-Z])([A-Z][a-z])", r"\1 \2", name)
    name = re.sub(r"([A-Za-z])([0-9])|([0-9])([A-Za-z])", lambda m: " ".join(filter(None, m.groups())), name)
    return "-".join(w.lower() for w in re.split(r"[^A-Za-z0-9]+", name) if w)


_JAVA_TEST = re.compile(r"@Test\b(?:\s*@\w+(?:\([^)]*\))?)*\s*(?:public\s+|protected\s+|private\s+)?void\s+(\w+)\s*\(")
_PYTHON_TEST = re.compile(r"^\s+def\s+(test_\w+)\s*\(\s*self\b", re.M)
_JS_TEST = re.compile(r"""\b(?:test|it)(?:\.only|\.skip)?\s*\(\s*(['"])((?:\\.|(?!\1).)*)\1""")


def test_names(stack, text):
    """The names of the tests a framework test file declares, in order: JUnit's @Test methods, Django's test_ methods,
    the node test runner's test() and it() titles. A file with none is a helper."""
    language = STACKS[stack]["language"]
    if language == "java":
        return _JAVA_TEST.findall(re.sub(r"//[^\n]*|/\*.*?\*/", " ", text, flags=re.S))
    if language == "python":
        return _PYTHON_TEST.findall(text)
    return [m.group(2) for m in _JS_TEST.finditer(re.sub(r"//[^\n]*|/\*.*?\*/", " ", text, flags=re.S))]


def project_problem(language, files, entry=ENTRY):
    """The first thing wrong with an app project ({relative path: text}), in plain words, or None. The Python twin of
    BuildProject.problem() under the app rules: more files, a larger size and deeper folders than a small project's, Java in
    packages, Python files that needn't be importable (a Django migration), and the app's data files beside its code."""
    if len(files) > MAX_FILES:
        return f"a project has at most {MAX_FILES} files"
    if entry not in files:
        return f"the entry file {entry} is missing"
    folded, total = {}, 0
    for path, text in sorted(files.items()):
        segments = path.split("/")
        if path.startswith("/"):
            return f"{path}: a path is relative to the project, so it can't start with /"
        if "." in segments or ".." in segments:
            return f"{path}: a path can't use . or .. folders"
        if len(segments) > MAX_DEPTH:
            return f"{path}: more than {MAX_DEPTH} levels of folders and file"
        if not all(runner._SEGMENT.match(s) for s in segments):
            return f"{path}: a name is letters, digits, _ . and -, and starts with a letter, digit or _"
        if not path.endswith(SOURCE[language] + DATA):
            return f"{path}: not a {language} file or one of an app's data files"
        if "\0" in text:
            return f"{path}: holds a NUL character"
        size = len(text.encode("utf-8"))
        if size > MAX_FILE_BYTES:
            return f"{path}: larger than {MAX_FILE_BYTES // 1024} KB"
        total += size
        folded[path.casefold()] = path
    if total > MAX_PROJECT_BYTES:
        return f"a project is at most {MAX_PROJECT_BYTES // (1024 * 1024)} MB"
    if len(folded) != len(files):
        return "two files differ only in capital letters"
    spelled = {}
    for path in sorted(files):
        parts = path.split("/")
        for i in range(1, len(parts)):
            folder = "/".join(parts[:i])
            if spelled.setdefault(folder.casefold(), folder) != folder:
                return f"{path}: the folder {spelled[folder.casefold()]} already exists with other capitals"
    for key, path in sorted(folded.items()):
        parts = key.split("/")
        clash = next(("/".join(parts[:i]) for i in range(1, len(parts)) if "/".join(parts[:i]) in folded), None)
        if clash:
            return f"{path}: {folded[clash]} is a file, so it cannot also be a folder"
        first = parts[0]
        if first in runner._RESERVED_NAMES or first.startswith(runner._RESERVED_STARTS) or first in runner._RESERVED_BY_LANGUAGE[language]:
            return f"{path}: the name {first} is used by the runner"
        if language == "python" and (first[:-3] if len(parts) == 1 else first) in runner._STDLIB:
            return f"{path}: would replace the standard library module of that name"
    return None


def code_problems(where, text):
    """An outside site in code, a patch or a test file: a web address or an extra name, never a dotted name that reads like one."""
    m = _CODE_ADDRESS.search(text)
    if m:
        return [f"{where}: mentions or links an outside site ({m.group(0)})"]
    probe = sd._Outside()
    if sd._EXTRA_NAMES:
        hit = probe.search(re.sub(r"[A-Za-z0-9_-]+(?:\.[A-Za-z0-9_-]+)+", " ", text))
        if hit:
            return [f"{where}: mentions an outside site ({hit.group(0)})"]
    return []


class App:
    """One app folder, read once."""

    def __init__(self, app_dir):
        self.dir = Path(app_dir)
        self.y = yaml.safe_load((self.dir / "app.yaml").read_text())
        self.files = {stack: tree(self.dir / stack) for stack in STACKS if (self.dir / stack).is_dir()}
        decoys = self.dir / "decoys"
        self.decoy_patches = {d.name: {p.stem: p.read_text() for p in sorted(d.glob("*.patch"))} for d in sorted(decoys.iterdir()) if d.is_dir()} if decoys.is_dir() else {}

    def page(self):
        return {"id": self.y["id"], "title": self.y["title"], "summary": self.y["summary"]}


class Task:
    """One app task's folder, read once: what the checks and the build share."""

    def __init__(self, q_dir):
        self.dir = Path(q_dir)
        self.q = yaml.safe_load((self.dir / "question.yaml").read_text())
        self.b = yaml.safe_load((self.dir / "codebase.yaml").read_text())
        statement = self.dir / "statement.md"
        self.statement = statement.read_text() if statement.exists() else None

    def read(self):
        """After the schemas pass: the app, the patched starts, the test files and their ids. Raises ValueError on a patch that
        doesn't apply, naming it."""
        self.stacks = list(self.q["stacks"])
        app_dir = catalog_of(self.dir) / "apps" / self.q["app"]
        self.app = App(app_dir)
        self.phases = [p["id"] for p in self.b["phases"]]
        self.kind = {p["id"]: cb.kind_of(p) for p in self.b["phases"]}
        self.phase_of = {t: p["id"] for p in self.b["phases"] for t in p["tests"]}
        fix_phases = [p for p in self.phases if self.kind[p] == "fix"]
        self.bug_phase = {bug["id"]: bug.get("phase", fix_phases[0] if fix_phases else None) for bug in self.b["bugs"]}
        self.start_patch = {s: (self.dir / "start" / f"{s}.patch").read_text() for s in self.stacks if (self.dir / "start" / f"{s}.patch").exists()}
        self.visible = {s: tree(self.dir / "tests" / s / "visible") for s in self.stacks}
        self.hidden = {s: tree(self.dir / "tests" / s / "hidden") for s in self.stacks}
        self.patches = {bug["id"]: {s: (self.dir / "fixes" / bug["id"] / f"{s}.patch").read_text()
                                    for s in self.stacks if (self.dir / "fixes" / bug["id"] / f"{s}.patch").exists()} for bug in self.b["bugs"]}
        # {stack: {test id: (visible or hidden, path)}}, and the ids a file declares twice
        self.tests, self.twice = {}, []
        for s in self.stacks:
            found = {}
            for where, files in (("visible", self.visible[s]), ("hidden", self.hidden[s])):
                for path, text in files.items():
                    if not path.endswith(TEST_SUFFIX[s]):
                        continue
                    for name in test_names(s, text):
                        tid = test_id(name)
                        if tid in found:
                            self.twice.append(f"tests/{s}: two tests are {tid} ({found[tid][1]} and {path})")
                        found[tid] = (where, path)
            self.tests[s] = found

    def start(self, stack):
        """The app with the start patch applied, without the test files."""
        return cb.apply_patch(self.app.files[stack], self.start_patch[stack])

    def visible_ids(self):
        first = self.stacks[0]
        return [t for p in self.b["phases"] for t in p["tests"] if self.tests[first].get(t, ("",))[0] == "visible"]


# --------------------------------------------------------------------------------------------- checks without running

def _schema_errors(fails, registry, where, doc, ref):
    validator = jsonschema.Draft202012Validator({"$ref": ref}, registry=registry)
    for e in sorted(validator.iter_errors(doc), key=lambda e: list(e.path))[:6]:
        while e.context:
            e = max(e.context, key=lambda x: len(list(x.absolute_path)))
        fails.append(f"{where} {'.'.join(map(str, e.absolute_path))}: {cb.qf.schema_message(e, 140)}")


def app_problems(app_dir, schemas=None, registry=None):
    """Everything wrong with an app folder that is found without running it."""
    if registry is None:
        schemas, registry = cb.load_schemas()
    fails = []
    ok = lambda cond, msg: cond or fails.append(msg)
    try:
        a = App(app_dir)
    except (OSError, yaml.YAMLError) as e:
        return [f"cannot read: {e}"]
    _schema_errors(fails, registry, "app.yaml", a.y, "app.schema.json")
    if fails:
        return fails
    ok(a.y["id"] == a.dir.name, f"app.yaml id {a.y['id']} is not the folder's name {a.dir.name}")
    for extra in sorted({p.name for p in a.dir.iterdir() if not p.name.startswith(".")} - APP_FOLDER - set(a.y["stacks"])):
        ok(False, f"{extra}: not a framework of app.yaml's stacks, and nothing else reads it")
    for stack in a.y["stacks"]:
        files = a.files.get(stack, {})
        if not ok(files, f"{stack}/ is missing: every framework in stacks is a folder with the whole app"):
            continue
        problem = project_problem(STACKS[stack]["language"], files)
        ok(problem is None, f"{stack}: {problem}")
        for path, text in files.items():
            fails.extend(cb.text_problems(f"{stack}/{path}", text) if path.endswith(".md") else code_problems(f"{stack}/{path}", text))
    for where, text in sd.strings(a.y):
        fails.extend(cb.text_problems(f"app.yaml {where}", text))
    decoys = {d["id"] for d in a.y.get("decoys", [])}
    for d, by_stack in a.decoy_patches.items():
        if not ok(d in decoys, f"decoys/{d} is no decoy of app.yaml"):
            continue
        ok(set(by_stack) == set(a.y["stacks"]), f"decoys/{d}: a decoy's fix is <stack>.patch for every framework, not {sorted(by_stack)}")
        for stack, patch in by_stack.items():
            if stack not in a.files:
                continue
            fails.extend(code_problems(f"decoys/{d}/{stack}.patch", patch))
            try:
                cb.apply_patch(a.files[stack], patch)
            except ValueError as e:
                ok(False, f"decoys/{d}/{stack}.patch: {e} (it applies exactly to {stack}/)")
    return fails


def static_problems(t, schemas, registry, taxonomy):
    """Everything about an app task that is checked without running code. Leaves t read on success."""
    fails = []
    ok = lambda cond, msg: cond or fails.append(msg)
    _schema_errors(fails, registry, "question.yaml", t.q, "codebase-question.schema.json")
    _schema_errors(fails, registry, "codebase.yaml", t.b, "codebase.schema.json")
    if fails:
        return fails
    ok("signature" not in t.b, "codebase.yaml: an app task has no thin class (signature); its tests are the framework's own")
    fails.extend(cb.question_problems(t.q, t.dir.name, taxonomy))
    ok(t.statement is not None and t.statement.strip(), "statement.md is missing or empty: the brief, as the room shows it")
    for extra in sorted({p.name for p in t.dir.iterdir() if not p.name.startswith(".")} - FOLDER):
        ok(False, f"{extra}: nothing reads this file in an app task")
    app_dir = catalog_of(t.dir) / "apps" / t.q["app"]
    if not ok((app_dir / "app.yaml").exists(), f"app {t.q['app']}: there is no catalog/apps/{t.q['app']}/app.yaml"):
        return fails
    app_stacks = yaml.safe_load((app_dir / "app.yaml").read_text()).get("stacks", [])
    for s in t.q["stacks"]:
        ok(s in app_stacks, f"stacks: the app {t.q['app']} doesn't come in {s}")
    phases = [p["id"] for p in t.b["phases"]]
    ok(cb.lld.unique(phases), "codebase.yaml: phase ids are unique")
    kinds = {p["id"]: cb.kind_of(p) for p in t.b["phases"]}
    fix_phases = [p for p, k in kinds.items() if k == "fix"]
    for bug in t.b["bugs"]:
        phase = bug.get("phase", fix_phases[0] if fix_phases else None)
        ok(phase in fix_phases, f"bug {bug['id']}: its phase {phase} is not a fix phase")
    ok(cb.lld.unique([b["id"] for b in t.b["bugs"]]), "codebase.yaml: bug ids are unique")
    for fmt, minutes in _minutes(t.b).items():
        ok(minutes <= cb.LENGTH, f"phases: {fmt}'s minutes add up to {minutes}, over the {cb.LENGTH} of the round")
    if fails:
        return fails
    for s in t.q["stacks"]:
        ok((t.dir / "start" / f"{s}.patch").exists(), f"start/{s}.patch is missing: it turns the app into the task's start")
        ok(any((t.dir / "tests" / s / "visible").rglob("*" + TEST_SUFFIX[s])), f"tests/{s}/visible/ has no test file: the candidate's read-only tests")
    listed = lambda d: sorted(p.name for p in d.iterdir() if not p.name.startswith(".")) if d.is_dir() else []
    for f in sorted(set(listed(t.dir / "start")) - {f"{s}.patch" for s in t.q["stacks"]}):
        ok(False, f"start/{f}: the start is <stack>.patch for a framework of stacks")
    for f in sorted(set(listed(t.dir / "tests")) - set(t.q["stacks"])):
        ok(False, f"tests/{f}: not a framework of stacks")
    for s in t.q["stacks"]:
        for f in sorted(set(listed(t.dir / "tests" / s)) - {"visible", "hidden"}):
            ok(False, f"tests/{s}/{f}: a framework's tests are visible/ and hidden/")
    for f in sorted(set(listed(t.dir / "fixes")) - {b["id"] for b in t.b["bugs"]}):
        ok(False, f"fixes/{f} is no bug's fix")
    if fails:
        return fails
    try:
        t.read()
    except (OSError, yaml.YAMLError) as e:
        return fails + [f"cannot read: {e}"]
    fails.extend(t.twice)
    fails.extend(_test_problems(t))
    fails.extend(_project_problems(t))
    fails.extend(_held_back_problems(t))
    fails.extend(cb.text_problems("statement.md", t.statement))
    for where, text in sd.strings(t.b):
        fails.extend(cb.text_problems(f"codebase.yaml {where}", text))
    for where, text in sd.strings(t.q):
        fails.extend(cb.text_problems(f"question.yaml {where}", text))
    return fails


def _minutes(b):
    out = {}
    for p in b["phases"]:
        for fmt, m in (p.get("minutes") or {}).items():
            out[fmt] = out.get(fmt, 0) + m
    return out


def _test_problems(t):
    """The test ids: the frameworks agree, every test is in one phase, every phase's and bug's test exists, a bug's tests are in
    its phase, and a test is named by one bug only."""
    out = []
    ok = lambda cond, msg: cond or out.append(msg)
    first = t.stacks[0]
    for s in t.stacks[1:]:
        mine, theirs = set(t.tests[first]), set(t.tests[s])
        ok(mine == theirs, f"tests/{s} and tests/{first} have different tests: only in {s}: {sorted(theirs - mine)[:6]}, only in {first}: {sorted(mine - theirs)[:6]}")
        moved = sorted(x for x in mine & theirs if t.tests[first][x][0] != t.tests[s][x][0])
        ok(not moved, f"tests/{s}: {moved[:6]} are visible in one framework and hidden in the other")
    ids = set(t.tests[first])
    named = [x for p in t.b["phases"] for x in p["tests"]]
    ok(cb.lld.unique(named), f"codebase.yaml: a test is in two phases: {sorted({x for x in named if named.count(x) > 1})}")
    ok(not (set(named) - ids), f"codebase.yaml: the phases name tests no file has: {sorted(set(named) - ids)[:8]}")
    ok(not (ids - set(named)), f"codebase.yaml: tests in no phase: {sorted(ids - set(named))[:8]} (every test is in one phase)")
    for p in t.b["phases"]:
        ok(any(t.tests[first].get(x, ("",))[0] == "visible" for x in p["tests"]), f"phase {p['id']}: no visible test; a run of the visible tests is what opens the next phase")
    seen = {}
    for bug in t.b["bugs"]:
        for x in bug["tests"]:
            ok(x in ids, f"bug {bug['id']}: no test file has the test {x}")
            ok(x not in seen, f"bug {bug['id']}: the test {x} is also bug {seen.get(x)}'s; a test is named by one bug, so its fix turns it green alone")
            seen.setdefault(x, bug["id"])
            ok(x not in t.phase_of or t.phase_of[x] == t.bug_phase[bug["id"]], f"bug {bug['id']}: the test {x} is in phase {t.phase_of.get(x)}, not the bug's phase {t.bug_phase[bug['id']]}")
    return out


def _project_problems(t):
    """Every patch applies exactly, the patches merge, and every project the room or a check makes obeys the app rules. Leaves
    t.started ({stack: files}), t.fixed ({(bug, stack): files}) and t.all_fixed ({stack: files}) for the run checks."""
    out = []
    ok = lambda cond, msg: cond or out.append(msg)
    t.started, t.fixed, t.all_fixed = {}, {}, {}
    for s in t.stacks:
        if not ok(s in t.app.files, f"stacks: the app has no {s}/ folder"):
            continue
        language = STACKS[s]["language"]
        tests_of = {**t.visible[s], **t.hidden[s]}
        for path in sorted(set(tests_of) & set(t.app.files[s])):
            ok(False, f"tests/{s}/{path}: the app has a file there; a test file is new to the project")
        clash = sorted(set(t.visible[s]) & set(t.hidden[s]))
        ok(not clash, f"tests/{s}: {clash[:4]} are both visible and hidden")
        out.extend(code_problems(f"start/{s}.patch", t.start_patch[s]))
        for where, files in (("visible", t.visible[s]), ("hidden", t.hidden[s])):
            for path, text in files.items():
                out.extend(code_problems(f"tests/{s}/{where}/{path}", text))
        try:
            start = t.start(s)
        except ValueError as e:
            ok(False, f"start/{s}.patch: {e} (it applies exactly to catalog/apps/{t.q['app']}/{s}/)")
            continue
        t.started[s] = start
        problem = project_problem(language, {**start, **t.visible[s]})
        ok(problem is None, f"start/{s}: the start with its visible tests: {problem}")
        problem = project_problem(language, {**t.app.files[s], **tests_of})
        ok(problem is None, f"{s}: the reference with every test file: {problem}")
        every = start
        for bug, by_stack in t.patches.items():
            if not ok(s in by_stack, f"bug {bug} has no {s} fix: fixes/{bug}/{s}.patch"):
                continue
            out.extend(code_problems(f"fixes/{bug}/{s}.patch", by_stack[s]))
            try:
                fixed = cb.apply_patch(start, by_stack[s])
            except ValueError as e:
                ok(False, f"fixes/{bug}/{s}.patch: {e} (a fix applies exactly to the start)")
                continue
            t.fixed[(bug, s)] = fixed
            try:
                every = cb.merged(every, start, fixed)
            except ValueError as e:
                ok(False, f"fixes/{bug}/{s}.patch: it can't be made with the patches before it: {e}")
        t.all_fixed[s] = every
        for bug in t.patches:
            for extra in sorted(set(p.stem for p in (t.dir / "fixes" / bug).glob("*")) - set(t.stacks)):
                ok(False, f"fixes/{bug}/{extra}: a fix is <stack>.patch for a framework of stacks")
    return sorted(set(out), key=out.index)


def _held_back_problems(t):
    """No bug's held-back words in what the candidate reads before finding it: the statement, the summary, the briefs, the visible
    tests' ids, and the comments of the start and of the visible test files."""
    out = []
    shown = [("statement.md", t.statement or ""), ("summary", t.q["summary"])]
    shown += [(f"phase {p['id']} brief", p["brief"]) for p in t.b["phases"]]
    shown += [(f"visible test {x}", x.replace("-", " ")) for x in t.visible_ids()]
    for s in t.stacks:
        for path, text in {**t.started.get(s, {}), **t.visible[s]}.items():
            if path.endswith(SOURCE[STACKS[s]["language"]]):
                shown.append((f"a comment of {s}/{path}", cb.comments_of(path, text)))
            elif path.endswith(".md"):
                shown.append((f"{s}/{path}", text))
    for bug in t.b["bugs"]:
        for where, text in shown:
            for word in cb.held_back_in(text, bug["neverReveal"]):
                out.append(f"bug {bug['id']}: neverReveal {word!r} is in {where}, which the candidate reads before finding it")
    return out


# --------------------------------------------------------------------------------------------- running

def framework_runner():
    """apps_run, the framework runner, or None while it isn't there: then the run checks are skipped."""
    try:
        import apps_run  # noqa: F401
    except ImportError:
        return None
    return apps_run


def run(apps_run, stack, files, test_files):
    """{test id: passed} of one project with these test files written in, through apps_run.run(stack, project_dir, test_files),
    which returns the app's report: compiled, compileErrors, tests ({id, passed, ...}), outcome and message. JUnit and Django
    name a test Class.method, the node runner by its title; either way its id is test_id of the name. A project that doesn't
    build or doesn't finish passes nothing and is returned as {"": what went wrong}."""
    work = Path(tempfile.mkdtemp(prefix="opengrind-app-"))
    try:
        for path, text in {**files, **test_files}.items():
            (work / path).parent.mkdir(parents=True, exist_ok=True)
            (work / path).write_text(text)
        report = apps_run.run(stack, str(work), sorted(p for p in test_files if p.endswith(TEST_SUFFIX[stack])))
        if isinstance(report, dict):
            if report.get("outcome", "finished") != "finished" or report.get("compiled") is False:
                errors = "; ".join(f"{e.get('file')}:{e.get('line')} {e.get('message', '')[:200]}" for e in report.get("compileErrors") or [])
                return {"": report.get("message") or errors or report.get("outcome", "it didn't run")}
            reports = report.get("tests", [])
        else:
            reports = report
        named = lambda name: name if STACKS[stack]["language"] == "javascript" else name.rsplit(".", 1)[-1]
        return {test_id(named(r.get("id") or r["test"])): bool(r["passed"]) for r in reports}
    finally:
        shutil.rmtree(work, ignore_errors=True)


def run_problems(t, apps_run, stacks=None):
    """Checks 1, 2, 3 and 6 in each framework, after the static checks pass."""
    out = []
    ok = lambda cond, msg: cond or out.append(msg)
    build_tests = {x for p in t.b["phases"] if cb.kind_of(p) == "build" for x in p["tests"]}
    bug_tests = {bug["id"]: set(bug["tests"]) for bug in t.b["bugs"]}
    for s in stacks or t.stacks:
        tests_of = {**t.visible[s], **t.hidden[s]}
        every = set(t.tests[s])

        def failing(where, files):
            got = run(apps_run, s, files, tests_of)
            if "" in got:
                ok(False, f"{s} {where}: it doesn't build or start: {got['']}")
                return None
            ok(set(got) == every, f"{s} {where}: the runner reports {sorted(set(got) ^ every)[:6]} differently from the test files")
            return {x for x, passed in got.items() if not passed}

        bad = failing("reference", t.app.files[s])
        if bad is None:
            continue
        ok(not bad, f"{s}: the reference (the app) fails {sorted(bad)[:6]} (check 3)")
        want = set().union(*bug_tests.values())
        bad = failing("start", t.started[s])
        if bad is None:
            continue
        # A build phase's test may pass at the start (an unknown note is not found before the endpoint exists too), but each
        # build phase has one that fails, and outside them the start fails exactly its bugs' tests.
        ok(bad - build_tests == want, f"{s}: the start fails {sorted(bad - build_tests)[:6]} outside the build phases, not exactly its bugs' tests {sorted(want)[:6]} (check 1)")
        for p in t.b["phases"]:
            if cb.kind_of(p) == "build":
                ok(bad & set(p["tests"]), f"{s}: the start passes every test of build phase {p['id']}; the feature is still there (check 4)")
        for bug, tests in bug_tests.items():
            got = failing(f"with {bug} fixed", t.fixed[(bug, s)])
            ok(got is None or got == bad - tests, f"{s}: fixing {bug} leaves {sorted(got or [])[:6]} failing, not {sorted(bad - tests)[:6]}: a fix turns its own tests green and no others (check 2)")
        got = failing("with every bug fixed", t.all_fixed[s])
        ok(got is None or got == build_tests & bad, f"{s}: with every bug fixed it fails {sorted(got or [])[:6]}, not only the build phases' tests (check 2)")
        for decoy, by_stack in t.app.decoy_patches.items():
            if s in by_stack:
                got = failing(f"with decoy {decoy} fixed", cb.apply_patch(t.app.files[s], by_stack[s]))
                ok(got is None or not got, f"{s}: with decoy {decoy} fixed the app fails {sorted(got or [])[:6]}: a test leans on a decoy (check 6)")
    return out


def check(q_dir, schemas=None, registry=None, taxonomy=None, apps_run=None, say=print):
    """The failures of one app task. An empty list means it passes. The run checks run when the framework runner is there;
    `apps_run` False skips them (the unit tests), and an object with run() stands in for it."""
    if schemas is None:
        schemas, registry = cb.load_schemas()
    taxonomy = taxonomy or yaml.safe_load((ROOT / "catalog/taxonomy.yaml").read_text())
    try:
        t = Task(q_dir)
    except (OSError, yaml.YAMLError) as e:
        return [f"cannot read: {e}"]
    try:
        fails = static_problems(t, schemas, registry, taxonomy)
    except (OSError, ValueError) as e:
        return [f"cannot read: {e}"]
    if fails:
        return fails
    apps_run = framework_runner() if apps_run is None else apps_run
    if not apps_run:
        say(f"     (run checks skipped for {t.dir.name}: the framework runner, jobs/verify/apps_run.py, is off or missing)")
        return []
    return run_problems(t, apps_run)


# --------------------------------------------------------------------------------------------- the page

def page(q_dir):
    """An app task's page and its listing; formats/page.schema.json says what each part is for. The start in each framework is the
    app with the start patch applied and the visible test files added, read-only. The hidden test files go under tests.hidden,
    which the Publisher serves as its own file, as it serves hidden tests; the bugs and the reference (the app) are held back."""
    t = Task(q_dir)
    t.read()
    first = t.stacks[0]
    q = {k: v for k, v in t.q.items() if k not in ("task", "technique")}
    phases = []
    for p in t.b["phases"]:
        phases.append({**{k: v for k, v in p.items() if k != "tests"}, "kind": cb.kind_of(p),
                       "tests": [x for x in p["tests"] if t.tests[first][x][0] == "visible"]})
    start = {}
    for s in t.stacks:
        files = {**t.start(s), **t.visible[s]}
        start[s] = {"language": STACKS[s]["language"], "title": STACKS[s]["title"], "entry": ENTRY,
                    "files": dict(sorted(files.items())), "readOnly": sorted(t.visible[s])}
    full = {
        **q,
        "domain": "codebase",
        "statement": t.statement,
        "topics": {"primary": f"{q['track']}/{q['topic']}"},
        "status": "verified",
        "formats": t.b["formats"],
        "app": t.app.page(),
        "codebase": {"phases": phases, "start": start, "explain": []},
        "tests": {
            "examples": [{"id": x, "phase": t.phase_of[x]} for x in t.visible_ids()],
            "hidden": {"tests": [{"id": x, "phase": t.phase_of[x]} for p in t.b["phases"] for x in p["tests"] if t.tests[first][x][0] == "hidden"],
                       "files": {s: dict(sorted(t.hidden[s].items())) for s in t.stacks}},
        },
        "heldBack": {
            "bugs": [{**bug, "phase": t.bug_phase[bug["id"]]} for bug in t.b["bugs"]],
            "explain": [],
            "reference": {"code": {}, "files": {s: dict(sorted(t.app.files[s].items())) for s in t.stacks}},
            "wrong": [],
        },
    }
    listing = {
        **{k: q.get(k) for k in ("id", "title", "summary", "track", "topic", "difficulty", "app", "stacks")},
        "formats": t.b["formats"],
        "hasSolution": False,
        "modes": ["practice"],
    }
    return full, listing


def main():
    cat = next((Path(a.split("=", 1)[1]) for a in sys.argv[1:] if a.startswith("--catalog=")), CAT)
    want = [a for a in sys.argv[1:] if not a.startswith("--")]
    schemas, registry = cb.load_schemas()
    taxonomy = yaml.safe_load((ROOT / "catalog/taxonomy.yaml").read_text())
    apps = [d for d in app_dirs(cat) if not want or d.name in want]
    tasks = [d for d in task_dirs(cat) if not want or d.name in want]
    missing = sorted(set(want) - {d.name for d in apps + tasks})
    if missing:
        sys.exit(f"no app or app task with the id {', '.join(missing)}")
    failing = 0
    for kind, d, fails in [("app", d, app_problems(d, schemas, registry)) for d in apps] + \
                          [("codebase", d, check(d, schemas, registry, taxonomy)) for d in tasks]:
        print(f"{'FAIL' if fails else 'ok  '} {kind}/{d.name}")
        for f in fails:
            print(f"     - {f}")
        failing += bool(fails)
    print(f"\napps: {len(apps)} apps, {len(tasks)} tasks, {failing} failing")
    sys.exit(1 if failing else 0)


if __name__ == "__main__":
    main()
