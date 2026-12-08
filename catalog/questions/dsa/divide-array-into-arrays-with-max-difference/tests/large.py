"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_spread(rng):
    # 99,999 random values from 1 to 100,000 (a multiple of 3 in length), with k = 1: almost surely impossible.
    return {"nums": [rng.int(1, 100000) for _ in range(99999)], "k": 1}


def distinct_shuffled(rng):
    # Every value from 1 to 99,999 exactly once, in shuffled order. Any three distinct values span at least 2.
    nums = list(range(1, 100000))
    rng.shuffle(nums)
    return {"nums": nums, "k": 1}
