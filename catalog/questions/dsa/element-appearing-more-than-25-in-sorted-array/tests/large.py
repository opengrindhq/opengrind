"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LIMIT = 100_000


def big_run(rng):
    # One value fills 2501 of the 10000 places, the rest are distinct, so the answer is unique.
    v = rng.int(0, LIMIT)
    pool = [x for x in range(LIMIT + 1) if x != v]
    arr = [v] * 2501 + rng.sample(pool, N - 2501)
    arr.sort()
    return {"arr": arr}


def boundary_run(rng):
    # Two values: one fills exactly a quarter (2500), the other just over (2501). Only the second qualifies.
    a = rng.int(0, 49_999)
    b = a + rng.int(1, 50_000)
    pool = [x for x in range(LIMIT + 1) if x != a and x != b]
    arr = [a] * 2500 + [b] * 2501 + rng.sample(pool, N - 5001)
    arr.sort()
    return {"arr": arr}


def full_run(rng):
    # Every entry is the same value at the top of the range.
    return {"arr": [LIMIT] * N}
