"""Checks the questions of the two reading rooms: Behavioural stories and Fundamentals cards.

    python rooms.py [question-id ...] [--catalog=DIR]

Needs PyYAML and jsonschema only. For each question it checks the files, the schema (catalog/schema/story-question.schema.json and
card-question.schema.json), that its topic, themes and difficulty are words the taxonomy has, that the text names no outside site
and no company (a company is evidence, never part of a question), that it has no math markup, and that no id or title
is used twice (plain.py checks that no plain task is). The repeat check for these two categories compares meanings, not code,
and the plain task is what a person compares here.
"""
import json, re, sys
from collections import Counter
from pathlib import Path

import jsonschema, yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import system_design  # noqa: E402  (its OUTSIDE pattern and MATH pattern)

ROOT = HERE.parents[1]
CAT = Path(next((a.split("=", 1)[1] for a in sys.argv if a.startswith("--catalog=")), ROOT / "catalog"))
LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
ROOMS = {"behavioural": ("story-question.schema.json", "story"), "fundamentals": ("card-question.schema.json", "card")}


def load_yaml(path):
    return yaml.load(path.read_text(), Loader=LOADER)


def company_pattern():
    """Whole-word, same-case match of every company name and alias of four letters or more. A question never names a company.
    Same case, because a name such as "Clear" or "Give" is also a plain word at the start of a sentence."""
    names = set()
    for c in load_yaml(CAT / "companies.yaml"):
        for n in [c["name"]] + list(c.get("aliases") or []):
            if len(n) >= 4:
                names.add(n)
    return re.compile(r"\b(" + "|".join(re.escape(n) for n in sorted(names, key=len, reverse=True)) + r")\b")


# A company name that is also a plain word, in a plain sense. Listed so the check stays strict about every other name.
PLAIN_WORDS = {"target", "give", "progress", "persistence", "fast", "clear", "line", "wish",
               "motive", "ramp", "slice", "pure", "grab", "lambda", "perplexity", "sigmoid", "eventual", "circle", "swish", "handshake"}
# Software a Fundamentals card is about. A card may name the technology it asks about; it never names a hosting service or a vendor of one.
TECHNOLOGY = {"docker", "mongodb", "elastic", "redis"}


def texts_of(q, statement):
    out = [("statement.md", statement), ("title", q["title"]), ("summary", q["summary"]), ("task", q["task"]), ("technique", q["technique"])]
    out += [("knownAs", k) for k in q.get("knownAs") or []]
    if q["domain"] == "behavioural":
        for i, f in enumerate(q["followUps"]):
            out += [(f"followUps[{i}].ask", f["ask"]), (f"followUps[{i}].listenFor", f["listenFor"])]
        for i, r in enumerate(q["rubric"]):
            out += [(f"rubric[{i}].skill", r["skill"]), (f"rubric[{i}].strong", r["strong"]), (f"rubric[{i}].weak", r["weak"])]
    else:
        out += [("answer", q["answer"])] + [(f"points[{i}]", p) for i, p in enumerate(q["points"])]
    return out


def check(d, schemas, taxonomy, companies):
    fails = []
    q = load_yaml(d / "question.yaml")
    domain = d.parent.name
    schema_name, prefix = ROOMS[domain]
    for e in jsonschema.Draft202012Validator(schemas[schema_name]).iter_errors(q):
        fails.append(f"question.yaml {'/'.join(map(str, e.absolute_path))}: {e.message[:140]}")
    if fails:
        return fails, q
    if q["id"] != d.name:
        fails.append(f"folder {d.name} is not the id {q['id']}")
    if q["domain"] != domain:
        fails.append(f"domain {q['domain']} is in the {domain} folder")
    statement = (d / "statement.md").read_text() if (d / "statement.md").exists() else ""
    if not 15 <= len(statement.strip()) <= 700:
        fails.append(f"statement.md is {len(statement.strip())} characters (15 to 700)")
    extra = sorted(p.name for p in d.iterdir() if p.name not in ("question.yaml", "statement.md"))
    if extra:
        fails.append(f"files nothing reads: {', '.join(extra)}")
    tracks = {t["id"]: t for c in taxonomy["categories"] if c["id"] == domain for t in c["tracks"]}
    for topic in [q["topics"]["primary"]] + q["topics"].get("also", []):
        track, _, key = topic.partition("/")
        if track not in tracks or key not in tracks[track]["topics"]:
            fails.append(f"topic {topic} is not a {domain} topic in the taxonomy")
    themes = {t["id"] for t in taxonomy["themes"] if t["category"] == domain}
    for theme in q.get("themes", []) + ([q["theme"]] if "theme" in q else []):
        if theme not in themes:
            fails.append(f"theme {theme} is not a {domain} theme in the taxonomy")
    for where, text in texts_of(q, statement):
        m = system_design.OUTSIDE.search(text)
        if m:
            fails.append(f"{where}: names or links an outside site ({m.group(0)!r})")
        if system_design.MATH.search(text):
            fails.append(f"{where}: has math markup; the app shows plain text")
        m = companies.search(text)
        if m and m.group(0).lower() not in PLAIN_WORDS | (TECHNOLOGY if q["domain"] == "fundamentals" else set()):
            fails.append(f"{where}: names a company ({m.group(0)!r}); a company is evidence, never part of a question")
    if domain == "behavioural":
        asks = [f["ask"].strip().lower() for f in q["followUps"]]
        skills = [r["skill"].strip().lower() for r in q["rubric"]]
        if len(set(asks)) != len(asks):
            fails.append("two follow-ups are the same")
        if len(set(skills)) != len(skills):
            fails.append("two rubric rows judge the same skill")
    else:
        if len(set(q["points"])) != len(q["points"]):
            fails.append("two points are the same")
        if q["answer"].lstrip().startswith("#"):
            fails.append("the answer starts with a heading; it is the answer, not a page")
    return fails, q


def question_dirs():
    return [d for dom in ROOMS for d in sorted((CAT / "questions" / dom).glob("*")) if d.is_dir()] if (CAT / "questions").exists() else []


def main():
    schemas = {p.name: json.loads(p.read_text()) for p in (CAT / "schema").glob("*.schema.json")}
    taxonomy = load_yaml(CAT / "taxonomy.yaml")
    companies = company_pattern()
    want = [a for a in sys.argv[1:] if not a.startswith("--")]
    all_dirs = question_dirs()
    dirs = [d for d in all_dirs if not want or d.name in want]
    other_ids = {p.name for dom in ("dsa", "sql") if (CAT / "questions" / dom).exists() for p in (CAT / "questions" / dom).iterdir()}
    other_ids |= {p.parent.name for p in (CAT / "questions/system-design").rglob("question.yaml")}
    ids = Counter(d.name for d in all_dirs)
    titles, failing = {}, 0
    for d in dirs:
        fails, q = check(d, schemas, taxonomy, companies)
        if ids[d.name] > 1 or d.name in other_ids:
            fails.append("id is used by another question")
        title = re.sub(r"[^a-z0-9]+", " ", q.get("title", "").lower()).strip()
        if title in titles:
            fails.append(f"same title as {titles[title]}")
        titles[title] = d.name
        failing += bool(fails)
        print(f"{'FAIL' if fails else 'ok  '} {d.parent.name}/{d.name}")
        for f in fails:
            print(f"     - {f}")
    counts = Counter(d.parent.name for d in dirs)
    print(f"\nrooms: {counts['behavioural']} stories, {counts['fundamentals']} cards, {failing} failing")
    sys.exit(1 if failing else 0)


if __name__ == "__main__":
    main()
