"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

The input space is only n from 1 to 8, so each large test is one of those values."""


def seven_digits(rng):
    return {"n": 7}


def eight_digits(rng):
    return {"n": 8}
