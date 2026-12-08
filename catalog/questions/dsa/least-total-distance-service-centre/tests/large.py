"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_cloud(rng):
    return {"positions": [[rng.int(0, 100), rng.int(0, 100)] for _ in range(50)]}


def two_camps(rng):
    # Two equal groups at opposite corners: any spot on the line between the camps is best.
    return {"positions": [[0, 0] for _ in range(25)] + [[100, 100] for _ in range(25)]}


def one_corner(rng):
    return {"positions": [[100, 100] for _ in range(50)]}
