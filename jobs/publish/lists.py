"""The list engine: every list is a file in catalog/list-rules/, written weekly.

A file with `groups` or `questions` is a fixed list: its questions are the file's, all Core. With `groups` they keep the file's order; with `questions` there are no groups, and they go easiest first. Every other file is a rule, computed like this:

For each list: candidates -> score -> greedy cover -> order -> Core and Stretch -> stabilize.

  candidates  the questions in the rule's scope. A company list takes the questions the company is known to ask, a report or a tag, that count in
              the rule's window; any other list takes every question of its category or track.
  score       jobs/publish/rank.py. For a company, that company's rank for the question. For everyone, the sum over companies, each capped, so a
              question many companies ask beats one a single company asks a great deal.
  cover       pick one at a time by score, but each pick in a topic that already has picks counts `cover` times less (0.85 by default), so a list
              of 50 doesn't become 50 dynamic programming questions.
  order       `rank`: the order picked. `path`: the taxonomy's order of tracks and topics, easier first. `easiest`: by difficulty, and inside a level by the
              category's file in catalog/study-order/. Questions come and go, so an id the catalog lacks does nothing, and a question not in the file goes last in its level.
  tiers       Core is the first `core` share of the picks (per category, in a mix); the rest is Stretch.
  stabilize   a question enters when it ranks within the list's size and leaves only after it has ranked past 1.25 x the size for two weeks. The day it
              first ranked past is kept on the row (`over_since`). So a list changes a little, on purpose, and list_change says what moved.
"""
import collections, json, os, re, sqlite3
from datetime import date, timedelta
from pathlib import Path

import yaml

import rank
from gates import Stop
from model import number_of

LEAVE_AT = 1.25
LEAVE_AFTER_DAYS = 14
CHANGES_FOR_DAYS = 7         # list_change keeps this week's moves
COMPANY_CAP = 12.0           # one company's share of a question's score for everyone
MAX_ALL = 1000
SCORE_PLACES = rank.SCORE_PLACES   # scores are rounded before they are compared, so two questions equal on paper tie however the sums were ordered
CATEGORY_OF_KIND = None
NOT_IN_STUDY_ORDER = 10**9   # sorts after every place in a file
STUDY_ID = re.compile(r"[a-z0-9]+(-[a-z0-9]+)*")   # catalog/schema/study-order.schema.json's pattern


def known_by_company(facts):
    out = collections.defaultdict(set)
    for company, question in facts.pairs:
        out[company].add(question)
    for company, question in facts.tags:
        out[company].add(question)
    return out


def load_rules(root):
    rules = [yaml.safe_load(p.read_text()) for p in sorted((Path(root) / "catalog/list-rules").glob("*.yaml"))]
    if os.environ.get("OPENGRIND_TESTING") == "1":             # a test's small catalog doesn't hold what the real fixed lists name
        rules = [rule for rule in rules if not is_fixed(rule)]
    return rules


def is_fixed(rule):
    return "groups" in rule or "questions" in rule


def load_study_order(root, categories=None):
    """{category: {question id: its place in the file}}. A category with no file has no places.

    A bad file stops the run, as jobs/verify/formats.py would: the Publisher doesn't run that check on every build, and a file read wrong would
    quietly reorder lists (an id listed twice would take its last place)."""
    out = {}
    for p in sorted((Path(root) / "catalog/study-order").glob("*.yaml")):
        where = f"catalog/study-order/{p.name}"
        try:
            ids = yaml.safe_load(p.read_text())
        except yaml.YAMLError as e:
            raise Stop(f"{where} is not YAML: {str(e)[:120]}")
        if categories is not None and p.stem not in categories:
            raise Stop(f"{where} is named for no category")
        if not isinstance(ids, list) or not ids:
            raise Stop(f"{where} must be a list of question ids, one or more")
        bad = [q for q in ids if not isinstance(q, str) or not STUDY_ID.fullmatch(q)]
        if bad:
            raise Stop(f"{where} holds {bad[0]!r}, which is not a question id")
        twice = sorted(q for q, n in collections.Counter(ids).items() if n > 1)
        if twice:
            raise Stop(f"{where} lists {', '.join(twice[:5])} more than once")
        out[p.stem] = {q: i for i, q in enumerate(ids)}
    return out


def easiest(info, study):
    """The sort key of the `easiest` order."""
    return (info["difficulty"], study.get(info["category"], {}).get(info["id"], NOT_IN_STUDY_ORDER), info["id"])


def mix_of(page, kind_category):
    """The share of a plan for each category, from the loop stage's rounds per loop (or, for a contributed page, its rounds)."""
    weight = collections.Counter()
    for r in page["rounds"]:
        if r["stage"] != "loop":
            continue
        category = kind_category.get(r["kind"])
        if category:
            weight[category] += r["per_loop"] if r["per_loop"] is not None else 1.0
    total = sum(weight.values())
    return {c: w / total for c, w in sorted(weight.items())} if total else {}


class Engine:
    def __init__(self, db, facts, taxonomy, now, today, rid_of, study=None):
        self.facts, self.now, self.today, self.study = facts, now, today, study or {}
        self.questions = {}
        for rid, qid, category, track, topic, difficulty in db.execute("SELECT rid, id, category_id, track_id, topic_id, difficulty FROM question ORDER BY rid"):
            self.questions[qid] = {"rid": rid, "id": qid, "category": category, "track": track, "topic": topic, "difficulty": difficulty}
        self.company_name = {cid: name for cid, name in db.execute("SELECT id, name FROM company")}
        self.cid = {i: c for c, i in db.execute("SELECT cid, id FROM company")}
        self.tracks = {}
        self.track_order, self.topic_order, self.category_order = {}, {}, {}
        for ci, c in enumerate(taxonomy["categories"]):
            self.category_order[c["id"]] = ci
            self.category_name = getattr(self, "category_name", {}) | {c["id"]: c["name"]}
            for t in c["tracks"]:
                self.track_order[t["id"]] = len(self.track_order)
                self.tracks[t["id"]] = {"name": t["name"], "category": c["id"]}
                for k in t["topics"]:
                    self.topic_order[f"{t['id']}/{k}"] = len(self.topic_order)
        self.topic_name = {t_id: name for t_id, name in db.execute("SELECT id, name FROM topic")}
        self.kind_category = {w["id"]: w.get("category") for w in taxonomy["round_kinds"]}
        self.known = known_by_company(facts)
        self._global = {}
        self._level = None

    # --- scores ------------------------------------------------------------------------------------------------------------
    def pair_score(self, company, question, window, level=None):
        total = rank.score(self.facts.pairs.get((company, question), ()), self.facts.tags.get((company, question)), self.now, window)
        if level:
            total += sum(rank.report_weight(m, self.now, v) for m, v in self.level_pairs().get((company, *level, question), ())
                         if window == "all" or m >= rank.month_back(self.now, rank.WINDOW_MONTHS[window]))
        return round(total, SCORE_PLACES)

    def level_pairs(self):
        if self._level is None:
            self._level = collections.defaultdict(list)
            for key, pos, question, kind, month, vague in self.facts.sightings:
                r = self.facts.reports[key]
                if r.family and r.band:
                    self._level[(r.company, r.family, r.band, question)].append((month, vague))
        return self._level

    def global_scores(self, window):
        if window not in self._global:
            out = collections.Counter()
            for company, question in sorted(set(self.facts.pairs) | set(self.facts.tags)):   # sorted: a float sum depends on its order, and a set's order depends on the run
                out[question] += min(self.pair_score(company, question, window), COMPANY_CAP)
            self._global[window] = {q: round(v, SCORE_PLACES) for q, v in out.items()}
        return self._global[window]

    # --- one list ----------------------------------------------------------------------------------------------------------
    def candidates(self, spec, level=None):
        scope = spec.get("scope") or {}
        window = spec.get("window", "all")
        out = []
        if scope.get("company"):
            company = scope["company"]
            for q in sorted(self.known.get(company, ())):
                info = self.questions.get(q)
                if info is None or not self.in_scope(info, scope):
                    continue
                s = self.pair_score(company, q, window, level)
                if s > 0:
                    out.append((info, s))
        else:
            scores = self.global_scores(window)
            for q, info in sorted(self.questions.items()):
                if self.in_scope(info, scope):
                    out.append((info, scores.get(q, 0.0)))
        return out

    @staticmethod
    def in_scope(info, scope):
        return (not scope.get("category") or info["category"] in scope["category"]) and (not scope.get("track") or info["track"] in scope["track"])

    def pick(self, cands, size, cover):
        """Greedy cover: [(info, gain)] in the order picked, at most `size`."""
        left = sorted(cands, key=lambda c: (-c[1], c[0]["difficulty"], c[0]["id"]))
        per_topic, out = collections.Counter(), []
        while left and len(out) < size:
            best, best_gain = None, -1.0
            for i, (info, s) in enumerate(left):
                gain = s * cover ** per_topic[info["topic"]]
                if gain > best_gain + 1e-12:
                    best, best_gain = i, gain
            info, s = left.pop(best)
            per_topic[info["topic"]] += 1
            out.append((info, s))
        return out

    def select(self, spec, level=None, mix=None):
        """(picks at the list's size, picks at 1.25 x the size), each [(info, score)] in pick order, and Core ids."""
        cands = self.candidates(spec, level)
        size = spec.get("size", 50)
        size = min(len(cands), MAX_ALL) if size == "all" else size
        cover = spec.get("cover", 0.85)
        results = []
        for n in (size, -(-size * 125 // 100)):
            if mix:
                quota = {c: round(n * w) for c, w in mix.items()}
                picks = []
                for category, q in quota.items():
                    picks += [p for p in self.pick([c for c in cands if c[0]["category"] == category], q, cover)]
                results.append(picks)
            else:
                results.append(self.pick(cands, n, cover))
        core_share = spec.get("core", 0.6)
        core = set()
        by_category = collections.defaultdict(list)
        for info, _ in results[0]:
            by_category[info["category"] if mix else ""].append(info["id"])
        for ids in by_category.values():
            core |= set(ids[:max(1, -(-int(len(ids) * core_share * 100) // 100))]) if core_share < 1 else set(ids)
        return results[0], results[1], core


def stabilize(entrants, kept_zone, previous, today):
    """previous: {rid: over_since or None} for last week's members. Returns ({rid: over_since or None} for this week's, adds, drops).

    entrants: rids ranking within the list's size. kept_zone: rids within 1.25 x the size. A member stays while it is in the kept zone; past it, the day
    it first was past is kept, and it leaves 14 days after."""
    now_members = {}
    for rid, since in previous.items():
        if rid in kept_zone:
            now_members[rid] = None
        else:
            first = since or today
            if (date.fromisoformat(today) - date.fromisoformat(first)).days < LEAVE_AFTER_DAYS:
                now_members[rid] = first
    for rid in entrants:
        now_members.setdefault(rid, None)
    adds = sorted(set(now_members) - set(previous))
    drops = sorted(set(previous) - set(now_members))
    return now_members, adds, drops


def merge_changes(previous, adds, drops, today):
    """list_change for a list: the moves of the last CHANGES_FOR_DAYS days, and this run's. [(rid, change, on_date)]

    A run on a day that already has a build (a rerun) diffs against that build, not against the day before, so the moves that build made today
    are kept; a move that undoes one of them cancels it."""
    recent = [c for c in previous if (date.fromisoformat(today) - date.fromisoformat(c[2])).days < CHANGES_FOR_DAYS]
    moves = [(r, "add") for r in adds] + [(r, "drop") for r in drops]
    opposite = {"add": "drop", "drop": "add"}
    earlier = {(r, c) for r, c, on in recent if on == today}
    cancel = {(r, c) for r, c in moves if (r, opposite[c]) in earlier}           # this move undoes one that was made earlier today
    return ([c for c in recent if not (c[2] == today and (c[0], opposite[c[1]]) in cancel)]
            + [(r, c, today) for r, c in moves if (r, c) not in cancel])


def read_previous(path, rids):
    """{list id: {"built_on", "items": {rid: (tier, over_since)}, "order": [rid], "changes": [(rid, change, on_date)]}}"""
    if not path:
        return {}
    db = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
    out = {}
    lid_of = {}
    for lid, lid_text, built_on in db.execute("SELECT lid, id, built_on FROM list"):
        lid_of[lid] = lid_text
        out[lid_text] = {"built_on": built_on, "items": {}, "order": [], "changes": []}
    cols = {c[1] for c in db.execute("PRAGMA table_info(list_item)")}
    over = "over_since" if "over_since" in cols else "NULL"
    for lid, rid, tier, since in db.execute(f"SELECT lid, rid, tier, {over} FROM list_item ORDER BY lid, pos"):
        if lid in lid_of and rid in rids:
            out[lid_of[lid]]["items"][rid] = (tier, since)
            out[lid_of[lid]]["order"].append(rid)
    for lid, rid, change, on in db.execute("SELECT lid, rid, change, on_date FROM list_change ORDER BY lid, on_date, change, rid"):
        if lid in lid_of and rid in rids:
            out[lid_of[lid]]["changes"].append((rid, change, on))
    db.close()
    return out


def expand(rules, engine, loop_pages, company_ids, ladder_name):
    """Every concrete list as a spec dict with an id. Templates (`each`) become one list per company, loop page or track."""
    specs, explicit_ids = [], {r["id"] for r in rules if "each" not in r}
    for rule in rules:
        each = rule.get("each")
        if not each:
            specs.append(dict(rule))
            continue
        if each == "company":
            minimum = rule.get("when", {}).get("questions", 20)
            for company in sorted(engine.known):
                if company not in company_ids or len(engine.known[company]) < minimum:
                    continue
                name = company_ids[company][1]
                specs.append({**{k: v for k, v in rule.items() if k not in ("each", "when", "id", "name")},
                              "id": rule["id"].format(company=company), "name": rule["name"].format(company=name),
                              "scope": {**(rule.get("scope") or {}), "company": company}})
        elif each == "loop":
            for lid in sorted(loop_pages):
                page = loop_pages[lid]["head"]
                company = next(c for c, (cid, _) in company_ids.items() if cid == page["cid"])
                key = "--".join(x for x in (company, page["family"], page["band"]) if x)   # a slug holds no double hyphen, so two pages can't make the same key
                specs.append({**{k: v for k, v in rule.items() if k not in ("each", "id", "name")},
                              "id": rule["id"].format(key=key), "name": rule["name"].format(company=company_ids[company][1], label=page["label"]),
                              "scope": {"company": company}, "level": (page["family"], page["band"]), "page": lid})
        elif each == "track":
            minimum = rule.get("when", {}).get("questions", 1)
            sizes = collections.Counter(q["track"] for q in engine.questions.values())
            for track, info in engine.tracks.items():
                if info["category"] in (rule.get("scope") or {}).get("category", [info["category"]]) and track not in rule.get("except", ()) and sizes[track] >= minimum:
                    specs.append({**{k: v for k, v in rule.items() if k not in ("each", "when", "except", "id", "name")},
                                  "id": rule["id"].format(track=track), "name": rule["name"].format(track=info["name"]),
                                  "scope": {**(rule.get("scope") or {}), "track": [track]}, "track": track})
        else:
            raise Stop(f"list rule {rule['id']}: each: {each} is not company, loop or track")
    seen = collections.Counter(s["id"] for s in specs)
    dup = [i for i, n in seen.items() if n > 1]
    if dup:
        raise Stop(f"two list rules make the list {dup[0]}")
    return specs


def carry_over(db, path, rids):
    """Last week's lists as they were, less questions the catalog no longer has. Returns [(id, n)]."""
    old = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
    cols = {c[1] for c in old.execute("PRAGMA table_info(list_item)")}
    over = "over_since" if "over_since" in cols else "NULL"
    items = [r for r in old.execute(f"SELECT lid, pos, rid, gid, tier, {over} FROM list_item ORDER BY lid, pos") if r[2] in rids]
    count = collections.Counter(r[0] for r in items)
    lists = [r for r in old.execute("SELECT lid, id, name, description, kind, cid, family, band, category_id, n, built_on FROM list ORDER BY lid") if count[r[0]]]
    keep = {r[0] for r in lists}
    db.executemany("INSERT INTO list VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", [(*r[:9], count[r[0]], r[10]) for r in lists])
    db.executemany("INSERT INTO list_group VALUES (?, ?, ?, ?, ?)", [r for r in old.execute("SELECT gid, lid, parent, pos, name FROM list_group ORDER BY gid") if r[1] in keep])
    db.executemany("INSERT INTO list_item VALUES (?, ?, ?, ?, ?, ?)", [r for r in items if r[0] in keep])
    db.executemany("INSERT INTO list_change VALUES (?, ?, ?, ?)", [r for r in old.execute("SELECT lid, rid, change, on_date FROM list_change") if r[0] in keep and r[1] in rids])
    old.close()
    return [(r[1], count[r[0]]) for r in lists]


def fixed_rows(spec, engine, prior, today):
    """The rows of a list whose questions are written in its file: (list row, group rows, item rows, change rows)."""
    lid = number_of(f"list/{spec['id']}")
    group_rows, items = [], []

    def known(question):
        info = engine.questions.get(question)
        if info is None:
            raise Stop(f"list {spec['id']} names the question {question}, which the catalog doesn't have")
        return info

    def add(group, parent, path):
        path = (*path, group["name"])
        gid = number_of(f"list/{spec['id']}/group/{'/'.join(path)}")
        group_rows.append((gid, lid, parent, len(group_rows), group["name"]))
        for question in group.get("questions", ()):
            items.append((lid, len(items), known(question["id"])["rid"], gid, 1, None))
        for child in group.get("groups", ()):
            add(child, gid, path)
    for group in spec.get("groups", ()):
        add(group, None, ())
    if "questions" in spec:
        for info in sorted((known(q["id"]) for q in spec["questions"]), key=lambda i: easiest(i, engine.study)):
            items.append((lid, len(items), info["rid"], None, 1, None))
    rids = [row[2] for row in items]
    same = prior and prior["order"] == rids and all(tier == 1 for tier, _ in prior["items"].values())
    adds, drops = (sorted(set(rids) - set(prior["items"])), sorted(set(prior["items"]) - set(rids))) if prior else ([], [])
    list_row = (lid, spec["id"], spec["name"], spec.get("description", ""), spec["kind"], None, None, None, spec["scope"]["category"][0], len(items), prior["built_on"] if same else today)
    changes = [(lid, r, c, on) for r, c, on in merge_changes(prior["changes"] if prior else [], adds, drops, today)]
    return list_row, group_rows, items, changes


def build(db, facts, root, taxonomy, loop_pages, companies, now, today, previous_path, carry=False):
    """Writes list, list_group, list_item and list_change. Returns the lists written, for the report."""
    if carry and previous_path:
        rids = {r[0] for r in db.execute("SELECT rid FROM question")}
        old = sqlite3.connect(f"file:{previous_path}?mode=ro", uri=True)
        held = old.execute("SELECT count(*) FROM list").fetchone()[0]
        old.close()
        if held:
            return carry_over(db, previous_path, rids)
    if not facts:
        return []
    engine = Engine(db, facts, taxonomy, now, today, None, load_study_order(root, {c["id"] for c in taxonomy["categories"]}))
    rid_set = {q["rid"] for q in engine.questions.values()}
    previous = read_previous(previous_path, rid_set)
    rules = load_rules(root)
    specs = expand(rules, engine, loop_pages, companies, None)
    written = []
    group_rows, item_rows, change_rows, list_rows = [], [], [], []
    for spec in specs:
        if is_fixed(spec):
            list_row, groups_of_list, items_of_list, changes = fixed_rows(spec, engine, previous.get(spec["id"]), today)
            list_rows.append(list_row)
            group_rows += groups_of_list
            item_rows += items_of_list
            change_rows += changes
            written.append((spec["id"], len(items_of_list)))
            continue
        level = spec.get("level") if spec.get("level") and (spec["level"][0] and spec["level"][1]) else None
        mix = mix_of(loop_pages[spec["page"]], engine.kind_category) if spec.get("page") else spec.get("mix")
        picks, zone, core = engine.select(spec, level, mix)
        if not picks:
            continue
        prior = previous.get(spec["id"])
        order_index = {info["rid"]: i for i, (info, _) in enumerate(zone)}
        by_rid = {info["rid"]: (info, s) for info, s in zone}
        for info, s in picks:
            by_rid[info["rid"]] = (info, s)
        entrants = [info["rid"] for info, _ in picks]
        if prior:
            members, adds, drops = stabilize(entrants, {info["rid"] for info, _ in zone}, {r: v[1] for r, v in prior["items"].items()}, today)
        else:
            members, adds, drops = {r: None for r in entrants}, [], []
        # Members that stayed past the kept zone aren't in `by_rid` yet; read what the engine knows of them.
        info_of_rid = {q["rid"]: q for q in engine.questions.values()}
        core_rids = {info["rid"] for info, _ in picks if info["id"] in core}
        score_of = {r: by_rid[r][1] if r in by_rid else 0.0 for r in members}
        # order
        infos = [info_of_rid[r] for r in members]
        place_in_tree = {topic: (i, g["name"]) for i, g in enumerate(spec.get("tree", ())) for topic in g["topics"]}
        for info in infos:
            if place_in_tree and info["topic"] not in place_in_tree:
                raise Stop(f"list {spec['id']} has no place in its tree for the topic {info['topic']}")
        if place_in_tree:
            key = lambda i: (place_in_tree[i["topic"]][0], i["difficulty"], order_index.get(i["rid"], 10**6), i["id"])
        elif spec.get("order", "rank") == "easiest":
            key = lambda i: easiest(i, engine.study)
        elif spec.get("order", "rank") == "path":
            key = lambda i: (engine.track_order.get(i["track"], 999), engine.topic_order.get(i["topic"], 999), i["difficulty"], order_index.get(i["rid"], 10**6), i["id"])
        else:
            key = lambda i: (order_index.get(i["rid"], 10**6), -score_of[i["rid"]], i["id"])
        ordered = sorted(infos, key=key)
        group_by = spec.get("group", "none")
        groups = {}          # path tuple -> (gid, parent gid, pos, name)
        lid = number_of(f"list/{spec['id']}")

        def group_of(info):
            if group_by == "none" and not place_in_tree:
                return None
            path = []
            if place_in_tree:
                name = place_in_tree[info["topic"]][1]
                path = [("tree", name, name)]
            elif group_by == "topic-only":
                path = [("topic", info["topic"], engine.topic_name.get(info["topic"], info["topic"]))]
            elif group_by == "category":
                path = [("category", info["category"], engine.category_name[info["category"]])]
            else:
                path = [("track", info["track"], engine.tracks[info["track"]]["name"])]
                if group_by == "topic":
                    path.append(("topic", info["topic"], engine.topic_name.get(info["topic"], info["topic"])))
            parent = None
            for kind, ident, name in path:
                k = (kind, ident)
                if k not in groups:
                    groups[k] = (number_of(f"list/{spec['id']}/{kind}/{ident}"), parent, len(groups), name)
                parent = groups[k][0]
            return parent
        placed = [(info, group_of(info)) for info in ordered]
        if group_by != "none" or place_in_tree:
            # groups are contiguous, in the order they first appear; for a rank list that is by the best member
            first = {}
            for i, (info, g) in enumerate(placed):
                first.setdefault(g, i)
            if spec.get("order", "rank") == "rank":
                placed.sort(key=lambda p: (first[p[1]], 0))
        items = [(pos, info["rid"], g, 1 if info["rid"] in core_rids else 2, members[info["rid"]]) for pos, (info, g) in enumerate(placed)]
        old_order = prior["order"] if prior else None
        old_tiers = {r: prior["items"][r][0] for r in prior["items"]} if prior else {}
        same = prior and old_order == [it[1] for it in items] and old_tiers == {it[1]: it[3] for it in items}
        built_on = prior["built_on"] if same else today
        level_cols = (spec.get("level") or (None, None))
        category_id = (spec.get("scope") or {}).get("category", [None])[0] if len((spec.get("scope") or {}).get("category", [])) == 1 else None
        cid = companies[spec["scope"]["company"]][0] if spec.get("scope", {}).get("company") else None
        list_rows.append((lid, spec["id"], spec["name"], spec.get("description", ""), spec["kind"], cid, level_cols[0], level_cols[1], category_id, len(items), built_on))
        for (kind, ident), (gid, parent, pos, name) in groups.items():
            group_rows.append((gid, lid, parent, pos, name))
        item_rows += [(lid, pos, r, g, tier, since) for pos, r, g, tier, since in items]
        # what changed: this run's moves, and last run's if they are still this week's
        change_rows += [(lid, r, c, on) for r, c, on in merge_changes(prior["changes"] if prior else [], adds, drops, today)]
        written.append((spec["id"], len(items)))
    db.executemany("INSERT INTO list VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", sorted(set(list_rows)))
    db.executemany("INSERT INTO list_group VALUES (?, ?, ?, ?, ?)", sorted(group_rows))
    db.executemany("INSERT INTO list_item VALUES (?, ?, ?, ?, ?, ?)", sorted(item_rows))
    db.executemany("INSERT INTO list_change VALUES (?, ?, ?, ?)", sorted(set(change_rows)))
    return written
