"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_n(rng):
    # The constraint limit.
    return {"n": 1000}


def random_n(rng):
    # Kept between 600 and 999 so it never repeats a fixed example or hidden value.
    return {"n": 600 + rng.int(0, 399)}
