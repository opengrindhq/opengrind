"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_max(rng):
    # Every value at the limit and x equal to the whole array's sum: every value must go.
    return {"nums": [10_000] * 100_000, "x": 1_000_000_000}


def all_ones(rng):
    # The sum is far below x, so no sequence of operations can reach it.
    return {"nums": [1] * 100_000, "x": 1_000_000_000}


def random_sequence(rng):
    # Random values; x is what is left after keeping one random block in the middle, so an answer exists.
    n = 100_000
    nums = [rng.int(1, 10_000) for _ in range(n)]
    start = rng.int(0, n // 2)
    length = rng.int(1_000, 40_000)
    kept = sum(nums[start:start + length])
    return {"nums": nums, "x": sum(nums) - kept}
