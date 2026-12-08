"""The evidence file read into memory for the Loop and list engines. Read only; ids the catalog doesn't know are left out, as in the shards."""
import collections, sqlite3
from dataclasses import dataclass, field


@dataclass
class Report:
    key: str
    company: str
    family: str
    band: str
    month: str
    rounds: list = field(default_factory=list)   # [Round], in order


@dataclass
class Round:
    pos: int
    stage: str
    minutes: int
    named: str
    kinds: frozenset


class Facts:
    """reports {key: Report}; sightings [(key, pos, question, kind, month, vague)]; themes [(key, theme)]; tags {(company, question): (window, band)};
    pairs {(company, question): [(month, vague)]}, the sightings that count for rank."""

    def __init__(self, path, questions, companies, families, bands, stages, former=None, company_former=None):
        """`former` is {old question id: the id that kept it}. A sighting or a tag on an old id is the kept question's, as in the counts,
        and a report that names both counts the question once.
        `company_former` does the same for a company id folded into another."""
        from model import freshest_tags
        former = former or {}
        company_former = company_former or {}
        e = sqlite3.connect(f"file:{path}?mode=ro", uri=True)
        self.reports = {}
        for key, company, family, band, month in e.execute("SELECT report_key, company_id, family, band, on_month FROM e_report ORDER BY report_key"):
            company = company_former.get(company, company)
            if company in companies:
                self.reports[key] = Report(key, company, family if family in families else None, band if band in bands else None, month)
        kinds = collections.defaultdict(set)
        for key, pos, kind in e.execute("SELECT report_key, pos, kind FROM e_round_kind"):
            kinds[(key, pos)].add(kind)
        for key, pos, stage, minutes, named in e.execute("SELECT report_key, pos, stage, minutes, named FROM e_round ORDER BY report_key, pos"):
            r = self.reports.get(key)
            if r:
                # A team-match call is its own stage, whatever the report called the step.
                stage = "team-match" if named == "team-match" and "team-match" in stages else stage
                r.rounds.append(Round(pos, stage if stage in stages else "loop", minutes, named, frozenset(kinds[(key, pos)])))
        self.sightings, self.pairs = [], collections.defaultdict(list)
        found = collections.defaultdict(list)
        for key, pos, question, kind, month, vague in e.execute("SELECT report_key, pos, question_id, kind, on_month, vague FROM e_sighting ORDER BY report_key, COALESCE(pos, -1), question_id"):
            if key in self.reports and former.get(question, question) in questions:
                found[(key, former.get(question, question))].append((key, pos, former.get(question, question), kind, month, vague, question in former))
        for rows in found.values():
            if any(row[6] for row in rows):          # the old id and the one that kept it in one report: one sighting, the earliest
                rows[:] = [min(rows, key=lambda row: (row[1] is None, row[1] or 0))]
        for key, pos, question, kind, month, vague, _ in sorted((row for rows in found.values() for row in rows), key=lambda row: (row[0], -1 if row[1] is None else row[1], row[2])):
            self.sightings.append((key, pos, question, kind, month, vague))
            self.pairs[(self.reports[key].company, question)].append((month, vague))
        self.themes = [(k, t) for k, t in e.execute("SELECT report_key, theme_id FROM e_theme ORDER BY report_key, theme_id") if k in self.reports]
        self.tags = {pair: tag for pair, tag in sorted(freshest_tags([(company_former.get(c, c), q, w, b) for c, q, w, b in e.execute("SELECT company_id, question_id, window, band FROM e_tag ORDER BY company_id, question_id")], former).items())
                     if pair[0] in companies and pair[1] in questions}
        e.close()
