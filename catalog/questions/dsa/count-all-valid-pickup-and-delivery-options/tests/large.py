"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mid_orders(rng):
    return {"n": rng.int(120, 200)}


def late_orders(rng):
    return {"n": rng.int(360, 480)}
