"""Generators for the tests that need many values. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def small_pair(rng):
    digits = rng.int(1, 3)
    low, high = 10 ** (digits - 1), 10 ** digits - 1
    return {"n": rng.int(low, high), "m": rng.int(low, high)}


def four_digit_pair(rng):
    return {"n": rng.int(1000, 9999), "m": rng.int(1000, 9999)}
