"""Checks Build questions: any folder of questions/system-design with a build.yaml.

    python lld_build.py [question-id ...] [--fill] [--catalog=DIR]

Needs PyYAML, jsonschema and a JDK. It checks the blueprint and the tests against their schemas and the rules a schema
can't state, then runs the reference design through the app's harnesses (runner.py): every language it has, on every test,
in one go and again stage by stage with the later methods taken out of the signature. Each language checks the others.
--fill writes expected values that are still null, from the Python reference and only after the others agree.

`jobs/build/build.py` imports this file for the same reading of the folder, so what is checked is what is published.
"""
import json, keyword, re, sys
from pathlib import Path

import jsonschema, yaml
from referencing import Registry, Resource

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import lld_chapter  # noqa: E402
import lld_story  # noqa: E402
import question_figures as qf  # noqa: E402
import runner  # noqa: E402
import story  # noqa: E402
import system_design as sd  # noqa: E402

CAT = sd.CAT
FILL = "--fill" in sys.argv

FORMATS = ("classic", "machine-coding", "implementation")
LENGTH = {"machine-coding": 120, "implementation": 60}  # minutes; a coding format's stages must fit
LANGUAGES = ("python", "java", "javascript", "cpp")  # the first two are required; the others are checked when a folder has them
REQUIRED_LANGUAGES = ("python", "java")
ONE_RUN_MS = 4000  # the app stops a whole run at 10 s, and Java's start-up and a slow Mac eat into that
MAX_TESTS, MAX_CALLS, MAX_EXPECTED = 60, 40, 2000
NOT_IN_A_FOLDER = ("solution.yaml",)  # two sources for one question
FOLDER = {"question.yaml", "statement.md", "build.yaml", "tests", "solutions", "chapter.html", "dossier.yaml", "figures.yaml"}
STORY_FOLDER = FOLDER | {"solution.md", *story.FILES.values()}   # written as a story; story.py refuses the old ones
RUBRIC = story.RUBRIC["lld"]
CLASS_LIKE = lld_story.CLASS_LIKE
JAVA_TYPE = re.compile(r"\b(?:class|interface|record|enum)\s+([A-Z]\w*)")
OLD_DESIGN = ("classes", "flows", "choices")  # the old text solution, which the chapter replaced
TOPICS = CAT / "topics/build-formats.yaml"

# Class names the harnesses or the languages already use.
TAKEN_CLASSES = {"Node", "ListNode", "TreeNode", "Solution", "PriorityQueue", "MinPriorityQueue", "MaxPriorityQueue", "OpenGrindHarness"}
# A method or parameter with one of these names can't be written in at least one of the four languages (or clashes with
# what every Java object has, or is a global a candidate would have to shadow).
_RESERVED_WORDS = set(keyword.kwlist) | set("""
    abstract alignas alignof and_eq arguments asm auto bitand bitor bool boolean break byte case catch char char16_t char32_t char8_t
    clone co_await co_return co_yield compl concept const const_cast consteval constexpr constinit constructor debugger decltype default
    delete do double dynamic_cast enum equals eval explicit export extends extern false final finalize float free friend function
    get_class getClass goto hash_code hashCode implements inline instanceof int interface let long mutable namespace native new noexcept
    not_eq notify notifyAll notify_all null nullptr operator or_eq package private protected public register reinterpret_cast requires
    short signed sizeof static static_assert static_cast strictfp string struct super switch synchronized template this thread_local
    throw throws toString to_string transient true typedef typeid typename typeof union unsigned using var virtual void volatile wait
    wchar_t xor xor_eq
""".split())


def question_dirs():
    return sorted(p.parent for p in sd.SD.glob("*/*/build.yaml"))


def blueprint(q_dir, raw=False):
    """build.yaml. A written figures.yaml stays separate and is passed directly to the chapter drawer."""
    return yaml.safe_load((q_dir / "build.yaml").read_text())


def stage_tests(q_dir, stage_ids):
    """{stage id: (examples, hidden)} of the stages named, in that order."""
    out = {}
    for s in stage_ids:
        folder = q_dir / "tests" / s
        out[s] = (json.loads((folder / "examples.json").read_text()), json.loads((folder / "hidden.json").read_text()))
    return out


def load_dossier(q_dir):
    """What Interview and Learn need beyond the blueprint and the chapter, or None."""
    path = q_dir / "dossier.yaml"
    return yaml.safe_load(path.read_text()) if path.exists() else None


def chapter_html(q_dir):
    path = q_dir / "chapter.html"
    return path.read_text() if path.exists() else None


def story_blueprint(q_dir, b, projects):
    """What the story's checks and build read of a Build question, from `projects`'s files."""
    return lld_story.Blueprint(b, {lang: files for lang, (_, files) in projects.items()}, (q_dir / "statement.md").read_text())


def topics(path=TOPICS):
    """What each format's round checks: the same for every question."""
    return yaml.safe_load(path.read_text()) if path.exists() else []


def topics_problems(items):
    out = []
    if not isinstance(items, list) or not items:
        return [f"{TOPICS.relative_to(CAT)} is missing or empty: a list with one item for each format"]
    seen = [t.get("format") if isinstance(t, dict) else None for t in items]
    for f in FORMATS:
        if seen.count(f) != 1:
            out.append(f"topics/build-formats.yaml: {f} must appear once (found {seen.count(f)})")
    for t in items:
        if not isinstance(t, dict) or set(t) != {"format", "title", "headline", "checks"}:
            out.append(f"topics/build-formats.yaml: each item has format, title, headline and checks only ({t})")
            continue
        if not (isinstance(t["checks"], list) and len(t["checks"]) == 3 and all(isinstance(c, str) and c.strip() for c in t["checks"])):
            out.append(f"topics/build-formats.yaml: {t['format']} needs three checks")
        for field in ("title", "headline"):
            if not (isinstance(t[field], str) and t[field].strip()):
                out.append(f"topics/build-formats.yaml: {t['format']} needs a {field}")
    return out


def design_problems(b, has_chapter):
    """The design is its overview only: the solution is the chapter, and a question without one has no solution yet."""
    out = [f"build.yaml design.{k}: the old text solution is gone; the solution is chapter.html"
           for k in OLD_DESIGN if k in b["design"]]
    if not has_chapter and b.get("figures"):
        out.append("build.yaml figures: no chapter.html uses them")
    return out


def projects(q_dir, class_name):
    """{language: (entry file, {relative path: text})}, entry first, for each language the reference is written in."""
    out = {}
    for lang in LANGUAGES:
        folder = q_dir / "solutions" / lang
        if not folder.is_dir():
            continue
        entry = runner.entry_file(lang, {"kind": "design", "design": {"className": class_name}})
        found = {str(f.relative_to(folder)): f.read_text() for f in sorted(folder.rglob("*"))
                 if f.is_file() and "__pycache__" not in f.parts and not f.name.startswith(".")}
        out[lang] = (entry, {**({entry: found.pop(entry)} if entry in found else {}), **found})
    return out


def narrowed(sig, stage_ids):
    """The signature with only the methods of these stages: what a candidate at the last of them has written."""
    return {**sig, "methods": [m for m in sig["methods"] if m["stage"] in stage_ids]}


def jdump(tests):
    return "[\n" + ",\n".join("  " + json.dumps(t, separators=(", ", ": ")) for t in tests) + "\n]\n"


def load_schemas():
    schemas = {p.name: json.loads(p.read_text()) for p in (CAT / "schema").glob("*.schema.json")}
    return schemas, Registry().with_resources([(s["$id"].split("/")[-1], Resource.from_contents(s)) for s in schemas.values()])


def unique(items):
    return len(items) == len(set(items))


def blueprint_problems(q, b):
    """The rules of build.yaml that a schema can't state."""
    out = []

    def ok(cond, msg):
        if not cond:
            out.append(msg)

    stages = [s["id"] for s in b["stages"]]
    stage_set = set(stages)
    named = [t["stage"] for t in b["twists"] if "stage" in t]
    twist_set = set(named)
    main = [s for s in stages if s not in twist_set]

    ok(q["difficulty"] in ("easy", "medium", "hard"), f"difficulty {q['difficulty']}: a Build question is easy, medium or hard")
    ok(b["formats"] == [f for f in FORMATS if f in b["formats"]], f"formats must be in the order {', '.join(FORMATS)}")
    levels = [h["level"] for h in b.get("hints", [])]
    ok(levels == list(range(1, len(levels) + 1)), f"hints: levels must run 1, 2, 3… (got {levels})")
    ok(unique(stages), "stage ids are unique")
    ok(unique([r["id"] for r in b["requirements"]]), "requirement ids are unique")
    ok(unique([t["id"] for t in b["twists"]]), "twist ids are unique")
    ok(unique(named), "two twists name the same stage")
    ok(bool(main), "at least one stage is not a twist stage")
    for s in named:
        ok(s in stage_set, f"twist stage {s} is not a stage")
    if stages[:len(main)] != main:
        ok(False, "twist stages come last in stages")

    for r in b["requirements"]:
        ok(r["stage"] in stage_set, f"requirement {r['id']}: stage {r['stage']} is not a stage")
    with_requirement = {r["stage"] for r in b["requirements"]}
    for s in main:
        ok(s in with_requirement, f"stage {s} has no requirement")

    coding = [f for f in b["formats"] if f in LENGTH]
    for s in b["stages"]:
        minutes = s.get("minutes", {})
        ok(set(minutes) == set(coding), f"stage {s['id']}: minutes must name exactly {', '.join(coding) or 'no format'}")
    for f in coding:
        total = sum(s.get("minutes", {}).get(f, 0) for s in b["stages"])
        ok(total <= LENGTH[f], f"{f}: the stages add up to {total} minutes, more than the {LENGTH[f]} of the format")

    sig = b["signature"]
    ok(sig["name"] not in TAKEN_CLASSES, f"class name {sig['name']} is taken")
    names = [m["name"] for m in sig["methods"]]
    ok(unique(names), "two methods share a name")
    for m in sig["methods"]:
        ok(m["stage"] in stage_set, f"method {m['name']}: stage {m['stage']} is not a stage")
        ok(m["name"] not in _RESERVED_WORDS and runner.camel(m["name"]) not in _RESERVED_WORDS, f"method name {m['name']} is reserved in one of the languages")
    for p in [*sig["constructor"], *(p for m in sig["methods"] for p in m["params"])]:
        ok(p["name"] not in _RESERVED_WORDS and runner.camel(p["name"]) not in _RESERVED_WORDS, f"parameter name {p['name']} is reserved in one of the languages")
    return out


def test_problems(b, tests):
    """The rules of the tests that a schema can't state. `tests` is {stage: (examples, hidden)}."""
    out = []

    def ok(cond, msg):
        if not cond:
            out.append(msg)

    sig = b["signature"]
    stages = [s["id"] for s in b["stages"]]
    position = {s: i for i, s in enumerate(stages)}
    methods = {m["name"]: m for m in sig["methods"]}
    every = [(s, t) for s in stages for part in tests[s] for t in part]
    ok(len(every) <= MAX_TESTS, f"{len(every)} tests: at most {MAX_TESTS} in a question")
    ok(unique([t["id"] for _, t in every]), "test ids are unique in the question")
    called = set()
    seen = {}
    for stage, t in every:
        where = f"test {t['id']}"
        ok(t["id"].startswith(stage + "-"), f"{where}: its id must start with {stage}-")
        calls, inputs = t["args"]["calls"], t["args"]["inputs"]
        ok(len(calls) <= MAX_CALLS, f"{where}: more than {MAX_CALLS} calls")
        ok(len(calls) == len(inputs), f"{where}: calls and inputs differ in length")
        ok(calls[0] == sig["name"], f"{where}: the first call must be {sig['name']}")
        if len(calls) != len(inputs) or calls[0] != sig["name"]:
            continue
        ok(len(inputs[0]) == len(sig["constructor"]), f"{where}: the constructor takes {len(sig['constructor'])} arguments")
        for name, given in zip(calls[1:], inputs[1:]):
            m = methods.get(name)
            if m is None:
                ok(False, f"{where}: calls {name}, which is no method")
                continue
            called.add(name)
            ok(position[m["stage"]] <= position[stage], f"{where}: calls {name}, which arrives in the later stage {m['stage']}")
            ok(len(given) == len(m["params"]), f"{where}: {name} takes {len(m['params'])} arguments")
        repeat = seen.setdefault(json.dumps(t["args"], sort_keys=True), t["id"])
        ok(repeat == t["id"], f"{where}: the same calls as {repeat}")
        if t["expected"] is not None:
            ok(isinstance(t["expected"], list) and len(t["expected"]) == len(calls), f"{where}: expected must have one value for each call")
            ok(isinstance(t["expected"], list) and t["expected"][:1] == [None], f"{where}: the constructor's expected value is null")
            ok(len(runner.canonical(t["expected"])) < MAX_EXPECTED, f"{where}: expected is {MAX_EXPECTED} characters or more")
    for name in methods:
        ok(name in called, f"method {name} is called by no test, so its stage is not judged")
    for s in stages:
        examples, hidden = tests[s]
        covers = {c for t in hidden for c in t["covers"]}
        for word in ("typical", "trap"):
            ok(word in covers, f"stage {s}: no hidden test covers {word}")
    return out


def text_problems(where, text):
    out = []
    m = sd.OUTSIDE.search(text)
    if m:
        out.append(f"{where}: mentions or links an outside site ({m.group(0)})")
    if sd.MATH.search(text):
        out.append(f"{where}: math markup; write plain text or backticks")
    return out


def chapter_problems(chapter, b, langs, formats_said, written_figures=None):
    """The chapter's failures, each one named for its file."""
    if written_figures is not None:
        found = lld_chapter.written_problems(chapter, written_figures, sd.OUTSIDE, sd.MATH)
    else:
        found = lld_chapter.problems(chapter, b, {lang: code for lang, (_, code) in langs.items()}, formats_said, sd.OUTSIDE, sd.MATH)
    return [p if p.startswith(("chapter.html", "build.yaml", "topics/")) else f"chapter.html: {p}" for p in found]


def dossier_problems(dossier, b, statement, langs, chapter, schema):
    """The failures of a Build dossier.yaml. Its names must be the blueprint's and the reference's."""
    out = []

    def ok(cond, msg):
        if not cond:
            out.append(f"dossier.yaml: {msg}")

    if chapter is None:
        return ["dossier.yaml needs chapter.html: the second interviewer and the report judge against it"]
    errs = sorted(jsonschema.Draft202012Validator(schema).iter_errors(dossier), key=lambda e: list(e.path))
    for e in errs[:6]:
        out.append(f"dossier.yaml {'.'.join(map(str, e.path))}: {qf.schema_message(e, 140)}")
    if errs:
        return out
    dims = [r["dimension"] for r in dossier["rubric"]]
    ok(sorted(dims) == sorted(RUBRIC), f"rubric: one row for each of {', '.join(RUBRIC)}")
    levels = [h["level"] for h in dossier["hints"]]
    ok(levels == list(range(1, len(levels) + 1)), f"hints: levels must run 1, 2, 3… (got {levels})")
    ids = [a["id"] for a in dossier["approaches"]] + [w["id"] for w in dossier["wrongApproaches"]]
    ok(unique(ids), "approaches and wrongApproaches: ids must be unique")
    ok(sum(1 for a in dossier["approaches"] if a.get("strong")) == 1, "approaches: exactly one is marked strong")

    classes = {name for _, code in langs.get("java", (None, {}))[1].items() for name in JAVA_TYPE.findall(code)}
    entities = [e["class"] for e in dossier["entities"]]
    ok(unique(entities), "entities: a class is named twice")
    for name in entities:
        ok(name in classes, f"entities: {name} is not a class of the Java reference")
    stages = {s["id"] for s in b["stages"]}
    twists = {t["id"] for t in b["twists"]}
    for field in ("deepDives", "followUps"):
        for i, qa in enumerate(dossier[field]):
            if "stage" in qa:
                ok(qa["stage"] in stages, f"{field}.{i}: stage {qa['stage']} is not a stage")
            if "twist" in qa:
                ok(qa["twist"] in twists, f"{field}.{i}: twist {qa['twist']} is not a twist")
    asked = {r["ask"].strip().lower() for r in b["requirements"]}
    for c in dossier["clarifications"]:
        ok(c["question"].strip().lower() not in asked, f"clarifications: {c['question']!r} is a requirement's own question")

    # A class name the reader can't find in the code or the chapter is a name that drifted.
    chapter_names = set(CLASS_LIKE.findall(chapter))
    for where, text in sd.strings(dossier):
        out.extend(text_problems(f"dossier.yaml {where}", text))
        for name in CLASS_LIKE.findall(text):
            ok(name in classes or name in chapter_names, f"{where}: {name} is neither a class of the reference nor a name the chapter uses")
    # What the candidate reads before anything opens. A word of a later stage may be held back: it unlocks when that stage
    # opens, and a twist's words when the twists begin, because the room then shows them.
    first = b["stages"][0]["id"]
    seen = " ".join([statement or "", b["scenario"]["opener"], b["scenario"]["brief"]]
                    + [r["text"] for r in b["requirements"] if r["stage"] == first]).lower()
    for phrase in dossier["neverReveal"]:
        ok(phrase.lower() not in seen, f"neverReveal: {phrase!r} is in what the candidate reads from the start, so it can't be held back")
    # What the interviewer says aloud before anything opens: an answer to a question, a wrong design's case and probe, and a
    # question to push on the first stage. A held-back word there makes the app drop the sentence. The hint ladder is left
    # out: a hint is what unlocks a word.
    spoken = [(f"clarifications.{i}", c[k]) for i, c in enumerate(dossier["clarifications"]) for k in ("question", "answer")]
    spoken += [(f"wrongApproaches.{w['id']}.{k}", w[k]) for w in dossier["wrongApproaches"] for k in ("counterexample", "probe")]
    spoken += [(f"deepDives.{i}.question", q["question"]) for i, q in enumerate(dossier["deepDives"]) if q.get("stage", first) == first]
    # A held-back word that a later stage or a twist says is that stage's word, and a hint must never give it away.
    later = " ".join([r["text"] for r in b["requirements"] if r["stage"] != first] + [s["title"] + " " + s["goal"] for s in b["stages"][1:]]
                     + [t["say"] for t in b["twists"]]).lower()
    stage_words = [p for p in dossier["neverReveal"] if p.lower() in later]
    for h in dossier["hints"]:
        for phrase in stage_words:
            ok(phrase.lower() not in h["text"].lower(), f"hints.{h['level']}: names {phrase!r}, a later stage's or a twist's word")
    for where, text in spoken:
        for phrase in dossier["neverReveal"]:
            ok(phrase.lower() not in text.lower(), f"{where}: says the held-back {phrase!r} before its stage or twist opens")
    return out


def run_reference(b, every, langs):
    """{language: {test id: result}} of the whole signature on every test, in each language."""
    per_test_s = max(b["limits"]["timeMs"] / 1000, 2)
    runnable = [{"id": t["id"], "args": t["args"]} for _, t in every]
    return {lang: runner.run(lang, code[entry], b["signature"], runnable, per_test_s=per_test_s, files={p: x for p, x in code.items() if p != entry})
            for lang, (entry, code) in langs.items()}


def check(q_dir, schemas, registry, built=False):
    """The failures of one folder. An empty list means it passes."""
    fails = []

    def ok(cond, msg):
        if not cond:
            fails.append(msg)

    try:
        q = yaml.safe_load((q_dir / "question.yaml").read_text())
        b = blueprint(q_dir, raw=True)
    except (OSError, yaml.YAMLError) as e:
        return [f"cannot read: {e}"]
    ok(q_dir.parent.name == "lld", f"track {q_dir.parent.name} has no Build questions: only lld does")
    for name in NOT_IN_A_FOLDER:
        ok(not (q_dir / name).exists(), f"{name} is here too: a blueprint is the only source of a Build question")
    told = story.is_story(q_dir)
    for extra in sorted({p.name for p in q_dir.iterdir() if not p.name.startswith(".")} - (STORY_FOLDER if told else FOLDER) - set(NOT_IN_A_FOLDER)):
        ok(False, f"{extra}: nothing reads this file")
    errs = sorted(jsonschema.Draft202012Validator(schemas["build.schema.json"], registry=registry).iter_errors(b), key=lambda e: list(e.path))
    for e in errs[:8]:
        # A figure is one of several kinds; the error that went deepest is the one that says what is wrong.
        while e.context:
            e = max(e.context, key=lambda c: len(list(c.absolute_path)))
        ok(False, f"build.yaml {'.'.join(map(str, e.absolute_path))}: {qf.schema_message(e, 140)}")
    if errs:
        return fails
    fails.extend(blueprint_problems(q, b))
    if qf.written(q_dir):
        # The figures are figures.yaml's: build.yaml keeps none.
        ok("figures" not in b, "build.yaml figures: the figures are in figures.yaml, so build.yaml keeps none")
        if not told:   # a story's checks read them with its numbers
            fails.extend(qf.problems(q_dir, qf.build_context(b), "lld"))
    chapter = chapter_html(q_dir)
    fails.extend(design_problems(b, chapter is not None))
    if fails:
        return fails

    stages = [s["id"] for s in b["stages"]]
    folders = sorted(p.name for p in (q_dir / "tests").iterdir() if not p.name.startswith(".")) if (q_dir / "tests").is_dir() else []
    for f in sorted(set(folders) - set(stages)):
        ok(False, f"tests/{f} is not a stage")
    for s in stages:
        ok(all((q_dir / "tests" / s / n).exists() for n in ("examples.json", "hidden.json")), f"stage {s} has no tests: tests/{s}/examples.json and hidden.json")
    if fails:
        return fails
    tests = stage_tests(q_dir, stages)
    for s, parts in tests.items():
        for label, part in zip(("examples", "hidden"), parts):
            validator = jsonschema.Draft202012Validator({"$ref": f"build-tests.schema.json#/$defs/{label}"}, registry=registry)
            for e in sorted(validator.iter_errors(part), key=lambda e: list(e.path))[:4]:
                ok(False, f"tests/{s}/{label}.json {'.'.join(map(str, e.path))}: {qf.schema_message(e, 140)}")
    if fails:
        return fails
    fails.extend(test_problems(b, tests))

    langs = projects(q_dir, b["signature"]["name"])
    for lang in REQUIRED_LANGUAGES:
        ok(lang in langs, f"no {lang} reference: solutions/{lang}/")
    for lang, (entry, code) in langs.items():
        ok(entry in code, f"solutions/{lang}/{entry} is missing")
        if entry in code:
            problem = runner.project_problem(lang, code, entry)
            ok(problem is None, f"solutions/{lang}: {problem}")
    for where, text in sd.strings(b):
        fails.extend(text_problems(f"build.yaml {where}", text))
    every = [(s, t) for s in stages for part in tests[s] for t in part]
    for _, t in every:
        for field in ("explain", "note"):
            if field in t:
                fails.extend(text_problems(f"test {t['id']} {field}", t[field]))
    for lang, (_, code) in langs.items():
        for path, text in code.items():
            fails.extend(text_problems(f"solutions/{lang}/{path}", text))
    editorial = q_dir / "solutions/editorial.md"
    if editorial.exists():
        fails.extend(text_problems("solutions/editorial.md", editorial.read_text()))
    if told:
        fails.extend(topics_problems(topics()))
        if not (q_dir / "statement.md").exists():
            return fails + ["statement.md is missing"]
        fails.extend(story.problems(q_dir, "lld", story_blueprint(q_dir, b, langs), built=built))
    elif chapter is not None:
        formats_said = topics()
        fails.extend(topics_problems(formats_said))
        fails.extend(chapter_problems(chapter, b, langs, formats_said, qf.figures(q_dir) if qf.written(q_dir) else None))
    try:
        dossier = None if told else load_dossier(q_dir)
    except yaml.YAMLError as e:
        return fails + [qf.yaml_message(q_dir / "dossier.yaml", e)]
    if dossier is not None:
        statement = (q_dir / "statement.md").read_text() if (q_dir / "statement.md").exists() else ""
        fails.extend(dossier_problems(dossier, b, statement, langs, chapter, schemas["build-dossier.schema.json"]))
        if qf.written(q_dir):
            fails.extend(qf.dossier_problems(dossier, q_dir))
    if fails:
        return fails

    # Run: the whole reference on every test, in each language.
    results = run_reference(b, every, langs)
    reference = results["python"]
    compare = b["compare"]
    limit = b["limits"]["timeMs"]
    for lang, got in results.items():
        for i, r in [(i, r) for i, r in got.items() if "error" in r][:3]:
            ok(False, f"{lang}: {i}: {r['error'][:400]}")
    if fails:
        return fails
    for lang, got in results.items():
        total, slowest = sum(r["ms"] for r in got.values()), max(r["ms"] for r in got.values())
        ok(total <= ONE_RUN_MS, f"{lang}: one run of every test takes {total:.0f} ms, more than {ONE_RUN_MS}")
        ok(slowest <= limit / 4, f"{lang}: the slowest test takes {slowest} ms, more than a quarter of the limit")
        for i, r in got.items():
            ok(runner.matches(reference[i]["value"], r["value"], compare), f"{lang} and python disagree on {i}: {runner.canonical(r['value'])[:200]} and {runner.canonical(reference[i]['value'])[:200]}")
    if fails:
        return fails

    if FILL:
        for s, parts in tests.items():
            for label, part in zip(("examples", "hidden"), parts):
                if any(t["expected"] is None for t in part):
                    for t in part:
                        if t["expected"] is None:
                            t["expected"] = reference[t["id"]]["value"]
                    (q_dir / "tests" / s / f"{label}.json").write_text(jdump(part))
                    print(f"     filled tests/{s}/{label}.json from the python reference")
        fails.extend(test_problems(b, tests))  # sizes and shapes, now that the values are there

    for _, t in every:  # the languages agree, so python's answer speaks for them all
        got = reference[t["id"]]["value"]
        if t["expected"] is None:
            ok(False, f"test {t['id']}: no expected value (run with --fill)")
        else:
            ok(runner.matches(t["expected"], got, compare), f"test {t['id']}: expected {runner.canonical(t['expected'])[:200]}, got {runner.canonical(got)[:200]}")
    if fails:
        return fails

    # Stage by stage: a stage's tests must run against a class that has only that stage's methods and the earlier ones.
    for k in range(1, len(stages)):
        through = stages[:k]
        sig = narrowed(b["signature"], through)
        subset = [{"id": t["id"], "args": t["args"]} for s, t in every if s in through]
        for lang, (entry, code) in langs.items():
            got = runner.run(lang, code[entry], sig, subset, per_test_s=max(limit / 1000, 2), files={p: x for p, x in code.items() if p != entry})
            for t in subset:
                r = got[t["id"]]
                if "error" in r:
                    ok(False, f"{lang} through stage {through[-1]}: {t['id']}: {r['error'][:300]}")
                    break
                ok(runner.matches(results[lang][t["id"]]["value"], r["value"], compare), f"{lang} through stage {through[-1]}: {t['id']} gives a different result")
    return fails


def main():
    schemas, registry = load_schemas()
    want = [a for a in sys.argv[1:] if not a.startswith("--")]
    dirs = [d for d in question_dirs() if not want or d.name in want]
    missing = sorted(set(want) - {d.name for d in dirs})
    if missing:
        sys.exit(f"no Build question with the id {', '.join(missing)}")
    failing = 0
    for d in dirs:
        fails = check(d, schemas, registry, built=bool(want))
        print(f"{'FAIL' if fails else 'ok  '} {d.parent.name}/{d.name}")
        for f in fails:
            print(f"     - {f}")
        failing += bool(fails)
    print(f"\nbuild: {len(dirs)} questions, {failing} failing")
    sys.exit(1 if failing else 0)


if __name__ == "__main__":
    main()
