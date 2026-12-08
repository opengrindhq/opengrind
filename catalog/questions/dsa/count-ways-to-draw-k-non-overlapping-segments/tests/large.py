"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_sets(rng):
    # A random number of points near the limit, with k anywhere from one segment to one fewer than the points.
    n = rng.int(900, 1000)
    return {"n": n, "k": rng.int(1, n - 1)}


def half_sets(rng):
    # Half as many segments as points: the middle of the range.
    return {"n": 1000, "k": 500}


def last_segment(rng):
    # The most segments the limits allow.
    return {"n": 1000, "k": 999}
