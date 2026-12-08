"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

TOP = 2_147_483_647


def whole_range(rng):
    return {"left": 2, "right": TOP}


def random_wide(rng):
    left = rng.int(0, 1_000_000_000)
    return {"left": left, "right": left + rng.int(500_000_000, 1_000_000_000)}


def random_high(rng):
    left = rng.int(2_000_000_000, TOP - 1000)
    return {"left": left, "right": rng.int(left, TOP)}
