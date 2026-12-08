"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_volume(rng):
    return {"n": rng.int(4_800, 1_000_000_000)}


def random_small_volume(rng):
    return {"n": rng.int(1, 4_799)}
