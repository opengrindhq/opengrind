"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_row(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def falling_row(rng):
    # Every value is below the one before it, so no value ever has a smaller value to its left.
    return {"nums": [1_000_000_000 - i * 10_000 for i in range(N)]}


def rising_row(rng):
    # Sorted with repeats: no value is ever followed by a smaller one.
    return {"nums": sorted(rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N))}
