"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_heights(rng):
    # 100 heights, each random from 1 to 100.
    return {"heights": [rng.int(1, 100) for _ in range(100)]}


def reversed_full(rng):
    # Every height from 1 to 100, in the opposite order.
    return {"heights": list(range(100, 0, -1))}


def swapped_sorted(rng):
    # Every height from 1 to 100 in order, except two places swapped near the middle.
    nums = list(range(1, 101))
    nums[10], nums[90] = nums[90], nums[10]
    return {"heights": nums}
