"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_length(rng):
    # Any length from fifty thousand to the limit.
    return {"n": rng.int(50000, 100000)}


def near_limit(rng):
    # Lengths just below the limit, where the powers are largest.
    return {"n": rng.int(90000, 99999)}
