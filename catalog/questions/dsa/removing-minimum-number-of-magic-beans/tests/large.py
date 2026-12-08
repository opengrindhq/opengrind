"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_bags(rng):
    return {"beans": [rng.int(1, 100000) for _ in range(100000)]}


def spread_bags(rng):
    # Every size from 1 to 100,000 appears once, so the total is far past what a 32-bit int holds.
    beans = [i % 100000 + 1 for i in range(100000)]
    rng.shuffle(beans)
    return {"beans": beans}


def all_max_bags(rng):
    return {"beans": [100000] * 100000}
