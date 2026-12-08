"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_row(rng):
    # The longest walk on the longest row: the answer wraps around the modulus.
    return {"steps": 500, "arr_len": 1_000_000}


def short_row(rng):
    # A long walk on a short row, where the edges matter at almost every step.
    return {"steps": 500, "arr_len": rng.int(3, 120)}


def one_cell_long_walk(rng):
    # A single cell: the only walks left are the ones that stay put.
    return {"steps": rng.int(400, 500), "arr_len": 1}
