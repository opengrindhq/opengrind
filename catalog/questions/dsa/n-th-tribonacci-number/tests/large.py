"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def any_index(rng):
    return {"n": rng.int(0, 37)}


def late_index(rng):
    # The last few terms: the largest answers that still need a long walk through the sequence.
    return {"n": rng.int(30, 37)}


def max_index(rng):
    # The constraint limit itself.
    return {"n": 37}
