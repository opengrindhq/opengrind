"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_top(rng):
    # Lengths just under the limit, where the answer is largest.
    return {"n": rng.int(47, 49)}
