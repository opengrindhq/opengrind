"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_boxes(rng):
    return {"n": 10000}


def odd_max(rng):
    return {"n": 9999}


def random_boxes(rng):
    # Stays between 2,000 and 8,000, so it never repeats the fixed or limit tests above.
    return {"n": rng.int(2000, 8000)}
