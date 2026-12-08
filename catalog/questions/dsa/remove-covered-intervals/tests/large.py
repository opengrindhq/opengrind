"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_intervals(rng):
    # Distinct left ends make every interval distinct; each right end lies after its left end.
    lefts = rng.sample(range(0, 100_000), N)
    return {"intervals": [[left, rng.int(left + 1, 100_000)] for left in lefts]}


def nested_chain(rng):
    # Each interval sits inside the one before it.
    return {"intervals": [[i, 100_000 - i] for i in range(N)]}


def staircase(rng):
    # Intervals slide forward together, each overlapping the next, none inside another.
    return {"intervals": [[99 * i, 99 * i + 100] for i in range(N)]}
