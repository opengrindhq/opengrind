"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def top_range(rng):
    return {"n": rng.int(1_500_000_000, 2_147_483_647)}


def middle_range(rng):
    return {"n": rng.int(10_000_000, 90_000_000)}
