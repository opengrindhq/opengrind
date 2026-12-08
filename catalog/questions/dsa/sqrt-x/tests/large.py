"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX = 2_147_483_647


def random_anywhere(rng):
    return {"x": rng.int(0, MAX)}


def random_square(rng):
    root = rng.int(0, 46_339)
    return {"x": root * root + rng.int(0, 2 * root)}


def near_top(rng):
    return {"x": rng.int(MAX - 1_000_000, MAX)}
