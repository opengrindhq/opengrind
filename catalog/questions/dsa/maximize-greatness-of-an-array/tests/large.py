"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 1_000_000_000


def random_values(rng):
    # Values anywhere in the allowed range, so repeats are rare but possible.
    return {"nums": [rng.int(0, LIMIT) for _ in range(N)]}


def all_max(rng):
    # Every value at the limit: nothing can beat anything.
    return {"nums": [LIMIT] * N}


def distinct_values(rng):
    # One hundred thousand different values, in random order.
    return {"nums": rng.sample(range(0, LIMIT + 1), N)}
