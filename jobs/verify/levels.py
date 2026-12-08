"""Turns the role and level a report states into a role family and a level band, and tests the rules.

    python levels.py                      run catalog/tests/rules.yaml and the checks on the rule files
    python levels.py ROLE LEVEL [YEARS] [--company=ID]    what one report's words become

The order is fixed: the company's own ladder first (catalog/ladders/<company>.yaml), then the rules in
catalog/level-rules.yaml, first match wins, then years. A bare L-number means nothing without a ladder. The same function
is what the Publisher and the share form call, so a bug fixed here is fixed everywhere.
"""
import re, sys
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
CAT = ROOT / "catalog"
BANDS = ["intern", "entry", "mid", "senior", "staff", "principal"]


def plain(text):
    """Lower case, punctuation as spaces, so SDE-1, SDE - 1 and sde 1 read alike."""
    t = re.sub(r"[^a-z0-9]+", " ", str(text or "").lower()).strip()
    return re.sub(r"\bmember of technical staff\b", "mts", t)


LEVEL_CODE = re.compile(r"(?:level |lvl )?(?:[a-z]{1,4} ?)?\d{1,3}[a-z]?")   # l6, e5, ic4, ict 3, sde 4, mts 4, p50, l5a, level 62, 2


def key(text):
    """plain(), and a level code written with a space or hyphen reads as one word: "ICT 3", "ICT-3" and "ict3" are one key."""
    t = plain(text)
    return t.replace(" ", "") if LEVEL_CODE.fullmatch(t) else t


class Rules:
    def __init__(self, catalog=CAT):
        self.roles = [(re.compile(r["match"]), r["family"]) for r in yaml.safe_load((catalog / "role-map.yaml").read_text())["rules"]]
        tree = yaml.safe_load((catalog / "level-rules.yaml").read_text())
        self.levels = [(re.compile(r["match"]), r["band"]) for r in tree["rules"]]
        self.years = [(y["upto"], y["band"]) for y in tree["years"]]
        self.tiers = yaml.safe_load((catalog / "round-words.yaml").read_text())["tiers"]
        self.ladders = {}
        for path in sorted((catalog / "ladders").glob("*.yaml")):
            ladder = yaml.safe_load(path.read_text())
            for family, rungs in ladder["families"].items():
                self.ladders[(ladder["company"], family)] = {key(s): band for band, rung in rungs.items() for s in [rung["label"], *rung.get("aliases", [])]}

    def tier(self, reports):
        """The confidence tier for a count of reports: a dict with id, shown, early and wider."""
        return next(t for t in self.tiers if reports >= t["min"])

    def family(self, role):
        text = plain(role)
        return next((f for rx, f in self.roles if rx.search(text)), None)

    def band(self, level=None, role=None, company=None, family=None, years=None):
        """(band, how): how is ladder, rule, years, or None when nothing decides."""
        family = family or self.family(role) or "swe"
        ladder = self.ladders.get((company, family), {})
        # The order: the ladder asked about the level; the rules about the level; the ladder asked about the role; the rules about the role; years.
        # A role is a rung's name only when the level gave nothing: "Software Engineer" is Microsoft's entry rung, but a stated "Senior" beats it.
        lvl, rol = key(level), key(role)
        is_code = bool(LEVEL_CODE.fullmatch(plain(level)))
        if lvl and lvl in ladder:
            return ladder[lvl], "ladder"
        for text in (lvl,):
            for rx, band in self.levels:
                if text and rx.search(text):
                    if band is not None:
                        return band, "rule"
                    break
        # A stated level code the ladder doesn't hold (L6, E5, IC4, a bare number) is something we can't read, and the role's rung would contradict
        # it. The role is only asked when the level says nothing about level ("experienced") or there is no level at all.
        if lvl and is_code:
            rol = ""
        if rol and rol in ladder:
            return ladder[rol], "ladder"
        for rx, band in self.levels:
            if rol and rx.search(rol):
                if band is not None:
                    return band, "rule"
                break
        if years is not None:
            return next((b for upto, b in self.years if years < upto), self.years[-1][1]), "years"
        return None, None


def check(catalog=CAT):
    import jsonschema
    problems = []
    schemas = {n: yaml.safe_load((catalog / f"{n}.yaml").read_text()) for n in ("role-map", "level-rules")}
    import json
    for name, tree in schemas.items():
        schema = json.loads((catalog / f"schema/{name}.schema.json").read_text())
        problems += [f"{name}.yaml {e.json_path}: {e.message[:120]}" for e in jsonschema.Draft202012Validator(schema).iter_errors(tree)]
    if problems:
        return problems
    taxonomy = yaml.safe_load((catalog / "taxonomy.yaml").read_text())
    families = {w["id"] for w in taxonomy["role_families"]}
    for r in schemas["role-map"]["rules"]:
        if r["family"] not in families:
            problems.append(f"role-map.yaml: unknown family {r['family']}")
    for kind in ("role-map", "level-rules"):
        for r in schemas[kind]["rules"]:
            try:
                re.compile(r["match"])
            except re.error as e:
                problems.append(f"{kind}.yaml: {r['match']!r}: {e}")
    emap = yaml.safe_load((catalog / "round-words.yaml").read_text())
    schema = json.loads((catalog / "schema/round-words.schema.json").read_text())
    problems += [f"round-words.yaml {e.json_path}: {e.message[:120]}" for e in jsonschema.Draft202012Validator(schema).iter_errors(emap)]
    if not problems:
        cats = {c["id"] for c in taxonomy["categories"]}
        kinds = {k["id"] for k in taxonomy["round_kinds"]}
        stages = {k["id"] for k in taxonomy["stages"]}
        for d, v in emap["domains"].items():
            if v["category"] not in cats | {None} or v["round_kind"] not in kinds | {None}:
                problems.append(f"round-words.yaml: domain {d} names a word the taxonomy lacks")
        problems += [f"round-words.yaml: stage {s} is not in the taxonomy" for s in emap["stages"].values() if s not in stages | {None}]
        mins = [t["min"] for t in emap["tiers"]]
        if mins != sorted(mins, reverse=True) or mins[-1] != 0:
            problems.append("round-words.yaml: tiers must fall to a last row with min 0")
    ups = [y["upto"] for y in schemas["level-rules"]["years"]]
    if ups != sorted(ups) or ups[-1] < 60:
        problems.append("level-rules.yaml: years must ascend and end at 60 or more")
    return problems


def run_tests(rules, catalog=CAT):
    tests = yaml.safe_load((catalog / "tests/rules.yaml").read_text())
    wrong = []
    for c in tests["roles"]:
        got = rules.family(c["role"])
        if got != c.get("family"):
            wrong.append(f"role {c['role']!r}: {got}, wanted {c.get('family')}")
    for c in tests["levels"]:
        got = rules.band(c.get("level"), c.get("role"), c.get("company"), c.get("family"), c.get("years"))
        if got != (c.get("band"), c.get("how")):
            wrong.append(f"level {c.get('level')!r} role {c.get('role')!r} company {c.get('company')} years {c.get('years')}: {got}, wanted {(c.get('band'), c.get('how'))}")
    for c in tests.get("tiers", []):
        got = rules.tier(c["reports"])["id"]
        if got != c["tier"]:
            wrong.append(f"{c['reports']} reports: tier {got}, wanted {c['tier']}")
    return len(tests["roles"]) + len(tests["levels"]) + len(tests.get("tiers", [])), wrong


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    company = next((a.split("=", 1)[1] for a in sys.argv if a.startswith("--company=")), None)
    problems = check()
    if problems:
        print("\n".join(problems))
        return 1
    rules = Rules()
    if args:
        role, level, *rest = args + [None, None]
        print(rules.family(role), rules.band(level, role, company, None, float(rest[0]) if rest and rest[0] else None))
        return 0
    n, wrong = run_tests(rules)
    # The check proves itself: a rule that puts SDE - 1 in the mid band, as one once did, must fail the tests.
    broken = Rules()
    broken.levels.insert(0, (re.compile(r"\bsde ?1\b"), "mid"))
    if not run_tests(broken)[1]:
        wrong.append("a broken rule (SDE 1 as mid) passed the tests")
    print("\n".join(f"  FAIL {w}" for w in wrong) or f"levels ok: {n} cases")
    return 1 if wrong else 0


if __name__ == "__main__":
    sys.exit(main())
