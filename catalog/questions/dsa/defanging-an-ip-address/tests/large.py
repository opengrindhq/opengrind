"""Generators for the large tests (see catalog/schema/rng.py). Each takes the seeded rng and returns the
arguments by name. Expected answers are computed by the build, never written here."""


def random_address(rng):
    # Four random parts, each from 0 to 255, joined by dots.
    return {"address": ".".join(str(rng.int(0, 255)) for _ in range(4))}
