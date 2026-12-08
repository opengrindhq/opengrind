"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mixed_bases(rng):
    return {"n": rng.int(90, 100), "k": rng.int(3, 9)}


def large_binary(rng):
    return {"n": rng.int(90, 100), "k": 2}
