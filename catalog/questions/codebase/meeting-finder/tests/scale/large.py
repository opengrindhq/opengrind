"""The scale phase's large tests. Each takes the shared seeded `rng` and returns one test's calls and inputs."""
from datetime import date, timedelta

YEAR_START = date(2026, 1, 1)
DAYS = 365

# Each team shares roughly the same hours, so a group drawn from one team usually has time in common.
TEAM_HOURS = [
    [("09:00", "17:00"), ("08:30", "16:30"), ("09:30", "18:00")],
    [("08:00", "16:00"), ("07:30", "15:30"), ("09:00", "17:00")],
    [("10:00", "18:30"), ("09:00", "17:00"), ("11:00", "19:00")],
    [("22:00", "06:00"), ("21:00", "05:00"), ("23:00", "07:30")],
    [("14:00", "22:00"), ("13:00", "21:30"), ("15:00", "23:30")],
]


class _Story:
    def __init__(self):
        self.calls, self.inputs = ["Scheduler"], [[]]

    def __getattr__(self, name):
        def call(*args):
            self.calls.append(name)
            self.inputs.append(list(args))
        return call

    def args(self):
        return {"calls": self.calls, "inputs": self.inputs}


def _minutes(hhmm):
    return int(hhmm[:2]) * 60 + int(hhmm[3:])


def _at(day, minute):
    """The text of a minute counted from the start of the given day; it may run into later days."""
    moment = day + timedelta(days=minute // 1440)
    minute %= 1440
    return f"{moment.isoformat()} {minute // 60:02d}:{minute % 60:02d}"


def _line(day, start, end):
    """One export line. The end keeps its date only when it falls on a later day."""
    first, last = _at(day, start), _at(day, end)
    return f"{first} to {last[11:] if first[:10] == last[:10] else last}"


def _calendar(rng, hours, per_day):
    """A year of meetings inside the working hours, a few days away, and a busy evening now and then."""
    start, end = _minutes(hours[0]), _minutes(hours[1])
    length = (end - start) % 1440
    lines = []
    for d in range(DAYS):
        day = YEAR_START + timedelta(days=d)
        if day.weekday() >= 5 and rng.int(1, 10) > 1:
            continue
        if rng.int(1, 60) == 1:
            lines.append(_line(day, start - 60, start + length + rng.int(1, 3) * 1440))
            continue
        for _ in range(rng.int(per_day[0], per_day[1])):
            at = start + rng.int(0, length // 15 - 1) * 15
            lines.append(_line(day, at, at + rng.int(1, 8) * 15))
    return "\n".join(lines) + "\n"


def _team_members(rng, teams, size, spill):
    """Distinct people from one team, and now and then one from another."""
    team = teams[rng.int(0, len(teams) - 1)]
    group = rng.sample(team, min(size, len(team)))
    if rng.int(1, 100) <= spill:
        other = teams[rng.int(0, len(teams) - 1)]
        group.append(other[rng.int(0, len(other) - 1)])
    return group


def _moment(rng):
    day = YEAR_START + timedelta(days=rng.int(0, DAYS - 20))
    return day, rng.int(0, 95) * 15


def year_for_many(rng):
    """60 people in ten teams, each with a year of meetings, then 30,000 questions with new busy times among them."""
    s = _Story()
    teams = []
    for t in range(10):
        hours = TEAM_HOURS[t % len(TEAM_HOURS)]
        team = []
        for k in range(6):
            name = f"t{t}p{k}"
            chosen = hours[rng.int(0, len(hours) - 1)]
            if chosen != ("09:00", "17:00"):
                s.set_hours(name, *chosen)
            s.add_calendar(name, _calendar(rng, chosen, (6, 12)))
            team.append(name)
        teams.append(team)
    for _ in range(30_000):
        kind = rng.int(1, 100)
        day, minute = _moment(rng)
        if kind <= 45:
            group = _team_members(rng, teams, rng.int(3, 6), 20)
            s.earliest(group, rng.int(2, 8) * 15, _at(day, minute), _at(day, minute + 14 * 1440))
        elif kind <= 65:
            group = _team_members(rng, teams, rng.int(2, 5), 10)
            s.free_slots(group, _at(day, 0), _at(day, 1440))
        elif kind <= 95:
            group = _team_members(rng, teams, rng.int(4, 6), 30)
            s.earliest_quorum(group, len(group) - rng.int(1, 2), rng.int(2, 4) * 15, _at(day, minute), _at(day, minute + 3 * 1440))
        else:
            team = teams[rng.int(0, len(teams) - 1)]
            at = minute + rng.int(0, 7) * 1440
            s.add_busy(team[rng.int(0, len(team) - 1)], _at(day, at), _at(day, at + rng.int(1, 12) * 15))
    return s.args()


def long_leave(rng):
    """Twelve people with a year of meetings. Two are away for months; most questions can't be answered before they're back."""
    s = _Story()
    people = [f"p{k}" for k in range(12)]
    for name in people:
        s.add_calendar(name, _calendar(rng, ("09:00", "17:00"), (1, 3)))
    s.add_busy("p0", "2026-01-05 00:00", "2026-07-01 00:00")
    s.add_calendar("p1", "".join(f"{_at(YEAR_START + timedelta(days=d), 0)} to {_at(YEAR_START + timedelta(days=d + 1), 0)}\n"
                                 for d in range(30, 200)))
    for _ in range(1_000):
        away = ["p0", "p1"][rng.int(0, 1)]
        group = [away] + rng.sample(people[2:], rng.int(1, 3))
        day = YEAR_START + timedelta(days=rng.int(5, 60))
        minutes = rng.int(2, 8) * 15
        if rng.int(1, 4) == 1:
            s.earliest_quorum(group, len(group), minutes, _at(day, rng.int(0, 95) * 15), "2026-12-31 00:00")
        else:
            s.earliest(group, minutes, _at(day, rng.int(0, 95) * 15), "2026-12-31 00:00")
    return s.args()
