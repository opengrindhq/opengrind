"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_ten(rng):
    return {"digits": [rng.int(0, 9) for _ in range(10)]}


def even_only_ten(rng):
    return {"digits": [2 * rng.int(0, 4) for _ in range(10)]}


def binary_ten(rng):
    return {"digits": [rng.int(0, 1) for _ in range(10)]}
