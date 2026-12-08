"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_cents(rng):
    # Any temperature from 0 to 1000 with two decimal places.
    return {"celsius": rng.int(0, 100000) / 100}


def near_top(rng):
    # Just below the upper limit, where the largest answers are.
    return {"celsius": rng.int(99990, 99999) / 100}
