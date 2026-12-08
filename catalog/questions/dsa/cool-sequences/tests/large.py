"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def big_random(rng):
    return {"n": rng.int(20000, 38000)}


def max_size_row(rng):
    # The largest allowed n.
    return {"n": 40000}


def near_max(rng):
    return {"n": 39999}
