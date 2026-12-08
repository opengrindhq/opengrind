"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_PRICE = 10 ** 9
MAX_LEN = 1000


def random_1000(rng):
    return {"nums": [rng.int(1, MAX_PRICE) for _ in range(MAX_LEN)], "x": rng.int(1, MAX_PRICE)}


def all_max_1000(rng):
    # Every chocolate costs the most it can, so no shift can help and the answer is the plain sum.
    return {"nums": [MAX_PRICE] * MAX_LEN, "x": rng.int(1, MAX_PRICE)}


def one_cheap_1000(rng):
    # One cheap chocolate among dear ones, with a cheap shift: the cheap one is bought at many shifts.
    nums = [MAX_PRICE] * MAX_LEN
    nums[rng.int(0, MAX_LEN - 1)] = rng.int(1, 1000)
    return {"nums": nums, "x": rng.int(1, 1000)}
