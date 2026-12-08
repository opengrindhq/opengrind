"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_mountain(rng):
    return {"mountain": [rng.int(1, 100) for _ in range(N)]}


def alternating_mountain(rng):
    # Low, high, low, high... Every odd position is a peak except the last one, which is the end.
    return {"mountain": [100 if i % 2 else 1 for i in range(N)]}
