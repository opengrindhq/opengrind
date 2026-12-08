"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_fees(rng):
    return {"cost": [rng.int(0, 999) for _ in range(N)]}


def all_max_fees(rng):
    return {"cost": [999] * N}


def zigzag_fees(rng):
    return {"cost": [0 if i % 2 == 0 else 999 for i in range(N)]}
