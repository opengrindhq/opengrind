"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    return {"nums": [rng.int(-100, 100) for _ in range(N)]}


def stepping(rng):
    return {"nums": [(i * 37) % 201 - 100 for i in range(N)]}


def zeros_mixed(rng):
    return {"nums": [0 if i % 4 == 0 else (100 if i % 2 else -100) for i in range(N)]}
