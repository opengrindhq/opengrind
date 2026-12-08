"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    n = rng.int(0, 40)
    return {"nums": [rng.int(-100, 100) for _ in range(n)], "target": rng.int(-100, 100)}


def random_max(rng):
    return {"nums": [rng.int(-100, 100) for _ in range(3500)], "target": rng.int(-100, 100)}


def all_zeros(rng):
    return {"nums": [0] * 3500, "target": 1}
