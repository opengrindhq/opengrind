"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5000


def random_full(rng):
    return {"arr": [rng.int(1, 100_000) for _ in range(N)]}


def reversed_full(rng):
    # Strictly descending from 100000 down to 20, so every element must travel to the front.
    return {"arr": [100_000 - i * 20 for i in range(N)]}


def all_equal_full(rng):
    # Every value at the limit: no element ever needs to move.
    return {"arr": [100_000] * N}
