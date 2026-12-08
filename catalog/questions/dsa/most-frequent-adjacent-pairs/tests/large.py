# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000


def random_pairs(rng):
    # Only ten distinct values, so many pairs repeat and the winner is decided by counts.
    return {"arr": [rng.int(0, 9) for _ in range(N)]}


def wide_values(rng):
    # Values across the full allowed range, so almost every pair is unique.
    return {"arr": [rng.int(-1000000000, 1000000000) for _ in range(N)]}


def all_same(rng):
    # Every pair is the same, at the largest allowed value.
    return {"arr": [1000000000] * N}
