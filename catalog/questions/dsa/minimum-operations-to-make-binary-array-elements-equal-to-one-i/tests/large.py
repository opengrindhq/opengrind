"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}


def all_zero(rng):
    return {"nums": [0] * N}


def all_one(rng):
    return {"nums": [1] * N}


def period_three(rng):
    # A zero every third entry: the flips line up with each other at the edges.
    return {"nums": [0 if i % 3 == 0 else 1 for i in range(N)]}
