"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_any(rng):
    return {"num": rng.int(1, 10**8)}


def random_eight_digit(rng):
    return {"num": rng.int(10**7, 10**8 - 1)}


def random_leading_one(rng):
    # Eight digits, starting with 1, so the smallest result has to work around the leading digit.
    return {"num": 10**7 + rng.int(0, 10**7 - 1)}
