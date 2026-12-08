"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_small(rng):
    length = rng.int(3, 10)
    return {"nums": [rng.int(-1000, 1000) for _ in range(length)], "target": rng.int(-10_000, 10_000)}


def random_max(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "target": rng.int(-10_000, 10_000)}


def all_max(rng):
    # Every value at the top of the range, so every triple sums to the same number.
    return {"nums": [1000] * N, "target": -10_000}


def sorted_max(rng):
    # Values already in order from the lowest to the highest, with a target near the middle of the sums.
    values = [rng.int(-1000, 1000) for _ in range(N)]
    values.sort()
    return {"nums": values, "target": rng.int(-500, 500)}
