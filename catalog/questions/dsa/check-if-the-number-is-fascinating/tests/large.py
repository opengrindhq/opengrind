"""Generators for the random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pick(rng):
    return {"n": rng.int(100, 999)}


def nine_digit_band(rng):
    # Up to 333 the double and the triple both stay three digits, so the joined text has nine digits.
    return {"n": rng.int(100, 333)}
