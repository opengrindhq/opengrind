"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
DAYS = 1_000_000_000
TOP = 1_000_000


def random_big(rng):
    events = []
    for _ in range(N):
        start = rng.int(1, DAYS)
        end = min(DAYS, start + rng.int(0, 10_000))
        events.append([start, end, rng.int(1, TOP)])
    return {"events": events, "k": 10}


def random_wide(rng):
    events = []
    for _ in range(1_000):
        start = rng.int(1, DAYS)
        end = rng.int(start, DAYS)
        events.append([start, end, rng.int(1, TOP)])
    return {"events": events, "k": 1_000}


def chain(rng):
    # Events in day order, one day each, so no two share a day and many can be attended together.
    return {"events": [[2 * i + 1, 2 * i + 2, rng.int(1, TOP)] for i in range(N)], "k": 10}
