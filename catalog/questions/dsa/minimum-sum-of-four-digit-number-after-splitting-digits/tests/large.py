"""Generators for the tests at the ends of the input range. Each takes the harness's seeded `rng`
(catalog/schema/rng.py) and returns the arguments by name. Expected outputs are computed by the build."""


def smallest_value(rng):
    return {"num": 1000}


def largest_value(rng):
    return {"num": 9999}


def random_value(rng):
    return {"num": rng.int(1000, 9999)}
