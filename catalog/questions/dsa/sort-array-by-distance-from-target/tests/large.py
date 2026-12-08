"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_row(rng):
    return {"arr": [rng.int(1, 100000) for _ in range(100000)], "m": rng.int(1, 100000)}


def descending_row(rng):
    # Values fall from the limit and m is 1, so each distance is smaller than the one before it.
    return {"arr": [100000 - i for i in range(100000)], "m": 1}


def same_row(rng):
    # Every value is the largest allowed, so every element is at the same distance.
    return {"arr": [100000] * 100000, "m": 1}
