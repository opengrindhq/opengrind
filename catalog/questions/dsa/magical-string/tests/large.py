"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

# n runs up to the limit of 10^5; the three large tests sit at the top and just below it.


def top_n(rng):
    return {"n": 100000}


def just_below_top(rng):
    return {"n": 99999}


def random_large(rng):
    return {"n": rng.int(50000, 99998)}
