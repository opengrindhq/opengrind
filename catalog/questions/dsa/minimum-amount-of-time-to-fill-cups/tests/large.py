"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_amounts(rng):
    return {"amount": [rng.int(0, 100), rng.int(0, 100), rng.int(0, 100)]}


def one_kind_full(rng):
    return {"amount": [100, rng.int(0, 100), rng.int(0, 100)]}
