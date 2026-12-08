"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_random(rng):
    # Random values across the full allowed range, with a random merge budget.
    nums = [rng.int(0, 2**30 - 1) for _ in range(100000)]
    return {"nums": nums, "k": rng.int(1, 99999)}


def big_full(rng):
    # Every value at the top of the range, with the largest merge budget.
    return {"nums": [2**30 - 1] * 100000, "k": 99999}


def big_powers(rng):
    # Each value a single bit, cycling through all 30 bit positions.
    return {"nums": [1 << (i % 30) for i in range(100000)], "k": 50000}
