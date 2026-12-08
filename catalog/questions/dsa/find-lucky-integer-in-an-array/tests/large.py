"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def large_full(rng):
    return {"arr": [500] * N}


def large_near_max(rng):
    return {"arr": [499] * 499 + [1]}


def large_random(rng):
    return {"arr": [rng.int(1, 500) for _ in range(N)]}


def large_small_values(rng):
    return {"arr": [rng.int(1, 20) for _ in range(N)]}
