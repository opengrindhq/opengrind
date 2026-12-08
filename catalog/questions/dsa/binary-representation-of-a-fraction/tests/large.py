"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_dyadic(rng):
    # Exact fraction with at most 30 binary digits, so it always fits.
    return {"n": rng.int(1, 2 ** 30 - 1) / 2 ** 30}


def random_long(rng):
    # Fraction with up to 40 binary digits; most of these need more than 30 digits.
    return {"n": rng.int(1, 2 ** 40 - 1) / 2 ** 40}
