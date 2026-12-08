"""Generators for the wiggle tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Every input is built from a zigzag that is already valid (small values at even positions, large values at
odd positions) and then shuffled, so each input has an answer."""


def random_small(rng):
    n = rng.int(2, 10)
    nums = [rng.int(0, 9) if i % 2 == 0 else rng.int(10, 20) for i in range(n)]
    rng.shuffle(nums)
    return {"nums": nums}


def random_valid(rng):
    # 50,000 values: valleys from 0 to 2499, peaks from 2500 to 5000.
    nums = [rng.int(0, 2499) if i % 2 == 0 else rng.int(2500, 5000) for i in range(50_000)]
    rng.shuffle(nums)
    return {"nums": nums}


def median_heavy(rng):
    # Every valley holds the same middle value, 2500, so the middle value fills exactly half the array.
    nums = [2500 if i % 2 == 0 else rng.int(2501, 5000) for i in range(50_000)]
    rng.shuffle(nums)
    return {"nums": nums}
