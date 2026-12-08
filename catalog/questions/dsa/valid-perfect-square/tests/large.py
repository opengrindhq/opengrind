"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LARGEST = 2**31 - 1
TOP_ROOT = 46340


def random_square(rng):
    root = rng.int(1, TOP_ROOT)
    return {"num": root * root}


def random_number(rng):
    return {"num": rng.int(1, LARGEST)}
