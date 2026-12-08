"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def corner_grid(rng):
    # The whole 100 by 100 grid, centered on a corner: the farthest cell is 198 steps away.
    return {"rows": 100, "cols": 100, "r_center": 0, "c_center": 0}


def middle_grid(rng):
    # The whole grid, centered near the middle, so many cells share each distance.
    return {"rows": 100, "cols": 100, "r_center": 50, "c_center": 49}


def random_grid(rng):
    return {"rows": 100, "cols": 100, "r_center": rng.int(0, 99), "c_center": rng.int(0, 99)}
