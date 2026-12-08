"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments. Expected outputs are computed by the build, never written here."""


def _pairs(rng, count, lo, hi):
    out = []
    for _ in range(count):
        a = rng.int(lo, hi)
        b = rng.int(lo, hi)
        while b == a:
            b = rng.int(lo, hi)
        out.append([a, b])
    return out


def max_random(rng):
    return {"n": 30, "queries": _pairs(rng, 100000, 1, 2 ** 30 - 1)}


def deep_pairs(rng):
    return {"n": 30, "queries": _pairs(rng, 100000, 2 ** 29, 2 ** 30 - 1)}


def small_tree(rng):
    return {"n": 17, "queries": _pairs(rng, 100000, 1, 2 ** 17 - 1)}
