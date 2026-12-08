"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_value(rng):
    # Any value in the whole range: most are not sums of two squares.
    return {"c": rng.int(0, 2147483647)}


def random_square_sum(rng):
    # Built from two random roots, so the answer is yes and the match can sit far from the start of the search.
    a = rng.int(0, 32000)
    b = rng.int(0, 32000)
    return {"c": a * a + b * b}


def near_top(rng):
    # Values just under the top of the range.
    return {"c": rng.int(2147480000, 2147483647)}
