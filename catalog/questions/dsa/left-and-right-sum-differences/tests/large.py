"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

def random_nums(rng):
    return {"nums": [rng.int(1, 100000) for _ in range(1000)]}


def all_equal_max(rng):
    return {"nums": [100000] * 1000}


def increasing_nums(rng):
    return {"nums": [i * 100 for i in range(1, 1001)]}
