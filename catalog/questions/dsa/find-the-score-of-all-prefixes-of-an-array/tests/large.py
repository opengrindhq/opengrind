"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # Values spread across the whole range, so the largest value keeps changing along the array.
    return {"nums": [rng.int(1, 1000000000) for _ in range(100000)]}


def rising_values(rng):
    # Values climb steadily, so each position is the new largest value.
    return {"nums": [i * 10000 + 1 for i in range(100000)]}


def top_values(rng):
    # Every value at the limit, so the scores reach the largest possible sums.
    return {"nums": [1000000000] * 100000}
