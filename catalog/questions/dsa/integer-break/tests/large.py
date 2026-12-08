"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_max(rng):
    return {"n": 57}


def max_size(rng):
    return {"n": 58}
