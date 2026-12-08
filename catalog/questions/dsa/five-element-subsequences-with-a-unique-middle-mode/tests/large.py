"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def wide_random(rng):
    # Values spread over the whole allowed range, so almost every value is different.
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)]}


def all_same(rng):
    # One value repeated, so every five picks count: the answer is C(1000, 5) modulo 10^9 + 7.
    return {"nums": [7] * N}


def few_values(rng):
    # Only four values, so every value repeats many times and ties are everywhere.
    return {"nums": [rng.int(1, 4) for _ in range(N)]}
