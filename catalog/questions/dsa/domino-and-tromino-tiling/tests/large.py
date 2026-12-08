"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def at_limit(rng):
    # The widest board allowed.
    return {"n": 1000}


def near_limit(rng):
    # Wide boards just short of the limit, where every step of the loop still matters.
    return {"n": rng.int(900, 999)}
