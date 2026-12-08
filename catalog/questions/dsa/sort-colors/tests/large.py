"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_row(rng):
    return {"nums": [rng.int(0, 2) for _ in range(300)]}


def descending_row(rng):
    return {"nums": [2] * 100 + [1] * 100 + [0] * 100}
