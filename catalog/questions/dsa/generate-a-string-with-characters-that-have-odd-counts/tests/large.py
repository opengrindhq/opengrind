"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def n_at_limit(rng):
    return {"n": 500}


def random_long(rng):
    return {"n": rng.int(400, 436)}
