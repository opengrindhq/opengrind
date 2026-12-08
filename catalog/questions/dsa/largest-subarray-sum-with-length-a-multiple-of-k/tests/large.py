"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_values(rng):
    # Random values across the whole range, with k up to a thousand, so many leftover classes are used.
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)], "k": rng.int(2, 1000)}


def all_maximum(rng):
    # Every value at the limit and k = 1: every piece is allowed, so the answer is the whole list.
    return {"nums": [10**9] * N, "k": 1}


def steady_climb(rng):
    # Values climb steadily from negative to positive, so the best piece starts near the middle.
    return {"nums": [i - 100_000 for i in range(N)], "k": 7}
