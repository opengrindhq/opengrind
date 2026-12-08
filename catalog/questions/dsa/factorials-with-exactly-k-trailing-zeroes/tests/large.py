"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_k(rng):
    return {"k": rng.int(0, 1_000_000_000)}


def high_k(rng):
    # Near the top of the range, where the search covers the largest values.
    return {"k": rng.int(900_000_000, 1_000_000_000)}
