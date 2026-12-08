# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def max_value(rng):
    # The largest allowed input.
    return {'n': 3000}


def high_random(rng):
    return {'n': rng.int(2900, 2999)}


def mid_random(rng):
    return {'n': rng.int(1500, 2500)}
