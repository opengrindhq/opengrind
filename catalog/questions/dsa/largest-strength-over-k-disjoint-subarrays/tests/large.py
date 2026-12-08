"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments. Expected outputs are computed by the build, never written here."""


def wide_random(rng):
    nums = [rng.int(-10 ** 9, 10 ** 9) for _ in range(10000)]
    return {"nums": nums, "k": 99}


def all_negative(rng):
    nums = [rng.int(-10 ** 9, -1) for _ in range(1000)]
    return {"nums": nums, "k": 999}


def tiny_values(rng):
    nums = [rng.int(-3, 3) for _ in range(5000)]
    return {"nums": nums, "k": 199}
