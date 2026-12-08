"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def dense_run(rng):
    # Values 7 to 50006 with no gaps, so every missing number lies past the last value.
    return {"nums": [7 + i for i in range(N)], "k": rng.int(1, 100_000_000)}


def sparse_random(rng):
    return {"nums": sorted(rng.sample(range(1, 10_000_001), N)), "k": rng.int(1, 100_000_000)}


def evenly_spaced(rng):
    # Every other gap is a single missing number, reaching the top of the value range.
    return {"nums": [200 * i + 1 for i in range(N)], "k": 100_000_000}
