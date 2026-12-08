"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values spread across the whole allowed range.
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def rising_values(rng):
    # Values climb steadily to just under the limit, so every prefix average sits far from the largest value.
    return {"nums": [i * 10_000 for i in range(N)]}


def full_values(rng):
    # Every value at the limit: the largest possible answer.
    return {"nums": [1_000_000_000] * N}
