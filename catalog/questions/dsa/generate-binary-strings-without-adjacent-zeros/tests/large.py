"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_length(rng):
    return {"n": 18}


def near_max_length(rng):
    return {"n": 17}
