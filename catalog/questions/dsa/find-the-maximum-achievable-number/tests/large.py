"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # num and t anywhere in their full range, 1 to 50.
    return {"num": rng.int(1, 50), "t": rng.int(1, 50)}


def near_limits(rng):
    # num and t both in the top ten values of their range.
    return {"num": rng.int(41, 50), "t": rng.int(41, 50)}
