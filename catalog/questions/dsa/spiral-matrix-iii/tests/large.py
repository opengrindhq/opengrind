"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_square_centre(rng):
    return {"rows": 100, "cols": 100, "r_start": 50, "c_start": 50}


def max_random(rng):
    rows = rng.int(60, 99)
    cols = rng.int(60, 99)
    return {"rows": rows, "cols": cols, "r_start": rng.int(0, rows - 1), "c_start": rng.int(0, cols - 1)}


def max_long_row(rng):
    return {"rows": 1, "cols": 100, "r_start": 0, "c_start": 99}
