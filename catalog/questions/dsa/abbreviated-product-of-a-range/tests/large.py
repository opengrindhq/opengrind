"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_range(rng):
    # A range of at least five thousand consecutive numbers, with the right end near the limit.
    left = rng.int(1, 5000)
    return {"left": left, "right": rng.int(left + 5000, 10000)}


def random_range(rng):
    left = rng.int(1, 10000)
    return {"left": left, "right": rng.int(left, 10000)}
