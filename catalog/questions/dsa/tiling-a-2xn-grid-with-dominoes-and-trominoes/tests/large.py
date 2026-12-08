"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_size(rng):
    # The largest width allowed.
    return {"n": 1000000}


def random_size(rng):
    # A random width below the limit, away from the fixed tests above.
    return {"n": rng.int(500000, 999998)}


def near_max(rng):
    # One column short of the limit, so the modulus has wrapped many times.
    return {"n": 999999}
