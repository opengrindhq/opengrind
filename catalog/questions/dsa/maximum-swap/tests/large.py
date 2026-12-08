"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_num(rng):
    return {"num": rng.int(0, 100_000_000)}


def random_wide(rng):
    # Eight or nine digits: the swap can sit far from the front.
    return {"num": rng.int(10_000_000, 100_000_000)}
