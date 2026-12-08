"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_rolls(rng):
    # Many dice with many faces: the count is huge, so the modulo matters.
    return {"n": rng.int(20, 30), "k": rng.int(20, 30), "target": rng.int(1, 1000)}


def max_case(rng):
    # The largest dice count and face count, with a target near the middle of the possible sums.
    return {"n": 30, "k": 30, "target": 465}
