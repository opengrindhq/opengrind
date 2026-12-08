"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def seven(rng):
    return {"n": 7}


def eight(rng):
    return {"n": 8}
