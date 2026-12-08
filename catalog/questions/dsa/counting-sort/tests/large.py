# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 5000


def random_mixed(rng):
    return {"arr": [rng.int(-10000, 10000) for _ in range(N)]}


def descending_full(rng):
    return {"arr": [10000 - 4 * i for i in range(N)]}


def extremes_only(rng):
    return {"arr": [10000 if rng.int(0, 1) else -10000 for _ in range(N)]}
