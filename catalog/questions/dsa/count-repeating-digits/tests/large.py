"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_value(rng):
    return {"n": rng.int(0, 10**9)}


def random_nine_digit(rng):
    return {"n": rng.int(100000000, 999999999)}
