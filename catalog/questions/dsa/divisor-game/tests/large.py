"""Generators for the random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mid_range(rng):
    return {"n": rng.int(101, 499)}


def high_range(rng):
    return {"n": rng.int(730, 989)}


def limit_range(rng):
    return {"n": rng.int(990, 999)}
