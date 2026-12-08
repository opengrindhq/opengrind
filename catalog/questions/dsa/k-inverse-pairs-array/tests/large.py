"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_corner(rng):
    return {"n": 1000, "k": 1000}


def random_large(rng):
    return {"n": rng.int(500, 1000), "k": rng.int(0, 1000)}


def near_max_large(rng):
    # Just under the largest k, so the answer is the top of the table without being the corner case.
    return {"n": 1000, "k": rng.int(990, 999)}
