"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COUNT = 1000
MAX_EXPONENT = 30
MAX_TARGET = (1 << 31) - 1


def random_powers(rng):
    nums = [1 << rng.int(0, MAX_EXPONENT) for _ in range(COUNT)]
    return {"nums": nums, "target": rng.int(1, MAX_TARGET)}


def all_top_powers(rng):
    # Every element at the largest power allowed, and the largest target: plenty of splitting to do.
    return {"nums": [1 << MAX_EXPONENT] * COUNT, "target": MAX_TARGET}
