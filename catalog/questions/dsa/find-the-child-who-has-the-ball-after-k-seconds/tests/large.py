"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_line(rng):
    return {"n": rng.int(45, 50), "k": rng.int(45, 50)}


def fifty_children(rng):
    return {"n": 50, "k": rng.int(40, 50)}
