"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def random_row(rng):
    return {"arr": [rng.int(1, 100_000) for _ in range(N)]}


def dense_row(rng):
    # Small values repeat often, so many values have a valid pair.
    return {"arr": [rng.int(1, 300) for _ in range(N)]}


def big_row(rng):
    # Every value is above half the limit, so no two values multiply to a value in the array.
    return {"arr": [rng.int(50_001, 100_000) for _ in range(N)]}
