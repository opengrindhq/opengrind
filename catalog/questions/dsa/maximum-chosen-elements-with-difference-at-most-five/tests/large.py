# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_row(rng):
    return {'heights': [rng.int(1, 1000000) for _ in range(N)]}


def dense_row(rng):
    # Values crowd into a small range, so there are many repeats.
    return {'heights': [rng.int(1, 60) for _ in range(N)]}


def full_row(rng):
    # Every value at the limit, so every element can be chosen.
    return {'heights': [1000000000] * N}
