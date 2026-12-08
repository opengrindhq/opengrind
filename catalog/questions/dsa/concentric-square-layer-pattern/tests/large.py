"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def max_n(rng):
    # n at the limit: the largest grid, 199 by 199.
    return {"n": 100}


def near_max(rng):
    return {"n": rng.int(97, 99)}


def mid_large(rng):
    return {"n": rng.int(70, 90)}
