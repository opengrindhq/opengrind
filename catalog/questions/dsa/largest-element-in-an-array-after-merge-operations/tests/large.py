"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)]}


def rising_values(rng):
    # Each value is below the one to its right, so every element can join the group on its right.
    return {"nums": [1 + i * 10 for i in range(N)]}


def full_values(rng):
    # Every value at the limit: one group holds everything, and the total is 10^11.
    return {"nums": [1_000_000] * N}
