"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_square(rng):
    # A square of a random root near the top of the range, so the answer is a large whole number.
    return {"n": 2, "m": rng.int(20000, 31621) ** 2}


def random_cube(rng):
    return {"n": 3, "m": rng.int(900, 1000) ** 3}


def random_power(rng):
    # Any power in range; most of these have no whole root.
    return {"n": rng.int(2, 30), "m": rng.int(900000000, 1000000000)}
