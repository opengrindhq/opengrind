"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_long(rng):
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(1000)]}


def small_range_long(rng):
    # Only five values to choose from, so many neighbouring sums collide.
    return {"nums": [rng.int(-2, 2) for _ in range(1000)]}


def rising_by_million(rng):
    # Every neighbouring sum is different, so the whole array must be read before answering false.
    return {"nums": [i * 1000000 for i in range(1000)]}
