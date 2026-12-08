"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_big(rng):
    n = 100000
    return {"nums": [rng.int(1, 1000000000) for _ in range(n)], "k": rng.int(1, n)}


def all_max(rng):
    return {"nums": [1000000000] * 100000, "k": 100000}


def small_values(rng):
    n = 100000
    return {"nums": [rng.int(1, 31) for _ in range(n)], "k": rng.int(50000, n)}
