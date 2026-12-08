"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
DAYS = 1_000_000_000


def scattered(rng):
    # Long meetings in random places: they overlap heavily, and together they span far more days than exist.
    meetings = []
    for _ in range(N):
        start = rng.int(1, DAYS)
        meetings.append([start, min(DAYS, start + rng.int(0, 1_000_000))])
    return {"days": DAYS, "meetings": meetings}


def tiled(rng):
    # Back-to-back meetings that cover every day, so no day is free.
    return {"days": DAYS, "meetings": [[i * 10_000 + 1, (i + 1) * 10_000] for i in range(N)]}


def short_random(rng):
    # Short meetings in random order, spread across the whole range.
    meetings = []
    for _ in range(N):
        start = rng.int(1, DAYS - 100)
        meetings.append([start, start + rng.int(0, 99)])
    return {"days": DAYS, "meetings": meetings}
