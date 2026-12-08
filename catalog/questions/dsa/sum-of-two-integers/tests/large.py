"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    return {"a": rng.int(-1000, 1000), "b": rng.int(-1000, 1000)}


def high_pair(rng):
    # Both values near the top of the range, so the carries run far to the left.
    return {"a": rng.int(900, 1000), "b": rng.int(900, 1000)}


def low_pair(rng):
    # Both values near the bottom of the range: the sum is a large negative number.
    return {"a": rng.int(-1000, -900), "b": rng.int(-1000, -900)}
