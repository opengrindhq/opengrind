"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def largest_p(rng):
    # The biggest allowed p: the array holds 2^60 - 1 numbers.
    return {"p": 60}


def near_largest_p(rng):
    return {"p": 59}


def random_high_p(rng):
    # A random p near the top of the range, away from the sizes the hidden tests already cover.
    return {"p": rng.int(41, 46)}
