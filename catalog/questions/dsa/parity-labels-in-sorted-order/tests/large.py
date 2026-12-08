"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_row(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def rising_row(rng):
    # Values climb from 1 to 1000 with no repeats, so the labels change at many different points.
    return {"nums": [1 + i * 999 // (N - 1) for i in range(N)]}


def full_row(rng):
    # Every value at the upper limit: all even, so every label is 0.
    return {"nums": [1000] * N}
