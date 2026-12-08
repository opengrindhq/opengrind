"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_n(rng):
    return {"n": rng.int(1, 10_000)}


def random_square(rng):
    # A perfect square, which the simple square test would accept but most of which have more divisors.
    root = rng.int(2, 99)
    return {"n": root * root}


def random_near_top(rng):
    # Values right at the top of the range.
    return {"n": rng.int(9_000, 10_000)}
