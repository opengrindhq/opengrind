"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # Both tanks anywhere in the allowed range.
    return {"main_tank": rng.int(1, 100), "additional_tank": rng.int(1, 100)}


def big_mains(rng):
    # Both tanks near the top of the range, so many refills can happen.
    return {"main_tank": rng.int(60, 100), "additional_tank": rng.int(60, 100)}


def small_mains(rng):
    # A small main tank with a larger reserve: the reserve is never the limit.
    return {"main_tank": rng.int(1, 9), "additional_tank": rng.int(1, 20)}
