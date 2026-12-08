"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def nineteen(rng):
    return {"n": 19}


def twenty(rng):
    return {"n": 20}
