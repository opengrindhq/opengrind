"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pairs(rng):
    # n = 10,000: 20,000 values, each random anywhere in the allowed range.
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(20_000)]}


def increasing_run(rng):
    # 20,000 distinct values already in order, from -10,000 up to 9,999.
    return {"nums": [-10_000 + i for i in range(20_000)]}


def extremes_only(rng):
    # 20,000 values, each one of the two limits chosen at random.
    return {"nums": [10_000 if rng.int(0, 1) else -10_000 for _ in range(20_000)]}
