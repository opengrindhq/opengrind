"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def any_column(rng):
    return {"column_number": rng.int(1, 2147483647)}


def small_column(rng):
    return {"column_number": rng.int(1, 1000)}


def big_column(rng):
    # The top end of the range, where names are longest.
    return {"column_number": rng.int(1073741824, 2147483647)}
