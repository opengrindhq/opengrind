"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_mixed(rng):
    return {"arr": [rng.int(-10_000, 10_000) for _ in range(N)], "k": 100_000}


def all_max(rng):
    # Every value at the limit with the largest k: the sum is far above the modulus.
    return {"arr": [10_000] * N, "k": 100_000}


def mostly_negative(rng):
    # The total of one copy is usually negative, so the best block stays inside one copy or near its ends.
    return {"arr": [rng.int(-10_000, 3_000) for _ in range(N)], "k": 99_999}
