"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values drawn from a small set, so many of them repeat and the deletions matter.
    return {"nums": [rng.int(1, 50) for _ in range(N)], "k": 300}


def mostly_ones(rng):
    # Seven in ten elements are 1; the rest are scattered values.
    return {"nums": [1 if rng.int(0, 9) < 7 else rng.int(2, N) for _ in range(N)], "k": 500}


def all_one_value(rng):
    # Every element is the largest allowed value: the whole array is already equal.
    return {"nums": [N] * N, "k": 0}
