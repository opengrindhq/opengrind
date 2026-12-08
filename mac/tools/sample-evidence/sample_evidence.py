"""Writes made-up evidence files (the older static JSON files: per-question counts, companies, the feed) into a data root, for looking at
the app's screens before real evidence exists. Never point it at your real data folder.

    python3 mac/tools/sample-evidence/sample_evidence.py /tmp/og-sample
    open mac/build/OpenGrind.app --args --data-root=/tmp/og-sample

The app reads <root>/catalog/ before its bundled snapshot, so the files land there. Everything
is random but seeded, so screenshots are repeatable.
"""
import json, random, sys
from datetime import date, datetime, timedelta, timezone
from pathlib import Path

root = Path(sys.argv[1]).expanduser()
out = root / "catalog" / "evidence"
(out / "q").mkdir(parents=True, exist_ok=True)
rnd = random.Random(7)
today = date.today()

QUESTIONS = ["best-time-to-buy-and-sell-stock", "coin-change", "coin-change-ii", "container-with-most-water",
             "kth-largest-element-in-a-stream", "trapping-rain-water"]
COMPANIES = ["amazon", "microsoft", "google", "meta", "bloomberg", "goldman-sachs", "flipkart", "uber", "adobe", "apple"]
ROUNDS = ["online-assessment", "phone", "coding", "coding", "coding"]
LEVELS = ["SDE I", "SDE II", "Senior", "L4", "L5"]
PLACES = ["Bengaluru", "Hyderabad", "Seattle", "London", "Redmond", None]
VARIANTS = [None, None, None, "values arrive as a stream", "return the indices too", "with a budget of k operations"]


def month(d):
    return d.strftime("%Y-%m")


sightings = {q: [] for q in QUESTIONS}
experiences = []
for exp_id in range(1, 19):
    company = rnd.choice(COMPANIES)
    when = today - timedelta(days=rnd.randint(1, 300))
    rounds = []
    for pos in range(1, rnd.randint(2, 5)):
        kind = rnd.choice(ROUNDS) if pos < 4 else "behavioral"
        qs = []
        if kind != "behavioral":
            for q in rnd.sample(QUESTIONS, rnd.choice([1, 1, 2])):
                v = rnd.choice(VARIANTS)
                qs.append({"id": q, "variant": v})
                sightings[q].append({"company": company, "date": when.isoformat(), "precision": "day", "round": kind,
                                     "roundPosition": pos, "level": rnd.choice(LEVELS), "location": rnd.choice(PLACES),
                                     "variant": v, "experience": exp_id})
            if rnd.random() < 0.15:
                qs.append({"title": "Schedule Deliveries in Time Windows", "description": "Deliveries have [start, end] windows and one truck; deliver as many on time as possible."})
        rounds.append({"position": pos, "kind": kind, "minutes": rnd.choice([45, 60]),
                       "notes": "Wanted working code and a dry run on a small case." if rnd.random() < 0.4 else None, "questions": qs})
    experiences.append({"id": exp_id, "company": company, "role": "Software engineer", "level": rnd.choice(LEVELS),
                        "location": rnd.choice(PLACES), "date": when.isoformat(), "precision": rnd.choice(["day", "month"]),
                        "outcome": rnd.choice(["offer", "rejected", "waiting", None]),
                        "notes": "Friendly panel. Clarify the input limits before coding." if rnd.random() < 0.5 else None,
                        "name": rnd.choice([None, None, "sample-dev"]), "helpful": rnd.randint(0, 30),
                        "postedAt": datetime.combine(when + timedelta(days=rnd.randint(0, 6)), datetime.min.time(), timezone.utc).isoformat(),
                        "rounds": rounds})

# Extra sightings with no post behind them (taps), so counts look lived-in.
for q in QUESTIONS:
    for _ in range(rnd.randint(4, 30)):
        when = today - timedelta(days=int(rnd.expovariate(1 / 90)))
        sightings[q].append({"company": rnd.choice(COMPANIES), "date": month(when), "precision": "month", "round": rnd.choice(ROUNDS),
                             "level": rnd.choice(LEVELS), "location": rnd.choice(PLACES), "variant": None, "experience": None})

questions = {}
company_stats = {}
for q, rows in sightings.items():
    rows.sort(key=lambda r: r["date"], reverse=True)
    months, companies = {}, {}
    for r in rows:
        m = r["date"][:7]
        months[m] = months.get(m, 0) + 1
        c = companies.setdefault(r["company"], {"n": 0, "last": r["date"], "months": {}})
        c["n"] += 1
        c["months"][m] = c["months"].get(m, 0) + 1
        s = company_stats.setdefault(r["company"], {"questions": set(), "times": 0, "last": r["date"], "rounds": {}, "experiences": set()})
        s["questions"].add(q)
        s["times"] += 1
        s["last"] = max(s["last"], r["date"])
        s["rounds"][r["round"]] = s["rounds"].get(r["round"], 0) + 1
        if r["experience"]:
            s["experiences"].add(r["experience"])
    questions[q] = {"total": len(rows), "last": rows[0]["date"] if rows else None, "months": months, "companies": companies}
    (out / "q" / f"{q}.json").write_text(json.dumps({"id": q, "sightings": rows}))

now = datetime.now(timezone.utc).isoformat(timespec="seconds")
(out / "questions.json").write_text(json.dumps({"generatedAt": now, "questions": questions}))
(out / "companies.json").write_text(json.dumps({"companies": {
    c: {"questions": len(s["questions"]), "times": s["times"], "last": s["last"], "rounds": s["rounds"], "experiences": len(s["experiences"])}
    for c, s in company_stats.items()}}))
(out / "feed.json").write_text(json.dumps({"experiences": sorted(experiences, key=lambda e: e["postedAt"], reverse=True)}))
lists = {}
for c, size in [("microsoft", 75), ("amazon", 50), ("google", 75), ("meta", 50)]:
    ranked = sorted(QUESTIONS, key=lambda q: -questions[q]["companies"].get(c, {}).get("n", 0))
    members = [{"id": q, "times": questions[q]["companies"][c]["n"]} for q in ranked if c in questions[q]["companies"]]
    lists[f"{c}-{size}"] = {"builtAt": now, "items": members, "added": [m["id"] for m in members[:1]], "dropped": []}
(out / "company-lists.json").write_text(json.dumps({"lists": lists}))
print(f"sample evidence: {sum(len(r) for r in sightings.values())} sightings, {len(experiences)} posts -> {out}")
