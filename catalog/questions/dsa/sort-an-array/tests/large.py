"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
LIMIT = 50_000


def random_full(rng):
    return {"nums": [rng.int(-LIMIT, LIMIT) for _ in range(N)]}


def reversed_full(rng):
    # Strictly falling from the top of the range: the worst case for a simple sort.
    return {"nums": [LIMIT - 2 * i for i in range(N)]}


def few_values(rng):
    # Only seven distinct values, so almost every value repeats many times.
    return {"nums": [rng.int(-3, 3) for _ in range(N)]}
