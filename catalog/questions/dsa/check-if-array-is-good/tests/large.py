"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def good_permutation(rng):
    # 1 to 98 once, 99 twice: a good array of the largest allowed length, in a random order.
    nums = list(range(1, 100)) + [99]
    rng.shuffle(nums)
    return {"nums": nums}


def near_good(rng):
    # The same values, but 98 takes the place of 99's second copy, so 98 appears twice and 99 never.
    nums = list(range(1, 100)) + [98]
    rng.shuffle(nums)
    return {"nums": nums}


def random_values(rng):
    # 100 values anywhere in the allowed range: almost never a good array.
    return {"nums": [rng.int(1, 200) for _ in range(100)]}
