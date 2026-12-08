"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_list(rng):
    return {"nums": [rng.int(0, 100) for _ in range(100)]}


def descending_list(rng):
    return {"nums": [100 - i for i in range(100)]}
