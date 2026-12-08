"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_full_grid(rng):
    # The largest grid, with enough people of each kind to fill a good part of it.
    return {"m": 5, "n": 5, "introverts_count": rng.int(3, 6), "extroverts_count": rng.int(3, 6)}


def random_counts(rng):
    return {"m": 5, "n": 4, "introverts_count": rng.int(4, 6), "extroverts_count": rng.int(4, 6)}
