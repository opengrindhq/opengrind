"""Generators for the random and limit tests. Each takes the harness's seeded rng and returns the arguments by name."""


def limit_n(rng):
    return {'n': 1000000000}


def random_small(rng):
    return {'n': rng.int(2001, 9998)}


def random_big(rng):
    return {'n': rng.int(1000000, 998999999)}


def random_top(rng):
    return {'n': rng.int(999000000, 999999998)}
