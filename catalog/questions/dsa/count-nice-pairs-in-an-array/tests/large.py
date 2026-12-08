"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 10**9


def random_values(rng):
    return {"nums": [rng.int(0, LIMIT) for _ in range(N)]}


def pool_values(rng):
    # Values drawn from a small range, so many positions share the same balance and the answer is large.
    return {"nums": [rng.int(0, 999) for _ in range(N)]}


def all_same(rng):
    # Every pair is nice, so the answer is about 5 billion and must be reduced modulo 1,000,000,007.
    return {"nums": [rng.int(0, LIMIT)] * N}


def mirrored_pairs(rng):
    # Each value comes with its own reversal, so many positions pair up through their reversals.
    nums = []
    while len(nums) < N:
        v = rng.int(0, LIMIT)
        nums += [v, int(str(v)[::-1])]
    return {"nums": nums[:N]}
