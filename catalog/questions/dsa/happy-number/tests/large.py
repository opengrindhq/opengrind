"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_value(rng):
    return {"n": rng.int(1, 2_147_483_647)}


def random_upper(rng):
    # The top quarter of the range, where every value has ten digits.
    return {"n": rng.int(1_073_741_824, 2_147_483_647)}


def top_value(rng):
    # Ten digits with the largest possible first sum of squares.
    return {"n": 1_999_999_999}
