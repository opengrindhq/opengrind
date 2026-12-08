"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_boxes(rng):
    a = rng.int(-10**9, 10**9 - 2)
    b = rng.int(a + 1, 10**9 - 1)
    c = rng.int(-10**9, 10**9 - 2)
    d = rng.int(c + 1, 10**9 - 1)
    e = rng.int(-10**9, 10**9 - 2)
    f = rng.int(e + 1, 10**9 - 1)
    g = rng.int(-10**9, 10**9 - 2)
    h = rng.int(g + 1, 10**9 - 1)
    return {"rec1": [a, c, b, d], "rec2": [e, g, f, h]}


def boxes_near_limits(rng):
    a = rng.int(-10**9, -10**9 + 10**6)
    c = rng.int(-10**9, -10**9 + 10**6)
    b = rng.int(10**9 - 10**6, 10**9)
    d = rng.int(10**9 - 10**6, 10**9)
    return {"rec1": [a, c, b, d], "rec2": [-10**9 + 1, -10**9 + 1, 10**9 - 1, 10**9 - 1]}
