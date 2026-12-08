"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_line(rng):
    return {"n": 1000, "time": rng.int(2, 998)}


def wide_line(rng):
    return {"n": rng.int(3, 999), "time": 1000}
