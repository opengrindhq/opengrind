"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_dims(rng):
    return {"dims": [rng.int(1, 100) for _ in range(N)]}


def increasing_dims(rng):
    return {"dims": [i + 1 for i in range(N)]}


def max_dims(rng):
    # Every size at the limit: each grouping costs the same, so the answer is the largest for this length.
    return {"dims": [100] * N}
