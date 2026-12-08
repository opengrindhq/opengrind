"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mid(rng):
    return {"n": rng.int(5, 90_000)}


def random_top(rng):
    return {"n": rng.int(99_000, 99_999)}
