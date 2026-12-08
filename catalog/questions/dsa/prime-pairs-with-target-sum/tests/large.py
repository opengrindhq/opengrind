"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def largest_even(rng):
    # The biggest allowed n, even: many prime pairs.
    return {"n": 1_000_000}


def largest_odd(rng):
    # The biggest allowed n, odd: only 2 can pair with a prime here, so the answer is short.
    return {"n": 999_999}


def random_large(rng):
    return {"n": rng.int(500_000, 1_000_000)}
