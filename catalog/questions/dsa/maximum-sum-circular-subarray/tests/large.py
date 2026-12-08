"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_ring(rng):
    return {"nums": [rng.int(-30_000, 30_000) for _ in range(N)]}


def rising_ring(rng):
    # Values climb from about -30,000 to about 30,000, so the best straight run is long and in the middle.
    return {"nums": [i * 60_000 // N - 30_000 for i in range(N)]}


def all_negative_ring(rng):
    # Every number is negative: the answer is the largest single number, and the wrap case must not win.
    return {"nums": [-rng.int(1, 30_000) for _ in range(N)]}
