"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_DAY = 100_000


def all_wide(rng):
    # Every event spans the whole calendar, so every event can be attended on a different day.
    return {"events": [[1, MAX_DAY] for _ in range(N)]}


def random_events(rng):
    # Start days spread over the whole calendar; each event lasts up to 21 days.
    events = []
    for _ in range(N):
        start = rng.int(1, MAX_DAY)
        events.append([start, min(MAX_DAY, start + rng.int(0, 20))])
    return {"events": events}


def tight_days(rng):
    # Start days bunched into the first 200 days, so the calendar is crowded and many events must be dropped.
    events = []
    for _ in range(N):
        start = rng.int(1, 200)
        events.append([start, start + rng.int(0, 5)])
    return {"events": events}
