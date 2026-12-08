"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_length(rng):
    # A long dialed number, close to the largest length allowed.
    return {"n": rng.int(4000, 4998)}
