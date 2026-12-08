"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_ones(rng):
    return {"nums": [1] * N, "k": 0}


def mostly_ones(rng):
    # About one element in ten is a 0, and up to 500 of those zeros may be turned.
    return {"nums": [0 if rng.int(0, 9) == 0 else 1 for _ in range(N)], "k": 500}


def alternating(rng):
    return {"nums": [i % 2 for i in range(N)], "k": 30_000}


def all_zeros(rng):
    return {"nums": [0] * N, "k": N}
