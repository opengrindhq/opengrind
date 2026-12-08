"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def largest_prime(rng):
    # 9973 is the largest prime at or below the limit.
    return {"n": 9973}


def near_limit(rng):
    # 9999 = 3 x 3 x 11 x 101, close to the top of the range.
    return {"n": 9999}


def at_limit(rng):
    # The largest allowed input.
    return {"n": 10000}
