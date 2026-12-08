"""Generators for the large and random tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""


def all_nines(rng):
    # 100 entries, all 9: the first match is index 9.
    return {"nums": [9] * 100}


def random_max(rng):
    return {"nums": [rng.int(0, 9) for _ in range(100)]}


def random_small(rng):
    n = rng.int(1, 12)
    return {"nums": [rng.int(0, 9) for _ in range(n)]}
