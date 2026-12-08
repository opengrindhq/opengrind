"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_top(rng):
    # Starting values close to the top of the range, where the next balanced number is far away.
    return {"n": rng.int(900_000, 1_000_000)}


def random_any(rng):
    return {"n": rng.int(0, 1_000_000)}
