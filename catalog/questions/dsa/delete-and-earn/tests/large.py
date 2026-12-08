"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_values(rng):
    return {"nums": [rng.int(1, 10_000) for _ in range(N)]}


def dense_values(rng):
    # Only 40 distinct values among 20,000 numbers: many copies of each, packed close together.
    return {"nums": [rng.int(1, 40) for _ in range(N)]}


def all_top(rng):
    # Every number at the limit: one value, so the whole list is taken at once.
    return {"nums": [10_000] * N}
