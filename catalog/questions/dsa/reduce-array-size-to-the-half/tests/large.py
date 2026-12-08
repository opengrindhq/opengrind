"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def skewed(rng):
    # One value fills 60% of the array, so removing that single value is enough.
    arr = [100_000] * 60_000 + [rng.int(1, 100_000) for _ in range(40_000)]
    rng.shuffle(arr)
    return {"arr": arr}


def spread(rng):
    return {"arr": [rng.int(1, 100_000) for _ in range(N)]}


def balanced(rng):
    # 1,000 values with 100 copies each: half the array needs 500 of them.
    arr = [value for value in range(1, 1001) for _ in range(100)]
    rng.shuffle(arr)
    return {"arr": arr}
