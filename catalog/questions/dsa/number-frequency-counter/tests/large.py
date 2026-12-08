"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def big_random(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def big_small_range(rng):
    return {"nums": [rng.int(-50, 50) for _ in range(N)]}


def big_all_min(rng):
    # Every value at the lowest limit: one distinct number with the maximum count.
    return {"nums": [-1_000_000_000] * N}
