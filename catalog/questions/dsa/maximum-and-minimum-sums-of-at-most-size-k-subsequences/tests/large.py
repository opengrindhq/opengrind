"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": 70}


def max_values(rng):
    # Every value at the limit, so every product is large and the modulo does real work.
    return {"nums": [1_000_000_000] * N, "k": 70}


def small_values(rng):
    # Few distinct values, so many duplicates; k is in the middle of its range.
    return {"nums": [rng.int(0, 9) for _ in range(N)], "k": 35}
