"""Generators for the large tests (see catalog/schema/rng.py). Each takes the seeded rng and returns the
arguments by name. Expected answers are computed by the build, never written here."""

LIMIT = 2_147_483_647


def random_pair(rng):
    # Two numbers anywhere in the allowed range.
    return {"x": rng.int(0, LIMIT), "y": rng.int(0, LIMIT)}


def near_limit_pair(rng):
    # Two numbers within a thousand of the largest value the limit allows.
    return {"x": LIMIT - rng.int(0, 1000), "y": LIMIT - rng.int(0, 1000)}
