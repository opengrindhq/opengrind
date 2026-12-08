"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_row(rng):
    return {"arr": [rng.int(0, 10_000) for _ in range(N)]}


def long_mountain(rng):
    # Climbs from 0 up to 5,000, then falls back to 1: the whole array is one mountain.
    return {"arr": list(range(0, 5001)) + list(range(4999, 0, -1))}


def few_values(rng):
    # Only four values, so flat steps are everywhere and long climbs are rare.
    return {"arr": [rng.int(0, 3) for _ in range(N)]}
