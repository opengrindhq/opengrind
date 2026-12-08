"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mid_rows(rng):
    # A random grid height between the small hand-picked cases and the top of the range.
    return {"n": rng.int(101, 1999)}


def high_rows(rng):
    # Near the top of the range, where the counts have wrapped around the modulus many times.
    return {"n": rng.int(4000, 4990)}
