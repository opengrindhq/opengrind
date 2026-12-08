"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def spread_hours(rng):
    return {"hours": [rng.int(1, 10**9) for _ in range(100)]}


def half_day_hours(rng):
    # Every hour leaves 12 over after whole days, so every pair of the 50 hours counts.
    return {"hours": [24 * rng.int(1, 41666666) + 12 for _ in range(50)]}


def near_limit_hours(rng):
    return {"hours": [rng.int(999999900, 10**9) for _ in range(100)]}
