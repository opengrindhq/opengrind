"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values spread across the whole range, so most are far above the length.
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def small_values(rng):
    # Values from 1 to 300 with many repeats, so the climb is limited by the small values.
    return {"arr": [rng.int(1, 300) for _ in range(N)]}


def all_large(rng):
    # Every value at the limit: the answer is the length of the list.
    return {"arr": [1_000_000_000] * N}
