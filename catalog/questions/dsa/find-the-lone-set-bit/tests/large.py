# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_value(rng):
    return {'n': rng.int(0, 1_000_000_000)}


def random_bit(rng):
    # One set bit between 2^21 and 2^27: a single answer, away from the fixed tests.
    return {'n': 1 << rng.int(21, 27)}


def bit_plus_one(rng):
    # The top bit under the limit plus the lowest bit: two set bits, close to the limit.
    return {'n': (1 << 29) + 1}
