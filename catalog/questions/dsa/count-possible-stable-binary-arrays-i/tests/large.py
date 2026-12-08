"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_limit(rng):
    # Every count and the limit at the top of the range: the largest table.
    return {"zero": 200, "one": 200, "limit": 200}


def single_run_limit(rng):
    # A limit of 1 forces the array to alternate, so the answer is tiny while the table is still full size.
    return {"zero": 200, "one": 200, "limit": 1}


def random_tight(rng):
    return {"zero": rng.int(150, 200), "one": rng.int(150, 200), "limit": rng.int(3, 12)}


def random_wide(rng):
    return {"zero": rng.int(100, 200), "one": rng.int(100, 200), "limit": rng.int(20, 200)}
