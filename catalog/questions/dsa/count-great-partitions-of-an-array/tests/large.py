"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # 1000 values from 1 to 1000, with k at its largest.
    return {"nums": [rng.int(1, 1000) for _ in range(1000)], "k": 1000}


def all_ones(rng):
    # 1000 ones with k at 500: both groups must hold exactly 500 elements.
    return {"nums": [1] * 1000, "k": 500}


def huge_values(rng):
    # 1000 values near the top of the range: no subset is small enough to fail.
    return {"nums": [rng.int(999999000, 1000000000) for _ in range(1000)], "k": 1000}
