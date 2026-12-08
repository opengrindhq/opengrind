"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def wide_values(rng):
    # Random values across the whole allowed range.
    return {"arr": [rng.int(-10**9, 10**9) for _ in range(N)]}


def few_values(rng):
    # Lots of repeats: only eleven distinct numbers.
    return {"arr": [rng.int(-5, 5) for _ in range(N)]}


def descending_values(rng):
    # All distinct, already largest first, and reaching the top of the range.
    return {"arr": [10**9 - 2 * i for i in range(N)]}
