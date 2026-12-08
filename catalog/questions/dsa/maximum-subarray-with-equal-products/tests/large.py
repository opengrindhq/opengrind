"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    return {"nums": [rng.int(1, 10) for _ in range(N)]}


def all_tens(rng):
    return {"nums": [10] * N}


def pattern(rng):
    return {"nums": [1 + (i * 7) % 10 for i in range(N)]}
