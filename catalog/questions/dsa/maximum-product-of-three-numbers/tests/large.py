"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 10_000


def random_mixed(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)]}


def all_negative_large(rng):
    return {"nums": [rng.int(-1000, -1) for _ in range(N)]}


def sorted_large(rng):
    # Values climb from -1000 to 1000 in order, spread across the 10,000 positions.
    return {"nums": [-1000 + (i * 2001) // N for i in range(N)]}
