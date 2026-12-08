"""Generators for the large tests. Each takes the seeded rng and returns the arguments by name."""


def six_grid(rng):
    return {"n": 6}


def seven_grid(rng):
    return {"n": 7}


def max_grid(rng):
    # The largest allowed n: a 256 by 256 grid holding 0 to 65,535.
    return {"n": 8}
