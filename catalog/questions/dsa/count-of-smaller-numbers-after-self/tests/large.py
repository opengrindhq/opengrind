"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def falling_row(rng):
    # Values fall from 10,000 to -10,000 with repeats, so almost every value has many smaller values after it.
    return {"nums": [10_000 - i * 20_000 // (N - 1) for i in range(N)]}


def narrow_row(rng):
    # Only five distinct values, so most comparisons are ties.
    return {"nums": [rng.int(-2, 2) for _ in range(N)]}
