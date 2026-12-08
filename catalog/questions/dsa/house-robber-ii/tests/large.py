"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def large_random(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)]}


def large_all_max(rng):
    # Every house holds the most money: the answer is the largest possible, 50 houses of 1000.
    return {"nums": [1000] * N}
