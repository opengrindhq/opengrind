"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def top_prime(rng):
    # 9973 is prime, so the factor left after trial division must still be counted.
    return {'n': 9973}


def top_composite(rng):
    # 9991 is 97 times 103: one prime just under the square root and one just above it.
    return {'n': 9991}


def random_top(rng):
    return {'n': rng.int(9_500, 9_900)}
