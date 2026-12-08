"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def small_start(rng):
    return {"start_value": rng.int(1, 100), "target": rng.int(100_000_000, 1_000_000_000)}


def big_start(rng):
    return {"start_value": rng.int(100_000_000, 1_000_000_000), "target": rng.int(1, 1_000_000_000)}
