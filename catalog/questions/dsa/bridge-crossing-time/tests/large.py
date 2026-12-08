"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10_000


def random_crew(rng):
    # The largest crew and the largest number of boxes, every duration drawn at random.
    return {"n": LIMIT, "k": LIMIT, "time": [[rng.int(1, 1000) for _ in range(4)] for _ in range(LIMIT)]}


def identical_crew(rng):
    # Every worker identical at the largest durations, so the tie-break decides who goes and only ties matter.
    return {"n": LIMIT, "k": LIMIT, "time": [[1000, 1000, 1000, 1000] for _ in range(LIMIT)]}


def few_workers(rng):
    # Seven workers carrying ten thousand boxes: long runs of trips for the same few workers.
    return {"n": LIMIT, "k": 7, "time": [[rng.int(1, 1000) for _ in range(4)] for _ in range(7)]}
