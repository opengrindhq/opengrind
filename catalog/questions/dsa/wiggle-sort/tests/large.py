"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_values(rng):
    return {"nums": [rng.int(0, 10_000) for _ in range(N)]}


def falling_values(rng):
    # A falling pattern with repeats, so the swaps run through the whole list.
    return {"nums": [10_000 - (i % 10_001) for i in range(N)]}


def flat_values(rng):
    return {"nums": [10_000] * N}
