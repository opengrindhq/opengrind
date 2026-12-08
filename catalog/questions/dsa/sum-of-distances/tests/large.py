"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def small_values(rng):
    # Only 31 different values, so most positions have company.
    return {"nums": [rng.int(0, 30) for _ in range(N)]}


def wide_values(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def same_limit(rng):
    # Every position holds the largest value, so the totals reach past the 32-bit range.
    return {"nums": [1_000_000_000] * N}
