"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mixed(rng):
    return {"nums": [rng.int(-100, 100) for _ in range(100)]}


def all_negative(rng):
    return {"nums": [rng.int(-100, -1) for _ in range(100)]}


def few_values(rng):
    return {"nums": [rng.int(1, 5) for _ in range(100)]}
