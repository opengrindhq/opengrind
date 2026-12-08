"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    return {"x": rng.int(-1_000_000_000, 1_000_000_000), "y": rng.int(-1_000_000_000, 1_000_000_000)}
