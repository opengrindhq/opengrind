"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def at_limit_linear(rng):
    # n at its limit with x = 1: every distinct number is a base, so the most sets to count.
    return {"n": 300, "x": 1}


def near_limit_square(rng):
    return {"n": rng.int(280, 300), "x": 2}


def at_limit_fifth(rng):
    return {"n": 300, "x": 5}
