"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_012(rng):
    return {"head": [rng.int(0, 2) for _ in range(N)]}


def descending_groups(rng):
    # Twos first, then ones, then zeros: every node is out of place.
    return {"head": [2] * 40_000 + [1] * 30_000 + [0] * 30_000}


def all_ones(rng):
    return {"head": [1] * N}
