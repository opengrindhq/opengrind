# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def value_limits(rng):
    # The longest answer: every letter is allowed, and n is at its limit.
    return {"n": 20, "r": 1, "b": 1, "g": 1}


def skewed_limits(rng):
    # One letter dominates, so the loop ranges are very uneven.
    return {"n": 20, "r": 15, "b": 3, "g": 2}


def random_mix(rng):
    return {"n": 20, "r": rng.int(1, 6), "b": rng.int(1, 6), "g": rng.int(1, 6)}
