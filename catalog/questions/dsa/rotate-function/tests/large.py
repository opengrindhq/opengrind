"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # 100,000 values from -100 to 100.
    return {"nums": [rng.int(-100, 100) for _ in range(100000)]}


def all_hundred(rng):
    # Every value at the limit: the largest possible answer, about 5 × 10^11.
    return {"nums": [100] * 100000}
