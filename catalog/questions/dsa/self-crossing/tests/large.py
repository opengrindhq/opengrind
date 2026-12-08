"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def growing_spiral(rng):
    # Every leg is longer than the one before, so the spiral opens outward and never meets itself.
    return {"distance": [i + 1 for i in range(100000)]}


def shrinking_spiral(rng):
    return {"distance": [100000 - i for i in range(100000)]}


def random_legs(rng):
    return {"distance": [rng.int(1, 100000) for _ in range(100000)]}
