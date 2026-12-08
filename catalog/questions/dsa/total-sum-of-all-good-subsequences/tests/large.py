"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(0, 100_000) for _ in range(N)]}


def small_values(rng):
    # Few distinct values, so many subsequences share the same neighbours.
    return {"nums": [rng.int(0, 3) for _ in range(N)]}


def top_value(rng):
    return {"nums": [100_000] * N}
