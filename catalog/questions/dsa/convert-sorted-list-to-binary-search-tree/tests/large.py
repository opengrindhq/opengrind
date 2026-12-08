"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_sorted(rng):
    return {"head": sorted(rng.sample(range(-100_000, 100_001), N))}


def all_top(rng):
    return {"head": [100_000] * N}


def spread_rising(rng):
    return {"head": [-100_000 + i * 200_000 // (N - 1) for i in range(N)]}
