# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Lengths sit at the 100000 limit and are even, so every answer is a full list of pairs.


def max_random(rng):
    return {"ratings": [rng.int(-1000000000, 1000000000) for _ in range(100000)]}


def max_all_equal(rng):
    return {"ratings": [1000000000] * 100000}


def max_rising(rng):
    return {"ratings": [i * 20000 - 1000000000 for i in range(100000)]}
