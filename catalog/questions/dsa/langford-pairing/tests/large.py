"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def max_size(rng):
    return {"n": 20}


def near_max(rng):
    return {"n": 19}


def mid_large(rng):
    return {"n": 15}
