"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_row(rng):
    return {"arr": [rng.int(1, 100_000) for _ in range(10_000)]}


def rising_row(rng):
    # Values climb from one to the size limit, so every position has a larger value after it.
    return {"arr": [i + 1 for i in range(10_000)]}


def all_max(rng):
    # Every value at the limit, so the answer is the limit everywhere except the last place.
    return {"arr": [100_000] * 10_000}
