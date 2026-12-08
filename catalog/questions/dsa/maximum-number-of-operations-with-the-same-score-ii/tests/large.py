"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pairs(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(2000)]}


def all_top(rng):
    # Every removal scores 2,000 when taken from either end, so the answer is 1,000.
    return {"nums": [1000] * 2000}


def small_values_odd(rng):
    # Odd length: one number always stays behind, and many scores repeat.
    return {"nums": [rng.int(1, 3) for _ in range(1999)]}
