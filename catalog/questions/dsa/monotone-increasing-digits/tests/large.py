"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_full(rng):
    return {"n": rng.int(0, 1_000_000_000)}


def random_nines(rng):
    return {"n": rng.int(900_000_000, 1_000_000_000)}
