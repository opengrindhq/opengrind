"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def big_random_gp(rng):
    return {'n': rng.int(90_000_000, 100_000_000), 'a': rng.int(0, 50), 'r': rng.int(0, 100)}


def big_max_gp(rng):
    # Every value at its limit: the largest n, first term and ratio.
    return {'n': 100_000_000, 'a': 50, 'r': 100}


def big_doubling_tail(rng):
    # A long run of doubling, so the power grows through every bit of the exponent.
    return {'n': rng.int(90_000_000, 99_999_999), 'a': rng.int(1, 50), 'r': 2}
