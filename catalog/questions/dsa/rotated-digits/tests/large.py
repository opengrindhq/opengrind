"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def middle_bound(rng):
    return {"n": rng.int(5001, 7000)}


def high_bound(rng):
    # Near the limit, but not the limit itself (that one is a fixed test).
    return {"n": rng.int(8001, 9999)}
