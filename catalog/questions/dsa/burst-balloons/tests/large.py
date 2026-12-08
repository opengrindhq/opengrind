"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300


def all_max(rng):
    return {"nums": [100] * N}


def random_row(rng):
    return {"nums": [rng.int(0, 100) for _ in range(N)]}
