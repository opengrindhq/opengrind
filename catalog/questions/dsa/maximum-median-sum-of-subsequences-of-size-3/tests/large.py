# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 99_999


def random_row(rng):
    return {'nums': [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def random_small(rng):
    return {'nums': [rng.int(-1000, 1000) for _ in range(300)]}


def full_row(rng):
    # Every number at the upper limit: the largest possible total.
    return {'nums': [1_000_000_000] * N}


def rising_row(rng):
    # Values climb steadily from the lower limit to just under the upper one.
    return {'nums': [-1_000_000_000 + (i * 2_000_000_000) // N for i in range(N)]}
