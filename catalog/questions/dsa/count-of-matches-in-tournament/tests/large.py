"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def at_limit(rng):
    # The largest cup the statement allows.
    return {"n": 200}


def near_limit(rng):
    return {"n": rng.int(190, 199)}
