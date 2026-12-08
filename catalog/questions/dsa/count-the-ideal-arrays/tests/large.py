"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_limits(rng):
    # Both limits high and unequal, so no round number gives a shortcut.
    return {"n": rng.int(9000, 10000), "max_value": rng.int(9000, 10000)}


def max_both(rng):
    # Both at the limits: the longest arrays over the most values.
    return {"n": 10000, "max_value": 10000}


def tiny_values(rng):
    # The longest arrays over a few values, where repeats dominate.
    return {"n": 10000, "max_value": 7}
