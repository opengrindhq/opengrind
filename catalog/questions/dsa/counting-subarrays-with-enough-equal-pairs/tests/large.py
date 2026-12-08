"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_small_values(rng):
    # Values from a small range, so many pairs exist; k is a moderate threshold.
    return {"nums": [rng.int(1, 50) for _ in range(N)], "k": 3000}


def all_equal_large(rng):
    # Every subarray of length two or more is good, so the answer is about 5 billion.
    return {"nums": [7] * N, "k": 1}


def all_distinct_large(rng):
    # No value repeats, so no subarray has a pair.
    return {"nums": [i * 7919 + 1 for i in range(N)], "k": 1}
