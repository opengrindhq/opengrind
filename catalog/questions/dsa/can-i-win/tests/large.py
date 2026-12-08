"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def at_limit(rng):
    # The largest pool, with a target about half of what the whole pool adds up to.
    return {"max_choosable_integer": 20, "desired_total": 105}


def big_pool(rng):
    # Large pools with targets in the middle of the range, where most positions must be searched.
    return {"max_choosable_integer": rng.int(17, 19), "desired_total": rng.int(80, 150)}
