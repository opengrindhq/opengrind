"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def at_limit(rng):
    return {"n": 100}


def just_below_limit(rng):
    return {"n": 99}


def random_high(rng):
    # Picked from 60 to 98 so it never repeats an input another test already has.
    return {"n": 60 + rng.int(0, 38)}
