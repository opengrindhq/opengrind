"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def high_length(rng):
    return {"n": rng.int(15001, 19990)}


def mid_length(rng):
    return {"n": rng.int(9001, 14990)}
