"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def n_at_limit(rng):
    return {"n": 1000, "m": rng.int(2, 999)}


def random_pair(rng):
    return {"n": rng.int(1, 1000), "m": rng.int(1, 1000)}


def m_at_limit(rng):
    return {"n": rng.int(500, 999), "m": 1000}
