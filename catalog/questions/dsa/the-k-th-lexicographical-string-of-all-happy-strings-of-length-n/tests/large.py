"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_pick(rng):
    return {"n": 10, "k": rng.int(2, 99)}


def mid_pick(rng):
    return {"n": 9, "k": rng.int(1, 100)}
