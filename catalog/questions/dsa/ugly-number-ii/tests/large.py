"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def top_index(rng):
    return {"n": 1_690}


def near_top(rng):
    return {"n": rng.int(1_600, 1_689)}


def middle_large(rng):
    return {"n": rng.int(900, 1_100)}
