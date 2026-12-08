# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def max_even(rng):
    return {"n": 1998}


def near_max(rng):
    return {"n": 2 * rng.int(990, 998)}


def mid_random(rng):
    return {"n": 2 * rng.int(260, 499)}
