# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The grid is at most 100 by 100, so these are the limits.


def full_square(rng):
    return {"n": 100, "m": 100}


def odd_height(rng):
    return {"n": 99, "m": 100}


def narrow_tall(rng):
    return {"n": 100, "m": 97}
