"""Merged questions: checks `formerIds`, and merges one question into another.

    python former.py                              check the catalog
    python former.py --merge FILE [--apply]       carry out merge decisions; without --apply, only say what would change

FILE is YAML: a list of {keep: id, remove: id, known_as: true|false}. Merging a question means: its id becomes a formerId of the kept
question (with any formerIds the removed one had), its title goes into the kept question's knownAs when known_as is true, every
`related`, list and study-order entry that names it names the kept question instead (no duplicates, no question related to itself), and its folder
goes. Text edits only, so nothing else in a file moves.

The check: a former id never has a folder, appears once in the whole catalog, and nothing else names it.
Companies work the same way: a spelling folded into another company is its `formerIds`, and the old id is never listed or named.
"""
import json, re, shutil, sys
from collections import Counter
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
ID_LINE = re.compile(r"^(\s*-\s*\{id:\s*)([a-z0-9-]+)(\s*[,}].*)$")
BARE_ID_LINE = re.compile(r"^(\s*-\s*)([a-z0-9-]+)(\s*)$")          # a study order is a plain list of ids


def folders(cat):
    return {p.parent.name: p.parent for p in (cat / "questions").rglob("question.yaml")}


def load(path):
    return yaml.load(path.read_text(), Loader=LOADER)


def names_in(tree):
    """Every string in a yaml tree."""
    if isinstance(tree, str):
        yield tree
    elif isinstance(tree, dict):
        for v in tree.values():
            yield from names_in(v)
    elif isinstance(tree, list):
        for v in tree:
            yield from names_in(v)


def check(cat=ROOT / "catalog"):
    qs = folders(cat)
    docs = {i: load(p / "question.yaml") for i, p in qs.items()}
    former = Counter()
    owner = {}
    problems = []
    for qid, q in docs.items():
        for old in q.get("formerIds") or []:
            former[old] += 1
            owner[old] = qid
            if old == qid:
                problems.append(f"{qid}: lists itself as a former id")
    for old, n in former.items():
        if n > 1:
            problems.append(f"former id {old} is on {n} questions")
        if old in qs:
            problems.append(f"former id {old} still has a folder")
    named = set(former)
    if named:
        for qid, q in docs.items():
            for r in q.get("related") or []:
                if r["id"] in named:
                    problems.append(f"{qid}: related names former id {r['id']}")
        for path in sorted(cat.rglob("*.yaml")):
            rel = path.relative_to(cat)
            if rel.parts[0] == "questions" or rel.parts[0] == "tests":     # the questions are checked above; tests hold cases, not names
                continue
            for s in names_in(load(path)):
                if s in named:
                    problems.append(f"{rel} names former id {s}")
    return problems + company_problems(cat)


def company_problems(cat):
    """A company that turned up under two spellings keeps one entry in companies.yaml and holds the other's id in `formerIds`. That id is never
    listed, is on one company only, and is named by no list, ladder or loop; the evidence's old company ids resolve through it."""
    path = cat / "companies.yaml"
    if not path.exists():
        return []
    entries = load(path) or []
    listed = {c["id"] for c in entries}
    owner, problems = {}, []
    for c in entries:
        for old in c.get("formerIds") or []:
            if old == c["id"]:
                problems.append(f"company {c['id']}: lists itself as a former id")
            if old in listed:
                problems.append(f"former company id {old} is still a company")
            if old in owner:
                problems.append(f"former company id {old} is on {owner[old]} and on {c['id']}")
            owner[old] = c["id"]
    if owner:
        for other in sorted(cat.rglob("*.yaml")):
            rel = other.relative_to(cat)
            if rel.parts[0] in ("questions", "tests") or rel.name == "companies.yaml":
                continue
            for s in names_in(load(other)):
                if s in owner:
                    problems.append(f"{rel} names former company id {s}")
    return problems


def set_flow_list(text, key, items, before):
    line = f"{key}: [{', '.join(json.dumps(i, ensure_ascii=False) if re.search(r'[^a-z0-9-]', i) else i for i in items)}]"
    if re.search(rf"^{key}:", text, re.M):
        return re.sub(rf"^{key}:.*$", lambda m: line, text, count=1, flags=re.M)
    return re.sub(before, lambda m: line + "\n" + m.group(0), text, count=1, flags=re.M)


def merge(decisions, cat, apply):
    qs = folders(cat)
    plan = []
    for d in decisions:
        keep, remove = d["keep"], d["remove"]
        if keep not in qs or remove not in qs:
            raise SystemExit(f"{keep} / {remove}: both must be questions in the catalog")
        plan.append((keep, remove, bool(d.get("known_as"))))
    removed = {r: k for k, r, _ in plan}
    # a chain (A kept, B removed into A; C removed into B) is followed to the end
    final = lambda q: final(removed[q]) if q in removed else q
    changes = Counter()
    for keep, remove, known in plan:
        target = final(keep)
        k_yaml = qs[target] / "question.yaml"
        text = k_yaml.read_text()
        q = load(k_yaml)
        ids = list(q.get("formerIds") or [])
        r_doc = load(qs[remove] / "question.yaml")
        for old in [remove, *(r_doc.get("formerIds") or [])]:
            if old not in ids and old != target:
                ids.append(old)
        text = set_flow_list(text, "formerIds", ids, r"^domain:" if q.get("domain") != "system-design" and "track" not in q else r"^track:")
        if known:
            names = list(q.get("knownAs") or [])
            if r_doc["title"] not in names and r_doc["title"] != q["title"]:
                names.append(r_doc["title"])
            text = set_flow_list(text, "knownAs", names, r"^domain:" if "track" not in q else r"^track:")
        changes["questions given a formerId"] += 1
        if apply:
            k_yaml.write_text(text)
    # re-point related and lists
    for qid, folder in qs.items():
        if qid in removed:
            continue
        y = folder / "question.yaml"
        lines = y.read_text().split("\n")
        out, seen, in_related, changed = [], set(), False, False
        for line in lines:
            if line.startswith("related:"):
                in_related, seen = True, set()
            elif in_related and not line.startswith(" "):
                in_related = False
            m = ID_LINE.match(line) if in_related else None
            if m:
                new = final(m.group(2)) if m.group(2) in removed else m.group(2)
                if new == qid or new in seen:
                    changed = True
                    continue
                seen.add(new)
                if new != m.group(2):
                    line, changed = m.group(1) + new + m.group(3), True
            out.append(line)
        if changed:
            changes["related re-pointed"] += 1
            if apply:
                y.write_text(re.sub(r"^related:[ \t]*\n(?=\S)", "", "\n".join(out), flags=re.M))   # a related list left empty goes
    for path in sorted((cat / "lists").glob("*.yaml")) + sorted((cat / "list-rules").glob("*.yaml")) + sorted((cat / "study-order").glob("*.yaml")):
        seen, out, changed = set(), [], False
        for line in path.read_text().split("\n"):
            m = (BARE_ID_LINE if path.parent.name == "study-order" else ID_LINE).match(line)
            if m:
                new = final(m.group(2)) if m.group(2) in removed else m.group(2)
                if new in seen:
                    changed = True
                    continue
                seen.add(new)
                if new != m.group(2):
                    line, changed = m.group(1) + new + m.group(3), True
            out.append(line)
        if changed:
            changes[f"list {path.name}"] += 1
            if apply:
                path.write_text("\n".join(out))
    for _, remove, _ in plan:
        changes["folders removed"] += 1
        if apply:
            shutil.rmtree(qs[remove])
    return changes


def selftest():
    """The check proves itself: each broken catalog must be refused."""
    import tempfile
    def make(former_of_a, extra_folder=False, related=False, listed=False, flat=False, ordered=False):
        t = Path(tempfile.mkdtemp(prefix="former-"))
        for qid in ("a", "b") + (("gone",) if extra_folder else ()):
            d = t / "catalog/questions/dsa" / qid
            d.mkdir(parents=True)
            body = f"id: {qid}\ntitle: T\n" + (f"formerIds: [{former_of_a}]\n" if qid == "a" and former_of_a else "") + ("related:\n  - {id: gone, relation: variant}\n" if related and qid == "b" else "")
            (d / "question.yaml").write_text(body)
        (t / "catalog/lists").mkdir(parents=True)
        (t / "catalog/lists/l.yaml").write_text("items:\n  - {id: gone}\n" if listed else "items: []\n")
        (t / "catalog/list-rules").mkdir(parents=True)
        (t / "catalog/list-rules/r.yaml").write_text("questions:\n  - {id: gone}\n" if flat else "questions:\n  - {id: a}\n")
        (t / "catalog/study-order").mkdir(parents=True)
        (t / "catalog/study-order/dsa.yaml").write_text("- gone\n- b\n" if ordered else "- a\n- b\n")
        return t / "catalog"
    cases = {"a former id with a folder": make("gone", extra_folder=True), "a former id on two questions": None,
             "a former id still related": make("gone", related=True), "a former id still in a list": make("gone", listed=True),
             "a former id still in a flat list": make("gone", flat=True), "a former id still in a study order": make("gone", ordered=True)}
    bad = []
    for name, cat in cases.items():
        if cat is None:
            cat = make("gone")
            (cat / "questions/dsa/b/question.yaml").write_text("id: b\ntitle: T\nformerIds: [gone]\n")
        if not check(cat):
            bad.append(name)
    if check(make("gone")):
        bad.append("a clean catalog was refused")
    def companies(entries, ladder=None):
        cat = make("")
        (cat / "companies.yaml").write_text(entries)
        if ladder:
            (cat / "ladders").mkdir()
            (cat / "ladders/x.yaml").write_text(f"company: {ladder}\n")
        return cat
    kept = "- {id: acme, name: Acme, aliases: [Acme Co], formerIds: [acme-co]}\n- {id: beta, name: Beta}\n"
    if check(companies(kept)):
        bad.append("a good company merge was refused")
    for name, cat in {"a former company id still listed": companies(kept + "- {id: acme-co, name: Acme Co}\n"),
                      "a former company id on two companies": companies(kept.replace("name: Beta", "name: Beta, formerIds: [acme-co]")),
                      "a company that lists itself": companies("- {id: acme, name: Acme, formerIds: [acme]}\n"),
                      "a former company id still in a ladder": companies(kept, ladder="acme-co")}.items():
        if not check(cat):
            bad.append(name)
    merged = make("", ordered=True)                       # "a" keeps the place of the question merged into it, and appears once
    (merged / "questions/dsa/gone").mkdir()
    (merged / "questions/dsa/gone/question.yaml").write_text("id: gone\ntitle: T\n")
    (merged / "study-order/dsa.yaml").write_text("- gone\n- b\n- a\n")
    merge([{"keep": "a", "remove": "gone"}], merged, True)
    if (merged / "study-order/dsa.yaml").read_text() != "- a\n- b\n":
        bad.append("a merge left a study order naming the removed question")
    return bad


def main():
    cat = ROOT / "catalog"
    if selftest():
        print("  FAIL the check passed a broken case:", selftest())
        return 1
    if "--merge" in sys.argv:
        decisions = yaml.safe_load(Path(sys.argv[sys.argv.index("--merge") + 1]).read_text())
        for k, v in merge(decisions, cat, "--apply" in sys.argv).items():
            print(f"  {k}: {v}")
        print("  applied" if "--apply" in sys.argv else "  dry run: nothing changed")
        return 0
    problems = check(cat)
    print("\n".join(f"  FAIL {p}" for p in problems) or "former ids ok")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
