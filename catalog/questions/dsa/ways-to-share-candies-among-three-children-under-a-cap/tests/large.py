"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_both(rng):
    return {"n": 50, "limit": 50}


def big_random(rng):
    # Keeps n below 50 so no draw repeats the fixed 50-candy tests.
    return {"n": rng.int(41, 49), "limit": rng.int(1, 50)}


def tight_random(rng):
    # With a cap of 16 or less, three children hold at most 48 candies, so 50 can never be shared.
    return {"n": 50, "limit": rng.int(2, 16)}
