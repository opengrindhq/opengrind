"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def all_negative(rng):
    # Every value is negative, so the answer is the least negative value.
    return {"nums": [-rng.int(1, 10_000) for _ in range(N)]}


def full_row(rng):
    # Every value at the limit: the largest possible total, 100,000 times 10,000.
    return {"nums": [10_000] * N}
