"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 100_000


def random_walk(rng):
    # Small random steps: the walk wanders a few hundred units, so most starts still fit.
    return {"differences": [rng.int(-2, 2) for _ in range(N)], "lower": -LIMIT, "upper": LIMIT}


def all_zero(rng):
    # No movement at all: every start from lower to upper works.
    return {"differences": [0] * N, "lower": -LIMIT, "upper": LIMIT}


def overflow_large(rng):
    # Every step is 10^5, so the walk reaches 10^10 and no start fits.
    return {"differences": [LIMIT] * N, "lower": -LIMIT, "upper": LIMIT}
