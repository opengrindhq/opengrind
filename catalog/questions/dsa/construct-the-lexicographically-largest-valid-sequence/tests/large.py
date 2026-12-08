"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def fixed_18(rng):
    return {"n": 18}


def fixed_19(rng):
    return {"n": 19}


def fixed_20(rng):
    return {"n": 20}
