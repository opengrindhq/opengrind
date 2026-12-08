"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def spread_random(rng):
    return {"nums": [rng.int(0, 49_999) for _ in range(50_000)]}


def few_values_large(rng):
    return {"nums": [rng.int(0, 99) for _ in range(50_000)]}


def mid_random(rng):
    n = rng.int(1000, 3000)
    return {"nums": [rng.int(0, 9) for _ in range(n)]}
