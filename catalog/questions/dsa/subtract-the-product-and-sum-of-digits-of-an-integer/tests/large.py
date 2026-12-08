"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_n(rng):
    return {"n": rng.int(1, 100_000)}


def near_max(rng):
    # Close to the top of the range, where every number has five digits.
    return {"n": rng.int(90_001, 97_000)}
