"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_top(rng):
    # Small values, so the largest value repeats many times.
    return {"nums": [rng.int(1, 50) for _ in range(N)], "k": rng.int(1, 100)}


def all_top(rng):
    # Every value at the limit: the count is N(N+1)/2, past 32 bits.
    return {"nums": [1_000_000] * N, "k": 1}


def random_wide(rng):
    # Values spread over the whole range, so the largest value usually appears once.
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)], "k": rng.int(1, 3)}
