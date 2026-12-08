"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def longest_term(rng):
    return {"n": 30}


def late_term(rng):
    return {"n": rng.int(26, 29)}
