"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_piles(rng):
    return {"piles": [rng.int(1, 10_000) for _ in range(N)]}


def top_piles(rng):
    # Every pile at the limit: many equal choices, and the largest possible totals.
    return {"piles": [10_000] * N}


def rising_piles(rng):
    return {"piles": [i + 1 for i in range(N)]}
