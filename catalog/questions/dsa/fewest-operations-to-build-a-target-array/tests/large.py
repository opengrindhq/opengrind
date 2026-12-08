"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 1_000_000_000


def random_values(rng):
    return {"nums": [rng.int(0, LIMIT) for _ in range(N)]}


def all_largest(rng):
    # Every entry at the limit: each needs all 30 binary digits, so the doublings are at their most.
    return {"nums": [LIMIT] * N}


def zeros_and_ones(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}
