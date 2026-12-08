"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_even(rng):
    # 30,000 even values: every pair shares the factor 2, so any order can be reached.
    return {"nums": [2 * rng.int(1, 50000) for _ in range(30000)]}


def random_values(rng):
    # 30,000 values across the whole range, so many share no factor with their sorted place.
    return {"nums": [rng.int(2, 100000) for _ in range(30000)]}
