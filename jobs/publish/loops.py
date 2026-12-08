"""Interview Loop pages: what to expect at a company, role family and level, computed from the evidence file.

A page is one row of `loop` and its stages, rounds, questions and themes. This module makes them, and decides which of last week's pages to keep.

What a page shows (the reasons are in the code below):
  - A page exists for every company, family and band with at least 5 reports (the first tier in catalog/round-words.yaml that is shown),
    for every company and family with at least 5 reports (the wider pages), and for a contributed file in catalog/loops/ with no computed page.
  - Its figures come from reports in the last SHAPE_MONTHS months that describe a whole loop (3 or more loop rounds). If fewer than 5 of those
    describe this level, the figures come from all levels of the family, then from the whole company, and `scope` says which. Nothing is guessed:
    a figure with too few reports behind it is NULL.
  - Its questions come from all the reports of the figures' group, attached to the stage and kind of round each mention sat in, by the mention's own
    domain: a system design round that lists coding questions gives coding questions.
  - A round with several kinds counts once, under the first of PRIORITY. A round about coding and the leadership principles is a coding round.
  - A company's usual Build format comes from the same rounds, and goes on c_stats, not on a page. So does its usual Codebase format.
"""
import collections, json, statistics
from pathlib import Path

import yaml

import rank
from model import number_of

SHAPE_MONTHS = 29            # the last 29 months; in November 2026 that is reports after June 2024
FULL_LOOP = 3                # rounds that make a report a whole loop
MIN_FULL = 5                 # whole-loop reports a group needs for its own figures
KEEP_FULL = 4                # an own-figures page keeps them down to this many, so a count of 5 wavering around the line doesn't flip the page
MIN_STAGE = 3                # reports that mention a stage before it is shown
MIN_MINUTES = 5              # reports (or rounds) with a stated time before a time is shown
PER_KIND = 8                 # questions kept for one stage and kind
GROWTH = 1.2                 # a page is replaced only when its reports grew by this much...
SEEN_MOVE, ROUND_MOVE, COUNT_MOVE = 0.10, 0.25, 1.0   # ...and a stage's share moved this much, or a kind's rounds per loop, or the usual round count
# The two Build formats come before lld: they say how the round ran, and lld alone doesn't. The two Codebase kinds come before lld and dsa
# for the same reason.
PRIORITY = ["system-design", "ai-assisted", "debugging", "machine-coding", "implementation", "lld", "ml", "sql", "dsa", "fundamentals", "behavioural", "other", "resume"]
BUILD_FORMAT = {"lld": "classic", "machine-coding": "machine-coding", "implementation": "implementation"}   # a Build round kind, and the format it means
CODEBASE_KIND = "ai-assisted"  # a round of this kind, with a format its report names, is a Codebase round
MIN_BUILD_ROUNDS = 5        # recent Build rounds a company needs before it has a usual format
ALSO_SHARE = 0.2             # another kind in at least this share of a kind's rounds is listed as also in them


def primary(kinds):
    return next((k for k in PRIORITY if k in kinds), None)


def above_half(counts):
    """The key of `counts` that holds more than half of them, or None. At least MIN_BUILD_ROUNDS are needed; a tie and a thin record name nothing."""
    total = sum(counts.values())
    best = next((f for f, n in counts.items() if n * 2 > total), None)
    return best if total >= MIN_BUILD_ROUNDS else None


def usual_build_format(rounds, now):
    """The format most of a company's recent Build rounds take, or None with too few rounds or no format above half of them. `rounds` is [(month, kinds, named)].
    A round named machine coding is one, whatever kind it was written down as."""
    since = rank.month_back(now, SHAPE_MONTHS)
    counts = collections.Counter()
    for month, kinds, named in rounds:
        if month and month >= since:
            counts[BUILD_FORMAT.get(primary(set(kinds) | ({"machine-coding"} if named == "machine-coding" else set())))] += 1
    del counts[None]
    return above_half(counts)


def usual_codebase_format(rounds, now):
    """The same rule for AI-assisted rounds: the format most of a company's recent ones take, or None. `rounds` is [(month, kinds, format)].
    A round counts when its first kind in PRIORITY is ai-assisted, so system design still wins it, and when its report names a format; a round that says only
    that an assistant was there has no format to count."""
    since = rank.month_back(now, SHAPE_MONTHS)
    counts = collections.Counter(fmt for month, kinds, fmt in rounds if month and month >= since and fmt and primary(set(kinds)) == CODEBASE_KIND)
    return above_half(counts)


def median_int(values):
    return int(round(statistics.median(values)))


def ladder_labels(root):
    out = {}
    for path in sorted((Path(root) / "catalog/ladders").glob("*.yaml")):
        ladder = yaml.safe_load(path.read_text())
        for family, rungs in ladder["families"].items():
            for band, rung in rungs.items():
                out[(ladder["company"], family, band)] = rung["label"]
    return out


class Groups:
    """The reports of each company, family and band, and the three groups a page can draw its figures from."""

    def __init__(self, facts):
        self.company, self.family, self.level = (collections.defaultdict(list) for _ in range(3))
        for r in facts.reports.values():
            self.company[r.company].append(r)
            if r.family:
                self.family[(r.company, r.family)].append(r)
                if r.band:
                    self.level[(r.company, r.family, r.band)].append(r)

    def chain(self, company, family, band):
        """[(scope, reports)] from the page's own group outward."""
        out = []
        if family and band:
            out.append(("level", self.level[(company, family, band)]))
        if family:
            out.append(("family", self.family[(company, family)]))
        out.append(("company", self.company[company]))
        return out


def figures(group, since, min_full=MIN_FULL):
    """Everything a page shows about a group of reports, as plain data. `min_full` is how many whole loops a loop's rounds need: MIN_FULL, or KEEP_FULL for a page that has them."""
    window = [r for r in group if r.month and r.month >= since]
    with_rounds = [r for r in window if r.rounds]
    whole = [r for r in with_rounds if sum(1 for x in r.rounds if x.stage == "loop") >= FULL_LOOP]
    whole_keys = {r.key for r in whole}
    out = {"n_reports": len(group), "n_recent": len(window), "whole": len(whole), "stages": {}, "rounds": None, "kinds": {}}
    by_stage = collections.defaultdict(list)       # stage -> [(report, [rounds in it])]
    for r in with_rounds:
        mine = collections.defaultdict(list)
        for x in r.rounds:
            mine[x.stage].append(x)
        for stage, rounds in mine.items():
            by_stage[stage].append((r, rounds))
    for stage, held in by_stage.items():
        share = len(held) / len(with_rounds)
        if len(held) < MIN_STAGE or (stage != "loop" and share < 0.05):
            continue
        totals = [sum(x.minutes for x in rounds) for r, rounds in held if all(x.minutes for x in rounds)]
        out["stages"][stage] = {"seen": round(share, 3), "minutes": median_int(totals) if len(totals) >= MIN_MINUTES else None}
        # rounds of each kind in the stage; the loop is averaged over whole-loop reports, a short stage over the reports that have it
        base = [(r, rounds) for r, rounds in held if r.key in whole_keys] if stage == "loop" else held
        if stage == "loop" and len(base) < min_full:
            continue
        counts, minutes, also, named = collections.Counter(), collections.defaultdict(list), collections.defaultdict(collections.Counter), collections.defaultdict(collections.Counter)
        rounds_of = collections.Counter()
        for r, rounds in base:
            seen_named = set()
            for x in rounds:
                kind = primary(x.kinds)
                if not kind:
                    continue
                counts[kind] += 1
                rounds_of[kind] += 1
                if x.minutes:
                    minutes[kind].append(x.minutes)
                for other in x.kinds - {kind}:
                    also[kind][other] += 1
                if x.named and (kind, x.named) not in seen_named:
                    seen_named.add((kind, x.named))
                    named[kind][x.named] += 1
        rows = []
        for kind, n in counts.items():
            per = n / len(base)
            if per < 0.05:
                continue
            rows.append({"kind": kind, "per_loop": round(per, 2), "minutes": median_int(minutes[kind]) if len(minutes[kind]) >= MIN_MINUTES else None,
                         "also": sorted((o for o, c in also[kind].items() if c / n >= ALSO_SHARE and c >= 3), key=lambda o: (-also[kind][o], o)),
                         "named": [{"id": i, "n": c} for i, c in sorted(named[kind].items(), key=lambda t: (-t[1], t[0])) if c >= 2]})
        rows.sort(key=lambda w: (-w["per_loop"], PRIORITY.index(w["kind"])))
        out["kinds"][stage] = rows
    if len(whole) >= min_full:
        out["rounds"] = float(statistics.median(sum(1 for x in r.rounds if x.stage == "loop") for r in whole))
    return out


def questions_of(group, facts_by_report, now, minimum):
    """{(stage, kind): [(rid-text, n)]}: the questions the group's reports name, by the stage and kind of the round each sat in."""
    held = collections.defaultdict(lambda: collections.defaultdict(lambda: [set(), 0.0]))
    for r in group:
        stage_of = {x.pos: x.stage for x in r.rounds}
        round_kind = {x.pos: primary(x.kinds) for x in r.rounds}
        for pos, question, kind, month, vague in facts_by_report.get(r.key, ()):
            if pos is None or pos not in stage_of:
                continue
            if kind in BUILD_FORMAT and round_kind[pos] in BUILD_FORMAT:     # shown under the Build format its round took, whatever word the mention used
                kind = round_kind[pos]
            cell = held[(stage_of[pos], kind)][question]
            if r.key not in cell[0]:
                cell[0].add(r.key)
                cell[1] += rank.report_weight(month, now, vague)
    out = {}
    for cell, qs in held.items():
        keep = [(q, len(v[0]), round(v[1], rank.SCORE_PLACES)) for q, v in qs.items() if len(v[0]) >= minimum]
        keep.sort(key=lambda t: (-t[2], -t[1], t[0]))
        out[cell] = [(q, n) for q, n, _ in keep[:PER_KIND]]
    return out


def themes_of(group, themes_by_report, minimum):
    count = collections.Counter()
    for r in group:
        for t in themes_by_report.get(r.key, ()):
            count[t] += 1
    return sorted(((t, n) for t, n in count.items() if n >= minimum), key=lambda t: (-t[1], t[0]))


# --- pages, kept and new ---------------------------------------------------------------------------------------------------

def page_id(company, family, band):
    return number_of(f"loop/{company}/{family or ''}/{band or ''}")


def signature(page):
    """What a reader sees move: the share of reports for each stage, the rounds of each kind in a loop, and the usual round count."""
    sig = {("stage", s["stage"]): s["seen"] for s in page["stages"]}
    sig.update({("kind", r["stage"], r["kind"]): r["per_loop"] for r in page["rounds"] if r["per_loop"] is not None})
    return sig, page["head"]["rounds"]


def moved(old, new):
    (a, ra), (b, rb) = signature(old), signature(new)
    for k in set(a) | set(b):
        if abs((a.get(k) or 0) - (b.get(k) or 0)) >= (SEEN_MOVE if k[0] == "stage" else ROUND_MOVE):
            return True
    return ra is not None and rb is not None and abs(ra - rb) >= COUNT_MOVE or (ra is None) != (rb is None)


def keep_old(old, new):
    """The stabilizer: a computed page is replaced only when its reports grew 20% and its mix moved clearly."""
    if old is None or old["head"]["basis"] != "reports" or new is None:
        return False
    if old["head"]["scope"] != new["head"]["scope"]:
        return False          # where the figures come from changed: that is a real change, not drift
    return not (new["head"]["n_reports"] >= GROWTH * old["head"]["n_reports"] and moved(old, new))


def read_previous(path, rids):
    """last week's pages as plain data, with questions the catalog no longer has dropped."""
    if not path:
        return {}
    db = sqlite3_open(path)
    pages = {}
    cols = [c[1] for c in db.execute("PRAGMA table_info(loop)")]
    for row in db.execute("SELECT * FROM loop ORDER BY loop_id"):
        head = dict(zip(cols, row))
        head.setdefault("n_level", None)
        pages[head["loop_id"]] = {"head": head, "stages": [], "rounds": [], "questions": [], "themes": []}
    tables = (("stages", "loop_stage", ("loop_id", "pos", "stage", "seen", "minutes"), "loop_id, pos"),
              ("rounds", "loop_round", ("loop_id", "stage", "pos", "kind", "per_loop", "minutes", "also", "named"), "loop_id, stage, pos"),
              ("questions", "loop_question", ("loop_id", "stage", "kind", "rid", "n"), "loop_id, stage, kind, rid"),
              ("themes", "loop_theme", ("loop_id", "theme_id", "n"), "loop_id, theme_id"))
    for key, table, names, order in tables:
        for row in db.execute(f"SELECT {', '.join(names)} FROM {table} ORDER BY {order}"):
            d = dict(zip(names, row))
            if d["loop_id"] not in pages or (key == "questions" and d["rid"] not in rids):
                continue
            if key == "rounds":
                d["also"], d["named"] = json.loads(d["also"]), json.loads(d["named"])
            pages[d["loop_id"]][key].append(d)
    db.close()
    return pages


def sqlite3_open(path):
    import sqlite3
    return sqlite3.connect(f"file:{path}?mode=ro", uri=True)


def write_page(db, page):
    h = page["head"]
    db.execute("INSERT INTO loop (loop_id, cid, family, band, basis, label, n_reports, n_recent, confidence, rounds, scope, changed_on, n_level) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)",
               (h["loop_id"], h["cid"], h["family"], h["band"], h["basis"], h["label"], h["n_reports"], h["n_recent"], h["confidence"], h["rounds"], h["scope"], h["changed_on"], h["n_level"]))
    db.executemany("INSERT INTO loop_stage VALUES (?, ?, ?, ?, ?)", [(h["loop_id"], s["pos"], s["stage"], s["seen"], s["minutes"]) for s in page["stages"]])
    db.executemany("INSERT INTO loop_round VALUES (?, ?, ?, ?, ?, ?, ?, ?)", [(h["loop_id"], r["stage"], r["pos"], r["kind"], r["per_loop"], r["minutes"], json.dumps(r["also"]), json.dumps(r["named"])) for r in page["rounds"]])
    db.executemany("INSERT INTO loop_question VALUES (?, ?, ?, ?, ?)", [(h["loop_id"], q["stage"], q["kind"], q["rid"], q["n"]) for q in page["questions"]])
    db.executemany("INSERT INTO loop_theme VALUES (?, ?, ?)", [(h["loop_id"], t["theme_id"], t["n"]) for t in page["themes"]])


# --- the build ---------------------------------------------------------------------------------------------------------------

def label_of(company, family, band, ladder, taxonomy, company_name):
    families = {w["id"]: w["name"] for w in taxonomy["role_families"]}
    bands = {w["id"]: w["name"] for w in taxonomy["level_bands"]}
    if family and band:
        return ladder.get((company, family, band)) or f"{families[family]}, {bands[band].lower()}"
    if family:
        return f"{families[family]}, all levels"
    return "All roles"   # the company is named beside it wherever it shows (a plan's name, the company page)


def compute(facts, taxonomy, tiers, ladder, company_ids, rid, now, today, previous):
    """The pages for this week as {loop_id: page}. company_ids is {company id: (cid, name)}, rid {question id: rid}. `previous` is last week's pages."""
    stage_order = [w["id"] for w in taxonomy["stages"]]
    since = rank.month_back(now, SHAPE_MONTHS)
    groups = Groups(facts)
    by_report = collections.defaultdict(list)
    for key, pos, question, kind, month, vague in facts.sightings:
        by_report[key].append((pos, question, kind, month, vague))
    themes_by_report = collections.defaultdict(list)
    for key, theme in facts.themes:
        themes_by_report[key].append(theme)
    tier_of = lambda n: next(t for t in tiers if n >= t["min"])
    keys = set()
    for company, reports in groups.company.items():
        if tier_of(len(reports))["shown"]:
            keys.add((company, None, None))
    for (company, family), reports in groups.family.items():
        if tier_of(len(reports))["shown"]:
            keys.add((company, family, None))
    for (company, family, band), reports in groups.level.items():
        if tier_of(len(reports))["shown"]:
            keys.add((company, family, band))
    pages = {}
    for company, family, band in sorted(keys, key=lambda k: tuple(x or "" for x in k)):
        chain = groups.chain(company, family, band)
        prior = previous.get(page_id(company, family, band))
        # The figures come from the first group in the chain with enough whole loops; a page that had its own keeps them a little longer.
        enough = KEEP_FULL if prior and prior["head"]["basis"] == "reports" and prior["head"]["scope"] == chain[0][0] else MIN_FULL
        own = figures(chain[0][1], since, enough)
        scope, group, fig = chain[0][0], chain[0][1], own
        if own["whole"] < enough:
            for scope, group in chain[1:]:
                fig = figures(group, since)
                if fig["whole"] >= MIN_FULL:
                    break
            else:   # not even the whole company has enough: the page keeps what its own group says and shows no figure it can't stand behind
                scope, group, fig = chain[0][0], chain[0][1], own
        tier = tier_of(fig["n_reports"])
        minimum = 2 if fig["n_reports"] >= 20 else 1
        stages = [s for s in stage_order if s in fig["stages"]]
        page = {"head": {"loop_id": page_id(company, family, band), "cid": company_ids[company][0], "family": family, "band": band, "basis": "reports",
                         "label": label_of(company, family, band, ladder, taxonomy, company_ids[company][1]), "n_reports": fig["n_reports"], "n_recent": fig["n_recent"],
                         "confidence": 1 if tier["early"] else 2, "rounds": fig["rounds"], "scope": scope, "changed_on": today,
                         "n_level": len(chain[0][1])},
                "stages": [{"pos": i, "stage": s, "seen": fig["stages"][s]["seen"], "minutes": fig["stages"][s]["minutes"]} for i, s in enumerate(stages)],
                "rounds": [{"stage": s, "pos": j, "kind": row["kind"], "per_loop": row["per_loop"], "minutes": row["minutes"], "also": row["also"], "named": row["named"]}
                           for s in stages for j, row in enumerate(fig["kinds"].get(s, []))],
                "questions": [], "themes": []}
        for (stage, kind), qs in sorted(questions_of(group, by_report, now, minimum).items()):
            if stage in stages:
                page["questions"] += [{"stage": stage, "kind": kind, "rid": rid[q], "n": n} for q, n in qs]
        page["themes"] = [{"theme_id": t, "n": n} for t, n in themes_of(group, themes_by_report, minimum)]
        if keep_old(prior, page):
            page = prior
        pages[page["head"]["loop_id"]] = page
    return pages


def without_ids(page):
    """A page as the file describes it: read back from a shard, its rows also carry the page's id, which the file never has."""
    return {k: ([{c: v for c, v in row.items() if c != "loop_id"} for row in rows] if k != "head" else rows) for k, rows in page.items()}


def contributed(root, taxonomy, ladder, company_ids, rid, today, taken, previous):
    """Pages from catalog/loops/<company>.yaml for a key with no computed page. Counts stay NULL: the file holds none."""
    pages = {}
    for path in sorted((Path(root) / "catalog/loops").glob("*.yaml")):
        tree = yaml.safe_load(path.read_text())
        company = tree["company"]
        if company not in company_ids:
            continue
        for page in tree["pages"]:
            family, band = page.get("family"), page.get("band")
            lid = page_id(company, family, band)
            if lid in taken:
                continue          # a computed page wins, and the file stays in git unused
            scope = "level" if band else "family" if family else "company"
            built = {"head": {"loop_id": lid, "cid": company_ids[company][0], "family": family, "band": band, "basis": "contributed",
                              "label": label_of(company, family, band, ladder, taxonomy, company_ids[company][1]), "n_reports": None, "n_recent": None, "confidence": None,
                              "rounds": None, "scope": scope, "changed_on": today, "n_level": None},
                     "stages": [], "rounds": [], "questions": [], "themes": []}
            for i, stage in enumerate(page["stages"]):
                built["stages"].append({"pos": i, "stage": stage["stage"], "seen": None, "minutes": stage.get("minutes")})
                for j, rnd in enumerate(stage.get("rounds", [])):
                    named = [{"id": rnd["named"]}] if "named" in rnd else []
                    built["rounds"].append({"stage": stage["stage"], "pos": j, "kind": rnd["kind"], "per_loop": None, "minutes": rnd.get("minutes"), "also": [], "named": named})
                    built["questions"] += [{"stage": stage["stage"], "kind": rnd["kind"], "rid": rid[q], "n": None} for q in rnd.get("questions", []) if q in rid]
            old = previous.get(lid)
            if old and old["head"]["basis"] == "contributed" and without_ids({**old, "head": {**old["head"], "changed_on": today}}) == without_ids(built):
                built["head"]["changed_on"] = old["head"]["changed_on"]       # the file didn't change, so neither does the date
            pages[lid] = built
    return pages


def build(db, facts, root, taxonomy, tiers, companies, rid, now, today, previous_path, carry=False):
    """Writes the loop tables. Returns the pages written, as plain data, for the list engine.

    With carry, and last week's pages to carry, they are written as they were (less questions the catalog lost): an hourly or daily run."""
    company_ids = companies
    ladder = ladder_labels(root)
    previous = read_previous(previous_path, set(rid.values()))
    if carry and previous:
        for lid in sorted(previous):
            write_page(db, previous[lid])
        return previous
    pages = compute(facts, taxonomy, tiers, ladder, companies, rid, now, today, previous) if facts else {}
    pages.update(contributed(root, taxonomy, ladder, company_ids, rid, today, set(pages), previous))
    for lid in sorted(pages):
        write_page(db, pages[lid])
    return pages
